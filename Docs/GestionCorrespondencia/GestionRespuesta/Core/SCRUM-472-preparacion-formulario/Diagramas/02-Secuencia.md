# Secuencia real de preparación

Firmas declaradas exactas con parámetros, tipos y retorno; las flechas de llamadas muestran el contrato de la operación asíncrona, no un nuevo tipo de mensaje HTTP. Las implementaciones concretas representan servicios resueltos por sus interfaces. 401 sucede en el host antes del controlador; model binding inválido se resuelve en el filtro. La rama de excepción es transversal, no una segunda ejecución de Failure después de un resultado correcto. LeerOperacionConocidaAsync envuelve los errores legacy; no todas las cancelaciones legacy preservan OperationCanceledException.

Convención: [code] es un tipo real resuelto con Roslyn; [external] es actor externo; [concept] es estado, dato o decisión conceptual. Los conceptos no son clases ni enums. Véase [convención y alcance](../08-Validacion-Documentacion.md).

```mermaid
sequenceDiagram
    participant code_IWorkflowPreviewIdentityRepository as IWorkflowPreviewIdentityRepository [code]
    participant code_IWorkflowTaskPreviewRepository as IWorkflowTaskPreviewRepository [code]
    participant external_Cliente as Cliente HTTP [external]
    participant code_PreparacionRespuestaController as PreparacionRespuestaController [code]
    participant code_PreparacionRespuestaService as PreparacionRespuestaService [code]
    participant code_PreparacionRespuestaRepository as PreparacionRespuestaRepository [code]
    participant code_PoliticaPreparacionRespuesta as PoliticaPreparacionRespuesta [code]
    participant code_SolicitaCorreoElectronicoRemitenteRepository as SolicitaCorreoElectronicoRemitenteRepository [code]
    participant code_SolicitaListaFirmasAutorizadasDocumentoRepository as SolicitaListaFirmasAutorizadasDocumentoRepository [code]
    participant code_SolicitaListaTiposRespuestaRepository as SolicitaListaTiposRespuestaRepository [code]
    participant code_DatabaseOperationDiagnostics as DatabaseOperationDiagnostics [code]
    participant code_PreparacionRespuestaErrorResponseFactory as PreparacionRespuestaErrorResponseFactory [code]
    external_Cliente->>code_PreparacionRespuestaController: Get(idRespuestaRadicado: long, idTareaWf: long, ct: CancellationToken): Task<ActionResult<AppResponses<PreparacionRespuestaDto?>>>
    code_PreparacionRespuestaController->>code_PreparacionRespuestaService: Preparar(respuestaId: long, tareaId: long, actor: ActorPreparacion, requestId: string, ct: CancellationToken = default): Task<AppResponses<PreparacionRespuestaDto?>>
    alt IDs o claims inválidos, o permiso ausente
    code_PreparacionRespuestaService->>code_PreparacionRespuestaErrorResponseFactory: Failure(code: string, requestId: string, operation: LecturaPreparacion = LecturaPreparacion.Contexto, cause: Exception? = null): AppResponses<PreparacionRespuestaDto?>
    else Entrada válida y permiso presente
    code_PreparacionRespuestaService->>code_PreparacionRespuestaRepository: Identidad(usuarioId: int, alias: string, ct: CancellationToken): Task<IdentidadPreparacionRow?>
    alt Identidad ausente o empresa distinta
    Note over code_PreparacionRespuestaService: 403 sin consultar contexto [concept]
    else Identidad válida
    code_PreparacionRespuestaService->>code_PreparacionRespuestaRepository: Contexto(respuestaId: long, alias: string, ct: CancellationToken): Task<ContextoPreparacionRow?>
    alt Empresa, área o responsable no autorizado
    Note over code_PreparacionRespuestaService: 403 PREPARACION_FORBIDDEN [concept]
    else Tarea, ruta o radicado inconsistente
    Note over code_PreparacionRespuestaService: 409 PREPARACION_CONTEXT_CONFLICT [concept]
    else Contexto válido
    code_PreparacionRespuestaService->>code_PreparacionRespuestaService: ValidarAsignacionWorkflowAsync(contexto: ContextoPreparacionRow, actor: ActorPreparacion, ct: CancellationToken): Task<(string? Codigo, string Motivo)>
    code_PreparacionRespuestaService->>code_IWorkflowPreviewIdentityRepository: FindByManagementUserAsync(managementUserId: int, workflowAlias: string, cancellationToken: CancellationToken): Task<IReadOnlyList<WorkflowPreviewIdentityRow>>
    code_PreparacionRespuestaService->>code_IWorkflowTaskPreviewRepository: FindActiveAsync(taskId: long, workflowAlias: string, cancellationToken: CancellationToken): Task<IReadOnlyList<WorkflowPreviewTaskRow>>
    alt Relación ausente o asignación ajena
    Note over code_PreparacionRespuestaService: 403 PREPARACION_FORBIDDEN [concept]
    else Relación, estado ambiguos o tarea y ruta inconsistentes
    Note over code_PreparacionRespuestaService: 409 PREPARACION_CONTEXT_CONFLICT [concept]
    else Asignación acreditada
    code_PreparacionRespuestaService->>code_PreparacionRespuestaService: ComponerPreparacionAsync(contexto: ContextoPreparacionRow, identidad: IdentidadPreparacionRow, actor: ActorPreparacion, requestId: string, ct: CancellationToken): Task<AppResponses<PreparacionRespuestaDto?>>
    code_PreparacionRespuestaService->>code_PreparacionRespuestaRepository: Politica(contexto: ContextoPreparacionRow, empresaId: int, alias: string, ct: CancellationToken): Task<PoliticaPreparacionRow?>
    code_PreparacionRespuestaService->>code_PoliticaPreparacionRespuesta: Resolver(fuente: PoliticaPreparacionRow?): (PoliticaPreparacionDto Politica, IReadOnlyList<BloqueoPreparacionDto> Bloqueos)
    code_PreparacionRespuestaService->>code_PreparacionRespuestaRepository: Solicitudes(respuestaId: long, alias: string, ct: CancellationToken): Task<IReadOnlyList<SolicitudPreparacionRow>>
    Note over code_PreparacionRespuestaService: Solicitud pendiente o evidencia no verificada: siempre bloquea aprobación [concept]
    opt Plantilla y destinatario positivos
    code_PreparacionRespuestaService->>code_SolicitaCorreoElectronicoRemitenteRepository: SolicitaCorreoElectronicoRemitenteAsync(idPlantillaRadicado: long, idDestinatarioExterno: long, defaultDbAlias: string, diagnostic: DatabaseOperationDiagnostics): Task<AppResponses<string>>
    code_PreparacionRespuestaService->>code_DatabaseOperationDiagnostics: ThrowIfFailed(): void
    Note over code_PreparacionRespuestaService: Correo ausente, inválido o configuración insuficiente agrega bloqueo [concept]
    end
    code_PreparacionRespuestaService->>code_SolicitaListaFirmasAutorizadasDocumentoRepository: SolicitaListaFirmasAutorizadasDocumentoAsync(idUsuarioAutorizado: long, defaultDbAlias: string, diagnostic: DatabaseOperationDiagnostics): Task<List<FirmaPermitidaSolicitudRow>>
    code_PreparacionRespuestaService->>code_DatabaseOperationDiagnostics: ThrowIfFailed(): void
    code_PreparacionRespuestaService->>code_PreparacionRespuestaRepository: UltimoFirmante(respuestaId: long, alias: string, ct: CancellationToken): Task<long?>
    Note over code_PreparacionRespuestaService: Filtrar y deduplicar firmantes, conservar último solo si autorizado [concept]
    code_PreparacionRespuestaService->>code_SolicitaListaTiposRespuestaRepository: SolicitaListaTiposRespuestaAsync(defaultDbAlias: string, diagnostic: DatabaseOperationDiagnostics): Task<List<ResponseDropdownDto>>
    code_PreparacionRespuestaService->>code_DatabaseOperationDiagnostics: ThrowIfFailed(): void
    code_PreparacionRespuestaService->>code_PreparacionRespuestaRepository: Documentos(respuestaId: long, alias: string, ct: CancellationToken): Task<IReadOnlyList<RaEditorDocument>>
    Note over code_PreparacionRespuestaService: Catálogo vacío o borrador no unívoco agregan bloqueos, hash SHA256 con prefijo v1 [concept]
    code_PreparacionRespuestaService-->>code_PreparacionRespuestaController: HTTP 200, datos con bloqueos, puedeConfirmar false [concept]
    end
    end
    end
    end
    opt Excepción de lectura o cancelación
    Note over code_PreparacionRespuestaService: OperationCanceledException con ct cancelado se propaga, otras causas producen 500 seguro [concept]
    code_PreparacionRespuestaService->>code_PreparacionRespuestaErrorResponseFactory: Failure(code: string, requestId: string, operation: LecturaPreparacion = LecturaPreparacion.Contexto, cause: Exception? = null): AppResponses<PreparacionRespuestaDto?>
    end
    code_PreparacionRespuestaController->>code_PreparacionRespuestaErrorResponseFactory: HttpStatus(response: AppResponses<PreparacionRespuestaDto?>): int
    code_PreparacionRespuestaController-->>external_Cliente: StatusCode con AppResponses y correlación [external]
```

## Trazabilidad de fuentes

- `DocuArchi.Api` / `Controllers/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaController.cs`.
- `MiApp.Repository` / `Repositorio/DataAccess/DatabaseOperationDiagnostics.cs`.
- `MiApp.Repository` / `Repositorio/GestionCorrespondencia/Firmas/SolicitaListaFirmasAutorizadasDocumentoRepository.cs`.
- `MiApp.Repository` / `Repositorio/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaRepository.cs`.
- `MiApp.Repository` / `Repositorio/GestionCorrespondencia/PlantillaValidacion/SolicitaCorreoElectronicoRemitente/SolicitaCorreoElectronicoRemitenteRepository.cs`.
- `MiApp.Repository` / `Repositorio/GestionCorrespondencia/TiposRespuesta/SolicitaListaTiposRespuestaRepository.cs`.
- `MiApp.Services` / `Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PoliticaPreparacionRespuesta.cs`.
- `MiApp.Services` / `Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaErrorResponseFactory.cs`.
- `MiApp.Services` / `Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaService.cs`.

- `MiApp.Repository` / `Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs` (interfaces de lectura).

Las lecturas Workflow son secuenciales y condicionales: sin alias o relación válida no se consulta el estado; si hay más de una identidad se devuelve 409. Solo una asignación acreditada permite componer la preparación.
