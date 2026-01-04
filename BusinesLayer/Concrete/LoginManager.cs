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
    public class LoginManager : ILogınService
    {
        IAdmindal _admindal;

        public LoginManager(IAdmindal admindal)
        {
            _admindal = admindal;
        }

        public void AdminServiceAdd(Admin adminserviceAdd)
        {
            throw new NotImplementedException();
        }

        public List<Admin> GetAdminList()
        {
            throw new NotImplementedException();
        }

        public Admin GetBy(string Surname, string pasword)
        {
            return _admindal.Get(x=>x.AdminUserName==Surname && x.AdminPasword ==pasword);
        }
    }
}
