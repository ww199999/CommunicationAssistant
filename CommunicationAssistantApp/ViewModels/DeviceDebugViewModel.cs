using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using CommunicationAssistantApp.Models;
using CommunicationAssistantApp.Models.Devices;
using CommunicationAssistantApp.Models.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HandyControl.Controls;
using IoTClient;
using IoTClient.Clients.Modbus;
using IoTClient.Models;

namespace CommunicationAssistantApp.ViewModels
{
    public partial class DeviceDebugViewModel : ObservableObject
    {
        #region 属性
        public ObservableCollection<Message> MessageList { get; set; } = new();

        [ObservableProperty]
        public MainModel _mainModel;

        private bool IsOpen { get; set; }

        //private Thread ReceiveThread { get; set; }

        /* private ChannelWriter<string> sendChannelWriter;
 
         private ChannelReader<string> sendChannelReader;*/

        [ObservableProperty]
        private string _address = "0";

        [ObservableProperty]
        private byte _functionCode = 3;

        [ObservableProperty]
        private ushort _readLeng = 1;

        [ObservableProperty]
        private byte _stationNumber = 1;

        [ObservableProperty]
        private DataType _dataType = DataType.Short;

        [ObservableProperty]
        private string _writeValue;

        public ICollection<string> DeviceNames
        {
            get => MainModel.Devices.Select(d => d.DeviceName).ToList();
        }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsModbusDevice))]
        private string _deviceName;
        public bool IsModbusDevice
        {
            get => MainModel.Devices.First(s => s.DeviceName == DeviceName).IsModbusDevice;
        }

        #endregion

        public DeviceDebugViewModel(MainModel mainModel)
        {
            this.MainModel = mainModel;
            //ReceiveThread = new Thread(DataReceive);
            //sendChannelWriter = sendChannelWriter ?? Channel.CreateUnbounded<string>().Writer;
        }

        [RelayCommand]
        void Open()
        {
            IsOpen = true;
            Result? res = this.MainModel.CurrentDevice.Connect();

            if (!res.IsSucceed)
            {
                Growl.Error($"连接失败:{res.Err}");
                IsOpen = false;
            }
            else
            {
                Growl.Success($"连接成功");
            }
        }

        [RelayCommand]
        void Close()
        {
            IsOpen = false;
            var res = this.MainModel.CurrentDevice.Close();

            if (!res.IsSucceed)
            {
                Growl.Error($"关闭失败:{res.Err}");
                IsOpen = true;
            }
            else
            {
                Growl.Success($"关闭成功");
            }
        }

        [RelayCommand]
        void Clear()
        {
            this.MessageList.Clear();
        }

        [RelayCommand]
        async Task Write()
        {
            try
            {
                DateTime currentTiem = DateTime.Now;
                Task<Result> task =
                    new(
                        () =>
                            MainModel.CurrentDevice.Write(
                                Address,
                                WriteValue,
                                StationNumber,
                                DataType,
                                FunctionCode
                            )
                    );
                task.Start();
                var res = await task;
                MessageList.Add(
                    new Message()
                    {
                        Content = res.Requst,
                        DateTime = res.InitialTime,
                        MessageType = MessageType.Send
                    }
                );
                if (!res.IsSucceed)
                {
                    Growl.Error($"写入失败:{res.Err}");
                }
                else
                {
                    MessageList.Add(
                        new()
                        {
                            Content = res.Response,
                            DateTime = DateTime.Now,
                            MessageType = MessageType.Receive
                        }
                    );
                    Growl.Success($"写入成功:{res.Response}");
                }
            }
            catch (Exception ex)
            {
                Growl.Error($"读取失败{ex.Message}");
            }
        }

        [RelayCommand]
        async Task Read()
        {
            try
            {
                ushort currentLeng = ReadLeng;
                Task<dynamic> task =
                    new(
                        () =>
                            MainModel.CurrentDevice.Read(
                                Address,
                                ReadLeng,
                                StationNumber,
                                DataType,
                                FunctionCode
                            )
                    );
                task.Start();
                var res = await task;
                if (res.IsSucceed)
                {
                    string readStr = string.Empty;
                    if (res.Value is List<ModbusOutput> readValueList)
                    {
                        var valueList = readValueList.Select(s => $"{s.Address}:{s.Value}");
                        readStr = string.Join(", ", valueList);
                    }
                    else if (res.Value is List<dynamic> readValues)
                    {
                        readStr = string.Join(", ", readValues);
                    }
                    else if (res.Value is Dictionary<string, object> readValueDic)
                    {
                        var valueList = readValueDic.Select(kv => $"{kv.Key}:{kv.Value}");
                        readStr = string.Join(", ", readValueDic);
                    }
                    else
                    {
                        readStr = res.Value.ToString();
                    }
                    this.MessageList.Add(
                        new Message()
                        {
                            Content = readStr,
                            DateTime = DateTime.Now,
                            MessageType = MessageType.Receive
                        }
                    );
                }
                else
                {
                    Growl.Error($"读取失败.请求: {res.Requst}, 错误：{res.Err}");
                }
            }
            catch (Exception ex)
            {
                Growl.Error($"读取失败：{ex.Message}");
            }
        }

        void DataReceive()
        {
            switch (this.MainModel.CurrentDevice.DeviceType)
            {
                case Models.Enums.DeviceType.ModbusTcp:

                    break;

                case Models.Enums.DeviceType.ModbusRtu:
                    break;
                case Models.Enums.DeviceType.三菱MC:
                    break;
                case Models.Enums.DeviceType.欧姆龙Fins:
                    break;
                case Models.Enums.DeviceType.西门子:
                    break;
                case Models.Enums.DeviceType.罗克韦尔CIP:
                    break;
            }
        }
    }
}
