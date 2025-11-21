using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryPro.DataAccess;
using InventoryPro.Models;
using Response = InventoryPro.Models.Response;

namespace InventoryPro.Interfaces
{
    public interface ICategories
    {
        Response AddCategoriesDetails(CategoriesRequestAPI requestAPI);
        Response GetAllCategories(CategoriesRequestAPI requestAPI);
        Response GetCategoriesByCategoryId(CategoriesRequestAPI requestAPI);
        Response PutCategoriesDetails(CategoriesRequestAPI requestAPI);

        //Response DeleteCategoriesDetails(CategoriesRequestAPI requestAPI);

    }
}
