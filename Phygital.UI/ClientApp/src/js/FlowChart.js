import Chart from 'chart.js/auto';
import { getRelativePosition } from 'chart.js/helpers';

// Dummy data for demonstration
/*var chartData = {
    'User1': 10,
    'User2': 20,
    'User3': 30
};*/

function prepareChartData(data) {
    console.log('Keys:', Object.keys(data));
    console.log('Values:', Object.values(data));
    return {
        labels: Object.keys(data),
        datasets: [{
            label: 'Total Participants',
            data: Object.values(data),
            backgroundColor: 'rgba(75, 192, 192, 0.2)',
            borderColor: 'rgba(75, 192, 192, 1)',
            borderWidth: 1
        }]
    };
}

var ctx = document.getElementById('chart').getContext('2d');

var chart = new Chart(ctx, {
    type: 'bar',
    data: prepareChartData(chartData),
    options: {
        scales: {
            x: {
                title: {
                    display: true,
                    text: 'Deelnemers'
                }
            }
        }
    }
});
console.log("Preparedchartdata: ", prepareChartData(chartData));
console.log('Chart Data:', chartData);

document.getElementById('download').addEventListener('click', function() {
    var csv = 'User ID,Participation Count\n';
    for (var userId in chartData) {
        csv += userId + ',' + chartData[userId] + '\n';
    }

    var hiddenElement = document.createElement('a');
    hiddenElement.href = 'data:text/csv;charset=utf-8,' + encodeURI(csv);
    hiddenElement.target = '_blank';
    hiddenElement.download = 'chartData.csv';
    hiddenElement.click();
});

document.getElementById('filter').addEventListener('click', function() {
    var selectedFlow = document.getElementById('flow').value;
    var startDate = document.getElementById('startDate').value;
    var endDate = document.getElementById('endDate').value;

    var filteredData = chartData;

    // Filter the data if a specific flow is selected
    if (selectedFlow != '0') {
        var chartDataArray = Object.keys(chartData).map(function(key) {
            return {
                FlowId: key,
                TotalParticipants: chartData[key]
            };
        });

        filteredData = {};
        chartDataArray.filter(function(data) {
            return data.FlowId == selectedFlow;
        }).forEach(function(data) {
            filteredData[data.FlowId] = data.TotalParticipants;
        });
    }

    // Further filter the data if start and end dates are selected
    if (startDate && endDate) {
        var startDateObj = new Date(startDate);
        var endDateObj = new Date(endDate);

        // Set the time for the end date to the end of the day
        endDateObj.setHours(23, 59, 59, 999);

        filteredData = {};
        for (var userId in chartData) {
            var userParticipationDate = new Date(userId);
            if (userParticipationDate >= startDateObj && userParticipationDate <= endDateObj) {
                filteredData[userId] = chartData[userId];
            }
        }
    }

    chart.data = prepareChartData(filteredData);
    chart.update();
});