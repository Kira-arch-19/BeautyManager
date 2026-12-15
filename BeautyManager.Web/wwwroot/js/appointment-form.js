document.addEventListener("DOMContentLoaded", function () {

    const rows = document.getElementById("treatmentRows");
    const template = document.getElementById("treatmentTemplate");
    const addButton = document.getElementById("addTreatment");

    const startTime = document.getElementById("StartTime");
    const endTime = document.getElementById("EndTime");

    const customer = document.getElementById("CustomerId");
    const reminder = document.getElementById("ReminderEnabled");
    const reminderInfo = document.getElementById("reminderInfo");

    const previewPrice = document.getElementById("previewPrice");
    const previewDuration = document.getElementById("previewDuration");
    const previewService = document.getElementById("previewService");

    if (!rows || !template)
        return;

    const currency = new Intl.NumberFormat("it-IT", {
        style: "currency",
        currency: "EUR"
    });

    function getRows() {
        return Array.from(
            rows.querySelectorAll(".treatment-row")
        );
    }

    function reindexRows() {

        const treatmentRows = getRows();

        treatmentRows.forEach((row, index) => {

            row.querySelectorAll("[data-field]")
                .forEach(input => {

                    input.name =
                        `Services[${index}].${input.dataset.field}`;

                });

            row.querySelectorAll("[data-invariant]")
                .forEach(input => {

                    input.value =
                        `Services[${index}].${input.dataset.invariant}`;

                });

            const removeButton =
                row.querySelector(".remove-treatment");

            if (removeButton) {
                removeButton.disabled =
                    treatmentRows.length === 1;
            }

        });
    }

    function updateSummary() {

        let totalDuration = 0;
        let totalCents = 0;
        let selectedCount = 0;

        getRows().forEach(row => {

            const service =
                row.querySelector('[data-field="ServiceId"]');

            const duration =
                row.querySelector(".treatment-duration");

            const price =
                row.querySelector(".treatment-price");

            if (!service?.value)
                return;

            selectedCount++;

            const durationValue =
                Number(duration?.value || 0);

            const priceValue =
                Number(price?.value || 0);

            if (Number.isFinite(durationValue))
                totalDuration += durationValue;

            if (Number.isFinite(priceValue))
                totalCents += Math.round(priceValue * 100);

        });

        if (previewPrice) {

            previewPrice.textContent =
                currency.format(totalCents / 100);
        }

        if (previewDuration) {

            const hours =
                Math.floor(totalDuration / 60);

            const minutes =
                totalDuration % 60;

            previewDuration.textContent =
                hours > 0
                    ? `${hours}h ${minutes}min`
                    : `${minutes} min`;
        }

        if (previewService) {

            previewService.textContent =
                selectedCount === 1
                    ? "1 trattamento"
                    : `${selectedCount} trattamenti`;
        }

        updateEndTime(totalDuration);
    }

    function updateEndTime(duration) {

        if (!startTime || !endTime)
            return;

        if (!startTime.value || duration <= 0) {

            endTime.value = "";
            return;
        }

        const [hours, minutes] =
            startTime.value.split(":").map(Number);

        const total =
            hours * 60 + minutes + duration;

        const endHours =
            Math.floor(total / 60) % 24;

        const endMinutes =
            total % 60;

        const formatted =
            String(endHours).padStart(2, "0")
            + ":"
            + String(endMinutes).padStart(2, "0");

        endTime.value = formatted
            + (total >= 1440 ? " (+1 giorno)" : "");
    }

    function applyTreatmentDefaults(select) {

        const row = select.closest(".treatment-row");

        const selectedOption =
            select.options[select.selectedIndex];

        const duration =
            row.querySelector(".treatment-duration");

        const price =
            row.querySelector(".treatment-price");

        duration.value =
            selectedOption?.dataset.duration || "";

        price.value =
            selectedOption?.dataset.price || "";
    }

    function addTreatment() {

        const fragment =
            template.content.cloneNode(true);

        rows.appendChild(fragment);

        reindexRows();
        updateSummary();
    }

    function updateCustomer() {

        if (!customer || !reminder)
            return;

        const option =
            customer.options[customer.selectedIndex];

        const consent =
            option?.dataset.consent === "true";

        reminder.disabled = !consent;

        if (reminderInfo) {

            reminderInfo.textContent = consent
                ? "Il cliente ha autorizzato i promemoria."
                : "Il cliente non ha autorizzato i promemoria.";
        }
    }

    addButton?.addEventListener(
        "click",
        addTreatment
    );

    rows.addEventListener("change", function (event) {

        if (event.target.matches(".treatment-select")) {

            applyTreatmentDefaults(event.target);
        }

        updateSummary();
    });

    rows.addEventListener("input", updateSummary);

    rows.addEventListener("click", function (event) {

        const button =
            event.target.closest(".remove-treatment");

        if (!button || getRows().length <= 1)
            return;

        button.closest(".treatment-row").remove();

        reindexRows();
        updateSummary();
    });

    startTime?.addEventListener(
        "input",
        updateSummary
    );

    customer?.addEventListener(
        "change",
        updateCustomer
    );

    if (getRows().length === 0)
        addTreatment();

    getRows().forEach(row => {

        const select =
            row.querySelector(".treatment-select");

        const duration =
            row.querySelector(".treatment-duration");

        const price =
            row.querySelector(".treatment-price");

        if (select?.value) {

            const option =
                select.options[select.selectedIndex];

            if (duration.value === "")
                duration.value = option.dataset.duration || "";

            if (price.value === "")
                price.value = option.dataset.price || "";
        }
    });

    reindexRows();
    updateSummary();
    updateCustomer();

}); 