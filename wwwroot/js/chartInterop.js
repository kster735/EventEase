window.chartInterop = {
    charts: {},
    createChart: function (canvasId, config) {
        const ctx = document.getElementById(canvasId).getContext('2d');

        // if there is a chart on this canvas destroy it to replace it with the new data
        if (this.charts[canvasId]) {
            this.charts[canvasId].destroy();
        }

        // create new chart with updated data on the same canvas. 
        this.charts[canvasId] = new Chart(ctx, config);
    }
};
