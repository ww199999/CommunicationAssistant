using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using CommunicationAssistantApp.Models;
using CommunicationAssistantApp.Models.Devices;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DryIoc.ImTools;
using HandyControl.Controls;

namespace CommunicationAssistantApp.ViewModels
{
    public partial class VariableMonitorViewModel : ObservableObject
    {
        [ObservableProperty]
        MainModel _mainModel;

        [ObservableProperty]
        Variable _variable = new();

        [ObservableProperty]
        string _deviceName;

        [ObservableProperty]
        Variable _selectedVariable;

        [ObservableProperty]
        string _writeValue;

        public IEnumerable<IDevice> Devices
        {
            get => MainModel.Devices;
        }

        public VariableMonitorViewModel(MainModel mainModel)
        {
            this.MainModel = mainModel;
            FileterVariableData();
        }

        [ObservableProperty]
        private IEnumerable<Variable> _variables;

        [ObservableProperty]
        private string _searchText;

        [ObservableProperty]
        private string _searchType;

        partial void OnSearchTextChanged(string value)
        {
            FileterVariableData();
        }

        partial void OnSearchTypeChanged(string value)
        {
            FileterVariableData();
        }

        /// <summary>
        /// 刷新
        /// </summary>
        private void FileterVariableData()
        {
            var list = this.MainModel.Devices.SelectMany(d => d.Variables.Where(s => !s.IsDelete));
            if (this.SearchText == null)
            {
                this.Variables = list;
                return;
            }
            switch (this.SearchType)
            {
                case "设备名称":
                    this.Variables = list.Where(s => s.Device.DeviceName.Contains(this.SearchText));
                    break;
                case "变量名称":
                    this.Variables = list.Where(s => s.Name.Contains(this.SearchText));
                    break;
                case "变量地址":
                    this.Variables = list.Where(s => s.Address.Contains(this.SearchText));
                    break;
                case "变量倍率":
                    this.Variables = list.Where(s => s.Rate.ToString().Contains(this.SearchText));
                    break;
                case "数据类型":
                    this.Variables = list.Where(s =>
                        Enum.GetName(s.DataType).Contains(this.SearchText)
                    );
                    break;
                default:
                    this.Variables = list.ToList();
                    break;
            }
        }

        [RelayCommand]
        async Task AddVariable()
        {
            #region 检查
            if (Variable.Address == null || string.IsNullOrWhiteSpace(Variable.Address))
            {
                Growl.Error("请输入地址！");
                return;
            }
            var devicename = this.DeviceName;
            var device = MainModel.Devices.FindFirst(d => d.DeviceName == DeviceName);
            if (device == null)
            {
                Growl.Error("请输入正确的设备名称！");
                return;
            }

            if (!device.Connect().IsSucceed)
            {
                Growl.Error("设备连接失败！");
                return;
            }
            #endregion
            //测试连接

            var res = await device.ReadOneTime(Variable);
            if (!res.IsSucceed)
            {
                Growl.Error($"通讯错误，请检查地址是否正确:{res.Err}");
                return;
            }

            /*device.CanMonitor = false;
            var res = await Task.Run(() => device.Read(Variable.Address));
            device.CanMonitor = true;
            if (!res.IsSucceed)
            {
                Growl.Error($"通讯错误，请检查地址是否正确:{res.Err}");
                return;
            }*/

            //连接无异常，地址正确
            var monitorVariable = new Variable()
            {
                Address = Variable.Address,
                Name = Variable.Name,
                DataType = Variable.DataType,
                Rate = Variable.Rate,
                Device = device
            };
            var addRes = await device.AddVariable(monitorVariable);
            if (addRes.IsSucceed)
            {
                FileterVariableData();
                Growl.Success($"监控变量{monitorVariable.Name}添加成功！");
            }

            /*MainModel.VariableList.Add(monitorVariable);
            if (MainModel.MonitorDeviceVariableDic.ContainsKey(device))
            {
                MainModel.MonitorDeviceVariableDic[device].Add(monitorVariable);
            }
            else
            {
                var variables = new List<Variable>() { monitorVariable };
                MainModel.MonitorDeviceVariableDic.TryAdd(device, variables);
            }*/


            /*if(!MainModel.ChartValues.ContainsKey(monitorVariable))
            {
                MainModel.ChartValues.TryAdd(monitorVariable, new());
            }*/
        }

        [RelayCommand]
        async Task WriteVariable()
        {
            var res = await SelectedVariable.Device.WriteValue(SelectedVariable, WriteValue);
            if (res.IsSucceed)
            {
                Growl.Info(" 写入成功");
            }
            else
            {
                Growl.Info("写入失败");
            }
        }

        [RelayCommand]
        async Task Delete()
        {
            await SelectedVariable.Device.DeleteVariable(Variable);
            FileterVariableData();
        }
    }
}
