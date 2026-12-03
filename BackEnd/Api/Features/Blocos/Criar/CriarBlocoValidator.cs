using FluentValidation;

namespace Api.Features.Blocos.Criar;

public sealed class CriarBlocoValidator : AbstractValidator<CriarBlocoCommand>
{
    public CriarBlocoValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().WithMessage("Informe o nome.")
            .MaximumLength(50).WithMessage("O nome deve ter no máximo 50 caracteres.");
    }
}
