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
    public partial class OmronFinsDeviceViewModel : DeviceViewModelBase
    {
        public OmronFinsDeviceViewModel()
            : this(null) { }

        public OmronFinsDeviceViewModel(IDevice device)
        {
            if (device is OmronFinsDevice omronFinsDevice)
            {
                this.DeviceName = omronFinsDevice.DeviceName;
                this.Ip = omronFinsDevice.Ip;
                this.Port = omronFinsDevice.Port;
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
            if (navigationContext.Parameters.TryGetValue("deviceInfo", out OmronFinsDevice device))
            {
                this.DeviceName = device.DeviceName;
                this.Ip = device.Ip;
                this.Port = device.Port;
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

            return new OmronFinsDevice(Ip, Port, DeviceName);
        }
    }
}
