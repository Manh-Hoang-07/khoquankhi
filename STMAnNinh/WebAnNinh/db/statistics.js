// Số liệu thống kê (chỉ đọc): cảnh báo AI (tbl_events), khuôn mặt (tbl_face_events) trên PostgreSQL, biển số trên Elasticsearch.
// Điều kiện loại bỏ giống các trang báo cáo: không tính dòng đã xác nhận xóa / xóa tạm.
const moment = require('moment');
const db = require('./index');
const { ENABLED_AI_TYPES } = require('./events');

// mức gom: đơn vị date_trunc của PostgreSQL / calendar_interval của Elasticsearch, startOf của moment
const GROUPS = {
    day:   { name: 'Ngày',  start: 'day',     step: 'day',   label: 'DD/MM' },
    week:  { name: 'Tuần',  start: 'isoWeek', step: 'week',  label: 'DD/MM' },
    month: { name: 'Tháng', start: 'month',   step: 'month', label: 'MM/YYYY' }
};
const MAX_BUCKETS = 400;
const KEY = 'YYYY-MM-DD';

// các kỳ trong khoảng (kể cả kỳ không có dữ liệu): [{ key, label }]
function buckets(group, from, to) {
    var g = GROUPS[group], list = [];
    var d = moment(from).startOf(g.start), end = moment(to);
    while (!d.isAfter(end) && list.length <= MAX_BUCKETS) {
        list.push({ key: d.format(KEY), label: d.format(g.label) });
        d.add(1, g.step);
    }
    return list;
}

// Mức gom dùng thật: giữ mức người dùng chọn, trừ khi quá nhiều cột thì tự nâng lên. Không chọn thì theo độ dài khoảng.
function chooseGroup(wanted, from, to) {
    var days = moment(to).diff(moment(from), 'days') + 1;
    var group = Object.prototype.hasOwnProperty.call(GROUPS, wanted) ? wanted : (days <= 62 ? 'day' : days <= 370 ? 'week' : 'month');
    if (group === 'day' && days > MAX_BUCKETS) group = 'week';
    if (group === 'week' && days / 7 > MAX_BUCKETS) group = 'month';
    return group;
}

// Dòng thô chung cho mọi nguồn: { bucket: 'YYYY-MM-DD' | null, camera: số | null, series: khóa chuỗi, n }
// only(p): điều kiện cố định thêm của nguồn (không lấy từ người dùng), tự đẩy tham số vào p và trả đoạn SQL
async function pgRows(table, deletedColumn, cameraColumn, seriesSql, group, from, to, camera, only) {
    var p = [from, to];
    var where = 'event_time >= $1::timestamp and event_time <= $2::timestamp and coalesce(' + deletedColumn + ', false) = false';
    if (only) where += ' and ' + only(p);
    if (camera !== null) { p.push(camera); where += ' and ' + cameraColumn + ' = $' + p.length; }
    var unit = GROUPS[group].step;   // giá trị cố định ở trên, không lấy từ người dùng
    var rows = await db.query(
        "select to_char(date_trunc('" + unit + "', event_time), 'YYYY-MM-DD') as b, coalesce(" + cameraColumn + ', -1) as c, ' +
        seriesSql + ' as s, count(*) as n from ' + table + ' where ' + where + ' group by 1, 2, 3', p);
    return rows.map(function (r) { return { bucket: r.b, camera: r.c, series: String(r.s), n: Number(r.n) }; });
}

// series = event_type; thêm "pending" là số cảnh báo chưa xử lý (review_status = 0)
// Chỉ tính các loại đang bật trong features.json.
async function aiRows(group, from, to, camera) {
    var codes = ENABLED_AI_TYPES.map(function (t) { return t.code; });
    var rows = await pgRows('tbl_events', 'is_confirmed_delete', 'camera_index',
        "event_type::text || ':' || (coalesce(review_status, 0) = 0)::int", group, from, to, camera,
        function (p) { p.push(codes); return 'event_type = any($' + p.length + '::smallint[])'; });
    var pending = 0;
    rows.forEach(function (r) {
        var parts = r.series.split(':');
        r.series = parts[0];
        if (parts[1] === '1') pending += r.n;
    });
    return { rows: rows, pending: pending };
}

// series = '1' nhận ra người, '0' người lạ
function faceRows(group, from, to, camera) {
    return pgRows('tbl_face_events', 'is_temp_deleted', 'camera_id',
        'coalesce(is_match_success, false)::int', group, from, to, camera);
}

// Biển số: một lần gọi cho biểu đồ theo kỳ, kèm đếm theo camera. client: @elastic/elasticsearch.
async function plateRows(client, group, from, to, camera) {
    var filter = [{ range: { eventDateTime: { time_zone: '+07:00', gte: from.replace(' ', 'T'), lte: to.replace(' ', 'T') } } }];
    if (camera !== null) filter.push({ term: { camID: camera } });
    var r = await client.search({
        index: 'tbleventbs_*', ignore_unavailable: true, allow_no_indices: true, size: 0,
        query: { bool: {
            filter: filter,
            // cùng điều kiện loại bỏ với trang báo cáo biển số
            must_not: [{ term: { xacNhanXoa: true } }, { terms: { maSoDiemGS: [47, 48] } }]
        } },
        aggs: { period: {
            date_histogram: { field: 'eventDateTime', calendar_interval: GROUPS[group].step, time_zone: '+07:00', min_doc_count: 1 },
            aggs: { camera: { terms: { field: 'camID', size: 2000 } } }
        } }
    }, { requestTimeout: 15000, maxRetries: 0 });
    var rows = [];
    var periods = (r.aggregations && r.aggregations.period.buckets) || [];
    periods.forEach(function (b) {
        var key = moment.utc(b.key).utcOffset(7 * 60).format(KEY);
        var rest = b.doc_count;
        b.camera.buckets.forEach(function (c) { rest -= c.doc_count; rows.push({ bucket: key, camera: Number(c.key), series: 'plate', n: c.doc_count }); });
        if (rest > 0) rows.push({ bucket: key, camera: -1, series: 'plate', n: rest });
    });
    return rows;
}

// Gộp dòng thô thành bảng theo kỳ. series: [{ key, name, color }] -> chỉ giữ chuỗi có số liệu.
function summarize(rows, series, periods) {
    var used = series.map(function (s) { return { key: s.key, name: s.name, color: s.color, total: 0 }; });
    var index = {}, byBucket = {};
    used.forEach(function (s) { index[s.key] = s; });
    rows.forEach(function (r) {
        var s = index[r.series];
        if (!s) {   // mã loại mới chưa khai báo: vẫn đếm, không bỏ sót
            s = index[r.series] = { key: r.series, name: 'Loại ' + r.series, color: '#6b7280', total: 0 };
            used.push(s);
        }
        s.total += r.n;
        var b = byBucket[r.bucket] || (byBucket[r.bucket] = {});
        b[r.series] = (b[r.series] || 0) + r.n;
    });
    used = used.filter(function (s) { return s.total > 0; });
    var max = 0, total = 0;
    var list = periods.map(function (p) {
        var values = used.map(function (s) { return (byBucket[p.key] || {})[s.key] || 0; });
        var sum = values.reduce(function (a, b) { return a + b; }, 0);
        if (sum > max) max = sum;
        total += sum;
        return { label: p.label, values: values, total: sum };
    });
    return { series: used, periods: list, total: total, max: max };
}

// Bảng theo camera, nhiều nhất trước. sources: { ai: rows, plate: rows, face: rows }
function byCamera(sources, nameOf) {
    var map = {};
    Object.keys(sources).forEach(function (src) {
        sources[src].forEach(function (r) {
            var c = map[r.camera] || (map[r.camera] = { id: r.camera, name: nameOf(r.camera), ai: 0, plate: 0, face: 0, total: 0 });
            c[src] += r.n;
            c.total += r.n;
        });
    });
    return Object.keys(map).map(function (k) { return map[k]; }).sort(function (a, b) { return b.total - a.total || a.id - b.id; });
}

// màu cố định theo loại (không đổi khi lọc)
const AI_COLORS = { 1: '#e34948', 2: '#4a3aa7', 3: '#eda100', 4: '#2a78d6', 5: '#1baf7a', 6: '#008300', 7: '#e87ba4' };
const AI_SERIES = ENABLED_AI_TYPES.map(function (t) {
    return { key: String(t.code), name: t.name, color: AI_COLORS[t.code] };
});
const FACE_SERIES = [{ key: '1', name: 'Nhận ra người', color: '#2a78d6' }, { key: '0', name: 'Người lạ', color: '#eda100' }];
const PLATE_SERIES = [{ key: 'plate', name: 'Lượt biển số', color: '#2a78d6' }];

module.exports = {
    GROUPS, AI_SERIES, FACE_SERIES, PLATE_SERIES,
    buckets, chooseGroup, aiRows, faceRows, plateRows, summarize, byCamera
};
