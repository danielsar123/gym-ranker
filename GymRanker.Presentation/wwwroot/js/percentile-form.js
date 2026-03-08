@section Scripts {
    <partial name="_ValidationScriptsPartial" />
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            const modeRadios = document.querySelectorAll('input[name="Mode"]');
            const globalBox = document.getElementById('global-fields');
            const specBox = document.getElementById('specific-fields');
            const btnGlobal = document.getElementById('btnGlobal');
            const btnSpecific = document.getElementById('btnSpecific');

            // 1. Logic to show/hide sections based on selected Mode
            function refreshMode() {
                const mode = Array.from(modeRadios).find(r => r.checked)?.value;
                const isSpec = mode === "Specific";

                specBox.classList.toggle('d-none', !isSpec);
                btnSpecific.classList.toggle('d-none', !isSpec);
                
                globalBox.classList.toggle('d-none', isSpec);
                btnGlobal.classList.toggle('d-none', isSpec);
            }

            // 2. Logic to update (kg)/(lb) labels dynamically
            function updateUnitLabels() {
                const unit = document.querySelector('input[name="Unit"]:checked')?.value || "kg";
                document.querySelectorAll('.unit-label').forEach(span => span.textContent = `(${unit})`);
            }

            // Attach listeners
            modeRadios.forEach(r => r.addEventListener('change', refreshMode));
            document.querySelectorAll('input[name="Unit"]').forEach(r => r.addEventListener('change', updateUnitLabels));

            // Run on load to sync UI with Model state (Crucial for GET/Validation reloads)
            refreshMode();
            updateUnitLabels();
        });

        // BFCache Fix: Ensures UI is correct when clicking "Back"
        window.onpageshow = function(event) {
            if (event.persisted) { window.location.reload(); }
        };
    </script>
}