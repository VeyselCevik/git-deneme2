using BusinesLayer.Abstract;
using DataAccessLayer.Abstract;
using DataAccessLayer.EntitiyFramvork;
using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.Concrete
{
    public class MessageManager : IMessageService
    {
        IMessageDal _messagedal;
     
        public MessageManager(IMessageDal messagedal)
        {
            _messagedal = messagedal;
        }

        public Message GetById(int id)
        {
            return _messagedal.Get(x => x.MessageID == id);
        }



        public List<Message> GetListSendbox(string p)
        {
            return _messagedal.list(x => x.SenderMail == p);

        }

        public List<Message> GetListInbox(string p)
        {
            return _messagedal.list(x => x.ReceiverMail == p);
        }

        public void MessageServicDelete(Message MessageserviceDelete)
        {
            throw new NotImplementedException();
        }

        public void MessageServiceAdd(Message MessageserviceAdd)
        {
            _messagedal.Insert(MessageserviceAdd);
        }

        public void MessageServiceUpdate(Message MessageserviceUpdate)
        {
            _messagedal.Update(MessageserviceUpdate);
        }

        public List<Message> GetListMessage()
        {
            
            return _messagedal.list(x=>x.SenderMail== "admin2@gmail.com" || x.ReceiverMail== "admin2@gmail.com");
            
        }
        public List<Message>GetDeleteList(string p)
        {
            return _messagedal.list(x => x.SenderMail == p);
        }
    }
}
