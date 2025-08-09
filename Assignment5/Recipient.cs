using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment5
{
    internal class Recipient
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? Name { get; set; }
        public List<Notification>? Notifications { get; set; } = new List<Notification>();

        public void SeeNewNotifications()
        {
            if(Notifications is null || Notifications.Count == 0)
            {
                Console.WriteLine("Notifications list are empty");
                return;
            }

            List<NotificationDisplay> notifications = 
                Notifications.Where(n => n.Seen == false)
                .GroupBy(n => new { n.NotificationType}).
                Select(g => new NotificationDisplay()
                {
                    NotificationType = g.Key.NotificationType,
                    Messages = g.Select(n => n?.Message ?? "Empty Message").ToList()
                }).ToList();

            Console.WriteLine($"UnSeen Notification List For {this.Name} User");
            foreach (var notification in notifications)
            {
                Console.WriteLine($"{notification.NotificationType} Messages: ");
                foreach (var message in notification.Messages)
                {
                    Console.WriteLine(message);
                }
                Console.WriteLine("----------------------------------------------------");
            }

            if (notifications.Count == 0)
            {
                Console.WriteLine("UnSeen Notification list are empty");
                return;
            }

            this.Notifications.ForEach(n => n.Seen = true);
        }


        public void SeeAllNotifications()
        {
            if (Notifications is null || Notifications.Count == 0)
            {
                Console.WriteLine("Notifications list are empty");
                return;
            }

            List<NotificationDisplay> notifications =
                Notifications
                .GroupBy(n => new { n.NotificationType }).
                Select(g => new NotificationDisplay()
                {
                    NotificationType = g.Key.NotificationType,
                    Messages = g.Select(n => n?.Message ?? "Empty Message").ToList()
                }).ToList();

            Console.WriteLine($"Notification List For {this.Name} User");
            foreach (var notification in notifications)
            {
                Console.WriteLine($"{notification.NotificationType} Messages: ");
                foreach (var message in notification.Messages)
                {
                    Console.WriteLine(message);
                }
                Console.WriteLine("----------------------------------------------------");
            }

            this.Notifications.ForEach(n => n.Seen = true);
        }
    }
}
