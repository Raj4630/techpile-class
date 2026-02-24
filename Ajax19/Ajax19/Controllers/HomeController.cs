using Ajax19.Models;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using web.Models;

namespace Ajax19.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        DbLayer db = new DbLayer();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }



        public ActionResult Registration()
        {

            return View();
        }

        [HttpPost]
        public JsonResult Registration(RegisterModel rm)
                        {

            int res = db.ExecuteDML("sp_Registration", new SqlParameter[]
            {
new SqlParameter("@name",rm.name),
new SqlParameter("@gender",rm.gender),
new SqlParameter("@dob",rm.dob),
new SqlParameter("@email",rm.email),
new SqlParameter("@password",rm.password),
new SqlParameter("@college",rm.college),
new SqlParameter("@course",rm.course),
new SqlParameter("@year",rm.year),
new SqlParameter("@address",rm.address),
new SqlParameter("@action",1),

            });

            if (res > 0)
                return Json(" data insert successfully", JsonRequestBehavior.AllowGet);
            else
                return Json("failed", JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        public ActionResult StudentLogin()
        {

            return View();
        }
        [HttpPost]
        public JsonResult StudentLogin( string email,string password)
        {
                   DbLayer db= new DbLayer();
            DataTable dt = db.ExecuteSelect("sp_Registration", new SqlParameter[]
            {
                new SqlParameter("@email",email),
                new SqlParameter("@password",password),
                new SqlParameter("@action",6),
            });
            if (dt.Rows.Count == 0)
            {
                return Json("mismatched", JsonRequestBehavior.AllowGet);
            }

            
                else
                {
                    // User logged in hai ya nahi Kis page ko access kar sakta hai


                    FormsAuthentication.SetAuthCookie(email, false);
                    //FormsAuthentication.SetAuthCookie user ko authenticate karta hai aur browser me authentication cookie set karta hai,
                    //jisse ASP.NET ko pata chal jata hai ki user logged in hai.
                    return Json(1, JsonRequestBehavior.AllowGet);
                }
                   
           }
           

      



        [HttpGet]
        public JsonResult GetStudents()
        {
            List<RegisterModel> students =
                db.GetStudentData("sp_Registration", new SqlParameter("@action", 3));

            return Json(students, JsonRequestBehavior.AllowGet);
        }


        public ActionResult AllData()
        {


            return View();
        }
         public JsonResult GetAllData()
        {
            List<RegisterModel> list = db.GetStudentData("sp_Registration", new SqlParameter("@action", 3));
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult StudentUpdate(string email)
        {
            return View();
        }
        [HttpPost]
        public JsonResult StudentUpdate(RegisterModel rm)
        {

            int res = db.ExecuteDML("sp_Registration", new SqlParameter[]
            {
new SqlParameter("@name",rm.name),
new SqlParameter("@gender",rm.gender),
new SqlParameter("@dob",rm.dob),
new SqlParameter("@email",rm.email),
new SqlParameter("@password",rm.password),
new SqlParameter("@college",rm.college),
new SqlParameter("@course",rm.course),
new SqlParameter("@year",rm.year),
new SqlParameter("@address",rm.address),
new SqlParameter("@action",4),

            });

            if (res > 0)
                return Json(" data delete  successfully", JsonRequestBehavior.AllowGet);
            else
                return Json("failed", JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult Studentdelete(string email)
        {
            int res = db.ExecuteDML("sp_Registration",
                new SqlParameter("@action", 5),
                new SqlParameter("@email", email)

                      );

            if (res > 0)
            {
                FormsAuthentication.SignOut();
                return Json(res, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(res, JsonRequestBehavior.AllowGet);
            }

        }
    }
}