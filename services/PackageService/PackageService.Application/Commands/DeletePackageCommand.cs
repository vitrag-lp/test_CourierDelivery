using Common.Exceptions;
using FluentValidation;
using MediatR;
using PackageService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Application.Commands
{
    public record DeletePackageCommand(Guid Id) : IRequest;

    public class DeletePackageCommandValidator : AbstractValidator<DeletePackageCommand>
    {
        public DeletePackageCommandValidator() => RuleFor(x => x.Id).NotEmpty();
    }

    public class DeletePackageCommandHandler(IUnitOfWork uow) : IRequestHandler<DeletePackageCommand>
    {
        public async Task Handle(DeletePackageCommand cmd, CancellationToken ct)
        {
            var package = await uow.Packages.GetByIdAsync(cmd.Id, ct)
                ?? throw new PackageNotFoundException(cmd.Id);
            package.SoftDelete();
            uow.Packages.Remove(package);
            await uow.SaveChangesAsync(ct);
        }
    }
}
