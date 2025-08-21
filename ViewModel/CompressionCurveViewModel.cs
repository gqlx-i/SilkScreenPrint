using IModule.FDLPT.Common;
using IModule.FDLPT.PLC;
using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Master.Core.Module;
using MathNet.Numerics;
using SkiaSharp;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using Timer = System.Timers.Timer;

namespace IModule.FDLPT.ViewModel
{
    public partial class CompressionCurveViewModel : ObservableRecipient
    {
        Timer _timer = new Timer();
        IPLCOperation _plc;

        [ObservableProperty]
        private ISeries[] _series;
        [ObservableProperty]
        private Axis[] _xAxes;
        [ObservableProperty]
        private Axis[] _yAxes;

        public CompressionCurveViewModel()
        {
            _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();
            _timer.Interval = 10;
            _timer.Elapsed += _timer_Elapsed;
            _timer.Start();

            Inital();
        }

        private async void _timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            var taskX = _plc.ReadAsync<short>("印刷.状态.印刷位置采样", 200);
            var taskY = _plc.ReadAsync<short>("印刷.状态.压缩位置采样", 200);
            await Task.WhenAll(taskX, taskY);

            if (taskX.Result.IsSuccess && taskY.Result.IsSuccess)
            {
                UpdateChart(taskX.Result.Content, taskY.Result.Content);
            }
        }
        private void Inital()
        {
            Series = new ISeries[] { new LineSeries<short>() { Values = new short[] { },
                DataLabelsFormatter = (o)=> o.ToString(),
                DataLabelsPosition = DataLabelsPosition.Top
            } };

            XAxes = new Axis[]
            {
                new Axis
                {
                    MinLimit = 0,
                    MaxLimit = 200,
                    Name = "Pos(mm)",
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Blue),
                    TextSize = 20,
                    LabelsRotation = 90,
                    ZeroPaint = new SolidColorPaint(SKColors.Black),
                    //ForceStepToMin = true,
                    //SeparatorsPaint = new SolidColorPaint(SKColors.LightSlateGray) { StrokeThickness = 2 },
                }
            };

            YAxes = new Axis[]
            {
                new Axis
                {
                    MinLimit = 0,
                    Name = "Value(um)",
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Blue),
                    TextSize = 20,
                    ZeroPaint = new SolidColorPaint(SKColors.Black),
                    //SeparatorsPaint = new SolidColorPaint(SKColors.LightSlateGray) { StrokeThickness = 2 }
                }
            };
        }

        public void UpdateChart(short[] x, short[] y)
        {
            Series[0].Values = y;
            XAxes[0].Labels = x.Select(o => o.ToString()).ToList();
        }

        public void Exit()
        {
            _timer.Dispose();
            _timer = null;
        }
    }
}
