(function () {
    var connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/notifications")
        .withAutomaticReconnect()
        .build();

    connection.on("ReceiveNotification", function (message) {
        showToast(message);
    });

    connection.start()
        .then(function () { console.log("SignalR connected"); })
        .catch(function (err) { console.error("SignalR connection failed: " + err); });

    function showToast(message) {
        var id = "toast-" + Date.now();
        var html =
            '<div id="' + id + '" class="toast align-items-center text-bg-primary border-0" role="alert">' +
            '  <div class="d-flex">' +
            '    <div class="toast-body"></div>' +
            '    <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>' +
            '  </div>' +
            '</div>';

        $("#toastArea").append(html);

        var el = $("#" + id);
        el.find(".toast-body").text(message);
        new bootstrap.Toast(el[0], { delay: 5000 }).show();
        el.on("hidden.bs.toast", function () { el.remove(); });
    }
})();