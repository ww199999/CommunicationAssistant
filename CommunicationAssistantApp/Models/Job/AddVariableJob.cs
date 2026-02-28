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
    public class AddVariableJob : IDeviceJob
    {
        public Variable Variable { get; set; }
        public DeviceJobType JobType { get; set; } = DeviceJobType.Add;
        public Action? OnExcuteCompleted { get; set; }

        private TaskCompletionSource<Result> tcs = new();

        public Task<Result> JobTask
        {
            get => tcs.Task;
        }

        public Task ExecuteAsync(IDevice device)
        {
            //把点位根据频率添加到对应的集合
            if (
                device.VariableReadIntervalDict.TryGetValue(
                    Variable.ReadInterval,
                    out var variables
                )
            )
            {
                variables.Add(Variable);
            }
            else
            {
                device.VariableReadIntervalDict.Add(
                    Variable.ReadInterval,
                    new List<Variable>() { Variable }
                );
            }
            device.Variables.Add(Variable);
            OnExcuteCompleted?.Invoke();
            tcs.SetResult(new Result() { IsSucceed = true });
            return Task.CompletedTask;
        }
    }
}
