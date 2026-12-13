(function () {
    const session = getSession();
    if (!session || session.role !== "Admin") return;

    const message = document.getElementById("analytics-message");
    const cardsBox = document.getElementById("analytics-cards");
    const ordersMessage = document.getElementById("orders-admin-message");
    const ordersBody = document.getElementById("orders-admin-body");

    function addCard(label, value) {
        const card = document.createElement("div");
        card.className = "card";

        const number = document.createElement("strong");
        number.textContent = value;

        const text = document.createElement("span");
        text.textContent = label;

        card.append(number, text);
        cardsBox.appendChild(card);
    }

    
    function renderBars(id, items) {
        const box = document.getElementById(id);
        box.replaceChildren();

        if (items.length === 0) {
            const note = document.createElement("p");
            note.className = "muted";
            note.textContent = "No data yet.";
            box.appendChild(note);
            return;
        }

        const max = Math.max(...items.map(i => i.count), 1);

        for (const item of items) {
            const row = document.createElement("div");
            row.className = "bar-row";

            const label = document.createElement("span");
            label.className = "bar-label";
            label.textContent = item.label;

            const track = document.createElement("div");
            track.className = "bar-track";

            const fill = document.createElement("div");
            fill.className = "bar-fill";
            fill.style.width = (item.count / max * 100) + "%";

            track.appendChild(fill);

            const value = document.createElement("span");
            value.className = "bar-value";
            value.textContent = item.count;

            row.append(label, track, value);
            box.appendChild(row);
        }
    }

    async function loadAnalytics() {
        cardsBox.replaceChildren();
        uiMessage(message, "", false);

        try {
            const [summary, users] = await Promise.all([
                apiFetch(API.farmer, "/api/reports/summary"),
                apiFetch(API.admin, "/api/users")
            ]);

            if (summary.ok) {
                const s = summary.data;

                addCard("Supply requests", s.totalRequests);
                addCard("Orders", s.totalOrders);
                addCard("Order value (LKR)", formatPrice(s.totalOrderValue));
                addCard("Crops on sale", s.cropsAvailable);

                renderBars("chart-status", s.requestsByStatus);
                renderBars("chart-district", s.cropsByDistrict);

            } else {
                uiMessage(
                    message,
                    "Could not load the platform figures. Is FarmerApi running?",
                    false
                );
            }

            if (users.ok) {
                const roles = ["Farmer", "Supplier", "Officer", "Admin"];

                renderBars("chart-roles", roles.map(r => ({
                    label: r,
                    count: users.data.filter(u => u.role === r).length
                })));
            }
        } catch {
            uiMessage(
                message,
                "Cannot reach the server. Are AdminApi and FarmerApi running?",
                false
            );
        }
    }

    function addUserCell(row, user, id, role) {
        const td = document.createElement("td");

        const name = document.createElement("div");
        name.textContent = user ? user.fullName : role + " " + id;

        const idText = document.createElement("small");
        idText.className = "order-user-id";
        idText.textContent = "ID: " + id;

        td.append(name, idText);
        row.appendChild(td);
    }

    async function loadOrders() {
        try {
            const [result, users] = await Promise.all([
                apiFetch(API.farmer, "/api/reports/orders"),
                apiFetch(API.admin, "/api/users")
            ]);

            ordersBody.replaceChildren();

            if (!result.ok) {
                uiMessage(
                    ordersMessage,
                    "Could not load the orders. Is FarmerApi running?",
                    false
                );
                return;
            }

            uiMessage(ordersMessage, "", false);

            const allUsers = users.ok ? users.data : [];

            if (result.data.length === 0) {
                uiEmptyRow(ordersBody, 7, "No orders yet.");
                return;
            }

            for (const o of result.data) {
                const row = document.createElement("tr");

                const farmer = allUsers.find(u =>
                    u.id === o.farmerId && u.role === "Farmer");

                const supplier = allUsers.find(u =>
                    u.id === o.supplierId && u.role === "Supplier");

                uiCell(row, o.id);
                uiCell(row, o.supplyRequestId);

                addUserCell(row, farmer, o.farmerId, "Farmer");
                addUserCell(row, supplier, o.supplierId, "Supplier");

                uiCell(row, formatPrice(o.agreedPrice));
                uiCell(row, o.status);
                uiCell(row, uiDateTime(o.confirmedAt));

                ordersBody.appendChild(row);
            }
        } catch {
            uiMessage(
                ordersMessage,
                "Cannot reach the server. Are AdminApi and FarmerApi running?",
                false
            );
        }
    }

    // Refresh the figures each time one of these pages is opened
    document.querySelectorAll("#nav .nav-item").forEach(button => {
        if (button.textContent === "Analytics") {
            button.addEventListener("click", loadAnalytics);
        }

        if (button.textContent === "Orders") {
            button.addEventListener("click", loadOrders);
        }
    });

    loadAnalytics();
    loadOrders();
})();