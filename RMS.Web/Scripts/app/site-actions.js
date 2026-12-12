/**
 * Shared client-side actions used across public & job views (Save Job AJAX).
 */
(function () {
    'use strict';

    window.toggleSaveJob = async function (jobId, btnEl) {
        if (!jobId || !btnEl) return;

        const tokenInput = document.querySelector('#global-antiforgery-form input[name="__RequestVerificationToken"]')
                        || document.querySelector('input[name="__RequestVerificationToken"]');
        const token = tokenInput ? tokenInput.value : '';

        btnEl.disabled = true;
        try {
            const body = new URLSearchParams();
            if (token) body.append('__RequestVerificationToken', token);

            const res = await fetch(`/Job/ToggleSave/${jobId}`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8',
                    'RequestVerificationToken': token,
                    'X-Requested-With': 'XMLHttpRequest'
                },
                body: body.toString()
            });

            const data = await res.json();
            if (data.success) {
                const isSaved = !!data.isSaved;
                btnEl.setAttribute('data-saved', isSaved ? 'true' : 'false');
                const svg = btnEl.querySelector('svg');
                if (isSaved) {
                    btnEl.classList.remove('text-slate-400', 'hover:text-[#00b14f]', 'hover:bg-emerald-50');
                    btnEl.classList.add('text-rose-500', 'bg-rose-50');
                    if (svg) svg.classList.add('fill-rose-500');
                } else {
                    btnEl.classList.remove('text-rose-500', 'bg-rose-50');
                    btnEl.classList.add('text-slate-400', 'hover:text-[#00b14f]', 'hover:bg-emerald-50');
                    if (svg) svg.classList.remove('fill-rose-500');
                }
                if (typeof window.showToast === 'function') {
                    window.showToast(data.message || (isSaved ? 'Đã lưu việc làm!' : 'Đã bỏ lưu việc làm.'), 'success');
                }
            } else {
                if (typeof window.showToast === 'function') {
                    window.showToast(data.message || 'Vui lòng đăng nhập tài khoản Ứng viên để lưu tin.', 'warning');
                } else {
                    window.location.href = '/Auth/Login';
                }
            }
        } catch (err) {
            if (typeof window.showToast === 'function') {
                window.showToast('Không thể kết nối máy chủ. Vui lòng thử lại.', 'error');
            }
        } finally {
            btnEl.disabled = false;
        }
    };
})();
