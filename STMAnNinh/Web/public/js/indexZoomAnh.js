(function () {
	var $host;
	$host = $('[mag-thumb="inner"]');
	$host.mag({
	  toggle: true
	});

	$controls = $('[mag-ctrl="inner"]');
	$controls.magCtrl({
		mag: $host
	});

})();


(function () {
	var $host;

	$host = $('[mag-thumb="inner-inline"]');
	$host.mag();

})();


(function () {
	var $host;

	$host = $('[mag-thumb="outer"]');
	$host.mag({
	  mode: 'outer',
	  ratio: 1 / 1.6
	});
})();


(function () {
	var $host;

	$host = $('[mag-thumb="outer-drag"]');
	$host.mag({
	  mode: 'outer',
	  position: 'drag',
	  toggle: false
	});
})();


(function () {
	var $host;
	var $controls;
	var $hud;

	$host = $('[mag-thumb="drag"]');
	$host.mag({
	  position: 'drag',
	  toggle: false
	});

	$hudLeft = $('<div class="mag-eg-hud mag-eg-hud-left"></div>');
	$hudLeft.appendTo($host.parent());

	$hudRight = $('<div class="mag-eg-hud mag-eg-hud-right"></div>');
	$hudRight.appendTo($host.parent());

	var toPerc = function (p) {
		return (p * 100).toFixed(1) + '%';
	};

	$host.on('compute', function (e) {

		var mag = $(this).data('mag');
		var m = mag.model;
		$hudLeft.html(
			'<div>' + m.zoom.toFixed(1) + 'x</div>'
		);
		$hudRight.html(
			'<div>(' + toPerc(m.focus.x) + ', ' + toPerc(m.focus.y) + ')</div>'
		);
	});
})();



(function () {
	var $host;
	var $controls;

	$host = $('[mag-thumb="controls"]');
	$host.mag({
		toggle: false,
		position: false
	});

	$controls = $('[mag-ctrl="controls"]');
	$controls.magCtrl({
		mag: $host
	});

})();


// Thư viện zoom kéo ảnh cho đầy khung, nên khung phải cùng tỉ lệ với ảnh, nếu không ảnh bị méo.
// Mỗi lần đổi ảnh: chỉnh tỉ lệ khung theo ảnh, và thu bề ngang để ảnh dọc vẫn nằm gọn trong màn hình.
(function () {
	var anh = document.getElementById('xemAnh2');
	var khung = document.getElementById('divZoomAnh');
	if (!anh || !khung) return;

	var chinhKhung = function () {
		if (!anh.naturalWidth) return;
		var tiLe = anh.naturalHeight / anh.naturalWidth;
		khung.querySelector('.filler').style.paddingTop = (tiLe * 100) + '%';
		khung.style.maxWidth = 'calc((100vh - 240px) / ' + tiLe + ')';
		khung.style.margin = '0 auto';
	};

	anh.addEventListener('load', chinhKhung);
	chinhKhung();
})();
