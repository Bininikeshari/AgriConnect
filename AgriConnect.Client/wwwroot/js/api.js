
const API = {
    admin: "http://localhost:5004",
    farmer: "http://localhost:5001",
    supplier: "http://localhost:5002",
    officer: "http://localhost:5003"
};

function saveSession(auth) {
    localStorage.setItem("session", JSON.stringify(auth));
}

function getSession() {
    const raw = localStorage.getItem("session");
    return raw ? JSON.parse(raw) : null;
}

function logout() {
    localStorage.removeItem("session");

    ["Farmer", "Supplier", "Officer", "Admin"].forEach(role => {
        sessionStorage.removeItem("view:" + role);
    });

    location.href = "index.html";
}

const UTC_FIELDS = ["createdAt", "confirmedAt", "decidedAt", "updatedAt", "deliveredAt", "expectedDate", "resolvedAt"];

function parseJson(text) {
    return JSON.parse(text, (key, value) =>
        UTC_FIELDS.includes(key) && typeof value === "string" && !/(Z|[+-]\d{2}:\d{2})$/.test(value)
            ? value + "Z"
            : value);
}

async function apiFetch(baseUrl, path, options = {}) {
    const session = getSession();
    const headers = { "Content-Type": "application/json" };
    if (session) headers["Authorization"] = "Bearer " + session.token;

    const response = await fetch(baseUrl + path, { ...options, headers });

    
    if (response.status === 401 && session) {
        logout();
        return { ok: false, status: 401, data: null };
    }

    const text = await response.text();
    return { ok: response.ok, status: response.status, data: text ? parseJson(text) : null };
}