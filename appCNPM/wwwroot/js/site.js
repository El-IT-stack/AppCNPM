document.addEventListener("DOMContentLoaded", function () {
    const toast = document.querySelector(".floating-toast");
    if (toast) {
        setTimeout(() => toast.classList.add("show"), 80);
        setTimeout(() => toast.classList.remove("show"), 3500);
    }
});
