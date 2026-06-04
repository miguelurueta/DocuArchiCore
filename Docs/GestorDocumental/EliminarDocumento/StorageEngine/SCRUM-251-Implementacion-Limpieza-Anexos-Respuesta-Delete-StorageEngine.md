## SCRUM-251 - Implementacion tecnica: limpieza de anexos respuesta

### Identificacion

- Jira: `SCRUM-251`
- OpenSpec change: `openspec/changes/scrum-251-implementacion-eliminacion-anexos-elimin`
- Alcance funcional: eliminar relaciones dependientes en `ra_anexos_respuesta` cuando Delete StorageEngineV2 elimina el documento de almacenamiento.
- Endpoint existente: `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}?nombreGabinete={nombreGabinete}&sourceModule={sourceModule}`
- Sin cambio de contrato de entrada del endpoint.

### Problema

Delete StorageEngineV2 ya eliminaba el documento en gabinete dinamico y actualizaba contadores, inventario, expediente/unidad, workflow y `logdocuarchi`. SCRUM-251 cierra la brecha donde una fila de `ra_anexos_respuesta` podia quedar apuntando a un documento ya eliminado.

La relacion dependiente se identifica por:

```text
ra_anexos_respuesta.id_imagen_gabinete = idAlmacen
ra_anexos_respuesta.nombre_gabinete = nombreGabinete
```

`nombre_archivo` se conserva como metadato de observabilidad. Valores nulos o fuera de longitud se registran como warning y no bloquean la limpieza porque no forman parte de la llave funcional.

### Rutas modificadas

Repositorio raiz:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore
```

| Ruta | Cambio |
| --- | --- |
| `tests/TramiteDiasVencimiento.Tests/StorageDeleteWriteRepositoryTests.cs` | Pruebas unitarias del repositorio para resolver/eliminar `ra_anexos_respuesta`, validaciones de entrada, conexion y transaccion. |
| `tests/TramiteDiasVencimiento.Tests/StorageDeleteTransactionCoordinatorTests.cs` | Pruebas del coordinador para exito sin filas, una fila, multiples filas, rollback por resolver/delete/mismatch/inconsistencia, validacion temprana de snapshot invalido y no exposicion de trazas tecnicas. |
| `Tools/e2e-agent/fixtures/scrum-251-delete-anexo-respuesta-workflow-9926.inputs.json` | Fixture E2E inicial. Termino bloqueado por ownership `DELETE_FORBIDDEN_OWNER`. |
| `Tools/e2e-agent/fixtures/scrum-251-delete-anexo-respuesta-workflow-9931.inputs.json` | Fixture E2E exitoso para `idAlmacen=9931`, `nombreGabinete=Correspo`, `sourceModule=WORKFLOW`. |
| `openspec/changes/scrum-251-implementacion-eliminacion-anexos-elimin/proposal.md` | Propuesta SCRUM-251. |
| `openspec/changes/scrum-251-implementacion-eliminacion-anexos-elimin/design.md` | Diseno tecnico y decisiones. |
| `openspec/changes/scrum-251-implementacion-eliminacion-anexos-elimin/specs/jira-scrum-251/spec.md` | Requisitos OpenSpec. |
| `openspec/changes/scrum-251-implementacion-eliminacion-anexos-elimin/tasks.md` | Checklist de implementacion y evidencia. |
| `openspec/changes/scrum-251-implementacion-eliminacion-anexos-elimin/final-report.md` | Reporte de cierre tecnico, pruebas, E2E y riesgos residuales. |

Repositorios hermanos impactados:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services
```

| Ruta | Cambio |
| --- | --- |
| `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteMutationReport.cs` | Nuevos campos del reporte de mutacion para anexos respuesta y rollback. |
| `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteWriteRepository.cs` | Nuevos metodos transaccionales para resolver y eliminar `ra_anexos_respuesta` usando `DapperCrudEngine` y `QueryOptions`. |
| `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Errors/StorageAnexoRespuestaErrorCatalog.cs` | Codigos catalogados de error/control para anexos respuesta. |
| `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/StorageDeleteTransactionCoordinator.cs` | Integracion de la limpieza dentro de la transaccion DB, rollback, reportes y logs. |

### Modelo agregado

Archivo:

```text
MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteWriteRepository.cs
```

Modelo local agregado al final del archivo:

```csharp
public sealed class StorageDeleteAnexoRespuestaRow
{
    public long IdAnexoRespuesta { get; init; }
    public long IdRespuestaRadicado { get; init; }
    public long IdImagenGabinete { get; init; }
    public string? NombreGabinete { get; init; }
    public string? NombreArchivo { get; init; }
}
```

Representa la fila resuelta desde `ra_anexos_respuesta` antes de ejecutar la eliminacion fisica de la relacion.

### Repositorio de escritura

Archivo:

```text
MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteWriteRepository.cs
```

Metodos agregados al contrato:

```csharp
Task<IReadOnlyCollection<StorageDeleteAnexoRespuestaRow>> ResolveAnexosRespuestaByDocumentoAsync(
    string nombreGabinete,
    long idAlmacen,
    IDbConnection connection,
    IDbTransaction transaction);

Task<int> DeleteAnexosRespuestaByDocumentoAsync(
    string nombreGabinete,
    long idAlmacen,
    IDbConnection connection,
    IDbTransaction transaction);
```

Detalle de implementacion:

- Usa `DapperCrudEngine`.
- Usa `QueryOptions`; no usa SQL interpolado, concatenado, `ExecuteAsync` directo ni `QueryAsync` directo.
- Tabla objetivo: `ra_anexos_respuesta`.
- Filtros:
  - `id_imagen_gabinete = idAlmacen`
  - `nombre_gabinete = nombreGabinete.Trim()`
- Ambos metodos reciben la misma `IDbConnection` y `IDbTransaction` abierta por `StorageDeleteTransactionCoordinator`.
- Ambos metodos envuelven fallos tecnicos en `try/catch`, registran `LogError` con `idAlmacen` y `nombreGabinete`, y relanzan una excepcion generica para que el coordinador la mapee al catalogo sin exponer stack trace en respuesta.
- Valida:
  - `idAlmacen > 0`
  - `nombreGabinete` no nulo/vacio
  - `connection` no nula y abierta
  - `transaction` no nula

### Reporte de mutacion

Archivo:

```text
MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteMutationReport.cs
```

Campos agregados o confirmados:

| Campo | Uso |
| --- | --- |
| `ResponseAttachmentRowsFound` | Cantidad de filas `ra_anexos_respuesta` resueltas antes del delete. |
| `ResponseAttachmentRowsDeleted` | Cantidad de filas eliminadas. |
| `ResponseAttachmentCleanupExecuted` | Indica que la fase de cleanup fue evaluada. |
| `ResponseAttachmentCleanupFailed` | Indica fallo controlado en resolver/delete/mismatch/inconsistencia. |
| `RollbackExecuted` | Indica si se ejecuto rollback antes de responder. |
| `RowsAffected["delete_response_attachments"]` | Conteo normalizado en el diccionario de filas afectadas. |

### Catalogo de errores

Archivo:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Errors/StorageAnexoRespuestaErrorCatalog.cs
```

Codigos agregados:

| Codigo | Uso |
| --- | --- |
| `DELETE_RESPONSE_ATTACHMENT_NOT_FOUND` | No hay filas dependientes. No bloquea el delete; se reporta como `0/0`. |
| `DELETE_RESPONSE_ATTACHMENT_INCONSISTENT` | La fila resuelta no coincide con la fuente de verdad o tiene identificadores invalidos. Bloquea y hace rollback. |
| `DELETE_RESPONSE_ATTACHMENT_DUPLICATED` | Hay multiples filas coincidentes. Se eliminan todas y se registra warning. |
| `DELETE_RESPONSE_ATTACHMENT_CLEANUP_FAILED` | Fallo tecnico o mismatch de filas eliminadas. Bloquea y hace rollback. |

### Coordinador transaccional

Archivo:

```text
MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/StorageDeleteTransactionCoordinator.cs
```

Orden transaccional final:

```text
Validate context/snapshot
Open DA connection
Begin Serializable transaction
Lock document
Lock disk
Resolve ra_anexos_respuesta
Validate resolved response attachment rows
Delete document from gabinete
Update disk counters
Delete ra_anexos_respuesta
Clean inventory / indice electronico
Update expediente or unidad
Update workflow replacement when applies
Insert logdocuarchi
Commit DB transaction
Start physical delete phase outside DB transaction
```

Puntos clave:

- La limpieza de `ra_anexos_respuesta` ocurre antes del `Commit`.
- La eliminacion fisica solo inicia despues del commit DB.
- Si falla resolver, delete, mismatch o inconsistencia, se ejecuta rollback y se retorna un codigo catalogado.
- Si hay multiples filas coincidentes, no se bloquea: se eliminan todas y se registra warning.
- Si no hay filas coincidentes, no se bloquea: se reporta `found=0`, `deleted=0`.
- Se agrego validacion temprana para `Snapshot.IdAlmacen <= 0` y `Snapshot.NombreGabinete` vacio antes de abrir conexion.

### Validaciones de inconsistencia

Una fila resuelta desde `ra_anexos_respuesta` se considera inconsistente si:

- `IdAnexoRespuesta <= 0`
- `IdRespuestaRadicado <= 0`
- `IdImagenGabinete != idAlmacen`
- `NombreGabinete` no coincide con `nombreGabinete` normalizado

En cualquiera de esos casos:

```text
rollback = true
code = DELETE_RESPONSE_ATTACHMENT_INCONSISTENT
DbCommitSuccess = false
ReadyForPhysicalPhase = false
```

### Observabilidad agregada

Archivo:

```text
MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/StorageDeleteTransactionCoordinator.cs
```

Campos incluidos en logs cuando estan disponibles:

- `requestId`
- `usuarioId`
- `idAlmacen`
- `nombreGabinete`
- `idRespuestaRadicado`
- `attachmentRowsFound`
- `attachmentRowsDeleted`
- `attachmentCleanupExecuted`
- `attachmentCleanupFailed`
- `rollbackExecuted`
- `durationMs`

Campos no agregados porque el contexto actual no los expone:

- `correlationId`
- `transactionId`
- `storageOperationId`

### Pruebas unitarias

Archivo:

```text
tests/TramiteDiasVencimiento.Tests/StorageDeleteWriteRepositoryTests.cs
```

Cobertura:

- Resolver usa `ra_anexos_respuesta`.
- Resolver filtra por `id_imagen_gabinete` y `nombre_gabinete`.
- Resolver usa la conexion y transaccion compartidas.
- Delete usa `ra_anexos_respuesta`.
- Delete filtra por `id_imagen_gabinete` y `nombre_gabinete`.
- Delete retorna filas afectadas reales.
- Validaciones de `idAlmacen`, `nombreGabinete`, conexion y transaccion.
- Logging de fallos tecnicos en resolver/delete de anexos respuesta.

Archivo:

```text
tests/TramiteDiasVencimiento.Tests/StorageDeleteTransactionCoordinatorTests.cs
```

Cobertura:

- Exito sin filas `ra_anexos_respuesta`.
- Exito con una fila.
- Exito con multiples filas y warning.
- Rollback si resolver lanza excepcion.
- Rollback si delete lanza excepcion.
- Rollback si filas eliminadas no coinciden con filas resueltas.
- Rollback si la fila resuelta es inconsistente.
- Falla antes de mutacion si `Snapshot.IdAlmacen` es invalido.
- Falla antes de mutacion si `Snapshot.NombreGabinete` es invalido.
- No expone stack trace ni mensaje tecnico en respuesta.

Comando ejecutado:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "StorageDeleteWriteRepositoryTests|StorageDeleteTransactionCoordinatorTests"
```

Resultado:

```text
Passed: 29/29
```

Prueba ampliada ejecutada previamente:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~Delete|FullyQualifiedName~StorageDelete"
```

Resultado:

```text
Passed: 145/145
```

### Evidencia E2E local

Agente:

```text
Tools/e2e-agent
```

Fixture bloqueado por ownership:

```text
Tools/e2e-agent/fixtures/scrum-251-delete-anexo-respuesta-workflow-9926.inputs.json
```

Datos:

```text
idAlmacen=9926
nombreGabinete=Correspo
sourceModule=WORKFLOW
```

Resultado:

```text
HTTP 403
code = DELETE_FORBIDDEN_OWNER
cleanup no alcanzado
```

Reporte:

```text
Tools/e2e-agent/reports/api-e2e-auto-20260604T124557Z-eliminar-documento/api-e2e-auto-20260604T124557Z.summary.json
```

Fixture exitoso:

```text
Tools/e2e-agent/fixtures/scrum-251-delete-anexo-respuesta-workflow-9931.inputs.json
```

Datos:

```text
idAlmacen=9931
nombreGabinete=Correspo
sourceModule=WORKFLOW
```

Comando:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target eliminar-documento --input-file Tools/e2e-agent/fixtures/scrum-251-delete-anexo-respuesta-workflow-9931.inputs.json --allow-mutations --allow-destructive
```

Resultado:

```text
HTTP 200
DELETE_DB_OK
DELETE_PHYSICAL_OK
```

Evidencia de logs:

```text
requestId=3911f1b7b20c4f36892b62c984c7ece0
usuarioId=141
idAlmacen=9931
nombreGabinete=Correspo
idRespuestaRadicado=640
attachmentRowsFound=1
attachmentRowsDeleted=1
attachmentCleanupExecuted=True
attachmentCleanupFailed=False
DB commit completed before physical phase
```

Reporte:

```text
Tools/e2e-agent/reports/api-e2e-auto-20260604T124810Z-eliminar-documento/api-e2e-auto-20260604T124810Z.summary.json
```

### Validacion OpenSpec

Comando:

```powershell
openspec.cmd validate scrum-251-implementacion-eliminacion-anexos-elimin
```

Resultado:

```text
Change 'scrum-251-implementacion-eliminacion-anexos-elimin' is valid
```

Progreso actual:

```text
202/221 tareas completadas
19 tareas pendientes
```

Pendientes principales:

- Integracion Testcontainers bloqueada localmente por Docker Desktop Linux engine no disponible.
- Rollback E2E forzado no ejecutado.
- `correlationId`, `transactionId` y `storageOperationId` no agregados porque el contexto actual no los expone.
- Publish/PR no ejecutado hasta aceptar, omitir o completar tareas restantes.

### Documentacion relacionada

Tambien se actualizaron referencias SCRUM-251 en:

```text
Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-Implementacion-Detallada-Delete-StorageEngine.md
Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-Integracion-Frontend-Delete-StorageEngine.md
Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/01-Arquitectura-Final-Delete-StorageEngine.md
Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/02-Diagrama-Secuencia-Delete.md
Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/03-Diagrama-Clases-Delete.md
Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/04-Diagrama-Estados-Delete.md
Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/05-Matriz-Reglas-Prioridad-NoAmbiguedad.md
Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/06-Catalogo-Codigos-Error-Delete.md
Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/07-Observabilidad-Trazabilidad-Delete.md
Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/08-Pruebas-Criterios-Cierre-Delete.md
Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/09-Runbook-Soporte-Delete.md
Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/10-ADR-Delete-StorageEngine.md
```
