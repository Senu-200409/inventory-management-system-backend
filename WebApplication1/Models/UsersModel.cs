using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryPro.Models
{
    public class UsersModel
    {
        public string UserID { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public string Status { get; set; } // A / I
    }
}