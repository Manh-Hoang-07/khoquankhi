// Video và tọa độ trong cửa sổ chi tiết (biển số, khuôn mặt, an ninh). Nạp SAU phần HTML của cửa sổ.
(function () {
    var video = document.getElementById('xemVideo');
    if (!video) return;

    var sources = {};   // id nút video -> { url, missing: câu báo khi không phát được }
    var labels = {};    // id nút video -> chữ ban đầu trên nút
    var shown = null;   // id nút đang xem video
    var eventVersion = 0;
    $(video).closest('.modal').find('.btn-video').each(function () { labels[this.id] = $(this).text(); });

    // hiện lại ảnh (hoặc khung zoom nếu đang bật zoom) thay cho video
    function showImage() {
        video.pause();
        video.hidden = true;
        var zoomOn = $('#batzoom').hasClass('btn-warning');
        $('#xemAnh').prop('hidden', zoomOn);
        $('#divZoomAnh').prop('hidden', !zoomOn);
        if (shown) $('#' + shown).text(labels[shown]);
        shown = null;
    }

    function resetVideoButtons() {
        Object.keys(labels).forEach(function (id) {
            var button = document.getElementById(id);
            button.disabled = false;
            button.textContent = labels[id];
        });
    }

    // video của máy ghi hình: báo máy chủ cắt sẵn đoạn ngay khi mở cửa sổ, bấm nút đỡ phải chờ
    function precut(url) {
        if (url && url.indexOf('?from=') > 0) fetch(url, { method: 'HEAD' }).catch(function () {});
    }

    function reportPlaybackDiagnostic(source, reason, extra) {
        var context = source.context || {};
        var error = video.error;
        var errorMessage = error && error.message ? String(error.message)
            .replace(/(\/(?:vms-video|remote-media)\/[^/\s]+\/)[a-f0-9]{16}\//gi, '$1[redacted]/')
            .replace(/([?&]token=)[^&\s]+/gi, '$1[redacted]')
            .slice(0, 300) : '';
        var detail = {
            mediaType: source.mediaType || 'vms',
            reason: reason,
            eventId: context.eventId || '',
            pointCode: context.pointCode || '',
            eventCameraId: context.eventCameraId || '',
            eventAt: context.eventAt || '',
            statusCode: extra && extra.statusCode || '',
            errorName: extra && extra.errorName || '',
            errorCode: error && error.code || '',
            errorMessage: errorMessage,
            networkState: video.networkState,
            readyState: video.readyState
        };
        fetch('/media-playback-diagnostic', {
            method: 'POST',
            headers: { 'content-type': 'application/json' },
            body: JSON.stringify(detail),
            keepalive: true
        }).catch(function () {});
    }

    // gọi khi mở cửa sổ (xóa dữ liệu của sự kiện trước) và khi có đường dẫn video / tọa độ
    window.setEventMedia = function (videoUrl, gps, keepVideoButton, context) {
        eventVersion++;
        resetVideoButtons();
        showImage();
        // chỉ tải khi bấm nút xem (máy chủ phải cắt đoạn video, không làm sẵn cho mọi cửa sổ mở ra)
        video.removeAttribute('autoplay');
        video.removeAttribute('src');
        video.preload = 'none';
        sources.btnVideo = {
            url: videoUrl,
            missing: keepVideoButton ? 'Không tìm thấy video VMS cho sự kiện này.' : 'Chưa có video cho sự kiện này.',
            checkPartial: false,
            mediaType: context && context.mediaType || 'vms',
            context: context || {}
        };
        precut(videoUrl);
        $('#btnVideo').toggle(!!videoUrl || !!keepVideoButton);
        gps = String(gps || '').trim();
        $('#divGps_modal').prop('hidden', gps === '');
        showLocation(gps);
    };

    // cửa sổ an ninh có 2 nút: video máy ghi hình (VMS) và video cảnh báo do máy xử lý ghi
    // alertUrl rỗng: loại cảnh báo không tự ghi video
    window.setEventVideos = function (vmsUrl, alertUrl, gps) {
        window.setEventMedia(alertUrl, gps, false, { mediaType: 'alert' });
        sources.btnVideo.missing = 'Chưa có video cảnh báo cho sự kiện này (có thể đang ghi dở, thử lại sau ít phút).';
        sources.btnVideo.checkPartial = true;
        sources.btnVideoVms = {
            url: vmsUrl,
            missing: 'Không có video VMS cho sự kiện này (không tìm thấy file ghi hình, hoặc web chưa kết nối được máy ghi hình).',
            mediaType: 'vms',
            context: {}
        };
        precut(vmsUrl);
    };

    window.showEventImage = showImage;

    // tọa độ, kèm bản đồ bên dưới như phần mềm: có máy chủ bản đồ trong LAN (MAP_URL) thì dùng nó, không thì Google Maps;
    // bấm vào tọa độ để xem cỡ lớn
    var point = null, eventMap = null;
    var mapBox = document.getElementById('mapBox_modal')   // cửa sổ an ninh có sẵn ô bản đồ
        || $('<div style="width:260px;max-width:40vw;height:200px;margin-bottom:8px" hidden></div>').appendTo('#divGps_modal')[0];

    function showLocation(gps) {
        var parts = gps.split(',').map(parseFloat);
        point = parts.length === 2 && Math.abs(parts[0]) <= 90 && Math.abs(parts[1]) <= 180 ? parts : null;
        var link = $('#lnkGps_modal').text(gps).add('#lnkMapLarge_modal');
        if (point) link.attr('href', window.showEventMap ? '/map?lat=' + point[0] + '&lng=' + point[1]
            : 'https://www.google.com/maps?q=' + point[0] + ',' + point[1]);
        else link.removeAttr('href');
        if (!mapBox) return;
        mapBox.hidden = !point;
        if (!window.showEventMap) $(mapBox).empty();   // bỏ bản đồ Google của sự kiện trước
        drawMap();
    }

    // ô bản đồ phải đang hiện: Leaflet mới tính đúng kích thước; cửa sổ chưa mở xong thì vẽ khi mở xong
    function drawMap() {
        if (!point || !mapBox || !mapBox.offsetWidth) return;
        if (window.showEventMap) {
            if (eventMap) eventMap.invalidateSize();
            eventMap = window.showEventMap(mapBox, point[0], point[1]);
        } else if (!mapBox.firstChild) {
            $('<iframe title="Bản đồ" referrerpolicy="no-referrer" style="border:0;width:100%;height:100%"></iframe>')
                .attr('src', 'https://maps.google.com/maps?q=' + point[0] + ',' + point[1] + '&z=16&hl=vi&output=embed')
                .appendTo(mapBox);
        }
    }
    $(video).closest('.modal').on('shown.bs.modal', drawMap);

    window.xemvideoClick = async function (button) {
        var id = button ? button.id : 'btnVideo';
        var watching = shown === id && !video.hidden;
        showImage();
        if (watching || !sources[id]) return;
        if (!sources[id].url) {
            reportPlaybackDiagnostic(sources[id], 'url_missing');
            alert(sources[id].missing);
            return;
        }
        var version = eventVersion;
        var control = document.getElementById(id);
        control.disabled = true;
        control.textContent = 'Đang kiểm tra video...';
        try {
            var response = await fetch(sources[id].url, { method: 'HEAD', cache: 'no-store' });
            if (version !== eventVersion) return;
            if ([200, 206].indexOf(response.status) === -1) {
                reportPlaybackDiagnostic(sources[id], 'preflight_http', { statusCode: response.status });
                var recording = false;
                if (sources[id].checkPartial) {
                    try {
                        var partial = await fetch(sources[id].url + '.part.mp4', { method: 'HEAD', cache: 'no-store' });
                        recording = partial.status === 200;
                    } catch (e) { /* video không sẵn sàng */ }
                }
                if (version === eventVersion)
                    alert(recording ? 'Video cảnh báo đang được ghi, hãy thử lại sau ít phút.' : sources[id].missing);
                return;
            }
        } catch (e) {
            reportPlaybackDiagnostic(sources[id], 'preflight_failed', { errorName: e.name || '' });
            if (version === eventVersion) alert(sources[id].missing);
            return;
        } finally {
            control.disabled = false;
            if (version === eventVersion && shown !== id) control.textContent = labels[id];
        }
        if (version !== eventVersion) return;
        shown = id;
        video.setAttribute('src', sources[id].url);
        $('#xemAnh, #divZoomAnh').prop('hidden', true);
        video.hidden = false;
        control.textContent = 'Đang tải video...';
        video.load();
        var playing = video.play();
        if (playing && playing.catch) playing.catch(function (e) {
            reportPlaybackDiagnostic(sources[id], 'play_rejected', { errorName: e && e.name || '' });
        });
    };

    video.addEventListener('loadeddata', function () {
        if (shown && !video.hidden) $('#' + shown).text('Xem ảnh');
    });

    // chưa có file video (camera chưa cấu hình ghi hình, hoặc đang ghi dở): quay lại ảnh và báo
    video.addEventListener('error', function () {
        if (!shown || video.hidden) return;
        reportPlaybackDiagnostic(sources[shown], 'video_error');
        var message = sources[shown].missing;
        showImage();
        alert(message);
    }, true);

    $(video).closest('.modal').on('hidden.bs.modal', function () {
        eventVersion++;
        resetVideoButtons();
        video.pause();
    });
})();
