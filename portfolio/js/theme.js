const THEME_KEY = 'portfolio-theme';

export function initThemeSwitcher() {
    const toggleBtn = document.getElementById('themeToggle');
    const iconEl = document.getElementById('themeIcon');
    const labelEl = document.getElementById('themeLabel');

    if (!toggleBtn) return;

    const updateButton = (theme) => {
        const isDark = theme === 'dark';
        iconEl.textContent = isDark ? '☀' : '☾';
        labelEl.textContent = isDark ? 'Світла' : 'Темна';
        toggleBtn.setAttribute(
            'aria-label',
            isDark ? 'Увімкнути світлу тему' : 'Увімкнути темну тему'
        );
    };

    const currentTheme = document.documentElement.getAttribute('data-theme') || 'dark';
    updateButton(currentTheme);

    toggleBtn.addEventListener('click', () => {
        const active = document.documentElement.getAttribute('data-theme');
        const next = active === 'dark' ? 'light' : 'dark';
        document.documentElement.setAttribute('data-theme', next);
        localStorage.setItem(THEME_KEY, next);
        updateButton(next);
    });
}