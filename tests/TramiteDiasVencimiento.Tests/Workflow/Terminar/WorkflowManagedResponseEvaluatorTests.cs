using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowManagedResponseEvaluatorTests
{
    private readonly WorkflowManagedResponseEvaluator _evaluator = new();

    [Fact]
    public void Evaluate_ConfirmedElectronicResponse_IsReady()
    {
        Assert.Equal(
            WorkflowManagedDestinationStatus.Ready,
            _evaluator.Evaluate(ValidResponse(), new(true, true, true, false)));
    }

    [Fact]
    public void Evaluate_MissingDateOrConfirmation_IsIncomplete()
    {
        Assert.Equal(WorkflowManagedDestinationStatus.ResponseIncomplete,
            _evaluator.Evaluate(ValidResponse() with { ResponseDate = null }, new(true, true, true, false)));
        Assert.Equal(WorkflowManagedDestinationStatus.ResponseIncomplete,
            _evaluator.Evaluate(ValidResponse() with { ResponseState = 1 }, new(true, true, true, false)));
    }

    [Fact]
    public void Evaluate_AppliesPersistedRadicadoAndDocumentRequirements()
    {
        Assert.Equal(WorkflowManagedDestinationStatus.ResponseIncomplete,
            _evaluator.Evaluate(ValidResponse() with { ResponseRadicado = null }, new(true, true, false, false)));
        Assert.Equal(WorkflowManagedDestinationStatus.ResponseIncomplete,
            _evaluator.Evaluate(ValidResponse() with { ResponseDocumentId = null }, new(true, false, true, false)));
        Assert.Equal(WorkflowManagedDestinationStatus.Ready,
            _evaluator.Evaluate(
                ValidResponse() with { ResponseRadicado = null, ResponseDocumentId = null, ResponseCabinet = null },
                new(true, false, false, false)));
    }

    [Fact]
    public void Evaluate_PhysicalShipping_RequiresCompanyGuideAndDate()
    {
        var physical = ValidResponse() with { DeliveryMethod = "FISICO" };

        Assert.Equal(WorkflowManagedDestinationStatus.ResponseIncomplete,
            _evaluator.Evaluate(physical, new(true, true, true, true)));
        Assert.Equal(WorkflowManagedDestinationStatus.Ready,
            _evaluator.Evaluate(physical with
            {
                ShippingCompany = "Transportadora",
                ShippingGuide = "GUIA-1",
                ShippingDate = DateTime.UtcNow
            }, new(true, true, true, true)));
    }

    [Fact]
    public void Evaluate_UnownedInitialResponse_PreservesLegacyBypass()
    {
        var initial = ValidResponse() with
        {
            ResponseDate = null,
            ResponseRadicado = null,
            ResponseDocumentId = null,
            ResponseCabinet = null,
            DeliveryMethod = null,
            ResponseState = 0
        };

        Assert.Equal(WorkflowManagedDestinationStatus.Ready,
            _evaluator.Evaluate(initial, new(false, true, true, true)));
    }

    private static WorkflowManagedResponseRow ValidResponse() => new(
        23, "RAD-001", 19, 30, DateTime.UtcNow, "SAL-001", 101, "RESPUESTAS",
        "ELECTRONICO", null, null, null, 2, null, null, null, 5);
}
