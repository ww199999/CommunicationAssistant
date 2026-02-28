using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.Attribute;
using CommunicationAssistantApp.Models;
using CommunicationAssistantApp.Models.Devices;
using CommunicationAssistantApp.Models.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HandyControl.Controls;

namespace CommunicationAssistantApp.ViewModels.DialogViewModels
{
    public partial class SiemensDeviceViewModel : DeviceViewModelBase
    {
        public SiemensDeviceViewModel()
            : this(null) { }

        public SiemensDeviceViewModel(IDevice device)
        {
            if (device is SiemensDevice siemensDevice)
            {
                this.DeviceName = siemensDevice.DeviceName;
                this.Ip = siemensDevice.Ip;
                this.Port = siemensDevice.Port;
                this.Rack = siemensDevice.Rack;
                this.Slot = siemensDevice.Slot;
                this.SiemensType = siemensDevice.SiemensType;
            }
        }

        [ObservableProperty]
        private string _deviceName;

        [ObservableProperty]
        private string _ip;

        [ObservableProperty]
        private int _port;

        [ObservableProperty]
        private int _rack; //机架

        [ObservableProperty]
        private int _slot; //插槽

        [ObservableProperty]
        private SiemensType _siemensType;

        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            if (navigationContext.Parameters.TryGetValue("deviceInfo", out SiemensDevice device))
            {
                this.DeviceName = device.DeviceName;
                this.Ip = device.Ip;
                this.Port = device.Port;
                this.Slot = device.Slot;
                this.Rack = device.Rack;
                this.SiemensType = device.SiemensType;
            }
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
            return new SiemensDevice(Ip, Port, DeviceName, Rack, Slot, SiemensType);
        }
    }
}
