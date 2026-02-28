using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using CommunicationAssistantApp.Models;
using ScottPlot.ArrowShapes;
using ScottPlot.Plottables;
using ScottPlot.TickGenerators;

namespace CommunicationAssistantApp.Views
{
    /// <summary>
    /// ChartMonitorView.xaml 的交互逻辑
    /// </summary>
    public partial class ChartMonitorView : UserControl
    {
        public MainModel MainModel { get; set; }
        private object lockObj = new();

        private Dictionary<Variable, List<double>> chartValues = new();
        private int plotMaxPoint = 60 * 60;
        private int plotMaxLine = 100;
        private double period = 1.0 * 1 / 24 / 60 / 60;

        public ChartMonitorView(MainModel mainModel)
        {
            this.MainModel = mainModel;
            InitializeComponent();
            plotInit();
            plotInit();
            // concurrentDic
            //check uncheck dic.add(k,v) taskQueue.add(plot.add()) -> refreshMethord = for k : dic[k].add(k.value) -> taskQueue.add(plot.refresh)
            Task.Run(plotRefresh);
        }

        private void plotInit()
        {
            wpfPlot.Plot.Font.Automatic();
            wpfPlot.Plot.XLabel("时间");
            wpfPlot.Plot.YLabel("值");
            //wpfPlot.Plot.ShowLegend(ScottPlot.Edge.Right);
            var bottom = wpfPlot.Plot.Axes.DateTimeTicksBottom();
            var generator = (DateTimeAutomatic)bottom.TickGenerator;
            generator.LabelFormatter = TimeOnlyFormatter;
        }

        private async Task plotRefresh()
        {
            while (true)
            {
                lock (lockObj)
                {
                    foreach (var key in chartValues.Keys)
                    {
                        var varValues = chartValues[key];
                        var doubleValue = double.Parse(key.Value);
                        varValues.Add(doubleValue);
                    }
                    wpfPlot.Refresh();
                }
                await Task.Delay(1000);
            }
        }

        private async Task plotAdd(Variable variable)
        {
            var value = variable.Value;
            var parseValue = double.Parse(value);
            await Task.Run(() =>
            {
                lock (lockObj)
                {
                    List<double> values = null;
                    if (!this.chartValues.TryGetValue(variable, out values))
                    {
                        values = new List<double>();
                        this.chartValues.Add(variable, values);
                    }
                    values.Add(parseValue);
                    var signalPlot = wpfPlot.Plot.Add.Signal(values, period);
                    signalPlot.Data.XOffset = DateTime.Now.ToOADate();
                    signalPlot.LegendText = variable.Name;
                }
            });

            //await plotChannelWriter.WriteAsync(() =>
            //{
            //    var values = MainModel.ChartValues.GetOrAdd(variable, new List<double>());
            //    var b = double.TryParse(variable.Value, out var doubleValue);
            //    values.Add(doubleValue);
            //    var signalPlot = wpfPlot.Plot.Add.Signal(values, period);
            //    signalPlot.Data.XOffset = DateTime.Now.ToOADate();
            //    signalPlot.LegendText = variable.Name;
            //});
        }

        private async Task plotRemove(Variable variable)
        {
            await Task.Run(() =>
            {
                lock (lockObj)
                {
                    var res = this.chartValues.Remove(variable, out var _);
                    var signal = wpfPlot.Plot.PlottableList.FirstOrDefault(p =>
                        ((Signal)p).LegendText == variable.Name
                    );
                    if (signal != null)
                    {
                        wpfPlot.Plot.Remove(signal);
                    }
                }
            });

            //await plotChannelWriter.WriteAsync(() =>
            //{
            //    var res = MainModel.ChartValues.Remove(variable, out var values);
            //    var signal = wpfPlot.Plot.PlottableList.FirstOrDefault(p =>
            //        ((Signal)p).LegendText == variable.Name
            //    );
            //    if (signal != null)
            //    {
            //        wpfPlot.Plot.Remove(signal);
            //    }
            //});
        }

        private string TimeOnlyFormatter(DateTime time)
        {
            return TimeOnly.FromDateTime(time).ToLongTimeString();
        }

        private async void Variable_Checked(object sender, RoutedEventArgs e)
        {
            var cbx = sender as CheckBox;
            var variable = cbx.DataContext as Variable;
            if (variable is not null)
            {
                await plotAdd(variable);
            }
        }

        private async void Variable_Unchecked(object sender, RoutedEventArgs e)
        {
            var cbx = sender as CheckBox;
            var variable = cbx.DataContext as Variable;
            if (variable is not null)
            {
                await plotRemove(variable);
            }
        }
    }
}
