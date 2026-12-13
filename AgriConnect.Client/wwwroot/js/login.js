if (getSession()) location.href = "dashboard.html";

const message = document.getElementById("message");
const loginForm = document.getElementById("login-form");
const registerForm = document.getElementById("register-form");

function showTab(name) {
    loginForm.classList.toggle("hidden", name !== "login");
    registerForm.classList.toggle("hidden", name !== "register");
    document.getElementById("tab-login").classList.toggle("active", name === "login");
    document.getElementById("tab-register").classList.toggle("active", name === "register");
    message.textContent = "";
}

document.getElementById("tab-login").addEventListener("click", () => showTab("login"));
document.getElementById("tab-register").addEventListener("click", () => showTab("register"));

async function submitAuth(path, body, failText) {
    try {
        const result = await apiFetch(API.admin, path, { method: "POST", body: JSON.stringify(body) });
        if (result.ok) {
            saveSession(result.data);
            location.href = "dashboard.html";
        } else {
            message.textContent = (result.data && result.data.message) || failText;
        }
    } catch {
        message.textContent = "Cannot reach the server. Is AdminApi running?";
    }
}

loginForm.addEventListener("submit", (e) => {
    e.preventDefault();
    submitAuth("/api/auth/login", {
        email: document.getElementById("login-email").value,
        password: document.getElementById("login-password").value
    }, "Invalid email or password.");
});

registerForm.addEventListener("submit", (e) => {
    e.preventDefault();
    submitAuth("/api/auth/register", {
        fullName: document.getElementById("reg-name").value,
        email: document.getElementById("reg-email").value,
        password: document.getElementById("reg-password").value,
        role: document.getElementById("reg-role").value,
        district: document.getElementById("reg-district").value
    }, "Registration failed. Please check your details.");
});