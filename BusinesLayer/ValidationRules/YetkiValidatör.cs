using EntitiyLayer.Concrete;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.ValidationRules
{
    public class YetkiValidatör : AbstractValidator<Admin>
    {
        public YetkiValidatör()
        {
            RuleFor(x => x.AdminUserName).NotEmpty().WithMessage("Boş Geçemezsiniz");
            RuleFor(x => x.AdminPasword).NotEmpty().WithMessage("Şifre Alanı Boş Geçilemez.");
            RuleFor(x=>x.AdminRole).NotEmpty().WithMessage("Admin Rol Alanını Boş Geçemezsiniz.");

        }
    }
}
