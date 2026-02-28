using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.Attribute;
using CommunicationAssistantApp.Models;
using CommunicationAssistantApp.Models.Devices;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HandyControl.Controls;

namespace CommunicationAssistantApp.ViewModels.DialogViewModels
{
    public partial class ModbusTcpDeviceViewModel : DeviceViewModelBase
    {
        public ModbusTcpDeviceViewModel()
            : this(null) { }

        public ModbusTcpDeviceViewModel(IDevice device)
        {
            var modbusTcpDevice = device as ModbusTcpDevice;
            if (modbusTcpDevice is not null)
            {
                this.DeviceName = modbusTcpDevice.DeviceName;
                this.Ip = modbusTcpDevice.DeviceName;
                this.Port = modbusTcpDevice.Port;
            }
        }

        [ObservableProperty]
        private string _deviceName;

        [ObservableProperty]
        private string _ip;

        [ObservableProperty]
        private int _port;

        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            if (navigationContext.Parameters.TryGetValue("deviceInfo", out ModbusTcpDevice device))
            {
                this.DeviceName = device.DeviceName;
                this.Ip = device.Ip;
                this.Port = device.Port;
            }
        }

        public override void OnNavigatedFrom(NavigationContext navigationContext)
        {
            navigationContext.Parameters.Add(
                "deviceInfo",
                new ModbusTcpDevice(Ip, Port, DeviceName) { UpdateTime = DateTime.Now }
            );
        }

        //添加设备
        public override IDevice Add()
        {
            if (string.IsNullOrEmpty(DeviceName))
            {
                Growl.Error("设备名称不能为空", "AddResult");
                return null;
            }
            if (string.IsNullOrEmpty(Ip))
            {
                Growl.Error("Ip不能为空", "AddResult");
                return null;
            }

            return new ModbusTcpDevice(Ip, Port, DeviceName);
        }
    }
}
