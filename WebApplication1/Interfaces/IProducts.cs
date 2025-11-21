using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApplication1.Controllers;
using InventoryPro.Models;

namespace InventoryPro.Interfaces
{
    public interface IProducts
    {
        Response AddProductsDetails(ProductsRequestAPI requestAPI);
        Response GetAllProducts(ProductsRequestAPI requestAPI);
        Response GetProductsByProductId(ProductsRequestAPI requestAPI);
        Response PutProductsDetails(ProductsRequestAPI requestAPI);

        //Response DeleteProductsDetails(GetProductsModel addProducts);

    }
}