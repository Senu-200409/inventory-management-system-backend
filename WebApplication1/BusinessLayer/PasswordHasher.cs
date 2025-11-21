using Org.BouncyCastle.Crypto.Generators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Helpers;

namespace InventoryPro.BusinessLayer
{
    public class PasswordHasher
    {
        public string HashPassword(string password)
        {
            //if (string.IsNullOrEmpty(password))
            //    throw new ArgumentException("Password cannot be null or empty", nameof(password));
            //{
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
     

        // Verify the password
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}