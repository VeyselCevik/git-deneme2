using BusinesLayer.Concrete;
using BusinesLayer.ValidationRules;
using DataAccessLayer.Concrete;
using DataAccessLayer.EntitiyFramvork;
using EntitiyLayer.Concrete;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcProjeKampi.Controllers
{
    public class WriterPanelContentController : Controller
    {
        ContentManager cm = new ContentManager(new EfContentDal());
        WriterPanelContentValidatör validatör =new WriterPanelContentValidatör();
        Context c = new Context();
        public ActionResult MyContent(string p)
        {
            p = (string)Session["WriterMail"];
            var writeridinfo=c.writers.Where(x=>x.WriterMail==p).Select(y=>y.WriterID).FirstOrDefault();
            var contentvalues = cm.GetContentListWriter(writeridinfo);
            return View(contentvalues);
        }
        [HttpGet]
        public ActionResult addContent(int id)
        {
            ViewBag.d = id;
            return View();
        }
        [HttpPost]
        public ActionResult addContent(Content p)
        {

            ValidationResult result = validatör.Validate(p);

            if (result.IsValid)
            {
                string mail = (string)Session["WriterMail"];
                var writeridinfo = c.writers.Where(x => x.WriterMail == mail).Select(y => y.WriterID).FirstOrDefault();
                p.ContentDate = DateTime.Parse(DateTime.Now.ToShortDateString());
                p.WriterID = writeridinfo;
                p.ContentStatus = true;
                cm.ContentServiceAdd(p);
                return RedirectToAction("MyContent");
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(item.PropertyName, item.ErrorMessage);
                }
            }
            return View();
           
        }
    }
}