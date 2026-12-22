
function showReading(r) {
    document.querySelectorAll(
        `.sensor[data-topic="${r.topic}"]`
    ).forEach(el => {
        el.querySelector('.value').textContent =
            `${r.value} ${r.unit}`;

        const value = Number(r.value);
        const max = Number(el.dataset.max);

        el.classList.toggle('alarm', value > max);
    });
}

async function refresh() {
    try {
        const res = await fetch('/Scheme/Current');

        if (res.redirected) {
            window.location.reload();
            return;
        }

        if (!res.ok) {
            throw new Error(`HTTP ${res.status}`);
        }

        const list = await res.json();

        list.forEach(showReading);
    } catch (e) {
        console.error('Помилка оновлення датчиків', e);
    }
}

function showActuator(a) {
    document.querySelectorAll(
        `.actuator[data-topic="${a.topic}"]`
    ).forEach(el => {
        el.classList.toggle('on', a.isOn);
        el.classList.toggle('off', !a.isOn);

        el.classList.toggle('manual', !!a.isManual);
        el.classList.toggle('auto-mode', !a.isManual);

        const mode = el.querySelector('.control-mode');

        if (mode) {
            mode.textContent = a.isManual
                ? 'РУЧНЕ КЕРУВАННЯ'
                : 'АВТО · MQTT';
        }

        const state = el.querySelector('.state');

        if (state) {
            state.textContent = a.isOn
                ? 'УВІМК'
                : 'ВИМК';
        }

        const status = el.querySelector('.command-status');

        if (status && !el.classList.contains('pending')) {
            status.textContent = a.reason || 'Стан отримано з MQTT';
        }

        const changedAt = el.querySelector('.changed-at');

        if (changedAt) {
            if (a.changedAtUtc) {
                const date = new Date(a.changedAtUtc);

                if (!Number.isNaN(date.getTime())) {
                    changedAt.textContent =
                        'Останнє перемикання: ' +
                        date.toLocaleString('uk-UA');
                }
            }
        }

        el.title = a.reason || '';
    });
}

async function refreshActuators() {
    try {
        const res = await fetch('/Scheme/Actuators');

        if (res.redirected) {
            window.location.reload();
            return;
        }

        if (!res.ok) {
            throw new Error(`HTTP ${res.status}`);
        }

        const list = await res.json();

        list.forEach(showActuator);
    } catch (e) {
        console.error('Помилка оновлення механізмів', e);
    }
}

function csrfToken() {
    return document.querySelector(
        'input[name="__RequestVerificationToken"]'
    )?.value ?? '';
}

async function setMode(topic, mode, card) {
    const status = card.querySelector('.command-status');

    card.classList.remove('error', 'confirmed');
    card.classList.add('pending');

    if (status) {
        status.textContent = 'Відправлення команди...';
    }

    try {
        const res = await fetch('/Scheme/SetMode', {
            method: 'POST',
            headers: {
                'RequestVerificationToken': csrfToken(),
                'Content-Type': 'application/x-www-form-urlencoded'
            },
            body: new URLSearchParams({
                topic: topic,
                mode: mode
            })
        });

        if (res.redirected) {
            window.location.reload();
            return;
        }

        if (!res.ok) {
            throw new Error(`HTTP ${res.status}`);
        }

        if (status) {
            status.textContent =
                'Команду передано серверу. Очікування стану...';
        }

        await refreshActuators();

        card.classList.remove('pending');
        card.classList.add('confirmed');

        if (status) {
            status.textContent =
                'Команду прийнято сервером';
        }

        setTimeout(() => {
            card.classList.remove('confirmed');
        }, 2000);

    } catch (e) {
        card.classList.remove('pending');
        card.classList.add('error');

        if (status) {
            status.textContent =
                'Помилка відправлення команди';
        }

        console.error('Помилка зміни режиму', e);
    }
}

document.addEventListener('click', e => {
    const button = e.target.closest('.actuator-menu button[data-mode]');

    if (button) {
        e.preventDefault();
        e.stopPropagation();

        const card = button.closest('.actuator');
        const menu = card.querySelector('.actuator-menu');

        menu.hidden = true;

        setMode(card.dataset.topic, button.dataset.mode, card);
        return;
    }

    const card = e.target.closest('.actuator');

    if (card) {
        const menu = card.querySelector('.actuator-menu');

        if (!menu) {
            console.warn('Меню управления отсутствует:', card.dataset.topic);
            return;
        }

        document.querySelectorAll('.actuator-menu').forEach(m => {
            if (m !== menu) {
                m.hidden = true;
            }
        });

        menu.hidden = !menu.hidden;

        console.log('Меню управления:', card.dataset.topic, menu.hidden);
        return;
    }

    document.querySelectorAll('.actuator-menu').forEach(m => {
        m.hidden = true;
    });
});

refresh();
refreshActuators();

setInterval(refresh, 2000);
setInterval(refreshActuators, 2000);
