using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment5.Interfaces
{
    internal interface IAuthenticationService
    {
        void AuthenticateUser(string userName, string password);
        void AuthorizeUser(User user, string request);
    }
}
