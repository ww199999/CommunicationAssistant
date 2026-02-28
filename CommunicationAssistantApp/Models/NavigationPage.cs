using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaterialDesignThemes.Wpf;

namespace CommunicationAssistantApp.Models
{
    public class NavigationPage
    {
        public string Name { get; set; }
        public PackIconKind? IconKind { get; set; }
        public List<NavigationPage> Childrens { get; set; } = new();
        public string ViewName { get; set; }
    }
}
