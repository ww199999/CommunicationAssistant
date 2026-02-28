using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using CommunicationAssistantApp.Controllers.Dtos;
using CommunicationAssistantApp.Models;
using HandyControl.Controls;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace CommunicationAssistantApp.Controllers
{
    [Route("[controller]/[action]")]
    public class VariableController : ControllerBase
    {
        private readonly MainModel mainModel;
        private MemoryCache memoryCache;

        public VariableController(MainModel mainModel, MemoryCache memoryCache)
        {
            this.mainModel = mainModel;
            this.memoryCache = memoryCache;
        }

        [HttpGet]
        public ActionResult<List<VariableDto>> FindAllVariables()
        {
            var CacheVariableDtos = memoryCache.GetOrCreate<List<VariableDto>>("AllVariables", k =>
            {
                k.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(1);
                var VariableDtoList = new List<VariableDto>();
                foreach (var variable in mainModel.VariableList.ToArray())
                {
                    VariableDtoList.Add(new(Name: variable.Name,
                            DeviceName: variable.Device.DeviceName,
                             Address: variable.Address,
                             DataType: variable.DataType,
                             CurrentValue: variable.Value,
                              Rate: variable.Rate));
                }
                return VariableDtoList;

            });

            return Ok(CacheVariableDtos);
            /*var deviceVariableList = mainModel.MonitorDeviceVariableDic.Select(kv => new { device = kv.Key, variables = kv.Value.ToArray() }).ToArray();
            foreach (var variableList in deviceVariableList)
            {
                foreach(var variable in variableList.variables)
                {
                    VariableDtoLit.Add(new(Name :variable.Name,
                        DeviceName: variableList.device.DeviceName,
                         Address: variable.Address,
                         DataType: variable.DataType,
                         CurrentValue:variable.Value,
                          Rate: variable.Rate) );
                }
            }*/

        }

        [HttpGet]
        [Route("{deviceName}")]
        public ActionResult<List<VariableDto>> FindVariablesByDeiveName(string deviceName)
        {

            var device = mainModel.Devices.FirstOrDefault(d => d.DeviceName == deviceName);
            if (device == null)
            {
                return NotFound("设备不存在");
            }
            if (!mainModel.MonitorDeviceVariableDic.ContainsKey(device))
            {
                return Ok(null);
            }

            var cacheVariableDtos = memoryCache.GetOrCreate<List<VariableDto>>($"variables-device:{deviceName}", k =>
            {
                k.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(1);
                List<VariableDto> variableDtos = new();
                var variableList = mainModel.MonitorDeviceVariableDic[device].ToArray();
                foreach (var variable in variableList)
                {
                    variableDtos.Add(new(variable.Name, device.DeviceName, variable.Value, variable.DataType, variable.Address, variable.Rate));
                }
                return variableDtos;
            });

            return Ok(cacheVariableDtos);
        }

        [HttpGet]
        [Route("{variableName}")]
        public ActionResult<VariableDto> FindVariableByName(string variableName)
        {
            VariableDto? cacheVariableDto = memoryCache.GetOrCreate($"variable-{variableName}", k =>
            {
                k.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(1);
                var variable = mainModel.VariableList.FirstOrDefault(v => v.Name == variableName);
                if (variable == null) return null;
                return new VariableDto(Name: variable.Name,
                        DeviceName: variable.Device.DeviceName,
                        Address: variable.Address,
                        DataType: variable.DataType,
                        CurrentValue: variable.Value,
                        Rate: variable.Rate);
            });
                      
            if(cacheVariableDto == null)
            {
                return NotFound("监控变量不存在");
            }

            return Ok(cacheVariableDto);
        }
    }
}
