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
using IoTClient.Models;

namespace CommunicationAssistantApp.Models.Devices
{
    public partial class AllenBradleyDevice : ObservableObject, IDevice
    {
        [ObservableProperty]
        private string _ip;

        [ObservableProperty]
        private int _port;

        [ObservableProperty]
        private int _slot; //插槽

        public DeviceType DeviceType { get; } = DeviceType.罗克韦尔CIP;

        [ObservableProperty]
        private string _deviceName;

        public ObservableCollection<Variable> Variables { get; set; } = new();
        public object Client
        {
            get => allenBradleyClient;
        }

        public bool IsModbusDevice => false;

        public bool CanMonitor { get; set; } = true;

        public bool IsDelete { get; set; } = false;

        [ObservableProperty]
        private DateTime _updateTime;

        [ObservableProperty]
        public DeviceState _state;

        public AllenBradleyClient allenBradleyClient;

        public AllenBradleyDevice(string ip, int port, int slot, string deviceName)
        {
            Ip = ip;
            Port = port;
            Slot = slot;
            DeviceName = deviceName;
            this.allenBradleyClient = new(ip, port, (byte)slot);
            JobManager = new(this);
            JobManager.Start();
        }

        public Dictionary<int, ICollection<Variable>> VariableReadIntervalDict { get; set; } =
            new();
        public DeviceJobManager JobManager { get; set; }

        public Result Close()
        {
            var res = allenBradleyClient.Close();
            return res;
        }

        public Result Connect()
        {
            if (allenBradleyClient.Connected)
                return new Result() { IsSucceed = true };
            var res = allenBradleyClient.Open();
            return res;
        }

        public Result Write(
            string address,
            string value,
            byte stationNumber,
            DataType dataType,
            byte funticonCode = 0
        )
        {
            return allenBradleyClient.Write(address, value, dataType);
        }

        public dynamic Read(
            string address,
            ushort leng,
            byte stationNumber,
            DataType dataType,
            byte funticonCode = 0
        )
        {
            address = address.Split(" ")[0];
            return allenBradleyClient.Read(address, dataType);
        }
    }
}
