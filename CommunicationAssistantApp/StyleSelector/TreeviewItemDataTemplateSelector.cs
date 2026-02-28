using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using CommunicationAssistantApp.Models;
using CommunicationAssistantApp.Models.Devices;

namespace CommunicationAssistantApp.StyleSelector
{
    public class TreeviewItemDataTemplateSelector : DataTemplateSelector
    {
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            var element = container as FrameworkElement;
            if (item is IDevice)
            {
                return element.FindResource("DeviceDataTemplate") as DataTemplate;
            }
            if (item is Variable)
            {
                return element.FindResource("VariableDataTemplate") as DataTemplate;
            }
            throw new NotImplementedException();
        }
    }
}
