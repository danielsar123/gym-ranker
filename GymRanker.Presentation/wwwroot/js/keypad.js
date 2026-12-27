(() => {
    "use strict";
    const pad = document.getElementById("entry-pad");
    if (!pad?.showModal) return;

    const trigger = document.getElementById("keypad-trigger").content.firstElementChild;
    const title = pad.querySelector("#keypad-title");
    const display = pad.querySelector("output");
    const separator = pad.querySelector("#keypad-separator");
    const error = pad.querySelector('[role="alert"]');
    const next = pad.querySelector("#keypad-next");
    const fields = document.querySelectorAll('.calculator .fields input[type="number"], .test-form .fields input[type="text"][inputmode]');
    let current, following, draft, replace;

    for (const field of fields) {
        const label = field.labels[0];
        if (!label || field.readOnly || field.disabled) continue;
        const button = trigger.cloneNode(true);
        button.title = "Open keypad for " + label.textContent.trim();
        button.setAttribute("aria-label", button.title);
        button.addEventListener("click", () => open(field));
        label.parentElement.classList.add("keypad-field");
        label.parentElement.append(button);
    }

    function open(field) {
        current = field;
        const visible = Array.from(fields).filter(candidate => candidate.form === field.form &&
            !candidate.disabled && !candidate.readOnly && !candidate.closest("details:not([open])") &&
            candidate.getClientRects().length);
        following = visible[visible.indexOf(field) + 1];
        next.hidden = !following;
        title.textContent = field.labels[0].textContent.trim();
        pad.querySelector("#keypad-unit").textContent =
            field.closest(".with-unit")?.querySelector("span")?.textContent.trim() ||
            field.form.elements.namedItem("Unit")?.value || "reps";
        separator.dataset.key = field.inputMode === "decimal" ? "." : field.inputMode === "text" ? ":" : "";
        separator.hidden = !separator.dataset.key;
        separator.textContent = separator.dataset.key;
        separator.setAttribute("aria-label", separator.dataset.key === ":" ? "Minutes and seconds separator" : "Decimal point");
        // Keep edits local until Done or Next, including a trailing decimal point.
        draft = field.value;
        replace = true;
        render();
        if (!pad.open) pad.showModal();
        title.focus();
    }

    function render() {
        error.textContent = "";
        display.value = draft || "—";
        display.classList.toggle("selected", replace && !!draft);
        display.scrollLeft = display.scrollWidth;
    }

    function edit(key) {
        if (key === "clear") draft = "";
        else if (key === "backspace") draft = draft.slice(0, -1);
        else {
            const isSeparator = key === "." || key === ":";
            let value = replace ? "" : draft.replace(",", ".");
            if (isSeparator) {
                if (key !== separator.dataset.key || value.includes(key)) return;
                if (!value) value = "0";
            } else if (value === "0") value = "";
            if (current.maxLength > 0 && value.length >= current.maxLength) {
                error.textContent = "Use up to " + current.maxLength + " characters.";
                return;
            }
            draft = value + key;
        }
        replace = false;
        render();
    }

    function apply(advance) {
        if (draft !== current.value) {
            if (separator.dataset.key === ":" && draft && !/^\d{1,2}:[0-5]\d$/.test(draft)) {
                error.textContent = "Use minutes and two digits for seconds, like 1:05.";
                return;
            }
            const value = draft.replace(/\.$/, "");
            if (value && current.type === "number") {
                // Reuse the field's limits without changing it on a failed edit.
                const probe = current.cloneNode();
                probe.value = value;
                if (!probe.value || !probe.validity.valid) {
                    error.textContent = probe.validationMessage || "Enter a valid number.";
                    return;
                }
            }
            current.value = value;
            current.dispatchEvent(new Event("input", { bubbles: true }));
            current.dispatchEvent(new Event("change", { bubbles: true }));
        }
        if (advance && following) open(following);
        else pad.close();
    }

    pad.addEventListener("click", event => {
        const key = event.target.closest("[data-key]");
        if (key) edit(key.dataset.key);
    });
    pad.addEventListener("keydown", event => {
        if (event.altKey || event.ctrlKey || event.metaKey) return;
        const key = event.key;
        if (/^[0-9.:,]$/.test(key)) edit(key === "," ? "." : key);
        else if (key === "Backspace") edit("backspace");
        else if (key === "Delete") edit("clear");
        else if (key === "Enter" && event.target === title) apply(false);
        else return;
        event.preventDefault();
    });
    next.addEventListener("click", () => apply(true));
    pad.querySelector(".primary").addEventListener("click", () => apply(false));
    pad.querySelector(".close-button").addEventListener("click", () => pad.close());
    pad.addEventListener("close", () => current.closest(".keypad-field").querySelector(".keypad-open").focus());
})();
