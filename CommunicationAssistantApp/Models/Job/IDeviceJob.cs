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
    public interface IDeviceJob
    {
        DeviceJobType JobType { get; set; }
        Task ExecuteAsync(IDevice device);
        Action? OnExcuteCompleted { get; set; }
        Task<Result> JobTask { get; }
    }
}
