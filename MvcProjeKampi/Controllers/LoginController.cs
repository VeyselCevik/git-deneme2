using BusinesLayer.Concrete;
using BusinesLayer.ValidationRules;
using DataAccessLayer.EntitiyFramvork;
using EntitiyLayer.Concrete;
using FluentValidation.Results;
using System.Web.Mvc;
using System.Web.Security;

namespace MvcProjeKampi.Controllers
{
    [AllowAnonymous] // global.asx e yazdığın filtreleme ile buraya giriş yapabiliyorsun sadece burayı muaf tutuyor
    public class LoginController : Controller
    {
        // GET: Admin

        LoginManager lm = new LoginManager(new EFAdminDal());
        WriterMnager wm = new WriterMnager(new EfWriterDal());
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(Admin p)
        {
            LoginValidator validatör = new LoginValidator();
            ValidationResult result = validatör.Validate(p);

            if (result.IsValid)
            {
                var AdminUserInfo = lm.GetBy(p.AdminUserName, p.AdminPasword);

                if (AdminUserInfo != null)
                {
                    FormsAuthentication.SetAuthCookie(AdminUserInfo.AdminUserName, false);
                    Session["AdminUserName"] = AdminUserInfo.AdminUserName;

                    return RedirectToAction("Index", "AdminCategory");
                }
                else
                {
                    ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
                }
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(item.PropertyName, item.ErrorMessage);
                }
            }

            // Hatalı girişte HomePage view'ını çağırır ve model hatalarını iletir
            return View("");
        }


        [HttpGet]
        public ActionResult writerLogin()
        {
            return View();
        }

        [HttpPost]
        public ActionResult writerLogin(Writer p)
        {

            WriterLoginValidatör validatör = new WriterLoginValidatör();
            ValidationResult result = validatör.Validate(p);


            if (result.IsValid)
            {
                var WriterUserİnfo = wm.GetBywriter(p.WriterMail, p.WriterPasword);

                if (WriterUserİnfo != null)
                {
                    FormsAuthentication.SetAuthCookie(WriterUserİnfo.WriterMail, false); // categorye kısıtlama verdiğimiz için burayabu kodu yazmamız lazım 
                    // adminuserinfo ile girildikten sonra category izinsiz giriş hatasını vermemsi için bu hatanın öüne geçiyoruz  kalıcı kuki oluşsunmu false 
                    Session["WriterMail"] = WriterUserİnfo.WriterMail;


                    return RedirectToAction("MyContent", "WriterPanelContent");
                }
                else
                {
                    ModelState.AddModelError("",  "Kullanıcı adı veya şifre hatalı.");
                }
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(item.PropertyName, item.ErrorMessage);
                }
            }
            return View("");
        }
        public ActionResult LogOut()
        {
            FormsAuthentication.SignOut();
            Session.Abandon();
            return RedirectToAction("headings", "Default");
        }


    }
}