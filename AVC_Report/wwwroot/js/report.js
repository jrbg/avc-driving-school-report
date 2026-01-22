document.addEventListener("DOMContentLoaded", function () {

    // 🔥 Compute dashboard immediately after table is rendered
    updateTotals();

    // Modal buttons (if present)
    const btnOpen = document.getElementById("btnViewSummary");
    const btnClose = document.getElementById("btnCloseSummary");

    if (btnOpen) btnOpen.addEventListener("click", openSummaryModal);
    if (btnClose) btnClose.addEventListener("click", closeSummaryModal);
});

/* =========================
   CORE TOTALS FUNCTION
========================= */
function updateTotals() {

    const rows = document.querySelectorAll("tbody tr[data-transaction]");

    let totalTransactions = 0;
    let totalSales = 0;
    let pdcCount = 0;
    let pdcSales = 0;
    let tdcCount = 0;
    let tdcSales = 0;

    rows.forEach(row => {
        const transaction = row.dataset.transaction;
        const amount = parseFloat(row.dataset.amount) || 0;

        totalTransactions++;
        totalSales += amount;

        if (transaction === "PDC") {
            pdcCount++;
            pdcSales += amount;
        }

        if (transaction === "TDC") {
            tdcCount++;
            tdcSales += amount;
        }
    });

    // 🧱 DASHBOARD
    setText("dashTotal", totalTransactions);
    setText("dashPdc", "₱ " + pdcSales.toLocaleString());
    setText("dashTdc", "₱ " + tdcSales.toLocaleString());
    setText("dashSales", "₱ " + totalSales.toLocaleString());

    // 🪟 MODAL (pre-fill)
    setText("summaryTotalTransactions", totalTransactions);
    setText("summaryPdcSales", "₱ " + pdcSales.toLocaleString());
    setText("summaryTdcSales", "₱ " + tdcSales.toLocaleString());
    setText("summaryTotalSales", "₱ " + totalSales.toLocaleString());
}

/* =========================
   MODAL
========================= */
function openSummaryModal() {
    updateTotals();
    const modal = document.getElementById("summaryModal");
    if (modal) modal.style.display = "flex";
}

function closeSummaryModal() {
    const modal = document.getElementById("summaryModal");
    if (modal) modal.style.display = "none";
}

/* =========================
   SAFE SETTER
========================= */
function setText(id, value) {
    const el = document.getElementById(id);
    if (el) el.innerText = value;
}
