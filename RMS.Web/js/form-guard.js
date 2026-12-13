/**
 * NexusTalent Form Guard (dùng chung toàn site)
 *  1. Khóa form khi đang gửi (chống bấm đúp, hiển thị "Đang xử lý...").
 *  2. Giữ lại dữ liệu người dùng đã nhập khi server báo lỗi (không xóa trắng form).
 */
(function () {
    'use strict';

    var DRAFT_KEY = 'rms.formDrafts.v1';
    var DRAFT_TTL_MS = 3 * 60 * 1000;      // Bản nháp chỉ có hiệu lực 3 phút
    var UNLOCK_FALLBACK_MS = 12000;        // Tự mở khóa nếu trang không điều hướng (VD: tải file CSV)
    var SKIP_TYPES = { password: 1, file: 1, hidden: 1, submit: 1, button: 1, image: 1, reset: 1 };

    // ---------------------------------------------------------------- helpers
    function readDrafts() {
        try { return JSON.parse(sessionStorage.getItem(DRAFT_KEY) || '{}') || {}; } catch (e) { return {}; }
    }
    function writeDrafts(d) {
        try { sessionStorage.setItem(DRAFT_KEY, JSON.stringify(d)); } catch (e) { /* quota */ }
    }
    function formKey(form) {
        var action = (form.getAttribute('action') || location.pathname).split('?')[0].toLowerCase();
        return action + '|' + (form.id || '');
    }
    function isPost(form) {
        return (form.getAttribute('method') || 'get').toLowerCase() === 'post';
    }
    function fire(el, type) {
        el.dispatchEvent(new Event(type, { bubbles: true }));
    }

    // ------------------------------------------------------- 2. lưu bản nháp
    function snapshot(form) {
        var data = {};
        Array.prototype.forEach.call(form.elements, function (el) {
            if (!el.name || el.disabled) return;
            var tag = el.tagName.toLowerCase();
            var type = (el.type || '').toLowerCase();
            if (tag === 'input' && SKIP_TYPES[type]) return;
            if (el.name === '__RequestVerificationToken') return;

            if (type === 'checkbox' || type === 'radio') {
                if (!data[el.name]) data[el.name] = { kind: 'check', values: [] };
                if (el.checked) data[el.name].values.push(el.value);
            } else if (tag === 'select' && el.multiple) {
                data[el.name] = { kind: 'multi', values: Array.prototype.filter.call(el.options, function (o) { return o.selected; }).map(function (o) { return o.value; }) };
            } else {
                if (!data[el.name]) data[el.name] = { kind: 'text', values: [] };
                data[el.name].values.push(el.value);
            }
        });
        return data;
    }

    function saveDraft(form) {
        if (!isPost(form) || form.hasAttribute('data-rms-nodraft')) return;
        var drafts = readDrafts();
        drafts[formKey(form)] = { ts: Date.now(), data: snapshot(form) };
        writeDrafts(drafts);
    }

    // ----------------------------------------------------- khôi phục bản nháp
    var restored = false;
    function restoreDrafts() {
        if (restored) return;
        restored = true;

        var drafts = readDrafts();
        var now = Date.now();

        if (window.__rmsFormError) {
            Array.prototype.forEach.call(document.querySelectorAll('form'), function (form) {
                if (!isPost(form)) return;
                var key = formKey(form);
                var draft = drafts[key];
                if (!draft || now - draft.ts > DRAFT_TTL_MS) return;

                var counters = {};
                Array.prototype.forEach.call(form.elements, function (el) {
                    if (!el.name || !draft.data[el.name]) return;
                    var tag = el.tagName.toLowerCase();
                    var type = (el.type || '').toLowerCase();
                    if (tag === 'input' && SKIP_TYPES[type]) return;
                    if (el.name === '__RequestVerificationToken') return;
                    var saved = draft.data[el.name];

                    if (type === 'checkbox' || type === 'radio') {
                        var should = saved.values.indexOf(el.value) !== -1;
                        if (el.checked !== should) { el.checked = should; fire(el, 'change'); }
                    } else if (tag === 'select' && el.multiple) {
                        Array.prototype.forEach.call(el.options, function (o) { o.selected = saved.values.indexOf(o.value) !== -1; });
                        fire(el, 'change');
                    } else {
                        var idx = counters[el.name] || 0;
                        counters[el.name] = idx + 1;
                        var val = saved.values[idx];
                        if (val === undefined || el.value === val) return;
                        el.value = val;
                        fire(el, 'input');
                        fire(el, 'change');
                    }
                });
            });
        }

        // Dọn bản nháp: đã dùng xong hoặc không còn lỗi
        writeDrafts({});
    }

    function scheduleRestore() {
        var run = function () { setTimeout(restoreDrafts, 60); };
        document.addEventListener('alpine:initialized', run);
        if (document.readyState === 'complete') { setTimeout(restoreDrafts, 250); }
        else { window.addEventListener('load', function () { setTimeout(restoreDrafts, 250); }); }
        setTimeout(restoreDrafts, 900); // phương án dự phòng
    }

    // ------------------------------------------------------- 1. khóa form
    function lockForm(form, submitter) {
        form.setAttribute('data-rms-submitting', '1');
        form.classList.add('rms-form-locked');

        var buttons = Array.prototype.slice.call(form.querySelectorAll('button[type="submit"], button:not([type]), input[type="submit"]'));
        if (form.id) {
            buttons = buttons.concat(Array.prototype.slice.call(document.querySelectorAll('button[form="' + form.id + '"]')));
        }
        buttons.forEach(function (btn) {
            if (btn.disabled) return;
            btn.setAttribute('data-rms-locked', '1');
            if (btn.tagName === 'BUTTON') {
                btn.setAttribute('data-rms-html', btn.innerHTML);
                if (btn === submitter || buttons.length === 1) {
                    btn.innerHTML = '<span class="rms-spinner"></span>Đang xử lý...';
                }
            } else if (btn.tagName === 'INPUT') {
                btn.setAttribute('data-rms-value', btn.value);
                if (btn === submitter || buttons.length === 1) btn.value = 'Đang xử lý...';
            }
            btn.disabled = true;
        });

        setTimeout(function () { unlockForm(form); }, UNLOCK_FALLBACK_MS);
    }

    function unlockForm(form) {
        if (!form || form.getAttribute('data-rms-submitting') !== '1') return;
        form.removeAttribute('data-rms-submitting');
        form.classList.remove('rms-form-locked');
        Array.prototype.forEach.call(document.querySelectorAll('[data-rms-locked="1"]'), function (btn) {
            btn.disabled = false;
            btn.removeAttribute('data-rms-locked');
            if (btn.hasAttribute('data-rms-html')) { btn.innerHTML = btn.getAttribute('data-rms-html'); btn.removeAttribute('data-rms-html'); }
            if (btn.hasAttribute('data-rms-value')) { btn.value = btn.getAttribute('data-rms-value'); btn.removeAttribute('data-rms-value'); }
        });
        if (window.lucide && typeof window.lucide.createIcons === 'function') { window.lucide.createIcons(); }
    }

    // Chặn gửi lặp (pha capture, chạy trước các handler khác)
    document.addEventListener('submit', function (e) {
        var form = e.target;
        if (!form || form.tagName !== 'FORM') return;
        if (form.getAttribute('data-rms-submitting') === '1') {
            e.preventDefault();
            e.stopImmediatePropagation();
        }
    }, true);

    // Sau khi các handler khác (confirm, validate, Alpine) đã chạy xong
    document.addEventListener('submit', function (e) {
        var form = e.target;
        if (!form || form.tagName !== 'FORM') return;
        if (e.defaultPrevented) return;
        if (form.hasAttribute('data-rms-noguard') || form.id === 'aiPromptForm' || form.id === 'aiQuickForm') return;

        var action = (form.getAttribute('action') || '').toLowerCase();
        var isDownload = /export|download|csv/.test(action) || form.target === '_blank';

        saveDraft(form);
        if (isDownload) return;

        var submitter = e.submitter || null;
        setTimeout(function () { lockForm(form, submitter); }, 0);
    }, false);

    // Quay lại bằng nút Back (bfcache) -> mở khóa
    window.addEventListener('pageshow', function (e) {
        if (e.persisted) {
            Array.prototype.forEach.call(document.querySelectorAll('form[data-rms-submitting="1"]'), unlockForm);
        }
    });

    scheduleRestore();
})();
