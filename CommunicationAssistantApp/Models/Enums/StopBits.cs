using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.Converters;

namespace CommunicationAssistantApp.Models.Enums
{
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum StopBits
    {
        [Description("1")]
        One = 1,
        [Description("2")]
        Two = 2,
        [Description("1.5")]
        OnePointFive = 3
    }
}
