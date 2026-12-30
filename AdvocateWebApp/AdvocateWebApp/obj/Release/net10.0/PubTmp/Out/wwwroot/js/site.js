// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


(function () {
    const el = document.getElementById("todayVisitCount");
    if (!el) return;

    function animateCount(target, durationMs = 900) {
        const startTime = performance.now();
        const safeTarget = Math.max(0, Number(target) || 0);

        function step(now) {
            const progress = Math.min((now - startTime) / durationMs, 1);
            // Ease-out cubic for crisp roll-to-stop
            const eased = 1 - Math.pow(1 - progress, 3);
            const current = Math.round(eased * safeTarget);
            el.textContent = current.toLocaleString("en-IN");

            if (progress < 1) {
                requestAnimationFrame(step);
            }
        }
        requestAnimationFrame(step);
    }

    fetch("/Client/VisitStats/TrackToday", {
        method: "POST",
        headers: { "X-Requested-With": "XMLHttpRequest" }
    })
        .then(res => res.ok ? res.json() : null)
        .then(data => {
            if (data && typeof data.todayCount === "number") {
                animateCount(data.todayCount, 950);
            }
        })
        .catch(() => {
            el.textContent = "—";
        });
})();