using Api.Common;
using FluentValidation;

namespace Api.Features.Reservas.Validations;

public interface IHorarioReserva
{
    DateTimeOffset Inicio { get; }
    DateTimeOffset Fim { get; }
}

public sealed class HorarioReservaValidator : AbstractValidator<IHorarioReserva>
{
    public HorarioReservaValidator()
    {
        RuleFor(x => x.Inicio).GreaterThan(_ => DateTimeOffset.UtcNow).WithMessage("A reserva deve começar no futuro.");
        RuleFor(x => x.Fim).GreaterThan(x => x.Inicio).WithMessage("O fim deve ser depois do início.");
        RuleFor(x => x).Must(x => x.Fim - x.Inicio <= TimeSpan.FromHours(12))
            .OverridePropertyName("Fim").WithMessage("A reserva pode durar no máximo 12 horas.");
        RuleFor(x => x).Must(x => Horario.DataBrasil(x.Inicio) == Horario.DataBrasil(x.Fim))
            .OverridePropertyName("Fim").WithMessage("A reserva deve começar e terminar no mesmo dia.");
    }
}
