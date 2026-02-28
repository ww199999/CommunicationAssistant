using System.Configuration;
using System.Data;
using System.Windows;
using CommunicationAssistantApp.Models;
using CommunicationAssistantApp.ViewModels;
using CommunicationAssistantApp.ViewModels.DialogViewModels;
using CommunicationAssistantApp.Views;
using CommunicationAssistantApp.Views.DialogViews;
using DryIoc.Microsoft.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Prism.Ioc;

namespace CommunicationAssistantApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        IHost _host;
        public static Container containder = new(rules: DryIocContainerExtension.DefaultRules);

        public App() { }

        protected override IContainerExtension CreateContainerExtension()
        {
            return new DryIocContainerExtension(containder);
        }

        protected override Window CreateShell()
        {
            _host = Host.CreateDefaultBuilder()
                .UseServiceProviderFactory(new DryIocServiceProviderFactory(containder))
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                })
                .Build();
            _host.Start();
            return Container.Resolve<MainView>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<MainView, MainViewModel>();
            containerRegistry.RegisterForNavigation<DeviceDebugView, DeviceDebugViewModel>();
            containerRegistry.RegisterForNavigation<
                VariableMonitorView,
                VariableMonitorViewModel
            >();
            containerRegistry.RegisterForNavigation<ChartMonitorView, ChartMonitorViewModel>();
            containerRegistry.RegisterSingleton<MainModel>();

            containerRegistry.RegisterDialog<AddDeviceView, AddDeviceViewModel>();
            containerRegistry.RegisterForNavigation<
                AllenBradleyDeviceView,
                AllenBradleyDeviceViewModel
            >();
            containerRegistry.RegisterForNavigation<
                MitsubishiDeviceView,
                MitsubishiDeviceViewModel
            >();
            containerRegistry.RegisterForNavigation<
                ModbusRtuDeviceView,
                ModbusRtuDeviceViewModel
            >();
            containerRegistry.RegisterForNavigation<
                ModbusTcpDeviceView,
                ModbusTcpDeviceViewModel
            >();
            containerRegistry.RegisterForNavigation<
                OmronFinsDeviceView,
                OmronFinsDeviceViewModel
            >();
            containerRegistry.RegisterForNavigation<SiemensDeviceView, SiemensDeviceViewModel>();
            containerRegistry.RegisterForNavigation<
                DeviceManagementView,
                DeviceManagementViewModel
            >();
        }
    }
}
