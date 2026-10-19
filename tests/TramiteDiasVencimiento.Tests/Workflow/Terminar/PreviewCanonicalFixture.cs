using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

// Adapts existing preview test data to the production canonical resolver; it does not implement selection policy.
internal static class PreviewCanonicalFixture
{
    internal static ITransitionConnectorResolver Create(IWorkflowPreviewAuthorizationService authorization,
        IWorkflowTaskPreviewRepository tasks, IWorkflowConnectorPreviewRepository rows) =>
        new TransitionConnectorResolver(new Repository(rows), authorization, tasks);

    private sealed class Repository(IWorkflowConnectorPreviewRepository rows) : ITransitionConnectorRepository
    {
        public async Task<IReadOnlyList<RouteTransitionConnectorRecord>> GetRouteConnectorsAsync(
            int routeId, int sourceActivityId, int workflowGroupId, string? workflowAlias, CancellationToken cancellationToken) =>
            (await rows.FindRouteAsync(routeId, sourceActivityId, workflowGroupId, workflowAlias!, cancellationToken))
                .Select(row => new RouteTransitionConnectorRecord
                {
                    id_actividades_disponibles_envio = checked((uint)row.ConnectorId), id_Ruta = routeId,
                    Listado_Actividades_Workflow_Id_Actividad = checked((uint)sourceActivityId),
                    Id_Actividad_Siguiente = checked((uint)row.DestinationActivityId), DestinationActivityName = row.DestinationActivityName,
                    Estado_evia_correo = row.SendsEmail, Estado_soicita_autorizacion = row.RequiresAuthorization,
                    Estado_soicita_autorizacion_firma_digital = row.RequiresDigitalSignatureAuthorization,
                    Estado_copia_estructura = row.CopiesStructure, Estado_asigna_expediente = row.AssignsCaseFile,
                    estado_firma_digital = row.RequiresDigitalSignature, estado_valida_balanceo = row.ValidatesBalancing
                }).ToArray();

        public async Task<IReadOnlyList<FlowTransitionConnectorRecord>> GetFlowConnectorsAsync(
            int workflowId, int sourceFlowActivityId, int workflowUserId, string? workflowAlias, CancellationToken cancellationToken) =>
            (await rows.FindFlowAsync(workflowId, sourceFlowActivityId, workflowUserId, workflowAlias!, cancellationToken))
                .Select(row => new FlowTransitionConnectorRecord
                {
                    ID_REGISTRO_ACTIVIDAD_ENVIO = checked((uint)row.ConnectorId), wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO = workflowId,
                    ID_ACTIVIDAD_FUENTE = 12, IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE = sourceFlowActivityId,
                    ID_ACTIVIDAD_DESTINO = row.DestinationActivityId, IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO = row.DestinationActivityId,
                    DestinationActivityName = row.DestinationActivityName, Estado_evia_correo = row.SendsEmail,
                    Estado_soicita_autorizacion = row.RequiresAuthorization,
                    Estado_soicita_autorizacion_firma_digital = row.RequiresDigitalSignatureAuthorization,
                    Estado_copia_estructura = row.CopiesStructure, Estado_asigna_expediente = row.AssignsCaseFile,
                    estado_firma_digital = row.RequiresDigitalSignature, estado_valida_balanceo = row.ValidatesBalancing,
                    Estado_copia_estructura_total = row.CopiesCompleteStructure
                }).ToArray();
    }
}
