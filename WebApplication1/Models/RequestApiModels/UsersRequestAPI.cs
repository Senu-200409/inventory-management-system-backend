using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryPro.Models.RequestApiModels
{
    public class UsersRequestAPI : RequestAPI
    {
        public string Status { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; } 
        public string USERSID { get; set; } 

    }
}