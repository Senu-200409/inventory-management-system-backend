using InventoryPro.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using InventoryPro.Models.RequestApiModels;

namespace InventoryPro.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUsers _users;

        //DAUsers DAUsers = new DAUsers();

        public UsersController(IUsers users)
        {
            _users = users;
        }

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult PutUsersDetails(UsersRequestAPI requestAPI)
        {
            var result = _users.PutUsersDetails(requestAPI);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Login(UsersRequestAPI requestAPI)
        {
            var response = _users.Login(requestAPI);
            return Json(response, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Register(UsersRequestAPI requestAPI)
        {
            var Admin = _users.Register(requestAPI);
            return Json(Admin, JsonRequestBehavior.AllowGet);
        }

    }
}