using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using CommunicationAssistantApp.Models;
using CommunicationAssistantApp.Models.Devices;
using CommunicationAssistantApp.Utils;
using CommunicationAssistantApp.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HandyControl.Controls;
using Microsoft.Win32;
using MiniExcelLibs;

namespace CommunicationAssistantApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private IDialogService dialogService;
        private IRegionManager regionManager;
        public MainModel MainModel { get; set; }
        public ObservableCollection<NavigationPage> NavigationPages { get; set; }

        public MainViewModel(
            IDialogService dialogService,
            IRegionManager regionManager,
            MainModel mainModel
        )
        {
            this.dialogService = dialogService;
            this.regionManager = regionManager;
            this.MainModel = mainModel;
            Init();
        }

        private void Init()
        {
            InitNavigation();
#if DEBUG
            //调试模式下，自动添加测试设备
            var testDevices = DeviceUtil.CreateTestDevices(); // Assuming CreateTestDevices() returns a collection
            this.MainModel.Devices.AddRange(testDevices);
#endif
        }

        private void InitNavigation()
        {
            NavigationPages = new ObservableCollection<NavigationPage>()
            {
                new NavigationPage()
                {
                    Name = "调试页面",
                    ViewName = nameof(DeviceDebugView),
                    IconKind = MaterialDesignThemes.Wpf.PackIconKind.EyeCheck
                },
                new NavigationPage()
                {
                    Name = "设备管理",
                    ViewName = nameof(DeviceManagementView),
                    IconKind = MaterialDesignThemes.Wpf.PackIconKind.WrenchCog
                },
                new NavigationPage()
                {
                    Name = "点位管理",
                    ViewName = nameof(VariableMonitorView),
                    IconKind = MaterialDesignThemes.Wpf.PackIconKind.SetCenter
                },
                new NavigationPage()
                {
                    Name = "图表管理",
                    ViewName = nameof(ChartMonitorView),
                    IconKind = MaterialDesignThemes.Wpf.PackIconKind.ChartLineStacked
                }
            };
        }

        [RelayCommand]
        void Add()
        {
            dialogService.ShowDialog("AddDeviceView");
        }

        [RelayCommand]
        void DebugView()
        {
            regionManager.RequestNavigate("MainRegion", "DeviceDebugView");
        }

        [RelayCommand]
        void VariableMonitor()
        {
            regionManager.RequestNavigate("MainRegion", "VariableMonitorView");
        }

        [RelayCommand]
        void Delete(IDevice device)
        {
            if (device != null)
            {
                device.IsDelete = true;
                MainModel.Devices.Remove(device);
            }
        }

        [RelayCommand]
        void ChartMonitor()
        {
            regionManager.RequestNavigate("MainRegion", "ChartMonitorView");
        }

        [RelayCommand]
        async Task DeviceImport()
        {
            //打开文件选择框
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.DefaultExt = ".json";
            var res = openFileDialog.ShowDialog();
            if (res == true)
            {
                string fileName = openFileDialog.FileName;
                var deviceDics = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(
                    fileName
                );

                /* if(variables!=null && variables.Count() > 0)
                 {
                     foreach (var variable in variables)
                     {
                         this.MainModel.VariableList.Add(variable);
                     }
                     Growl.Success($"导入成功");
                 }*/
            }
        }

        [RelayCommand]
        async Task DeviceExport()
        {
            OpenFolderDialog openFolderDialog = new();
            openFolderDialog.DefaultDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var res = openFolderDialog.ShowDialog();
            if (res == true)
            {
                string folderName = openFolderDialog.FolderName;
                var time = DateTime
                    .Now.ToString()
                    .Replace("/", "_")
                    .Replace(" ", "_")
                    .Replace(":", "_");
                string fileName = $"variable_{time}.json";

                string filePath = Path.Combine(folderName, fileName);
                var dicList = MainModel.Devices.Select(ReflectUtil.PropertyToDic).ToList();
                var jsonStr = JsonSerializer.Serialize(
                    dicList,
                    new JsonSerializerOptions() { WriteIndented = true }
                );
                await File.WriteAllTextAsync(filePath, jsonStr);

                Growl.Success($"导出成功，导出路径：{filePath}");
            }
        }

        [RelayCommand]
        void Navigate(NavigationPage page)
        {
            regionManager.RequestNavigate("MainRegion", page.ViewName);
        }
    }
}
