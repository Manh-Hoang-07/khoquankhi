// Link video của một sự kiện lấy từ máy ghi hình (VMS). Cần VMS_USER, VMS_PASSWORD trong .env.
const crypto = require('crypto');
const recordings = require('../db/recordings');
const clip = require('./clip');

// số giây phát trước / sau thời điểm sự kiện (như phần mềm)
const BEFORE = 7, AFTER = 10;

const enabled = () => !!(process.env.VMS_USER && process.env.VMS_PASSWORD);
const sign = (host, location) =>
    crypto.createHmac('sha256', process.env.SESSION_SECRET || '').update('vms:' + host + '\n' + location).digest('hex').slice(0, 16);

// event: { point (mã điểm giám sát), camera (số camera sinh sự kiện), name (tên điểm / camera), at ('YYYY-MM-DD HH:mm:ss'), ip (máy xử lý) }
// Không có / lỗi thì trả '' (nơi gọi dùng file .mp4 cạnh ảnh).
async function vmsVideoLink(event) {
    if (!enabled()) return '';
    try {
        var point = await recordings.monitoringPoint(event.point, event.name);
        var camera = await recordings.vmsCameraOfEvent(event.camera, point && point.Name, event.name)
            || await recordings.vmsCameraId(point && point.Ip, (point && point.Name) || event.name);
        if (!camera) return '';
        var file = await recordings.findRecording(camera, event.at);
        if (!file) return '';
        // địa chỉ máy ghi hình: VMS_HOST, không thì của điểm giám sát, không thì máy xử lý sự kiện
        var pointVms = point && point.VmsIp && point.VmsIp !== '127.0.0.1' ? point.VmsIp : '';
        var host = String(process.env.VMS_HOST || pointVms || event.ip || '127.0.0.1').trim();
        var from = Math.max(0, Math.floor(file.offset - BEFORE)), to = Math.ceil(Math.max(file.offset, 0) + AFTER);
        var url = '/vms-video/' + host + '/' + sign(host, file.location) + '/' + Buffer.from(file.location, 'utf8').toString('base64url');
        // có ffmpeg: máy web cắt riêng đoạn này; không có: trình duyệt tự nhảy tới đoạn đó trong cả file
        return url + (clip.available() ? '?from=' + from + '&to=' + to : '#t=' + from + ',' + to);
    } catch (err) {
        console.log('Không tra được file ghi hình: ' + err.message);
        return '';
    }
}

module.exports = { vmsVideoLink, sign, enabled };
