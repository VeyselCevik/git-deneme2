using BusinesLayer.Abstract;
using DataAccessLayer.Abstract;
using DataAccessLayer.EntitiyFramvork;
using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.Concrete
{
    public class ContactManager : IContactService
    {
        IContactDal _contactdal;

        public ContactManager(IContactDal contactdal)
        {
            _contactdal = contactdal;
        }
        public void ContactHomeAdd(Contact ContactHomeAdd)
        {
            _contactdal.Insert(ContactHomeAdd);
        }
       

        public void ContactServicDelete(Contact ContactserviceDelete)
        {
            _contactdal.Delete(ContactserviceDelete);
        }

        public void ContactServiceAdd(Contact ContactserviceAdd)
        {
            _contactdal.Insert(ContactserviceAdd);
        }

        public void ContactServiceUpdate(Contact ContactserviceUpdate)
        {
            _contactdal.Update(ContactserviceUpdate);
        }

        public Contact GetById(int id)
        {
            return _contactdal.Get(x => x.ContacID == id);
        }

        public List<Contact> GetContactList(string p)
        {
            return _contactdal.list(x=>x.ReceverMail==p);
        }

        public List<Contact> GetListInbox()
        {
            return _contactdal.list();
        }

        public List<Contact> SearchContact(string p)
        {
            return _contactdal.list(x=>x.UserName==p);
        }
    }
}
