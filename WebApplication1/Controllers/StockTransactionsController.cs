using InventoryPro.Interfaces;
using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace InventoryPro.Controllers
{
    public class StockTransactionsController : Controller
    {
        //private IStockTransactions _stocktransactions;

        private readonly IStockTransactions _stocktransactions;

        //DAStockTransactions DAStockTransactions = new DAStockTransactions();

        public StockTransactionsController(IStockTransactions stocktransactions)
        {
            _stocktransactions = stocktransactions;
        }

        // GET: StockTransactions
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetAllStockTransactions(StockTransactionsRequestAPI requestAPI)
        {
            var result = _stocktransactions.GetAllStockTransactions(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetStockTransactionsByTransactionId(StockTransactionsRequestAPI requestAPI)
        {
            var result = _stocktransactions.GetStockTransactionsByTransactionId(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddStockTransactionsDetails(StockTransactionsRequestAPI requestAPI)
        {
            var result = _stocktransactions.AddStockTransactionsDetails(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult PutStockTransactionsDetails(StockTransactionsRequestAPI requestAPI)
        {
            var result = _stocktransactions.PutStockTransactionsDetails(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        //[System.Web.Mvc.HttpDelete]
        //public ActionResult DeleteStockTransactionsDetails(GetStockTransactionsModel addStockTransactions)
        //{
        //    var result = _stocktransactions.DeleteStockTransactionsDetails(addStockTransactions);
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

    }
}