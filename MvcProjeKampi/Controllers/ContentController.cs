using BusinesLayer.Concrete;
using DataAccessLayer.Concrete;
using DataAccessLayer.EntitiyFramvork;
using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.Mvc;

namespace MvcProjeKampi.Controllers
{
    public class ContentController : Controller
    {
        // GET: Content
        ContentManager cm = new ContentManager(new EfContentDal());

        public ActionResult Index()
        {
            var value = cm.GetContentList();
            return View(value);
            //bu wiew kullanılmıyor
        }

        public ActionResult GetAllContent(string p)
        {
            var values = string.IsNullOrEmpty(p)
        ? cm.GetContentList().Where(x => x.Heading.HeadingStatus == true).ToList()
        : cm.SearchContents(p);
            return View(values);
        }

        public ActionResult ContentByHeading(int id)
        {

            var contentvalues = cm.GetContentListBy(id);
            return View(contentvalues);
        }
        
        public ActionResult ContentWriterId(int id)
        {
            var values=cm.GetContentListWriter(id);
            return View(values);
        }
    }
}