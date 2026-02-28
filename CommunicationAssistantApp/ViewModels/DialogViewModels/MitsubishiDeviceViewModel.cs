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
    public partial class MitsubishiDeviceViewModel : DeviceViewModelBase
    {
        public MitsubishiDeviceViewModel()
            : this(null) { }

        public MitsubishiDeviceViewModel(IDevice device)
        {
            if (device is MitsubishiDevice mitsubishi)
            {
                this.DeviceName = mitsubishi.DeviceName;
                this.Ip = mitsubishi.Ip;
                this.Port = mitsubishi.Port;
                this.mitsubishiType = mitsubishi.Type;
            }
        }

        [ObservableProperty]
        private string _deviceName;

        [ObservableProperty]
        private string _ip;

        [ObservableProperty]
        private int _port;

        [ObservableProperty]
        public MitsubishiType mitsubishiType = MitsubishiType.MC_Qna_3E;

        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            if (navigationContext.Parameters.TryGetValue("deviceInfo", out MitsubishiDevice device))
            {
                this.DeviceName = device.DeviceName;
                this.Ip = device.Ip;
                this.Port = device.Port;
            }
        }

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

            return new MitsubishiDevice(Ip, Port, DeviceName, MitsubishiType);
        }
    }
}
