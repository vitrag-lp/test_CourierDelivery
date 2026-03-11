using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Application.Commands
{
    public class CreatePackageCommandValidator : AbstractValidator<CreatePackageCommand>
    {
        public CreatePackageCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
            RuleFor(x => x.Weight).GreaterThan(0).LessThanOrEqualTo(1000);
            RuleFor(x => x.Distance).GreaterThan(0).LessThanOrEqualTo(20000);
            RuleFor(x => x.Length).GreaterThan(0).LessThanOrEqualTo(500);
            RuleFor(x => x.Width).GreaterThan(0).LessThanOrEqualTo(500);
            RuleFor(x => x.Height).GreaterThan(0).LessThanOrEqualTo(500);
            RuleFor(x => x.SenderName).NotEmpty().MaximumLength(200);
            RuleFor(x => x.SenderAddress).NotEmpty().MaximumLength(500);
            RuleFor(x => x.RecipientName).NotEmpty().MaximumLength(200);
            RuleFor(x => x.RecipientAddress).NotEmpty().MaximumLength(500);
            RuleFor(x => x.BaseDeliveryCost).GreaterThanOrEqualTo(0);
            RuleFor(x => x.OfferCode).MaximumLength(50).When(x => x.OfferCode != null);
            RuleFor(x => x.Notes).MaximumLength(1000).When(x => x.Notes != null);
        }
    }
}
