(function () {
    const session = getSession();

    // Notifications are available only to suppliers
    if (!session || session.role !== "Supplier") return;

    const bell = document.getElementById("notification-bell");
    const count = document.getElementById("notification-count");
    const list = document.getElementById("notification-list");
    const message = document.getElementById("notification-message");
    const refresh = document.getElementById("notification-refresh");

    bell.classList.remove("hidden");

    
    async function loadUnreadCount() {
        try {
            const result = await apiFetch(
                API.supplier,
                "/api/notifications/unread-count"
            );

            if (!result.ok) return;

            const unread = result.data.count;

            count.textContent = unread;
            count.classList.toggle("hidden", unread === 0);

        } catch {
            message.textContent = "Unable to load unread count.";
        }
    }


    async function loadNotifications() {
        message.textContent = "";

        try {
            const result = await apiFetch(
                API.supplier,
                "/api/notifications/mine"
            );

            if (!result.ok) {
                message.textContent = "Unable to load notifications.";
                return;
            }

            list.replaceChildren();

            if (result.data.length === 0) {
                const empty = document.createElement("p");
                empty.className = "muted";
                empty.textContent = "No notifications available.";
                list.appendChild(empty);
                return;
            }

            result.data.forEach(notification => {
                const item = document.createElement("div");

                item.className = notification.isRead
                    ? "notification-item"
                    : "notification-item unread";

                const title = document.createElement("strong");
                title.textContent = "New supply request";

                const text = document.createElement("p");
                text.textContent = notification.message;

                const details = document.createElement("small");
                details.className = "muted";

                details.textContent =
                    "Request #" + notification.supplyRequestId +
                    " | " +
                    uiDateTime(notification.createdAt);

                const actions = document.createElement("div");
                actions.className = "notification-actions";

                if (!notification.isRead) {
                    const button = document.createElement("button");

                    button.type = "button";
                    button.className = "btn small";
                    button.textContent = "Mark as read";

                    button.addEventListener("click", async () => {
                        button.disabled = true;

                        try {
                            await markAsRead(notification.id);
                        } finally {
                            button.disabled = false;
                        }
                    });

                    actions.appendChild(button);
                } else {
                    const status = document.createElement("span");
                    status.className = "muted";
                    status.textContent = "Read";
                    actions.appendChild(status);
                }

                item.append(title, text, details, actions);
                list.appendChild(item);
            });

        } catch {
            message.textContent = "Notification service is unavailable.";
        }
    }

    
    async function markAsRead(id) {
        message.textContent = "";

        try {
            const result = await apiFetch(
                API.supplier,
                `/api/notifications/${id}/read`,
                { method: "PUT" }
            );

            if (!result.ok) {
                message.textContent = "Unable to update notification.";
                return;
            }

            await refreshNotifications();

        } catch {
            message.textContent = "Notification service is unavailable.";
        }
    }

    async function refreshNotifications() {
        await Promise.all([
            loadNotifications(),
            loadUnreadCount()
        ]);
    }

    // Open the Notifications view when the bell is clicked
    bell.addEventListener("click", () => {
        const navButton = Array.from(
            document.querySelectorAll("#nav .nav-item")
        ).find(button =>
            button.textContent.trim() === "Notifications"
        );

        if (navButton) navButton.click();
    });

    // Refresh when opening Notifications from the sidebar
    const navButton = Array.from(
        document.querySelectorAll("#nav .nav-item")
    ).find(button =>
        button.textContent.trim() === "Notifications"
    );

    if (navButton) {
        navButton.addEventListener("click", refreshNotifications);
    }

    refresh.addEventListener("click", refreshNotifications);

    
    refreshNotifications();

    // Check for new notifications every 30 seconds
    setInterval(loadUnreadCount, 30000);

})();