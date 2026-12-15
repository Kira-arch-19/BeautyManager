document.addEventListener("DOMContentLoaded", function () {

    const element =
        document.getElementById("beauty-calendar");

    if (!element)
        return;

    const errorBox =
        document.getElementById("calendar-error");

    const successBox =
        document.getElementById("calendar-success");

    const loadingBox =
        document.getElementById("calendar-loading");

    const customerFilter =
        document.getElementById("filter-customer");

    const serviceFilter =
        document.getElementById("filter-service");

    const statusFilter =
        document.getElementById("filter-status");

    const resetFilters =
        document.getElementById("reset-calendar-filters");

    const token = document.querySelector(
        '#calendar-security-token input[name="__RequestVerificationToken"]'
    )?.value;

    const openingTime =
        element.dataset.openingTime || "09:00:00";

    const closingTime =
        element.dataset.closingTime || "19:00:00";

    const slotMinutes =
        Number(element.dataset.slotMinutes) || 15;

    const businessTimeZone =
        element.dataset.timeZone || "Europe/Rome";

    const statusNames = {
        Scheduled: "Programmato",
        Confirmed: "Confermato",
        Completed: "Completato",
        Cancelled: "Annullato",
        NoShow: "Non presentato"
    };

    let saving = false;
    let messageTimeout;

    function clearMessages() {

        clearTimeout(messageTimeout);

        errorBox.classList.add("d-none");
        successBox.classList.add("d-none");
    }

    function showError(message) {

        clearMessages();

        errorBox.textContent = message;
        errorBox.classList.remove("d-none");
    }

    function showSuccess(message) {

        clearMessages();

        successBox.textContent = message;
        successBox.classList.remove("d-none");

        messageTimeout = setTimeout(function () {

            successBox.classList.add("d-none");

        }, 4000);
    }

    function setSaving(value) {

        saving = value;

        element.classList.toggle(
            "calendar-saving",
            value
        );

        customerFilter.disabled = value;
        serviceFilter.disabled = value;
        statusFilter.disabled = value;
        resetFilters.disabled = value;
    }

    if (!window.FullCalendar || !window.luxon) {

        showError(
            "Impossibile caricare le librerie del calendario."
        );

        return;
    }

    const slotDuration = {
        minutes: slotMinutes
    };

    const currencyFormatter = new Intl.NumberFormat(
        "it-IT",
        {
            style: "currency",
            currency: "EUR"
        }
    );

    const calendar = new FullCalendar.Calendar(element, {

        locale: "it",

        timeZone: businessTimeZone,

        initialView: window.innerWidth < 768
            ? "timeGridDay"
            : "timeGridWeek",

        firstDay: 1,

        headerToolbar: {
            left: "prev,next today",
            center: "title",
            right: "dayGridMonth,timeGridWeek,timeGridDay,listWeek"
        },

        buttonText: {
            today: "Oggi",
            month: "Mese",
            week: "Settimana",
            day: "Giorno",
            list: "Lista"
        },

        allDaySlot: false,

        slotMinTime: openingTime,
        slotMaxTime: closingTime,

        slotDuration: slotDuration,
        snapDuration: slotDuration,

        slotLabelInterval: "01:00",

        slotLabelFormat: {
            hour: "2-digit",
            minute: "2-digit",
            hour12: false
        },

        eventTimeFormat: {
            hour: "2-digit",
            minute: "2-digit",
            hour12: false
        },

        nowIndicator: true,

        editable: true,
        eventStartEditable: true,
        eventDurationEditable: false,

        selectable: false,

        eventOverlap: true,
        slotEventOverlap: false,

        eventDisplay: "block",

        height: "auto",

        dayMaxEvents: true,

        navLinks: true,

        eventLongPressDelay: 500,

        events: {

            url: element.dataset.eventsUrl,

            extraParams: function () {

                const params = {};

                if (customerFilter.value)
                    params.customerId =
                        customerFilter.value;

                if (serviceFilter.value)
                    params.serviceId =
                        serviceFilter.value;

                if (statusFilter.value)
                    params.status =
                        statusFilter.value;

                return params;
            }
        },

        loading: function (isLoading) {

            loadingBox.classList.toggle(
                "d-none",
                !isLoading
            );
        },

        eventDidMount: function (info) {

            const props = info.event.extendedProps;

            const status =
                statusNames[props.status] || props.status;

            info.el.title = [
                props.customerName,
                props.serviceName,
                "Durata: " + props.duration + " min",
                "Prezzo: " +
                    currencyFormatter.format(props.price),
                "Stato: " + status
            ].join("\n");

            info.el.classList.add(
                "appointment-" +
                props.status.toLowerCase()
            );
        },

        dateClick: function (info) {

            if (saving)
                return;

            const date =
                info.dateStr.substring(0, 10);

            const time = info.allDay
                ? openingTime.substring(0, 5)
                : info.dateStr.substring(11, 16);

            const url = new URL(
                element.dataset.createUrl,
                window.location.origin
            );

            url.searchParams.set("date", date);
            url.searchParams.set("time", time);

            if (customerFilter.value) {

                url.searchParams.set(
                    "customerId",
                    customerFilter.value
                );
            }

            window.location.href = url.toString();
        },

        eventClick: function (info) {

            info.jsEvent.preventDefault();

            if (saving)
                return;

            if (info.event.url) {

                window.location.href =
                    info.event.url;
            }
        },

        eventAllow: function (dropInfo, event) {

            if (saving || dropInfo.allDay)
                return false;

            const status =
                event.extendedProps.status;

            return status === "Scheduled" ||
                   status === "Confirmed";
        },

        eventDrop: async function (info) {

            if (saving || !token || !info.event.start) {

                info.revert();
                return;
            }

            setSaving(true);
            clearMessages();

            try {

                const body = new URLSearchParams();

                body.set(
                    "id",
                    info.event.id
                );

                body.set(
                    "start",
                    info.event.start.toISOString()
                );

                body.set(
                    "__RequestVerificationToken",
                    token
                );

                const response = await fetch(
                    element.dataset.rescheduleUrl,
                    {
                        method: "POST",

                        credentials: "same-origin",

                        headers: {
                            "Content-Type":
                                "application/x-www-form-urlencoded"
                        },

                        body: body.toString()
                    }
                );

                let result = null;

                try {

                    result = await response.json();

                } catch {
                    // Risposta non JSON.
                }

                if (!response.ok ||
                    result?.success !== true) {

                    info.revert();

                    showError(
                        result?.message ||
                        "Impossibile spostare l'appuntamento."
                    );

                    return;
                }

                showSuccess(
                    "Appuntamento spostato correttamente."
                );

                calendar.refetchEvents();

            } catch {

                info.revert();

                showError(
                    "Errore di connessione. " +
                    "Verifica la posizione aggiornata."
                );

                calendar.refetchEvents();

            } finally {

                setSaving(false);
            }
        },

        eventSourceFailure: function () {

            showError(
                "Impossibile caricare gli appuntamenti."
            );
        }
    });

    calendar.render();

    [customerFilter, serviceFilter, statusFilter]
        .forEach(function (filter) {

            filter.addEventListener(
                "change",
                function () {

                    clearMessages();

                    calendar.refetchEvents();
                }
            );
        });

    resetFilters.addEventListener("click", function () {

        customerFilter.value = "";
        serviceFilter.value = "";
        statusFilter.value = "";

        clearMessages();

        calendar.refetchEvents();
    });
});