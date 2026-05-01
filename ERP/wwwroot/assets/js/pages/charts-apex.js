function renderchart(arrywithdraw, arrydeposit, arryfranchise, arrynoofdeposit, arrynoofwithdraw, arrybonus, arrynoofbonus,arrymerge) {
    $("#divloading").hide();
    $("#submit").prop("disabled", false);
    $("#divdashchart1").show(); 
    $("#divdashchart2").show();
    
    var options = {
        series: [{
            name: 'Withdraw',
            data: arrywithdraw,
        }, {
            name: 'Deposit',
            data: arrydeposit
            }
            , {
                name: 'Bonus',
                data: arrybonus
            } 
        ],
        chart: {
            height: 350,
            type: 'bar',
        },
        plotOptions: {
            bar: {
                horizontal: false,
                columnWidth: '55%',
                endingShape: 'rounded',
                borderRadius: 10,
                dataLabels: {
                    position: 'bottom', // top, center, bottom
                },
            }
        },
        colors: ['#ec407a', '#66bb6a', '#267ec3'],
        xaxis: {
            categories: arryfranchise, 
            labels: {
                style: {
                    colors: "#40475c",
                    fontSize: '13px'
                }
            },
            position: 'top',
            axisBorder: {
                show: true
            },
            axisTicks: {
                show: false
            },
            crosshairs: {
                fill: {
                    type: 'gradient',
                    gradient: {
                        shade: 'dark',
                        type: "horizontal",
                        shadeIntensity: 1,
                        gradientToColors: ['#d81b60', '#43a047', '#267ec3'],
                        inverseColors: true,
                        opacityFrom: 0.5,
                        opacityTo: 1,
                        stops: [0, 50, 100],
                        colorStops: []
                    }
                }
            }
        },
        stroke: {
            show: true,
            width: 2,
            colors: ['transparent']
        },
        fill: {
            opacity: 1
        },
        dataLabels: {
            enabled: false
        }, 
        yaxis: {
            labels: {
                formatter: function (value) {                  
                    return convertToInternationalCurrencySystem(value)
                }
            },
           // min: 10,
            axisBorder: {
                show: false
            },
            axisTicks: {
                show: false,
            },
            offsetY: -20
        }
    };

    var chart = new ApexCharts(document.querySelector("#dashchart1"), options);
    chart.render();

    var options1 = {
        series: arrymerge,    
        chart: {
            height: 'auto',
            type: 'donut',
        },
        colors: ['#66bb6a', '#267ec3', '#ec407a', '#feb019', '#ccc', '#8d8b8b', '#00acc1'],
        labels: ['Deposit', 'No of Deposit', 'Withdraw', 'No of Withdraw', 'Bonus', 'No of Bonus', 'GGR'],
        fill: {
            type: 'gradient',
            gradient: {
                shade: 'dark',
                type: "horizontal",
                shadeIntensity: 1,
                gradientToColors: ['#43a047', '#267ec3', '#d81b60', '#feb019', '#ccc', '#8d8b8b', '#26c6da'], 
                inverseColors: true,
                opacityFrom: 0.5,
                opacityTo: 1,
                stops: [0, 50, 100],
                colorStops: []
            }
        },
        dataLabels: {
            enabled: false
        },
        legend: {            formatter: function (val, opts) {
                return val + " - " + opts.w.globals.series[opts.seriesIndex]
            }
        }, 
        responsive: [{
            breakpoint: 480,
            options: {
                chart: {
                    width: 200
                },
                legend: {
                    position: 'bottom'
                }
            }
        }]
    };

    var chart1 = new ApexCharts(document.querySelector("#dashchart2"), options1);
    chart1.render();
}
function FTDchart(ftddeposit, ftdwithdrawals, arryftd) {
     
    $("#divftdchart").show(); 
    var options = {
        series: arryftd,
        chart: {
            height: 'auto',
            type: 'donut',
        },
        colors: ['#66bb6a', '#267ec3', '#ec407a', '#feb019'],
        labels: ['Deposit', 'No of Deposit', 'WithDraw', 'No of WithDraw'],
        fill: {
            type: 'gradient',
            gradient: {
                shade: 'dark',
                type: "horizontal",
                shadeIntensity: 1,
                gradientToColors: ['#43a047', '#267ec3', '#d81b60', '#feb019'],
                inverseColors: true,
                opacityFrom: 0.5,
                opacityTo: 1,
                stops: [0, 50, 100],
                colorStops: []
            }
        },
        dataLabels: {
            enabled: false
        },
        legend: {
            formatter: function (val, opts) {
                return val + " - " + opts.w.globals.series[opts.seriesIndex]
            }
        },         
        responsive: [{
            breakpoint: 480,
            options: {
                chart: {
                    width: 200
                },
                legend: {
                    position: 'bottom'
                }
            }
        }]
    };

    var chart = new ApexCharts(document.querySelector("#dashchart3"), options);
    chart.render();
 
}

function convertToInternationalCurrencySystem(labelValue) {

    // Nine Zeroes for Billions
    return Math.abs(Number(labelValue)) >= 1.0e+9

        ? (Math.abs(Number(labelValue)) / 1.0e+9).toFixed(2) + "B"
        // Six Zeroes for Millions 
        : Math.abs(Number(labelValue)) >= 1.0e+6

            ? (Math.abs(Number(labelValue)) / 1.0e+6).toFixed(2) + "M"
            // Three Zeroes for Thousands
            : Math.abs(Number(labelValue)) >= 1.0e+3

                ? (Math.abs(Number(labelValue)) / 1.0e+3).toFixed(2) + "K"

                : Math.abs(Number(labelValue));

}