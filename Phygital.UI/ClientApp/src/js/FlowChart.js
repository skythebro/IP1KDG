import Chart from 'chart.js/auto';

document.addEventListener('DOMContentLoaded', () => {
    if (document.getElementById('chartData')) {
        const chartData = JSON.parse(document.getElementById('chartData').value);
        if (chartData) {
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

                let ctx = document.getElementById('chart').getContext('2d');

                function aggregateData(data) {
                    const aggregatedData = {};

                    for (const key in data) {
                        if (aggregatedData[key]) {
                            aggregatedData[key] += data[key];
                        } else {
                            aggregatedData[key] = data[key];
                        }
                    }

                    return aggregatedData;
                }

                let chart = new Chart(ctx, {
                    type: 'bar',
                    data: prepareChartData(aggregateData(chartData)),
                    options: {
                        scales: {
                            x: {
                                title: {
                                    display: true,
                                    text: 'Flow'
                                }
                            },
                            y: {
                                title: {
                                    display: true,
                                    text: 'Deelnemers'
                                }
                            }
                        }
                    }
                });
                document.getElementById('download').addEventListener('click', function () {
                    let csv = 'User ID,Participation Count\n';
                    for (let userId in chartData) {
                        csv += userId + ',' + chartData[userId] + '\n';
                    }

                    let hiddenElement = document.createElement('a');
                    hiddenElement.href = 'data:text/csv;charset=utf-8,' + encodeURI(csv);
                    hiddenElement.target = '_blank';
                    hiddenElement.download = 'chartData.csv';
                    hiddenElement.click();
                });

                document.getElementById('filter').addEventListener('click', function () {
                    let selectedFlow = document.getElementById('flow').value;

                    let filteredData = {};

                    // Filter the data if a specific flow is selected
                    if (selectedFlow !== '0') {
                        filteredData[selectedFlow] = chartData[selectedFlow];
                    } else {
                        filteredData = chartData;
                    }

                    chart.data = prepareChartData(filteredData);
                    chart.update();
                });
            }
        }
    }
});