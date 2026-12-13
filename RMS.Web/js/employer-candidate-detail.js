window.interviewDetailHandler = function (companyDefaultAddress) {
    return {
        showInterviewModal: false,
        showOfferModal: false,
        showHireModal: false,
        showRejectModal: false,
        openType: false,
        interviewType: 'Trực tiếp',
        interviewLocation: '',
        detailAddress: '',
        companyDefaultAddress: companyDefaultAddress || '',

        provincesData: [],
        selectedProvince: '',
        selectedWard: '',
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
            this.syncDirectLocation();
        },
        selectWard(ward) {
            this.selectedWard = ward;
            this.openWard = false;
            this.syncDirectLocation();
        },
        syncDirectLocation() {
            const parts = [this.detailAddress, this.selectedWard, this.selectedProvince].filter(p => p && p.trim() !== '');
            this.interviewLocation = parts.join(', ');
        },
        useDefaultAddress() {
            if (this.companyDefaultAddress) {
                this.interviewLocation = this.companyDefaultAddress;
                this.detailAddress = this.companyDefaultAddress;
            }
        }
    };
};
