using Eag.BurgerHub.DtoLayer;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eag.BurgerHub.BusinessLayer.ValidationRules.BookingValidations
{
    public class CreateBookingValidation: AbstractValidator<CreateBookingDto>
    {
        public CreateBookingValidation()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Ad Soyad Giriniz");
            RuleFor(x => x.Mail).NotEmpty().WithMessage("Mail Adresi Giriniz");
            RuleFor(x => x.Phone).NotEmpty().WithMessage("Telefon Numarası Giriniz");
            RuleFor(x => x.Date).NotEmpty().WithMessage("Tarih Giriniz");
            RuleFor(x => x.PersonCount).NotEmpty().WithMessage("Kişi Sayısı Giriniz");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama Giriniz");

            RuleFor(x => x.Name).MinimumLength(5).WithMessage("İsim en az 3 karakterden oluşmalıdır").MaximumLength(30).WithMessage("İsim en fazla 30 karakterden oluşmalıdır");
            RuleFor(x => x.Mail).EmailAddress().WithMessage("Lütfen geçerli bir e-mail adresi giriniz");
        }
    }
}
