using InventoryPro.Interfaces;
using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace InventoryPro.Controllers
{
    public class SalesOrdersController : Controller
    {
        private readonly ISalesOrders _salesorders;

        public SalesOrdersController(ISalesOrders salesorders)
        {
            _salesorders = salesorders;
        }

        // GET: SalesOrders
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetAllSalesOrders(SalesOrdersRequestAPI requestAPI)
        {
            var result = _salesorders.GetAllSalesOrders(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetSalesOrdersBySalesOrderId(SalesOrdersRequestAPI requestAPI)
        {
            var result = _salesorders.GetSalesOrdersBySalesOrderId(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddSalesOrdersDetails(SalesOrdersRequestAPI requestAPI)
        {
            var result = _salesorders.AddSalesOrdersDetails(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult PutSalesOrdersDetails(SalesOrdersRequestAPI requestAPI)
        {
            var result = _salesorders.PutSalesOrdersDetails(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        //[System.Web.Mvc.HttpDelete]
        //public ActionResult DeleteSalesOrdersDetails(GetSalesOrdersModel addSalesOrders)
        //{
        //    var result = _salesorders.DeleteSalesOrdersDetails(addSalesOrders);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

    }
}