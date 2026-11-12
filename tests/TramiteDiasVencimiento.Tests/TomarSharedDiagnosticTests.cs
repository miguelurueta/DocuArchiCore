using AutoMapper;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.Repository.Repositorio.Workflow.Flujo;
using MiApp.Repository.Repositorio.Workflow.Grupo;
using MiApp.Repository.Repositorio.Workflow.RutaTrabajo;
using MiApp.Repository.Repositorio.Workflow.usuario;
using MiApp.Services.Service.Usuario;
using MiApp.Services.Service.Workflow.RutaTrabajo;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TomarSharedDiagnosticTests
{
    [Fact]
    public async Task AllSharedReadBoundariesPreserveCauseBeforeAppResponseConversion()
    {
        var cause=new TimeoutException("private-provider-text");
        var engine=new Mock<IDapperCrudEngine>{DefaultValueProvider=new FailedQueryProvider(cause)};
        var routes=new SolicitaEstructuraRutaWorkflowRepository(engine.Object);
        Func<DatabaseOperationDiagnostics,Task>[] calls=[
            async d=>{await new RemitDestInternoR(Mock.Of<IEntidadBuilder>(),engine.Object).SolicitaEstructuraIdUsuarioGestion(10,"DA",d);},
            async d=>{await new SystemPlantillaRadicadoR(engine.Object).ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, d);},
            async d=>{await new UsuarioWorkflowR(engine.Object).SolicitaEstructuraIdUsuarioWorkflowId(20,"WF",d);},
            async d=>{await new GruposWorkflowR(engine.Object).SolicitaIdActividadRelacionadaGrupo(1,"WF",d);},
            async d=>{await new SolicitaDatosActividadInicioFlujoRepository(engine.Object).SolicitaDatosActividadInicioFlujoAsync(30,"WF",d);},
            async d=>{await routes.SolicitaEstructuraRutaWorkflowAsync("WF",d);},
            async d=>{await new SolicitaEstructuraRutaWorkflowService(routes,Mock.Of<IMapper>()).SolicitaEstructuraRutaWorkflowAsync("WF",d);}
        ];
        var operations=new List<string>();
        foreach(var call in calls)
        {
            var context=new DatabaseOperationDiagnostics();await call(context);
            Assert.True(context.Failed);Assert.Same(cause,context.Cause);operations.Add(context.Operation);
            var ex=Assert.Throws<DatabaseOperationDiagnosticException>(context.ThrowIfFailed);
            Assert.Same(cause,ex.InnerException);
        }
        Assert.Equal(new[]{"read-da-user","read-da-template","read-wf-user","read-wf-group","read-wf-initial-activity","read-wf-route","read-wf-route"},operations);
    }

    private sealed class FailedQueryProvider(Exception cause):DefaultValueProvider
    {
        protected override object? GetDefaultValue(Type type,Mock mock)
        {
            Assert.True(type.IsGenericType && type.GetGenericTypeDefinition()==typeof(Task<>));
            var resultType=type.GetGenericArguments()[0];Assert.Equal(typeof(QueryResult<>),resultType.GetGenericTypeDefinition());
            var result=Activator.CreateInstance(resultType)!;
            resultType.GetProperty("Success")!.SetValue(result,false);
            resultType.GetProperty("Message")!.SetValue(result,"private-provider-text");
            resultType.GetProperty("Cause",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.SetValue(result,cause);
            return typeof(Task).GetMethod(nameof(Task.FromResult))!.MakeGenericMethod(resultType).Invoke(null,[result]);
        }
    }
}
