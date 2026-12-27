(() => {
    "use strict";

    const panel = document.getElementById("lift-target");
    const targets = JSON.parse(document.getElementById("lift-target-data").textContent);
    const slider = document.getElementById("target-percentile");
    const presets = panel.querySelectorAll("button");
    const rounding = document.getElementById("target-rounding");
    const unit = panel.dataset.unit;
    const minimumGap = Number(panel.dataset.minimumGap);
    const format = new Intl.NumberFormat("en-US", { maximumFractionDigits: 2 });

    function ordinal(n) {
        if (n >= 11 && n <= 13) return n + "th";
        return n + (["th", "st", "nd", "rd"][n % 10] || "th");
    }

    function update() {
        const goal = slider.valueAsNumber;
        const target = targets[goal - 1];
        const label = ordinal(goal);
        slider.setAttribute("aria-valuetext", label + " percentile");
        document.getElementById("target-ordinal").textContent = label;
        for (const button of presets) {
            button.setAttribute("aria-pressed", button.value === slider.value);
        }

        document.getElementById("target-weight").textContent = format.format(target.weight) + " " + unit;
        const gap = target.increase < minimumGap ? "Less than " + panel.dataset.minimumGap : format.format(target.increase);
        document.getElementById("target-gap").textContent = target.increase === 0
            ? "You’ve already reached this goal."
            : `${gap} ${unit} more than your lift.`;
        if (rounding) rounding.hidden = rounding.dataset.headline !== slider.value;

        // The chart is optional. Keep the current point available if it loads later.
        panel.dataset.weight = target.weight;
        panel.dataset.percentile = target.percentile;
        panel.dispatchEvent(new Event("targetchange"));
    }

    slider.addEventListener("input", update);
    for (const button of presets) {
        button.addEventListener("click", () => {
            slider.value = button.value;
            update();
        });
        button.disabled = false;
    }
    slider.disabled = false;
    update();
})();
