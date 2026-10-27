# Funciones implementadas

| Componente | Firma / propósito | Fallos |
|---|---|---|
| RespuestaHistoricalContextService | GetContextAsync(request, alias, usuarioId, requestId) | Conserva AppResponses, 200/400 y códigos anteriores; AgentContext solo con flag |
| IAgentContextHistoricalAdapter | Enabled; AuthorizeAsync(rows, alias); AdaptAsync(dto, documents, alias, actorId) | Procedencia incompleta => partial; fallo al guardar => failed sin fuentes |
| IAgentContextEvidenceRepository | SaveAsync(record, alias); GetAsync(scope, callId, alias); DocumentAsync(id, alias); CanReadAsync(daUserId, cabinet, documentId, alias) | Transacción breve y causa preservada; permiso ambiguo denegado |
| IAgentContextSourceResolver | ResolveAsync(contextRequestId, sourceType, stableSourceId, fragmentId) | ResolvedSource(Status, Text, Truncated); source_not_found/access_denied/truncated_context |
| RespuestaHistoricalContextErrorResponseFactory | Failure(code, requestId, detail, upstreamErrors) | Proyecta causas verificables con descripciones controladas, nunca mensajes del proveedor |

Las interfaces de servicio usan ICurrentUserService dentro del alcance autenticado. El resolver es interno: no se agregó un endpoint público. Las rutas concretas y los commits están en Traspaso-Repos.md. Se reutiliza QueryOptions/DapperCrudEngine, DatabaseOperationDiagnostics y la identidad documental de SCRUM-450; sin dependencias DTO nuevas en Abstractions ni workers nuevos.
