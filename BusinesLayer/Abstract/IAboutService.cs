using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.Abstract
{
    public interface IAboutService
    {

        List<About> GetAboutList();
        void AboutServiceAdd(About AboutserviceAdd);

        About GetById(int id);
        void AboutServicDelete(About AboutserviceDelete);
        void AboutServiceUpdate(About AboutserviceUpdate);
    }
}
