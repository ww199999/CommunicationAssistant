using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;
using CommunicationAssistantApp.Attribute;
using CommunicationAssistantApp.Models;
using CommunicationAssistantApp.Models.Devices;
using CommunicationAssistantApp.Models.Enums;
using CommunicationAssistantApp.Views.DialogViews;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CommunicationAssistantApp.ViewModels.DialogViewModels
{
    public partial class AddDeviceViewModel : ObservableObject, IDialogAware
    {
        private IRegionManager regionManager;
        private MainModel mainModel;

        [ObservableProperty]
        private DeviceViewModelBase _currentDevice = new ModbusRtuDeviceViewModel();

        public AddDeviceViewModel(IRegionManager regionManager, MainModel model)
        {
            this.mainModel = model;
        }

        public AddDeviceViewModel() { }

        public DialogCloseListener RequestClose { get; }

        [ObservableProperty]
        private bool _isAdd = true;

        public bool CanCloseDialog()
        {
            return true;
        }

        public void OnDialogClosed() { }

        public void OnDialogOpened(IDialogParameters parameters)
        {
            if (parameters.TryGetValue("deviceInfo", out IDevice device))
            {
                IsAdd = false;
                SelectionChanged(device.DeviceType, device);
            }
        }

        [RelayCommand]
        void Cancel()
        {
            RequestClose.Invoke(ButtonResult.Cancel);
        }

        void SelectionChanged(DeviceType deviceType, IDevice device)
        {
            switch (deviceType)
            {
                case DeviceType.ModbusTcp:
                    this.CurrentDevice = !IsAdd
                        ? new ModbusTcpDeviceViewModel(device)
                        : new ModbusTcpDeviceViewModel();
                    break;
                case DeviceType.ModbusRtu:
                    this.CurrentDevice = !IsAdd
                        ? new ModbusRtuDeviceViewModel(device)
                        : new ModbusRtuDeviceViewModel();
                    break;
                case DeviceType.西门子:
                    this.CurrentDevice = !IsAdd
                        ? new SiemensDeviceViewModel(device)
                        : new SiemensDeviceViewModel();
                    break;
                case DeviceType.三菱MC:
                    this.CurrentDevice = !IsAdd
                        ? new MitsubishiDeviceViewModel(device)
                        : new MitsubishiDeviceViewModel();
                    break;
                case DeviceType.欧姆龙Fins:
                    this.CurrentDevice = !IsAdd
                        ? new OmronFinsDeviceViewModel(device)
                        : new OmronFinsDeviceViewModel();
                    break;
                case DeviceType.罗克韦尔CIP:
                    this.CurrentDevice = !IsAdd
                        ? new AllenBradleyDeviceViewModel(device)
                        : new AllenBradleyDeviceViewModel();
                    break;
            }
        }

        [RelayCommand]
        void SelectionChanged(DeviceType deviceType)
        {
            SelectionChanged(deviceType, null);
        }

        [RelayCommand]
        void Add()
        {
            var device = CurrentDevice?.Add();
            if (device is not null)
                mainModel.Devices.Add(device);
        }
    }
}
