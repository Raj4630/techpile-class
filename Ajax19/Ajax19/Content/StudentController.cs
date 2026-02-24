using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace Ajax19.Content
{
    [Authorize]
    public class StudentController : Controller
    {
        // GET: Student

        public ActionResult Dashboard()
        {
            Response.Write("Welcome ," + User.Identity.Name);
            return View();
        }
        public ActionResult Myprofile()
        {
            return View();
        }
        public ActionResult EditProfile()
        {
            return View();
        }

        public ActionResult Changepassword()
        {
            return View();
        }
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();  
            return RedirectToAction("StudentLogin","Home");
        }
    }
}