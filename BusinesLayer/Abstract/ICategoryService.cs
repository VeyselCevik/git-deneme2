using EntitiyLayer.Concrete;
using System.Collections.Generic;

namespace BusinesLayer.Abstract
{
    public interface ICategoryService
    {
        List<Category> GetCategoryList();
        void CategoryServiceAdd(Category categoryserviceAdd);
        
        Category GetById(int id);
        void CategoryServicDelete(Category categoryserviceDelete);
        void CategoryServiceUpdate(Category categoryserviceUpdate);
    }
}
