document.addEventListener("DOMContentLoaded", function () {
    const passwordInput = document.querySelector("input[name='Password']");
    const passwordValidationSpan = document.querySelector("[data-valmsg-for='Password']");
    const passwordHelp = document.getElementById("passwordHelp");

    if (passwordInput && passwordValidationSpan && passwordHelp) {
        const observer = new MutationObserver(function () {
            if (passwordValidationSpan.textContent) {
                passwordHelp.setAttribute("hidden", "true");
            } else {
                passwordHelp.removeAttribute("hidden");
            }
        });

        observer.observe(passwordValidationSpan, { childList: true });

        passwordInput.addEventListener("input", function () {
            observer.disconnect();
            if (passwordValidationSpan.textContent) {
                passwordHelp.setAttribute("hidden", "true");
            } else {
                passwordHelp.removeAttribute("hidden");
            }
            observer.observe(passwordValidationSpan, { childList: true });
        });
    }
});