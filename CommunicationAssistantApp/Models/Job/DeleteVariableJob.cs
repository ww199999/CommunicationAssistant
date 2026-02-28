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
    public class DeleteVariableJob : IDeviceJob
    {
        public Variable Variable { get; set; }
        public DeviceJobType JobType { get; set; } = DeviceJobType.Delete;
        public Action? OnExcuteCompleted { get; set; }
        private TaskCompletionSource<Result> tcs = new();

        public Task<Result> JobTask
        {
            get => tcs.Task;
        }

        public Task ExecuteAsync(IDevice device)
        {
            device.VariableReadIntervalDict[Variable.ReadInterval].Remove(Variable);
            device.Variables.Remove(Variable);
            OnExcuteCompleted?.Invoke();
            tcs.SetResult(new Result() { IsSucceed = true });
            return Task.CompletedTask;
        }
    }
}
