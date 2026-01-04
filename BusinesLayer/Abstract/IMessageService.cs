using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.Abstract
{
    public interface IMessageService
    {
        List<Message> GetListInbox(string p);
        List<Message> GetListSendbox(string p);
        void MessageServiceAdd(Message MessageserviceAdd);

        Message GetById(int id);
        void MessageServicDelete(Message MessageserviceDelete);
        void MessageServiceUpdate(Message MessageserviceUpdate);
        List<Message> GetListMessage();



    }
}
