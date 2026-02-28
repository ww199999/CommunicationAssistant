using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.Models.Devices;
using CommunicationAssistantApp.Models.Enums;
using IoTClient;

namespace CommunicationAssistantApp.Models.Job
{
    public class WriteVariableJob : IDeviceJob
    {
        public Variable Variable { get; set; }
        public DeviceJobType JobType { get; set; } = DeviceJobType.Write;
        public string Value { get; set; }
        public Action? OnExcuteCompleted { get; set; }
        private TaskCompletionSource<Result> tcs = new();

        public Task<Result> JobTask
        {
            get => tcs.Task;
        }

        public Task ExecuteAsync(IDevice device)
        {
            var res = device.Write(
                value: Value,
                address: Variable.Address,
                dataType: Variable.DataType
            );
            OnExcuteCompleted?.Invoke();
            tcs.SetResult(res);
            return Task.CompletedTask;
        }
    }
}
