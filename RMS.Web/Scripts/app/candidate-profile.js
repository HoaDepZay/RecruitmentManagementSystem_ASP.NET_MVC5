window.scrollToMissingField = function (id) {
    const el = document.getElementById(id);
    if (el) {
        el.scrollIntoView({ behavior: 'smooth', block: 'center' });
        el.classList.add('ring-2', 'ring-amber-400');
        if (el.tagName === 'INPUT' || el.tagName === 'TEXTAREA') {
            setTimeout(() => el.focus(), 300);
        }
        setTimeout(() => el.classList.remove('ring-2', 'ring-amber-400'), 2500);
    }
};

window.profileFormHandler = function (config) {
    const formatVnd = (val) => {
        if (!val) return '';
        const num = String(val).replace(/\D/g, '');
        if (!num) return '';
        return Number(num).toLocaleString('vi-VN');
    };

    const initMin = config?.initMin || '';
    const initMax = config?.initMax || '';

    return {
        jobSearchStatus: !!config?.jobSearchStatus,
        isPublicProfile: !!config?.isPublicProfile,
        avatarPreview: config?.avatarPreview || '',
        uploadingAvatar: false,

        salaryMinRaw: initMin,
        salaryMinDisplay: formatVnd(initMin),
        salaryMaxRaw: initMax,
        salaryMaxDisplay: formatVnd(initMax),

        provincesData: [],
        selectedProvince: config?.selectedProvince || '',
        selectedWard: config?.selectedWard || '',
        openProvince: false,
        openWard: false,
        provinceSearch: '',
        wardSearch: '',

        async init() {
            try {
                const res = await fetch('/data/vn-addresses.json');
                if (res.ok) {
                    this.provincesData = await res.json();
                }
            } catch (e) {
                console.error('Failed to load vn-addresses.json', e);
            }
        },

        get filteredProvinces() {
            if (!this.provinceSearch.trim()) return this.provincesData;
            const q = this.provinceSearch.toLowerCase();
            return this.provincesData.filter(p => p.name.toLowerCase().includes(q));
        },

        get wardsList() {
            if (!this.selectedProvince) return [];
            const found = this.provincesData.find(p => p.name === this.selectedProvince);
            return found ? found.wards : [];
        },

        get filteredWards() {
            if (!this.wardSearch.trim()) return this.wardsList;
            const q = this.wardSearch.toLowerCase();
            return this.wardsList.filter(w => w.toLowerCase().includes(q));
        },

        selectProvince(name) {
            if (this.selectedProvince !== name) {
                this.selectedProvince = name;
                this.selectedWard = '';
            }
            this.openProvince = false;
        },

        async previewAvatar(event) {
            const file = event.target.files[0];
            if (!file) return;

            const reader = new FileReader();
            reader.onload = (e) => { this.avatarPreview = e.target.result; };
            reader.readAsDataURL(file);

            this.uploadingAvatar = true;
            try {
                const formData = new FormData();
                formData.append('avatarFile', file);
                const res = await fetch('/Candidate/Profile/UploadAvatar', { method: 'POST', body: formData });
                const data = await res.json();
                if (data.success) {
                    this.avatarPreview = data.url;
                    const hiddenInput = document.querySelector('input[name="AvatarUrl"]');
                    if (hiddenInput) hiddenInput.value = data.url;
                    document.querySelectorAll('header img, aside img').forEach(img => { img.src = data.url; });
                    if (typeof showToast === 'function') showToast(data.message, 'success');
                } else {
                    if (typeof showToast === 'function') showToast(data.message || 'Tải ảnh thất bại.', 'error');
                    else alert(data.message || 'Tải ảnh thất bại.');
                }
            } catch (err) {
                if (typeof showToast === 'function') showToast('Lỗi kết nối khi tải ảnh lên.', 'error');
            } finally {
                this.uploadingAvatar = false;
            }
        },

        formatSalary(which) {
            if (which === 'min') {
                const raw = this.salaryMinDisplay.replace(/\D/g, '');
                this.salaryMinRaw = raw;
                this.salaryMinDisplay = formatVnd(raw);
            } else {
                const raw = this.salaryMaxDisplay.replace(/\D/g, '');
                this.salaryMaxRaw = raw;
                this.salaryMaxDisplay = formatVnd(raw);
            }
        },

        prepareSubmit() {
            this.salaryMinRaw = this.salaryMinDisplay.replace(/\D/g, '');
            this.salaryMaxRaw = this.salaryMaxDisplay.replace(/\D/g, '');
        }
    };
};
