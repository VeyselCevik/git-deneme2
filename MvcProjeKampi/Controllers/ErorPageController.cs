using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace MvcProjeKampi.Controllers
{
    public class ErorPageController : Controller
    {
        // GET: ErorPage

        //Burası Hata sayfası en popüler hatlar girilmiştir ekleme yapmak için önce burdan tanımla sonra web.config tarafından bağla 
        public ActionResult Page403()
        {
            Response.StatusCode = 403;
            Response.TrySkipIisCustomErrors = true;
            return View();
        }
        public ActionResult Page404()
        {
            Response.StatusCode = 404;
            Response.TrySkipIisCustomErrors = true;
            return View();
        }
        
        public ActionResult Page500() 
        {
            Response.StatusCode =500;
            Response.TrySkipIisCustomErrors = true;
            return View();
        }
        public ActionResult Page503() 
        {
            Response.StatusCode=503;
            Response.TrySkipIisCustomErrors=true;
            return View();
        }

    }
}