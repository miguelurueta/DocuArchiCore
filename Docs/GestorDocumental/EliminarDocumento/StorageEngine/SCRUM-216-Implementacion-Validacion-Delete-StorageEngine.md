# SCRUM-216 - Implementación Validación Delete StorageEngine

## Actualizacion SCRUM-228 (estado vigente)

1. `DeleteSharedDocumentRule` ahora bloquea cuando existe relación compartida activa.
   - Code: `DEL-BIZ-SHARED-ACTIVE`.
2. `DeleteProductionRadicadoRule` ahora bloquea cuando existe producción+radicado activo.
   - Code: `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`.
3. Contrato de error aditivo:
   - `meta.requestId`
   - `errors[].Code`
   - `errors[].UserMessage`
4. Compensación física persistente:
   - `DEL-FS-COMPENSATION-PERSISTED`
   - `DEL-FS-COMPENSATION-FAILED`
5. Política XML índice expediente:
   - `mark_for_reconciliation`
   - evidencia técnica `DEL-FS-XML-INDEX-RECONCILE`.

## Objetivo
Implementar validación funcional previa al delete documental manteniendo el contrato HTTP actual:
- `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}?nombreGabinete={gabinete}&sourceModule={modulo}`
- requiriendo `NombreGabinete` en request para compatibilidad con documentos legacy.

## Componentes implementados

### Pipeline de restricciones
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestriction.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionPipeline.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/StorageDeleteRestrictionPipeline.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs`

### Reglas
- `.../Rules/DeleteDocumentExistsRule.cs`
- `.../Rules/DeleteAlreadyRemovedRule.cs`
- `.../Rules/DeleteSharedDocumentRule.cs`
- `.../Rules/DeleteProductionRadicadoRule.cs`
- `.../Rules/DeleteOwnershipRule.cs`
- `.../Rules/DeleteWorkflowStateRule.cs`
- `.../Rules/DeleteRadicadoInventarioRule.cs`
- `.../Rules/DeleteExpedienteStateRule.cs`
- `.../Rules/DeleteSignedDocumentRule.cs`
- `.../Rules/DeleteSignedVersionsRule.cs`
- `.../Rules/DeleteSnapshotConsistencyRule.cs`

### Modelos de dominio delete
- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteRestrictionContext.cs`
- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteSnapshot.cs`
- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteRestrictionResult.cs`
- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteRestrictionError.cs`

### Lecturas reutilizables para snapshot
- `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteLookupRepository.cs`
- Reutiliza `IReemplazoPdfDocumentLocationRepository` y `IFirmaElectronicaDocumentoService`.

## Integración use case
- `EliminarDocumentoUseCase` ahora ejecuta pipeline antes del `DELETE_NOT_IMPLEMENTED`.
- Mapping de códigos:
  - `DELETE_RUNTIME_INVALID` -> `validation`
  - `DELETE_NOT_FOUND` -> `not_found`
  - `DELETE_FORBIDDEN_OWNER` -> `forbidden`
  - `DELETE_RADICADO_INVENTORY_BLOCKED` -> `business`
  - `DELETE_RULE_EXECUTION_FAILED` -> `error`
  - demás códigos -> `business`

## Resolución de gabinete (legacy-safe)
- `NombreGabinete` es obligatorio y llega desde frontend.
- El provider valida que el gabinete exista en `system1` (`NOMBRE`) antes de intentar ubicación física.
- La existencia documental se valida contra la tabla dinámica del propio gabinete (`ID = idAlmacen`).
- `logdocuarchi` queda como fuente opcional de enriquecimiento (workflow/owner/last op), no como prerequisito.

## DI
Se registró pipeline, proveedor, reglas y repositorio de lookup en `DocuArchi.Api/Program.cs`.

## Diagramas

### 1) Casos de uso (validación delete)
```mermaid
flowchart LR
    U[Usuario/API Client] --> UC1[Solicitar eliminar documento por idAlmacen]
    UC1 --> UC2[Validar runtime del request]
    UC2 --> UC3[Resolver snapshot por idAlmacen]
    UC3 --> UC4[Evaluar reglas de restricción]
    UC4 --> UC5{Puede eliminar?}
    UC5 -- No --> UC6[Retornar bloqueo funcional con codigo]
    UC5 -- Si --> UC7[Retornar resultado validado\n(delete transaccional pendiente)]
```

### 2) Secuencia (controller -> use case -> pipeline)
```mermaid
sequenceDiagram
    participant C as DeleteDocumentoController
    participant U as EliminarDocumentoUseCase
    participant P as StorageDeleteRestrictionPipeline
    participant D as RestrictionDataProvider
    participant R as Lookup/Repos/Servicios

    C->>U: ExecuteAsync(StorageDeleteRequest)
    U->>P: EvaluateAsync(StorageDeleteRestrictionContext)
    P->>P: Validacion runtime
    alt Runtime invalido
        P-->>U: Block(DELETE_RUNTIME_INVALID)
        U-->>C: AppResponses(meta.status=validation)
    else Runtime valido
        P->>D: ResolveSnapshotAsync(idAlmacen)
        D->>R: Consultas metadata/firma/expediente
        R-->>D: Datos snapshot
        D-->>P: StorageDeleteSnapshot
        P->>P: Ejecutar reglas en orden (10..60)
        alt Regla bloquea
            P-->>U: Block(codigo funcional)
            U-->>C: AppResponses(meta.status segun codigo)
        else Sin bloqueos
            P-->>U: Allow()
            U-->>C: AppResponses business (DELETE_NOT_IMPLEMENTED)
        end
    end
```

### 3) Estados (evaluación de validaciones)
```mermaid
stateDiagram-v2
    [*] --> Recibido
    Recibido --> RuntimeInvalid: Contexto invalido
    Recibido --> RuntimeOk: Contexto valido
    RuntimeInvalid --> Bloqueado
    RuntimeOk --> Snapshot
    Snapshot --> Bloqueado: Snapshot no resuelto / regla bloquea
    Snapshot --> Reglas: Snapshot valido
    Reglas --> Bloqueado: Error funcional
    Reglas --> Permitido: Sin errores
    Bloqueado --> [*]
    Permitido --> [*]
```

### 4) Clases (núcleo del pipeline)
```mermaid
classDiagram
    class StorageDeleteRestrictionContext {
      +long IdAlmacen
      +long UsuarioId
      +string DefaultDbAlias
      +string RequestId
      +string IpAddress
      +StorageDeleteSnapshot Snapshot
    }

    class StorageDeleteSnapshot {
      +long IdAlmacen
      +string NombreGabinete
      +int Disco
      +int Carpeta
      +int Paginas
      +bool IsSignedDocument
      +int SignedVersionsCount
      +bool HasExpedienteLink
      +bool IsExpedienteClosed
      +int IdTareaWorkflow
    }

    class IStorageDeleteRestrictionPipeline {
      +EvaluateAsync(context) StorageDeleteRestrictionResult
    }

    class StorageDeleteRestrictionPipeline {
      -IReadOnlyList~IStorageDeleteRestriction~ rules
      +EvaluateAsync(context) StorageDeleteRestrictionResult
    }

    class IStorageDeleteRestriction {
      +int Order
      +string Code
      +EvaluateAsync(context) StorageDeleteRestrictionResult
    }

    class IStorageDeleteRestrictionDataProvider {
      +ResolveSnapshotAsync(context) StorageDeleteSnapshot
      +HasDeletePermission() bool
      +HasMasterSignatureDeletePermission() bool
    }

    class StorageDeleteRestrictionResult {
      +bool CanDelete
      +IReadOnlyList~StorageDeleteRestrictionError~ Errors
      +Allow()
      +Block(errors)
    }

    class StorageDeleteRestrictionError {
      +string Code
      +string Message
      +string Field
      +int Order
      +string RuleName
    }

    IStorageDeleteRestrictionPipeline <|.. StorageDeleteRestrictionPipeline
    StorageDeleteRestrictionPipeline --> IStorageDeleteRestriction
    StorageDeleteRestrictionPipeline --> StorageDeleteRestrictionContext
    IStorageDeleteRestriction --> StorageDeleteRestrictionContext
    IStorageDeleteRestriction --> StorageDeleteRestrictionResult
    IStorageDeleteRestrictionDataProvider --> StorageDeleteSnapshot
    StorageDeleteRestrictionContext --> StorageDeleteSnapshot
    StorageDeleteRestrictionResult --> StorageDeleteRestrictionError
```

## Secuencia de ejecución de validaciones (paso a paso)

1. El `DeleteDocumentoController` recibe `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}?nombreGabinete=...&sourceModule=...`.
2. Valida entrada y seguridad de borde:
   - `idAlmacen > 0`
   - `nombreGabinete` requerido
   - `sourceModule` requerido y válido (catálogo backend)
   - claim `defaulalias`
   - claim `usuarioid` (numérico y mayor a cero)
   - feature flag `DELETE_STORAGE_ENGINE_V2 = true`
3. Si pasa el borde, construye `StorageDeleteRequest` y llama `EliminarDocumentoUseCase.ExecuteAsync`.
4. El use case crea `StorageDeleteRestrictionContext` y ejecuta `IStorageDeleteRestrictionPipeline.EvaluateAsync`.
5. El pipeline valida runtime del contexto:
   - `IdAlmacen`, `UsuarioId`, `DefaultDbAlias`, `RequestId`
   - si falla: `DELETE_RUNTIME_INVALID` y termina.
6. Si runtime es válido, el pipeline evalúa reglas ordenadas por `Order` (no por orden de registro DI):
   - `Order 10` - `DELETE_NOT_FOUND` (`DeleteDocumentExistsRule`)
   - `Order 20` - `DELETE_ALREADY_REMOVED` (`DeleteAlreadyRemovedRule`)
   - `Order 25` - `DELETE_SHARED_ACTIVE` (`DeleteSharedDocumentRule`)
   - `Order 27` - `DELETE_PRODUCCION_RADICADO_RELATED` (`DeleteProductionRadicadoRule`)
   - `Order 30` - `DELETE_FORBIDDEN_OWNER` (`DeleteOwnershipRule`)
   - `Order 40` - `DELETE_WORKFLOW_BLOCKED` (`DeleteWorkflowStateRule`)
   - `Order 45` - `DELETE_RADICADO_INVENTORY_BLOCKED` (`DeleteRadicadoInventarioRule`)
   - `Order 50` - `DELETE_EXPEDIENTE_BLOCKED` (`DeleteExpedienteStateRule`)
   - `Order 55` - `DELETE_SIGNED_DOCUMENT_BLOCKED` (`DeleteSignedDocumentRule`)
   - `Order 56` - `DELETE_SIGNED_VERSIONS_BLOCKED` (`DeleteSignedVersionsRule`)
   - `Order 60` - `DELETE_SNAPSHOT_INCONSISTENT` (`DeleteSnapshotConsistencyRule`)
7. Las reglas agregan errores en un resultado acumulado (no hay fail-fast por primera regla).
8. Si hay errores, el use case mapea el primer código a `meta.status`:
   - `DELETE_RUNTIME_INVALID` -> `validation`
   - `DELETE_NOT_FOUND` -> `not_found`
   - `DELETE_FORBIDDEN_OWNER` -> `forbidden`
   - `DELETE_RULE_EXECUTION_FAILED` -> `error`
   - demás códigos -> `business`
9. El controller mapea `meta.status` a HTTP:
   - `validation` -> `400 BadRequest`
   - `forbidden` -> `403 Forbidden`
   - `not_found` -> `404 NotFound`
   - `business` -> `409 Conflict`
   - otros -> `500 InternalServerError`

## Nota funcional sobre NombreGabinete

- `NombreGabinete` entra por parámetro del endpoint (`query string`) y es obligatorio.
- Se valida contra `system1` y luego se usa para resolver ubicación del documento en la tabla dinámica del gabinete.
- `logdocuarchi` se consulta de forma opcional solo para enriquecer metadata (workflow/owner/last operation).

## DeleteDocumentExistsRule

DeleteDocumentExistsRule es la regla "puerta de entrada" del pipeline.

1. Qué es y cuándo corre

- Clase: D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteDocumentExistsRule.cs:7
- Orden: 10 (la primera regla real).
- Código de bloqueo: DELETE_NOT_FOUND.
- El pipeline siempre ordena por Order antes de ejecutar reglas: D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/StorageDeleteRestrictionPipeline.cs:24

2. Qué hace exactamente

- En EvaluateAsync(...) intenta garantizar que exista context.Snapshot.
- Línea clave: si Snapshot está nulo, llama al provider:
  context.Snapshot ??= await _dataProvider.ResolveSnapshotAsync(...)
- Si después de eso sigue nulo, bloquea con DELETE_NOT_FOUND.

3. Qué significa "existe documento" en esta regla

No es solo "existe un ID". Para esta regla, existe si el provider puede resolver un snapshot válido mínimo. Ese provider hoy valida y resuelve así:

- nombreGabinete válido y no vacío.
- gabinete existente en system1 (ExistsGabineteInSystem1Async).
- documento existente en la tabla del gabinete por ID (GetLocationByIdAsync).
- logdocuarchi es opcional, solo para enriquecer metadata.
- Referencia: D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs:48

4. Resultado funcional

- Si falla cualquier paso crítico de resolución (gabinete inválido/no existe, o no existe fila en el gabinete), el provider retorna null.
- Esta regla traduce ese null a bloqueo funcional DELETE_NOT_FOUND.
- Ese código luego se mapea a meta.status = not_found y el controller responde 404.

## DeleteAlreadyRemovedRule

DeleteAlreadyRemovedRule evita "re-eliminar" un documento que ya quedó marcado como eliminado.

- Clase y orden: D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteAlreadyRemovedRule.cs:8
- Order = 20, Code = DELETE_ALREADY_REMOVED.

Cómo funciona:

1. Si context o context.Snapshot viene null, no bloquea y retorna Allow().
2. Si hay snapshot, toma Snapshot.LastOperation.
3. Si LastOperation contiene "ELIM" (sin distinguir mayúsculas/minúsculas), interpreta que ya fue eliminado.
4. En ese caso bloquea con DELETE_ALREADY_REMOVED; si no, deja pasar.

Punto importante:

- Depende de LastOperation. Si ese dato no existe (por ejemplo, no hubo log histórico), la regla tenderá a permitir y no detectará "ya eliminado".

¿En base a qué se consulta ELIM?

Se consulta contra logdocuarchi, campo DESC_OP:

- En el lookup se trae DESC_OP AS LastOperation filtrando por id_tran = idAlmacen y gabinete = nombreGabinete:
  D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteLookupRepository.cs
- Ese valor se guarda en Snapshot.LastOperation dentro del provider:
  D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs
- DeleteAlreadyRemovedRule hace Contains("ELIM", OrdinalIgnoreCase) sobre LastOperation:
  D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteAlreadyRemovedRule.cs

O sea, no busca una columna booleana de "eliminado"; busca el texto "ELIM" dentro de la última descripción de operación.

## DeleteOwnershipRule por SourceModule

- `DeleteOwnershipRule` ahora aplica política por módulo de origen (`SourceModule`).
- Catálogo inicial permitido: `GD_PRODUCCION`.
- Para `GD_PRODUCCION`, el permiso requerido es `gd.doc.eliminar.registro` (`GA_ELIMINA_DOCUMENTOS`).
- Si el módulo es inválido/no soportado, la regla bloquea con `DELETE_FORBIDDEN_OWNER`.

## DeleteExpedienteStateRule

- `DeleteExpedienteStateRule` ya no bloquea por el solo vínculo del documento con expediente.
- Solo bloquea con `DELETE_EXPEDIENTE_BLOCKED` cuando el expediente relacionado está cerrado o inactivo.
- Criterio de cierre/inactividad: `ESTADO_EXPEDIENTE != 1` en `expediente_archivo`.
- Fuente del criterio (consistencia con reglas ya existentes en almacenamiento documental):
  - `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Expediente/ExpedienteUnidadLegacyService.cs`:
    `if (expediente.EstadoExpediente != 1) throw new InvalidOperationException("Expediente cerrado o inactivo");`
  - `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Transaction/StorageTransactionCoordinator.cs`:
    `if (expediente.EstadoExpediente != 1) throw new StorageTransactionException("Expediente cerrado o inactivo para indice electronico");`
  - Campo origen consultado desde repositorio:
    `MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/Expediente/IExpedienteLegacyRepository.cs`
    (`ESTADO_EXPEDIENTE AS EstadoExpediente`).
- Cálculo técnico:
  1. Se verifica si existe vínculo en `ra_cert_indice_expediente` (`registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL = idAlmacen`).
  2. Si hay vínculo, se obtiene `expediente_archivo_ID_EXPEDIENTE`.
  3. Se consulta `expediente_archivo.ESTADO_EXPEDIENTE`.
4. Si cualquier expediente vinculado tiene estado distinto de `1`, `Snapshot.IsExpedienteClosed = true` y la regla bloquea.

## DeleteRadicadoInventarioRule

- Orden: `45`
- Código: `DELETE_RADICADO_INVENTORY_BLOCKED`
- Regla: `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteRadicadoInventarioRule.cs`

Objetivo funcional:

- Restringir eliminación en `GD_PRODUCCION` cuando el documento está ligado a inventario con número de radicado, excepto usuario con `MASTER_ELIMINAR_REGISTRO` en el gabinete.

Flujo de evaluación:

1. Si `context` o `context.Snapshot` es `null`, permite.
2. Si `SourceModule` no es `GD_PRODUCCION`, permite (no aplica fuera del módulo objetivo).
3. Si existe relacion workflow funcional resuelta por SCRUM-238, permite para evitar ambigüedad con `DeleteWorkflowStateRule` (el bloqueo de relacion/reemplazo workflow queda en su regla dedicada).
4. Consulta `MASTER_ELIMINAR_REGISTRO` por `usuarioId + nombreGabinete`:
   - tabla `permisos_usuarios_gabinetes`.
   - si es `1`, permite.
5. Consulta `ID_INVENTARIO_DOCUMENTAL` en tabla dinámica del gabinete por `ID = idAlmacen`.
6. Si `ID_INVENTARIO_DOCUMENTAL` es `null` o `<= 0`, permite.
7. Consulta `RADICADO_DOCUMENTO` en `registro_producion_documental` por `ID_REGISTRO_PRODUCION_DOCUMENTAL = idInventario`.
8. Si `RADICADO_DOCUMENTO` tiene valor no vacío, bloquea con `DELETE_RADICADO_INVENTORY_BLOCKED`.
9. Si `RADICADO_DOCUMENTO` está vacío o no existe registro, permite.

Fuente de verdad de la validación:

- `permisos_usuarios_gabinetes.MASTER_ELIMINAR_REGISTRO`
- `<gabinete>.ID_INVENTARIO_DOCUMENTAL`
- `registro_producion_documental.RADICADO_DOCUMENTO`

Fuente descartada explícitamente para esta regla:

- `logdocuarchi` no se usa como source-of-truth de inventario/radicado.

Límite arquitectónico:

- Esta regla es read-only: no ejecuta `UPDATE`, `INSERT` ni `DELETE` durante la fase de validación.

## Permiso master de firma para delete

- Para las reglas de firma en delete (`DeleteSignedDocumentRule` y `DeleteSignedVersionsRule`), el bypass master aplica solo con:
  - `gd.firma.master.elimina.documento` (`FIR_MASTER_ELIMINA_DOCUMENTO`)
- No aplica bypass con `gd.firma.master.elimina.registro`.
- Mapeo de origen (perfil GD):
  - Columna `UTIL_FIR_MASTER_ELIMINA_DOCUMENTO` (`remit_dest_interno_perfil_produccion`) -> claim `gd.firma.master.elimina.documento`.
  - Columna `UTIL_FIR_MASTER_ELIMINA_REGISTRO_FIRMA` -> claim `gd.firma.master.elimina.registro` (no habilita bypass en delete).
- Punto de validación en delete:
  - `StorageDeleteRestrictionDataProvider.HasMasterSignatureDeletePermission()` evalúa únicamente `FIR_MASTER_ELIMINA_DOCUMENTO`.

## Flujo técnico de construcción del Snapshot

`StorageDeleteSnapshot` se construye una vez por request dentro de `StorageDeleteRestrictionDataProvider.ResolveSnapshotAsync(...)` y luego se reutiliza en todas las reglas.

Orden de resolución:

1. Validación de entrada técnica:
   - `NombreGabinete` no vacío y con formato de identificador SQL permitido.
2. Validación de existencia de gabinete:
   - `system1.NOMBRE = nombreGabinete`.
3. Validación de existencia del documento (fuente de verdad):
   - búsqueda por `ID = idAlmacen` en la tabla dinámica del gabinete.
4. Enriquecimiento opcional:
   - `logdocuarchi` para `UsuarioPropietario`, `IdTareaWorkflow`, `IdRutaWorkflow`, `LastOperation`.
5. Estado de expediente:
   - vínculo en `ra_cert_indice_expediente`.
   - consulta de `expediente_archivo.ESTADO_EXPEDIENTE`.
6. Estado de firma:
   - `IFirmaElectronicaDocumentoService.GetFirmaElectronicaDocumentoAsync(...)`.
7. Conteo de versiones firmadas:
   - `ra_cert_registro_certificado_archivo`.

Si falla un paso crítico de existencia (gabinete o documento), el snapshot retorna `null` y `DeleteDocumentExistsRule` bloquea con `DELETE_NOT_FOUND`.

## Detalle técnico de DeleteSignedDocumentRule

- Orden: `55`
- Código: `DELETE_SIGNED_DOCUMENT_BLOCKED`
- Campo observado: `Snapshot.IsSignedDocument`
- Regla: `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteSignedDocumentRule.cs`

Lógica exacta:

1. Si `Snapshot` no existe, permite.
2. Si usuario tiene bypass master de firma, permite.
3. Si `IsSignedDocument == true`, bloquea.
4. Si `IsSignedDocument == false`, permite.

Cómo se obtiene `IsSignedDocument`:

1. El provider llama `IFirmaElectronicaDocumentoService.GetFirmaElectronicaDocumentoAsync(idAlmacen, nombreGabinete, defaultDbAlias)`.
2. Si el servicio de firma responde error (`success = false`), se lanza excepción y el pipeline registra `DELETE_RULE_EXECUTION_FAILED`.
3. Si responde OK, el snapshot guarda:
   - `IsSignedDocument = (firmaResult.data?.FirmadoElectronico == true)`.

Bypass aplicado en esta regla:

- Solo con permiso `gd.firma.master.elimina.documento` (`FIR_MASTER_ELIMINA_DOCUMENTO`).
- No aplica bypass con `gd.firma.master.elimina.registro`.

Casos funcionales esperados:

1. Documento no firmado + sin bypass: permite.
2. Documento firmado + sin bypass: bloquea `DELETE_SIGNED_DOCUMENT_BLOCKED`.
3. Documento firmado + con bypass master: permite.
4. Fallo técnico consultando firma: error técnico (`DELETE_RULE_EXECUTION_FAILED`), no bloqueo funcional de negocio.

Resultado funcional:

- Documento firmado + sin bypass -> `409` (`business`) con código `DELETE_SIGNED_DOCUMENT_BLOCKED`.
- Documento firmado + con bypass -> continúa pipeline.

## Detalle técnico de DeleteSignedVersionsRule

- Orden: `56`
- Código: `DELETE_SIGNED_VERSIONS_BLOCKED`
- Campo observado: `Snapshot.SignedVersionsCount`
- Regla: `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteSignedVersionsRule.cs`

Lógica exacta:

1. Si `Snapshot` no existe, permite.
2. Si usuario tiene bypass master de firma (`gd.firma.master.elimina.documento`), permite.
3. Si `SignedVersionsCount > 1`, bloquea.
4. Caso contrario, permite.

Cómo se obtiene `SignedVersionsCount`:

1. El provider llama `CountSignedVersionsAsync(idAlmacen, nombreGabinete, defaultDbAlias)`.
2. El lookup consulta `ra_cert_registro_certificado_archivo` con filtros:
   - `id_archivo = idAlmacen`
   - `nombre_gabinete = nombreGabinete`
3. El total encontrado se asigna a `Snapshot.SignedVersionsCount`.

Objetivo funcional de la regla:

- Evitar eliminación cuando hay historial/versionamiento firmado múltiple sin privilegio master específico.

Resultado funcional:

- Si bloquea, retorna `DELETE_SIGNED_VERSIONS_BLOCKED`.
- En la API se mapea como conflicto de negocio (`409`).

## Detalle técnico de DeleteSnapshotConsistencyRule

- Orden: `60` (última regla del pipeline)
- Código: `DELETE_SNAPSHOT_INCONSISTENT`
- Regla: `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteSnapshotConsistencyRule.cs`

Qué valida exactamente:

1. Si `context` o `context.Snapshot` es `null`, no bloquea.
2. Si hay snapshot, bloquea cuando alguno de estos campos es inválido:
   - `NombreGabinete` vacío.
   - `Disco <= 0`.
   - `Carpeta <= 0`.
   - `Paginas <= 0`.

Comportamiento de bloqueo:

- Mensaje: `Snapshot inconsistente para eliminación documental`.
- Campo: `snapshot`.
- Código: `DELETE_SNAPSHOT_INCONSISTENT`.

Objetivo funcional:

- Actuar como validación de sanidad final para evitar eliminación con metadata física incompleta o inconsistente.

## Matriz de decisión (reglas críticas)

| Regla | Condición de bloqueo | Código |
|---|---|---|
| DeleteDocumentExistsRule | Snapshot no resoluble | `DELETE_NOT_FOUND` |
| DeleteAlreadyRemovedRule | `LastOperation` contiene `ELIM` | `DELETE_ALREADY_REMOVED` |
| DeleteSharedDocumentRule | No bloquea; marca estado de compartido en snapshot | `DELETE_SHARED_ACTIVE` |
| DeleteProductionRadicadoRule | No bloquea; marca estado producción/radicado en snapshot | `DELETE_PRODUCCION_RADICADO_RELATED` |
| DeleteOwnershipRule | Sin permiso requerido por `SourceModule` | `DELETE_FORBIDDEN_OWNER` |
| DeleteWorkflowStateRule | Documento en estado workflow bloqueante | `DELETE_WORKFLOW_BLOCKED` |
| DeleteRadicadoInventarioRule | Documento con inventario asociado a radicado, sin master delete | `DELETE_RADICADO_INVENTORY_BLOCKED` |
| DeleteExpedienteStateRule | `IsExpedienteClosed == true` | `DELETE_EXPEDIENTE_BLOCKED` |
| DeleteSignedDocumentRule | `IsSignedDocument == true` sin bypass | `DELETE_SIGNED_DOCUMENT_BLOCKED` |
| DeleteSignedVersionsRule | `SignedVersionsCount > 1` sin bypass | `DELETE_SIGNED_VERSIONS_BLOCKED` |
| DeleteSnapshotConsistencyRule | Inconsistencia de snapshot | `DELETE_SNAPSHOT_INCONSISTENT` |

## Extensión SCRUM-221: Ownership WORKFLOW por gabinete

### Objetivo

- Extender validación de ownership para `SourceModule=WORKFLOW` usando propietario real del documento en la tabla del gabinete, sin romper la semántica de `GD_PRODUCCION`.

### Cambios técnicos

1. `DeleteSourceModuleCatalog`:
- agrega `WORKFLOW` al catálogo oficial de source modules.

2. `DeleteOwnershipRule`:
- mantiene rama `GD_PRODUCCION` intacta.
- agrega rama `WORKFLOW` con flujo:
1. si existe relacion workflow funcional, permite en esta regla cuando owner/master aplica para evitar doble causal y deja el bloqueo de relacion/reemplazo a `DeleteWorkflowStateRule`.
2. si usuario tiene `MASTER_ELIMINAR_REGISTRO` en `permisos_usuarios_gabinetes`, permite.
3. si no es master, consulta propietario en gabinete (`USER` por `ID=idAlmacen`).
4. compara `login` claim vs propietario (trim + upper invariant).
5. si no coincide o no hay datos críticos, bloquea con `DELETE_FORBIDDEN_OWNER`.

3. `IStorageDeleteRestrictionDataProvider`:
- agrega:
  - `GetGabineteOwnerByIdAsync(...)`
  - `GetCurrentLogin()`

4. `IStorageDeleteLookupRepository`:
- agrega:
  - `GetGabineteOwnerByIdAsync(...)`

### Fuente de verdad (WORKFLOW ownership)

- `permisos_usuarios_gabinetes.MASTER_ELIMINAR_REGISTRO`
- `<gabinete>.USER` (por `ID = idAlmacen`)

No se usa `logdocuarchi` como source-of-truth para ownership en WORKFLOW.

### Prioridad de ejecución y no ambigüedad

- El pipeline mantiene orden por `Order`.
- Ownership (`Order=30`) ejecuta antes de workflow state (`Order=40`), pero la rama WORKFLOW de ownership evita doble causal cuando hay relacion workflow funcional, permitiendo pasar a la regla especifica de workflow.
- Resultado: causal de relacion workflow funcional queda centralizada en `DeleteWorkflowStateRule`.

## Extensión SCRUM-222: Permisos de eliminación por gabinete (DA_CONSULTA_LIBRE)

### Objetivo

- Soportar eliminación documental desde consulta libre DocuArchi con autorización por gabinete.
- Política legacy: `GROUP -> USER` y ausencia total de filas de permisos = `DENY`.

### Cambios aplicados

1. `DeleteSourceModuleCatalog`
- Se agrega `DA_CONSULTA_LIBRE` al whitelist de módulos.

2. Nueva regla `DeleteDocuarchiGabinetePermissionRule`
- Ruta: `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteDocuarchiGabinetePermissionRule.cs`
- `Order = 35`
- `Code = DELETE_FORBIDDEN_OWNER`
- Solo aplica cuando `SourceModule == DA_CONSULTA_LIBRE`.

3. `DeleteOwnershipRule`
- Rama explícita para `DA_CONSULTA_LIBRE` retorna `Allow` para evitar doble causal.
- Se conserva intacto el comportamiento de `GD_PRODUCCION` y `WORKFLOW`.

4. Provider y repository
- `IStorageDeleteRestrictionDataProvider` agrega:
  - `TryGetIdUsuarioDa(out long idUsuarioDa)`
  - `ResolveDocuarchiGroupIdAsync(...)`
  - `ResolveDocuarchiGabineteDeletePermissionAsync(...)`
- `IStorageDeleteLookupRepository` agrega:
  - `GetGroupGabineteDeletePermissionAsync(...)`
  - `GetUserGabineteDeletePermissionAsync(...)`
- Se reutiliza `RelacionUsuGrupR` para resolver grupo (`relacion_usu_grup`).

5. Fuente de verdad de permisos
- Grupo: `permisos_grupos_gabinetes` (`ELIMINAR_REGISTRO`, `MASTER_ELIMINAR_REGISTRO`).
- Usuario: `permisos_usuarios_gabinetes` (`ELIMINAR_REGISTRO`, `MASTER_ELIMINAR_REGISTRO`).
- Sin fila de grupo y sin fila de usuario: bloqueo explícito.

### Orden y precedencia en pipeline

- Se mantiene ejecución por `Order` ascendente.
- Nueva regla en `35`, entre ownership (`30`) y workflow (`40`).
- Resultado:
  - `GD_PRODUCCION`: conserva política existente.
  - `WORKFLOW`: conserva política existente.
  - `DA_CONSULTA_LIBRE`: autorización dedicada por permisos de gabinete.

## Extensión SCRUM-223: Validación de documento compartido (sin side effects)

### Objetivo

- Incorporar la restricción legacy de documento compartido como validación pura dentro del pipeline.
- Detectar relación en compartidos y marcar estado en snapshot, sin ejecutar actualizaciones de base de datos.

### Nueva regla

- Clase: `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteSharedDocumentRule.cs`
- `Order = 25`
- `Code = DELETE_SHARED_ACTIVE`
- Ubicación en pipeline: después de `DeleteAlreadyRemovedRule` (`20`) y antes de `DeleteOwnershipRule` (`30`).

### Fuente de verdad y resolución

1. Relación gabinete/documento:
- tabla `ra_cd_doumentos_gabinete_compartidos`
- filtros: `ID_IMAGEN = idAlmacen`, `NOMBRE_GABINETE = nombreGabinete`
- campo: `RA_CD_DOCUMENTOS_COMPARTIDOS_ID_RA_CD_DOCUMENTOS_COMPARTIDOS`

2. Registro principal compartido:
- tabla `ra_cd_documentos_compartidos`
- filtro: `ID_RA_CD_DOCUMENTOS_COMPARTIDOS = sharedRecordId`

### Comportamiento funcional

1. Sin relación en tabla de mapeo:
- la regla permite (`allow`).
- snapshot queda con:
  - `HasSharedDocumentRelation = false`
  - `SharedDocumentRecordId = 0`
  - `IsSharedDocumentRecordActive = false`

2. Con relación + principal inexistente (huérfana):
- la regla permite (`allow`).
- snapshot queda con:
  - `HasSharedDocumentRelation = true`
  - `SharedDocumentRecordId = <id>`
  - `IsSharedDocumentRecordActive = false`

3. Con relación + principal existente:
- la regla permite (`allow`).
- snapshot queda con:
  - `HasSharedDocumentRelation = true`
  - `SharedDocumentRecordId = <id>`
  - `IsSharedDocumentRecordActive = true`

### Secuencia de validación (regla compartidos)

```mermaid
sequenceDiagram
    participant P as StorageDeleteRestrictionPipeline
    participant R as DeleteSharedDocumentRule
    participant D as IStorageDeleteRestrictionDataProvider
    participant L as IStorageDeleteLookupRepository

    P->>R: EvaluateAsync(context)
    R->>D: ResolveSharedDocumentStateAsync(idAlmacen, gabinete, alias)
    D->>L: GetSharedDocumentRecordIdByImageAndGabineteAsync(...)
    alt Sin relacion
        L-->>D: null
        D-->>R: HasRelation=false
    else Con relacion
        L-->>D: sharedRecordId
        D->>L: ExistsSharedDocumentRecordAsync(sharedRecordId, alias)
        L-->>D: true/false
        D-->>R: HasRelation=true, IsActiveSharedRecord=true/false
    end
    R->>R: Enriquecer context.Snapshot
    R-->>P: Allow()
```

### Extensión de Snapshot

Se extiende `StorageDeleteSnapshot` con:

- `HasSharedDocumentRelation`
- `SharedDocumentRecordId`
- `IsSharedDocumentRecordActive`

Estos campos son informativos para reglas/etapas posteriores y no cambian por sí solos el resultado de bloqueo.

### Frontera de side effects

- En esta etapa de validación no se ejecuta:
  - `UPDATE registro_producion_documental`
  - escrituras en filesystem
  - compensaciones transaccionales

La regla únicamente evalúa y enriquece `context.Snapshot`.

### Coexistencia y no ambigüedad con reglas existentes

- `DeleteSharedDocumentRule` no reemplaza decisiones de ownership/workflow/firma/expediente.
- `DeleteWorkflowStateRule` mantiene la causal de bloqueo por relacion workflow funcional.
- `DeleteOwnershipRule` mantiene su comportamiento por módulo.
- Si una regla posterior bloquea, prevalece el flujo actual de agregación de errores del pipeline.

## Extensión SCRUM-224: Validación de producción/radicado (read-only)

### Objetivo

- Incorporar validación legacy de relación `registro_producion_documental` -> `ra_pro_relacion_rad_interno` dentro del pipeline.
- Mantener la etapa de reglas sin side effects (sin `UPDATE`).

### Nueva regla

- Clase: `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteProductionRadicadoRule.cs`
- `Order = 27`
- `Code = DELETE_PRODUCCION_RADICADO_RELATED`
- Ubicación: entre `DeleteSharedDocumentRule (25)` y `DeleteOwnershipRule (30)`.

### Comportamiento funcional

1. Si `Snapshot` es `null`, permite.
2. Consulta estado producción/radicado vía provider:
   - `GetProduccionRecordIdByDocumentoGabineteAsync(idAlmacen, gabinete, alias)`
   - `GetRadicadoByProduccionRecordIdAsync(idRegistroProduccion, alias)`
3. Enriquecer snapshot:
   - `HasProduccionRecord`
   - `ProduccionRecordId`
   - `HasRadicadoRelacion`
   - `RadicadoRelacionado`
4. Siempre retorna `allow` en esta iteración.
5. Solo si falla técnicamente la validación, bloquea con `DELETE_PRODUCCION_RADICADO_RELATED`.

### Fuente de verdad

- `registro_producion_documental`:
  - filtros: `ID_DOCUMENTO_DOCUARCHI_ALMACEN = idAlmacen`, `NOMBRE_GABINETE = nombreGabinete`
  - columna: `ID_REGISTRO_PRODUCION_DOCUMENTAL`
- `ra_pro_relacion_rad_interno`:
  - filtro: `registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL = idRegistro`
  - columna: `RADICADO`

### Reutilización y no ambigüedad

- Reutiliza componentes existentes:
  - `IStorageDeleteLookupRepository`
  - `IStorageDeleteRestrictionDataProvider`
  - `StorageDeleteSnapshot`
  - `StorageDeleteRestrictionPipeline`
- No reemplaza ni duplica causales de:
  - `DeleteOwnershipRule`
  - `DeleteWorkflowStateRule`
  - `DeleteSignedDocumentRule`
  - `DeleteSignedVersionsRule`
- Precedencia aplicada:
  - globales de integridad y estado (10, 20, 25, 27)
  - luego reglas por módulo/permisos (30, 35, 40, ...).

### Frontera de side effects

- En validación SCRUM-224 no se ejecuta:
  - `UPDATE registro_producion_documental`
  - escrituras en DB
  - mutaciones físicas de archivo
