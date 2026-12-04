document.addEventListener("DOMContentLoaded", function () {

    const customer = document.getElementById("CustomerId");
    const service = document.getElementById("ServiceId");
    const startTime = document.getElementById("StartTime");
    const endTime = document.getElementById("EndTime");
    const price = document.getElementById("Price");
    const reminder = document.getElementById("ReminderEnabled");

    const preview = document.getElementById("appointmentPreview");
    const previewCustomer = document.getElementById("previewCustomer");
    const previewService = document.getElementById("previewService");
    const previewTime = document.getElementById("previewTime");
    const previewDuration = document.getElementById("previewDuration");
    const previewPrice = document.getElementById("previewPrice");
    const reminderInfo = document.getElementById("reminderInfo");

    const currency = new Intl.NumberFormat("it-IT", {
        style: "currency",
        currency: "EUR"
    });

    function selectedOption(element) {

        return element
            ? element.options[element.selectedIndex]
            : null;
    }

    function getDuration() {

        if (service) {

            const option = selectedOption(service);

            return Number(option?.dataset.duration || 0);
        }

        return Number(endTime?.dataset.duration || 0);
    }

    function updateEndTime() {

        if (!startTime || !endTime)
            return;

        const duration = getDuration();

        if (!startTime.value || duration <= 0) {

            endTime.value = "";

            if (previewTime)
                previewTime.textContent = "--:-- - --:--";

            return;
        }

        const [hours, minutes] =
            startTime.value.split(":").map(Number);

        const total = hours * 60 + minutes + duration;

        const endHours = Math.floor(total / 60) % 24;
        const endMinutes = total % 60;

        const formatted =
            String(endHours).padStart(2, "0")
            + ":"
            + String(endMinutes).padStart(2, "0");

        endTime.value =
            formatted + (total >= 1440 ? " (+1 giorno)" : "");

        if (previewTime) {

            previewTime.textContent =
                startTime.value + " - " + endTime.value;
        }

        if (previewDuration) {

            previewDuration.textContent =
                duration + " minuti";
        }
    }

    function updatePricePreview() {

        if (!previewPrice || !price)
            return;

        const option = selectedOption(service);

        const value = price.value !== ""
            ? Number(price.value)
            : Number(option?.dataset.price || 0);

        previewPrice.textContent =
            currency.format(Number.isFinite(value) ? value : 0);
    }

    function updateCustomer() {

        const option = selectedOption(customer);

        if (previewCustomer) {

            previewCustomer.textContent =
                option?.dataset.name || "Cliente";
        }

        if (!reminder)
            return;

        const hasConsent =
            option?.dataset.consent === "true";

        reminder.disabled = !hasConsent;

        if (reminderInfo) {

            reminderInfo.textContent = hasConsent
                ? "Il cliente ha autorizzato i promemoria."
                : "Il cliente non ha autorizzato i promemoria.";
        }
    }

    function updateService(resetPrice) {

        const option = selectedOption(service);

        if (previewService) {

            previewService.textContent =
                option?.dataset.name || "Trattamento";
        }

        if (preview) {

            const color =
                option?.dataset.color || "#D8B4C8";

            preview.style.backgroundColor = color;

            const r = parseInt(color.slice(1, 3), 16);
            const g = parseInt(color.slice(3, 5), 16);
            const b = parseInt(color.slice(5, 7), 16);

            const brightness =
                (r * 299 + g * 587 + b * 114) / 1000;

            preview.style.color =
                brightness > 128 ? "#212121" : "#ffffff";
        }

        if (resetPrice && price) {

            price.value =
                option?.dataset.price || "";
        }

        if (previewDuration) {

            const duration = getDuration();

            previewDuration.textContent =
                duration > 0
                    ? duration + " minuti"
                    : "—";
        }

        updateEndTime();
        updatePricePreview();
    }

    customer?.addEventListener(
        "change", updateCustomer);

    service?.addEventListener(
        "change", () => updateService(true));

    startTime?.addEventListener(
        "input", updateEndTime);

    price?.addEventListener(
        "input", updatePricePreview);

    updateCustomer();

    if (service) {
        updateService(false);
    } else {
        updateEndTime();
    }

});