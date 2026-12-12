(function () {
    const session = getSession();
    if (!session || session.role !== "Admin") return;

    const box = document.getElementById("overview");

    function addCard(label, value) {
        const card = document.createElement("div");
        card.className = "card";

        const number = document.createElement("strong");
        number.textContent = value;

        const text = document.createElement("span");
        text.textContent = label;

        card.append(number, text);
        box.appendChild(card);
    }

    async function load() {
        box.replaceChildren();

        try {
            const [requests, crops] = await Promise.all([
                apiFetch(API.farmer, "/api/supply-requests/review"),
                apiFetch(API.farmer, "/api/crop-listings")
            ]);
            if (!requests.ok || !crops.ok) throw new Error("unavailable");

            const count = status => requests.data.filter(r => r.status === status).length;
            addCard("Supply requests", requests.data.length);
            addCard("Pending review", count("Pending"));
            addCard("Approved", count("Approved"));
            addCard("Rejected", count("Rejected"));
            addCard("Confirmed orders", count("Confirmed"));
            addCard("Crops on sale", crops.data.length);
        } catch {
            const note = document.createElement("p");
            note.className = "error";
            note.textContent = "Overview unavailable. Is FarmerApi running?";
            box.appendChild(note);
        }
    }

    load();
})();