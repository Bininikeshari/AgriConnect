(function () {
    const session = getSession();
    if (!session) return;

    const boxIds = {
        Farmer: "farmer-overview",
        Supplier: "supplier-overview",
        Officer: "officer-overview"
    };

    const box = document.getElementById(boxIds[session.role]);
    if (!box) return;

    function addCard(label, value) {
        const card = document.createElement("div");
        card.className = "card";

        const number = document.createElement("strong");
        number.textContent = value === null ? "–" : value;

        const text = document.createElement("span");
        text.textContent = label;

        card.append(number, text);
        box.appendChild(card);
    }

    
    async function get(base, path) {
        try {
            const result = await apiFetch(base, path);
            return result.ok ? result.data : null;
        } catch {
            return null;
        }
    }

    const count = (items, field, value) =>
        items.filter(i => i[field] === value).length;

    async function farmerCards() {
        const [requests, crops] = await Promise.all([
            get(API.farmer, "/api/supply-requests"),
            get(API.farmer, "/api/crop-listings/mine")
        ]);

        addCard("Supply requests",
            requests ? requests.length : null);

        addCard("Waiting for review",
            requests ? count(requests, "status", "Pending") : null);

        addCard("Approved, awaiting your order",
            requests ? count(requests, "status", "Approved") : null);

        addCard("Confirmed",
            requests ? count(requests, "status", "Confirmed") : null);

        addCard("Rejected",
            requests ? count(requests, "status", "Rejected") : null);

        addCard("Crops on sale",
            crops ? count(crops, "status", "Available") : null);

        return [requests, crops];
    }

    async function supplierCards() {
        const [pending, mine, deliveries, inventory] = await Promise.all([
            get(API.farmer, "/api/supply-requests/review?status=Pending"),
            get(API.supplier, "/api/quotations/mine"),
            get(API.supplier, "/api/deliveries"),
            get(API.supplier, "/api/inventory")
        ]);

        const open = pending && mine
            ? pending.filter(r =>
                !mine.some(q => q.supplyRequestId === r.id)
            ).length
            : null;

        addCard("Open for quotation", open);

        addCard("Quotations sent",
            mine ? mine.length : null);

        addCard("Quotations accepted",
            mine ? count(mine, "status", "Accepted") : null);

        addCard("Deliveries in progress",
            deliveries
                ? count(deliveries, "status", "Scheduled") +
                  count(deliveries, "status", "InTransit")
                : null);

        addCard("Delivered",
            deliveries ? count(deliveries, "status", "Delivered") : null);

        addCard("Inventory items",
            inventory ? inventory.length : null);

        return [pending, mine, deliveries, inventory];
    }

    async function officerCards() {
        const [pending, decisions, recommendations, flags] =
            await Promise.all([
                get(API.officer, "/api/officer/pending"),
                get(API.officer, "/api/officer/verifications"),
                get(API.officer, "/api/recommendations/mine"),
                get(API.officer, "/api/compliance/flags?status=Open")
            ]);

        addCard("Waiting for review",
            pending ? pending.length : null);

        addCard("Approved by me",
            decisions ? count(decisions, "decision", "Approved") : null);

        addCard("Rejected by me",
            decisions ? count(decisions, "decision", "Rejected") : null);

        addCard("Recommendations sent",
            recommendations ? recommendations.length : null);

        addCard("Open compliance flags",
            flags ? flags.length : null);

        return [pending, decisions, recommendations, flags];
    }

    let loading = false;

    async function load() {
        if (loading) return;

        loading = true;
        box.replaceChildren();

        try {
            const loaders = {
                Farmer: farmerCards,
                Supplier: supplierCards,
                Officer: officerCards
            };

            const results = await loaders[session.role]();

            if (results.some(r => r === null)) {
                const note = document.createElement("p");
                note.className = "muted";

                note.textContent =
                    "Some figures are unavailable. Check that all services are running.";

                box.appendChild(note);
            }
        } finally {
            loading = false;
        }
    }

    
    const firstLink = document.querySelector("#nav .nav-item");

    if (firstLink) {
        firstLink.addEventListener("click", load);
    }

    load();
})();