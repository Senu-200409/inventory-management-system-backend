using InventoryPro.Interfaces;
using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace InventoryPro.Controllers
{
    public class SalesOrderItemsController : Controller
    {
        //private ISalesOrderItems _salesorderitems;

        private readonly ISalesOrderItems _salesorderitems;

        //DASalesOrderItems DASalesOrderItems = new DASalesOrderItems();

        public SalesOrderItemsController(ISalesOrderItems salesorderitems)
        {
            _salesorderitems = salesorderitems;
        }

        // GET: salesorderitems
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetAllSalesOrderItems(SalesOrderItemsRequestAPI requestAPI)
        {
            var result = _salesorderitems.GetAllSalesOrderItems(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetSalesOrderItemsByItemId(SalesOrderItemsRequestAPI requestAPI)
        {
            var result = _salesorderitems.GetSalesOrderItemsByItemId(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddSalesOrderItemsDetails(SalesOrderItemsRequestAPI requestAPI)
        {
            var result = _salesorderitems.AddSalesOrderItemsDetails(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

    }
}