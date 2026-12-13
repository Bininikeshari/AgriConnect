(function () {
    const session = getSession();
    if (!session || session.role !== "Officer") return;

    const message = document.getElementById("officer-message");
    const pendingBody = document.getElementById("pending-body");
    const decidedBody = document.getElementById("decided-body");
    const quotationDialog = document.getElementById("quotation-dialog");
    const quotationTitle = document.getElementById("quotation-dialog-title");
    const quotationBody = document.getElementById("quotation-dialog-body");

    document.getElementById("quotation-dialog-close")
        .addEventListener("click", () => quotationDialog.close());

    function viewQuotations(request, quotations) {
        quotationTitle.textContent =
            "Quotations - Request #" + request.id + " (" + request.itemName + ")";

        quotationBody.replaceChildren();

        for (const q of quotations) {
            const row = document.createElement("tr");

            addCell(row, q.supplierName
                ? q.supplierName + " (ID: " + q.supplierId + ")"
                : "Supplier #" + q.supplierId);

            addCell(row, formatPrice(q.unitPrice));
            addCell(row, formatPrice(q.totalPrice));
            addCell(row, q.stockQuantity);
            addCell(row, q.deliveryDays + " days");
            addCell(row, q.status);

            quotationBody.appendChild(row);
        }

        quotationDialog.showModal();
    }

    function showMessage(text, ok) {
        message.className = ok ? "success" : "error";
        message.textContent = text;
    }

    
    function addCell(row, text) {
        const td = document.createElement("td");
        td.textContent = text;
        row.appendChild(td);
    }

    function addEmptyRow(body, columns, text) {
        const row = document.createElement("tr");
        const td = document.createElement("td");
        td.colSpan = columns;
        td.textContent = text;
        row.appendChild(td);
        body.appendChild(row);
    }

    function makeButton(label, className, onClick) {
        const button = document.createElement("button");
        button.type = "button";
        button.className = "btn small " + className;
        button.textContent = label;
        button.addEventListener("click", onClick);
        return button;
    }

    async function decide(requestId, decision, remarks) {
        try {
            const result = await apiFetch(API.officer, "/api/officer/verifications", {
                method: "POST",
                body: JSON.stringify({
                    supplyRequestId: requestId,
                    decision,
                    remarks: remarks || null
                })
            });

            if (result.ok) {
                showMessage(
                    "Request " + requestId + " " + decision.toLowerCase() + ".",
                    true
                );

                await refresh();
            } else {
                showMessage(
                    (result.data && result.data.message)
                    || "Could not save the decision.",
                    false
                );
            }
        } catch {
            showMessage(
                "Cannot reach the server. Are OfficerApi, FarmerApi and SupplierApi running?",
                false
            );
        }
    }

    async function loadPending() {
        const result = await apiFetch(API.officer, "/api/officer/pending");
        pendingBody.replaceChildren();

        if (!result.ok) {
            showMessage(
                (result.data && result.data.message)
                || "Could not load pending requests.",
                false
            );
            return;
        }

        if (result.data.length === 0) {
            addEmptyRow(pendingBody, 9, "No requests waiting for review.");
            return;
        }

        for (const r of result.data) {
            const row = document.createElement("tr");

            addCell(row, r.id);
            addCell(row, r.farmerName
                ? `${r.farmerName} (ID: ${r.farmerId})`
                : `Farmer ${r.farmerId}`);
            addCell(row, r.itemName);
            addCell(row, r.quantity);
            addCell(row, r.deliveryLocation);
            addCell(row, uiDate(r.preferredDate));

            const quotationCell = document.createElement("td");
            let hasValidQuotation = false;

            try {
                const result = await apiFetch(
                    API.officer,
                    "/api/officer/pending/" + r.id + "/quotations"
                );

                if (!result.ok) {
                    quotationCell.textContent = "Could not load quotations.";
                } else if (result.data.length === 0) {
                    quotationCell.textContent = "Waiting for supplier quotations.";
                } else {
                    const quotations = result.data;

                    hasValidQuotation = quotations.some(q =>
                        q.status === "Submitted" &&
                        q.stockQuantity >= r.quantity &&
                        q.unitPrice > 0 &&
                        q.deliveryDays > 0
                    );

                    const viewButton = makeButton(
                        "View Quotations (" + quotations.length + ")",
                        "",
                        () => viewQuotations(r, quotations)
                    );

                    quotationCell.appendChild(viewButton);
                }
            } catch {
                quotationCell.textContent = "Quotation service unavailable.";
            }

            row.appendChild(quotationCell);

            const remarks = document.createElement("input");
            remarks.placeholder = "Optional";
            remarks.maxLength = 500;

            const remarksCell = document.createElement("td");
            remarksCell.appendChild(remarks);
            row.appendChild(remarksCell);

            const actions = document.createElement("td");
            actions.className = "officer-actions";

            const approveButton = makeButton(
                "Approve", "",
                () => decide(r.id, "Approved", remarks.value)
            );

            const rejectButton = makeButton(
                "Reject", "danger",
                () => decide(r.id, "Rejected", remarks.value)
            );

            approveButton.disabled = !hasValidQuotation;
            rejectButton.disabled = !hasValidQuotation;

            actions.appendChild(approveButton);
            actions.appendChild(rejectButton);

            row.appendChild(actions);
            pendingBody.appendChild(row);
        }
    }

    async function loadDecided() {
        const result = await apiFetch(API.officer, "/api/officer/verifications");
        decidedBody.replaceChildren();

        if (!result.ok) return;

        if (result.data.length === 0) {
            addEmptyRow(decidedBody, 4, "No decisions yet.");
            return;
        }

        for (const v of result.data) {
            const row = document.createElement("tr");

            addCell(row, v.supplyRequestId);
            addCell(row, v.decision);
            addCell(row, v.remarks || "");
            addCell(row, uiDateTime(v.decidedAt));

            decidedBody.appendChild(row);
        }
    }

    async function refresh() {
        try {
            await Promise.all([
                loadPending(),
                loadDecided()
            ]);
        } catch {
            showMessage(
                "Cannot reach the server. Is OfficerApi running?",
                false
            );
        }
    }

    refresh();
})();