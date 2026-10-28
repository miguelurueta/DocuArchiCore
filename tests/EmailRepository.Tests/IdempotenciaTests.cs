using MiApp.DTOs.DTOs.Errors;
using MiApp.Models.Models.Email;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Email;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

public sealed class IdempotenciaTests
{
    private readonly Mock<IDapperCrudEngine> engine = new(MockBehavior.Strict);
    private RepositorioCorreo Repository => new(engine.Object, NullLogger<RepositorioCorreo>.Instance);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t ")]
    [InlineData("long")]
    public async Task InvalidKeysNeverReachEngine(string? key)
    {
        if (key == "long") key = new string('x', 181);
        var expected = key?.Length == 181 ? "EMAIL_IDEMPOTENCY_KEY_TOO_LONG" : "EMAIL_IDEMPOTENCY_KEY_REQUIRED";
        var exists = await Repository.ExisteIdempotenciaAsync(key!, "db");
        var get = await Repository.ObtenerIdempotenciaAsync(key!, "db");
        var insert = await Repository.RegistrarIdempotenciaAsync(new() { IdempotencyKey = key! }, "db");
        var outbox = await Repository.RegistrarOutboxAsync(new() { IdempotencyKey = key! }, "db");
        Assert.False(exists.success);
        Assert.False(get.success);
        Assert.False(insert.success);
        Assert.False(outbox.success);
        Assert.Equal(expected, Assert.IsAssignableFrom<AppError>(Assert.Single(exists.errors!)).Code);
        Assert.Equal(expected, Assert.IsAssignableFrom<AppError>(Assert.Single(get.errors!)).Code);
        Assert.Equal(expected, Assert.IsAssignableFrom<AppError>(Assert.Single(insert.errors!)).Code);
        Assert.Equal(expected, Assert.IsAssignableFrom<AppError>(Assert.Single(outbox.errors!)).Code);
        engine.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public async Task ExistingKeyIsReservedRegardlessOfState(int state)
    {
        engine.Setup(e => e.CreateQuery()).Returns(() => new QueryOptions());
        engine.Setup(e => e.GetAllAsync<RaEmailIdempotencia>(It.Is<QueryOptions>(q =>
            q.Filters.Count == 1 && (string)q.Filters["idempotency_key"] == "key")))
            .ReturnsAsync(new QueryResult<RaEmailIdempotencia> { Success = true,
                Data = new[] { new RaEmailIdempotencia { IdempotencyKey = "key", Estado = state } } });
        var result = await Repository.ExisteIdempotenciaAsync(" key ", "db");
        Assert.True(result.success);
        Assert.True(result.data);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task InsertNormalizesBoundaryKeyWithoutMutatingEntity(bool outbox)
    {
        var key = new string('k', 180);
        engine.Setup(e => e.CreateQuery()).Returns(() => new QueryOptions());
        engine.Setup(e => e.InsertDynamicWithValidationAsync(It.Is<QueryOptions>(q =>
            (string)q.ReglasValidacionCampo["idempotency_key"] == key), "system", true, It.IsAny<string>()))
            .ReturnsAsync(new QueryResult<int> { Success = true, Data = new[] { 42 } });
        var entity = new RaEmailIdempotencia { IdempotencyKey = " " + key + " " };
        var result = outbox
            ? await Repository.RegistrarOutboxAsync(new() { IdempotencyKey = entity.IdempotencyKey }, "db")
            : await Repository.RegistrarIdempotenciaAsync(entity, "db");
        Assert.True(result.success);
        Assert.Equal(42, result.data);
        Assert.Equal(" " + key + " ", entity.IdempotencyKey);
    }

    [Theory]
    [InlineData(409, "EMAIL_IDEMPOTENCY_DUPLICATE")]
    [InlineData(500, "EMAIL_REPOSITORY_ENGINE_FAILURE")]
    public async Task InsertDistinguishesConflictFromTechnicalFailure(int code, string expected)
    {
        engine.Setup(e => e.CreateQuery()).Returns(() => new QueryOptions());
        engine.Setup(e => e.InsertDynamicWithValidationAsync(It.IsAny<QueryOptions>(), "system", true, "id_email_idempotencia"))
            .ReturnsAsync(new QueryResult<int> { Success = false, ErrorCode = code, Message = "Registro duplicado" });
        var result = await Repository.RegistrarIdempotenciaAsync(new() { IdempotencyKey = "key" }, "db");
        Assert.False(result.success);
        Assert.Equal(0, result.data);
        Assert.Equal(expected, Assert.IsAssignableFrom<AppError>(Assert.Single(result.errors!)).Code);
    }

    [Fact]
    public async Task NullEntitiesReturnValidationFailure()
    {
        Assert.False((await Repository.RegistrarIdempotenciaAsync(null!, "db")).success);
        Assert.False((await Repository.RegistrarOutboxAsync(null!, "db")).success);
        engine.VerifyNoOtherCalls();
    }
}
