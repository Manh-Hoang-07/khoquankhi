// Link video của một sự kiện lấy từ máy ghi hình (VMS). Cần VMS_USER, VMS_PASSWORD trong .env.
const crypto = require('crypto');
const recordings = require('../db/recordings');
const clip = require('./clip');
const log = require('./vmsLog');

// số giây phát trước / sau thời điểm sự kiện (như phần mềm)
const BEFORE = 7, AFTER = 10;

const enabled = () => !!(process.env.VMS_USER && process.env.VMS_PASSWORD);
const sign = (host, location) =>
    crypto.createHmac('sha256', process.env.SESSION_SECRET || '').update('vms:' + host + '\n' + location).digest('hex').slice(0, 16);

// event: { point (mã điểm giám sát), camera (số camera sinh sự kiện), name (tên điểm / camera), at ('YYYY-MM-DD HH:mm:ss') }
// Không có / lỗi thì trả '' (nơi gọi dùng file .mp4 cạnh ảnh).
async function vmsVideoLink(event) {
    var context = {
        source: event.source || '',
        eventId: event.eventId || '',
        pointCode: event.point || '',
        eventCameraId: event.camera || '',
        eventAt: event.at || ''
    };
    if (!enabled()) {
        log.warn('link.skipped_credentials_missing', {
            ...context,
            vmsUserConfigured: !!process.env.VMS_USER,
            vmsPasswordConfigured: !!process.env.VMS_PASSWORD
        });
        return '';
    }
    try {
        var point = await recordings.monitoringPoint(event.point, event.name);
        log.info('link.monitoring_point_lookup', {
            ...context,
            found: !!point,
            pointName: point && point.Name || '',
            cameraIp: point && point.Ip || '',
            pointVmsIpConfigured: !!(point && point.VmsIp)
        });
        var camera = await recordings.vmsCameraOfEvent(event.camera, point && point.Name, event.name);
        var cameraSource = camera ? 'event_camera' : 'monitoring_point';
        if (!camera)
            camera = await recordings.vmsCameraId(point && point.Ip, (point && point.Name) || event.name);
        if (!camera) {
            log.warn('link.camera_not_found', {
                ...context,
                pointFound: !!point,
                pointCameraIp: point && point.Ip || ''
            });
            return '';
        }
        log.info('link.camera_found', { ...context, vmsCameraId: camera, source: cameraSource });
        var file = await recordings.findRecording(camera, event.at);
        if (!file) {
            log.info('link.no_recording_for_event', { ...context, vmsCameraId: camera });
            return '';
        }
        // Video VMS chỉ được lấy từ đầu ghi VMS, tuyệt đối không dùng IP máy xử lý của sự kiện.
        var configuredHost = String(process.env.VMS_HOST || '').trim();
        var host = configuredHost || String(point && point.VmsIp || '').trim();
        if (!host) {
            log.warn('link.vms_host_missing', {
                ...context,
                vmsHostConfigured: !!configuredHost,
                pointVmsIpConfigured: !!(point && point.VmsIp)
            });
            return '';
        }
        if (!/^[A-Za-z0-9.-]+$/.test(host)) {
            log.warn('link.vms_host_invalid', { ...context, hostLength: host.length });
            return '';
        }
        var hostSource = configuredHost ? 'VMS_HOST' : 'monitoring_point';
        var from = Math.max(0, Math.floor(file.offset - BEFORE)), to = Math.ceil(Math.max(file.offset, 0) + AFTER);
        var url = '/vms-video/' + host + '/' + sign(host, file.location) + '/' + Buffer.from(file.location, 'utf8').toString('base64url');
        // có ffmpeg: máy web cắt riêng đoạn này; không có: trình duyệt tự nhảy tới đoạn đó trong cả file
        var hasClip = clip.available();
        log.info('link.created', {
            ...context,
            vmsCameraId: camera,
            vmsHost: host,
            vmsHostSource: hostSource,
            location: file.location,
            offsetSeconds: file.offset,
            clipAvailable: hasClip,
            clipFromSeconds: from,
            clipToSeconds: to
        });
        return url + (hasClip ? '?from=' + from + '&to=' + to : '#t=' + from + ',' + to);
    } catch (err) {
        log.error('link.lookup_failed', {
            ...context,
            code: err.code || '',
            message: err.message
        });
        return '';
    }
}

module.exports = { vmsVideoLink, sign, enabled };
