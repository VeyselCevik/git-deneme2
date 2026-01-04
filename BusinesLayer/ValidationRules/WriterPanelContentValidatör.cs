using EntitiyLayer.Concrete;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.ValidationRules
{
    public class WriterPanelContentValidatör : AbstractValidator<Content>
    {
        public WriterPanelContentValidatör()
        {
            RuleFor(x => x.ContentValue).NotEmpty().WithMessage("Bu alan boş bırakılamaz");
            RuleFor(x => x.ContentValue).MaximumLength(1000).WithMessage("Lütfen 1000 Karakterden Fazla Değer Girşi Yapmayınız ");
          
        }
    }
}
