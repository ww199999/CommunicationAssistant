using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.ExtensionsMethod;
using CommunicationAssistantApp.Models.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using IoTClient;
using IoTClient.Clients.Modbus;
using IoTClient.Enums;
using IoTClient.Models;

namespace CommunicationAssistantApp.Models.Devices
{
    public partial class ModbusRtuDevice : ObservableObject, IDevice
    {
        public ObservableCollection<Variable> Variables { get; set; } = new();

        [ObservableProperty]
        private string _comPort;

        [ObservableProperty]
        private BaudRate _baudRate;

        [ObservableProperty]
        private DataBits _dataBits;

        [ObservableProperty]
        private Enums.Parity _prtity;

        [ObservableProperty]
        private Enums.StopBits _stopBits;
        public bool IsDelete { get; set; } = false;
        public DeviceType DeviceType { get; } = DeviceType.ModbusRtu;

        [ObservableProperty]
        private string _deviceName;

        [ObservableProperty]
        private DateTime _updateTime;

        [ObservableProperty]
        public DeviceState _state;
        public object Client
        {
            get => modbusRtuClient;
        }

        public bool IsModbusDevice => true;

        public bool CanMonitor { get; set; } = true;
        public ModbusRtuClient modbusRtuClient;

        public ModbusRtuDevice(
            string comPort,
            BaudRate baudRate,
            DataBits dataBits,
            Enums.Parity parity,
            Enums.StopBits stopBits,
            string deviceName
        )
        {
            ComPort = comPort;
            BaudRate = baudRate;
            DataBits = dataBits;
            Prtity = parity;
            StopBits = stopBits;
            DeviceName = deviceName;
            this.modbusRtuClient = new(
                comPort,
                (int)baudRate,
                (int)dataBits,
                (System.IO.Ports.StopBits)StopBits,
                (System.IO.Ports.Parity)parity
            );
            JobManager = new(this);
            JobManager.Start();
        }

        public Dictionary<int, ICollection<Variable>> VariableReadIntervalDict { get; set; } =
            new();
        public DeviceJobManager JobManager { get; set; }

        public Result Close()
        {
            var res = modbusRtuClient.Close();
            return res;
        }

        public Result Connect()
        {
            if (modbusRtuClient.Connected)
                return new Result() { IsSucceed = true };
            var res = modbusRtuClient.Open();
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
            return modbusRtuClient.Write(address, value, stationNumber, dataType, funticonCode);
        }

        public dynamic Read(
            string address,
            ushort leng,
            byte stationNumber,
            DataType dataType,
            byte funticonCode = 0
        )
        {
            return modbusRtuClient.Read(address, leng, stationNumber, dataType, funticonCode);
        }
    }
}
