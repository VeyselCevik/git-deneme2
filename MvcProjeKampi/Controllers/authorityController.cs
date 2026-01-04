using BusinesLayer.Concrete;
using BusinesLayer.ValidationRules;
using DataAccessLayer.EntitiyFramvork;
using EntitiyLayer.Concrete;
using FluentValidation.Results;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Management;
using System.Web.Mvc;

namespace MvcProjeKampi.Controllers
{
    public class authorityController : Controller
    {
        AdminYetkiManager yetki = new AdminYetkiManager(new EfAdminYetkiDal());
        YetkiValidatör validatör = new YetkiValidatör();
        // GET: authority
        public ActionResult Index()
        { 
            var yetkivalues = yetki.GetAdminList().Where(x => x.AdminStatus == true).ToList(); ;
            return View(yetkivalues);
        }

        public ActionResult PassiveList()
        {
            var yetkivalues = yetki.GetAdminList().Where(x => x.AdminStatus == false).ToList(); ;
            return View(yetkivalues);

        }

        public ActionResult Active(int id)
        {
            var values=yetki.GetById(id);
            values.AdminStatus = true;
            yetki.AdminServiceUpdate(values);
            return RedirectToAction("PassiveList");

        }

        [HttpGet]
        public ActionResult AddAdmin()
        {
            ViewBag.RoleList = new SelectList(new List<string> { "A", "B", "C" });
            return View();
        }
        [HttpPost]
        public ActionResult AddAdmin(Admin p)
        {
            ValidationResult result = validatör.Validate(p);

            if (result.IsValid)
            {
                p.AdminStatus = true;
                yetki.AdminServiceAdd(p);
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
        public ActionResult AddUpdate(int id)
        {
            var adminvalues = yetki.GetById(id);
            return View(adminvalues);
        }

        [HttpPost]
        public ActionResult AddUpdate(Admin p)
        {
            yetki.AdminServiceUpdate(p);
            return RedirectToAction("Index");
        }
        public ActionResult Statusupdate(int id)
        {
            var adminvalues = yetki.GetById(id);
            adminvalues.AdminStatus = false;
            yetki.AdminServiceUpdate(adminvalues);

            return RedirectToAction("Index");
        }

    }
}