using FluentValidation;
using JamiyatiSaaS.Application.DTOs;

namespace JamiyatiSaaS.Application.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MaximumLength(128);
    }
}

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(128);
        RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.TenantName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TenantSlug).NotEmpty().MaximumLength(100)
            .Matches("^[a-z0-9-]+$").WithMessage("Slug must contain only lowercase letters, numbers, and hyphens");
    }
}

public class CreateAssociationValidator : AbstractValidator<CreateAssociationDto>
{
    public CreateAssociationValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrEmpty(x.Email));
        RuleFor(x => x.PhoneNumber).MaximumLength(20);
        RuleFor(x => x.City).MaximumLength(100);
    }
}

public class CreateDonationValidator : AbstractValidator<CreateDonationDto>
{
    public CreateDonationValidator()
    {
        RuleFor(x => x.AssociationId).GreaterThan(0);
        RuleFor(x => x.DonorId).GreaterThan(0);
        RuleFor(x => x.Category).NotEmpty().Must(x => x == "Cash" || x == "InKind")
            .WithMessage("Category must be 'Cash' or 'InKind'");
        RuleFor(x => x.Amount).GreaterThan(0).When(x => x.Category == "Cash");
        RuleFor(x => x.Description).MaximumLength(1000);
    }
}

public class ChangePasswordValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty();
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8).MaximumLength(128);
        RuleFor(x => x.ConfirmNewPassword).Equal(x => x.NewPassword).WithMessage("Passwords do not match");
    }
}
