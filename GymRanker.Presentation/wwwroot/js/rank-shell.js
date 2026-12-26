(() => {
    "use strict";
    const dialog = document.getElementById("help");
    if (!dialog) return;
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
