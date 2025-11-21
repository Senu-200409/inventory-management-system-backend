using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryPro.Models;

namespace InventoryPro.Interfaces
{
    public interface ISuppliers
    {
        Response AddSuppliersDetails(SuppliersRequestAPI requestAPI);
        Response GetAllSuppliers(SuppliersRequestAPI requestAPI);
        Response GetSuppliersBySupplierId(SuppliersRequestAPI requestAPI);
        Response PutSuppliersDetails(SuppliersRequestAPI requestAPI);

        //Response DeleteSuppliersDetails(GetSuppliersModel addSuppliers);

    }
}
 