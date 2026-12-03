using FluentValidation;

namespace Api.Features.Usuarios.Atualizar;

public sealed class AtualizarUsuarioValidator : AbstractValidator<AtualizarUsuarioCommand>
{
    public AtualizarUsuarioValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().WithMessage("Informe o nome.")
            .Length(3, 120).WithMessage("O nome deve ter entre 3 e 120 caracteres.");
        RuleFor(x => x.Email).NotEmpty().WithMessage("Informe o email.")
            .EmailAddress().WithMessage("Email inválido.")
            .MaximumLength(160).WithMessage("O email deve ter no máximo 160 caracteres.");
        RuleFor(x => x.Perfil).IsInEnum().WithMessage("Perfil inválido.");
        RuleFor(x => x.NovaSenha).MinimumLength(8).WithMessage("A senha deve ter pelo menos 8 caracteres.")
            .When(x => !string.IsNullOrEmpty(x.NovaSenha));
    }
}
