# Contratos y límites SCRUM-434

La API existente es POST /api/GestionCorrespondencia/solicitudes/contexto-documental. Conserva AppResponses<SolicitudDocumentalContextResponseDto>, su catálogo HTTP y la consulta de metadata. SCRUM-434 registra un adaptador interno; no conecta esa lectura al Controller. La integración de la tool/API preparada corresponde a SCRUM-435.

## Entrada vigente

| Campo JSON | Regla funcional existente |
|---|---|
| resolutionSource | RADICACION, WORKFLOW o GESTION_RESPUESTA; se normaliza trim/upper. Si está ausente y hay idRespuestaRadicado positivo se infiere GESTION_RESPUESTA. |
| radicado | Referencia requerida salvo respuesta explícita resoluble; el servidor acredita coherencia y pertenencia. |
| tipo | Solo RADICACION admite entrante/saliente o null. |
| idRutaWorkflow / idTareaWorkflow | WORKFLOW exige ambos positivos; tarea representable por el resolutor existente. En respuesta pueden aportar el contexto WF sin consultar los campos históricos descartados. |
| workflowAccessMode | En WORKFLOW null usa GESTION_RESPUESTA, o modo admitido del catálogo; RADICACION y GESTION_RESPUESTA exigen null. |
| idRespuestaRadicado | Opcional. Si se aporta, se acredita responsable/área/empresa/permiso y coherencia con radicado. |
| limits.maxDocuments | 1..100; valor predeterminado del DTO vigente. |
| limits.maxFragmentsPerDocument | 1..20. |
| limits.maxCharacters | 1..100000, presupuesto global de unidades UTF-16. |

El DTO rechaza miembros JSON no reconocidos. Se rechaza query string. Actor, alias, scope, gabinete, permiso, versión y extracción no se aceptan como concesión desde el body.

## Lectura interna nueva

ISolicitudDocumentalExtractionService.LeerReferenciasPreparadasAsync(entrada, actor, requestId, cancelacion) devuelve SolicitudDocumentalContextResponseDto. La correlación interna admite A-Z/a-z/0-9, dos puntos, guion y guion bajo, longitud 1..120. El requestId no es una referencia documental. El invocador debe proporcionar el principal autenticado del servidor.

El resultado incluye agentContext, documents, sourceCoverage y requestedLimits. Cada documento conserva stableSourceId/sourceVersion/extractionRef, availability/reason, summary null y fragments. Cada fragmento conserva fragmentId y page nullable, con text sanitizado y limitado. sources usa sourceType solicitud, esos mismos IDs y el contextRequestId de esta respuesta. El presupuesto interno máximo es 4000 tokens estimados: techo por fragmento de caracteres Unicode/4, sumado globalmente; no es un tokenizer ni garantiza el coste de un modelo IA.

La API actual devuelve fragments vacíos y PREPARED_CONTEXT_NOT_INTEGRATED cuando corresponde; no se puede obtener la salida preparada mediante esta ruta todavía. Las E2E invocan el nuevo servicio real dentro del frame .NET reutilizado y registran publicPreparedHttpEndpointIntegrated=false.

## Errores identificados en código

| Capa/código | Resultado implementado |
|---|---|
| SOL_CTX_INVALID_REQUEST y GD_DOCUMENT_CONTEXT_INVALID_REQUEST/SOURCE_INVALID | HTTP existente 400. |
| SOL_CTX_UNAUTHORIZED | HTTP existente 401. |
| SOL_CTX_FORBIDDEN / GD_DOCUMENT_CONTEXT_FORBIDDEN | HTTP existente 403. |
| SOL_CTX_NOT_FOUND / GD_DOCUMENT_CONTEXT_NOT_FOUND | HTTP existente 404. |
| SOL_CTX_AMBIGUOUS / REFERENCE_CONFLICT y GD_DOCUMENT_CONTEXT_AMBIGUOUS/WORKFLOW_MISMATCH | HTTP existente 409. |
| GD_DOCUMENT_CONTEXT_CONFIGURATION_INVALID, GD_LISTA_DOCUMENTOS_QUERY_ERROR u otro error no catalogado | HTTP existente 500, código normalizado cuando corresponde. |
| STORAGE_PROCESSING_PREPARED_REFERENCE_INVALID | Excepción interna: referencia duplicada/ajena, archivo, job, artefacto, conjunto o página incompatibles. |
| STORAGE_PROCESSING_PREPARED_STALE | Excepción interna: resultado o intención no coincide con versión/extracción esperadas. |
| STORAGE_PROCESSING_PREPARED_ARTIFACT_MISSING | Excepción interna: dispatch/job o artefacto plain_text único no acreditable; faltan fragmentos. |
| STORAGE_PROCESSING_OBSERVATION_CONFLICT | Excepción interna: observación persistida cambia durante lectura. |
| SOLICITUD_INDEXACION_INVENTARIO_CAMBIO / SOLICITUD_CONTEXTO_REVISION_CONFLICTO | Excepción interna: se descarta toda la salida por inventario/revisión concurrentes. |
| SOLICITUD_INDEXACION_CORRELACION_INVALIDA / STORAGE_PROCESSING_SCOPE_MISSING / IDENTITY_CONFLICT | Excepción interna por correlación o identidad/ámbito no acreditados. |
| STORAGE_PROCESSING_PREPARED_READ_FAILED / SOL_CTX_READ_FAILED | Excepción interna segura con InnerException original cuando está disponible. |

No se inventa un HTTP para excepciones de un adaptador que aún no está conectado al Controller. La integración futura deberá reutilizar la frontera y probar su serialización real. La fábrica existente conserva errors[].Code/UserMessage, meta.RequestId y diagnóstico permitido. La nueva lectura conserva la causa de un resultado fallido, incluyendo TechnicalCode controlado cuando no hay excepción; no publica TechnicalDetail crudo.

Entradas/salidas ejecutadas, sin ejemplos inventados, en [07-Pruebas.md](07-Pruebas.md). Las copias publicables ocultan contenido documental y credenciales; la salida completa permanece en la ruta local privada registrada por cada corrida.
