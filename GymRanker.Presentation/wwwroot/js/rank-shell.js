(() => {
    "use strict";
    const dialog = document.getElementById("help");
    if (!dialog) return;
    for (const trigger of document.querySelectorAll("[data-help]")) trigger.hidden = false;
    dialog.querySelector(".close-button").addEventListener("click", () => dialog.close());
    document.querySelectorAll("[data-help]").forEach(button => {
        button.addEventListener("click", () => dialog.showModal());
    });
    dialog.addEventListener("click", event => {
        if (event.target !== dialog) return;
        const box = dialog.getBoundingClientRect();
        if (event.clientX < box.left || event.clientX > box.right ||
            event.clientY < box.top || event.clientY > box.bottom) dialog.close();
    });
})();

(() => {
    "use strict";
    const source = document.getElementById("competition-data");
    if (!source) return;
    const label = source.querySelector("summary");
    let pinned = false;

    function close() {
        pinned = false;
        source.open = false;
    }

    source.addEventListener("pointerenter", event => {
        if (event.pointerType === "mouse") source.open = true;
    });
    source.addEventListener("pointerleave", event => {
        if (event.pointerType === "mouse" && !pinned && !source.matches(":focus-within")) close();
    });
    label.addEventListener("focus", () => {
        if (label.matches(":focus-visible")) source.open = true;
    });
    // The first click keeps a hover preview open. A second click dismisses it.
    label.addEventListener("click", event => {
        event.preventDefault();
        pinned = !pinned;
        source.open = pinned;
    });
    source.addEventListener("focusout", event => {
        if (!source.contains(event.relatedTarget)) close();
    });
    document.addEventListener("pointerdown", event => {
        if (source.open && !source.contains(event.target)) close();
    });
    document.addEventListener("keydown", event => {
        if (event.key !== "Escape" || !source.open) return;
        if (source.contains(document.activeElement)) label.focus({ preventScroll: true });
        close();
    });
})();

// With scripts disabled the same links stay visible at every width.
(() => {
    "use strict";
    const toggle = document.querySelector(".menu-toggle");
    const links = document.getElementById("main-links");
    if (!toggle || !links) return;
    toggle.hidden = false;
    const expanded = () => toggle.getAttribute("aria-expanded") === "true";
    const setOpen = open => toggle.setAttribute("aria-expanded", String(open));
    toggle.addEventListener("click", () => setOpen(!expanded()));
    document.addEventListener("keydown", event => {
        if (event.key === "Escape" && expanded()) {
            setOpen(false);
            toggle.focus();
        }
    });
    document.addEventListener("click", event => {
        if (!toggle.contains(event.target)) setOpen(false);
    });
    window.addEventListener("pageshow", () => setOpen(false));
})();

// Leave a selectable, visible summary even without clipboard support.
(() => {
    "use strict";
    const note = document.querySelector(".result-note");
    if (!note || !navigator.clipboard?.writeText) return;
    const button = note.querySelector("button");
    const status = note.querySelector("[role=status]");
    button.hidden = false;
    button.addEventListener("click", async () => {
        try {
            await navigator.clipboard.writeText(note.querySelector("blockquote").textContent.trim());
            status.textContent = "Copied";
        } catch {
            status.textContent = "Select the summary above and copy it manually.";
        }
    });
    note.addEventListener("toggle", () => { status.textContent = ""; });
})();
