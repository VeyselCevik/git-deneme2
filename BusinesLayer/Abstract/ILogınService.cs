using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.Abstract
{
    public interface ILogınService
    {
        List<Admin> GetAdminList();
        void AdminServiceAdd(Admin adminserviceAdd);

        Admin GetBy(string Surname,string pasword);
    }
}
