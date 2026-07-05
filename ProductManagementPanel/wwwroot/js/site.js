// ProductPanel — UX helpers for the custom Aurora theme.
(function () {
    // ---- Sidebar (mobile off-canvas) ----
    const sidebar = document.getElementById('sidebar');
    const backdrop = document.getElementById('sidebarBackdrop');
    const burger = document.getElementById('burger');
    const openSidebar = () => { sidebar?.classList.add('open'); backdrop?.classList.add('show'); };
    const closeSidebar = () => { sidebar?.classList.remove('open'); backdrop?.classList.remove('show'); };
    burger?.addEventListener('click', openSidebar);
    backdrop?.addEventListener('click', closeSidebar);
    document.querySelectorAll('.sidebar-nav .nav-link').forEach(l => l.addEventListener('click', closeSidebar));

    // ---- Global loading overlay (spinner) ----
    const overlay = document.getElementById('loadingOverlay');
    window.showLoading = () => overlay && overlay.classList.add('show');
    window.hideLoading = () => overlay && overlay.classList.remove('show');
    window.addEventListener('pageshow', () => { window.hideLoading(); finishProgress(); });

    // ---- Top navigation progress bar ----
    const bar = document.createElement('div');
    bar.className = 'route-progress';
    document.addEventListener('DOMContentLoaded', () => document.body.appendChild(bar));
    let progress = 0, timer = null;
    function startProgress() {
        if (!bar.isConnected) return;
        clearInterval(timer);
        progress = 8; bar.classList.add('active'); bar.style.width = progress + '%';
        timer = setInterval(() => {
            // Ease toward 90% and stop — completion happens on the next page load.
            progress += Math.max(0.5, (90 - progress) * 0.12);
            if (progress >= 90) { progress = 90; clearInterval(timer); }
            bar.style.width = progress + '%';
        }, 180);
    }
    function finishProgress() {
        clearInterval(timer);
        if (!bar.isConnected) return;
        bar.style.width = '100%';
        setTimeout(() => { bar.classList.remove('active'); bar.style.width = '0'; }, 300);
    }

    // Trigger the bar on same-origin navigations and form submits.
    document.addEventListener('click', e => {
        const a = e.target.closest('a');
        if (!a) return;
        const href = a.getAttribute('href');
        if (!href || href.startsWith('#') || a.target === '_blank' ||
            href.startsWith('javascript:') || a.hasAttribute('download') ||
            a.origin !== location.origin) return;
        startProgress();
    });
    document.addEventListener('submit', e => {
        if (e.target.method && e.target.method.toLowerCase() === 'get') startProgress();
        else startProgress();
    });

    // ---- Staggered card entrance ----
    document.addEventListener('DOMContentLoaded', () => {
        document.querySelectorAll('.content .card').forEach((card, i) => {
            card.style.setProperty('--card-i', Math.min(i, 10));
        });
    });
})();
