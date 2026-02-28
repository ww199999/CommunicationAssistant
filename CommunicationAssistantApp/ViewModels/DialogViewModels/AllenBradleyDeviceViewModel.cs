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
using HandyControl.Data;

namespace CommunicationAssistantApp.ViewModels.DialogViewModels
{
    public partial class AllenBradleyDeviceViewModel : DeviceViewModelBase
    {
        public AllenBradleyDeviceViewModel()
            : this(null) { }

        public AllenBradleyDeviceViewModel(IDevice device)
        {
            if (device is AllenBradleyDevice allenBradleyDevice)
            {
                //复制
                this.DeviceName = allenBradleyDevice.DeviceName;
                this.Ip = allenBradleyDevice.Ip;
                this.Port = allenBradleyDevice.Port;
                this.Slot = allenBradleyDevice.Slot;
            }
        }

        [ObservableProperty]
        private string _deviceName;

        [ObservableProperty]
        private string _ip;

        [ObservableProperty]
        private int _port;

        [ObservableProperty]
        private int _slot; //插槽

        private IDevice? device;

        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            if (
                navigationContext.Parameters.TryGetValue(
                    "deviceInfo",
                    out AllenBradleyDevice device
                )
            )
            {
                this.DeviceName = device.DeviceName;
                this.Ip = device.Ip;
                this.Port = device.Port;
                this.Slot = device.Slot;
            }
        }

        public override void OnNavigatedFrom(NavigationContext navigationContext)
        {
            navigationContext.Parameters.Add("device", device);
        }

        public override IDevice Add()
        {
            if (string.IsNullOrEmpty(DeviceName))
            {
                Growl.Error(
                    new GrowlInfo()
                    {
                        Message = "设备名称不能为空",
                        ShowDateTime = true,
                        WaitTime = 2,
                        Token = "AddResult"
                    }
                );

                return null;
            }
            if (string.IsNullOrEmpty(Ip))
            {
                Growl.Error("Ip不能为空", "AddResult");
                return null;
            }
            if (Port == 0)
            {
                Growl.Error("端口不能为空", "AddResult");
                return null;
            }
            if (Slot == 0)
            {
                Growl.Error("插槽不能为空", "AddResult");
                return null;
            }

            this.device = new Models.Devices.AllenBradleyDevice(Ip, Port, Slot, DeviceName)
            {
                UpdateTime = DateTime.Now
            };
            return this.device;
        }
    }
}
