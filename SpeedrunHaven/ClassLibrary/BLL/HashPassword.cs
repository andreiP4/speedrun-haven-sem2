using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.BLL
{
    public static class HashPassword
    {
        public static string GenerateHashedPassword(string password, string salt)
        {
            string hashPassword = BCrypt.Net.BCrypt.HashPassword(password, salt);
            return hashPassword;
        }

        public static string GenerateSalt()
        {
            return BCrypt.Net.BCrypt.GenerateSalt();
        }
    }
}
