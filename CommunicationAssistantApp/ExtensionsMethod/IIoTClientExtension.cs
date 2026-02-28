using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.Models.Enums;
using IoTClient;
using IoTClient.Clients.Modbus;
using IoTClient.Clients.PLC;
using IoTClient.Enums;
using IoTClient.Interfaces;

namespace CommunicationAssistantApp.ExtensionsMethod
{
    public static class IIoTClientExtension
    {
        public static Result Write(this IIoTClient client, string address, string value,  DataType dataType)
        {
            Result res = null;
            switch (dataType)
            {
                case DataType.Bool:
                    var spanValue = value.AsSpan().Trim();
                    if (spanValue == "1" || spanValue == "0")
                    {
                        res = client.Write(address, spanValue == "1");
                    }
                    else
                    {
                        if (bool.TryParse(spanValue, out var coilVal))
                        {
                            res = client.Write(address, coilVal);
                        }
                        else
                        {
                            res = new Result() { IsSucceed = false, Err = "请填入True或者False" };
                        }
                    }
                    break;
                case DataType.Byte:
                    if (byte.TryParse(value, out var byteVal))
                    {
                        res = client.Write(address, byteVal);
                    }
                    break;
                case DataType.Short:
                    if (short.TryParse(value, out var shortVal))
                    {
                        res = client.Write(address, shortVal);
                    }
                    break;
                case DataType.uShort:
                    if (ushort.TryParse(value, out var ushortVal))
                    {
                        res = client.Write(address, ushortVal);
                    }
                    break;
                case DataType.Int:
                    if (int.TryParse(value, out var intVal))
                    {
                        res = client.Write(address, intVal);
                    }
                    break;
                case DataType.uInt:
                    if (uint.TryParse(value, out var uintVal))
                    {
                        res = client.Write(address, uintVal);
                    }
                    break;
                case DataType.Long:
                    if (long.TryParse(value, out var longVal))
                    {
                        res = client.Write(address, longVal);
                    }
                    break;
                case DataType.uLong:
                    if (ulong.TryParse(value, out var ulongVal))
                    {
                        res = client.Write(address, ulongVal);
                    }
                    break;
                case DataType.Float:
                    if (float.TryParse(value, out var floatVal))
                    {
                        res = client.Write(address, floatVal);
                    }
                    break;
                case DataType.Double:
                    if (double.TryParse(value, out var doubleVal))
                    {
                        res = client.Write(address, doubleVal);
                    }
                    break;
            }
            res = res ?? new Result() { IsSucceed = false, Err = "请输入正确的值" };
            return res;
        }

        public static dynamic Read(this IIoTClient client, string address, DataType dataType)
        {
            var addressArray = address.Split(' ');

            //批量读取
            if (addressArray.Length > 1)
            {
                Dictionary<string, DataTypeEnum> addressDic = new();
                for (int i = 0; i < addressArray.Length; i++)
                {
                    addressDic.Add(addressArray[i], (DataTypeEnum)dataType);
                }
                var res = client.BatchRead(addressDic,19);
                return res;
            }
            //单个读取
            else
            {
                switch (dataType)
                {
                    case DataType.Bool:
                        return client.ReadBoolean(address);
                    case DataType.Byte:
                        return client.ReadByte(address);
                    case DataType.uShort:
                        return client.ReadInt16(address);
                    case DataType.Short:
                        return client.ReadUInt16(address);
                    case DataType.Int:
                        return client.ReadInt32(address);
                    case DataType.uInt:
                        return client.ReadUInt32(address);
                    case DataType.Float:
                        return client.ReadFloat(address);
                    case DataType.Double:
                        return client.ReadDouble(address);
                    default:
                        return new Result() { IsSucceed = false, Err = "选择数据类型" };
                }
            }
        }
    }
}
