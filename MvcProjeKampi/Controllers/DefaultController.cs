using BusinesLayer.Concrete;
using DataAccessLayer.EntitiyFramvork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcProjeKampi.Controllers
{
    [AllowAnonymous]
    public class DefaultController : Controller
    {
     
        // GET: Default
        HeadingManager hm = new HeadingManager(new EfHeadingDal());
        ContentManager cm =new ContentManager(new EfContentDal());
        public ActionResult headings() 
        {
            var headingvalues= hm.GeHeadingList().Where(x=>x.HeadingStatus==true).ToList();
            return View(headingvalues);
        }
       public PartialViewResult Index(int id=0)
        {
            var contentlist = cm.GetContentListBy(id);
            return PartialView(contentlist);
        }

        public ActionResult textdisplay(int id)
        {
            var textdisplay = cm.GetContentListBy(id);
            return View();

            //buraya ismi basıldığında o yazara ait tüm başlıkları listele 
        }
    }
}