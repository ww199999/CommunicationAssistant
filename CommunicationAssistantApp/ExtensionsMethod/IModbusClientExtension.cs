using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.Models.Enums;
using IoTClient;
using IoTClient.Clients.Modbus;
using IoTClient.Enums;
using IoTClient.Models;

namespace CommunicationAssistantApp.ExtensionsMethod
{
    public static class IModbusClientExtension
    {
        public static dynamic Read(this IModbusClient client, string address, ushort leng = 1, byte stationNumber = 1, DataType dataType = DataType.Short, byte funticonCode = 3)
        {
            var addressList = address.Split(' ');
            int readNumber = leng;
            if (addressList.Length == 1)
            {
                //批量读取
                if (leng > 1)
                {
                    switch (dataType)
                    {
                        //获取类型长度

                        case DataType.uInt:
                        case DataType.Int:
                        case DataType.Float:
                            leng = (ushort)(leng * 2);
                            break;
                        case DataType.Double:
                        case DataType.Long:
                        case DataType.uLong:
                            leng = (ushort)(leng * 4);
                            break;
                    }
                    var res = client.Read(address, stationNumber, funticonCode, leng, false);
                    List<dynamic>? values = null;

                    if (res.IsSucceed)
                    {
                        values = new();
                        var val = res.Value.AsSpan();
                        val.Reverse();

                        switch (dataType)
                        {
                            case DataType.Bool:
                                for (int i = 0; i < readNumber; i++)
                                {

                                    //第几个字节
                                    var byteIndex = (i / 8) % 2 == 1 ? (i / 8) - 1 : (i / 8) + 1;
                                    //第几位
                                    var bitIndex = i - (byteIndex * 8);
                                    var byteVal = val[byteIndex];
                                    var bitValue = (byteVal >> bitIndex & 1) != 0;
                                    values.Add(bitValue);
                                }
                                break;
                            case DataType.uShort:
                                for (int i = 0; i < readNumber; i++)
                                {
                                    //16位  2个byte
                                    var byteIndex = i * 2;
                                    var bytes = val.Slice(i * 2, 2);
                                    bytes.Reverse();
                                    values.Add(BitConverter.ToUInt16(bytes));

                                }

                                break;
                            case DataType.Short:
                                for (int i = 0; i < readNumber; i++)
                                {
                                    //16位  2个byte
                                    var byteIndex = i * 2;
                                    var bytes = val.Slice(i * 2, 2);
                                    bytes.Reverse();
                                    values.Add(BitConverter.ToInt16(bytes));

                                }
                                break;
                            case DataType.Int:
                                for (int i = 0; i < readNumber; i++)
                                {
                                    //16位  2个byte
                                    var byteIndex = i * 2;
                                    var bytes = val.Slice(i * 4, 4);
                                    bytes.Reverse();
                                    values.Add(BitConverter.ToInt32(bytes));

                                }
                                break;
                            case DataType.uInt:
                                for (int i = 0; i < readNumber; i++)
                                {
                                    //16位  2个byte
                                    var byteIndex = i * 2;
                                    var bytes = val.Slice(i * 4, 4);
                                    bytes.Reverse();
                                    values.Add(BitConverter.ToUInt32(bytes));

                                }
                                break;
                            case DataType.Float:
                                for (int i = 0; i < readNumber; i++)
                                {
                                    //16位  2个byte
                                    var byteIndex = i * 2;
                                    var bytes = val.Slice(i * 4, 4);
                                    bytes.Reverse();
                                    values.Add(BitConverter.ToSingle(bytes));

                                }
                                break;
                            case DataType.Double:
                                for (int i = 0; i < readNumber; i++)
                                {
                                    //16位  2个byte
                                    var byteIndex = i * 2;
                                    var bytes = val.Slice(i * 8, 8);
                                    bytes.Reverse();
                                    values.Add(BitConverter.ToDouble(bytes));

                                }
                                break;
                            case DataType.uLong:
                                for (int i = 0; i < readNumber; i++)
                                {
                                    //16位  2个byte
                                    var byteIndex = i * 2;
                                    var bytes = val.Slice(i * 8, 8);
                                    bytes.Reverse();
                                    values.Add(BitConverter.ToUInt64(bytes));

                                }
                                break;
                            case DataType.Long:
                                for (int i = 0; i < readNumber; i++)
                                {
                                    //16位  2个byte
                                    var byteIndex = i * 2;
                                    var bytes = val.Slice(i * 8, 8);
                                    bytes.Reverse();
                                    values.Add(BitConverter.ToInt64(bytes));

                                }
                                break;

                        }
                    }
                    return new Result<List<dynamic>?>(res, values);

                }
                //读取单个地址
                switch (dataType)
                {
                    case DataType.Bool:
                        if (stationNumber == 1)
                        {
                            return client.ReadCoil(address, stationNumber);
                        }

                        return client.ReadDiscrete(address, stationNumber);

                    case DataType.uShort:
                        return client.ReadUInt16(address, stationNumber, funticonCode);
                    case DataType.Short:
                        return client.ReadInt16(address, stationNumber, funticonCode);
                    case DataType.Int:
                        return client.ReadInt32(address, stationNumber, funticonCode);
                    case DataType.uInt:
                        return client.ReadUInt32(address, stationNumber, funticonCode);
                    case DataType.Float:
                        return client.ReadFloat(address, stationNumber, funticonCode);
                    case DataType.Double:
                        return client.ReadDouble(address, stationNumber, funticonCode);

                }
                return new Result() { IsSucceed = false, Err = "选择数据类型" };
            }

            //读取多个地址    
            else
            {
                List<ModbusInput> inputAddressList = new();
                for (int i = 0; i < addressList.Length; i++)
                {
                    inputAddressList.Add(new()
                    {
                        Address = addressList[i],
                        DataType = (DataTypeEnum)dataType,
                        FunctionCode = funticonCode,
                        StationNumber = stationNumber,
                    });
                }
                Result<List<ModbusOutput>>? res = client.BatchRead(inputAddressList);
                return res;
               /* List<dynamic> resultValueList = null;

                if (res.IsSucceed)
                {
                    resultValueList = new();
                    foreach (var value in res.Value)
                    {
                        resultValueList.Add(res.Value);
                    }
                }
                return new Result<List<dynamic>?>(res, resultValueList);*/
            }
        }


        public static Result Write(this IModbusClient client, string address, string value, byte stationNumber = 1, DataType dataType = DataType.Short, byte funticonCode = 16)
        {
            Result res = null;
            switch (dataType)
            {
                case DataType.Bool:
                    var spanValue = value.AsSpan().Trim();
                    if (spanValue == "1" || spanValue == "0")
                    {
                        res = client.Write(address, spanValue == "1", stationNumber, funticonCode);
                    }
                    else
                    {
                        if (bool.TryParse(spanValue, out var coilVal))
                        {
                            res = client.Write(address, coilVal, stationNumber, funticonCode);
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
                        res = client.Write(address, byteVal, stationNumber, funticonCode);
                    }
                    break;
                case DataType.Short:
                    if (short.TryParse(value, out var shortVal))
                    {
                        res = client.Write(address, shortVal, stationNumber, funticonCode);
                    }
                    break;
                case DataType.uShort:
                    if (ushort.TryParse(value, out var ushortVal))
                    {
                        res = client.Write(address, ushortVal, stationNumber, funticonCode);
                    }
                    break;
                case DataType.Int:
                    if (int.TryParse(value, out var intVal))
                    {
                        res = client.Write(address, intVal, stationNumber, funticonCode);
                    }
                    break;
                case DataType.uInt:
                    if (uint.TryParse(value, out var uintVal))
                    {
                        res = client.Write(address, uintVal, stationNumber, funticonCode);
                    }
                    break;
                case DataType.Long:
                    if (long.TryParse(value, out var longVal))
                    {
                        res = client.Write(address, longVal, stationNumber, funticonCode);
                    }
                    break;
                case DataType.uLong:
                    if (ulong.TryParse(value, out var ulongVal))
                    {
                        res = client.Write(address, ulongVal, stationNumber, funticonCode);
                    }
                    break;
                case DataType.Float:
                    if (float.TryParse(value, out var floatVal))
                    {
                        res = client.Write(address, floatVal, stationNumber, funticonCode);
                    }
                    break;
                case DataType.Double:
                    if (double.TryParse(value, out var doubleVal))
                    {
                        res = client.Write(address, doubleVal, stationNumber, funticonCode);
                    }
                    break;
            }
            res = res ?? new Result() { IsSucceed = false, Err = "请输入正确的值" };
            return res;
        }
    }
}
