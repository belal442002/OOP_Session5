using Assignment5.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment5
{
    internal class EmailNotificationService : INotificationService
    {
        public void Notify(Recipient? recipient, string message)
        {
            if (recipient is null)
            {
                Console.WriteLine("No recipient recieved");
            }

            recipient?.Notifications?.Add(new Notification
            {
                Message = message,
                NotificationType = NotificationType.Email,
            });
        }
    }
}
