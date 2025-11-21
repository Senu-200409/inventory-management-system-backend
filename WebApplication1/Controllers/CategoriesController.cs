using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using InventoryPro.Interfaces;

namespace InventoryPro.Controllers
{
    public class CategoriesController : Controller
    {
        //private ICategories _categories;

        private readonly ICategories _categories;

        //DACategories DACategories = new DACategories();

        public CategoriesController(ICategories categories)
        {
            _categories = categories;
        }

        // GET: Test
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetAllCategories(CategoriesRequestAPI requestAPI)
        {
            var result = _categories.GetAllCategories(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetCategoriesByCategoryId(CategoriesRequestAPI requestAPI)
        {
            //if (string.IsNullOrWhiteSpace(requestAPI.Name))
            //{
            //    return Json(new Response { StatusCode = 400, Result = "Category name is required" }, JsonRequestBehavior.AllowGet);
            //}
            var result = _categories.GetCategoriesByCategoryId(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddCategoriesDetails(CategoriesRequestAPI requestAPI)
        {
            var result = _categories.AddCategoriesDetails(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult PutCategoriesDetails(CategoriesRequestAPI requestAPI)
        {
            var result = _categories.PutCategoriesDetails(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        //[System.Web.Mvc.HttpDelete]
        //public ActionResult DeleteCategoriesDetails(GetCategoriesModel addCategories)
        //{
        //    var result = _categories.DeleteCategoriesDetails(addCategories);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

    }
}
