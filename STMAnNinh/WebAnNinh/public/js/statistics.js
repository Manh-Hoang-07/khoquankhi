// Chú giải khi rê chuột / chọn một cột của biểu đồ thống kê.
(function () {
    var link = document.querySelector('#bs-nav-demo a[href="/statistics"]');
    if (link) link.parentNode.classList.add('active');

    var tip = document.getElementById('st-tooltip');
    if (!tip) return;
    function show(col, x, y) {
        tip.textContent = col.getAttribute('data-tip');
        tip.hidden = false;
        var left = Math.min(x + 14, window.innerWidth - tip.offsetWidth - 8);
        tip.style.left = Math.max(8, left) + 'px';
        tip.style.top = Math.max(8, y - tip.offsetHeight - 12) + 'px';
    }
    function hide() { tip.hidden = true; }
    document.querySelectorAll('.st-column').forEach(function (col) {
        col.addEventListener('mousemove', function (e) { show(col, e.clientX, e.clientY); });
        col.addEventListener('mouseleave', hide);
        col.addEventListener('focus', function () { var r = col.getBoundingClientRect(); show(col, r.left, r.top + 40); });
        col.addEventListener('blur', hide);
    });
})();
