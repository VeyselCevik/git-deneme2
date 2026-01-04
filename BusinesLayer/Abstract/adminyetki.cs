using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.Abstract
{
    public interface adminyetki
    {
        List<Admin> GetAdminList();
        void AdminServiceAdd(Admin AdminserviceAdd);

        Admin GetById(int id);
        void AdminServicDelete(Admin AdminserviceDelete);
        void AdminServiceUpdate(Admin AdminserviceUpdate);
    }
}
