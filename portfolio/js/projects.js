import { PROJECTS } from './projectsData.js';

export function initProjects() {
    const grid = document.getElementById('projectsGrid');
    const filterBar = document.getElementById('filterBar');
    const modal = document.getElementById('projectModal');
    const modalBody = document.getElementById('modalBody');
    const modalClose = document.getElementById('modalClose');

    if (!grid || !modal || !modalBody) return;

    // Create lightweight zoom lightbox for reading console screenshots
    const lightbox = document.createElement('div');
    lightbox.className = 'lightbox-backdrop';
    lightbox.hidden = true;
    lightbox.setAttribute('role', 'dialog');
    lightbox.setAttribute('aria-modal', 'true');
    lightbox.setAttribute('aria-label', 'Збільшене зображення');
    lightbox.innerHTML = `
    <button type="button" class="lightbox-close" aria-label="Закрити збільшення">×</button>
    <figure class="lightbox-figure">
      <img class="lightbox-img" src="" alt="" />
      <figcaption class="lightbox-caption"></figcaption>
    </figure>
  `;
    document.body.appendChild(lightbox);

    const lightboxImg = lightbox.querySelector('.lightbox-img');
    const lightboxCaption = lightbox.querySelector('.lightbox-caption');
    const lightboxCloseBtn = lightbox.querySelector('.lightbox-close');

    const openLightbox = (src, caption) => {
        lightboxImg.src = src;
        lightboxImg.alt = caption || 'Скріншот проєкту';
        lightboxCaption.textContent = caption || '';
        lightbox.hidden = false;
        lightboxCloseBtn.focus();
    };

    const closeLightbox = () => {
        lightbox.hidden = true;
        lightboxImg.src = '';
    };

    lightboxCloseBtn.addEventListener('click', closeLightbox);
    lightbox.addEventListener('click', (e) => {
        if (e.target === lightbox) closeLightbox();
    });

    const createFallback = (project) => {
        const wrap = document.createElement('div');
        wrap.className = 'project-thumb-fallback';
        const title = document.createElement('strong');
        title.textContent = project.fallbackTitle;
        const sub = document.createElement('span');
        sub.textContent = project.fallbackSub;
        wrap.append(title, sub);
        return wrap;
    };

    const renderCards = (filter = 'all') => {
        grid.innerHTML = '';
        const items =
            filter === 'all' ? PROJECTS : PROJECTS.filter((p) => p.category === filter);

        items.forEach((project) => {
            const card = document.createElement('article');
            card.className = `project-card${project.featured ? ' featured' : ''}`;
            card.tabIndex = 0;
            card.setAttribute('role', 'button');
            card.setAttribute('aria-label', `Відкрити деталі проєкту ${project.title}`);

            const thumb = document.createElement('div');
            thumb.className = 'project-thumb';

            if (project.thumbnail) {
                const img = document.createElement('img');
                img.src = project.thumbnail;
                img.alt = project.title;
                img.loading = 'lazy';
                img.addEventListener('error', () => {
                    img.replaceWith(createFallback(project));
                });
                thumb.appendChild(img);
            } else {
                thumb.appendChild(createFallback(project));
            }

            const badge = document.createElement('span');
            badge.className = 'project-status';
            badge.textContent = project.badge;
            thumb.appendChild(badge);

            const body = document.createElement('div');
            body.className = 'project-body';

            const title = document.createElement('h3');
            title.textContent = project.title;

            const desc = document.createElement('p');
            desc.textContent = project.shortDescription;

            const tags = document.createElement('div');
            tags.className = 'tag-row';
            project.tags.forEach((t) => {
                const span = document.createElement('span');
                span.className = 'tag';
                span.textContent = t;
                tags.appendChild(span);
            });

            const footer = document.createElement('div');
            footer.className = 'project-footer';
            footer.innerHTML = '<span>Детальніше</span><span aria-hidden="true">→</span>';

            body.append(title, desc, tags, footer);
            card.append(thumb, body);

            card.addEventListener('click', () => openModal(project));
            card.addEventListener('keydown', (e) => {
                if (e.key === 'Enter' || e.key === ' ') {
                    e.preventDefault();
                    openModal(project);
                }
            });

            grid.appendChild(card);
        });
    };

    const openModal = (project) => {
        modalBody.innerHTML = '';

        const title = document.createElement('h2');
        title.id = 'modalTitle';
        title.textContent = project.title;

        const tags = document.createElement('div');
        tags.className = 'tag-row';
        project.tags.forEach((t) => {
            const span = document.createElement('span');
            span.className = 'tag';
            span.textContent = t;
            tags.appendChild(span);
        });

        modalBody.append(title, tags);

        if (project.gallery.length > 0) {
            const hint = document.createElement('p');
            hint.className = 'gallery-hint';
            hint.textContent = 'Натисніть на скріншот, щоб збільшити';

            const gallery = document.createElement('div');
            gallery.className =
                project.gallery.length === 1 ? 'modal-gallery single' : 'modal-gallery';

            project.gallery.forEach((item, i) => {
                const src = typeof item === 'string' ? item : item.src;
                const captionText =
                    typeof item === 'string' ? `${project.title} — скріншот ${i + 1}` : item.caption;

                const figure = document.createElement('figure');
                figure.className = 'modal-figure';

                const img = document.createElement('img');
                img.src = src;
                img.alt = captionText;
                img.loading = 'lazy';
                img.addEventListener('click', () => openLightbox(src, captionText));
                img.addEventListener('error', () => {
                    figure.remove();
                    if (gallery.children.length === 0) {
                        hint.remove();
                        gallery.remove();
                    }
                });

                const figcaption = document.createElement('figcaption');
                figcaption.textContent = captionText;

                figure.append(img, figcaption);
                gallery.appendChild(figure);
            });

            modalBody.append(hint, gallery);
        }

        const fullDesc = document.createElement('p');
        fullDesc.textContent = project.fullDescription;
        modalBody.appendChild(fullDesc);

        const listTitle = document.createElement('h3');
        listTitle.textContent = 'Ключові деталі';
        const ul = document.createElement('ul');
        ul.className = 'modal-list';
        project.highlights.forEach((item) => {
            const li = document.createElement('li');
            li.textContent = item;
            ul.appendChild(li);
        });
        modalBody.append(listTitle, ul);

        const actions = document.createElement('div');
        actions.className = 'modal-actions';

        if (project.repoUrl) {
            const repoLink = document.createElement('a');
            repoLink.href = project.repoUrl;
            repoLink.target = '_blank';
            repoLink.rel = 'noopener noreferrer';
            repoLink.className = 'btn btn-primary';
            repoLink.textContent = 'Відкрити на GitHub';
            actions.appendChild(repoLink);
        } else if (project.repoStatus) {
            const statusPill = document.createElement('span');
            statusPill.className = 'repo-status-pill';
            statusPill.textContent = project.repoStatus;
            actions.appendChild(statusPill);
        }

        const closeBtn = document.createElement('button');
        closeBtn.type = 'button';
        closeBtn.className = 'btn btn-ghost';
        closeBtn.textContent = 'Закрити';
        closeBtn.addEventListener('click', closeModal);
        actions.appendChild(closeBtn);

        modalBody.appendChild(actions);

        modal.hidden = false;
        document.body.classList.add('modal-open');
        modalClose.focus();
    };

    const closeModal = () => {
        modal.hidden = true;
        document.body.classList.remove('modal-open');
    };

    modalClose?.addEventListener('click', closeModal);
    modal.addEventListener('click', (e) => {
        if (e.target === modal) closeModal();
    });

    document.addEventListener('keydown', (e) => {
        if (e.key !== 'Escape') return;
        if (!lightbox.hidden) {
            closeLightbox();
        } else if (!modal.hidden) {
            closeModal();
        }
    });

    if (filterBar) {
        filterBar.addEventListener('click', (e) => {
            const btn = e.target.closest('.filter-btn');
            if (!btn) return;
            filterBar.querySelectorAll('.filter-btn').forEach((b) => b.classList.remove('active'));
            btn.classList.add('active');
            renderCards(btn.dataset.filter);
        });
    }

    renderCards();
}