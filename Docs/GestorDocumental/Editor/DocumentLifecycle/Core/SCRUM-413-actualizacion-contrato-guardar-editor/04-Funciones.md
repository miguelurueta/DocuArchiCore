# Funciones y firmas

| Capa | Símbolo exacto | Parámetros | Retorno | Responsabilidad |
|---|---|---|---|---|
| Controller | `ResolveEditorDocumentController.Resolve` | `string contextCode, long entityId, long idTareaWf, long? templateDefinitionId, string? templateCode, string? prefer, CancellationToken cancellationToken` | `Task<ActionResult<AppResponses<EditorResolveDocumentResponseDto?>>>` | Valida alias y mapea HTTP |
| Service | `IServiceResolveEditorDocument.ResolveAsync` | anteriores más `string defaultDbAlias, string? requestId, CancellationToken` | `Task<AppResponses<EditorResolveDocumentResponseDto?>>` | Selecciona initial/existing |
| Service | `IServiceInitialContentEditor.GetInitialContentAsync` | `long idTareaWf, string contextCode, long entityId, string defaultDbAlias, long? templateDefinitionId, string? templateCode` | `Task<AppResponses<EditorInitialContentResponseDto?>>` | Selecciona una definición y versión, hidrata HTML y retorna su identidad exacta |
| Repository | `ISolicitaEditorDocumentByContextRepository.CountActiveByContextAsync` | `long contextDefinitionId, long entityId, string defaultDbAlias, IDbConnection? conn, IDbTransaction? trans` | `Task<AppResponses<long>>` | Detecta cero, uno o múltiples documentos |
| Controller | `FullSaveEditorDocumentController.FullSave` | `FullSaveEditorDocumentRequestDto request, CancellationToken cancellationToken` | `Task<ActionResult<AppResponses<RaEditorDocument?>>>` | Valida alias y actor |
| Service | `IServiceFullSaveEditorDocument.FullSaveAsync` | `FullSaveEditorDocumentRequestDto request, string defaultDbAlias, string actor, string? requestId, CancellationToken cancellationToken` | `Task<AppResponses<RaEditorDocument?>>` | Coordina transacción atómica |
| Repository | `ISolicitaEditorDocumentByIdRepository.SolicitaByIdAsync` | `long documentId, string defaultDbAlias, IDbConnection? conn, IDbTransaction? trans` | `Task<AppResponses<EditorDocumentDetailResponseDto?>>` | Carga auditoría y plantilla existentes |
| Repository | `IGuardaEditorDocumentRepository.GuardaEditorDocumentAsync` | `GuardaEditorDocumentRequestDto request, string defaultDbAlias, IDbConnection? conn, IDbTransaction? trans` | `Task<AppResponses<RaEditorDocument?>>` | Inserta/actualiza y relee documento |

