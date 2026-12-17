export function initNavigation() {
    const burgerBtn = document.getElementById('burgerBtn');
    const navList = document.getElementById('navList');
    const backToTop = document.getElementById('backToTop');

    if (burgerBtn && navList) {
        const closeMenu = () => {
            navList.classList.remove('is-open');
            burgerBtn.classList.remove('is-open');
            burgerBtn.setAttribute('aria-expanded', 'false');
        };

        burgerBtn.addEventListener('click', () => {
            const isOpen = navList.classList.toggle('is-open');
            burgerBtn.classList.toggle('is-open', isOpen);
            burgerBtn.setAttribute('aria-expanded', String(isOpen));
        });

        navList.querySelectorAll('a').forEach((link) => {
            link.addEventListener('click', closeMenu);
        });

        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape') closeMenu();
        });
    }

    if (backToTop) {
        backToTop.addEventListener('click', (e) => {
            e.preventDefault();
            window.scrollTo({ top: 0, behavior: 'smooth' });
        });
    }
}