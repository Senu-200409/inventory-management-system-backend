using InventoryPro.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryPro.Models;
using InventoryPro.DataAccess;
using InventoryPro.Models.RequestApiModels;

namespace InventoryPro.Interfaces
{
    public interface IUsers
    {
        Response PutUsersDetails(UsersRequestAPI requestAPI);
        Response Login(UsersRequestAPI requestAPI);
        Response Register(UsersRequestAPI requestAPI);
    }
}
