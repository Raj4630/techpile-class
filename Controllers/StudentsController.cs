using Ajax19.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using web.Models;

namespace Ajax19.Controllers
{
    [Authorize]
    public class StudentsController : Controller
    {
        DbLayer db= new DbLayer();
        // GET: Student
        public ActionResult Dashboard()
        {
            //RegisterModel model = new RegisterModel()
            //{
            //    name = "raj",
            //    gender = "Male",
            //    dob = DateTime.Now,
            //    email = "rajk742665@gmail.com",
            //    password = 233,
            //    college = "gpbu",
            //    course = "diploma",
            //    year = 2025,
            //    address = "kanpur"
            //};

            return View();
        }



    
        public ActionResult Changepassword()
        {
            return View();
        }

        public ActionResult Logout()
        {
            return View();
        }
     
        public JsonResult GetUserProfile()
        {
           
            List<RegisterModel> rows = db.GetStudentData(
                "sp_Registration",
                new SqlParameter("@action", 3),
                new SqlParameter("@email", User.Identity.Name)
            );

            if (rows.Count > 0)
            {
                return Json(rows[0], JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(0, JsonRequestBehavior.AllowGet);
            }
        }

     
        public ActionResult EditProfile()
        {
            return View();
        }

        // delete form ajax

        public JsonResult DeleteProfile()
        {
      int res=  db.ExecuteDML("sp_Registration",
          new SqlParameter("@action", 5),
          new SqlParameter("@email",User.Identity.Name)
                
                );

            if(res>1)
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
