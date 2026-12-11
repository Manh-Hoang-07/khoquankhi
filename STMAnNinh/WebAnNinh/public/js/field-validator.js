// Đánh dấu ô bắt buộc và hiện lỗi chữ đỏ ngay dưới ô, dùng chung cho mọi form.
// Ô bắt buộc: thuộc tính required (+ data-required-message), nhãn <label class="is-required">.
(function () {
  if (window.FieldValidator) return;

  function holder(input) {   // ô nằm trong .input-group thì lỗi đặt dưới cả nhóm
    var parent = input.parentNode;
    return parent.classList.contains('input-group') ? parent : input;
  }

  function show(input, message) {
    var after = holder(input), box = after.nextElementSibling;
    if (!box || !box.classList.contains('field-error')) {
      if (!message) return;
      box = document.createElement('div');
      box.className = 'field-error';
      box.id = input.id + '-error';
      box.setAttribute('role', 'alert');
      after.parentNode.insertBefore(box, after.nextSibling);
    }
    box.textContent = message || '';
    box.hidden = !message;
    after.classList.toggle('has-field-error', !!message);
    if (message) {
      input.setAttribute('aria-invalid', 'true');
      input.setAttribute('aria-describedby', box.id);
    } else {
      input.removeAttribute('aria-invalid');
      input.removeAttribute('aria-describedby');
    }
  }

  // rules: { idCủaÔ: function (giáTrị) { return câu lỗi hoặc ''; } }
  window.FieldValidator = function (form, rules) {
    rules = rules || {};
    var inputs = Array.prototype.filter.call(form.querySelectorAll('input, select, textarea'), function (input) {
      return input.required || rules[input.id];
    });

    function evaluate(input) {
      var value = input.value;
      var blank = input.type === 'password' ? !value : !value.trim();
      if (input.required && blank) return input.getAttribute('data-required-message') || 'Thông tin này là bắt buộc.';
      return rules[input.id] ? rules[input.id](value) : '';
    }

    function shown(input) { return input.getAttribute('aria-invalid') === 'true'; }

    // đang nhập: chỉ cập nhật lỗi đã hiện, không hiện lỗi mới
    form.addEventListener('input', function () {
      inputs.forEach(function (input) { if (shown(input)) show(input, evaluate(input)); });
    });

    return {
      validate: function () {
        var first = null;
        inputs.forEach(function (input) {
          var message = evaluate(input);
          show(input, message);
          if (message && !first) first = input;
        });
        if (first) first.focus();
        return !first;
      },
      showError: function (id, message) {
        var input = form.querySelector('#' + id);
        show(input, message);
        input.focus();
      },
      clear: function () { inputs.forEach(function (input) { show(input, ''); }); }
    };
  };
})();
