using EntitiyLayer.Concrete;
using FluentValidation;

namespace BusinesLayer.ValidationRules
{
    public class LoginValidator : AbstractValidator<Admin>
    {
        public LoginValidator()
        {
            RuleFor(x => x.AdminUserName).NotEmpty().WithMessage("Kullanıcı Adı Hatalı veya Eksik");
            RuleFor(x => x.AdminPasword).NotEmpty().WithMessage("Şifre Hatalı veya Eksik");
        }
    }

}
