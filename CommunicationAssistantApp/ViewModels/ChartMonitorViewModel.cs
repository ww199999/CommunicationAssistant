using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.Models;
using CommunicationAssistantApp.Models.Devices;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CommunicationAssistantApp.ViewModels
{
    public partial class ChartMonitorViewModel : ObservableObject
    {
        [ObservableProperty]
        public MainModel _mainModel;

        public ChartMonitorViewModel(MainModel mainModel)
        {
            this.MainModel = mainModel;
        }

        public ICollection<IDevice> DeviceList
        {
            get => _mainModel.Devices;
        }

        /*[RelayCommand]
        void CheckCommand(Variable variable)
        {
            MainModel.ChartValues.GetOrAdd(variable, new List<dynamic>());
        }

        [RelayCommand]
        void UnCheckCommand(Variable variable)
        {
            bool b = MainModel.ChartValues.TryRemove(variable, out var variableVaules);

        }*/
    }
}
