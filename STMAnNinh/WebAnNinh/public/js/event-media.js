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

    // gọi khi mở cửa sổ (xóa dữ liệu của sự kiện trước) và khi có đường dẫn video / tọa độ
    window.setEventMedia = function (videoUrl, gps) {
        eventVersion++;
        resetVideoButtons();
        showImage();
        // chỉ tải khi bấm nút xem (máy chủ phải cắt đoạn video, không làm sẵn cho mọi cửa sổ mở ra)
        video.removeAttribute('autoplay');
        video.removeAttribute('src');
        video.preload = 'none';
        sources.btnVideo = { url: videoUrl, missing: 'Chưa có video cho sự kiện này.' };
        precut(videoUrl);
        $('#btnVideo').toggle(!!videoUrl);
        gps = String(gps || '').trim();
        $('#divGps_modal').prop('hidden', gps === '');
        showLocation(gps);
    };

    // cửa sổ an ninh có 2 nút: video máy ghi hình (VMS) và video cảnh báo do máy xử lý ghi
    // alertUrl rỗng: loại cảnh báo không tự ghi video
    window.setEventVideos = function (vmsUrl, alertUrl, gps) {
        window.setEventMedia(alertUrl, gps);
        sources.btnVideo.missing = 'Chưa có video cảnh báo cho sự kiện này (có thể đang ghi dở, thử lại sau ít phút).';
        sources.btnVideoVms = { url: vmsUrl, missing: 'Không có video VMS cho sự kiện này (không tìm thấy file ghi hình, hoặc web chưa kết nối được máy ghi hình).' };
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
        if (!sources[id].url) { alert(sources[id].missing); return; }
        var version = eventVersion;
        var control = document.getElementById(id);
        control.disabled = true;
        control.textContent = 'Đang kiểm tra video...';
        try {
            var response = await fetch(sources[id].url, { method: 'HEAD', cache: 'no-store' });
            if (version !== eventVersion) return;
            if (response.status !== 200) {
                var recording = false;
                try {
                    var partial = await fetch(sources[id].url + '.part.mp4', { method: 'HEAD', cache: 'no-store' });
                    recording = partial.status === 200;
                } catch (e) { /* video không sẵn sàng */ }
                if (version === eventVersion)
                    alert(recording ? 'Video cảnh báo đang được ghi, hãy thử lại sau ít phút.' : sources[id].missing);
                return;
            }
        } catch (e) {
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
        if (playing && playing.catch) playing.catch(function () {});
    };

    video.addEventListener('loadeddata', function () {
        if (shown && !video.hidden) $('#' + shown).text('Xem ảnh');
    });

    // chưa có file video (camera chưa cấu hình ghi hình, hoặc đang ghi dở): quay lại ảnh và báo
    video.addEventListener('error', function () {
        if (!shown || video.hidden) return;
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
