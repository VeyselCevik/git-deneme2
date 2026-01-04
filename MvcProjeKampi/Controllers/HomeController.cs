
using Antlr.Runtime;
using BusinesLayer.Concrete;
using BusinesLayer.ValidationRules;
using DataAccessLayer.Concrete;
using DataAccessLayer.EntitiyFramvork;
using EntitiyLayer.Concrete;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Management;
using System.Web.Mvc;
using System.Web.Security;

namespace MvcProjeKampi.Controllers
{

    [AllowAnonymous]
    public class HomeController : Controller
    {

        
        ContactManager cm=new ContactManager(new EfContactDal());
      
        Context c = new Context();
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult HomePage()
        {
            

            var max = c.headings.Count();
            ViewBag.b = max;

            var entry = c.writers.Count();
            ViewBag.c = entry;

            var message = c.messages.Count();
            ViewBag.m = message;
            return View();
           
        }
        [HttpPost]
        public ActionResult newmessage(Contact p)
        {
        
            p.ConteactDate = DateTime.Parse(DateTime.Now.ToShortDateString());
            p.ContactStatus = true;
            p.draftsstatus = true;
            p.ReceverMail = "admin2@gmail.com";
            cm.ContactHomeAdd(p);
            return RedirectToAction("HomePage");
        }


        
    }
}