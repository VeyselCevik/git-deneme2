using EntitiyLayer.Concrete;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.ValidationRules
{
    public class WriterLoginValidatör: AbstractValidator<Writer>
    {
        public WriterLoginValidatör()
        {
            RuleFor(x => x.WriterMail).NotEmpty().WithMessage("Kullanıcı Adı Hatalı veya Eksik");
            RuleFor(x => x.WriterPasword).NotEmpty().WithMessage("Şifre Hatalı veya Eksik");
        }
    }
}
