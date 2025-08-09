using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment5
{
    internal class Notification
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? Message { get; set; }
        public NotificationType NotificationType { get; set; }
        public bool Seen { get; set; } = false;
    }
}
