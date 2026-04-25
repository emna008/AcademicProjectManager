window.dashboardCharts = (() => {
    let statusChart = null;
    let memberChart = null;

    function renderStatusPie(todo, inProgress, done) {
        const ctx = document.getElementById("statusPieChart");
        if (!ctx) return;

        if (statusChart) {
            statusChart.destroy();
        }

        statusChart = new Chart(ctx, {
            type: "pie",
            data: {
                labels: ["Todo", "In Progress", "Done"],
                datasets: [{
                    data: [todo, inProgress, done],
                    backgroundColor: ["#ffc107", "#0d6efd", "#198754"]
                }]
            }
        });
    }

    function renderMemberBar(memberNames, priorityScores) {
        const ctx = document.getElementById("memberBarChart");
        if (!ctx) return;

        if (memberChart) {
            memberChart.destroy();
        }

        memberChart = new Chart(ctx, {
            type: "bar",
            data: {
                labels: memberNames,
                datasets: [{
                    label: "Priority Score",
                    data: priorityScores,
                    backgroundColor: "#6f42c1"
                }]
            },
            options: {
                scales: {
                    y: { beginAtZero: true }
                }
            }
        });
    }

    return {
        renderStatusPie,
        renderMemberBar
    };
})();

