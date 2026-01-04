using BusinesLayer.Concrete;
using BusinesLayer.ValidationRules;
using DataAccessLayer.EntitiyFramvork;
using EntitiyLayer.Concrete;
using FluentValidation.Results;
using System.Web.Mvc;

namespace MvcProjeKampi.Controllers
{
    public class AdminCategoryController : Controller
    {
        CategoryManager cm = new CategoryManager(new EfCategoryDal());

        [Authorize(Roles ="B")]
        public ActionResult Index()
        {
            var categoryvalues = cm.GetCategoryList();
            return View(categoryvalues);

        }


        [HttpGet]
        public ActionResult AddCategory()
        {
            return View();
        }
         

        [HttpPost]
        public ActionResult AddCategory(Category p)
        {
            CategoryValidatior categoryvalidator = new CategoryValidatior();
            ValidationResult result = categoryvalidator.Validate(p);
            if (result.IsValid)
            {
                cm.CategoryServiceAdd(p);
                return RedirectToAction("Index");
            }

            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(item.PropertyName, item.ErrorMessage);
                }
            }
            return View();
        }

        public ActionResult DelelteCategory(int id)
        {
            var categoryvalues = cm.GetById(id);
            cm.CategoryServicDelete(categoryvalues);
            return RedirectToAction("Index");
        }

        [HttpGet] // sayfa açıldığında oto çalış 
        public ActionResult EditCategory(int id)
        {
            var categoryvalues = cm.GetById(id);
            return View(categoryvalues);

        }
        [HttpPost]
        public ActionResult EditCategory(Category p)
        {
            cm.CategoryServiceUpdate(p);
                return RedirectToAction("Index");

        }

    }
}