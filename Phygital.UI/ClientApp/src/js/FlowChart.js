import Chart from 'chart.js/auto';
import {getRelativePosition} from 'chart.js/helpers';


document.addEventListener('DOMContentLoaded', () => {
    const currentUrl = window.location.href;
    if (currentUrl.includes('/User/FlowChart')) {
        function prepareChartData(data) {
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
        document.getElementById('download').addEventListener('click', function () {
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

        document.getElementById('filter').addEventListener('click', function () {
            var selectedFlow = document.getElementById('flow').value;

            var filteredData = chartData;

            // Filter the data if a specific flow is selected
            if (selectedFlow != '0') {
                var chartDataArray = Object.keys(chartData).map(function (key) {
                    return {
                        FlowId: key,
                        TotalParticipants: chartData[key]
                    };
                });

                filteredData = {};
                chartDataArray.filter(function (data) {
                    return data.FlowId == selectedFlow;
                }).forEach(function (data) {
                    filteredData[data.FlowId] = data.TotalParticipants;
                });
            }


            chart.data = prepareChartData(filteredData);
            chart.update();
        });
    }
});