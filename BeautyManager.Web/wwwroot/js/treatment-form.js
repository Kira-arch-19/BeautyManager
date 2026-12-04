document.addEventListener("DOMContentLoaded", function () {

    const colorInput =
        document.getElementById("treatmentColor");

    const colorValue =
        document.getElementById("colorValue");

    const preview =
        document.getElementById("calendarPreview");

    const nameInput =
        document.getElementById("Name");

    const durationInput =
        document.getElementById("DurationMinutes");

    const previewName =
        document.getElementById("previewName");

    const previewDuration =
        document.getElementById("previewDuration");

    if (!colorInput ||
        !colorValue ||
        !preview ||
        !nameInput ||
        !durationInput ||
        !previewName ||
        !previewDuration) {

        return;
    }

    function getTextColor(hex) {

        const r = parseInt(hex.slice(1, 3), 16);
        const g = parseInt(hex.slice(3, 5), 16);
        const b = parseInt(hex.slice(5, 7), 16);

        const brightness =
            (r * 299 + g * 587 + b * 114) / 1000;

        return brightness > 128
            ? "#212121"
            : "#ffffff";
    }

    function updatePreview() {

        const color = colorInput.value;

        colorValue.textContent =
            color.toUpperCase();

        preview.style.backgroundColor = color;

        preview.style.color =
            getTextColor(color);

        previewName.textContent =
            nameInput.value.trim()
            || "Nome trattamento";

        previewDuration.textContent =
            (durationInput.value || "0")
            + " minuti";
    }

    colorInput.addEventListener(
        "input", updatePreview);

    nameInput.addEventListener(
        "input", updatePreview);

    durationInput.addEventListener(
        "input", updatePreview);

    updatePreview();

});