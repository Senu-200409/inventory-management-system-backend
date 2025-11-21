using InventoryPro.DataAccess;
using InventoryPro.Interfaces;
using System.Web.Mvc;
using Unity;
using Unity.Mvc5;
using InventoryPro.Models;

namespace InventoryPro
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
            var container = new UnityContainer();

            // Register your interfaces and implementations
            //container.RegisterType<ITest, DATest>();
            //container.RegisterType<IUser, DAUser>();

            container.RegisterType<ICategories, DACategories>();
            container.RegisterType<IUnits, DAUnits>();
            container.RegisterType<IProducts, DAProducts>();
            container.RegisterType<ISuppliers, DASuppliers>();
            container.RegisterType<ICustomers, DACustomers>();
            container.RegisterType<IPurchaseOrders, DAPurchaseOrders>();
            container.RegisterType<IPurchaseOrderItems, DAPurchaseOrderItems>();
            container.RegisterType<ISalesOrders, DASalesOrders>();
            container.RegisterType<ISalesOrderItems, DASalesOrderItems>();
            container.RegisterType<IStockTransactions, DAStockTransactions>();
            container.RegisterType<IUsers, DAUsers>();

            // Set the dependency resolver for MVC
            DependencyResolver.SetResolver(new UnityDependencyResolver(container));
        }
    }
}
