
function uiMessage(element, text, ok) {
    element.className = ok ? "success" : "error";
    element.textContent = text;
}

// textContent keeps anything a user typed from being treated as HTML
function uiCell(row, text) {
    const td = document.createElement("td");
    td.textContent = text;
    row.appendChild(td);
    return td;
}

function uiEmptyRow(body, columns, text) {
    const row = document.createElement("tr");
    const td = document.createElement("td");
    td.colSpan = columns;
    td.textContent = text;
    row.appendChild(td);
    body.appendChild(row);
}

function uiButton(label, className, onClick) {
    const button = document.createElement("button");
    button.type = "button";
    button.className = ("btn small " + className).trim();
    button.textContent = label;
    button.addEventListener("click", onClick);
    return button;
}

function uiDate(value) {
    if (value == null || value === "") return "–";

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) return "–";

    return date.toLocaleDateString("en-GB", {
        day: "2-digit",
        month: "2-digit",
        year: "numeric"
    });
}

// Consistent price formatting across all dashboards
function formatPrice(value) {
    if (value === null || value === undefined || value === "") {
        return "–";
    }

    const amount = Number(value);

    if (!Number.isFinite(amount)) {
        return "–";
    }

    return amount.toLocaleString("en-US", {
        minimumFractionDigits: Number.isInteger(amount) ? 0 : 2,
        maximumFractionDigits: 2
    });
}

// Consistent date and time formatting across all dashboards
function uiDateTime(value) {
    if (value == null || value === "") return "–";

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) return "–";

    const time = date.toLocaleTimeString("en-US", {
        hour: "2-digit",
        minute: "2-digit",
        hour12: true
    });

    return uiDate(value) + ", " + time;
}