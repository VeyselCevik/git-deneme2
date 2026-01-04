using EntitiyLayer.Concrete;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.ValidationRules
{
    public class HeadingValidatior : AbstractValidator<Heading>
    {
        public HeadingValidatior()
        {
            RuleFor(x => x.HeadingName).NotEmpty().WithMessage("Yazar  Adını Boş Geçemezsiniz");
            RuleFor(x => x.HeadingName).MinimumLength(2).WithMessage("En az iki karakter girmek zorunludur");
            RuleFor(x => x.HeadingName).MaximumLength(50).WithMessage("En fazla 50 karakter girebilirsiniz");
            RuleFor(x => x.CategoryID).NotEmpty().WithMessage("Hakında Kısmını Boş Geçemezsiniz");
            //.Must(x => x != null && x.ToLower().Contains("a")).WithMessage("Hakkında Kısmında a Harfi Bulundurmak Zorunludur.");
            RuleFor(x => x.WriterID).NotEmpty().WithMessage("Yazar Kısmını Boş Geçemezsiniz");


        }
    }
}

