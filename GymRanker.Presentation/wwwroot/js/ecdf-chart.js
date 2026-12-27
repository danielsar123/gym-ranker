(function () {

    "use strict";
    const config = document.getElementById("ecdf-data");
    const ecdfCanvas = document.getElementById("ecdfChart");
    if (!config || !ecdfCanvas) return;
    if (typeof Chart === "undefined") {
        ecdfCanvas.parentElement.hidden = true;
        return;
    }

    const {
        pct,
        values,
        pcts,
        userX,
        lbPerKg,
        xUnit,
        xLabel,
        yLabel
    } = JSON.parse(config.textContent);

    const toLb = (xUnit || '').toLowerCase() === 'lb';

    const plotValuesFull = (Array.isArray(values) ? values.slice() : [])
        .map(v => toLb ? v * lbPerKg : v);

    const plotUserX = (userX === null || userX === undefined)
        ? null
        : (toLb ? +(userX * lbPerKg).toFixed(6) : +userX);

    let xLabelFinal = xLabel || 'Value';

    if (toLb) {
        if (/\(kg\)/i.test(xLabelFinal)) {
            xLabelFinal = xLabelFinal.replace(/\(kg\)/i, "(lb)");
        } else if (!/\((lb|kg)\)/i.test(xLabelFinal)) {
            xLabelFinal = `${xLabelFinal} (lb)`;
        }
    }

    const pointsFull = plotValuesFull.map((x, i) => ({ x, y: pcts[i] }));

    function renderECDF() {

        const dsLine = {
            label: 'Comparison group',
            data: pointsFull,
            parsing: false,
            showLine: true,
            stepped: true,
            pointRadius: 0,
            pointHitRadius: 10,
            borderColor: '#343e50',
            backgroundColor: '#343e50',
            borderWidth: 2
        };

        const dsUser = (plotUserX !== null)
            ? [{
                label: 'You',
                data: [{ x: plotUserX, y: pct }],
                parsing: false,
                showLine: false,
                pointRadius: 7,
                backgroundColor: '#da3026',
                borderColor: '#ffffff',
                hitRadius: 30,
                borderWidth: 2
            }]
            : [];

        const panel = document.getElementById("lift-target");
        const readTarget = () => ({
            x: Number(panel.dataset.weight),
            y: Number(panel.dataset.percentile)
        });
        const dsTarget = panel?.dataset.weight ? [{
            label: 'Target',
            data: [readTarget()],
            parsing: false,
            pointStyle: 'rectRot',
            pointRadius: 8,
            hitRadius: 12,
            backgroundColor: '#00766e',
            borderColor: '#ffffff',
            borderWidth: 2
        }] : [];

        const pluginUserLine = {
            id: 'userVerticalLine',
            beforeDatasetsDraw(chart) {
                if (plotUserX === null) return;

                const { ctx, chartArea, scales: { x } } = chart;

                const px = x.getPixelForValue(plotUserX);

                ctx.save();
                ctx.beginPath();
                ctx.setLineDash([4,4]);
                ctx.moveTo(px, chartArea.top);
                ctx.lineTo(px, chartArea.bottom);
                ctx.lineWidth = 1.5;
                ctx.strokeStyle = '#da30269c';
                ctx.stroke();
                ctx.restore();


            }
        };
        
        const chart = new Chart(ecdfCanvas.getContext('2d'), {
            type: 'scatter',
            data: { datasets: [...dsUser, ...dsTarget, dsLine] },
            options: {
                responsive: true,
                animation: false,
                maintainAspectRatio: false,
                interaction: { mode: 'nearest', intersect: true },
                plugins: {
                    legend: { position: 'bottom', labels: { usePointStyle: true, boxWidth: 9, padding: 18, color: '#343e50' } },
                    tooltip: {
                        enabled: true,
                        callbacks: {
                            label: function (context) {

                                const x = context.raw.x.toFixed(2);
                                const y = context.raw.y.toFixed(2);

                                let xAxisLabel =
                                    context.chart.options.scales.x.title.text || "Value";

                                // Extract unit if present (e.g., "Squat (lb)")
                                const unitMatch = xAxisLabel.match(/\((.*?)\)/);
                                const unit = unitMatch ? unitMatch[1] : null;

                                // Remove unit from label
                                const metricName = xAxisLabel.replace(/\(.*?\)/, "").trim();

                                if (context.dataset.label === "You" || context.dataset.label === "Target") {
                                    return [
                                        context.dataset.label,
                                        unit
                                            ? `${metricName}: ${x} ${unit}`
                                            : `${metricName}: ${x}`,
                                        `Percentile: ${y}%`
                                    ];
                                }

                                return [
                                    unit
                                        ? `${metricName}: ${x} ${unit}`
                                        : `${metricName}: ${x}`,
                                    `Percentile: ${y}%`
                                ];
                            }
                        }
                    }
                },
                scales: {
                    x: {
                        type: 'linear',
                        grid: { display: false },
                        ticks: { maxTicksLimit: 6, maxRotation: 0, color: '#555d69' },
                        title: {
                            display: true,
                            text: xLabelFinal
                        }
                    },
                    y: {
                        min: 0,
                        max: 100,
                        grid: { color: '#e6e8eb' },
                        ticks: { stepSize: 20, color: '#555d69' },
                        title: {
                            display: true,
                            text: yLabel || 'Percentile (%)'
                        }
                    }
                }
            },
            plugins: [pluginUserLine]
        });

        if (dsTarget.length) {
            panel.addEventListener("targetchange", () => {
                dsTarget[0].data[0] = readTarget();
                chart.update("none");
            });
        }
    }

    renderECDF();

})();
