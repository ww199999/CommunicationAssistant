using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.Models.Devices;
using CommunicationAssistantApp.Models.Enums;

namespace CommunicationAssistantApp.Utils
{
    public static class DeviceUtil
    {
        public static IDevice? GetDeviceByDic(Dictionary<string, dynamic> dics)
        {
            /*if (!dics.ContainsKey("DeviceType")) return null;
            switch (dics["DeviceType"])
            {
                case DeviceType.ModbusTcp:
                    break;
                case DeviceType.ModbusRtu:
                    break;
                case DeviceType.西门子:
                    break;
                case DeviceType.三菱MC:
                    break;

            }*/
            return null;
        }

        internal static IEnumerable<IDevice> CreateTestDevices()
        {
            //生成随机测试设备
            var devices = new List<IDevice>();
            for (int i = 1; i <= 5; i++)
            {
                var device = new Models.Devices.ModbusTcpDevice(
                    "192.168.101.1",
                    120 + i,
                    $"测试设备{i}"
                );
                devices.Add(device);
            }
            return devices;
        }
    }
}
