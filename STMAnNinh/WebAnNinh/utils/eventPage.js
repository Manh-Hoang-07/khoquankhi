// Lấy đúng một trang sự kiện trên nhiều index tháng, không bị giới hạn 10.000 dòng của from/size
// (index.max_result_window). Làm giống PlateEventSearch của phần mềm khai thác:
// trang gần đầu dùng from/size, gần cuối thì sắp ngược, ở giữa thì đi bằng search_after.
const MAX_WINDOW = 10000;

// offset: số dòng đứng trước trang cần lấy, mới nhất trước. Trả về { total, hits }.
async function searchPage(client, indices, query, offset, size) {
    if (!indices.length) return { total: 0, hits: [] };

    function run(extra, reverse) {
        var order = reverse ? 'asc' : 'desc';
        return client.search(Object.assign({
            index: indices.join(','),
            ignore_unavailable: true,
            allow_no_indices: true,
            track_total_hits: true,
            _source: false,
            query: query,
            // ảnh biển số là duy nhất cho mỗi sự kiện nên thứ tự xác định khi trùng thời gian
            sort: [
                { eventDateTime: { order: order, unmapped_type: 'date' } },
                { 'pathImageBienSo.keyword': { order: order, unmapped_type: 'keyword' } }
            ]
        }, extra));
    }

    if (offset + size <= MAX_WINDOW) {
        var first = await run({ from: offset, size: size });
        return { total: first.hits.total.value, hits: first.hits.hits };
    }

    var total = (await run({ size: 0 })).hits.total.value;
    if (offset >= total) return { total: total, hits: [] };
    var end = Math.min(offset + size, total);

    if (total - offset <= MAX_WINDOW) {
        var tail = await run({ from: total - end, size: end - offset }, true);
        return { total: total, hits: tail.hits.hits.slice().reverse() };
    }

    var at = 0, after;
    while (at < offset) {
        var step = await run(Object.assign({ size: Math.min(MAX_WINDOW, offset - at) }, after && { search_after: after }));
        var hits = step.hits.hits;
        if (!hits.length) return { total: total, hits: [] };
        at += hits.length;
        after = hits[hits.length - 1].sort;
    }
    var page = await run({ size: end - offset, search_after: after });
    return { total: total, hits: page.hits.hits };
}

module.exports = { searchPage };
