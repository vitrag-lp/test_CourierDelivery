using AutoMapper;
using Common.Exceptions;
using FluentValidation;
using MediatR;
using PackageService.Application.DTOs;
using PackageService.Domain.Enums;
using PackageService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Application.Commands
{
    public record UpdatePackageStatusCommand(Guid Id, PackageStatus NewStatus, string Reason) : IRequest<PackageDto>;

    public class UpdatePackageStatusCommandValidator : AbstractValidator<UpdatePackageStatusCommand>
    {
        public UpdatePackageStatusCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.NewStatus).IsInEnum();
            RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
        }
    }

    public class UpdatePackageStatusCommandHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<UpdatePackageStatusCommand, PackageDto>
    {
        public async Task<PackageDto> Handle(UpdatePackageStatusCommand cmd, CancellationToken ct)
        {
            var package = await uow.Packages.GetByIdAsync(cmd.Id, ct)
                ?? throw new PackageNotFoundException(cmd.Id);
            package.UpdateStatus(cmd.NewStatus, cmd.Reason);
            uow.Packages.Update(package);
            await uow.SaveChangesAsync(ct);
            return mapper.Map<PackageDto>(package);
        }
    }
}
