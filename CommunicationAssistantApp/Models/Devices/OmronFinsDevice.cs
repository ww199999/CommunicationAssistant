using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.ExtensionsMethod;
using CommunicationAssistantApp.Models.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using IoTClient;
using IoTClient.Clients.Modbus;
using IoTClient.Clients.PLC;

namespace CommunicationAssistantApp.Models.Devices
{
    public partial class OmronFinsDevice : ObservableObject, IDevice
    {
        public ObservableCollection<Variable> Variables { get; set; } = new();

        [ObservableProperty]
        private DateTime _updateTime;

        [ObservableProperty]
        public DeviceState _state;

        [ObservableProperty]
        private string _deviceName;

        [ObservableProperty]
        private string _ip;

        [ObservableProperty]
        private int _port;
        public DeviceType DeviceType { get; } = DeviceType.欧姆龙Fins;
        public bool IsDelete { get; set; } = false;
        public object Client
        {
            get => omronFinsClient;
        }
        public bool CanMonitor { get; set; } = true;
        public bool IsModbusDevice => false;

        public OmronFinsClient omronFinsClient;

        public OmronFinsDevice(string ip, int port, string deviceName)
        {
            Ip = ip;
            Port = port;
            DeviceName = deviceName;
            this.omronFinsClient = new(ip, port);
            JobManager = new(this);
            JobManager.Start();
        }

        public Dictionary<int, ICollection<Variable>> VariableReadIntervalDict { get; set; } =
            new();
        public DeviceJobManager JobManager { get; set; }

        public Result Connect()
        {
            if (omronFinsClient.Connected)
                return new Result() { IsSucceed = true };
            return omronFinsClient.Open();
        }

        public Result Close()
        {
            return omronFinsClient.Close();
        }

        public Result Write(
            string address,
            string value,
            byte stationNumber,
            DataType dataType,
            byte funticonCode = 0
        )
        {
            return omronFinsClient.Write(address, value, dataType);
        }

        public dynamic Read(
            string address,
            ushort leng,
            byte stationNumber,
            DataType dataType,
            byte funticonCode = 0
        )
        {
            return omronFinsClient.Read(address, dataType);
        }
    }
}
