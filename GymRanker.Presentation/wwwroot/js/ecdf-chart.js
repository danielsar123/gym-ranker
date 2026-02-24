(function () {

    if (!window.ecdfConfig) return;

    const {
        pct,
        values,
        pcts,
        userX,
        xUnit,
        xLabel,
        yLabel
    } = window.ecdfConfig;

    const ecdfCanvas = document.getElementById('ecdfChart');
    const donutCanvas = document.getElementById('percentileDonut');

    if (!ecdfCanvas) return;

    const toLb = (xUnit || '').toLowerCase() === 'lb';
    const KG_TO_LB = 2.20462;

    const plotValuesFull = (Array.isArray(values) ? values.slice() : [])
        .map(v => toLb ? +(v * KG_TO_LB).toFixed(2) : v);

    const plotUserX = (userX === null || userX === undefined)
        ? null
        : (toLb ? +(userX * KG_TO_LB).toFixed(6) : +userX);

    let xLabelFinal = xLabel || 'Value';

    if (toLb) {
        if (/\(kg\)/i.test(xLabelFinal)) {
            xLabelFinal = xLabelFinal.replace(/\(kg\)/i, "(lb)");
        } else if (!/\((lb|kg)\)/i.test(xLabelFinal)) {
            xLabelFinal = `${xLabelFinal} (lb)`;
        }
    }

    function downsampleDots(xArr, yArr, stepPct = 5) {
        if (!Array.isArray(xArr) || !Array.isArray(yArr) || xArr.length !== yArr.length)
            return [];

        const out = [];
        let nextThreshold = 0;

        for (let i = 0; i < xArr.length; i++) {
            const y = yArr[i];
            if (y >= nextThreshold || i === 0 || i === xArr.length - 1) {
                out.push({ x: xArr[i], y });
                nextThreshold = Math.floor(y / stepPct) * stepPct + stepPct;
                if (nextThreshold > 100) nextThreshold = 100;
            }
        }

        return out;
    }

    const pointsFull = plotValuesFull.map((x, i) => ({ x, y: pcts[i] }));
    const pointsDots = downsampleDots(plotValuesFull, pcts, 5);

    function renderECDF() {

        if (!pointsFull.length) {
            renderDonut();
            return;
        }

        const dsLine = {
            label: 'Percentile Curve',
            data: pointsFull,
            parsing: false,
            showLine: true,
            stepped: true,
            pointRadius: 0,
            borderWidth: 2
        };

        const dsDots = {
            label: 'Samples',
            data: pointsDots,
            parsing: false,
            showLine: false,
            pointRadius: 3,
            hitRadius: 2
        };

        const dsUser = (plotUserX !== null)
            ? [{
                label: 'You',
                data: [{ x: plotUserX, y: pct }],
                parsing: false,
                showLine: false,
                pointRadius: 10,
                hitRadius: 3,
                borderWidth: 2
            }]
            : [];

        const pluginUserLine = {
            id: 'userVerticalLine',
            afterDraw(chart) {
                if (plotUserX === null) return;

                const { ctx, chartArea, scales: { x } } = chart;

                const px = x.getPixelForValue(plotUserX);

                ctx.save();
                ctx.beginPath();
                ctx.setLineDash([1,1]);
                ctx.moveTo(px, chartArea.top);
                ctx.lineTo(px, chartArea.bottom);
                ctx.lineWidth = 2;
                ctx.strokeStyle = 'rgba(255, 140, 0, 0.75)';
                ctx.stroke();
                ctx.restore();


            }
        };
        
        new Chart(ecdfCanvas.getContext('2d'), {
            type: 'scatter',
            data: { datasets: [dsLine, dsDots, ...dsUser] },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                interaction: { mode: 'nearest', intersect: true },
                plugins: {
                    legend: { position: 'bottom' },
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

                                if (context.dataset.label === "You") {
                                    return [
                                        "You",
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
                        title: {
                            display: true,
                            text: xLabelFinal
                        }
                    },
                    y: {
                        min: 0,
                        max: 100,
                        title: {
                            display: true,
                            text: yLabel || 'Percentile (%)'
                        }
                    }
                }
            },
            plugins: [pluginUserLine]
        });
    }

    function renderDonut() {
        if (!donutCanvas) return;

        new Chart(donutCanvas.getContext('2d'), {
            type: 'doughnut',
            data: {
                labels: ['You', 'Remainder'],
                datasets: [{
                    data: [pct, Math.max(0, 100 - pct)],
                    borderWidth: 0
                }]
            }
        });
    }

    renderECDF();

})();
