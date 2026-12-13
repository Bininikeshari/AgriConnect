const navPaths = {
    "Overview": "M3 3h7v7H3z M14 3h7v7h-7z M3 14h7v7H3z M14 14h7v7h-7z",
    "Supply requests": "M8 4h8 M6 6H4v15h16V6h-2 M8 3h8v5H8z M8 12h8 M8 16h8",
    "My orders": "M3 4h2l3 12h11l2-9H6 M9 20h.01 M18 20h.01",
    "Crop listings": "M12 21V10 M12 14C3 14 3 5 3 5c9 0 9 9 9 9 M12 10c0-7 9-7 9-7s0 7-9 7",
    "Notifications": "M18 8a6 6 0 0 0-12 0c0 7-3 7-3 9h18c0-2-3-2-3-9 M10 21h4",
    "Analytics": "M4 20V4 M4 20h16 M9 16v-5 M14 16V7 M19 16V3",
    "Users": "M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2 M9 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8 M17 4a4 4 0 0 1 0 8 M22 21v-2a4 4 0 0 0-3-4",
    "Deliveries": "M2 5h13v13H2z M15 9h4l3 4v5h-7 M6 21h.01 M18 21h.01"
};

const session = getSession();

if (!session) {
    location.href = "index.html";
} else {
    document.getElementById("who-name").textContent =
        session.fullName;

    document.getElementById("who-role").textContent =
        session.role;

    document.getElementById("role-title").textContent =
        session.role + " Dashboard";

    document.title =
        session.role + " Dashboard | AgriConnect";

    document.getElementById("logout")
        .addEventListener("click", logout);

    document.getElementById("menu-toggle")
        .addEventListener("click", () => {
            document.body.classList.toggle("nav-open");
        });

    
    const roleSection =
        document.getElementById(session.role.toLowerCase());

    if (roleSection) {
        roleSection.classList.remove("hidden");
        setupViews(roleSection);
    }
}

// sidebar navigation from the role's views
function setupViews(section) {
    const views = Array.from(
        section.querySelectorAll(".view")
    );

    const nav = document.getElementById("nav");
    const title = document.getElementById("page-title");
    const storageKey = "view:" + session.role;
    const buttons = [];

    let activeIndex = -1;

    function show(index) {
    if (activeIndex !== -1 && activeIndex !== index) {
        const messageIds = [
            "request-message",
            "crop-message",
            "supplier-message",
            "notification-message",
            "inv-message",
            "browse-message",
            "officer-message",
            "rec-message",
            "flag-message",
            "admin-message"
        ];

        messageIds.forEach(id => {
            const message = section.querySelector("#" + id);

            if (message) {
                message.textContent = "";
            }
        });
    }

        activeIndex = index;
        views.forEach((v, i) => {
            v.classList.toggle("hidden", i !== index);
        });

        buttons.forEach((b, i) => {
            b.classList.toggle("active", i === index);

            if (i === index) {
                b.setAttribute("aria-current", "page");
            } else {
                b.removeAttribute("aria-current");
            }
        });

        title.textContent = views[index].dataset.title;

        document.body.classList.remove("nav-open");

        try {
            sessionStorage.setItem(
                storageKey,
                String(index)
            );
        } catch {
            
        }
    }

    views.forEach((view, index) => {
        const button = document.createElement("button");

        button.type = "button";
        button.className = "nav-item";

        const svg = document.createElementNS(
            "http://www.w3.org/2000/svg",
            "svg"
        );

        svg.setAttribute("viewBox", "0 0 24 24");
        svg.setAttribute("aria-hidden", "true");
        svg.setAttribute("class", "nav-icon");

        const path = document.createElementNS(
            svg.namespaceURI,
            "path"
        );

        path.setAttribute(
            "d",
            navPaths[view.dataset.title] ||
            "M5 3h14v18H5z M8 8h8 M8 12h8 M8 16h5"
        );

        svg.appendChild(path);

        const label = document.createElement("span");
        label.textContent = view.dataset.title;

        button.append(svg, label);

        button.addEventListener(
            "click",
            () => show(index)
        );

        nav.appendChild(button);
        buttons.push(button);
    });

    
    let saved = 0;

    try {
        saved = Number(
            sessionStorage.getItem(storageKey)
        ) || 0;
    } catch {
        
    }

    if (views.length) {
        show(
            Number.isInteger(saved) &&
            saved >= 0 &&
            saved < views.length
                ? saved
                : 0
        );
    }
}


(function () {
    const statuses = new Set([
        "Pending",
        "Approved",
        "Rejected",
        "Confirmed",
        "Delivered",
        "Scheduled",
        "InTransit",
        "Submitted",
        "Accepted",
        "Available",
        "Sold",
        "Active",
        "Deactivated",
        "Cancelled",
        "Open",
        "Resolved",
        "Request rejected",
        "In transit"
    ]);

    const labels = {
        InTransit: "In transit"
    };

    const statusHeaders = new Set([
        "status",
        "order status",
        "delivery",
        "delivery status",
        "decision"
    ]);

    function decorate() {
        document.querySelectorAll("table")
            .forEach(table => {

                const headers = Array.from(
                    table.tHead?.rows[0]?.cells || []
                );

                for (const body of table.tBodies) {
                    for (const row of body.rows) {

                        if (
                            row.cells.length !== headers.length
                        ) {
                            continue;
                        }

                        Array.from(row.cells)
                            .forEach((td, index) => {

                                const header = headers[index]
                                    .textContent
                                    .trim()
                                    .toLowerCase();

                                if (!statusHeaders.has(header)) {
                                    return;
                                }

                                if (td.childElementCount > 0) {
                                    return;
                                }

                                const text =
                                    td.textContent.trim();

                                if (!statuses.has(text)) {
                                    return;
                                }

                                const badge =
                                    document.createElement("span");

                                badge.className =
                                    "badge badge-" +
                                    text.toLowerCase()
                                        .replace(/\s+/g, "-");

                                badge.textContent =
                                    labels[text] || text;

                                td.replaceChildren(badge);
                            });
                    }
                }
            });
    }

    new MutationObserver(decorate).observe(
        document.body,
        {
            childList: true,
            subtree: true
        }
    );

    decorate();
})();

// Welcome message for all role dashboards
document.addEventListener("DOMContentLoaded", () => {

    const name =
        document.getElementById("who-name").textContent;

    document
        .querySelectorAll('.view[data-title="Overview"]')
        .forEach(view => {

            const welcome = document.createElement("div");
            welcome.className = "overview-welcome";

            const heading = document.createElement("h2");
            heading.textContent = "Welcome, " + name + "!";

            const description = document.createElement("p");

            description.textContent =
                "Here's an overview of your AgriConnect activities.";

            welcome.append(heading, description);
            view.prepend(welcome);
        });
});

// Align all dashboard tables
(function () {
    const numeric =
        /\b(price|amount|cost|lkr|quantity|qty|stock|days|total)\b/;

    const centered =
        /\b(id|status|decision|actions?)\b/;

    const dates = new Set([
        "date",
        "preferred date",
        "harvest",
        "expected",
        "expected / delivered",
        "confirmed at",
        "raised at",
        "sent",
        "updated"
    ]);

    function alignTables() {
        document.querySelectorAll("table").forEach(table => {

            const headers = Array.from(
                table.tHead?.rows[0]?.cells || []
            );

            const classes = headers.map(th => {

                const label = th.textContent
                    .trim()
                    .toLowerCase();

                const cls =
                    dates.has(label)
                        ? "column-date"
                        : numeric.test(label)
                            ? "column-price"
                            : centered.test(label) ||
                              label === "delivery"
                                ? "column-center"
                                : "";

                if (cls) {
                    th.classList.add(cls);
                }

                return cls;
            });

            for (const body of table.tBodies) {
                for (const row of body.rows) {

                    let index = 0;

                    for (const cell of row.cells) {

                        const cls = classes[index];

                        if (cell.colSpan === 1 && cls) {
                            cell.classList.add(cls);
                        }

                        index += cell.colSpan;
                    }
                }
            }
        });
    }

    new MutationObserver(alignTables).observe(
        document.body,
        {
            childList: true,
            subtree: true
        }
    );

    alignTables();
})();