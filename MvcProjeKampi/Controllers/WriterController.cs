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
using System.Web.ModelBinding;
using System.Web.Mvc;

namespace MvcProjeKampi.Controllers
{
    public class WriterController : Controller
    {
        WriterMnager wm = new WriterMnager(new EfWriterDal());
        WriterValidatior _WriterValidatiorr = new WriterValidatior();

        public ActionResult Index()
        {
            var writervalues = wm.GetWriterList();
            
            return View(writervalues);
        }
        [HttpGet]
        public ActionResult AddWriter()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddWriter(Writer p)
        {

            ValidationResult result = _WriterValidatiorr.Validate(p);

            if (result.IsValid)
            {
                wm.WriteAdd(p);
                return RedirectToAction("Index");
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

        [HttpGet]
        public ActionResult EditeWriter(int id)
        {
            var writevalue = wm.GetWriterById(id);
            return View(writevalue);
        }
        [HttpPost]
        public ActionResult EditeWriter(Writer p)
        {
            ValidationResult result = _WriterValidatiorr.Validate(p);

            if (result.IsValid)
            {
                wm.WriterUpdate(p);
                return RedirectToAction("Index");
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
