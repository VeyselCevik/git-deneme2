using BusinesLayer.Concrete;
using DataAccessLayer.EntitiyFramvork;
using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace MvcProjeKampi.Controllers
{
    public class AboutController : Controller
    {
        AboutManager abm =new AboutManager(new EfAboutDal());
        // GET: About
        public ActionResult Index()
        {
            var headingvalues=abm.GetAboutList();
            return View(headingvalues);
        }
        [HttpGet]
        public ActionResult AboutAdd()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AboutAdd(About p) 
        {
            abm.AboutServiceAdd(p);
            return RedirectToAction("Index");
        }
        public PartialViewResult AboutPartial()
        {
            return PartialView();
        }
    }
}