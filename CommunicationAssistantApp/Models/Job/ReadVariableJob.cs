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
    public class ReadVariableJob : IDeviceJob
    {
        public DeviceJobType JobType { get; set; } = DeviceJobType.Read;
        public int ReadInterval { get; set; }
        public Action? OnExcuteCompleted { get; set; }
        private TaskCompletionSource<Result> tcs = new();

        public Task<Result> JobTask
        {
            get => tcs.Task;
        }

        public Task ExecuteAsync(IDevice device)
        {
            foreach (var variable in device.GetMonitorVariablesByReadInterval(ReadInterval))
            {
                var res = device.Read(variable.Address, 1, 1, variable.DataType, 3);
                variable.Value = res.Value.ToString();
            }
            OnExcuteCompleted?.Invoke();
            tcs.SetResult(new Result() { IsSucceed = true });
            return Task.CompletedTask;
        }
    }
}
