using FluentValidation;

namespace Api.Features.Usuarios.Criar;

public sealed class CriarUsuarioValidator : AbstractValidator<CriarUsuarioCommand>
{
    public CriarUsuarioValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().WithMessage("Informe o nome.")
            .Length(3, 120).WithMessage("O nome deve ter entre 3 e 120 caracteres.");
        RuleFor(x => x.Email).NotEmpty().WithMessage("Informe o email.")
            .EmailAddress().WithMessage("Email inválido.")
            .MaximumLength(160).WithMessage("O email deve ter no máximo 160 caracteres.");
        RuleFor(x => x.Senha).NotEmpty().WithMessage("Informe a senha.")
            .MinimumLength(8).WithMessage("A senha deve ter pelo menos 8 caracteres.");
        RuleFor(x => x.Perfil).IsInEnum().WithMessage("Perfil inválido.");
    }
}
