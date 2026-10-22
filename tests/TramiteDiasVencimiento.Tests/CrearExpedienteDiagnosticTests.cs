using System.Data;
using System.Reflection;
using System.Text.Json;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos;
using MiApp.Services.Service.GestorDocumental.Expedientes;
using Moq;
using MySql.Data.MySqlClient;
using Xunit;
using static TramiteDiasVencimiento.Tests.CrearExpedienteTests;

namespace TramiteDiasVencimiento.Tests;

public sealed class CrearExpedienteDiagnosticTests
{
    internal static async Task<ExpedienteWriteResult> Write(IExpedienteWriteRepository repository,
        Func<ExpedienteWriteResult,CancellationToken,Task<string>>? xml=null,
        Func<string,CancellationToken,Task>? compensate=null) => await repository.CreateAsync(BuildWriteCommand(),"da",
            xml??((_,_)=>Task.FromResult("test-only.xml")),compensate??((_,_)=>Task.CompletedTask),CancellationToken.None);

    [Theory]
    [InlineData("sequence-error","read-sequence","EXPEDIENTE_SEQUENCE_UNAVAILABLE")]
    [InlineData("sequence-empty","read-sequence","EXPEDIENTE_SEQUENCE_UNAVAILABLE")]
    [InlineData("insert-error","insert-expediente","EXPEDIENTE_INSERT_FAILED")]
    [InlineData("insert-empty","insert-expediente","EXPEDIENTE_INSERT_FAILED")]
    [InlineData("update-error","update-sequence","EXPEDIENTE_SEQUENCE_UPDATE_FAILED")]
    [InlineData("update-empty","update-sequence","EXPEDIENTE_SEQUENCE_UPDATE_FAILED")]
    [InlineData("audit-error","insert-audit","EXPEDIENTE_LOG_FAILED")]
    [InlineData("audit-empty","insert-audit","EXPEDIENTE_LOG_FAILED")]
    [InlineData("xml","initialize-xml","EXPEDIENTE_XML_FAILED")]
    [InlineData("commit","commit","EXPEDIENTE_COMMIT_FAILED")]
    public async Task Create_OperationFailureStopsLaterWritesAndKeepsPrincipal(string point,string operation,string code)
    {
        var engine=new ExpedienteFakeCrudEngine(40){FailSequence=point=="sequence-error",EmptySequence=point=="sequence-empty"};
        var transactional=new ExpedienteFakeTransactionalEngine{FailInsert=point=="insert-error",EmptyInsert=point=="insert-empty",
            FailSequenceUpdate=point=="update-error",EmptySequenceUpdate=point=="update-empty",FailLog=point=="audit-error",EmptyLog=point=="audit-empty"};
        var connection=new ExpedienteFakeConnection{Transaction=new(){ThrowOnCommit=point=="commit"}};
        var repository=new ExpedienteWriteRepository(engine,transactional,new ExpedienteFakeConnectionFactory(connection));
        var xmlCalled=false;var compensated=false;
        var failure=await Assert.ThrowsAsync<ExpedienteWriteException>(()=>Write(repository,(_,_)=>
        {xmlCalled=true;return point=="xml"?Task.FromException<string>(new IOException("private-sentinel")):Task.FromResult("test-only.xml");},
            (_,_)=>{compensated=true;return Task.CompletedTask;}));
        Assert.Equal(operation,failure.Operation);Assert.Equal(code,failure.TechnicalCode);Assert.Equal("transaction",failure.Stage);
        Assert.Equal(QueryLockMode.ForUpdate,engine.SequenceQuery!.LockMode);Assert.True(engine.OptionForUpdate);
        Assert.True(connection.Transaction.RolledBack);Assert.False(connection.Transaction.Committed);
        Assert.True(connection.Transaction.Disposed);Assert.True(connection.Disposed);
        if(point.StartsWith("sequence"))Assert.Null(transactional.ExpedienteInsert);
        if(point.StartsWith("sequence")||point.StartsWith("insert"))Assert.Null(transactional.Update);
        if(point.StartsWith("sequence")||point.StartsWith("insert")||point.StartsWith("update"))Assert.Null(transactional.LogInsert);
        Assert.Equal(point is "xml" or "commit",xmlCalled);Assert.Equal(point=="commit",compensated);
        if(point.EndsWith("error"))Assert.Contains("provider-private-sentinel",failure.InnerException!.Message);
        var diagnostic=CrearExpedienteDiagnostic.From(failure,"transaction","create-expediente");
        Assert.Equal(operation,diagnostic.Operation);Assert.Equal(code,diagnostic.TechnicalCode);
        Assert.InRange(diagnostic.TechnicalDetail.Length,1,300);Assert.DoesNotContain("private-sentinel",JsonSerializer.Serialize(diagnostic.ToMetadata()));
        if(point=="commit")Assert.Contains("verifique",diagnostic.TechnicalDetail);
    }

    [Fact]
    public async Task Create_OpenConnectionFails()
    {
        var original=new IOException("private-open-sentinel");var factory=new Mock<IDbConnectionFactory>(MockBehavior.Strict);
        factory.Setup(x=>x.GetOpenConnectionAsync("da")).ThrowsAsync(original);
        var engine=new ExpedienteFakeCrudEngine(1);var transactional=new ExpedienteFakeTransactionalEngine();
        var failure=await Assert.ThrowsAsync<ExpedienteWriteException>(()=>Write(new ExpedienteWriteRepository(engine,transactional,factory.Object)));
        Assert.Equal("open-connection",failure.Operation);Assert.Equal("EXPEDIENTE_CONNECTION_FAILED",failure.TechnicalCode);
        Assert.Same(original,failure.InnerException);Assert.Null(engine.SequenceQuery);Assert.Null(transactional.ExpedienteInsert);
        factory.Verify(x=>x.GetOpenConnectionAsync("da"),Times.Once);factory.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Create_BeginTransactionFails()
    {
        var connection=new ExpedienteFakeConnection{ThrowOnBegin=true};var engine=new ExpedienteFakeCrudEngine(1);
        var transactional=new ExpedienteFakeTransactionalEngine();
        var failure=await Assert.ThrowsAsync<ExpedienteWriteException>(()=>Write(new ExpedienteWriteRepository(engine,transactional,new ExpedienteFakeConnectionFactory(connection))));
        Assert.Equal("begin-transaction",failure.Operation);Assert.Equal("EXPEDIENTE_TRANSACTION_BEGIN_FAILED",failure.TechnicalCode);
        Assert.True(connection.Disposed);Assert.False(connection.Transaction.RolledBack);Assert.Null(engine.SequenceQuery);Assert.Null(transactional.ExpedienteInsert);
    }

    [Fact]
    public async Task Create_PrincipalAndRollbackAndDisposeFail()
    {
        var connection=new ExpedienteFakeConnection{ThrowOnDispose=true,Transaction=new(){ThrowOnRollback=true,ThrowOnDispose=true}};
        var transactional=new ExpedienteFakeTransactionalEngine{FailLog=true};
        var failure=await Assert.ThrowsAsync<ExpedienteWriteException>(()=>Write(new ExpedienteWriteRepository(new ExpedienteFakeCrudEngine(1),transactional,new ExpedienteFakeConnectionFactory(connection))));
        Assert.Equal("insert-audit",failure.Operation);Assert.Contains("provider-private-sentinel",failure.InnerException!.Message);
        Assert.IsType<IOException>(failure.RollbackFailure);Assert.Equal(2,failure.CleanupFailures.Count);Assert.True(connection.Disposed);
        Assert.Contains(nameof(ExpedienteWriteRepository.CreateAsync),failure.StackTrace);
        var diagnostic=CrearExpedienteDiagnostic.From(failure,"transaction","create-expediente");
        Assert.True(diagnostic.RollbackFailed);Assert.True(diagnostic.CleanupFailed);Assert.False(diagnostic.CompensationFailed);
        Assert.DoesNotContain("private-sentinel",JsonSerializer.Serialize(diagnostic.ToMetadata()));
    }

    [Fact]
    public async Task Create_CommitAndCompensationFail()
    {
        var connection=new ExpedienteFakeConnection{Transaction=new(){ThrowOnCommit=true}};var cleanup=new IOException("cleanup-private-sentinel");
        var failure=await Assert.ThrowsAsync<ExpedienteWriteException>(()=>Write(new ExpedienteWriteRepository(new ExpedienteFakeCrudEngine(1),new ExpedienteFakeTransactionalEngine(),new ExpedienteFakeConnectionFactory(connection)),
            compensate:(_,token)=>{Assert.Equal(CancellationToken.None,token);return Task.FromException(cleanup);}));
        Assert.Equal("commit",failure.Operation);Assert.Same(cleanup,failure.CompensationFailure);Assert.IsType<InvalidOperationException>(failure.InnerException);
        Assert.True(CrearExpedienteDiagnostic.From(failure,"transaction","create-expediente").CompensationFailed);
    }

    [Fact]
    public async Task Create_DisposeAfterCommitDoesNotReturnSuccess()
    {
        var connection=new ExpedienteFakeConnection{ThrowOnDispose=true,Transaction=new(){ThrowOnDispose=true}};
        var failure=await Assert.ThrowsAsync<ExpedienteWriteException>(()=>Write(new ExpedienteWriteRepository(new ExpedienteFakeCrudEngine(1),new ExpedienteFakeTransactionalEngine(),new ExpedienteFakeConnectionFactory(connection))));
        Assert.True(connection.Transaction.Committed);Assert.True(connection.Disposed);Assert.False(connection.Transaction.RolledBack);
        Assert.Equal("release-resources",failure.Operation);Assert.Single(failure.CleanupFailures);
        Assert.Contains("escritura fue confirmada",CrearExpedienteDiagnostic.From(failure,"transaction","create-expediente").TechnicalDetail);
    }

    [Fact]
    public void Xml_WriteAndTemporaryCleanupFail()
    {
        var original=new IOException("write-private-sentinel");var cleanup=new UnauthorizedAccessException("cleanup-private-sentinel");
        var boundary=typeof(ExpedienteIndiceXmlInitializer).GetMethod("PreserveInitializationFailure",BindingFlags.Static|BindingFlags.NonPublic)!;
        var failure=(ExpedienteWriteException)boundary.Invoke(null,[original,(Action)(()=>throw cleanup)])!;
        Assert.Equal("initialize-xml",failure.Operation);Assert.Same(cleanup,failure.CompensationFailure);
        Assert.Same(original,failure.InnerException!.InnerException);
        var diagnostic=CrearExpedienteDiagnostic.From(failure,"transaction","initialize-xml");
        Assert.True(diagnostic.CompensationFailed);Assert.DoesNotContain("private-sentinel",JsonSerializer.Serialize(diagnostic.ToMetadata()));
    }

    [Theory]
    [InlineData(false,"EXPEDIENTE_XML_BASE_PATH_NOT_FOUND")]
    [InlineData(true,"EXPEDIENTE_XML_ALREADY_EXISTS")]
    public async Task Xml_KnownGuardsDoNotOverwriteExistingIndex(bool existing,string expectedCode)
    {
        var ownedRoot=Path.Combine(Path.GetTempPath(),"scrum426-xml-"+Guid.NewGuid().ToString("N"));
        var final=Path.Combine(ownedRoot,"000000001","000000001.xml");
        try
        {
            if(existing){Directory.CreateDirectory(Path.GetDirectoryName(final)!);await File.WriteAllTextAsync(final,"unchanged-private-sentinel");}
            var lookup=BuildWriteCommand().Lookup with{RutaBase=ownedRoot};
            var failure=await Assert.ThrowsAsync<ExpedienteWriteException>(()=>new ExpedienteIndiceXmlInitializer().InitializeAsync(
                new ExpedienteWriteResult(1,1,"short","name",1,ownedRoot),lookup,CancellationToken.None));
            Assert.Equal(expectedCode,failure.TechnicalCode);Assert.Equal("initialize-xml",failure.Operation);
            if(existing)Assert.Equal("unchanged-private-sentinel",await File.ReadAllTextAsync(final));
            var diagnostic=CrearExpedienteDiagnostic.From(failure,"transaction","initialize-xml");
            Assert.DoesNotContain(ownedRoot,JsonSerializer.Serialize(diagnostic.ToMetadata()));
        }
        finally
        {
            var target=Path.GetFullPath(ownedRoot);Assert.StartsWith(Path.GetFullPath(Path.GetTempPath()),target);
            Assert.StartsWith("scrum426-xml-",Path.GetFileName(target));if(Directory.Exists(target))Directory.Delete(target,true);
        }
    }

    [Theory]
    [InlineData("EXPEDIENTE_XML_BASE_PATH_NOT_FOUND")]
    [InlineData("EXPEDIENTE_XML_PATH_INVALID")]
    [InlineData("EXPEDIENTE_XML_ALREADY_EXISTS")]
    public void Diagnostic_KnownXmlGuardCodeSurvivesSerialization(string code)
    {
        var context=CrearExpedienteDiagnostic.From(new ExpedienteWriteException("initialize-xml",code),"transaction","initialize-xml");
        var response=CrearExpedienteErrorResponseFactory.Build("EXPEDIENTE_CREATE_FAILED","request-safe",diagnostic:context);
        using var json=JsonDocument.Parse(JsonSerializer.Serialize(response));var metadata=json.RootElement.GetProperty("meta").GetProperty("Metadata");
        Assert.Equal(code,metadata.GetProperty("TechnicalCode").GetString());Assert.Equal("initialize-xml",metadata.GetProperty("Operation").GetString());
        Assert.Equal("transaction",metadata.GetProperty("Stage").GetString());Assert.InRange(metadata.GetProperty("TechnicalDetail").GetString()!.Length,1,300);
    }

    [Theory]
    [InlineData("result")][InlineData("throw")][InlineData("empty")]
    public async Task Lookup_ResultFailure_ThrownFailure_EmptySuccess(string mode)
    {
        var original=new IOException("lookup-private-sentinel");
        var engine=new ExpedienteFakeCrudEngine(1){EmptyLookup=mode=="empty",LookupException=mode=="throw"?original:null};
        var repository=new ExpedienteWriteRepository(engine,new ExpedienteFakeTransactionalEngine(),new ExpedienteFakeConnectionFactory(new()));
        Task<ExpedienteCreateLookup?> Run()=>repository.ResolveLookupAsync(1,1,1,1,null,1,1,1,null,null,1,1,"da",CancellationToken.None);
        if(mode=="empty"){Assert.Null(await Run());return;}
        var failure=await Assert.ThrowsAsync<ExpedienteWriteException>(Run);
        Assert.Equal("lookup",failure.Stage);Assert.Equal("resolve-lookup",failure.Operation);Assert.Equal("EXPEDIENTE_LOOKUP_FAILED",failure.TechnicalCode);
        if(mode=="throw")Assert.Same(original,failure.InnerException);else Assert.Contains("provider-private-sentinel",failure.InnerException!.Message);
    }

    [Fact]
    public async Task Retention_FailedResultRetainsCause()
    {
        var repository=new InstrumentoArchivisticoRetencionRepository(new ExpedienteFakeCrudEngine(1));
        var failure=await Assert.ThrowsAsync<InvalidOperationException>(()=>repository.GetInstrumentAsync(1,"da"));
        Assert.Equal("INSTRUMENTO_RETENCION_REPOSITORY_FAILED",failure.Message);
        Assert.Contains("provider-private-sentinel",failure.InnerException!.Message);
    }

    [Theory]
    [InlineData(1054,ExpedientePersistenceCause.ColumnUnavailable)]
    [InlineData(1146,ExpedientePersistenceCause.TableUnavailable)]
    [InlineData(1044,ExpedientePersistenceCause.PermissionDenied)][InlineData(1045,ExpedientePersistenceCause.PermissionDenied)]
    [InlineData(1142,ExpedientePersistenceCause.PermissionDenied)][InlineData(1143,ExpedientePersistenceCause.PermissionDenied)]
    [InlineData(1062,ExpedientePersistenceCause.DuplicateKey)][InlineData(1451,ExpedientePersistenceCause.IntegrityConstraint)]
    [InlineData(1452,ExpedientePersistenceCause.IntegrityConstraint)][InlineData(1406,ExpedientePersistenceCause.ValueTooLong)]
    [InlineData(1205,ExpedientePersistenceCause.Concurrency)][InlineData(1213,ExpedientePersistenceCause.Concurrency)]
    public void Diagnostic_UsesProviderNumberNotMessage(int number,ExpedientePersistenceCause expected)
    {
        MySqlException Provider(string message)=>(MySqlException)Activator.CreateInstance(typeof(MySqlException),
            BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public,null,[message,number],null)!;
        var a=new ExpedienteWriteException("resolve-lookup","EXPEDIENTE_LOOKUP_FAILED",Provider("password=private-sentinel; SELECT personal_data"));
        var b=new ExpedienteWriteException("resolve-lookup","EXPEDIENTE_LOOKUP_FAILED",Provider("different-private-sentinel"));
        Assert.Equal(expected,ExpedienteWriteException.ClassifyProviderCause(a));
        Assert.Equal(CrearExpedienteDiagnostic.From(a,"lookup","resolve-lookup").TechnicalDetail,
            CrearExpedienteDiagnostic.From(b,"lookup","resolve-lookup").TechnicalDetail);
    }

    public static IEnumerable<object[]> SensitiveInputs()=>new[]{
        "password=private-sentinel;pwd=private-sentinel", "Server=private-sentinel;User Id=private-sentinel;Password=private-sentinel",
        "Authorization: Bearer private-sentinel", "Cookie: session=private-sentinel", "C:\\private-sentinel\\file.xml",
        @"\\server\private-sentinel\file.xml", "/opt/private-sentinel/document", "SELECT name FROM private-sentinel",
        " at Private.private-sentinel() in /etc/private-sentinel:line 1", "Nombre privado private-sentinel Documento privado private-sentinel",
        new string('x',500)+"password=private-sentinel", "", new string('x',5000)}.Select(x=>new object[]{x});

    [Theory][MemberData(nameof(SensitiveInputs))]
    public async Task Diagnostic_SensitiveNestedInputsNeverReachResponseOrLog(string sensitive)
    {
        var fixture=new CrearExpedienteDiagnosticFixture();
        fixture.Scope.Setup(x=>x.ResolveAsync("da")).ThrowsAsync(new InvalidOperationException(sensitive,new IOException(sensitive)));
        var response=await fixture.Create().ExecuteAsync(CrearExpedienteDiagnosticFixture.Request(),"127.0.0.1","request-safe");
        var json=JsonSerializer.Serialize(response);Assert.DoesNotContain("private-sentinel",json);
        Assert.DoesNotContain(new string('x',300),json);Assert.Equal("EXPEDIENTE_CREATE_FAILED",response.message);
        var metadata=response.meta!.Metadata!;Assert.InRange(((string)metadata["TechnicalDetail"]!).Length,1,300);
        var entry=Assert.Single(fixture.Capture.Entries);Assert.Null(entry.Exception);Assert.DoesNotContain("private-sentinel",entry.Message);
        Assert.Equal(response.meta.RequestId,entry.Fields["RequestId"]);Assert.Equal("scope",entry.Fields["Stage"]);
        Assert.Equal("resolve-scope",entry.Fields["Operation"]);Assert.Equal("EXPEDIENTE_CREATE_FAILED",entry.Fields["ErrorCode"]);
        Assert.Equal(1,entry.Fields["UsuarioId"]);Assert.True((double)entry.Fields["DurationMs"]!>=0);
    }

    [Fact]
    public void Diagnostic_UnknownContextDoesNotInventDetails()
    {
        var diagnostic=CrearExpedienteDiagnostic.From(new Exception("private-sentinel"),"unknown-private-sentinel","unknown-private-sentinel");
        Assert.Null(diagnostic.Stage);Assert.Null(diagnostic.Operation);Assert.Equal("EXPEDIENTE_TECHNICAL_FAILURE",diagnostic.TechnicalCode);
        Assert.False(diagnostic.ToMetadata().ContainsKey("Stage"));Assert.False(diagnostic.ToMetadata().ContainsKey("Operation"));
        Assert.DoesNotContain("private-sentinel",JsonSerializer.Serialize(diagnostic.ToMetadata()));
    }

    [Fact]
    public void Factory_OptionalDiagnosticIsAdditive()
    {
        var noContext=CrearExpedienteErrorResponseFactory.Build("EXPEDIENTE_CREATE_FAILED","request-safe");
        var context=CrearExpedienteDiagnostic.From(new ExpedienteWriteException("insert-expediente","EXPEDIENTE_INSERT_FAILED"),"transaction","create-expediente");
        var additive=CrearExpedienteErrorResponseFactory.Build("EXPEDIENTE_CREATE_FAILED","request-safe",diagnostic:context);
        Assert.Null(noContext.meta!.Metadata);Assert.NotNull(additive.meta!.Metadata);
        additive.meta.Metadata=null;Assert.Equal(JsonSerializer.Serialize(noContext),JsonSerializer.Serialize(additive));
        Assert.Null(CrearExpedienteErrorResponseFactory.Build("EXPEDIENTE_REFERENCE_INVALID","request-safe",diagnostic:context).meta!.Metadata);
    }

    [Theory]
    [InlineData("identity","authorize","resolve-identity")]
    [InlineData("scope","scope","resolve-scope")]
    [InlineData("instrument","retention","read-instrument")]
    [InlineData("retention","retention","read-retention")]
    [InlineData("calculation","retention","calculate-retention")]
    [InlineData("lookup","lookup","resolve-lookup")]
    [InlineData("create","transaction","create-expediente")]
    public async Task UseCase_ReportsActualBoundary(string point,string stage,string operation)
    {
        var fixture=new CrearExpedienteDiagnosticFixture();var failure=new Exception("private-sentinel");
        switch(point)
        {
            case "identity":fixture.User.Setup(x=>x.ResolveUsuarioIdOrThrow()).Throws(failure);break;
            case "scope":fixture.Scope.Setup(x=>x.ResolveAsync("da")).ThrowsAsync(failure);break;
            case "instrument":fixture.Retention.Setup(x=>x.GetInstrumentAsync(1,"da")).ThrowsAsync(failure);break;
            case "retention":fixture.Retention.Setup(x=>x.GetSeriesRetentionAsync(1,1,"da")).ThrowsAsync(failure);break;
            case "calculation":fixture.Retention.Setup(x=>x.GetInstrumentAsync(1,"da")).ReturnsAsync(new InstrumentoRetencionInstrumentRow{IdInstrumento=1,IdTipoInstrumento=3,EstadoInstrumento=1});break;
            case "lookup":fixture.Repository.Setup(x=>x.ResolveLookupAsync(1,1,1,1,null,1,1,1,null,null,1,1,"da",It.IsAny<CancellationToken>())).ThrowsAsync(failure);break;
            case "create":fixture.Repository.Setup(x=>x.CreateAsync(It.IsAny<ExpedienteWriteCommand>(),It.IsAny<string>(),
                It.IsAny<Func<ExpedienteWriteResult,CancellationToken,Task<string>>>(),It.IsAny<Func<string,CancellationToken,Task>>(),It.IsAny<CancellationToken>())).ThrowsAsync(failure);break;
        }
        var response=await fixture.Create().ExecuteAsync(CrearExpedienteDiagnosticFixture.Request(),"127.0.0.1","request-safe");
        Assert.False(response.success);Assert.Equal("EXPEDIENTE_CREATE_FAILED",response.message);
        Assert.Equal(stage,response.meta!.Metadata!["Stage"]);Assert.Equal(operation,response.meta.Metadata["Operation"]);
        var entry=Assert.Single(fixture.Capture.Entries);Assert.Null(entry.Exception);
        Assert.Equal(point=="identity"?null:1,entry.Fields["UsuarioId"]);Assert.DoesNotContain("private-sentinel",entry.Message);
    }
}
