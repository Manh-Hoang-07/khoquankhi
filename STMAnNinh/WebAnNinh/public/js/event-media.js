// Video và tọa độ trong cửa sổ chi tiết (biển số, khuôn mặt, an ninh). Nạp SAU phần HTML của cửa sổ.
(function () {
    var video = document.getElementById('xemVideo');
    if (!video) return;

    // hiện lại ảnh (hoặc khung zoom nếu đang bật zoom) thay cho video
    function showImage() {
        video.pause();
        video.hidden = true;
        var zoomOn = $('#batzoom').hasClass('btn-warning');
        $('#xemAnh').prop('hidden', zoomOn);
        $('#divZoomAnh').prop('hidden', !zoomOn);
        $('#btnVideo').text('Xem video');
    }

    // gọi khi mở cửa sổ (xóa dữ liệu của sự kiện trước) và khi có đường dẫn video / tọa độ
    window.setEventMedia = function (videoUrl, gps) {
        showImage();
        // chỉ tải khi bấm "Xem video" (máy chủ phải cắt đoạn video, không làm sẵn cho mọi cửa sổ mở ra)
        video.removeAttribute('autoplay');
        video.preload = 'none';
        if (videoUrl) video.setAttribute('src', videoUrl);
        // video của máy ghi hình: báo máy chủ cắt sẵn đoạn ngay khi mở cửa sổ, bấm "Xem video" đỡ phải chờ
        if (videoUrl && videoUrl.indexOf('?from=') > 0) fetch(videoUrl, { method: 'HEAD' }).catch(function () {});
        else video.removeAttribute('src');
        $('#btnVideo').toggle(!!videoUrl);
        gps = String(gps || '').trim();
        $('#divGps_modal').prop('hidden', gps === '');
        $('#lnkGps_modal').text(gps).attr('href', gps === '' ? '#' : 'https://www.google.com/maps?q=' + encodeURIComponent(gps.replace(/ /g, '')));
    };

    window.xemvideoClick = function () {
        if (!video.hidden) { showImage(); return; }
        $('#xemAnh, #divZoomAnh').prop('hidden', true);
        video.hidden = false;
        $('#btnVideo').text('Đang tải video...');
        video.load();
        var playing = video.play();
        if (playing && playing.catch) playing.catch(function () {});
    };

    video.addEventListener('loadeddata', function () {
        if (!video.hidden) $('#btnVideo').text('Xem ảnh');
    });

    // chưa có file video (camera chưa cấu hình ghi hình, hoặc đang ghi dở): quay lại ảnh và báo
    video.addEventListener('error', function () {
        if (video.hidden) return;
        showImage();
        alert('Chưa có video cho sự kiện này.');
    }, true);

    $(video).closest('.modal').on('hidden.bs.modal', function () { video.pause(); });
})();
