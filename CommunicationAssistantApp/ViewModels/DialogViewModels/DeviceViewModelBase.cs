using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.Models.Devices;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CommunicationAssistantApp.ViewModels.DialogViewModels
{
    public abstract partial class DeviceViewModelBase : ObservableObject, INavigationAware
    {
        /*public DialogCloseListener RequestClose { get; }

        public virtual bool CanCloseDialog()
        {
            return true;
        }

        public virtual void OnDialogClosed() { }

        public virtual void OnDialogOpened(IDialogParameters parameters) { }*/
        public virtual bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public virtual void OnNavigatedFrom(NavigationContext navigationContext) { }

        public virtual void OnNavigatedTo(NavigationContext navigationContext) { }

        public abstract IDevice Add();
    }
}
