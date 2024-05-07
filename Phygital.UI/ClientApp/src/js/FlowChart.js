import Chart from 'chart.js/auto';
import { getRelativePosition } from 'chart.js/helpers';

// Define the context from a canvas with id 'chart'
var ctx = document.getElementById('chart').getContext('2d');

// Define the data for your chart
var data = {
    labels: Object.keys(chartData),
    datasets: [{
        label: 'Total Participants',
        data: Object.values(chartData),
        backgroundColor: 'rgba(75, 192, 192, 0.2)',
        borderColor: 'rgba(75, 192, 192, 1)',
        borderWidth: 1
    }]
};

const chart = new Chart(ctx, {
    type: 'bar', // Changed from 'line' to 'bar'
    data: data,
    options: {
        onClick: (e) => {
            const canvasPosition = getRelativePosition(e, chart);

            // Substitute the appropriate scale IDs
            const dataX = chart.scales.x.getValueForPixel(canvasPosition.x);
            const dataY = chart.scales.y.getValueForPixel(canvasPosition.y);

            // Handle the dataX and dataY values
            console.log(`Clicked at x: ${dataX}, y: ${dataY}`);
        }
    }
});