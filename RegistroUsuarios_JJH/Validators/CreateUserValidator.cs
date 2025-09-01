using FluentValidation;
using RegistroUsuarios_JJH.App.Dto;

namespace RegistroUsuarios_JJH.Validators;

public class CreateUserValidator : AbstractValidator<CreateUserDto>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre es requerido").MaximumLength(20).
            WithMessage("El nombre no puede exceder 20 caracteres");
        
        RuleFor(x => x.Email).NotEmpty().WithMessage("El email es requerido").Matches(@"^[^@\s]+@[^@\s]+\.(es|com)$")
            .WithMessage("El email debe tener el siguiente formato example@example.com o .es");
    }
}