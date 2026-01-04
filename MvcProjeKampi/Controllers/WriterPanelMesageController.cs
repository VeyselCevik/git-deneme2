using BusinesLayer.Concrete;
using BusinesLayer.ValidationRules;
using DataAccessLayer.Concrete;
using DataAccessLayer.EntitiyFramvork;
using EntitiyLayer.Concrete;
using FluentValidation.Results;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcProjeKampi.Controllers
{
    public class WriterPanelMesageController : Controller
    {
       
        MessageManager messageManager = new MessageManager(new EfMessageDal());
       
        MessageVlidator _MesageValidatiorr = new MessageVlidator();



        public ActionResult Inbox()
        {
            string p = (string)Session["WriterMail"];
            var messagelist = messageManager.GetListInbox(p).Where(x => x.MessageStatus == true).ToList();
            return View(messagelist);
        }
        public ActionResult Seendbox()
        {
            string p = (string)Session["WriterMail"];
            var messagelist = messageManager.GetListSendbox(p).Where(x => x.MessageStatus == true).ToList();
            return View(messagelist);
        }
        public PartialViewResult MessageListMenu()
        {
            return PartialView();
        }
        public ActionResult NewMessage(Message p)
        {
            ValidationResult result = _MesageValidatiorr.Validate(p);

            if (result.IsValid)
            {
                string sendbox = (string)Session["WriterMail"];
                p.SenderMail = sendbox;
                p.MesageDate = DateTime.Parse(DateTime.Now.ToShortDateString());
                p.MessageStatus = true;
                messageManager.MessageServiceAdd(p);
                return RedirectToAction("Seendbox");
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
        public ActionResult MessageDeleteIndex()
        {
            string p = (string)Session["WriterMail"];
            var messagelist = messageManager.GetListInbox(p).Where(x => x.MessageStatus == false).ToList();
            return View(messagelist);
        }

        public ActionResult messagdeleteInbox(int id = 0)
        {
            var values = messageManager.GetById(id);
            values.MessageStatus = false;
            messageManager.MessageServiceUpdate(values);
            return RedirectToAction("Inbox");
        }

        public ActionResult messagdeleteSeendbox(int id = 0)
        {
            var values = messageManager.GetById(id);
            values.MessageStatus = false;
            messageManager.MessageServiceUpdate(values);
            return RedirectToAction("Seendbox");
        }

    }
}