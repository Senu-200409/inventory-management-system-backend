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
    public class UnitsController : Controller
    {
       
        private readonly IUnits _units;

        //DAUnits DAUnits = new DAUnits();

        public UnitsController(IUnits units)
        {
            _units = units;
        }

        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetAllUnits(UnitsRequestAPI requestAPI)
        {
            var result = _units.GetAllUnits(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetUnitsByUnitId(UnitsRequestAPI requestAPI)
        {
            var result = _units.GetUnitsByUnitId(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddUnitsDetails(UnitsRequestAPI requestAPI)
        {
            var result = _units.AddUnitsDetails(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult PutUnitsDetails(UnitsRequestAPI requestAPI)
        {
            var result = _units.PutUnitsDetails(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        //[System.Web.Mvc.HttpDelete]
        //public ActionResult DeleteUnitsDetails(GetUnitsModel addUnits)
        //{
        //    var result = _units.DeleteUnitsDetails(addUnits);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

    }
}