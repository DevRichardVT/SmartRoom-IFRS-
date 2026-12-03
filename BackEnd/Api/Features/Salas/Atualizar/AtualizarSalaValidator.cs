using FluentValidation;

namespace Api.Features.Salas.Atualizar;

public sealed class AtualizarSalaValidator : AbstractValidator<AtualizarSalaCommand>
{
    public AtualizarSalaValidator()
    {
        RuleFor(x => x.BlocoId).GreaterThan(0).WithMessage("Informe o bloco.");
        RuleFor(x => x.Nome).NotEmpty().WithMessage("Informe o nome.")
            .MaximumLength(50).WithMessage("O nome deve ter no máximo 50 caracteres.");
        RuleFor(x => x.Tipo).IsInEnum().WithMessage("Tipo de sala inválido.");
        RuleFor(x => x.Capacidade).InclusiveBetween(1, 500).WithMessage("A capacidade deve ser entre 1 e 500.");
    }
}
