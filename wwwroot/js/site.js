// Karnel Travel Guide client-side helpers: highlights active navigation links cleanly.
document.addEventListener("DOMContentLoaded", function () {
    const currentPath = window.location.pathname.toLowerCase();
    document.querySelectorAll(".ktg-navbar .nav-link").forEach(function (link) {
        const href = (link.getAttribute("href") || "").toLowerCase();
        if (href && href !== "/" && currentPath.startsWith(href)) {
            link.classList.add("active", "fw-bold", "text-warning");
        } else if (href === "/" && (currentPath === "/" || currentPath === "/home" || currentPath === "/home/index")) {
            link.classList.add("active", "fw-bold", "text-warning");
        }
    });
});
