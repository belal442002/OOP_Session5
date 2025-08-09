using Assignment5.Interfaces;

namespace Assignment5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Q1
            //Circle circle = new Circle();
            //Rectangle rectangle = new Rectangle();

            //circle.DisplayShapInfo();
            //rectangle.DisplayShapInfo();

            // -------------------------------------------------------

            // Q2
            //// UnAuthenticated
            //User unAuthUser = new User()
            //{ 
            //    Id = 1,
            //    UserName = "Jon@expamle.lcom",
            //    Password = "123",
            //    Role = Roles.Read
            //};
            //// AuthenticatedUser
            //User authUser = new User()
            //{
            //    Id = 1,
            //    UserName = "John@example.com",
            //    Password = "123",
            //    Role = Roles.Read
            //};
            //IAuthenticationService authenticationService = new BasicAuthenticationService();

            //authenticationService.AuthenticateUser(unAuthUser.UserName, unAuthUser.Password);
            //authenticationService.AuthenticateUser(authUser.UserName, authUser.Password);

            //authenticationService.AuthorizeUser(unAuthUser, unAuthUser.Role.ToString());
            //authenticationService.AuthorizeUser(authUser, authUser.Role.ToString());

            //-----------------------------------------------------------------------------

            // Q3
            //// Create some users to recieve notification messages
            //Recipient recipient1 = new Recipient
            //{
            //    Name = "recipient 1",
            //};

            //Recipient recipient2 = new Recipient
            //{
            //    Name = "recipient 2",
            //};

            //// Define the notifictaion service
            //INotificationService notificationService = new SMSNotificationService();

            //// Notify users
            //notificationService.Notify(recipient1, "SMS message 1");
            //notificationService.Notify(recipient2, "SMS message 1");
            //notificationService.Notify(recipient2, "SMS message 2");


            //// Change the notification service
            //notificationService = new PushNotificationService();

            //// Notify users
            //notificationService.Notify(recipient1, "Push message 1");
            //notificationService.Notify(recipient1, "SMS message 2");
            //notificationService.Notify(recipient2, "Push message 1");

            //// Recipents see thier notification messages
            //recipient1.SeeNewNotifications();
            //Console.WriteLine();
            //recipient2.SeeNewNotifications();
            //Console.WriteLine();


            //// Change the notification service
            //notificationService = new EmailNotificationService();

            //// Notify users
            //notificationService.Notify(recipient1, "Email message 1");
            //notificationService.Notify(recipient1, "Email message 2");
            //notificationService.Notify(recipient2, "Email message 1");

            //// Recipents see thier new notification messages
            //recipient1.SeeNewNotifications();
            //Console.WriteLine();
            //recipient2.SeeNewNotifications();
            //Console.WriteLine();


            //// Now the new notifications list is empty
            //recipient1.SeeNewNotifications();
            //Console.WriteLine();
            //recipient2.SeeNewNotifications();
            //Console.WriteLine();


            //// Recipents see thier all notification messages, the unseen and seen one
            //recipient1.SeeAllNotifications();
            //Console.WriteLine();
            //recipient2.SeeAllNotifications();
            //Console.WriteLine();

        }
    }
}
