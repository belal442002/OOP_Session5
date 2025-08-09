using Assignment5.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Assignment5
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        private readonly List<User> _users;
        public BasicAuthenticationService()
        {
            _users = new List<User>()
            { 
                new User()
                {
                    Id = 1,
                    UserName = "John@example.com",
                    Password = "123",
                    Role = Roles.Read
                },
                new User()
                {
                    Id = 1,
                    UserName = "Doe@example.com",
                    Password = "123",
                    Role = Roles.Read
                },
                new User()
                {
                    Id = 1,
                    UserName = "Nepo@example.com",
                    Password = "123",
                    Role = Roles.Write
                },
            };
        }
        public void AuthenticateUser(string user, string password)
        {
            bool userExist = 
            _users.Any(u => u.UserName == user && u.Password == password);

            Console.WriteLine(userExist);
        }

        public void AuthorizeUser(User user, string request)
        {
            bool userExist =
            _users.Any(u => u.UserName == user.UserName && u.Password == user.Password && u.Role == user.Role);
            Console.WriteLine((Enum.TryParse(request, true, out Roles role) && userExist));
        }
    }
}
