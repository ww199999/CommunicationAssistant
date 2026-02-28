using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.Models.Enums;

namespace CommunicationAssistantApp.Attribute
{
    [AttributeUsage(AttributeTargets.Class)]
    public class DeviceTypeAttribute : System.Attribute
    {
        public DeviceType DeviceType { get; set; }
        public string DeviceTypeName { get; set; }

        public DeviceTypeAttribute(DeviceType deviceType, string deviceTypeName)
        {
            DeviceType = deviceType;
            DeviceTypeName = deviceTypeName;
        }
    }
}
