using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.Models.Devices;
using CommunicationAssistantApp.Models.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CommunicationAssistantApp.Models
{
    public partial class Variable : ObservableObject
    {
        [ObservableProperty]
        public string _name;

        [ObservableProperty]
        public string _value;

        [ObservableProperty]
        public DataType _dataType = DataType.Short;

        [ObservableProperty]
        public string _address;

        [ObservableProperty]
        public float _rate = 1.0f; //倍率

        [ObservableProperty]
        private int _readInterval = 1000; //读取间隔，单位毫秒

        [ObservableProperty]
        private bool _isMonitor = false;

        partial void OnIsMonitorChanged(bool oldValue, bool newValue)
        {
            if (newValue != oldValue && Device != null)
            {
                if (newValue)
                {
                    Device.StartMonitorVariable(this);
                }
                else
                {
                    Device.StopMonitorVariable(this);
                }
            }
        }

        public IDevice Device { get; set; }
        public bool IsDelete { get; set; } = false;

        partial void OnRateChanged(float oldValue, float newValue)
        {
            if (newValue != oldValue)
            {
                switch (DataType)
                {
                    case DataType.Bool:
                        break;
                    case DataType.Byte:
                        break;
                    case DataType.Short:
                        if (short.TryParse(Value, out var shortValue))
                        {
                            Value = (shortValue * Rate).ToString();
                        }
                        break;
                    case DataType.uShort:
                        if (ushort.TryParse(Value, out var ushortValue))
                        {
                            Value = (ushortValue * Rate).ToString();
                        }
                        break;
                    case DataType.Int:
                        if (int.TryParse(Value, out var intValue))
                        {
                            Value = (intValue * Rate).ToString();
                        }
                        break;
                    case DataType.uInt:
                        if (uint.TryParse(Value, out var uintValue))
                        {
                            Value = (uintValue * Rate).ToString();
                        }
                        break;
                    case DataType.Long:
                        if (long.TryParse(Value, out var longValue))
                        {
                            Value = (longValue * Rate).ToString();
                        }

                        break;
                    case DataType.uLong:
                        if (ulong.TryParse(Value, out var ulongValue))
                        {
                            Value = (ulongValue * Rate).ToString();
                        }
                        break;
                    case DataType.Float:
                        if (float.TryParse(Value, out var floatValue))
                        {
                            Value = (floatValue * Rate).ToString();
                        }
                        break;
                    case DataType.Double:
                        if (double.TryParse(Value, out var doubleValue))
                        {
                            Value = (doubleValue * Rate).ToString();
                        }
                        break;
                }
            }
        }

        public static string GetVal(Variable variable)
        {
            string Value = variable.Value;
            switch (variable.DataType)
            {
                case DataType.Bool:
                    break;
                case DataType.Byte:
                    break;
                case DataType.Short:
                    if (short.TryParse(Value, out var shortValue))
                    {
                        Value = (shortValue * variable.Rate).ToString();
                    }
                    break;
                case DataType.uShort:
                    if (ushort.TryParse(Value, out var ushortValue))
                    {
                        Value = (ushortValue * variable.Rate).ToString();
                    }
                    break;
                case DataType.Int:
                    if (int.TryParse(Value, out var intValue))
                    {
                        Value = (intValue * variable.Rate).ToString();
                    }
                    break;
                case DataType.uInt:
                    if (uint.TryParse(Value, out var uintValue))
                    {
                        Value = (uintValue * variable.Rate).ToString();
                    }
                    break;
                case DataType.Long:
                    if (long.TryParse(Value, out var longValue))
                    {
                        Value = (longValue * variable.Rate).ToString();
                    }

                    break;
                case DataType.uLong:
                    if (ulong.TryParse(Value, out var ulongValue))
                    {
                        Value = (ulongValue * variable.Rate).ToString();
                    }
                    break;
                case DataType.Float:
                    if (float.TryParse(Value, out var floatValue))
                    {
                        Value = (floatValue * variable.Rate).ToString();
                    }
                    break;
                case DataType.Double:
                    if (double.TryParse(Value, out var doubleValue))
                    {
                        Value = (doubleValue * variable.Rate).ToString();
                    }
                    break;
            }
            return Value;
        }

        public void SetVal(string Value)
        {
            switch (this.DataType)
            {
                case DataType.Bool:
                    break;
                case DataType.Byte:
                    break;
                case DataType.Short:
                    if (short.TryParse(Value, out var shortValue))
                    {
                        this.Value = (shortValue * this.Rate).ToString();
                    }
                    break;
                case DataType.uShort:
                    if (ushort.TryParse(Value, out var ushortValue))
                    {
                        this.Value = (ushortValue * this.Rate).ToString();
                    }
                    break;
                case DataType.Int:
                    if (int.TryParse(Value, out var intValue))
                    {
                        this.Value = (intValue * this.Rate).ToString();
                    }
                    break;
                case DataType.uInt:
                    if (uint.TryParse(Value, out var uintValue))
                    {
                        this.Value = (uintValue * this.Rate).ToString();
                    }
                    break;
                case DataType.Long:
                    if (long.TryParse(Value, out var longValue))
                    {
                        this.Value = (longValue * this.Rate).ToString();
                    }

                    break;
                case DataType.uLong:
                    if (ulong.TryParse(Value, out var ulongValue))
                    {
                        this.Value = (ulongValue * this.Rate).ToString();
                    }
                    break;
                case DataType.Float:
                    if (float.TryParse(Value, out var floatValue))
                    {
                        this.Value = (floatValue * this.Rate).ToString();
                    }
                    break;
                case DataType.Double:
                    if (double.TryParse(Value, out var doubleValue))
                    {
                        this.Value = (doubleValue * this.Rate).ToString();
                    }
                    break;
            }
        }

        partial void OnDataTypeChanged(DataType oldValue, DataType newValue)
        {
            GetVal(this);
        }

        public string NewValue { get; set; }
    }
}
