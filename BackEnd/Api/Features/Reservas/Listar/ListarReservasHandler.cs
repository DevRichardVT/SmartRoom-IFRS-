using Api.Common;
using Api.Features.Abstractions;
using Api.Features.Reservas.Response;
using Api.Infrastructure.Repositories;
using CSharpFunctionalExtensions;

namespace Api.Features.Reservas.Listar;

public sealed class ListarReservasHandler(IReservaRepository reservaRepository)
{
    public async Task<Result<IReadOnlyList<ReservaResponse>, Error>> Handle(int? salaId, DateOnly? de, DateOnly? ate, CancellationToken cancellationToken)
    {
        var inicio = de ?? Horario.HojeBrasil();
        var fim = ate ?? inicio.AddDays(7);
        if (fim < inicio) return Error.Validation("A data final deve ser depois da inicial.");
        if (fim.DayNumber - inicio.DayNumber > 31) return Error.Validation("Período máximo de consulta é 31 dias.");

        // Os dois dias são inclusivos: vai até 00:00 (Brasília) do dia seguinte a "ate".
        return Result.Success<IReadOnlyList<ReservaResponse>, Error>(await reservaRepository.ListarAsync(
            salaId, Horario.InicioDoDiaUtc(inicio), Horario.InicioDoDiaUtc(fim.AddDays(1)), cancellationToken));
    }
}