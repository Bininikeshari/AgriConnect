(function () {
    const session = getSession();
    if (!session || session.role !== "Admin") return;

    const message = document.getElementById("admin-message");
    const summary = document.getElementById("user-summary");
    const body = document.getElementById("users-body");
    const filter = document.getElementById("role-filter");
    const form = document.getElementById("staff-form");
    const editForm = document.getElementById("edit-user-form");
    const editId = document.getElementById("edit-user-id");
    const editName = document.getElementById("edit-user-name");
    const editEmail = document.getElementById("edit-user-email");
    let originalDistrict = "";
    const editDistrict = document.getElementById("edit-user-district");
    const editCancel = document.getElementById("edit-user-cancel");
    let allUsers = [];

    function showMessage(text, ok) {
        message.className = ok ? "success" : "error";
        message.textContent = text;
    }

    
    function addCell(row, text) {
        const td = document.createElement("td");
        td.textContent = text;
        row.appendChild(td);
        return td;
    }

    function makeButton(label, className, onClick) {
        const button = document.createElement("button");
        button.type = "button";
        button.className = "btn small " + className;
        button.textContent = label;
        button.addEventListener("click", onClick);
        return button;
    }

    function renderSummary() {
        const count = role => allUsers.filter(u => u.role === role).length;
        summary.textContent = "Farmers: " + count("Farmer")
            + "  |  Suppliers: " + count("Supplier")
            + "  |  Officers: " + count("Officer")
            + "  |  Admins: " + count("Admin");
    }

    function renderUsers() {
    body.replaceChildren();

    const users = filter.value
        ? allUsers.filter(u => u.role === filter.value)
        : allUsers;

    if (users.length === 0) {
        const row = document.createElement("tr");
        const td = document.createElement("td");
        td.colSpan = 7;
        td.textContent = "No users found.";
        row.appendChild(td);
        body.appendChild(row);
        return;
    }

    for (const u of users) {
        const row = document.createElement("tr");
        if (!u.isActive) row.className = "inactive";

        addCell(row, u.id);
        addCell(row, u.fullName);
        addCell(row, u.email);
        addCell(row, u.role);
        addCell(row, u.district || "");
        addCell(row, u.isActive ? "Active" : "Deactivated");

        const action = document.createElement("td");

    
        action.appendChild(
            makeButton("Edit", "", () => startEdit(u))
        );

        // An admin can't deactivate their own account
        if (u.id !== session.userId) {
            action.appendChild(u.isActive
                ? makeButton("Deactivate", "danger", () => setStatus(u.id, false))
                : makeButton("Activate", "", () => setStatus(u.id, true)));
        }

        row.appendChild(action);
        body.appendChild(row);
    }
}

    async function loadUsers() {
        try {
            const result = await apiFetch(API.admin, "/api/users");
            if (!result.ok) {
                showMessage("Could not load the users.", false);
                return;
            }
            allUsers = result.data;
            renderSummary();
            renderUsers();
        } catch {
            showMessage("Cannot reach the server. Is AdminApi running?", false);
        }
    }

    async function setStatus(id, isActive) {
        try {
            const result = await apiFetch(API.admin, "/api/users/" + id + "/status", {
                method: "PUT",
                body: JSON.stringify({ isActive })
            });

            if (result.ok) {
                showMessage("Account " + (isActive ? "activated." : "deactivated."), true);
                await loadUsers();
            } else {
                showMessage((result.data && result.data.message) || "Could not update the account.", false);
            }
        } catch {
            showMessage("Cannot reach the server. Is AdminApi running?", false);
        }
    }

    form.addEventListener("submit", async (e) => {
        e.preventDefault();
        showMessage("", false);

        const payload = {
            fullName: document.getElementById("staff-name").value,
            email: document.getElementById("staff-email").value,
            password: document.getElementById("staff-password").value,
            role: document.getElementById("staff-role").value,
            district: document.getElementById("staff-district").value || null
        };

        try {
            const result = await apiFetch(API.admin, "/api/users", {
                method: "POST",
                body: JSON.stringify(payload)
            });

            if (result.ok) {
                form.reset();
                showMessage(payload.role + " account created for " + payload.email + ".", true);
                await loadUsers();
            } else {
                showMessage((result.data && result.data.message)
                    || "Could not create the account. Please check the details.", false);
            }
        } catch {
            showMessage("Cannot reach the server. Is AdminApi running?", false);
        }
    });
    function startEdit(u) {
    editId.value = u.id;
    editName.value = u.fullName;
    editEmail.value = u.email;
    originalDistrict = u.district || "";
    editDistrict.value = u.district || "";

    editDistrict.disabled = u.role === "Admin";
    editDistrict.required = u.role !== "Admin";

    editForm.classList.remove("hidden");
    editForm.scrollIntoView({ behavior: "smooth" });
    }

    function resetEditForm() {
        editForm.reset();
        editId.value = "";
        editForm.classList.add("hidden");
    }

    editCancel.addEventListener("click", resetEditForm);

    editForm.addEventListener("submit", async (e) => {
        e.preventDefault();

        const payload = {
            fullName: editName.value.trim(),
            email: editEmail.value.trim(),
            district: editDistrict.disabled
                ? null
                : editDistrict.value.trim()
        };
        if (!editDistrict.disabled &&
            originalDistrict !== editDistrict.value) {

            const confirmed = confirm(
            "Changing the district may affect regional requests " +
            "and officer assignments. Do you want to continue?"
            );

        if (!confirmed) return;
    }

        try {
            const result = await apiFetch(
                API.admin,
                "/api/users/" + editId.value,
                {
                    method: "PUT",
                    body: JSON.stringify(payload)
                }
            );

            if (result.ok) {
                showMessage("User details updated.", true);
                resetEditForm();
                await loadUsers();
            } else {
                showMessage(
                    (result.data && result.data.message)
                    || "Could not update user details.",
                    false
                );
            }
        } catch {
            showMessage("Cannot reach AdminApi.", false);
        }
    });
    filter.addEventListener("change", renderUsers);

    loadUsers();
    const staffRoleSelect = document.getElementById("staff-role");
    const staffDistrictSelect = document.getElementById("staff-district");

    function updateStaffDistrict() {
        const isAdmin = staffRoleSelect.value === "Admin";

        staffDistrictSelect.disabled = isAdmin;
        staffDistrictSelect.required = !isAdmin;

        if (isAdmin) {
            staffDistrictSelect.value = "";
        }
    }

    staffRoleSelect.addEventListener("change", updateStaffDistrict);

    updateStaffDistrict();

    document.getElementById("staff-form").addEventListener("reset", () => {
        setTimeout(updateStaffDistrict, 0);
    });
})();