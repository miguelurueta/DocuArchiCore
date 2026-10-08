# Diagrama — Flujo Editor Tiptap (validado)

```text
[1] Usuario inserta imagen
        │
        ▼
[2] Front → POST /api/gestor-documental/editor/guardar-imagen
        │
        │   Ticket 2
        │   API + Service + Repository:
        │   Guardar imágenes del editor Tiptap
        ▼
[3] Backend valida y guarda imagen
        │
        ├── valida claim `defaulalias`
        ├── valida archivo / MIME / tamaño
        ├── genera `image_uid`
        ├── guarda metadata / binario o storage_path
        └── genera `public_url`
        ▼
[4] Backend responde `public_url` + `image_uid`
        │
        ▼
[5] Tiptap inserta `public_url` en el HTML
        │
        ▼
[6] Usuario guarda documento
        │
        ▼
[7] Front arma request de Full Save
        │
        ├── documentId              ← null en creación; ID de resolve en actualización
        ├── templateId              ← templateDefinitionId entregado por resolve
        ├── templateVersion         ← versión entregada por resolve
        ├── documentHtml
        ├── documentTitle
        ├── statusCode
        ├── imageUids[]              (uids, luego se limpian/normalizan)
        ├── entityId                ← ej: id_Radicado
        └── contextCode             ← fijo por módulo
                                      ej: RAD_GESTION_RESPUESTA
        │
        ▼
[8] Front → POST /api/gestor-documental/editor/document/full-save
        │
        │   Valida JWT: defaulalias + usuarioid
        │   createdBy/updatedBy del body se ignoran
        │   API orquestadora Full Save atómico
        ▼
[9] Backend inicia transacción (una sola `conn` + `trans`)
        │
        ├── [9.0] Validar contexto, pertenencia y plantilla
        │         ├── update: carga documento por ID dentro de la transacción
        │         ├── exige que documentId pertenezca a contextCode + entityId
        │         ├── conserva CreatedBy y la plantilla si fue omitida
        │         └── rechaza una plantilla diferente antes de escribir
        │
        ├── [9.1] Guardar HTML del documento (repo puro)
        │         │
        │         │   Ticket 1
        │         │   Repository: GuardaEditorDocumentRepository
        │         ▼
        │         ├── INSERT/UPDATE `ra_editor_documents`
        │         └── retorna `document_id`
        │
        ├── [9.2] Resolver catálogo de contexto (lookup)
        │         │
        │         │   Ticket 8 (actualizado)
        │         │   Repository catálogo: SolicitaEditorContextDefinitionRepository
        │         ▼
        │         ├── normaliza `contextCode` (Trim + Upper)
        │         ├── busca `context_code`
        │         ├── valida que exista
        │         ├── valida `is_active = 1`
        │         └── obtiene `context_definition_id`
        │
        ├── [9.3] Guardar relación documento ↔ contexto (idempotente)
        │         │
        │         │   Ticket 8 (actualizado)
        │         │   Service/Repository: GuardaEditorDocumentContext*
        │         │   (consumido internamente por DI, NO por HTTP)
        │         ▼
        │         ├── usa `document_id`
        │         ├── usa `context_definition_id`
        │         ├── usa `entity_id`
        │         ├── evita duplicado activo (idempotencia)
        │         └── persiste en `ra_editor_document_context`
        │
        ├── [9.4] Sincronizar imágenes del documento
        │         │
        │         │   Ticket 3
        │         │   Repository: SincronizaEditorDocumentImagesRepository
        │         ▼
        │         ├── limpia `imageUids[]` (Trim + distinct + remover vacíos)
        │         ├── resuelve `image_id` desde `ra_editor_document_images` (DeletedAt IS NULL)
        │         ├── inserta relaciones nuevas
        │         ├── elimina relaciones obsoletas
        │         └── actualiza `ra_editor_document_image_links`
        │
        ├── [9.5] Validar consistencia final
        │         │
        │         │   Parte del Ticket 9
        │         ▼
        │         ├── documento guardado correctamente
        │         ├── contexto guardado correctamente
        │         ├── imágenes sincronizadas correctamente
        │         └── si algo falla → ROLLBACK
        │
        ▼
[10] COMMIT
        │
        ▼
[11] Backend responde OK + `documentId` positivo y auditoría del actor JWT
        │
        ▼
[12] Reingreso posterior del usuario (otro día / otra sesión)
        │
        ▼
[13] Front ya NO depende de recordar `documentId`
        │
        ├── contextCode = fijo por módulo
        └── entityId = tomado del proceso de negocio
        │
        ▼
[14] Front → GET /api/gestor-documental/editor/document/resolve?contextCode=RAD_GESTION_RESPUESTA&entityId=911&prefer=existing
        │
        │   API + Service + Repository:
        │   Resolver documento y metadatos de plantilla por contexto
        ▼
[15] Backend resuelve (solo lectura)
        │
        ├── normaliza `contextCode` (Trim + Upper)
        ├── `context_definition_id` desde `ra_editor_context_definitions` (activo)
        ├── `document_id` desde `ra_editor_document_context` (is_active=1)
        │     └── si múltiples activos: error funcional; no elegir uno arbitrariamente
        ├── documento desde `ra_editor_documents`
        └── imágenes activas desde links + imágenes (DeletedAt IS NULL, sin bytes)
        │
        ├── si no hay contexto activo → success=true, "Sin resultados", data=null
        └── si hay contexto pero no hay documento → error controlado (inconsistencia)
        │
        ▼
[16] Backend retorna
        │
        ├── HTML persistido
        ├── documentId
        ├── templateDefinitionId + templateVersion persistidos
        ├── metadatos del documento
        ├── contexto asociado (incluye ContextCode + EntityId + ContextDefinitionId)
        └── imágenes activas (sin `image_bytes`)
        │
        ▼
[17] Front rehidrata Tiptap con el HTML guardado
        │
        ▼
[18] Limpieza posterior de imágenes huérfanas
        │
        │   Ticket 6
        │   API + Service + Repository + Job:
        │   Eliminación lógica y limpieza de imágenes huérfanas
        ▼
[19] Job o proceso detecta
        │
        ├── imágenes sin relación activa (sin links)
        ├── con antigüedad válida (OlderThanMinutes)
        └── no marcadas previamente (DeletedAt IS NULL)
        │
        ▼
[20] Marca `deleted_at` en imágenes huérfanas (sin borrado físico en esta fase)
```


## Actualización SCRUM-413 — flujo técnico real de resolve y full-save

Convención: las cajas contienen clases y métodos implementados; los rombos textuales representan decisiones; las flechas indican llamadas reales.

```text
RESOLVE

┌──────────────────────────────────────────────────────────────────────┐
│ CLIENTE                                                              │
│ GET /api/gestor-documental/editor/document/resolve                   │
│ contextCode:string, entityId:long, idTareaWf:long=0,                 │
│ templateDefinitionId:long?=null, templateCode:string?=null,          │
│ prefer:string?=null                                                  │
└──────────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌──────────────────────────────────────────────────────────────────────┐
│ ResolveEditorDocumentController.Resolve(                             │
│   string contextCode, long entityId, long idTareaWf = 0,             │
│   long? templateDefinitionId = null, string? templateCode = null,    │
│   string? prefer = null, CancellationToken cancellationToken =       │
│   default)                                                           │
│ → Task<ActionResult<                                                 │
│     AppResponses<EditorResolveDocumentResponseDto?>>>                │
└──────────────────────────────────────────────────────────────────────┘
                              │
                              ▼
                  ¿defaulalias válido?
                    │ NO                    │ SÍ
                    ▼                       ▼
       HTTP 401                         validar contextCode,
       GD_EDITOR_ALIAS_INVALID         entityId y prefer
                                            │
                                            ▼
┌──────────────────────────────────────────────────────────────────────┐
│ IServiceResolveEditorDocument.ResolveAsync(                          │
│   long idTareaWf, string contextCode, long entityId,                 │
│   long? templateDefinitionId, string? templateCode, string? prefer,  │
│   string defaultDbAlias, string? requestId = null,                   │
│   CancellationToken cancellationToken = default)                    │
│ → Task<AppResponses<EditorResolveDocumentResponseDto?>>              │
└──────────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌──────────────────────────────────────────────────────────────────────┐
│ ISolicitaEditorContextDefinitionRepository                          │
│ .SolicitaPorContextCodeAsync(                                        │
│   string contextCode, string defaultDbAlias,                         │
│   IDbConnection? conn = null, IDbTransaction? trans = null)          │
│ → ra_editor_context_definitions                                      │
└──────────────────────────────────────────────────────────────────────┘
                              │
                              ▼
                      ¿contexto activo?
                    │ NO                    │ SÍ
                    ▼                       ▼
       HTTP 404                         CountActiveByContextAsync(...)
       GD_EDITOR_CONTEXT_NOT_FOUND          │
                                            ▼
                            ¿cuántos documentos activos?
                   ┌────────────────────────┼────────────────────────┐
                   ▼                        ▼                        ▼
               count > 1                count = 1                count = 0
                   │                        │                        │
                   ▼                        ▼                        ▼
 GD_EDITOR_MULTIPLE_DOCUMENTS    ¿prefer = existing?           flujo initial
 HTTP 409                         │ SÍ          │ NO
                                  ▼             ▼
                     SolicitaEditorDocument-   initial permitido solo si
                     ByContextAsync(...)       las reglas del contexto
                                  │             permiten múltiples
                                  ▼
┌──────────────────────────────────────────────────────────────────────┐
│ ISolicitaEditorDocumentByContextRepository                          │
│ .SolicitaEditorDocumentByContextAsync(                               │
│   long contextDefinitionId, long entityId, string defaultDbAlias,    │
│   IDbConnection? conn = null, IDbTransaction? trans = null)          │
│ → ra_editor_document_context                                        │
│ → ra_editor_documents                                               │
│ → ra_editor_document_image_links / ra_editor_document_images        │
└──────────────────────────────────────────────────────────────────────┘
                              │
                              ▼
                   ¿documentId > 0 y pareja
                   TemplateId/TemplateVersion válida?
                    │ NO                    │ SÍ
                    ▼                       ▼
 GD_EDITOR_DOCUMENT_NOT_FOUND      GetDefinitionByIdAsync(...)
 o TEMPLATE_RESOLUTION_INVALID              │
                                            ▼
┌──────────────────────────────────────────────────────────────────────┐
│ RESPUESTA existing                                                   │
│ EditorResolveDocumentResponseDto                                    │
│ Mode, ContextCode, EntityId, DocumentId:long?,                       │
│ TemplateDefinitionId:long?, TemplateVersion:int?,                   │
│ TemplateCode:string?, Html, Images, TokensResueltos                  │
└──────────────────────────────────────────────────────────────────────┘

FLUJO INITIAL

┌──────────────────────────────────────────────────────────────────────┐
│ IServiceInitialContentEditor.GetInitialContentAsync(                 │
│   long idTareaWf, string contextCode, long entityId,                 │
│   string defaultDbAlias, long? templateDefinitionId = null,          │
│   string? templateCode = null)                                       │
└──────────────────────────────────────────────────────────────────────┘
                              │
                              ▼
                    ¿contenido inicial válido?
                    │ NO                    │ SÍ
                    ▼                       ▼
 TEMPLATE_RESOLUTION_INVALID       ¿existe TemplateCode?
                                         │ SÍ          │ NO
                                         ▼             ▼
                       GetDefinitionByCodeAsync(...)   versión debe ser
                                         │             nula; una versión
                                         ▼             aislada es error
┌──────────────────────────────────────────────────────────────────────┐
│ RESPUESTA initial                                                    │
│ DocumentId = null                                                    │
│ TemplateDefinitionId y TemplateVersion = ambos positivos o ambos null│
│ Html = HtmlInicial; Images = []; TokensResueltos = valores resueltos │
└──────────────────────────────────────────────────────────────────────┘


FULL-SAVE

┌──────────────────────────────────────────────────────────────────────┐
│ CLIENTE                                                              │
│ POST /api/gestor-documental/editor/document/full-save                │
│ Body: FullSaveEditorDocumentRequestDto                               │
│ DocumentId:long?, ContextCode:string?, EntityId:long,                │
│ TemplateId:long?, TemplateVersion:int?, DocumentTitle:string?,       │
│ DocumentHtml:string?, StatusCode:string?, ImageUids:List<string>     │
│ CreatedBy/UpdatedBy: obsoletos e ignorados                           │
└──────────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌──────────────────────────────────────────────────────────────────────┐
│ FullSaveEditorDocumentController.FullSave(                           │
│   FullSaveEditorDocumentRequestDto request,                          │
│   CancellationToken cancellationToken = default)                    │
│ → Task<ActionResult<AppResponses<RaEditorDocument?>>>                │
└──────────────────────────────────────────────────────────────────────┘
                              │
                              ▼
                    ¿defaulalias válido?
                    │ NO                    │ SÍ
                    ▼                       ▼
       HTTP 401                         ¿usuarioid válido?
       GD_EDITOR_ALIAS_INVALID         │ NO             │ SÍ
                                       ▼                ▼
                           HTTP 401                    Service
                           GD_EDITOR_ACTOR_INVALID
                                                        │
                                                        ▼
┌──────────────────────────────────────────────────────────────────────┐
│ IServiceFullSaveEditorDocument.FullSaveAsync(                        │
│   FullSaveEditorDocumentRequestDto request, string defaultDbAlias,   │
│   string actor, string? requestId = null,                            │
│   CancellationToken cancellationToken = default)                    │
│ → Task<AppResponses<RaEditorDocument?>>                              │
└──────────────────────────────────────────────────────────────────────┘
                              │
                              ▼
               ¿request, HTML, contexto, entidad,
               imágenes y pareja de plantilla válidos?
                    │ NO                    │ SÍ
                    ▼                       ▼
 HTTP 400 / REQUEST_INVALID       GetOpenConnectionAsync(alias)
 o TEMPLATE_PAIR_INVALID          + BeginTransaction()
                                            │
                                            ▼
┌──────────────────────────────────────────────────────────────────────┐
│ ISolicitaEditorContextDefinitionRepository                          │
│ .SolicitaPorContextCodeAsync(contextCode, alias, conn, trans)        │
│ → ra_editor_context_definitions                                      │
└──────────────────────────────────────────────────────────────────────┘
                              │
                              ▼
                         ¿DocumentId > 0?
                    │ NO                    │ SÍ
                    ▼                       ▼
                CREACIÓN                ACTUALIZACIÓN
          CreatedBy = actor                    │
          UpdatedBy = actor                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│ ISolicitaEditorDocumentByIdRepository.SolicitaByIdAsync(             │
│   long documentId, string defaultDbAlias,                            │
│   IDbConnection? conn = null, IDbTransaction? trans = null)          │
│ → ra_editor_documents                                                │
└──────────────────────────────────────────────────────────────────────┘
                              │
                              ▼
              ¿documento existe y pertenece al contexto?
                    │ NO                    │ SÍ
                    ▼                       ▼
 ROLLBACK / DOCUMENT_NOT_FOUND     validar plantilla persistida
 o DOCUMENT_CONTEXT_MISMATCH                │
                                            ▼
                         ¿request intenta cambiar plantilla?
                              │ SÍ                  │ NO
                              ▼                     ▼
              ROLLBACK / TEMPLATE_CHANGE   conservar TemplateId,
              FORBIDDEN                    TemplateVersion y CreatedBy;
                                           UpdatedBy = actor
                                            │
                                            ▼
┌──────────────────────────────────────────────────────────────────────┐
│ IGuardaEditorDocumentRepository.GuardaEditorDocumentAsync(           │
│   GuardaEditorDocumentRequestDto request, string defaultDbAlias,     │
│   IDbConnection? conn = null, IDbTransaction? trans = null)          │
│ → INSERT/UPDATE ra_editor_documents                                  │
└──────────────────────────────────────────────────────────────────────┘
                              │
                              ▼
                       ¿DocumentId > 0?
                    │ NO                    │ SÍ
                    ▼                       ▼
 ROLLBACK / GD_EDITOR_SAVE_FAILED   ValidateContextAsync(...)
                                            │
                                            ▼
┌──────────────────────────────────────────────────────────────────────┐
│ IGuardaEditorDocumentContextRepository                              │
│ .TryGetActiveByEntityAsync(...)                                      │
│ .TryGetActiveByDocumentAndDefinitionAsync(...)                       │
│                                                                      │
│ Decisión: impedir otro documento para la entidad o que el documento  │
│ quede asociado a otra entidad cuando el catálogo no lo permite.      │
└──────────────────────────────────────────────────────────────────────┘
                              │
                              ▼
                     ¿contexto coherente?
                    │ NO                    │ SÍ
                    ▼                       ▼
 ROLLBACK / DOCUMENT_CONTEXT_MISMATCH
                                            │
                                            ▼
┌──────────────────────────────────────────────────────────────────────┐
│ IGuardaEditorDocumentContextRepository                              │
│ .GuardaEditorDocumentContextAsync(                                   │
│   long documentId, long contextDefinitionId, long entityId,          │
│   string? createdBy, string defaultDbAlias,                          │
│   IDbConnection? conn = null, IDbTransaction? trans = null)          │
│ → ra_editor_document_context                                        │
└──────────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌──────────────────────────────────────────────────────────────────────┐
│ ISincronizaEditorDocumentImagesRepository.SincronizaAsync(           │
│   long documentId, IReadOnlyCollection<string> imageUids,            │
│   string defaultDbAlias, IDbConnection? conn = null,                 │
│   IDbTransaction? trans = null)                                      │
│ → ra_editor_document_images / ra_editor_document_image_links        │
└──────────────────────────────────────────────────────────────────────┘
                              │
                              ▼
                     ¿sincronización correcta?
                    │ NO                    │ SÍ
                    ▼                       ▼
 ROLLBACK / IMAGE_SYNC_FAILED        trans.Commit()
                                            │
                                            ▼
┌──────────────────────────────────────────────────────────────────────┐
│ RESPUESTA HTTP 200                                                   │
│ AppResponses<RaEditorDocument?>                                      │
│ data.DocumentId > 0                                                  │
│ data.TemplateId / data.TemplateVersion                               │
│ data.CreatedBy = creador confiable                                   │
│ data.UpdatedBy = usuarioid actual                                    │
│ meta.Status = "ok"; meta.RequestId = requestId                       │
└──────────────────────────────────────────────────────────────────────┘
```

Reglas contractuales resultantes:

- `templateId` se toma de `templateDefinitionId` devuelto por `resolve`; nunca se asume `1`.
- `templateVersion` es devuelto por `resolve` como `int?`.
- Si no existe plantilla, ID y versión son ambos `null`.
- `createdBy` y `updatedBy` del body se ignoran; la auditoría usa el claim `usuarioid`, no `defaulalias`.
- Un `full-save` exitoso devuelve `data.documentId > 0`, que debe reutilizarse en las actualizaciones siguientes.

