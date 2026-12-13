(function () {
    const session = getSession();
    if (!session || session.role !== "Supplier") return;

    const message = document.getElementById("supplier-message");
    const openBody = document.getElementById("open-body");
    const quotesBody = document.getElementById("my-quotes-body");
    const deliveriesBody = document.getElementById("deliveries-body");

    function showMessage(text, ok) {
        message.className = ok ? "success" : "error";
        message.textContent = text;
    }

    // textContent keeps anything a user typed
    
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

    function makeNumberInput(placeholder, min, step) {
        const input = document.createElement("input");

        input.type = "number";
        input.placeholder = placeholder;
        input.min = min;
        input.step = step;

        return input;
    }

    async function sendQuotation(
        requestId, unitPrice, stockQuantity, deliveryDays
    ) {
        if (!(unitPrice > 0) ||
            !Number.isInteger(stockQuantity) ||
            !(stockQuantity >= 1) ||
            !(deliveryDays >= 1)) {

            showMessage(
                "Enter a valid price, stock quantity and delivery days.",
                false
            );

            return;
        }

        try {
            const result = await apiFetch(
                API.supplier,
                "/api/quotations",
                {
                    method: "POST",
                    body: JSON.stringify({
                        supplyRequestId: requestId,
                        unitPrice,
                        stockQuantity,
                        deliveryDays
                    })
                }
            );

            if (result.ok) {
                showMessage(
                    "Quotation sent for request " + requestId + ".",
                    true
                );

                await refresh();
            } else {
                showMessage(
                    (result.data && result.data.message)
                    || "Could not send the quotation.",
                    false
                );
            }
        } catch {
            showMessage(
                "Cannot reach the server. Are SupplierApi and FarmerApi running?",
                false
            );
        }
    }

    async function setDeliveryStatus(id, status) {
        try {
            const result = await apiFetch(
                API.supplier,
                "/api/deliveries/" + id + "/status",
                {
                    method: "PUT",
                    body: JSON.stringify({ status })
                }
            );

            if (result.ok) {
                showMessage("Delivery updated.", true);

                await refresh();
            } else {
                showMessage(
                    (result.data && result.data.message)
                    || "Could not update the delivery.",
                    false
                );
            }
        } catch {
            showMessage(
                "Cannot reach the server. Is SupplierApi running?",
                false
            );
        }
    }

    function renderOpen(requests, myQuotes) {
        openBody.replaceChildren();

        if (requests.length === 0) {
            addEmptyRow(
                openBody,
                9,
                "No pending requests right now."
            );

            return;
        }

        for (const r of requests) {
            const row = document.createElement("tr");

            addCell(row, r.id);
            addCell(row, r.itemName);
            addCell(row, r.quantity);
            addCell(row, r.deliveryLocation);

            addCell(
                row,
                uiDate(r.preferredDate)
            );

            const mine = myQuotes.find(
                q => q.supplyRequestId === r.id
            );

            if (mine) {
                const td = addCell(
                    row,
                    "You quoted LKR " +
                    formatPrice(mine.totalPrice) +
                    " (" + mine.status + ")"
                );

                td.colSpan = 4;
            } else {
                const price = makeNumberInput(
                    "0.00", "0.01", "0.01"
                );

                const stock = makeNumberInput(
                    "Stock", "1", "1"
                );

                const days = makeNumberInput(
                    "Days", "1", "1"
                );

                const priceCell = document.createElement("td");
                priceCell.appendChild(price);
                row.appendChild(priceCell);

                const stockCell = document.createElement("td");
                stockCell.appendChild(stock);
                row.appendChild(stockCell);

                const daysCell = document.createElement("td");
                daysCell.appendChild(days);
                row.appendChild(daysCell);

                const action = document.createElement("td");

                action.appendChild(
                    makeButton(
                        "Send quotation",
                        () => sendQuotation(
                            r.id,
                            Number(price.value),
                            Number(stock.value),
                            Number(days.value)
                        )
                    )
                );

                row.appendChild(action);
            }

            openBody.appendChild(row);
        }
    }

    function renderQuotes(quotes) {
        quotesBody.replaceChildren();

        if (quotes.length === 0) {
            addEmptyRow(
                quotesBody,
                7,
                "No quotations yet."
            );

            return;
        }

        for (const q of quotes) {
            const row = document.createElement("tr");

            addCell(row, q.supplyRequestId);
            addCell(row, formatPrice(q.unitPrice));
            addCell(row, formatPrice(q.totalPrice));
            addCell(row, q.stockQuantity);
            addCell(row, q.deliveryDays);

            // Display a red badge for rejected supply requests
            const statusCell = addCell(row, q.status);

            if (q.status === "Request rejected") {
                statusCell.textContent = "";

                const badge = document.createElement("span");
                badge.className = "request-rejected-badge";
                badge.textContent = q.status;

                statusCell.appendChild(badge);
            }

            addCell(
                row,
                uiDateTime(q.createdAt)
            );

            quotesBody.appendChild(row);
        }
    }

    function renderDeliveries(deliveries) {
        deliveriesBody.replaceChildren();

        if (deliveries.length === 0) {
            addEmptyRow(
                deliveriesBody,
                4,
                "No deliveries yet."
            );

            return;
        }

        for (const d of deliveries) {
            const row = document.createElement("tr");

            addCell(row, d.supplyRequestId);

            addCell(
                row,
                uiDate(d.expectedDate)
            );

            addCell(row, d.status);

            const action = document.createElement("td");

            if (d.status === "Scheduled") {
                action.appendChild(
                    makeButton(
                        "Mark in transit",
                        () => setDeliveryStatus(
                            d.id,
                            "InTransit"
                        )
                    )
                );
            } else if (d.status === "InTransit") {
                action.appendChild(
                    makeButton(
                        "Mark delivered",
                        () => setDeliveryStatus(
                            d.id,
                            "Delivered"
                        )
                    )
                );
            }

            row.appendChild(action);

            deliveriesBody.appendChild(row);
        }
    }

    async function refresh() {
        try {
            const [open, mine, deliveries] = await Promise.all([
                apiFetch(
                    API.farmer,
                    "/api/supply-requests/review?status=Pending"
                ),
                apiFetch(
                    API.supplier,
                    "/api/quotations/mine"
                ),
                apiFetch(
                    API.supplier,
                    "/api/deliveries"
                )
            ]);

            if (!open.ok || !mine.ok || !deliveries.ok) {
                showMessage(
                    "Could not load some of your data. Are all services running?",
                    false
                );
            }

            const myQuotes = mine.ok ? mine.data : [];

            renderOpen(
                open.ok ? open.data : [],
                myQuotes
            );

            renderQuotes(myQuotes);

            renderDeliveries(
                deliveries.ok ? deliveries.data : []
            );
        } catch {
            showMessage(
                "Cannot reach the server. Are SupplierApi and FarmerApi running?",
                false
            );
        }
    }

    refresh();
})();