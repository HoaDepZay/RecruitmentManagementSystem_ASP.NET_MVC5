/**
 * NexusTalent Client Home Interactions
 * Modular JS for Best Jobs filter/pagination, Attractive Jobs tabs, and Top Brands filter.
 */
(function () {
    'use strict';

    window.initHomeGridFilters = function () {
        // 1. Best Jobs Quick Filter + Pagination
        const bestSection = document.getElementById('best-jobs-section');
        if (bestSection) {
            const cards = Array.from(bestSection.querySelectorAll('[data-best-card]'));
            const chips = Array.from(bestSection.querySelectorAll('[data-best-filter]'));
            const prevBtn = document.getElementById('best-prev-btn');
            const nextBtn = document.getElementById('best-next-btn');
            const pageText = document.getElementById('best-page-indicator');
            const emptyBox = document.getElementById('best-empty-state');

            let activeFilter = 'ALL';
            let currentPage = 1;
            const pageSize = 9;

            function renderBestJobs() {
                const matched = cards.filter(card => {
                    if (activeFilter === 'ALL') return true;
                    if (activeFilter === 'HIGH_SALARY') {
                        return parseFloat(card.dataset.salaryMax || '0') >= 30000000;
                    }
                    if (activeFilter === 'REMOTE') {
                        return (card.dataset.jobType || '').toUpperCase() === 'REMOTE' ||
                               (card.dataset.locCode || '').toUpperCase() === 'REMOTE';
                    }
                    return (card.dataset.locCode || '').toUpperCase() === activeFilter;
                });

                const totalPages = Math.max(1, Math.ceil(matched.length / pageSize));
                if (currentPage > totalPages) currentPage = totalPages;

                const start = (currentPage - 1) * pageSize;
                const end = start + pageSize;

                cards.forEach(c => c.classList.add('hidden'));
                matched.slice(start, end).forEach(c => c.classList.remove('hidden'));

                if (emptyBox) {
                    emptyBox.classList.toggle('hidden', matched.length > 0);
                }
                if (pageText) {
                    pageText.textContent = `${currentPage} / ${totalPages} trang`;
                }
                if (prevBtn) prevBtn.disabled = currentPage <= 1;
                if (nextBtn) nextBtn.disabled = currentPage >= totalPages;
            }

            chips.forEach(chip => {
                chip.addEventListener('click', () => {
                    activeFilter = chip.dataset.bestFilter || 'ALL';
                    currentPage = 1;
                    chips.forEach(c => {
                        const active = c === chip;
                        c.classList.toggle('bg-[#00b14f]', active);
                        c.classList.toggle('text-white', active);
                        c.classList.toggle('border-[#00b14f]', active);
                        c.classList.toggle('bg-slate-100', !active);
                        c.classList.toggle('text-slate-700', !active);
                        c.classList.toggle('border-transparent', !active);
                    });
                    renderBestJobs();
                });
            });

            if (prevBtn) prevBtn.addEventListener('click', () => { if (currentPage > 1) { currentPage--; renderBestJobs(); } });
            if (nextBtn) nextBtn.addEventListener('click', () => { currentPage++; renderBestJobs(); });

            renderBestJobs();
        }

        // 2. Attractive Jobs Industry Tabs + Pagination (9 jobs/page)
        const attrSection = document.getElementById('attractive-jobs-section');
        if (attrSection) {
            const attrCards = Array.from(attrSection.querySelectorAll('[data-attr-card]'));
            const attrTabs = Array.from(attrSection.querySelectorAll('[data-attr-cat]'));
            const prevBtn = document.getElementById('attr-prev-btn');
            const nextBtn = document.getElementById('attr-next-btn');
            const pageText = document.getElementById('attr-page-indicator');

            let activeCat = 'ALL';
            let currentPage = 1;
            const pageSize = 9;

            function renderAttractive() {
                const matched = attrCards.filter(card => {
                    if (activeCat === 'ALL') return true;
                    const cats = (card.dataset.cats || '').split(',');
                    return cats.includes(activeCat);
                });

                const totalPages = Math.max(1, Math.ceil(matched.length / pageSize));
                if (currentPage > totalPages) currentPage = totalPages;

                const start = (currentPage - 1) * pageSize;
                const end = start + pageSize;

                attrCards.forEach(c => c.classList.add('hidden'));
                matched.slice(start, end).forEach(c => c.classList.remove('hidden'));

                if (pageText) pageText.textContent = `${currentPage} / ${totalPages} trang`;
                if (prevBtn) prevBtn.disabled = currentPage <= 1;
                if (nextBtn) nextBtn.disabled = currentPage >= totalPages;
            }

            attrTabs.forEach(tab => {
                tab.addEventListener('click', () => {
                    activeCat = tab.dataset.attrCat || 'ALL';
                    currentPage = 1;
                    attrTabs.forEach(t => {
                        const isSelf = t === tab;
                        t.classList.toggle('bg-[#00b14f]', isSelf);
                        t.classList.toggle('text-white', isSelf);
                        t.classList.toggle('bg-slate-100', !isSelf);
                        t.classList.toggle('text-slate-700', !isSelf);
                    });
                    renderAttractive();
                });
            });

            if (prevBtn) prevBtn.addEventListener('click', () => { if (currentPage > 1) { currentPage--; renderAttractive(); } });
            if (nextBtn) nextBtn.addEventListener('click', () => { currentPage++; renderAttractive(); });

            renderAttractive();
        }

        // 3. Top Brands Industry Tabs + Pagination (6 companies/page)
        const brandSection = document.getElementById('top-brands-section');
        if (brandSection) {
            const brandCards = Array.from(brandSection.querySelectorAll('[data-brand-card]'));
            const brandTabs = Array.from(brandSection.querySelectorAll('[data-brand-industry]'));
            const prevBtn = document.getElementById('brand-prev-btn');
            const nextBtn = document.getElementById('brand-next-btn');
            const pageText = document.getElementById('brand-page-indicator');

            let activeIndustry = 'ALL';
            let currentPage = 1;
            const pageSize = 6;

            function renderBrands() {
                const matched = brandCards.filter(card => {
                    return activeIndustry === 'ALL' || (card.dataset.industry || '') === activeIndustry;
                });

                const totalPages = Math.max(1, Math.ceil(matched.length / pageSize));
                if (currentPage > totalPages) currentPage = totalPages;

                const start = (currentPage - 1) * pageSize;
                const end = start + pageSize;

                brandCards.forEach(c => c.classList.add('hidden'));
                matched.slice(start, end).forEach(c => c.classList.remove('hidden'));

                if (pageText) pageText.textContent = `${currentPage} / ${totalPages} trang`;
                if (prevBtn) prevBtn.disabled = currentPage <= 1;
                if (nextBtn) nextBtn.disabled = currentPage >= totalPages;
            }

            brandTabs.forEach(tab => {
                tab.addEventListener('click', () => {
                    activeIndustry = tab.dataset.brandIndustry || 'ALL';
                    currentPage = 1;
                    brandTabs.forEach(t => {
                        const isSelf = t === tab;
                        t.classList.toggle('bg-amber-600', isSelf);
                        t.classList.toggle('text-white', isSelf);
                        t.classList.toggle('border-amber-600', isSelf);
                        t.classList.toggle('bg-white', !isSelf);
                        t.classList.toggle('text-slate-700', !isSelf);
                        t.classList.toggle('border-slate-200', !isSelf);
                    });
                    renderBrands();
                });
            });

            if (prevBtn) prevBtn.addEventListener('click', () => { if (currentPage > 1) { currentPage--; renderBrands(); } });
            if (nextBtn) nextBtn.addEventListener('click', () => { currentPage++; renderBrands(); });

            renderBrands();
        }

        // 4. Spotlight Brands Pagination (6 companies/page)
        const spotlightSection = document.getElementById('spotlight-brands-section');
        if (spotlightSection) {
            const spotlightCards = Array.from(spotlightSection.querySelectorAll('[data-spotlight-card]'));
            const prevBtn = document.getElementById('spotlight-prev-btn');
            const nextBtn = document.getElementById('spotlight-next-btn');
            const pageText = document.getElementById('spotlight-page-indicator');

            let currentPage = 1;
            const pageSize = 6;

            function renderSpotlight() {
                const totalPages = Math.max(1, Math.ceil(spotlightCards.length / pageSize));
                if (currentPage > totalPages) currentPage = totalPages;

                const start = (currentPage - 1) * pageSize;
                const end = start + pageSize;

                spotlightCards.forEach(c => c.classList.add('hidden'));
                spotlightCards.slice(start, end).forEach(c => c.classList.remove('hidden'));

                if (pageText) pageText.textContent = `${currentPage} / ${totalPages} trang`;
                if (prevBtn) prevBtn.disabled = currentPage <= 1;
                if (nextBtn) nextBtn.disabled = currentPage >= totalPages;
            }

            if (prevBtn) prevBtn.addEventListener('click', () => { if (currentPage > 1) { currentPage--; renderSpotlight(); } });
            if (nextBtn) nextBtn.addEventListener('click', () => { currentPage++; renderSpotlight(); });

            renderSpotlight();
        }
    };

    document.addEventListener('DOMContentLoaded', window.initHomeGridFilters);
})();
