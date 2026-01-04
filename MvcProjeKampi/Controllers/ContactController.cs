using BusinesLayer.Concrete;
using BusinesLayer.ValidationRules;
using DataAccessLayer.Concrete;
using DataAccessLayer.EntitiyFramvork;
using EntitiyLayer.Concrete;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcProjeKampi.Controllers
{
    public class ContactController : Controller
    {
        MessageManager messageManager = new MessageManager(new EfMessageDal());
        ContactManager ctm = new ContactManager(new EfContactDal());
        ContactValidator cv = new ContactValidator();
        
        // GET: Contact
        public ActionResult Index()
        {
            string p = (string)Session["AdminUserName"];
            var filteredValues = ctm.GetContactList(p)
                                    .Where(x => x.ContactStatus == true && x.draftsstatus == true)
                                    .ToList();

            return View(filteredValues);


        }
        public ActionResult GetContactDetalis(int id)
        {
            var categoryvalues = ctm.GetById(id);
            return View(categoryvalues);
        }

        public ActionResult messageTrash()
        {
            
            var messagelist = ctm.GetListInbox().Where(x => x.ContactStatus == false).ToList();
            return View(messagelist);
        }
        public ActionResult delete(int id=0)
        {
            var values=ctm.GetById(id);
            values.ContactStatus = false;
            ctm.ContactServiceUpdate(values);
            return RedirectToAction("Index");
        }

        public ActionResult drafts (int id=0)
        {
            var values = ctm.GetById(id);
            values.draftsstatus = false;
            ctm.ContactServiceUpdate(values);
            return RedirectToAction("Index");
          
        }

        public ActionResult draftsexit(int id = 0)
        {
            var values = ctm.GetById(id);
            values.draftsstatus = true;
            ctm.ContactServiceUpdate(values);
            return RedirectToAction("Messagedrafts");

        }

        public ActionResult Messagedrafts()
        {
            var values = ctm.GetListInbox().Where(x => x.draftsstatus == false).ToList();
            return View(values);
        }
        public PartialViewResult partialresult()
        {
            string p = (string)Session["AdminUserName"];
            var messagevalues = messageManager.GetListSendbox(p).Where(x => x.MessageStatus == true && x.draftsstatus == true).ToList();
            var messagevalues2 = messageManager.GetListInbox(p).Where(x => x.MessageStatus == true && x.draftsstatus == true).ToList();
            var contactvalues = ctm.GetContactList(p).Where(x => x.ContactStatus == true &&x.draftsstatus==true).ToList();
            var a = contactvalues.Count();
            var d = messagevalues.Count();
            var b = messagevalues2.Count();
            ViewBag.v = a;
            ViewBag.c = b;
            ViewBag.f = d;
            return PartialView();
        }
    }
}