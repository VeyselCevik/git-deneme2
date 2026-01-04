using BusinesLayer.Concrete;
using BusinesLayer.ValidationRules;
using DataAccessLayer.Abstract;
using DataAccessLayer.EntitiyFramvork;
using EntitiyLayer.Concrete;
using FluentValidation.Results;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;

namespace MvcProjeKampi.Controllers
{
    public class HeadingController : Controller
    {

        HeadingManager hm = new HeadingManager(new EfHeadingDal());
        HeadingValidatior _Headingvalidator = new HeadingValidatior();
        CategoryManager cm = new CategoryManager(new EfCategoryDal());
        WriterMnager vm = new WriterMnager(new EfWriterDal());

        public ActionResult Index(string p)
        {

            var values = string.IsNullOrEmpty(p)
        ? hm.GeHeadingList().Where(x => x.HeadingStatus == true).ToList()
        : hm.Searchheadings(p);
            return View(values);


        }

        [HttpGet]
        public ActionResult AddHeading()
        {
            List<SelectListItem> valuecategory = (from x in cm.GetCategoryList()
                                                  select new SelectListItem
                                                  {
                                                      Text = x.CategoryName,
                                                      Value = x.CategoryID.ToString()
                                                  }).ToList();
            List<SelectListItem> valueWriter = (from x in vm.GetWriterList() // writer tablosundaki yazarları listeliyor
                                                select new SelectListItem  //seçeceğimiz yazarları listeler 
                                                {
                                                    Text = x.WriterName + " " + x.WriterSurName,
                                                    Value = x.WriterID.ToString()
                                                }).ToList();
            ViewBag.vlw = valueWriter;

            ViewBag.vlc = valuecategory;
            return View();
        }

        [HttpPost]
        public ActionResult AddHeading(Heading p)
        {
            ValidationResult result = _Headingvalidator.Validate(p);

            if (result.IsValid)
            {

                p.HeadingStatus = true;
                p.HeadingDate = DateTime.Parse(DateTime.Now.ToLongDateString()); // otomatikmen parametre gönderme tarihini eklemiş olacak 
                hm.HeadingAdd(p);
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



        [HttpPost]
        public ActionResult EditHeading(Heading p)
        {
            hm.HeadingUpdate(p);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult EditHeading(int id)
        {
            List<SelectListItem> valuecategory = (from x in cm.GetCategoryList()
                                                  select new SelectListItem
                                                  {
                                                      Text = x.CategoryName,
                                                      Value = x.CategoryID.ToString()
                                                  }).ToList();
            ViewBag.vlc = valuecategory;
            var headingvalue = hm.GetHeadingById(id);
            return View(headingvalue);
        }
        public ActionResult DeleteHeading(int id)
        {
            var headingvalue = hm.GetHeadingById(id);
            if (headingvalue.HeadingID != 9)
            {
                headingvalue.HeadingStatus = false;
            }
            hm.HeadingDelete(headingvalue);
            return RedirectToAction("Index");
        }

        public ActionResult HeadingsByCategory(int id)
        {
            var headingresult = hm.GetHeadingsByCategoryId(id);
            return View(headingresult);
        }

        //başlıkları raporlama işlemi için yapıldı ve kullanılıyor
        public ActionResult headingreport()
        {
            var headingvalues = hm.GeHeadingList();
            return View(headingvalues);
        }

        public ActionResult delheading(string p)
        {
            var messagelist = hm.GeHeadingList().Where(x => x.HeadingStatus == false).ToList();
            return View(messagelist);

        }

        public ActionResult aktifheading(int id)
        {
            var headingvalue = hm.GetHeadingById(id);

            headingvalue.HeadingStatus = true;

            hm.HeadingDelete(headingvalue);
            return RedirectToAction("delheading");
        }

        public ActionResult HeadingsByWriter(int id)
        {
            var values = hm.GetListByWriter(id);
            return View(values);   
        }
    }
}