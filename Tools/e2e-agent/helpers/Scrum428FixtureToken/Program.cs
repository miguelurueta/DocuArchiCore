using System.Text.RegularExpressions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;

// Issue real protected tokens for owned disposable E2E data. Never use production key rings.
if (args.Length != 3 || !Regex.IsMatch(Path.GetFullPath(args[0]).Replace(Path.DirectorySeparatorChar, '/'), @"/\.tmp/scrum428-\d+-[a-f0-9]+/keys$"))
    throw new ArgumentException("An owned SCRUM-428 fixture key ring is required.");
var user = int.Parse(args[1]);
var workflowUser = int.Parse(args[2]);
var provider = DataProtectionProvider.Create(new DirectoryInfo(args[0]), builder => builder.SetApplicationName("DocuArchi.Api"));
var tokens = new ManagedDestinationPreviewTokenService(provider, Options.Create(new ManagedDestinationPreviewTokenOptions
{ TimeToLive = TimeSpan.FromMinutes(5), SharedKeyRingConfirmed = true }));
var token = tokens.Issue(new WorkflowManagedDestinationResolution
{
    Status = WorkflowManagedDestinationStatus.Ready,
    TaskId = 501, TokenVersion = 901, RadicacionStateId = 1001, TemplateId = 1,
    ManagementActorId = user, WorkflowActorId = workflowUser, RouteId = 1, SourceActivityId = 10,
    ResponseId = 1, InternalResponsibleId = user,
    DestinationWorkflowUserId = workflowUser, DestinationWorkflowGroupId = 2, DestinationActivityId = 20,
    DestinationLabel = "Destino de prueba", PolicyVersion = "scrum428-v1", Fingerprint = new string('a', 64),
    SuccessorPlan = new ManagedDestinationSuccessorPlan(1, 20, workflowUser, 2)
});
if (!tokens.Validate(token).IsValid) throw new InvalidOperationException("Fixture token validation failed.");
Console.Write(token);
