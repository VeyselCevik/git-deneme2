using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.Abstract
{
    public interface IContactService
    {
        List<Contact> GetContactList(string p);
        List<Contact> GetListInbox();
        void ContactServiceAdd(Contact ContactserviceAdd);
        void ContactHomeAdd(Contact ContactHomeAdd);
        Contact GetById(int id);
        void ContactServicDelete(Contact ContactserviceDelete);
        void ContactServiceUpdate(Contact ContactserviceUpdate);

        List<Contact> SearchContact (string p);
    }
}
