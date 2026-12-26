// Thanh lọc của các trang báo cáo và thống kê: menu thả xuống, chọn nhanh khoảng ngày, giữ URL gọn.
(function () {
    var form = document.querySelector('form.filterbar');
    if (!form) return;
    var menus = form.querySelectorAll('.fb-menu');
    var submit = form.querySelector('[type="submit"]');

    function closeAll(except) {
        Array.prototype.forEach.call(menus, function (m) { if (m !== except) m.classList.remove('open'); });
    }
    Array.prototype.forEach.call(menus, function (menu) {
        menu.querySelector('.fb-toggle').addEventListener('click', function () { closeAll(menu); menu.classList.toggle('open'); });
    });
    document.addEventListener('click', function (e) { if (!form.contains(e.target) && !e.target.closest('.modal')) closeAll(); });
    document.addEventListener('keydown', function (e) { if (e.key === 'Escape') closeAll(); });

    function iso(d) { return d.getFullYear() + '-' + ('0' + (d.getMonth() + 1)).slice(-2) + '-' + ('0' + d.getDate()).slice(-2); }
    function daysAgo(n) { var d = new Date(); d.setDate(d.getDate() - n); return iso(d); }
    function vn(s) { return s.split('-').reverse().join('/'); }
    var from = form.elements.datefrom, to = form.elements.dateto, timeFrom = form.elements.timefrom, timeTo = form.elements.timeto;

    // chữ trên nút thời gian; giờ chỉ ghi khi không phải cả ngày
    function showTime() {
        var wholeDay = !timeFrom || (/^00:00(:00)?$/.test(timeFrom.value) && /^23:59(:59)?$/.test(timeTo.value));
        var a = vn(from.value), b = vn(to.value);
        if (!wholeDay) { a += ' ' + timeFrom.value.slice(0, 5); b += ' ' + timeTo.value.slice(0, 5); }
        form.querySelector('#timeLabel').textContent = a === b ? a : a + ' – ' + b;
    }
    [from, to, timeFrom, timeTo].forEach(function (el) { if (el) el.addEventListener('change', showTime); });
    showTime();

    form.querySelectorAll('[data-range]').forEach(function (button) {
        button.addEventListener('click', function () {
            var range = button.getAttribute('data-range'), today = new Date();
            if (range === '12m') from.value = iso(new Date(today.getFullYear(), today.getMonth() - 11, 1));
            else from.value = daysAgo(+range > 1 ? range - 1 : +range);
            to.value = daysAgo(range === '1' ? 1 : 0);
            if (timeFrom) { timeFrom.value = '00:00:00'; timeTo.value = '23:59:59'; }
            if (form.elements.group) form.elements.group.disabled = true;   // để máy chủ tự chọn mức gom theo khoảng mới
            submit.click();
        });
    });

    // số điều kiện đang đặt trong "Lọc thêm"
    var badge = form.querySelector('.fb-count');
    function countMore() {
        var n = 0;
        form.querySelectorAll('.fb-more select, .fb-more input[type="text"]:not([hidden])').forEach(function (el) {
            if (el.value !== '' && el.value !== '0') n++;
        });
        var photo = form.querySelector('#chkTimKMTheoAnh');
        if (photo && photo.checked) n++;
        badge.textContent = n || '';
    }
    if (badge) { form.addEventListener('change', countMore); countMore(); }

    var skipped = [];
    form.addEventListener('submit', function () {
        Array.prototype.forEach.call(form.elements, function (el) {
            if (el.name && !el.disabled && (el.value === '' || el.type === 'file' || (el.value === '0' && /^sl(loaixe|hienthi|mauxe|maubien)$/.test(el.name)))) { el.disabled = true; skipped.push(el); }
        });
    });
    // quay lại bằng nút Back: bật lại các ô đã tắt lúc gửi
    window.addEventListener('pageshow', function () {
        skipped.forEach(function (el) { el.disabled = false; });
        if (form.elements.group) form.elements.group.disabled = false;
        skipped = [];
    });
})();
