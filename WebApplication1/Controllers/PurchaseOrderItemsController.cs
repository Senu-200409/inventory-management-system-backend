using InventoryPro.Interfaces;
using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace InventoryPro.Controllers
{
    public class PurchaseOrderItemsController : Controller
    {
        //private IPurchaseOrderItems _purchaseorderitems;

        private readonly IPurchaseOrderItems _purchaseorderitems;

        //DAPurchaseOrderItems DAPurchaseOrderItems = new DAPurchaseOrderItems();

        public PurchaseOrderItemsController(IPurchaseOrderItems purchaseorderitems)
        {
            _purchaseorderitems = purchaseorderitems;
        }

        // GET: purchaseorderitems
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetAllPurchaseOrderItems(PurchaseOrderItemsRequestAPI requestAPI)
        {
            var result = _purchaseorderitems.GetAllPurchaseOrderItems(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetPurchaseOrderItemsByItemId(PurchaseOrderItemsRequestAPI requestAPI)
        {
            var result = _purchaseorderitems.GetPurchaseOrderItemsByItemId(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddPurchaseOrderItemsDetails(PurchaseOrderItemsRequestAPI requestAPI)
        {
            var result = _purchaseorderitems.AddPurchaseOrderItemsDetails(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

    }
}