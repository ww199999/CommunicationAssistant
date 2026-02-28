using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.Models.Enums;
using CommunicationAssistantApp.Models.Job;
using CommunityToolkit.Mvvm.ComponentModel;
using IoTClient;
using IoTClient.Models;

namespace CommunicationAssistantApp.Models.Devices
{
    public interface IDevice
    {
        string DeviceName { get; set; }
        DeviceType DeviceType { get; }
        DateTime UpdateTime { get; set; }
        DeviceState State { get; set; }
        ObservableCollection<Variable> Variables { get; set; }

        Dictionary<int, ICollection<Variable>> VariableReadIntervalDict { get; set; }

        Result Connect();
        Result Close();
        bool IsModbusDevice { get; }

        DeviceJobManager JobManager { get; set; }

        bool IsDelete { get; set; }
        bool CanMonitor { get; set; }
        object Client { get; }
        Result Write(
            string address,
            string value,
            byte stationNumber = 1,
            DataType dataType = DataType.Short,
            byte funticonCode = 16
        );
        dynamic Read(
            string address,
            ushort leng = 1,
            byte stationNumber = 1,
            DataType dataType = DataType.Short,
            byte funticonCode = 3
        );

        //Todo:
        void StartMonitorVariable(Variable variable) { }
        void StopMonitorVariable(Variable variable) { }

        ValueTask DeleteVariable(Variable variable)
        {
            variable.IsDelete = true;
            return JobManager.DeleteVariableAsync(variable);
        }

        Task<Result> AddVariable(Variable variable)
        {
            return JobManager.AddVariableAsync(variable);
        }

        Task<Result> WriteValue(Variable variable, string value)
        {
            return JobManager.WriteVariableAsync(variable, value);
        }

        Task<Result> ReadOneTime(Variable variable)
        {
            return JobManager.ReadVariableOneTimeAsync(variable);
        }

        Task<Result> ReadOneTime(string address, DataType dataType = DataType.Short)
        {
            var variable = new Variable() { Address = address, DataType = dataType };
            return JobManager.ReadVariableOneTimeAsync(variable);
        }

        async Task DeleteDevice()
        {
            await JobManager.DestoryDevice();
            var methodInfo = Client.GetType().GetMethod("Close");
            methodInfo?.Invoke(Client, null);
        }

        IEnumerable<Variable> GetMonitorVariables()
        {
            foreach (var item in Variables)
            {
                if (item.IsDelete || !item.IsMonitor)
                    continue;
                yield return item;
            }
        }

        IEnumerable<Variable> GetMonitorVariablesByReadInterval(int readInterval)
        {
            if (VariableReadIntervalDict.TryGetValue(readInterval, out var variables))
            {
                foreach (var item in variables)
                {
                    if (!item.IsDelete && item.IsMonitor)
                        yield return item;
                }
            }
        }
    }
}
