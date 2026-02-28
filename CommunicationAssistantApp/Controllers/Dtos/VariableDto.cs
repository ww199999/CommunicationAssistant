using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.Models.Enums;

namespace CommunicationAssistantApp.Controllers.Dtos
{
    public record VariableDto(string Name, string DeviceName, string CurrentValue, DataType DataType, string Address, float Rate);
}
