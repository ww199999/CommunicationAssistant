using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Sockets;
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
    public partial class MitsubishiDevice : ObservableObject, IDevice
    {
        public ObservableCollection<Variable> Variables { get; set; } = new();

        [ObservableProperty]
        private string _ip;

        [ObservableProperty]
        private int _port;
        public bool IsDelete { get; set; } = false;
        public DeviceType DeviceType { get; } = DeviceType.三菱MC;

        [ObservableProperty]
        private MitsubishiType type;
        public bool CanMonitor { get; set; } = true;
        public object Client
        {
            get => mitsubishiClient;
        }

        [ObservableProperty]
        private DateTime _updateTime;

        [ObservableProperty]
        public DeviceState _state;
        public bool IsModbusDevice => false;

        public MitsubishiClient mitsubishiClient;

        [ObservableProperty]
        private string _deviceName;

        public MitsubishiDevice(string ip, int port, string deviceName, MitsubishiType type)
        {
            Ip = ip;
            Port = port;
            DeviceName = deviceName;
            this.type = type;
            this.mitsubishiClient = new((IoTClient.Enums.MitsubishiVersion)type, ip, port);
            JobManager = new(this);
            JobManager.Start();
        }

        public Dictionary<int, ICollection<Variable>> VariableReadIntervalDict { get; set; } =
            new();
        public DeviceJobManager JobManager { get; set; }

        public Result Connect()
        {
            if (mitsubishiClient.Connected)
                return new Result() { IsSucceed = true };
            return this.mitsubishiClient.Close();
        }

        public Result Close()
        {
            return mitsubishiClient.Open();
        }

        public Result Write(
            string address,
            string value,
            byte stationNumber,
            DataType dataType,
            byte funticonCode = 0
        )
        {
            return mitsubishiClient.Write(address, value, dataType);
        }

        public dynamic Read(
            string address,
            ushort leng,
            byte stationNumber,
            DataType dataType,
            byte funticonCode = 0
        )
        {
            return mitsubishiClient.Read(address, dataType);
        }
    }
}
