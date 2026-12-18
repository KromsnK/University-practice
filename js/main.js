import { initThemeSwitcher } from './theme.js';
import { initNavigation } from './navigation.js';
import { initProjects } from './projects.js';
import { initScrollAnimations } from './animations.js';
import { initContactForm } from './form.js';

document.addEventListener('DOMContentLoaded', () => {
    initThemeSwitcher();
    initNavigation();
    initProjects();
    initScrollAnimations();
    initContactForm();
});