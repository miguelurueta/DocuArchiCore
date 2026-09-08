# Arquitectura Final Delete StorageEngine

## Objetivo
Definir la arquitectura final del componente `EliminarDocumento` con cierre funcional, normalización de errores y trazabilidad operativa end-to-end.

## Alcance arquitectónico
1. Entrada API (`DeleteDocumentoController`) con validación de borde y contrato estable.
2. Orquestación de negocio (`EliminarDocumentoUseCase`) con pipeline de restricciones.
3. Ejecución transaccional DB (`StorageDeleteTransactionCoordinator`).
4. Ejecución física (`StorageDeletePhysicalExecutor`) y compensación persistente.
5. Salida compatible `AppResponses` (`success/message/data/meta/errors`) con extensiones aditivas.

## Flujo macro
1. API recibe request y valida `idAlmacen`, `nombreGabinete`, `sourceModule`.
2. UseCase crea `StorageDeleteRestrictionContext` y ejecuta `StorageDeleteRestrictionPipeline`.
3. El snapshot se enriquece con permisos, propietario, expediente, firma, radicado y relacion workflow funcional.
4. Si bloquea una regla, retorna respuesta controlada con código funcional.
5. Si permite, ejecuta orquestador DB+FS.
6. Si el documento principal workflow tiene sustituto, actualiza `dat_adic_tar{nombreRuta}.ID_IMAGEN` dentro de la transaccion DB.
7. Si falla fase física post-commit, ejecuta compensación y persiste evidencia.
8. Responde contrato compatible hacia frontend.

## Diagrama general detallado (componentes)
```mermaid
flowchart LR
    FE[Frontend / Workbench] --> API[DeleteDocumentoController\nDocuArchi.Api]
    API --> UC[EliminarDocumentoUseCase\nMiApp.Services]

    UC --> RP[StorageDeleteRestrictionPipeline]
    RP --> R1[DeleteDocumentExistsRule]
    RP --> R2[DeleteAlreadyRemovedRule]
    RP --> R3[DeleteOwnershipRule]
    RP --> R4[DeleteDocuarchiGabinetePermissionRule]
    RP --> R5[DeleteSharedDocumentRule]
    RP --> R6[DeleteProductionRadicadoRule]
    RP --> R7[DeleteWorkflowStateRule]
    RP --> R8[DeleteExpedienteStateRule]
    RP --> R9[DeleteSignedDocumentRule]
    RP --> R10[DeleteSignedVersionsRule]

    RP --> DP[IStorageDeleteRestrictionDataProvider]
    DP --> LR[IStorageDeleteLookupRepository\nMiApp.Repository]
    DP --> WFR[WorkflowDeleteRelationResolver]
    WFR --> WFRR[IWorkflowDeleteRelationRepository]
    LR --> DB1[(system1)]
    LR --> DB2[(gabinete dinámico)]
    LR --> DB3[(logdocuarchi)]
    LR --> DB4[(permisos_usuarios_gabinetes)]
    WFRR --> WFDB[(defaulaliaswf)]
    WFRR --> WFT[(dat_adic_tar nombreRuta)]

    UC --> ORQ[StorageDeleteOrchestrator]
    ORQ --> TX[StorageDeleteTransactionCoordinator]
    TX --> WR[Write Repositories]
    TX --> WFU[Workflow replacement update\nID_IMAGEN -> sustituto]
    WR --> DBTX[(DB Transaccional)]
    WFU --> WFT

    ORQ --> FS[StorageDeletePhysicalExecutor]
    FS --> PATH[StoragePathResolver/PhysicalPathService]
    FS --> CMP[IStorageDeleteCompensationService]
    CMP --> CR[IStorageDeleteCompensationRepository]
    CR --> DBC[(ra_log_sotorage_compensacion)]
    FS --> AUD[IStorageDeleteAuditService]

    UC --> RESP[AppResponses + AppError]
    RESP --> FE
```

## Diagrama de actividad detallado (fases y decisión)
```mermaid
flowchart TD
    A[Request DELETE] --> B{Validación borde API}
    B -- inválido --> B1[400 validation\nmeta.status=validation]
    B -- válido --> C[Build StorageDeleteRequest]

    C --> D[Execute RestrictionPipeline]
    D --> E{CanDelete}
    E -- false --> E1[Build AppResponses fail\nDeleteErrorResponseFactory]
    E1 --> Z[Respuesta controlada]

    E -- true --> F[Execute TransactionCoordinator]
    F --> G{DB Commit OK}
    G -- no --> G1[Error DB\n409/500]
    G1 --> Z

    G -- yes --> H[Execute PhysicalExecutor]
    H --> I{FS OK}
    I -- yes --> I1[Delete success\n200]
    I1 --> Z

    I -- no --> J[Execute CompensationService]
    J --> K{Evidence persisted}
    K -- yes --> K1[DEL-FS-COMPENSATION-PERSISTED\nstatus business]
    K -- no --> K2[DEL-FS-COMPENSATION-FAILED\nstatus error]
    K1 --> Z
    K2 --> Z
```

## Componentes y rutas
1. `DeleteDocumentoController`
   - Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteDocumentoController.cs`
2. `EliminarDocumentoUseCase`
   - Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/EliminarDocumentoUseCase.cs`
3. `StorageDeleteRestrictionPipeline`
   - Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/StorageDeleteRestrictionPipeline.cs`
4. `StorageDeleteTransactionCoordinator`
   - Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/StorageDeleteTransactionCoordinator.cs`
5. `IStorageDeletePhysicalExecutor`
   - Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Physical/IStorageDeletePhysicalExecutor.cs`
6. `IStorageDeleteCompensationService`
   - Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Physical/IStorageDeleteCompensationService.cs`
7. `IStorageDeleteCompensationRepository`
   - Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteCompensationRepository.cs`

## Reglas de compatibilidad
1. No cambia forma base: `success`, `message`, `data`, `meta`, `errors`.
2. Campos nuevos son aditivos: `meta.requestId`, `errors[].code`, `errors[].userMessage`.
3. Se conserva mapping HTTP por `meta.status`.

## SCRUM-258 - Boundary final de normalizacion de errores

La normalizacion de errores DELETE queda separada por capa:

| Capa | Artefacto | Responsabilidad |
|---|---|---|
| API | `DeleteDocumentoController` | Validar entrada/claims/feature flag, invocar use case y delegar mapeo HTTP. |
| API | `DeleteHttpResultMapper` | Convertir status HTTP entero a `BadRequestObjectResult`, `NotFoundObjectResult` u `ObjectResult`. |
| Services | `DeleteErrorCatalog` | Resolver codigo, `meta.status`, HTTP entero y mensajes por descriptor. |
| Services | `DeleteErrorDescriptor` | Definir contrato operativo de cada error. |
| Services | `DeleteErrorResponseFactory` | Construir `AppResponses<T?>`, sanitizar detalle tecnico y aplicar fallback seguro. |
| Services | `EliminarDocumentoUseCase` | Orquestar validacion, restricciones y transaccion; no mapear MVC. |

Contrato HTTP/MVC:

| HTTP | Resultado MVC | Ejemplos |
|---|---|---|
| `400` | `BadRequestObjectResult` | `DELETE_RUNTIME_INVALID`, `DELETE_FEATURE_DISABLED` |
| `404` | `NotFoundObjectResult` | `DELETE_NOT_FOUND`, `DELETE_RESPONSE_ATTACHMENT_NOT_FOUND` |
| `403` | `ObjectResult` con `StatusCode = 403` | `DELETE_FORBIDDEN_OWNER` |
| `409` | `ObjectResult` con `StatusCode = 409` | `DELETE_WORKFLOW_BLOCKED`, `DELETE_ALREADY_REMOVED`, `DELETE_EXPEDIENTE_BLOCKED` |
| `500` | `ObjectResult` con `StatusCode = 500` | `DELETE_DB_MUTATION_FAILED`, `DELETE_PHYSICAL_FAILED`, `DEL-INT-UNEXPECTED` |

Reglas de mensaje:

1. `response.message` es tecnico, sanitizado, con `code` y `requestId`.
2. `errors[].Message` conserva `sourceMessage` tecnico seguro si existe; si no, usa `TechnicalMessage`.
3. `errors[].UserMessage` siempre viene de `DeleteErrorDescriptor.UserMessage`.
4. `MiApp.Services/EliminarDocumento/Errors` no referencia `Microsoft.AspNetCore.Http`, `Microsoft.AspNetCore.Mvc` ni `StatusCodes.`.

## Jerarquia workflow y permisos
1. `logdocuarchi.ID_TAREA_WF` es pista historica, no bloqueo suficiente.
2. `dat_adic_tar{nombreRuta}` es la fuente funcional de relacion workflow.
3. Si hay relacion funcional y el origen no es `WORKFLOW`, se bloquea con `DELETE_WORKFLOW_BLOCKED`; desde SCRUM-239 `MASTER_ELIMINAR_REGISTRO` no anula esta regla.
4. Si el origen es `WORKFLOW`, aplica ownership/master por gabinete y la regla workflow decide si puede reemplazar.
5. Documento principal workflow sin sustituto bloquea aun dentro de `WORKFLOW`.

## Reglas transaccionales vigentes
1. Si existe vinculo productivo, `StorageDeleteTransactionCoordinator` resuelve primero la metadata necesaria y luego elimina fisicamente la fila en `registro_producion_documental`.
2. No se usa `ESTADO_ELIMINA_PRODUCION_DOCUMENTAL=1` como resultado de la API de eliminacion.
3. `ra_cert_indice_expediente` se elimina por `ID_REGISTRO_PRODUCION_DOCUMENTAL` cuando aplica.
4. Los contadores de expediente se recalculan dentro de la misma transaccion. Si `NUMERO_FOLIOS_CONTENIDOS` o `NUMERO_ELECTRONICO_CONTENIDO` quedarian negativos por datos historicos, se persisten en `0` y se registra warning tecnico.
5. Desde SCRUM-330, los contadores de disco siguen paridad legacy: `NUMERO_IMAGENES` solo se resta si el valor actual es mayor a las paginas liberadas; `NUMPAG_CARP` no se decrementa ni bloquea delete.
6. `logdocuarchi.MODULO_REGISTRO` debe recibir el modulo oficial normalizado (`DOCUARCHI`, `WORKFLOW` o `PRODUCCION`) y no el alias legacy recibido en el request.

## Política XML índice expediente
1. Estrategia final: `mark_for_reconciliation`.
2. Cuando `mutationReport.ExpedienteId` existe, se persiste evidencia técnica con código `DEL-FS-XML-INDEX-RECONCILE`.
3. La política no rompe delete funcional: si la evidencia falla, se registra warning operativo.

## SCRUM-251 - Relacion dependiente `ra_anexos_respuesta`

Delete StorageEngineV2 trata `ra_anexos_respuesta` como relacion documental dependiente del documento almacenado. Si el documento se elimina, toda fila coincidente por `id_imagen_gabinete = idAlmacen` y `nombre_gabinete = nombreGabinete` debe eliminarse dentro de la misma transaccion DB.

### Componentes

1. `IStorageDeleteWriteRepository`
   - `ResolveAnexosRespuestaByDocumentoAsync`
   - `DeleteAnexosRespuestaByDocumentoAsync`
2. `StorageDeleteTransactionCoordinator`
   - Resuelve relaciones luego de lock documento/disco.
   - Elimina relaciones antes de commit y antes de fase fisica.
3. `StorageDeleteMutationReport`
   - Expone contadores y estado de cleanup.
4. `StorageAnexoRespuestaErrorCatalog`
   - Agrega codigos de cleanup delete.

### Invariantes

1. No limpiar fuera de transaccion.
2. No limpiar despues del commit.
3. No dejar huerfanos funcionales si el delete DB confirma.
4. Rollback total ante falla de cleanup o mutacion posterior.
