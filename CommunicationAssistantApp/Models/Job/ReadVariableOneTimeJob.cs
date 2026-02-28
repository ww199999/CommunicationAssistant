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
    public class ReadVariableOneTimeJob : IDeviceJob
    {
        public DeviceJobType JobType { get; set; } = DeviceJobType.Read;
        public Variable Variable { get; set; }
        public Action? OnExcuteCompleted { get; set; } = null;
        private TaskCompletionSource<Result> tcs = new();

        public Task<Result> JobTask
        {
            get => tcs.Task;
        }

        public Task ExecuteAsync(IDevice device)
        {
            var res = device.Read(address: Variable.Address, dataType: Variable.DataType);
            Variable.NewValue = res.Value.ToString();
            OnExcuteCompleted?.Invoke();
            tcs.SetResult(res);
            return Task.CompletedTask;
        }
    }
}
