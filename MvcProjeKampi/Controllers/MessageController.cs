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
    public class MessageController : Controller
    {
        MessageManager messageManager = new MessageManager(new EfMessageDal());
        MessageVlidator _MesageValidatiorr = new MessageVlidator();
        ContactManager ctm =new ContactManager(new EfContactDal());
        // GET: Message

        [Authorize]
        public ActionResult Inbox()
        {
            string p = (string)Session["AdminUserName"];
            var messagelist = messageManager.GetListInbox(p)
                .Where(x => x.MessageStatus == true &&
                x.draftsstatus == true).ToList();
            return View(messagelist);
        }
        public ActionResult Sendbox()
        {
            string p = (string)Session["AdminUserName"];
            var messagelist = messageManager.GetListSendbox(p)
                .Where(x => x.MessageStatus == true &&
                x.draftsstatus == true).ToList();
            return View(messagelist);
        }
        public PartialViewResult partialresult()
        {
            string p = (string)Session["AdminUserName"];
            var messagevalues = messageManager.GetListSendbox(p).Where(x => x.MessageStatus == true && x.draftsstatus==true).ToList();
            var messagevalues2 = messageManager.GetListInbox(p).Where(x => x.MessageStatus == true && x.draftsstatus==true).ToList();
            var contactvalues = ctm.GetContactList(p).Where(x => x.ContactStatus == true).ToList();
            var a = contactvalues.Count();
            var d = messagevalues.Count();
            var b= messagevalues2.Count();
            ViewBag.v = a;
            ViewBag.c = b;
            ViewBag.f = d;
            return PartialView();
           
        }
        [HttpGet]
        public ActionResult NewMessage()
        {
            return View();
        }
        [HttpPost]
        public ActionResult NewMessage(Message p)
        {
            ValidationResult result = _MesageValidatiorr.Validate(p);

            if (result.IsValid)
            {
                string sendbox = (string)Session["AdminUserName"];
                p.SenderMail = sendbox;
                p.MesageDate = DateTime.Parse(DateTime.Now.ToShortDateString());
                p.MessageStatus = true;
                p.draftsstatus= true;

                messageManager.MessageServiceAdd(p);
                return RedirectToAction("Sendbox");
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

        public ActionResult messageTrash()
        {
    
            var messagelist = messageManager.GetListMessage().Where(x => x.MessageStatus == false).ToList();
            return View(messagelist);
        }
        public ActionResult delete(int id = 0)
        {
            var values = messageManager.GetById(id);
            values.MessageStatus = false;
            messageManager.MessageServiceUpdate(values);
            return RedirectToAction("Sendbox");
        }
        public ActionResult deleteInbox(int id = 0)
        {
            var values = messageManager.GetById(id);
            values.MessageStatus = false;
            messageManager.MessageServiceUpdate(values);
            return RedirectToAction("Inbox");
        }

        public ActionResult drafts(int id = 0)
        {
            var values = messageManager.GetById(id);
            values.draftsstatus = false;
            messageManager.MessageServiceUpdate(values);
            return RedirectToAction("Inbox");

        }

        public ActionResult draftsexit(int id = 0)
        {
            var values = messageManager.GetById(id);
            values.draftsstatus = true;
            messageManager.MessageServiceUpdate(values);
            return RedirectToAction("Messagedrafts");

        }

        public ActionResult Messagedrafts()
        {
            var values = messageManager.GetListMessage().Where(x => x.draftsstatus == false).ToList();
            return View(values);
        }
        public ActionResult GetInboxMsageDetalis(int id)
        {
            var values = messageManager.GetById(id);
            return View(values);
        }
        public ActionResult GetSendboxMsageDetalis(int id)
        {
            var values = messageManager.GetById(id);
            return View(values);
        }

    }
}