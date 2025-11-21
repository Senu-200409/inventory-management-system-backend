using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using InventoryPro.Interfaces;
using InventoryPro.Models;

namespace InventoryPro.Controllers
{
    public class SuppliersController : Controller
    {
        //private ISuppliers _suppliers;

        private readonly ISuppliers _suppliers;

        //DASuppliers DASuppliers = new DASuppliers();

        public SuppliersController(ISuppliers suppliers)
        {
            _suppliers = suppliers;
        }

        // GET: Suppliers
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetAllSuppliers(SuppliersRequestAPI requestAPI)
        {
            var result = _suppliers.GetAllSuppliers(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetSuppliersBySupplierId(SuppliersRequestAPI requestAPI)
        {
            var result = _suppliers.GetSuppliersBySupplierId(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddSuppliersDetails(SuppliersRequestAPI requestAPI)
        {
            var result = _suppliers.AddSuppliersDetails(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult PutSuppliersDetails(SuppliersRequestAPI requestAPI)
        {
            var result = _suppliers.PutSuppliersDetails(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        //[System.Web.Mvc.HttpDelete]
        //public ActionResult DeleteSuppliersDetails(GetSuppliersModel addSuppliers)
        //{
        //    var result = _suppliers.DeleteSuppliersDetails(addSuppliers);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

    }
}