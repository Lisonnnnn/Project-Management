using ProjectManagement.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProjectManagement.Controllers
{
    public class LoginController : Controller
    {
        ProjectManagementEntities2 db = new ProjectManagementEntities2();
        // GET: Login
        [HttpGet]
        public ActionResult Registration()
        {
            return View();
        }


        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string username , string password)
        {
            var user = (from u in db.Users
                        where u.Username.Equals(username) && u.Password.Equals(password)
                        select u).SingleOrDefault();
            if (user != null)
            {
                Session["user"] = user;
            
            
            if (user.Role == "supervisor")
            {
                return RedirectToAction("Projects", "Supervisor");
            }
            else if(user.Role == "member")
            {
                return RedirectToAction("ViewOpenProjects", "Member");
            }
            }
            TempData["msg"] = "Username and password is invalid";
            TempData["class"] = "danger";



            return View();
        }
    }
}