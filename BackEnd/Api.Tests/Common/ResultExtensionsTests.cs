using Api.Common;
using CSharpFunctionalExtensions;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;

namespace Api.Tests.Common;

public class ResultExtensionsTests
{
    [Fact]
    public void Ok_com_valor_retorna_200_com_message_e_data()
    {
        var r = Result.Success<int, Error>(5).ToActionResult("Sala criada.");

        var obj = Assert.IsAssignableFrom<ObjectResult>(r);
        Assert.Equal(200, obj.StatusCode);
        var body = Assert.IsType<ApiResponse<int>>(obj.Value);
        Assert.Equal("Sala criada.", body.Message);
        Assert.Equal(5, body.Data);
    }

    [Fact]
    public void Erro_conflict_retorna_409_problemdetails()
    {
        var r = Result.Failure<int, Error>(Error.Conflict("Sala já reservada nesse horário.")).ToActionResult("x");

        var obj = Assert.IsAssignableFrom<ObjectResult>(r);
        Assert.Equal(409, obj.StatusCode);
        Assert.Equal("Sala já reservada nesse horário.", Assert.IsType<ProblemDetails>(obj.Value).Title);
    }

    [Fact]
    public void Erro_validation_inclui_errors()
    {
        var v = new ValidationResult([new ValidationFailure("Nome", "Nome obrigatório.")]);
        var r = Result.Failure<int, Error>(v.ToError()).ToActionResult("x");

        var obj = Assert.IsAssignableFrom<ObjectResult>(r);
        Assert.Equal(400, obj.StatusCode);
        var errors = Assert.IsAssignableFrom<IReadOnlyDictionary<string, string[]>>(
            Assert.IsType<ProblemDetails>(obj.Value).Extensions["errors"]);
        Assert.Contains("nome", errors.Keys);
    }

    [Fact]
    public void Created_retorna_201_com_location()
    {
        var r = Result.Success<int, Error>(7).ToCreatedResult(id => $"/api/salas/{id}", "Sala criada.");

        var c = Assert.IsType<CreatedResult>(r);
        Assert.Equal(201, c.StatusCode);
        Assert.Equal("/api/salas/7", c.Location);
    }

    [Fact]
    public void UnitResult_sucesso_retorna_200_com_message()
    {
        var r = UnitResult.Success<Error>().ToActionResult("Feito.");

        var obj = Assert.IsAssignableFrom<ObjectResult>(r);
        Assert.Equal(200, obj.StatusCode);
        Assert.Equal("Feito.", Assert.IsType<ApiResponse>(obj.Value).Message);
    }
}
