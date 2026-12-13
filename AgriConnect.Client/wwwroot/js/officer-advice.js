(function () {
    const session = getSession();
    if (!session || session.role !== "Officer") return;

    // ---------- Recommendations ----------
    const recForm = document.getElementById("rec-form");
    const recMessage = document.getElementById("rec-message");
    const recBody = document.getElementById("rec-body");

    async function loadRecommendations() {
        try {
            const result = await apiFetch(API.officer, "/api/recommendations/mine");
            recBody.replaceChildren();

            if (!result.ok) {
                uiMessage(recMessage, "Could not load your recommendations.", false);
                return;
            }

            if (result.data.length === 0) {
                uiEmptyRow(recBody, 3, "No recommendations yet.");
                return;
            }

            for (const r of result.data) {
                const row = document.createElement("tr");

                uiCell(row, r.supplyRequestId);
                uiCell(row, r.message);
                uiCell(row, uiDateTime(r.createdAt));

                recBody.appendChild(row);
            }
        } catch {
            uiMessage(recMessage, "Cannot reach the server. Is OfficerApi running?", false);
        }
    }

    recForm.addEventListener("submit", async (e) => {
        e.preventDefault();
        uiMessage(recMessage, "", false);

        try {
            const result = await apiFetch(API.officer, "/api/recommendations", {
                method: "POST",
                body: JSON.stringify({
                    supplyRequestId: Number(document.getElementById("rec-request").value),
                    message: document.getElementById("rec-text").value
                })
            });

            if (result.ok) {
                recForm.reset();
                uiMessage(recMessage, "Recommendation sent.", true);
                await loadRecommendations();
            } else {
                uiMessage(recMessage, (result.data && result.data.message)
                    || "Could not send the recommendation.", false);
            }
        } catch {
            uiMessage(recMessage, "Cannot reach the server. Is OfficerApi running?", false);
        }
    });

    // ---------- Compliance monitoring ----------
    const filter = document.getElementById("comp-filter");
    const flagMessage = document.getElementById("flag-message");
    const compBody = document.getElementById("comp-body");
    const flagsBody = document.getElementById("flags-body");
    let openFlagRequestIds = new Set();

    async function flagRequest(id, reason) {
        if (!reason.trim()) {
            uiMessage(flagMessage, "Enter a reason before flagging.", false);
            return;
        }

        try {
            const result = await apiFetch(API.officer, "/api/compliance/flags", {
                method: "POST",
                body: JSON.stringify({
                    supplyRequestId: id,
                    reason
                })
            });

            if (result.ok) {
                uiMessage(flagMessage, "Request " + id + " flagged.", true);
                await loadFlags();
                await loadRequests();
                
            } else {
                uiMessage(flagMessage, (result.data && result.data.message)
                    || "Could not flag the request.", false);
            }
        } catch {
            uiMessage(flagMessage, "Cannot reach the server. Is OfficerApi running?", false);
        }
    }

    async function resolveFlag(id) {
        try {
            const result = await apiFetch(
                API.officer,
                "/api/compliance/flags/" + id + "/resolve",
                { method: "PUT" }
            );

            if (result.ok) {
                uiMessage(flagMessage, "Flag resolved.", true);
                await loadFlags();
                await loadRequests();
            
            } else {
                uiMessage(flagMessage, (result.data && result.data.message)
                    || "Could not resolve the flag.", false);
            }
        } catch {
            uiMessage(flagMessage, "Cannot reach the server. Is OfficerApi running?", false);
        }
    }

    async function loadRequests() {
        try {
            const query = filter.value
                ? "?status=" + encodeURIComponent(filter.value)
                : "";

            const result = await apiFetch(
                API.officer,
                "/api/compliance/requests" + query
            );

            compBody.replaceChildren();

            if (!result.ok) {
                uiMessage(flagMessage, (result.data && result.data.message)
                    || "Could not load the requests.", false);
                return;
            }

            if (result.data.length === 0) {
                uiEmptyRow(compBody, 7, "No requests found.");
                return;
            }

            for (const r of result.data) {
                const row = document.createElement("tr");

                uiCell(row, r.id);
                uiCell(row, r.farmerName
                    ? `${r.farmerName} (ID: ${r.farmerId})`
                    : `Farmer ${r.farmerId}`);
                uiCell(row, r.itemName);
                uiCell(row, r.quantity);
                uiCell(row, r.status);

                const reason = document.createElement("input");
                reason.placeholder = "Why is this a concern?";
                reason.maxLength = 500;

                const reasonCell = document.createElement("td");
                reasonCell.appendChild(reason);
                row.appendChild(reasonCell);

                const action = document.createElement("td");

                const flagButton = uiButton("Flag", "danger", () =>
                    flagRequest(r.id, reason.value)
                );

                const hasOpenFlag = openFlagRequestIds.has(r.id);

                flagButton.disabled = hasOpenFlag;
                reason.disabled = hasOpenFlag;

                if (hasOpenFlag) {
                reason.placeholder = "Already flagged";
                }

                action.appendChild(flagButton);

                row.appendChild(action);

                compBody.appendChild(row);
            }
        } catch {
            uiMessage(flagMessage, "Cannot reach the server. Is OfficerApi running?", false);
        }
    }

    async function loadFlags() {
        try {
            const result = await apiFetch(
                API.officer,
                "/api/compliance/flags"
            );

            flagsBody.replaceChildren();

            if (!result.ok) return;

            openFlagRequestIds = new Set(
                result.data
                    .filter(f => f.status === "Open")
                    .map(f => f.supplyRequestId)
            );

            if (result.data.length === 0) {
                uiEmptyRow(flagsBody, 6, "No flags raised.");
                return;
            }

            for (const f of result.data) {
                const row = document.createElement("tr");

                uiCell(row, f.id);
                uiCell(row, f.supplyRequestId);
                uiCell(row, f.reason);
                uiCell(row, f.status);
                uiCell(row, uiDateTime(f.createdAt));

                const action = document.createElement("td");

                if (f.status === "Open") {
                    action.appendChild(
                        uiButton("Resolve", "", () => resolveFlag(f.id))
                    );
                }

                row.appendChild(action);
                flagsBody.appendChild(row);
            }
        } catch {
            uiMessage(flagMessage, "Cannot reach the server. Is OfficerApi running?", false);
        }
    }

    filter.addEventListener("change", loadRequests);

    loadRecommendations();
    loadFlags().then(loadRequests);
})();