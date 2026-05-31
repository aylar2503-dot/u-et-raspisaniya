const apiBaseUrl = "";
function getToken() {
    return localStorage.getItem("calendar_token");
}
function setToken(token) {
    localStorage.setItem("calendar_token", token);
}
function clearToken() {
    localStorage.removeItem("calendar_token");
    localStorage.removeItem("calendar_user");
}
function getUser() {
    return localStorage.getItem("calendar_user");
}
function setUser(username) {
    localStorage.setItem("calendar_user", username);
}
function showMessage(text, type = "success") {
    const message = document.getElementById("message");
    message.textContent = text;
    message.className = `message ${type}`;
}
function showAuthMessage(text) {
    alert(text);
}
function authHeaders() {
    return {
        "Content-Type": "application/json",
        "Authorization": `Bearer ${getToken()}`
    };
}
function updateView() {
    const token = getToken();
    const authSection = document.getElementById("authSection");
    const calendarSection = document.getElementById("calendarSection");
    const currentUserText = document.getElementById("currentUserText");
    if (token) {
        authSection.classList.add("hidden");
        calendarSection.classList.remove("hidden");
        currentUserText.textContent = `Текущий пользователь: ${getUser() || "пользователь"}`;
        loadEvents();
    } else {
        authSection.classList.remove("hidden");
        calendarSection.classList.add("hidden");
    }
}
async function registerUser() {
    const username = document.getElementById("registerUsername").value.trim();
    const email = document.getElementById("registerEmail").value.trim();
    const password = document.getElementById("registerPassword").value;
    if (!username || !email || !password) {
        showAuthMessage("Заполните все поля регистрации.");
        return;
    }
    const response = await fetch(`${apiBaseUrl}/api/auth/register`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ username, email, password })
    });
    const data = await response.json();
    if (!response.ok) {
        showAuthMessage(data.message || "Ошибка регистрации.");
        return;
    }
    setToken(data.token);
    setUser(data.username);
    showAuthMessage("Пользователь успешно зарегистрирован.");
    updateView();
}
async function loginUser() {
    const email = document.getElementById("loginEmail").value.trim();
    const password = document.getElementById("loginPassword").value;
    if (!email || !password) {
        showAuthMessage("Введите email и пароль.");
        return;
    }
    const response = await fetch(`${apiBaseUrl}/api/auth/login`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ email, password })
    });
    const data = await response.json();
    if (!response.ok) {
        showAuthMessage(data.message || "Ошибка авторизации.");
        return;
    }
    setToken(data.token);
    setUser(data.username);
    showAuthMessage("Вход выполнен успешно.");
    updateView();
}
function logout() {
    clearToken();
    updateView();
}
function toUtcIsoFromLocalInput(value) {
    if (!value) {
        return null;
    }
    const date = new Date(value);
    return date.toISOString();
}
function getEventPayload() {
    const participantName = document.getElementById("participantName").value.trim();
    const participantEmail = document.getElementById("participantEmail").value.trim();
    const participants = [];
    if (participantName) {
        participants.push({
            name: participantName,
            email: participantEmail
        });
    }
    return {
        title: document.getElementById("eventTitle").value.trim(),
        description: document.getElementById("eventDescription").value.trim(),
        startDateTime: toUtcIsoFromLocalInput(document.getElementById("eventStart").value),
        endDateTime: toUtcIsoFromLocalInput(document.getElementById("eventEnd").value),
        location: document.getElementById("eventLocation").value.trim(),
        type: Number(document.getElementById("eventType").value),
        status: Number(document.getElementById("eventStatus").value),
        reminderEnabled: document.getElementById("reminderEnabled").checked,
        reminderMinutesBefore: Number(document.getElementById("reminderMinutes").value || 0),
        recurrenceType: Number(document.getElementById("eventRecurrence").value),
        recurrenceEndDate: null,
        participants
    };
}
async function createCalendarEvent() {
    const payload = getEventPayload();
    if (!payload.title || !payload.startDateTime || !payload.endDateTime) {
        showMessage("Заполните название, дату начала и дату окончания.", "error");
        return;
    }
    const response = await fetch(`${apiBaseUrl}/api/events`, {
        method: "POST",
        headers: authHeaders(),
        body: JSON.stringify(payload)
    });
    let data = null;
    try {
        data = await response.json();
    } catch {
        data = null;
    }
    if (!response.ok) {
        showMessage(data?.message || "Ошибка создания события.", "error");
        return;
    }
    showMessage("Событие создано.");
    clearEventForm();
    loadEvents();
}
function clearEventForm() {
    document.getElementById("eventTitle").value = "";
    document.getElementById("eventDescription").value = "";
    document.getElementById("eventStart").value = "";
    document.getElementById("eventEnd").value = "";
    document.getElementById("eventLocation").value = "";
    document.getElementById("participantName").value = "";
    document.getElementById("participantEmail").value = "";
}
async function loadEvents() {
    const response = await fetch(`${apiBaseUrl}/api/events`, {
        method: "GET",
        headers: authHeaders()
    });
    if (!response.ok) {
        showMessage("Ошибка загрузки списка событий.", "error");
        return;
    }
    const events = await response.json();
    renderEvents(events);
}
async function searchEvents() {
    const query = document.getElementById("searchText").value.trim();
    if (!query) {
        showMessage("Введите текст для поиска.", "error");
        return;
    }
    const response = await fetch(`${apiBaseUrl}/api/events/search?query=${encodeURIComponent(query)}`, {
        method: "GET",
        headers: authHeaders()
    });
    if (!response.ok) {
        showMessage("Ошибка поиска событий.", "error");
        return;
    }
    const events = await response.json();
    renderEvents(events);
}
async function loadEventsByDate() {
    const date = document.getElementById("searchDate").value;
    if (!date) {
        showMessage("Выберите дату для поиска.", "error");
        return;
    }
    const response = await fetch(`${apiBaseUrl}/api/events/date?date=${encodeURIComponent(date)}`, {
        method: "GET",
        headers: authHeaders()
    });
    if (!response.ok) {
        showMessage("Ошибка поиска событий по дате.", "error");
        return;
    }
    const events = await response.json();
    renderEvents(events);
}
async function deleteEvent(id) {
    if (!confirm("Удалить выбранное событие?")) {
        return;
    }
    const response = await fetch(`${apiBaseUrl}/api/events/${id}`, {
        method: "DELETE",
        headers: authHeaders()
    });
    if (!response.ok) {
        showMessage("Ошибка удаления события.", "error");
        return;
    }
    showMessage("Событие удалено.");
    loadEvents();
}
function renderEvents(events) {
    const tbody = document.getElementById("eventsTableBody");
    tbody.innerHTML = "";
    if (!events || events.length === 0) {
        tbody.innerHTML = `<tr><td colspan="8" class="empty">События не найдены</td></tr>`;
        return;
    }
    for (const event of events) {
        const tr = document.createElement("tr");
        tr.innerHTML = `
            <td>${event.id}</td>
            <td>${escapeHtml(event.title)}</td>
            <td>${formatDate(event.startDateTime)}</td>
            <td>${formatDate(event.endDateTime)}</td>
            <td>${escapeHtml(event.location || "-")}</td>
            <td>${getEventTypeName(event.type)}</td>
            <td>${getStatusName(event.status)}</td>
            <td>
                <button class="danger" onclick="deleteEvent(${event.id})">Удалить</button>
            </td>
        `;
        tbody.appendChild(tr);
    }
}
function formatDate(value) {
    if (!value) {
        return "-";
    }
    return new Date(value).toLocaleString("ru-RU");
}
function getEventTypeName(type) {
    const map = {
        1: "Встреча",
        2: "Задача",
        3: "Напоминание",
        4: "Личное событие"
    };
    return map[type] || type;
}
function getStatusName(status) {
    const map = {
        1: "Запланировано",
        2: "Завершено",
        3: "Отменено"
    };
    return map[status] || status;
}
function escapeHtml(value) {
    return String(value)
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll('"', "&quot;")
        .replaceAll("'", "&#039;");
}
updateView();
