(function () {
    const session = getSession();
    if (!session || session.role !== "Farmer") return;

    const form = document.getElementById("request-form");
    const message = document.getElementById("request-message");
    const requestsBody = document.getElementById("requests-body");

    const quotesPanel = document.getElementById("quotes-panel");
    const quotesTitle = document.getElementById("quotes-title");
    const quotesBody = document.getElementById("quotes-body");
    const quotesMessage = document.getElementById("farmer-quotes-message");

    const advicePanel = document.getElementById("advice-panel");
    const adviceTitle = document.getElementById("advice-title");
    const adviceList = document.getElementById("advice-list");
    const adviceMessage = document.getElementById("advice-message");

    const ordersBody = document.getElementById("orders-body");

    
    document.getElementById("farmer-quotes-close")
        .addEventListener("click", () => quotesPanel.close());

    
    document.getElementById("advice-close")
        .addEventListener("click", () => advicePanel.close());

    
    document.getElementById("req-date").min =
        new Date().toISOString().split("T")[0];

    function showMessage(text, ok) {
        message.className = ok ? "success" : "error";
        message.textContent = text;
    }

    function showQuotesMessage(text) {
        quotesMessage.className = "error";
        quotesMessage.textContent = text;
    }

    
    function addCell(row, text) {
        const td = document.createElement("td");
        td.textContent = text;
        row.appendChild(td);
        return td;
    }

    function addEmptyRow(body, columns, text) {
        const row = document.createElement("tr");
        const td = document.createElement("td");

        td.colSpan = columns;
        td.textContent = text;

        row.appendChild(td);
        body.appendChild(row);
    }

    function makeButton(label, onClick) {
        const button = document.createElement("button");

        button.type = "button";
        button.className = "btn small";
        button.textContent = label;
        button.addEventListener("click", onClick);

        return button;
    }

    
    async function loadRequests() {
        const result = await apiFetch(
            API.farmer,
            "/api/supply-requests"
        );

        requestsBody.replaceChildren();

        if (!result.ok) {
            showMessage("Could not load your requests.", false);
            return;
        }

        if (result.data.length === 0) {
            addEmptyRow(requestsBody, 8, "No requests yet.");
            return;
        }

        for (const r of result.data) {
            const row = document.createElement("tr");

            addCell(row, r.id);
            addCell(row, r.itemName);
            addCell(row, r.quantity);
            addCell(row, r.deliveryDistrict || "-");
            addCell(row, r.deliveryLocation);

            addCell(
                row,
                uiDate(r.preferredDate)
            );

            addCell(row, r.status);

            const action = document.createElement("td");
            action.className = "request-actions";

            
            if (r.status === "Approved") {
                action.appendChild(
                    makeButton(
                        "View quotations",
                        () => loadQuotations(r)
                    )
                );
            }

            
            if (r.status === "Rejected") {
                action.appendChild(
                    makeButton(
                        "Rejection reason",
                        () => loadRejection(r)
                    )
                );
            }

            action.appendChild(
                makeButton(
                    "Officer advice",
                    () => loadAdvice(r)
                )
            );

            row.appendChild(action);
            requestsBody.appendChild(row);
        }
    }

    
    async function loadRejection(request) {
        adviceTitle.textContent =
            "Rejection reason for request " +
            request.id + " (" + request.itemName + ")";

        if (quotesPanel.open) {
            quotesPanel.close();
        }

        adviceList.replaceChildren();
        adviceMessage.textContent = "";

        if (!advicePanel.open) {
            advicePanel.showModal();
        }

        try {
            const result = await apiFetch(
                API.officer,
                "/api/officer/verifications/request/" +
                request.id + "/rejection"
            );

            if (!result.ok) {
                adviceMessage.textContent =
                    "Could not load the rejection reason.";
                return;
            }

            const li = document.createElement("li");

            li.textContent = result.data.remarks ||
                "No rejection reason was provided.";

            adviceList.appendChild(li);

        } catch {
            adviceMessage.textContent =
                "Cannot reach the server. Is OfficerApi running?";
        }
    }

    
    async function loadAdvice(request) {
        adviceTitle.textContent =
            "Officer advice for request " +
            request.id + " (" + request.itemName + ")";

        if (quotesPanel.open) {
            quotesPanel.close();
        }

        adviceList.replaceChildren();
        adviceMessage.textContent = "";

        if (!advicePanel.open) {
            advicePanel.showModal();
        }

        try {
            const result = await apiFetch(
                API.officer,
                "/api/recommendations/request/" + request.id
            );

            if (!result.ok) {
                adviceMessage.textContent =
                    "Could not load the officer's advice.";
                return;
            }

            if (result.data.length === 0) {
                const li = document.createElement("li");

                li.textContent =
                    "No advice has been given for this request yet.";

                adviceList.appendChild(li);
                return;
            }

            for (const a of result.data) {
                const li = document.createElement("li");

                li.textContent =
                    a.message + " (" +
                    uiDate(a.createdAt) +
                    ")";

                adviceList.appendChild(li);
            }

        } catch {
            adviceMessage.textContent =
                "Cannot reach the server. Is OfficerApi running?";
        }
    }

    
    async function loadQuotations(request) {
        quotesTitle.textContent =
            "Quotations for request " +
            request.id + " (" + request.itemName + ")";

        if (advicePanel.open) {
            advicePanel.close();
        }

        quotesBody.replaceChildren();
        quotesMessage.textContent = "";

        if (!quotesPanel.open) {
            quotesPanel.showModal();
        }

        try {
            const result = await apiFetch(
                API.supplier,
                "/api/quotations/request/" + request.id
            );

            if (!result.ok) {
                showQuotesMessage(
                    "Could not load the quotations."
                );
                return;
            }

            const open = result.data.filter(
                q => q.status === "Submitted"
            );

            if (open.length === 0) {
                addEmptyRow(
                    quotesBody,
                    8,
                    "No quotations yet."
                );
                return;
            }

            
            const lowest = Math.min(
                ...open.map(q => q.totalPrice)
            );

            for (const q of open) {
                const row = document.createElement("tr");

                const supplierCell = addCell(
                    row,
                    q.supplierName
                        ? q.supplierName +
                          " (ID: " + q.supplierId + ")"
                        : "Supplier " + q.supplierId
                );

                if (q.totalPrice === lowest && open.length > 1) {
                    const tag = document.createElement("span");

                    tag.className = "tag";
                    tag.textContent = "Lowest price";

                    supplierCell.appendChild(tag);
                }

                addCell(row, formatPrice(q.unitPrice));
                addCell(row, formatPrice(q.totalPrice));
                addCell(row, q.stockQuantity);
                addCell(row, q.deliveryDays);
                addCell(row, q.notes || "");
                addCell(row, q.status);

                const action = document.createElement("td");

                action.appendChild(
                    makeButton(
                        "Confirm order",
                        () => confirmOrder(request.id, q.id)
                    )
                );

                row.appendChild(action);
                quotesBody.appendChild(row);
            }

        } catch {
            showQuotesMessage(
                "Cannot reach the server. Is SupplierApi running?"
            );
        }
    }

    
    async function confirmOrder(requestId, quotationId) {
        try {
            const result = await apiFetch(
                API.farmer,
                "/api/orders/confirm",
                {
                    method: "POST",
                    body: JSON.stringify({
                        supplyRequestId: requestId,
                        quotationId
                    })
                }
            );

            if (result.ok) {
                quotesPanel.close();

                showMessage(
                    "Order confirmed. The supplier will schedule the delivery.",
                    true
                );

                await refresh();

            } else {
                showQuotesMessage(
                    (result.data && result.data.message)
                    || "Could not confirm the order."
                );
            }

        } catch {
            showQuotesMessage(
                "Cannot reach the server. Are FarmerApi and SupplierApi running?"
            );
        }
    }

    
    async function loadOrders() {
        const result = await apiFetch(
            API.farmer,
            "/api/orders"
        );

        ordersBody.replaceChildren();

        if (!result.ok) return;

        if (result.data.length === 0) {
            addEmptyRow(
                ordersBody,
                8,
                "No orders yet."
            );
            return;
        }

        for (const o of result.data) {
            const row = document.createElement("tr");

            addCell(row, o.id);
            addCell(row, o.supplyRequestId);

            addCell(
                row,
                o.supplierName
                    ? o.supplierName +
                      " (ID: " + o.supplierId + ")"
                    : "Supplier " + o.supplierId
            );

            addCell(row, formatPrice(o.agreedPrice));
            addCell(row, o.status);

            addCell(
                row,
                o.deliveryStatus || "Not available"
            );

            let when = "";

            if (o.deliveredAt) {
                when = "Delivered " +
                    uiDate(o.deliveredAt);

            } else if (o.expectedDate) {
                when = "Expected " +
                    uiDate(o.expectedDate);
            }

            addCell(row, when);

            addCell(
                row,
                uiDateTime(o.confirmedAt)
            );

            ordersBody.appendChild(row);
        }
    }

    
    async function refresh() {
        try {
            await Promise.all([
                loadRequests(),
                loadOrders()
            ]);

        } catch {
            showMessage(
                "Cannot reach the server. Is FarmerApi running?",
                false
            );
        }
    }

    
    form.addEventListener("submit", async (e) => {
        e.preventDefault();

        showMessage("", false);

        const payload = {
            itemName:
                document.getElementById("req-item").value,

            quantity:
                Number(document.getElementById("req-qty").value),

            deliveryDistrict:
                document.getElementById("req-district").value,

            deliveryLocation:
                document.getElementById("req-location").value,

            preferredDate:
                document.getElementById("req-date").value +
                "T00:00:00"
        };

        try {
            const result = await apiFetch(
                API.farmer,
                "/api/supply-requests",
                {
                    method: "POST",
                    body: JSON.stringify(payload)
                }
            );

            if (result.ok) {
                form.reset();

                showMessage(
                    "Request sent. Waiting for supplier quotations.",
                    true
                );

                await loadRequests();

            } else {
                showMessage(
                    (result.data && result.data.message)
                    || "Could not send the request. Please check the details.",
                    false
                );
            }

        } catch {
            showMessage(
                "Cannot reach the server. Is FarmerApi running?",
                false
            );
        }
    });

    refresh();
})();