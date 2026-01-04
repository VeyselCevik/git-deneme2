using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.Abstract
{
    public  interface IHeadingService
    {
        List<Heading> GetListByWriter(int id);
        List<Heading> GetHeadingsByCategoryId(int id);
        
        List<Heading> GeHeadingList();
        void HeadingAdd(Heading HeadingServiceAdd);
        void HeadingDelete(Heading HeadingServiceDelete);
        void HeadingUpdate(Heading HeadingServiceUpdate);
        Heading GetHeadingById(int id);
        List<Heading> Searchheadings(string p);
        List<Heading> GetListheadingdelete(string p);


    }
}
