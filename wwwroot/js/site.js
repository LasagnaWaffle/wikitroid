(() => {
    "use strict";

    // Mobile navigation toggle
    const toggle = document.querySelector(".nav-toggle");
    const nav = document.getElementById("main-nav");
    if (toggle && nav) {
        toggle.addEventListener("click", () => {
            const open = nav.classList.toggle("open");
            toggle.setAttribute("aria-expanded", String(open));
        });
    }

    // Filter dropdowns submit their form as soon as they change
    document.querySelectorAll("select[data-autosubmit]").forEach((select) => {
        select.addEventListener("change", () => select.form?.requestSubmit());
    });

    // Confirmation dialog for any form or submit button carrying data-confirm
    const dialog = document.getElementById("confirm-dialog");
    const message = document.getElementById("confirm-message");
    const okButton = document.getElementById("confirm-ok");

    const askConfirm = (text, label) => {
        if (!dialog || typeof dialog.showModal !== "function") {
            return Promise.resolve(window.confirm(text));
        }
        message.textContent = text;
        okButton.textContent = label || "Delete";
        dialog.returnValue = "";
        dialog.showModal();
        return new Promise((resolve) => {
            dialog.addEventListener("close", () => resolve(dialog.returnValue === "confirm"), { once: true });
        });
    };

    const confirmed = new WeakSet();

    document.addEventListener("submit", (event) => {
        const form = event.target;
        if (!(form instanceof HTMLFormElement) || form.method === "dialog") return;

        const submitter = event.submitter;
        const text = submitter?.dataset.confirm ?? form.dataset.confirm;
        if (!text) return;

        if (confirmed.has(form)) {
            confirmed.delete(form);
            return;
        }

        event.preventDefault();
        const label = submitter?.dataset.confirmLabel ?? form.dataset.confirmLabel;
        askConfirm(text, label).then((ok) => {
            if (!ok) return;
            confirmed.add(form);
            if (submitter) form.requestSubmit(submitter);
            else form.requestSubmit();
        });
    });

    // Speed up the radar while a planet scan is loading
    document.querySelectorAll("[data-scan-form]").forEach((form) => {
        form.addEventListener("submit", () => {
            document.querySelector(".radar")?.classList.add("scanning");
        });
    });

    // Stagger scan results as they appear
    document.querySelectorAll(".scan-list li").forEach((item, index) => {
        item.style.setProperty("--i", String(index));
    });
})();
