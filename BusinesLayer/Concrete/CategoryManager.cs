using BusinesLayer.Abstract;
using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete.Repositories;
using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.Concrete
{
    public class CategoryManager : ICategoryService
    {
        ICategoryDal _categorydal; // ıcategory türünde bir fiil ürettik 

        public CategoryManager(ICategoryDal categorydal)
        {
            _categorydal = categorydal;
        }

        public void CategoryServicDelete(Category categoryserviceDelete)
        {
            _categorydal.Delete(categoryserviceDelete);
        }

        public void CategoryServiceAdd(Category categoryserviceAdd)
        {
            _categorydal.Insert(categoryserviceAdd);
        }

        public void CategoryServiceUpdate(Category categoryserviceUpdate)
        {
           _categorydal.Update(categoryserviceUpdate); 
        }

        public Category GetById(int id)
        {
            return _categorydal.Get(x => x.CategoryID == id);
        }

        public List<Category> GetCategoryList()
        {
            return _categorydal.list();
        }
    }
}
