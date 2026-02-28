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
using IoTClient.Models;

namespace CommunicationAssistantApp.Models.Devices
{
    public partial class ModbusTcpDevice : ObservableObject, IDevice
    {
        public ObservableCollection<Variable> Variables { get; set; } = new();

        [ObservableProperty]
        private DateTime _updateTime;

        [ObservableProperty]
        public DeviceState _state;

        [ObservableProperty]
        private string _ip;

        [ObservableProperty]
        private int _port;

        public DeviceType DeviceType { get; } = DeviceType.ModbusTcp;

        [ObservableProperty]
        private string _deviceName;

        public object Client
        {
            get => modbusTcpClient;
        }
        public bool IsDelete { get; set; } = false;
        public bool IsModbusDevice => true;

        public ModbusTcpClient modbusTcpClient;
        public bool CanMonitor { get; set; } = true;

        public ModbusTcpDevice() { }

        public ModbusTcpDevice(string ip, int port, string deviceName)
        {
            Ip = ip;
            Port = port;
            DeviceName = deviceName;
            this.modbusTcpClient = new(ip, port);
            JobManager = new(this);
            JobManager.Start();
        }

        public Dictionary<int, ICollection<Variable>> VariableReadIntervalDict { get; set; } =
            new();
        public DeviceJobManager JobManager { get; set; }

        public Result Close()
        {
            var res = modbusTcpClient.Close();
            return res;
        }

        public Result Connect()
        {
            if (modbusTcpClient.Connected)
                return new Result() { IsSucceed = true };
            return modbusTcpClient.Open();
        }

        public Result Write(
            string address,
            string value,
            byte stationNumber,
            DataType dataType,
            byte funticonCode = 0
        )
        {
            return modbusTcpClient.Write(address, value, stationNumber, dataType, funticonCode);
        }

        public dynamic Read(
            string address,
            ushort leng,
            byte stationNumber,
            DataType dataType,
            byte funticonCode = 0
        )
        {
            return modbusTcpClient.Read(address, leng, stationNumber, dataType, funticonCode);
        }
    }
}
