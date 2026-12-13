(function () {
    const session = getSession();
    if (!session || session.role !== "Supplier") return;

    
    const form = document.getElementById("inv-form");
    const message = document.getElementById("inv-message");
    const body = document.getElementById("inv-body");
    const idField = document.getElementById("inv-id");
    const submitButton = document.getElementById("inv-submit");
    const cancelButton = document.getElementById("inv-cancel");

    function resetForm() {
        form.reset();
        idField.value = "";
        cancelButton.classList.add("hidden");
        submitButton.textContent = "Add item";
    }

    function startEdit(i) {
        idField.value = i.id;
        document.getElementById("inv-name").value = i.itemName;
        document.getElementById("inv-category").value = i.category;
        document.getElementById("inv-unit").value = i.unit;
        document.getElementById("inv-qty").value = i.quantityAvailable;
        document.getElementById("inv-price").value = i.unitPrice;
        cancelButton.classList.remove("hidden");
        submitButton.textContent = "Save changes";
        form.scrollIntoView({ behavior: "smooth" });
    }

    async function remove(i) {
        if (!confirm("Delete " + i.itemName + " from your inventory?")) return;

        try {
            const result = await apiFetch(API.supplier, "/api/inventory/" + i.id, { method: "DELETE" });
            if (result.ok) {
                uiMessage(message, "Item deleted.", true);
                await loadInventory();
            } else {
                uiMessage(message, "Could not delete the item.", false);
            }
        } catch {
            uiMessage(message, "Cannot reach the server. Is SupplierApi running?", false);
        }
    }

    async function loadInventory() {
        try {
            const result = await apiFetch(API.supplier, "/api/inventory");
            body.replaceChildren();

            if (!result.ok) {
                uiMessage(message, "Could not load your inventory.", false);
                return;
            }
            if (result.data.length === 0) {
                uiEmptyRow(body, 7, "No items yet.");
                return;
            }

            for (const i of result.data) {
                const row = document.createElement("tr");
                uiCell(row, i.itemName);
                uiCell(row, i.category);
                uiCell(row, i.unit);
                uiCell(row, i.quantityAvailable);
                uiCell(row, formatPrice(i.unitPrice));
                uiCell(row, uiDate(i.updatedAt));

                const action = document.createElement("td");
                action.appendChild(uiButton("Edit", "", () => startEdit(i)));
                action.appendChild(uiButton("Delete", "danger", () => remove(i)));
                row.appendChild(action);

                body.appendChild(row);
            }
        } catch {
            uiMessage(message, "Cannot reach the server. Is SupplierApi running?", false);
        }
    }

    form.addEventListener("submit", async (e) => {
        e.preventDefault();
        uiMessage(message, "", false);

        const editing = idField.value !== "";
        const payload = {
            itemName: document.getElementById("inv-name").value,
            category: document.getElementById("inv-category").value,
            unit: document.getElementById("inv-unit").value,
            quantityAvailable: Number(document.getElementById("inv-qty").value),
            unitPrice: Number(document.getElementById("inv-price").value)
        };

        try {
            const result = await apiFetch(
                API.supplier,
                editing ? "/api/inventory/" + idField.value : "/api/inventory",
                { method: editing ? "PUT" : "POST", body: JSON.stringify(payload) });

            if (result.ok) {
                uiMessage(message, editing ? "Item updated." : "Item added.", true);
                resetForm();
                await loadInventory();
            } else {
                uiMessage(message, (result.data && result.data.message)
                    || "Could not save the item. Please check the details.", false);
            }
        } catch {
            uiMessage(message, "Cannot reach the server. Is SupplierApi running?", false);
        }
    });

    cancelButton.addEventListener("click", resetForm);

    //  Browse crops (from FarmerApi) 
    const browseMessage = document.getElementById("browse-message");
    const browseBody = document.getElementById("browse-body");

    async function browse() {
        const params = new URLSearchParams();
        const district = document.getElementById("browse-district").value.trim();
        const crop = document.getElementById("browse-crop").value.trim();
        if (district) params.set("district", district);
        if (crop) params.set("cropName", crop);

        try {
            const query = params.toString();
            const result = await apiFetch(API.farmer, "/api/crop-listings" + (query ? "?" + query : ""));
            browseBody.replaceChildren();

            if (!result.ok) {
                uiMessage(browseMessage, "Could not load the crops.", false);
                return;
            }
            uiMessage(browseMessage, "", false);

            if (result.data.length === 0) {
                uiEmptyRow(browseBody, 8, "No crops match your search.");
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
                uiCell(row, c.farmerName || "Farmer " + c.farmerId);
                uiCell(row, c.farmerEmail || "Not available");
                browseBody.appendChild(row);
            }
        } catch {
            uiMessage(browseMessage, "Cannot reach the server. Is FarmerApi running?", false);
        }
    }

    document.getElementById("browse-form").addEventListener("submit", event => {
        event.preventDefault();
        browse();
    });

    loadInventory();
    browse();
})();