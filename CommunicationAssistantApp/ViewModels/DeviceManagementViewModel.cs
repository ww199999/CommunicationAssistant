using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.Models;
using CommunicationAssistantApp.Models.Devices;
using CommunicationAssistantApp.Views.DialogViews;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Prism.Dialogs;

namespace CommunicationAssistantApp.ViewModels
{
    public partial class DeviceManagementViewModel : ObservableObject
    {
        private readonly MainModel _mainModel;
        private readonly IDialogService dialogService;

        [ObservableProperty]
        private string _searchText = "";

        partial void OnSearchTextChanged(string value)
        {
            FilterData();
        }

        public DeviceManagementViewModel(MainModel mainModel, IDialogService dialogService)
        {
            _mainModel = mainModel;
            this.dialogService = dialogService;
            this.DeviceCollection = _mainModel.Devices.ToList();
        }

        [ObservableProperty]
        private IEnumerable<IDevice> _deviceCollection;

        [RelayCommand]
        void Add()
        {
            dialogService.ShowDialog(
                "AddDeviceView",
                null,
                res =>
                {
                    if (res.Parameters.TryGetValue("newDevice", out IDevice? device))
                    {
                        _mainModel.Devices.Add(device);
                    }
                }
            );
            FilterData();
        }

        [RelayCommand]
        void Delete(IDevice device)
        {
            _mainModel.DeleteDevice(device);
            FilterData();
        }

        [RelayCommand]
        void Edit(IDevice device)
        {
            dialogService.ShowDialog(
                nameof(AddDeviceView),
                new DialogParameters() { { "deviceInfo", device } },
                res =>
                {
                    if (res.Parameters.TryGetValue("deviceInfo", out IDevice deviceInfo))
                    {
                        device = deviceInfo;
                    }
                }
            );
            FilterData();
        }

        private void FilterData()
        {
            SearchText = SearchText ?? "";
            this.DeviceCollection = _mainModel
                .Devices.Where(d => d.DeviceName.Contains(SearchText))
                .ToList();
        }

        private void UpdateDeviceCollection()
        {
            this.DeviceCollection = this._mainModel.Devices;
        }
    }
}
