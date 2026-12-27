(() => {
    "use strict";
    const root = document.getElementById("calculator");
    if (!root) return;
    const score = root.querySelector("#score-form");
    const lift = root.querySelector("#lift-form");

    function showMode() {
        const next = root.querySelector("#mode-lift").checked ? lift : score;
        const other = next === lift ? score : lift;
        if (!other.hidden) {
            for (const field of ["Age", "Sex"]) {
                next.elements.namedItem(field).value = other.elements.namedItem(field).value;
            }
        }
        other.hidden = true;
        next.hidden = false;
    }

    function showUnit() {
        const unit = lift.elements.namedItem("Unit").value || "kg";
        lift.querySelectorAll("[data-unit]").forEach(label => { label.textContent = unit; });
        lift.elements.namedItem("Bodyweight").placeholder = unit === "lb" ? "e.g. 185" : "e.g. 85";
        lift.elements.namedItem("LiftValue").placeholder = unit === "lb" ? "e.g. 225" : "e.g. 112.5";
    }

    function showMetric() {
        const metric = score.elements.namedItem("GlobalMetric");
        score.querySelector("[data-metric]").textContent = metric.value === "Dots" ? "DOTS" : "Wilks";
    }

    root.querySelectorAll('[name="ranking"]').forEach(radio => radio.addEventListener("change", showMode));
    // A copied section link must open the right form, even on a fresh visit.
    // Only the public homepage has these links. Leave validation responses alone.
    const modeLinks = document.querySelectorAll("a[data-mode]");
    if (modeLinks.length) {
        function selectMode(link) {
            const radio = root.querySelector("#mode-" + link.dataset.mode);
            radio.click();
            radio.focus({ preventScroll: true });
        }
        function followFragment() {
            const link = Array.from(modeLinks).find(item => item.hash === window.location.hash);
            if (link) {
                selectMode(link);
                root.querySelector(link.hash).scrollIntoView();
            }
        }
        modeLinks.forEach(link => link.addEventListener("click", () => selectMode(link)));
        window.addEventListener("hashchange", followFragment);
        followFragment();
    }
    lift.querySelectorAll('[name="Unit"]').forEach(radio => radio.addEventListener("change", showUnit));
    score?.elements.namedItem("GlobalMetric").addEventListener("change", showMetric);

    // Keep values when a browser restores the page from its back/forward cache.
    function sync() {
        if (score) showMode();
        showUnit();
        if (score) showMetric();
    }
    sync();
    window.addEventListener("pageshow", sync);

    // Server-side validation messages stay visible until the corresponding field changes.
    root.querySelectorAll(".input-validation-error").forEach(field => {
        field.setAttribute("aria-invalid", "true");
        field.addEventListener("input", () => {
            field.removeAttribute("aria-invalid");
            field.classList.remove("input-validation-error");
            const error = field.form.querySelector('[data-valmsg-for="' + field.name + '"]');
            if (error) error.textContent = "";
        }, { once: true });
    });
    root.querySelector("form:not([hidden]) .input-validation-error")?.focus();
})();
