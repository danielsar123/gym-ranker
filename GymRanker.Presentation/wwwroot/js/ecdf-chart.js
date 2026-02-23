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
        const pluginArrow = {
            id: 'userArrow',
            afterDatasetsDraw(chart) {
                if (plotUserX === null) return;

                const { ctx, chartArea, scales: { x, y } } = chart;

                const px = x.getPixelForValue(plotUserX);
                const py = y.getPixelForValue(pct);

                const margin = 14;
                const offset = 80;

                let fromX = px - offset;
                let fromY = py - offset;

                // --- EDGE AWARE POSITIONING ---

                // If near top → move arrow below point
                if (py < chartArea.top + offset) {
                    fromY = py + offset;
                }

                // If near bottom → move arrow above
                if (py > chartArea.bottom - offset) {
                    fromY = py - offset;
                }

                // If near right → move arrow left
                if (px > chartArea.right - offset) {
                    fromX = px - offset;
                }

                // If near left → move arrow right
                if (px < chartArea.left + offset) {
                    fromX = px + offset;
                }

                // Clamp inside chart bounds
                fromX = Math.max(chartArea.left + margin,
                    Math.min(fromX, chartArea.right - margin));

                fromY = Math.max(chartArea.top + margin,
                    Math.min(fromY, chartArea.bottom - margin));

                // --- DRAW ARROW ---
                const markerRadius = 10;
                const angle = Math.atan2(py - fromY, px - fromX);

                const tipX = px - markerRadius * Math.cos(angle);
                const tipY = py - markerRadius * Math.sin(angle);

                ctx.save();

                // Line
                ctx.beginPath();
                ctx.moveTo(fromX, fromY);
                ctx.lineTo(tipX, tipY);
                ctx.lineWidth = 2;
                ctx.strokeStyle = 'rgba(255,140,0,0.95)';
                ctx.stroke();

                // Arrow head
                const headLen = 10;

                ctx.beginPath();
                ctx.moveTo(tipX, tipY);
                ctx.lineTo(
                    tipX - headLen * Math.cos(angle - Math.PI / 6),
                    tipY - headLen * Math.sin(angle - Math.PI / 6)
                );
                ctx.lineTo(
                    tipX - headLen * Math.cos(angle + Math.PI / 6),
                    tipY - headLen * Math.sin(angle + Math.PI / 6)
                );
                ctx.closePath();
                ctx.fillStyle = 'rgba(255,140,0,0.95)';
                ctx.fill();

                // Label
                ctx.font = '600 13px system-ui, -apple-system, Segoe UI, Roboto, Helvetica, Arial';
                ctx.fillStyle = 'rgba(33,37,41,0.95)';
                ctx.fillText('You', fromX - 6, fromY - 6);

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
                    tooltip: { enabled: true }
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
            plugins: [pluginArrow]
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
