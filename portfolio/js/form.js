const DRAFT_KEY = 'portfolio-contact-draft';
const SUBMISSIONS_KEY = 'portfolio-contact-submissions';
const EMAIL_REGEX = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;

export function initContactForm() {
    const form = document.getElementById('contactForm');
    const nameInput = document.getElementById('nameInput');
    const emailInput = document.getElementById('emailInput');
    const messageInput = document.getElementById('messageInput');

    const nameError = document.getElementById('nameError');
    const emailError = document.getElementById('emailError');
    const messageError = document.getElementById('messageError');
    const statusEl = document.getElementById('formStatus');

    const savedCount = document.getElementById('savedCount');
    const savedContainer = document.getElementById('savedMessages');
    const clearSavedBtn = document.getElementById('clearSavedBtn');

    if (!form) return;

    const readJson = (key, fallback) => {
        try {
            const raw = localStorage.getItem(key);
            return raw ? JSON.parse(raw) : fallback;
        } catch {
            return fallback;
        }
    };

    const renderSavedSubmissions = () => {
        const list = readJson(SUBMISSIONS_KEY, []);
        savedCount.textContent = String(list.length);
        savedContainer.innerHTML = '';

        if (list.length === 0) {
            const note = document.createElement('p');
            note.className = 'muted-note';
            note.textContent = 'Поки що немає збережених відправлень.';
            savedContainer.appendChild(note);
            return;
        }

        list
            .slice()
            .reverse()
            .forEach((item) => {
                const box = document.createElement('div');
                box.className = 'saved-item';

                const head = document.createElement('strong');
                head.textContent = `${item.name} (${item.email})`;

                const text = document.createElement('div');
                text.textContent = item.message;

                const date = document.createElement('span');
                date.textContent = new Date(item.createdAt).toLocaleString('uk-UA');

                box.append(head, text, date);
                savedContainer.appendChild(box);
            });
    };

    const restoreDraft = () => {
        const draft = readJson(DRAFT_KEY, null);
        if (!draft) return;
        if (draft.name) nameInput.value = draft.name;
        if (draft.email) emailInput.value = draft.email;
        if (draft.message) messageInput.value = draft.message;
    };

    const saveDraft = () => {
        const draft = {
            name: nameInput.value,
            email: emailInput.value,
            message: messageInput.value
        };
        localStorage.setItem(DRAFT_KEY, JSON.stringify(draft));
    };

    const setFieldError = (input, errorEl, message) => {
        errorEl.textContent = message;
        input.classList.toggle('invalid', Boolean(message));
        return !message;
    };

    const validateAll = () => {
        const nameVal = nameInput.value.trim();
        const emailVal = emailInput.value.trim();
        const msgVal = messageInput.value.trim();

        const okName = setFieldError(
            nameInput,
            nameError,
            nameVal.length < 2 ? "Введіть ім'я (мінімум 2 символи)." : ''
        );

        const okEmail = setFieldError(
            emailInput,
            emailError,
            !EMAIL_REGEX.test(emailVal) ? 'Введіть коректний email (наприклад, name@example.com).' : ''
        );

        const okMsg = setFieldError(
            messageInput,
            messageError,
            msgVal.length < 10 ? 'Повідомлення має містити щонайменше 10 символів.' : ''
        );

        return okName && okEmail && okMsg;
    };

    [nameInput, emailInput, messageInput].forEach((input) => {
        input.addEventListener('input', () => {
            saveDraft();
            if (statusEl.textContent) {
                statusEl.textContent = '';
                statusEl.className = 'form-status';
            }
        });
    });

    form.addEventListener('submit', (e) => {
        e.preventDefault();
        if (!validateAll()) return;

        const submissions = readJson(SUBMISSIONS_KEY, []);
        submissions.push({
            name: nameInput.value.trim(),
            email: emailInput.value.trim(),
            message: messageInput.value.trim(),
            createdAt: new Date().toISOString()
        });

        localStorage.setItem(SUBMISSIONS_KEY, JSON.stringify(submissions));
        localStorage.removeItem(DRAFT_KEY);

        form.reset();
        renderSavedSubmissions();

        statusEl.textContent = 'Дякую! Повідомлення успішно збережено локально та надіслано.';
        statusEl.className = 'form-status success';
    });

    clearSavedBtn?.addEventListener('click', () => {
        localStorage.removeItem(SUBMISSIONS_KEY);
        renderSavedSubmissions();
    });

    restoreDraft();
    renderSavedSubmissions();
}