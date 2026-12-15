(() => {
    if (typeof signalR === "undefined") return;

    const statusBadge = document.getElementById("signalrStatus");
    const alertBadge = document.getElementById("signalrAlertCount");
    const alertList = document.getElementById("signalrAlertList");
    const emptyAlert = document.getElementById("signalrEmptyAlert");
    const toastContainer = document.getElementById("signalrToastContainer");

    let unreadCount = 0;

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/admin")
        .withAutomaticReconnect()
        .build();

    const setStatus = (connected) => {
        if (!statusBadge) return;
        statusBadge.className = connected
            ? "badge badge-success mr-3 d-none d-sm-inline-block"
            : "badge badge-secondary mr-3 d-none d-sm-inline-block";
        statusBadge.innerHTML = connected
            ? '<i class="fas fa-circle fa-xs mr-1"></i> SignalR Canlı'
            : '<i class="fas fa-circle fa-xs mr-1"></i> Bağlanıyor...';
    };

    const showToast = (data) => {
        if (!toastContainer) return;
        const icon = data.type === "question" ? "fa-question-circle text-primary" : "fa-comments text-success";
        const box = document.createElement("div");
        box.className = "alert alert-info shadow border-left-info alert-dismissible fade show mb-2";
        box.innerHTML = `
            <div class="d-flex align-items-center">
                <i class="fas ${icon} fa-lg mr-2"></i>
                <div>
                    <strong class="d-block">${escapeHtml(data.title)} (${escapeHtml(data.time)})</strong>
                    <span class="small">${escapeHtml(data.message)}</span>
                </div>
            </div>
            <button type="button" class="close" data-dismiss="alert"><span>&times;</span></button>`;
        toastContainer.prepend(box);
        setTimeout(() => box.remove(), 8000);
    };

    const addNotificationItem = (data) => {
        if (!alertList || !alertBadge) return;
        if (emptyAlert) emptyAlert.remove();

        unreadCount++;
        alertBadge.textContent = unreadCount > 9 ? "9+" : unreadCount.toString();
        alertBadge.classList.remove("d-none");

        const item = document.createElement("a");
        item.className = "dropdown-item d-flex align-items-center";
        item.href = data.url || "/Admin/Dashboard";
        const bgClass = data.type === "question" ? "bg-primary" : "bg-success";
        const iconClass = data.type === "question" ? "fa-question" : "fa-comments";
        item.innerHTML = `
            <div class="mr-3">
                <div class="icon-circle ${bgClass}">
                    <i class="fas ${iconClass} text-white"></i>
                </div>
            </div>
            <div>
                <div class="small text-gray-500">${escapeHtml(data.title)} · ${escapeHtml(data.time)}</div>
                <span class="font-weight-bold small">${escapeHtml(data.message)}</span>
            </div>`;
        alertList.prepend(item);
    };

    const updateDashboardStat = (type) => {
        const key = type === "question" ? "questions" : (type === "answer" ? "answers" : null);
        if (!key) return;
        const el = document.querySelector(`[data-stat="${key}"]`);
        if (el) {
            const current = parseInt(el.textContent || "0", 10);
            if (!Number.isNaN(current)) el.textContent = (current + 1).toString();
        }
    };

    const escapeHtml = (str) => {
        const div = document.createElement("div");
        div.textContent = str ?? "";
        return div.innerHTML;
    };

    connection.on("ReceiveNotification", (data) => {
        addNotificationItem(data);
        showToast(data);
        updateDashboardStat(data.type);
    });

    connection.onreconnecting(() => setStatus(false));
    connection.onreconnected(() => setStatus(true));
    connection.onclose(() => setStatus(false));

    connection.start()
        .then(() => setStatus(true))
        .catch(() => setStatus(false));
})();
