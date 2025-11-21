using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using InventoryPro.Interfaces;

namespace InventoryPro.Controllers
{
    public class CustomersController : Controller
    {
        //private ICustomers _customers;

        private readonly ICustomers _customers;

        //DASuppliers DACustomers = new DACustomers();

        public CustomersController(ICustomers customers)
        {
            _customers = customers;
        }

        // GET: customers
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetAllCustomers(CustomersRequestAPI requestAPI)
        {
            var result = _customers.GetAllCustomers(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetCustomersByCustomerId(CustomersRequestAPI requestAPI)
        {
            var result = _customers.GetCustomersByCustomerId(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddCustomersDetails(CustomersRequestAPI requestAPI)
        {
            var result = _customers.AddCustomersDetails(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult PutCustomersDetails(CustomersRequestAPI requestAPI)
        {
            var result = _customers.PutCustomersDetails(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        //[System.Web.Mvc.HttpDelete]
        //public ActionResult DeleteCustomersDetails(GetCustomersModel addCustomers)
        //{
        //    var result = _customers.DeleteCustomersDetails(addCustomers);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

    }
}