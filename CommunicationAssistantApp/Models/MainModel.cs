using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using CommunicationAssistantApp.Models.Devices;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HandyControl.Controls;
using IoTClient;

namespace CommunicationAssistantApp.Models
{
    public partial class MainModel : ObservableObject
    {
        [ObservableProperty]
        public ObservableCollection<IDevice> _devices = new();

        [ObservableProperty]
        public IDevice _currentDevice;

        [ObservableProperty]
        public bool _isModbusDevice;

        [ObservableProperty]
        ObservableCollection<Variable> _variableList = new();

        [ObservableProperty]
        bool _isStartMonitor = false;

        private ChannelWriter<(Variable, dynamic)> ReceiveChannelWriter;
        private ChannelReader<(Variable, dynamic)> ReceiveChannelReader;
        private ManualResetEvent ManualResetEvent = new(false);

        //SemaphoreSlim
        private SemaphoreSlim semaphoreSlim = new(10, 10);

        public ConcurrentDictionary<IDevice, List<Variable>> MonitorDeviceVariableDic = new();

        public ConcurrentDictionary<Variable, List<double>> ChartValues = new();

        public MainModel()
        {
            var channel = Channel.CreateUnbounded<(Variable, dynamic)>();
            this.ReceiveChannelWriter = channel.Writer;
            this.ReceiveChannelReader = channel.Reader;
            ManualResetEvent.Reset();
            Task.Run(ReceiveDataHandle);
            Task.Factory.StartNew(ReadData, TaskCreationOptions.LongRunning);
        }

        //dic<variable,dynamic> -> dic[variable].value = dynamicvalue, task.delay(1000)->        variable.value = dynamicvalue, chardic[variable].add(dynamicvalue);

        [RelayCommand]
        void StartMonitor()
        {
            this.IsStartMonitor = true;
            //信号量 放行
            this.ManualResetEvent.Set();
        }

        [RelayCommand]
        void StopMonitor()
        {
            this.IsStartMonitor = false;
            this.ManualResetEvent.Reset();
        }

        void ReadData()
        {
            Queue<(IDevice, Variable?)> deleteQueue = new();
            while (true)
            {
                while (deleteQueue.Count > 0)
                {
                    var (device, variable) = deleteQueue.Dequeue();
                    if (variable != null && !device.IsDelete)
                    {
                        MonitorDeviceVariableDic[device].Remove(variable);
                    }
                    else if (device.IsDelete)
                    {
                        MonitorDeviceVariableDic.Remove(device, out var deviceVariables);
                        if (deviceVariables != null)
                        {
                            foreach (var monitorVariable in deviceVariables)
                            {
                                monitorVariable.IsDelete = true;
                                Application.Current.Dispatcher.BeginInvoke(() =>
                                {
                                    VariableList.Remove(monitorVariable);
                                });
                            }
                        }
                    }
                }

                if (!IsStartMonitor)
                    ManualResetEvent.WaitOne();
                List<Task> tasks = new();

                foreach (var device in MonitorDeviceVariableDic.Keys)
                {
                    if (!IsStartMonitor)
                        ManualResetEvent.WaitOne();
                    semaphoreSlim.Wait();
                    var task = Task.Run(() =>
                    {
                        try
                        {
                            if (device.IsDelete)
                            {
                                deleteQueue.Enqueue((device, null));
                                return;
                            }
                            for (int i = 0; i < MonitorDeviceVariableDic[device].Count; i++)
                            {
                                if (device.IsDelete)
                                {
                                    deleteQueue.Enqueue((device, null));
                                    break;
                                }
                                while (!device.CanMonitor)
                                {
                                    Thread.Sleep(5);
                                }
                                var variable = MonitorDeviceVariableDic[device][i];
                                var res = device.Read(
                                    variable.Address,
                                    dataType: variable.DataType
                                );
                                if (variable.IsDelete)
                                {
                                    deleteQueue.Enqueue((device, variable));
                                }
                                this.ReceiveChannelWriter.TryWrite((variable, res));
                            }
                        }
                        finally
                        {
                            semaphoreSlim.Release();
                        }
                    });
                    tasks.Add(task);
                }
                Task.WhenAll(tasks).Wait();
            }
        }

        void ReceiveDataHandle()
        {
            ConcurrentDictionary<Variable, dynamic> variables = new();
            _ = Task.Run(async () =>
            {
                /*while (true)
                {
                   if(ReceiveChannelReader.TryRead(out var data))
                    {
                        if (data.Item2.IsSucceed)
                        {
                            if (!variables.ContainsKey(data.Item1))
                            {
                                variables.TryAdd(data.Item1, data.Item2);
                            }
                            else
                            {
                                variables[data.Item1] = data.Item2;//最大 最小 最新 平均？
                            }
                        }
                    }
                    
                }*/

                await foreach (var data in ReceiveChannelReader.ReadAllAsync())
                {
                    if (data.Item2.IsSucceed)
                    {
                        if (!variables.ContainsKey(data.Item1))
                        {
                            if (data.Item1.IsDelete)
                                continue;
                            variables.TryAdd(data.Item1, data.Item2);
                        }
                        else
                        {
                            if (data.Item1.IsDelete)
                            {
                                variables.Remove(data.Item1, out var val);
                            }
                            else
                            {
                                variables[data.Item1] = data.Item2; //最大 最小 最新 平均？
                            }
                        }
                    }
                    else
                    {
                        Growl.Error($"通讯错误：{data.Item2.Err}");
                    }
                }
            });

            Task.Run(() =>
            {
                while (true)
                {
                    if (IsStartMonitor)
                    {
                        foreach (Variable variable in variables.Keys)
                        {
                            var val = $"{variables[variable].Value}";
                            //variable.Value = val;
                            variable.SetVal(val);
                            //ChartValues[variable].Add(variables[variable].Value);
                        }
                    }

                    Thread.Sleep(1000);
                }
            });
        }

        public void DeleteDevice(IDevice device)
        {
            this.Devices.Remove(device);
        }
    }
}
