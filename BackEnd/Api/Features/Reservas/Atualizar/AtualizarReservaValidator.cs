using Api.Features.Reservas.Validations;
using FluentValidation;

namespace Api.Features.Reservas.Atualizar;

public sealed class AtualizarReservaValidator : AbstractValidator<AtualizarReservaCommand>
{
    public AtualizarReservaValidator()
    {
        RuleFor(x => x.SalaId).GreaterThan(0).WithMessage("Informe a sala.");
        RuleFor(x => x.Finalidade).NotEmpty().WithMessage("Informe a finalidade.")
            .Length(3, 200).WithMessage("A finalidade deve ter entre 3 e 200 caracteres.");
        Include(new HorarioReservaValidator());
    }
}
