using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR10.Auth
{
    public static class AuthManager
    {
        public static Users CurrentUser { get; set; }

        public static bool IsAuthorized => CurrentUser != null;

        public static void Logout() => CurrentUser = null;
    }
}
