using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.Abstract
{
    public interface IContentService
    {
        List<Content> SearchContents(string p);

        List<Content> GetContentList();
        List<Content> GetContentListWriter(int id);
        List<Content> GetContentListBy(int id);
        void ContentServiceAdd(Content ContentserviceAdd);

        Content GetById(int id);
        void ContentServicDelete(Content categoryserviceDelete);
        void ContentServiceUpdate(Content ContentserviceUpdate);
    }
}
