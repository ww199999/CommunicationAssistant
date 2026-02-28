using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.Attribute;
using CommunicationAssistantApp.Models;
using CommunicationAssistantApp.Models.Devices;
using CommunicationAssistantApp.Models.Enums;
using CommunicationAssistantApp.Views.DialogViews;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HandyControl.Controls;

namespace CommunicationAssistantApp.ViewModels.DialogViewModels
{
    public partial class ModbusRtuDeviceViewModel : DeviceViewModelBase
    {
        [ObservableProperty]
        private string _deviceName;

        [ObservableProperty]
        private string _comPort;

        [ObservableProperty]
        private BaudRate _baudRate = BaudRate._9600;

        [ObservableProperty]
        private Parity _parity = Parity.None;

        [ObservableProperty]
        private DataBits _dataBits = DataBits._8;

        [ObservableProperty]
        private StopBits _stopBits = StopBits.One;

        public ModbusRtuDeviceViewModel()
            : this(null) { }

        public ModbusRtuDeviceViewModel(IDevice device)
        {
            if (device is ModbusRtuDevice modbusRtuDevice)
            {
                this.DeviceName = modbusRtuDevice.DeviceName;
                this.BaudRate = modbusRtuDevice.BaudRate;
                this.ComPort = modbusRtuDevice.ComPort;
                this.DataBits = modbusRtuDevice.DataBits;
                this.StopBits = modbusRtuDevice.StopBits;
                this.Parity = modbusRtuDevice.Prtity;
            }
        }

        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            if (navigationContext.Parameters.TryGetValue("deviceInfo", out ModbusRtuDevice device))
            {
                this.DeviceName = device.DeviceName;
                this.ComPort = device.ComPort;
                this.BaudRate = device.BaudRate;
                this.Parity = device.Prtity;
                this.DataBits = device.DataBits;
                this.StopBits = device.StopBits;
            }
        }

        public override IDevice Add()
        {
            if (string.IsNullOrEmpty(DeviceName))
            {
                Growl.Error("设备名称不能为空", "AddResult");
                return null;
            }
            if (string.IsNullOrEmpty(ComPort))
            {
                Growl.Error("ComPort不能为空", "AddResult");
                return null;
            }

            return new ModbusRtuDevice(ComPort, BaudRate, DataBits, Parity, StopBits, DeviceName);
        }
    }
}
