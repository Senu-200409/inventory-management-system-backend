using InventoryPro.Interfaces;
using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace InventoryPro.Controllers
{
    public class PurchaseOrdersController : Controller
    {
        //private IPurchaseOrders _purchaseorders;

        private readonly IPurchaseOrders _purchaseorders;

        //DAPurchaseOrders DAPurchaseOrders = new DAPurchaseOrders();

        public PurchaseOrdersController(IPurchaseOrders purchaseorders)
        {
            _purchaseorders = purchaseorders;
        }

        // GET: P\purchaseorders
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetAllPurchaseOrders(PurchaseOrdersRequestAPI requestAPI)
        {
            var result = _purchaseorders.GetAllPurchaseOrders(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetPurchaseOrdersByPurchaseOrderId(PurchaseOrdersRequestAPI requestAPI)
        {
            var result = _purchaseorders.GetPurchaseOrdersByPurchaseOrderId(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddPurchaseOrdersDetails(PurchaseOrdersRequestAPI requestAPI)
        {
            var result = _purchaseorders.AddPurchaseOrdersDetails(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult PutPurchaseOrdersDetails(PurchaseOrdersRequestAPI requestAPI)
        {
            var result = _purchaseorders.PutPurchaseOrdersDetails(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        //[System.Web.Mvc.HttpDelete]
        //public ActionResult DeletePurchaseOrdersDetails(GetPurchaseOrdersModel addPurchaseOrders)
        //{
        //    var result = _purchaseorders.DeletePurchaseOrdersDetails(addPurchaseOrders);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

    }
}