using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationAssistantApp.Utils
{
    public static class ReflectUtil
    {
        public static Dictionary<string,object> PropertyToDic(object obj)
        {

            Dictionary<string, object> kvs = new();
            var pros = obj.GetType().GetProperties();
            foreach (var pro in pros)
            {
                kvs[pro.Name] = pro.GetValue(obj);
            }
            return kvs;
        }
    }
}
