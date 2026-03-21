document.addEventListener("DOMContentLoaded", function () {
    const modeRadios = document.querySelectorAll('input[name="Mode"]');
    const globalBox = document.getElementById('global-fields');
    const specBox = document.getElementById('specific-fields');
    const btnGlobal = document.getElementById('btnGlobal');
    const btnSpecific = document.getElementById('btnSpecific');

    function refreshMode() {
        const mode = Array.from(modeRadios).find(r => r.checked)?.value;
        const isSpec = mode === "Specific";

        specBox.classList.toggle('d-none', !isSpec);
        btnSpecific.classList.toggle('d-none', !isSpec);

        globalBox.classList.toggle('d-none', isSpec);
        btnGlobal.classList.toggle('d-none', isSpec);
    }

    function updateUnitLabels() {
        const unit = document.querySelector('input[name="Unit"]:checked')?.value || "kg";
        document.querySelectorAll('.unit-label').forEach(span => {
            span.textContent = `(${unit})`;
        });
    }

    modeRadios.forEach(r => r.addEventListener('change', refreshMode));
    document.querySelectorAll('input[name="Unit"]').forEach(r => {
        r.addEventListener('change', updateUnitLabels);
    });

    refreshMode();
    updateUnitLabels();
});

window.onpageshow = function (event) {
    if (event.persisted) {
        window.location.reload();
    }
};