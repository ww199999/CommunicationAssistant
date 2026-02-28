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
using IoTClient.Enums;

namespace CommunicationAssistantApp.Models.Devices
{
    public partial class SiemensDevice : ObservableObject, IDevice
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

        [ObservableProperty]
        private int _rack; //机架

        [ObservableProperty]
        private int _slot; //插槽

        [ObservableProperty]
        private SiemensType _siemensType;
        public DeviceType DeviceType { get; } = DeviceType.西门子;
        public bool IsDelete { get; set; } = false;
        public bool CanMonitor { get; set; } = true;

        //构造函数
        public SiemensDevice(
            string ip,
            int port,
            string deviceName,
            int rack,
            int slot,
            SiemensType siemensType
        )
        {
            Ip = ip;
            Port = port;
            DeviceName = deviceName;
            Rack = rack;
            Slot = slot;
            SiemensType = siemensType;
            this.siemensClient = new(
                (IoTClient.Common.Enums.SiemensVersion)siemensType,
                ip,
                port,
                (byte)slot,
                (byte)rack
            );
            JobManager = new(this);
            JobManager.Start();
        }

        public Dictionary<int, ICollection<Variable>> VariableReadIntervalDict { get; set; } =
            new();
        public DeviceJobManager JobManager { get; set; }

        public object Client => siemensClient;

        [ObservableProperty]
        public bool _isModbusDevice = false;

        private SiemensClient siemensClient;

        public Result Close()
        {
            return siemensClient.Close();
        }

        public Result Connect()
        {
            if (siemensClient.Connected)
                return new Result() { IsSucceed = true };
            return siemensClient.Open();
        }

        public Result Write(
            string address,
            string value,
            byte stationNumber,
            DataType dataType,
            byte funticonCode = 0
        )
        {
            return siemensClient.Write(address, value, dataType);
        }

        public dynamic Read(
            string address,
            ushort leng,
            byte stationNumber,
            DataType dataType,
            byte funticonCode = 0
        )
        {
            return siemensClient.Read(address, dataType);
        }
    }
}
