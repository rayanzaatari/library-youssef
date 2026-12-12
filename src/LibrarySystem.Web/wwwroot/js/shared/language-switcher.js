document.querySelectorAll(".js-auto-submit").forEach((control) => {
    control.addEventListener("change", () => {
        control.form.submit();
    });
});
