using BusinesLayer.Abstract;
using DataAccessLayer.Abstract;
using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.Concrete
{
    public class ContentManager : IContentService
    {
        ıContentDal _Contentdal;

        public ContentManager(ıContentDal contentdal)
        {
            _Contentdal= contentdal;
        }
        public void ContentServicDelete(Content categoryserviceDelete)
        {
            throw new NotImplementedException();
        }

        public void ContentServiceAdd(Content ContentserviceAdd)
        {
            _Contentdal.Insert(ContentserviceAdd);
        }

        public void ContentServiceUpdate(Content ContentserviceUpdate)
        {
            throw new NotImplementedException();
        }

        public List<Content> GetContentListBy(int id)
        {
            return _Contentdal.list(x => x.HeadingID == id);
        }

        public Content GetById(int id)
        {
            throw new NotImplementedException();
        }

        public List<Content> GetContentList()
        {
            return _Contentdal.list();
            /*return _Contentdal.list(x=>x.ContentValue.Contains(p))*/; //contains listeleme işleminden sonra p parametresini arar
        }

        public List<Content>    GetContentListWriter(int id)
        {
            return _Contentdal.list(x => x.WriterID == id);
        }

        public List<Content> SearchContents(string p)
        {
            return _Contentdal.list(x => x.ContentValue.Contains(p));
        }
    }
}
