using Api.Common;
using Api.Features.Abstractions;
using CSharpFunctionalExtensions;
using FluentValidation;
using MediatR;
using Npgsql;

namespace Api.Features.Blocos.Atualizar;

public sealed class AtualizarBlocoHandler(IValidator<AtualizarBlocoCommand> validator, IBlocoRepository blocoRepository) : IRequestHandler<AtualizarBlocoCommand, Result>
{
    public async Task<Result> Handle(AtualizarBlocoCommand request, CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(request, cancellationToken);
        if (!validacao.IsValid)
            return Result.Failure(validacao.ToError().ToString());

        try
        {
            var atualizarAsyncResult = await blocoRepository.AtualizarAsync(request.Id, request.Nome.Trim(), cancellationToken);
            if (atualizarAsyncResult != true)
                return Result.Failure("Bloco não encontrado.");

            return Result.Success();
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Result.Failure("Já existe um bloco com esse nome.");
        }
    }
}