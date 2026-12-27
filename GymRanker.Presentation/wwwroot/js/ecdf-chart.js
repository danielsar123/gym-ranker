(() => {
    "use strict";

    const figure = document.getElementById("distribution");
    const data = document.getElementById("ecdf-data");
    if (!figure || !data) return;
    const { values, pcts, userX, pct, lbPerKg, xUnit } = JSON.parse(data.textContent);
    if (!values.length || values.length !== pcts.length) return;

    const plot = figure.querySelector(".chart-wrap");
    const svg = plot.querySelector("svg");
    const tooltip = plot.querySelector("output");
    const target = document.getElementById("lift-target");
    const factor = xUnit === "lb" ? lbPerKg : 1;
    const xs = values.map(v => v * factor);
    const last = xs.length - 1;
    const user = userX * factor;
    const precision = new Intl.NumberFormat("en-US", { maximumFractionDigits: 2 });
    const describe = (x, y) => precision.format(x) + " " + (xUnit || "pts") + " · " + precision.format(y) + "%";
    const lower = Math.min(xs[0], user);
    // Include up to one load increment beyond the final observed lift.
    const upper = Math.max(xs[last] + (target ? (factor === 1 ? 2.5 : 5) : 0), user);
    const padding = Math.max(1, (upper - lower) * .04);
    const min = Math.max(0, lower - padding);
    const max = upper + padding;
    let left, right, bottom, index;
    const px = x => left + (x - min) * (right - left) / (max - min);
    const py = y => bottom - y / 100 * (bottom - 14);

    function draw(parent, type, attrs, text) {
        const node = document.createElementNS("http://www.w3.org/2000/svg", type);
        for (const [key, value] of Object.entries(attrs)) node.setAttribute(key, value);
        if (text) node.textContent = text;
        parent.append(node);
        return node;
    }

    const axes = draw(svg, "g", { class: "axes" });
    const curve = draw(svg, "path", { id: "curve", fill: "none", stroke: "#364356", "stroke-width": 2 });
    const goal = draw(svg, "g", { id: "goal" });
    const current = draw(svg, "g", { id: "current" });
    const dot = draw(svg, "circle", { r: 5, fill: "#17191d", stroke: "white", "stroke-width": 2, visibility: "hidden" });

    function updateGoal() {
        if (!target) return;
        const x = Number(target.dataset.weight);
        const y = Number(target.dataset.percentile);
        goal.replaceChildren();
        draw(goal, "path", { d: "M0 -10L10 0 0 10-10 0Z", fill: "#00766e", stroke: "white", "stroke-width": 2 });
        goal.setAttribute("transform", "translate(" + px(x) + " " + py(y) + ")");
        figure.querySelector("[aria-controls=goal] span").textContent = describe(x, y);
    }

    function render() {
        left = 46;
        right = plot.clientWidth - 18;
        bottom = plot.clientHeight - 30;
        axes.replaceChildren();
        for (let y = 0; y <= 100; y += 20) {
            draw(axes, "line", { x1: left, x2: right, y1: py(y), y2: py(y), stroke: "#dfe3e9" });
            draw(axes, "text", { x: left - 8, y: py(y) + 4, "text-anchor": "end" }, y + "%");
        }
        const rawStep = (max - min) / Math.max(3, Math.floor((right - left) / 54));
        const base = 10 ** Math.floor(Math.log10(rawStep));
        const steps = [1, 1.5, 2, 2.5, 3, 4, 5, 7.5, 10];
        const step = steps.find(k => k * base >= rawStep) * base;
        for (let x = Math.ceil(min / step) * step; x <= max; x += step) {
            draw(axes, "text", { x: px(x), y: bottom + 20, "text-anchor": "middle" }, precision.format(x));
        }

        // An inclusive ECDF jumps at the observation and stays flat until the next one.
        let path = "M" + left + " " + bottom;
        for (let i = 0; i <= last; i++) {
            path += "H" + px(xs[i]).toFixed(2) + "V" + py(pcts[i]).toFixed(2);
        }
        curve.setAttribute("d", path + "H" + right);
        current.replaceChildren();
        draw(current, "line", { x1: px(user), x2: px(user), y1: 14, y2: bottom, stroke: "#da3026", "stroke-dasharray": "4 4" });
        draw(current, "circle", { cx: px(user), cy: py(pct), r: 7, fill: "#da3026", stroke: "white", "stroke-width": 2 });
        updateGoal();
        if (!tooltip.hidden) inspect(index);
    }

    function nearest(value) {
        let a = 0, b = last;
        while (a < b) {
            const m = (a + b) >> 1;
            if (xs[m] < value) a = m + 1;
            else b = m;
        }
        return a > 0 && value - xs[a - 1] < xs[a] - value ? a - 1 : a;
    }

    function inspect(i) {
        index = Math.max(0, Math.min(i, last));
        const x = px(xs[index]), y = py(pcts[index]);
        tooltip.textContent = describe(xs[index], pcts[index]);
        tooltip.hidden = false;
        tooltip.style.left = Math.max(0, Math.min(plot.clientWidth - tooltip.offsetWidth, x - tooltip.offsetWidth / 2)) + "px";
        tooltip.style.top = (y < 44 ? y + 12 : y - 42) + "px";
        dot.setAttribute("cx", x);
        dot.setAttribute("cy", y);
        dot.setAttribute("visibility", "visible");
        plot.setAttribute("aria-valuenow", index + 1);
        plot.setAttribute("aria-valuetext", tooltip.textContent);
    }

    function dismiss() {
        tooltip.hidden = true;
        dot.setAttribute("visibility", "hidden");
    }

    figure.hidden = false;
    figure.querySelector("[aria-controls=current] span").textContent = describe(user, pct);
    index = nearest(user);
    plot.setAttribute("aria-valuemax", last + 1);
    plot.setAttribute("aria-valuenow", index + 1);
    plot.setAttribute("aria-valuetext", describe(xs[index], pcts[index]));
    render();
    if (window.ResizeObserver) new ResizeObserver(render).observe(plot);
    else window.addEventListener("resize", render);
    target?.addEventListener("targetchange", updateGoal);
    plot.addEventListener("focus", () => inspect(index));
    plot.addEventListener("blur", dismiss);
    plot.addEventListener("pointerleave", event => {
        if (event.pointerType === "mouse" && document.activeElement !== plot) dismiss();
    });
    function locate(event) {
        const x = event.clientX - plot.getBoundingClientRect().left;
        inspect(nearest(min + (x - left) / (right - left) * (max - min)));
    }
    plot.addEventListener("pointermove", locate);
    plot.addEventListener("pointerdown", locate);
    plot.addEventListener("keydown", event => {
        if (event.key === "Escape") return dismiss();
        const next = { ArrowLeft: index - 1, ArrowRight: index + 1, ArrowUp: index + 1, ArrowDown: index - 1,
            Home: 0, End: last, PageUp: index + 10, PageDown: index - 10 }[event.key];
        if (typeof next !== "number") return;
        event.preventDefault();
        inspect(next);
    });
    for (const button of figure.querySelectorAll("button[aria-controls]")) {
        button.addEventListener("click", () => {
            const visible = button.getAttribute("aria-pressed") !== "true";
            button.setAttribute("aria-pressed", String(visible));
            document.getElementById(button.getAttribute("aria-controls")).style.display = visible ? "" : "none";
            if (!visible) dismiss();
        });
    }
})();
