using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationAssistantApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CommunicationAssistantApp.Controllers
{
    [Route("[controller]/[action]")]
    public class DeviceController:ControllerBase
    {
        private readonly MainModel mainModel;

        public DeviceController(MainModel mainModel)
        {
            this.mainModel = mainModel;
        }

        [HttpGet]
        public ActionResult<List<Dictionary<string, string>>> FindAllDevices()
        {
            var resList = new List<Dictionary<string, string>>();
            var devices = mainModel.Devices.ToList();
            foreach (var device in devices)
            {
                var deviceDic = new Dictionary<string, string>();
                resList.Add(deviceDic);
                var type = device.GetType();
                var pros = type.GetProperties(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance);
                foreach (var pro in pros)
                {
                    var val = pro.GetValue(device);
                    deviceDic.Add(pro.Name, val?.ToString());
                }
            }
            return Ok(resList);
        }

        [HttpGet]
        [Route("{name}")]
        public ActionResult<Dictionary<string, string>> FindByName(string name)
        {
            //是否存在
            var device = mainModel.Devices.FirstOrDefault(d => d.DeviceName == name);
            if (device != null)
            {
                Dictionary<string, string> deviceDic = new();
                var type = device.GetType();
                foreach (var pro in type.GetProperties(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance))
                {
                    var val = pro.GetValue(device);
                    deviceDic.Add(pro.Name, val.ToString());
                }
                return Ok(deviceDic);
            }
            else
            {
                return NotFound("设备不存在");
            }
        }
    }
}
