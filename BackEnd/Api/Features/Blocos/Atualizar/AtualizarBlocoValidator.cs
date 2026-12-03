using FluentValidation;

namespace Api.Features.Blocos.Atualizar;

public sealed class AtualizarBlocoValidator : AbstractValidator<AtualizarBlocoCommand>
{
    public AtualizarBlocoValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().WithMessage("Informe o nome.")
            .MaximumLength(50).WithMessage("O nome deve ter no máximo 50 caracteres.");
    }
}
