using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryPro.Models;

namespace InventoryPro.Interfaces
{
    public interface ICustomers
    {
        Response AddCustomersDetails(CustomersRequestAPI requestAPI);
        Response GetAllCustomers(CustomersRequestAPI requestAPI);
        Response GetCustomersByCustomerId(CustomersRequestAPI requestAPI);
        Response PutCustomersDetails(CustomersRequestAPI requestAPI);

        //Response DeleteCustomersDetails(GetCustomersModel addCustomers);

    }
}

