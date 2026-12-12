(function () {
    const session = getSession();
    if (!session || session.role !== "Farmer") return;

    const form = document.getElementById("crop-form");
    const message = document.getElementById("crop-message");
    const body = document.getElementById("crops-body");
    const idField = document.getElementById("crop-id");
    const statusLabel = document.getElementById("crop-status-label");
    const submitButton = document.getElementById("crop-submit");
    const cancelButton = document.getElementById("crop-cancel");

    function resetForm() {
        form.reset();
        idField.value = "";
        statusLabel.classList.add("hidden");
        cancelButton.classList.add("hidden");
        submitButton.textContent = "Add listing";
    }

    function startEdit(c) {
        idField.value = c.id;
        document.getElementById("crop-name").value = c.cropName;
        document.getElementById("crop-qty").value = c.quantityKg;
        document.getElementById("crop-price").value = c.pricePerKg;
        document.getElementById("crop-district").value = c.district;
        document.getElementById("crop-harvest").value = c.harvestDate.split("T")[0];
        document.getElementById("crop-status").value = c.status;
        statusLabel.classList.remove("hidden");
        cancelButton.classList.remove("hidden");
        submitButton.textContent = "Save changes";
        form.scrollIntoView({ behavior: "smooth" });
    }

    async function remove(c) {
        if (!confirm("Delete the listing for " + c.cropName.trim() + "?")) return;

        try {
            const result = await apiFetch(API.farmer, "/api/crop-listings/" + c.id, { method: "DELETE" });
            if (result.ok) {
                uiMessage(message, "Listing deleted.", true);
                await load();
            } else {
                uiMessage(message, "Could not delete the listing.", false);
            }
        } catch {
            uiMessage(message, "Cannot reach the server. Is FarmerApi running?", false);
        }
    }

    async function load() {
        try {
            const result = await apiFetch(API.farmer, "/api/crop-listings/mine");
            body.replaceChildren();

            if (!result.ok) {
                uiMessage(message, "Could not load your listings.", false);
                return;
            }
            if (result.data.length === 0) {
                uiEmptyRow(body, 8, "No listings yet.");
                return;
            }

            for (const c of result.data) {
                const row = document.createElement("tr");
                uiCell(row, c.id);
                uiCell(row, c.cropName);
                uiCell(row, c.quantityKg);
                uiCell(row, formatPrice(c.pricePerKg));
                uiCell(row, c.district);
                uiCell(row, uiDate(c.harvestDate));
                uiCell(row, c.status);

                const action = document.createElement("td");
                action.appendChild(uiButton("Edit", "", () => startEdit(c)));
                action.appendChild(uiButton("Delete", "danger", () => remove(c)));
                row.appendChild(action);

                body.appendChild(row);
            }
        } catch {
            uiMessage(message, "Cannot reach the server. Is FarmerApi running?", false);
        }
    }

    form.addEventListener("submit", async (e) => {
        e.preventDefault();
        uiMessage(message, "", false);

        const editing = idField.value !== "";
        const payload = {
            cropName: document.getElementById("crop-name").value,
            quantityKg: Number(document.getElementById("crop-qty").value),
            pricePerKg: Number(document.getElementById("crop-price").value),
            district: document.getElementById("crop-district").value,
            harvestDate: document.getElementById("crop-harvest").value + "T00:00:00"
        };
        if (editing) payload.status = document.getElementById("crop-status").value;

        try {
            const result = await apiFetch(
                API.farmer,
                editing ? "/api/crop-listings/" + idField.value : "/api/crop-listings",
                { method: editing ? "PUT" : "POST", body: JSON.stringify(payload) });

            if (result.ok) {
                uiMessage(message, editing ? "Listing updated." : "Listing added.", true);
                resetForm();
                await load();
            } else {
                uiMessage(message, (result.data && result.data.message)
                    || "Could not save the listing. Please check the details.", false);
            }
        } catch {
            uiMessage(message, "Cannot reach the server. Is FarmerApi running?", false);
        }
    });

    cancelButton.addEventListener("click", resetForm);

    load();
})();