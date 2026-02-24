(function () {

    const modeRadios = document.querySelectorAll('input[name="Mode"]');
    const globalBox = document.getElementById('global-fields');
    const specBox = document.getElementById('specific-fields');
    const btnGlobal = document.getElementById('btnGlobal');
    const btnSpecific = document.getElementById('btnSpecific');

    function refreshMode() {
        const mode = Array.from(modeRadios).find(r => r.checked)?.value;

        if (mode === "Specific") {
            specBox.classList.remove('d-none');
            globalBox.classList.add('d-none');
            btnSpecific.classList.remove('d-none');
            btnGlobal.classList.add('d-none');
        } else {
            globalBox.classList.remove('d-none');
            specBox.classList.add('d-none');
            btnGlobal.classList.remove('d-none');
            btnSpecific.classList.add('d-none');
        }
    }

    modeRadios.forEach(r => r.addEventListener('change', refreshMode));

    // Initial load
    refreshMode();

    // BFCache fix
    window.addEventListener("pageshow", function (event) {
        const nav = performance.getEntriesByType("navigation");
        const isBackForward =
            nav.length > 0 && nav[0].type === "back_forward";

        if (event.persisted || isBackForward) {

            const form = document.querySelector("form");
            if (form) form.reset();

            const globalRadio =
                document.querySelector('input[name="Mode"][value="Global"]');
            if (globalRadio) globalRadio.checked = true;

            // IMPORTANT: force mode AFTER reset
            refreshMode();
        }
    });

})();