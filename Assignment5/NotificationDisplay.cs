using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment5
{
    internal class NotificationDisplay
    {
        public NotificationType NotificationType { get; set; }
        public List<string> Messages { get; set; } = new List<string>();
    }
}
