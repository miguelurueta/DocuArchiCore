# Contrato de la base HTTP — SCRUM-431

POST /api/GestionCorrespondencia/solicitudes/contexto-documental. Autenticación Bearer existente; no-store. Tool prevista: get_solicitud_document_context; no se registra ni ejecuta un modelo de IA en esta fase.

| Campo JSON | Regla implementada |
|---|---|
| radicado | Requerido en RA/WF; puede omitirse con clave exacta de respuesta. Máximo 100 caracteres, sin controles. |
| resolutionSource | RADICACION, WORKFLOW o GESTION_RESPUESTA. Si falta con idRespuestaRadicado positivo se infiere GESTION_RESPUESTA. |
| idRespuestaRadicado | Opcional; omitido o null conserva RA/WF. Positivo hasta uint.MaxValue. Referencia exacta, sin equivalencia con tarea/aprobación. |
| tipo | Solo RA: null, entrante o saliente. |
| idRutaWorkflow | Positivo requerido en WORKFLOW; en respuesta, referencia opcional a contrastar. Prohibido en RA. |
| idTareaWorkflow | Positivo, máximo int.MaxValue por dependencia actual; rechazo explícito para valores mayores, sin truncamiento. |
| workflowAccessMode | Solo WORKFLOW; GESTION_RESPUESTA por defecto o WORKFLOW_INBOX. |
| limits | Objeto no null. maxDocuments 1..100 (20), maxFragmentsPerDocument 1..20 (5), maxCharacters 1..100000 (20000). |

Se rechazan query strings y propiedades JSON desconocidas; identidades, alias, gabinete, filtros y permisos no proceden del body. Claims comunes: usuarioid, defaulalias, IdUsuarioDa únicos. RA usa IdUsuarioRadicador; WF usa login/defaulaliaswf. Respuestas requieren además emp, permiso ra.gestion.respuesta, identidad Gestión habilitada y coincidencia de área/responsable; se verifica Workflow si la fila lo referencia. No hay bypass por administrador.

Salida: AppResponses<SolicitudDocumentalContextResponseDto>. Dentro de data se conservan agentContext (AgentContextEnvelope real agent-context-v1), documents, sourceCoverage y requestedLimits. El envelope contiene requestId, contextRequestId, contextStatus, warnings, missingData, limits.truncated y sources. Cada documento tiene stableSourceId del núcleo, sourceVersion/extractionRef/summary null, availability pending, availabilityReason PREPARED_CONTEXT_NOT_INTEGRATED y fragments vacíos. No se inventa texto, páginas ni versiones.

La base emite partial si existen documentos autorizados o no pudo completar inventario. empty solo con inventario completo sin documentos autorizados. No emite ready/stale ni ejecuta un lector preparado ficticio. El límite interno es 200 candidatos, consultando 201 para detectar exceso. Los conteos públicos corresponden a documentos autorizados evaluados, nunca al total legacy. Una referencia de origen de respuesta fuera de un listado completo produce conflicto, no empty.

| HTTP | Origen implementado |
|---|---|
| 200 | Partial o empty acreditado. |
| 400 | JSON/request, rangos, combinación de referencias o límites inválidos. |
| 401 | Challenge del middleware normalizado únicamente para esta API. |
| 403 | Claims/permiso, responsabilidad, empresa/área, ACL o revocación no acreditados. |
| 404 | Contexto no encontrado por el resolutor o la referencia de respuesta. |
| 409 | Ambigüedad, discordancia o contexto Workflow incompatible. |
| 500 | Fallo de lectura o configuración, incluido ámbito documental sin configurar. |

Los códigos reales están en SolicitudDocumentalErrorCatalog. Se conservan los códigos GD admitidos del resolutor. message es un código funcional estable en esta API nueva; errors[].Code y UserMessage distinguen mensaje de usuario; meta.RequestId y Metadata publican diagnóstico controlado disponible. Correlación igual a X-Request-Id. La cancelación abortada se propaga; no se inventa HTTP 499.

Ejecución real final aprobada: [entradas](Evidencias/E2E-Datos-Existentes/2026-12-18T04-38-35.689Z-2ddcdb/entradas-http.json), [salidas](Evidencias/E2E-Datos-Existentes/2026-12-18T04-38-35.689Z-2ddcdb/salidas-http.json) y [resultado](Evidencias/E2E-Datos-Existentes/2026-12-18T04-38-35.689Z-2ddcdb/resultado.json). Se conservan intentos anteriores fallidos como historia. [132 pruebas aprobadas](Evidencias/Continuacion-Final/resultado.json).

Gabinete e imagen de origen de respuesta pueden ser null: se acredita Workflow persistido, gabinete persistido o RA cuando faltan referencias. No se sustituyen por *_RESPUESTA. Una imagen positiva se contrasta con inventario completo.
