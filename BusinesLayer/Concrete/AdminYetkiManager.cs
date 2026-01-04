using BusinesLayer.Abstract;
using DataAccessLayer.Abstract;
using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.Concrete
{
    public class AdminYetkiManager : adminyetki
    {
        IAdminYetkiDal _adminyetki;

        public AdminYetkiManager(IAdminYetkiDal adminyetki)
        {
            _adminyetki = adminyetki;
        }

        public void AdminServicDelete(Admin AdminserviceDelete)
        {
            _adminyetki.Delete(AdminserviceDelete);
        }

        public void AdminServiceAdd(Admin AdminserviceAdd)
        {
             _adminyetki.Insert(AdminserviceAdd);
        }

        public void AdminServiceUpdate(Admin AdminserviceUpdate)
        {
            _adminyetki.Update(AdminserviceUpdate);
        }

        public Admin GetById(int id)
        {
            return _adminyetki.Get(x=>x.AdminID==id);
        }

        public List<Admin> GetAdminList()
        {
            return _adminyetki.list();
        }
    }
}
