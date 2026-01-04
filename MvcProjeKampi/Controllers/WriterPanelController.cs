using BusinesLayer.Concrete;
using DataAccessLayer.Concrete;
using DataAccessLayer.EntitiyFramvork;
using EntitiyLayer.Concrete;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace MvcProjeKampi.Controllers
{
    public class WriterPanelController : Controller
    {
        HeadingManager hm = new HeadingManager(new EfHeadingDal());
        CategoryManager cm = new CategoryManager(new EfCategoryDal());
        WriterMnager wm = new WriterMnager(new EfWriterDal());
        Context c = new Context();  

        // GET: WriterPanel
        public ActionResult WriterProfile(int id=0)
        {
            string p=(string)Session["WriterMail"];
            ViewBag.d = p;
            id = c.writers.Where(x => x.WriterMail == p).Select(y => y.WriterID).FirstOrDefault();        
            var writervalue=wm.GetWriterById(id);
            ViewBag.a = id;
            return View(writervalue);
        }

        public ActionResult MyHeading(string p)
        {       
            p = (string)Session["WriterMail"];
            var writeridinfo = c.writers.Where(x => x.WriterMail == p).Select(y => y.WriterID).FirstOrDefault();
            var values = hm.GetListByWriter(writeridinfo).Where(x=>x.HeadingStatus==true).ToList();
            return View(values);
        }
        [HttpGet]
        public ActionResult NewHeading()
        {
            List<SelectListItem> valuecategory = (from x in cm.GetCategoryList()
                                                  select new SelectListItem
                                                  {
                                                      Text = x.CategoryName,
                                                      Value = x.CategoryID.ToString()
                                                  }).ToList();
            ViewBag.vlc = valuecategory;
            var values = c.headings.Where(x => x.HeadingStatus == true);
            return View();
        }

        [HttpPost]
        public ActionResult NewHeading(Heading p)
        {
            string writermailinfo =(string)Session["WriterMail"];
            var writeridinfo= c.writers.Where(x => x.WriterMail==writermailinfo).Select(y => y.WriterID).FirstOrDefault();
            p.HeadingDate = DateTime.Parse(DateTime.Now.ToLongDateString()); // otomatikmen parametre gönderme tarihini eklemiş olacak 
            p.WriterID = writeridinfo;
            p.HeadingStatus = true;
            hm.HeadingAdd(p);
            return RedirectToAction("MyHeading");
        }


        [HttpPost]
        public ActionResult EditHeading(Heading p)
        {
            hm.HeadingUpdate(p);
            p.HeadingStatus=true;
            return RedirectToAction("MyHeading");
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
            headingvalue.HeadingStatus = false;
            hm.HeadingDelete(headingvalue);
            return RedirectToAction("MyHeading");
        }
        public ActionResult AllHeading(int p=1)
        {
            var headings = hm.GeHeadingList().ToPagedList(p, 4); // topagetlist(1,4) listeleme yapmak için kullanılır nuget paketleri indirdikten sonra listeler ve ilk sayfası 1 den başlar ve 4 er li şekilde listeler
            return View(headings);
        }

    }
}