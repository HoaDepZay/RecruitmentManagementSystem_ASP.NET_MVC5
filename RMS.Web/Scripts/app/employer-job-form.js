window.createJobFormHandler = function (config) {
    const formatVnd = (val) => {
        if (!val) return '';
        const num = String(val).replace(/\D/g, '');
        if (!num) return '';
        return Number(num).toLocaleString('vi-VN');
    };

    return {
        isAgreement: !!config.isAgreement,
        hasOtherCategory: !!config.hasOtherCategory,
        salaryMinRaw: config.initMin || '',
        salaryMinDisplay: formatVnd(config.initMin),
        salaryMaxRaw: config.initMax || '',
        salaryMaxDisplay: formatVnd(config.initMax),

        provincesData: [],
        selectedProvince: config.selectedProvince || '',
        selectedWard: config.selectedWard || '',
        openProvince: false,
        openWard: false,
        provinceSearch: '',
        wardSearch: '',

        async init() {
            try {
                const res = await fetch('/data/vn-addresses.json');
                if (res.ok) this.provincesData = await res.json();
            } catch (e) { console.error(e); }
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
