using EntitiyLayer.Concrete;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.ValidationRules
{
    public class MessageVlidator:AbstractValidator<Message>
    {
        public MessageVlidator() 
        {
            RuleFor(x => x.ReceiverMail).NotEmpty().WithMessage("Alıcı Kısmnı Boş Geçemezsiniz");
            RuleFor(x => x.Subject).NotEmpty().WithMessage("Konuyu Bos Geçmezsiniz");
            RuleFor(x => x.MessageContent).NotEmpty().WithMessage("Mesajı Bos Geçmezsiniz");
            RuleFor(x => x.Subject).MinimumLength(3).WithMessage("Lütfen En Az 3 Krakter Girşi Yapınız");
            RuleFor(x => x.Subject).MaximumLength(100).WithMessage("Lütfen 100 Karakterden Fazla Değer Grişi Yapmayınız");
            RuleFor(x => x.ReceiverMail).EmailAddress().WithMessage("Lütfen Geçerli Bir Mail Adresi Girin");
        }

    }
}
