using BusinesLayer.Abstract;
using DataAccessLayer.Abstract;
using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.Concrete
{
    public class AboutManager:IAboutService
    {
        IAboutDal _aboutdal;

        public AboutManager(IAboutDal aboutdal)
        {
            _aboutdal = aboutdal;
        }

        public void AboutServicDelete(About AboutserviceDelete)
        {
            _aboutdal.Delete(AboutserviceDelete);
        }

        public void AboutServiceAdd(About AboutserviceAdd)
        {
            _aboutdal.Insert(AboutserviceAdd);
        }

        public void AboutServiceUpdate(About AboutserviceUpdate)
        {
            _aboutdal.Update(AboutserviceUpdate);
        }

        public List<About> GetAboutList()
        {
           return _aboutdal.list();
        }

        public About GetById(int id)
        {
            return _aboutdal.Get(x => x.AboutID == id);
        }
    }
}
