using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Xaml.Behaviors;

namespace CommunicationAssistantApp.Triggers
{
    public class MinimizeWindowActionTrigger : TriggerAction<Button>
    {
        protected override void Invoke(object parameter)
        {
            if (AssociatedObject == null) return;

            var window = Window.GetWindow(AssociatedObject);
            if (window.WindowState != WindowState.Minimized)
            {
                window.WindowState = WindowState.Minimized;
            }
            else
            {
                window.WindowState = WindowState.Normal;
            }
        }
    }
}
