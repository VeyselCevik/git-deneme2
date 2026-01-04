using EntitiyLayer.Concrete;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.ValidationRules
{
    public class WriterValidatior: AbstractValidator<Writer>
    {
        public WriterValidatior()
        {
            RuleFor(x => x.WriterName).NotEmpty().WithMessage("Yazar  Adını Boş Geçemezsiniz");
            RuleFor(x => x.WriterSurName).NotEmpty().WithMessage("Yazar Soyadını Boş Geçemezsiniz");
            RuleFor(x => x.WriteAbout).NotEmpty().WithMessage("Hakında Kısmını Boş Geçemezsiniz");
                //.Must(x => x != null && x.ToLower().Contains("a")).WithMessage("Hakkında Kısmında a Harfi Bulundurmak Zorunludur.");
            RuleFor(x => x.WriterName).MinimumLength(2).WithMessage("Lütfen En Az 3 Karakter Giriniz");
            RuleFor(x => x.WriterName).MaximumLength(50).WithMessage("lütfen En Fazla 50 Karakter Giriniz");
            RuleFor(x => x.WriterTitle).NotEmpty().WithMessage("Ünvan Kısmını Boş Geçemezsiniz");
        }
    }
}
