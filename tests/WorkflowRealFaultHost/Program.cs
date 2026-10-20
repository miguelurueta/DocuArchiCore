extern alias DocuArchiApi;

using System.Text.Json;
using Dapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MiApp.Repository.Repositorio.Workflow.Terminar;

var apiRoot = Path.GetFullPath(args[0]);
var port = int.Parse(args[1]);
var evidenceFile = Path.GetFullPath(args[2]);
await using var factory = new FaultApiFactory(apiRoot, evidenceFile);
factory.UseKestrel(port);
using var client = factory.CreateClient();
Console.WriteLine($"SCRUM421_FAULT_HOST_READY:{port}");
await Task.Delay(Timeout.InfiniteTimeSpan);

sealed class FaultApiFactory(string apiRoot, string evidenceFile) : WebApplicationFactory<DocuArchiApi::Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseContentRoot(apiRoot).UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuration) => configuration
            .AddJsonFile(Path.Combine(apiRoot, "appsettings.json"), optional: false)
            .AddJsonFile(Path.Combine(apiRoot, "appsettings.Development.json"), optional: true)
            .AddEnvironmentVariables());
        builder.ConfigureTestServices(services =>
        {
            services.AddHttpContextAccessor();
            services.RemoveAll<IWorkflowSuccessorTaskRepository>();
            services.AddScoped<IWorkflowSuccessorTaskRepository>(provider => new FailAfterRealSuccessor(
                new WorkflowSuccessorTaskRepository(provider.GetRequiredService<IWorkflowSuccessorTaskStore>()),
                provider.GetRequiredService<IHttpContextAccessor>(), evidenceFile));
        });
    }
}

// No simulated persistence: all normal production writes run first, in the real
// transaction. Only explicitly marked test requests trigger the controlled error.
sealed class FailAfterRealSuccessor(WorkflowSuccessorTaskRepository inner, IHttpContextAccessor http, string evidenceFile)
    : IWorkflowSuccessorTaskRepository
{
    public async Task<long> CreateAsync(long taskId, TrustedWorkflowSuccessorInstruction instruction,
        WorkflowTransitionScope scope, CancellationToken cancellationToken)
    {
        var created = await inner.CreateAsync(taskId, instruction, scope, cancellationToken);
        var key = http.HttpContext?.Request.Headers["Idempotency-Key"].ToString();
        if (key == $"scrum421-rollback-{taskId}")
        {
            var persisted = await scope.Connection.QuerySingleAsync<int>(new CommandDefinition(
                "SELECT COUNT(*) FROM estados_tarea_workflow WHERE id_Estado=@created AND Inicio_Tareas_Workflow_id_Tarea=@taskId",
                new { created, taskId }, scope.Transaction, cancellationToken: cancellationToken));
            if (persisted != 1) throw new InvalidOperationException("Expected real successor before failure injection.");
            await File.AppendAllTextAsync(evidenceFile, JsonSerializer.Serialize(new
            {
                taskId, createdStateId = created, observedRowsInsideTransaction = persisted,
                stage = "AfterRealSuccessorInsert", observedAtUtc = DateTimeOffset.UtcNow
            }) + Environment.NewLine, cancellationToken);
            throw new InvalidOperationException("SCRUM421 controlled failure after real successor insert.");
        }
        return created;
    }

    public Task<long> CreateStateAsync(long taskId, TrustedWorkflowStateInstruction instruction,
        WorkflowTransitionScope scope, CancellationToken cancellationToken) =>
        inner.CreateStateAsync(taskId, instruction, scope, cancellationToken);
}
