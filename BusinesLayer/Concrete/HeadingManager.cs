using BusinesLayer.Abstract;
using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete;
using EntitiyLayer.Concrete;
using System.Collections.Generic;

namespace BusinesLayer.Concrete
{
    public class HeadingManager : IHeadingService
    {
        IHeadingDal _headingDal;
        Context c = new Context();
        public HeadingManager(IHeadingDal headingDal)
        {
            _headingDal = headingDal;
        }

        public Heading GetHeadingById(int id)
        {
            return _headingDal.Get(x => x.HeadingID == id);
        }

        public List<Heading> GeHeadingList()
        {
            return _headingDal.list();
        }

        public void HeadingAdd(Heading HeadingServiceAdd)
        {
            _headingDal.Insert(HeadingServiceAdd);
        }

        public void HeadingDelete(Heading HeadingServiceDelete)
        {

            _headingDal.Update(HeadingServiceDelete);

        }

        public void HeadingUpdate(Heading HeadingServiceUpdate)
        {
            _headingDal.Update(HeadingServiceUpdate);
        }

        public List<Heading> GetHeadingsByCategoryId(int id)
        {
            return _headingDal.list(x => x.CategoryID == id);
        }

        public List<Heading> GetListByWriter(int id)
        {
            return _headingDal.list(x => x.WriterID == id);
        }

        public List<Heading> Searchheadings(string p)
        {
            
            return _headingDal.list(x => x.HeadingName.Contains(p));
        }

        public List<Heading> GetListheadingdelete(string p)
        {
            return _headingDal.list(x => x.HeadingName == p);
        }

      
    }
}
