# SCRUM-250 Implementacion Detallada Anexos de Respuesta

## Continuidad del contrato — SCRUM-498

La corrección de [SCRUM-498](Core/SCRUM-498-anexos-respuesta-estado-inicial/01-Resumen.md) permite anexos con padre existente, ID positivo y estado de respuesta inicial `0`, sin exigir formalización ni documento definitivo. Los estados negativos y la aprobación negativa conservan su rechazo independiente; un estado nulo conserva la compatibilidad previa. Esta precisión sustituye la equivalencia entre estado inicial e inactividad en el contrato vigente.

Los resultados y evidencias originales de este documento se conservan como historial de SCRUM-250; no representan una reejecución de SCRUM-498. Las pruebas, contratos, diagramas y resultados de la corrección tienen su propia carpeta técnica enlazada. La discrepancia H-01 de catálogo/status se caracteriza allí y no se repara implícitamente.


## Resumen funcional

Cuando el frontend almacena un documento y ademas envia `AnexoRespuesta`, el backend crea una fila en `ra_anexos_respuesta` para asociar el documento almacenado con `ra_respuesta_radicado.ID_RESPUESTA_RADICADO`.

Si `AnexoRespuesta` no se envia, StorageEngineV2 conserva el comportamiento anterior y no escribe en `ra_anexos_respuesta`.

## Flujo end-to-end

1. El frontend sube el archivo temporal por chunks.
2. El frontend completa el upload temporal.
3. El frontend llama `POST /api/gestor-documental/almacenamiento`.
4. `AlmacenamientoDocumentalController` delega al use case.
5. `AlmacenarDocumentoUseCase` construye `AlmacenarDocumentoCommand` con `AnexoRespuesta`.
6. `DocumentStorageOrchestrator` valida upload temporal, metadata fisica, identidad y paths.
7. `StorageTransactionCoordinator` abre conexion y transaccion serializable.
8. Se inserta gabinete, inventario, expediente, indice y log workflow segun opciones.
9. Si `AnexoRespuesta` existe, se valida y se inserta `ra_anexos_respuesta`.
10. La transaccion confirma con `Commit`.
11. La fase fisica copia el archivo final.
12. El upload temporal consumido se limpia con `DeleteCompletedAsync`; si la limpieza falla, se registra warning y no se rompe la respuesta exitosa.

## API

### Endpoint

```http
POST /api/gestor-documental/almacenamiento
```

### Controller

Ruta:

```text
DocuArchi.Api/Controllers/GestorDocumental/AlmacenamientoDocumental/AlmacenamientoDocumentalController.cs
```

No se modifica la ruta publica. El cambio es de contrato en el body.

## DTOs

### `AlmacenarDocumentoRequest`

Ruta:

```text
MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoRequest.cs
```

Parametro agregado:

```csharp
public AnexoRespuestaStorageDto? AnexoRespuesta { get; init; }
```

Es opcional. `null` significa flujo normal sin relacion de respuesta.

### `ExpedienteStorageDto`

Ruta:

```text
MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/ExpedienteStorageDto.cs
```

Campos expuestos al frontend:

| Campo | Uso |
|---|---|
| `IdExpediente` | Se persiste en `ID_EXPEDIENTE` si viene informado. |
| `NombreExpediente` | Se persiste en `EXPEDIENTE` si la columna existe en el gabinete. |
| `IdTipoExpediente` | Se persiste en `ID_TIPO_EXPEDIENTE` si viene informado. |
| `IdUnidadConservacion` | Se persiste en `ID_UNIDAD_CONSERVACION` si viene informado. |
| `NombreUnidadConservacion` | Se persiste en `UNIDADCONSERVA` si la columna existe en el gabinete. |
| `IdTipoUnidadConservacion` | Se persiste en `ID_TIPO_UNIDAD_CONSERVACION` si viene informado. |
| `IdTipoUnidadDocumental` | Se persiste en `ID_TIPO_UNIDAD_DOCUMENTAL` si viene informado; si no, se infiere por compatibilidad legacy. |
| `IdClaseDocumento` | Requerido solo cuando se informa expediente o unidad. |
| `ClaseDocumento` | Se persiste en `CLASEDOCUMENTO` si viene informado o resuelto. |

`Expediente` puede ser null o venir con todos sus campos null. `IdExpediente` e `IdUnidadConservacion` pueden coexistir en el mismo request.

### `AnexoRespuestaStorageDto`

Ruta:

```text
MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/AnexoRespuestaStorageDto.cs
```

Campos:

| Campo | Tipo | Uso |
|---|---|---|
| `IdRespuestaRadicado` | `long` | ID padre en `ra_respuesta_radicado`. Debe ser mayor a cero. |
| `NombreArchivo` | `string?` | Nombre original enviado por el frontend. Se persiste truncado a 120. |
| `TipoAdjunto` | `string?` | Metadata funcional no persistente. |
| `Observacion` | `string?` | Metadata funcional no persistente. |

## Modelos

### `RaAnexoRespuesta`

Ruta:

```text
MiApp.Models/Models/GestionCorrespondencia/Core/RaAnexoRespuesta.cs
```

Representa la tabla real `ra_anexos_respuesta`.

### `StorageAnexoRespuestaParentValidationRow`

Ruta:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/AnexosRespuesta/StorageAnexoRespuestaParentValidationRow.cs
```

Transporta la lectura bloqueada de `ra_respuesta_radicado` para validar existencia y estado.

### `StorageAnexoRespuestaExistingRow`

Ruta:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/AnexosRespuesta/StorageAnexoRespuestaExistingRow.cs
```

Transporta el duplicado existente en `ra_anexos_respuesta`.

### `StorageAnexoRespuestaSchemaColumnRow`

Ruta:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/AnexosRespuesta/StorageAnexoRespuestaSchemaColumnRow.cs
```

Transporta columnas de `information_schema.COLUMNS` para comparar contra la fuente de verdad.

### `StorageAnexoRespuestaMutationReport`

Ruta:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/AnexosRespuesta/StorageAnexoRespuestaMutationReport.cs
```

Campos principales:

| Campo | Significado |
|---|---|
| `RequestId` | Correlacion del request. |
| `IdRespuestaRadicado` | Respuesta padre. |
| `IdAlmacen` | Documento almacenado en gabinete. |
| `NombreGabinete` | Gabinete del documento. |
| `NombreArchivo` | Nombre original normalizado/truncado. |
| `RowsAffected` | Filas afectadas por insert. |
| `AnexoRespuestaCreated` | Indica si se creo la relacion. |
| `RollbackExecuted` | Indica rollback asociado al flujo. |
| `DuplicateDetected` | Indica duplicado detectado. |
| `MutationStep` | Paso operacional. |
| `DurationMs` | Duracion del tramo. |

## Repositorio

Ruta:

```text
MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/RespuestaRadicadoAnexoWriteRepository.cs
```

Interfaz:

```csharp
IRespuestaRadicadoAnexoWriteRepository
```

Metodos:

| Metodo | Proposito |
|---|---|
| `ValidateSourceOfTruthAsync(connection, transaction)` | Lee `information_schema.COLUMNS` para validar tabla real antes de mutar. |
| `ValidateRespuestaRadicadoAsync(idRespuestaRadicado, connection, transaction)` | Busca y bloquea la respuesta padre con `FOR UPDATE`. |
| `ExistsAnexoRespuestaAsync(idRespuestaRadicado, idAlmacen, nombreGabinete, connection, transaction)` | Busca duplicado por respuesta, documento y gabinete. |
| `InsertAnexoRespuestaAsync(...)` | Inserta solo las columnas reales de `ra_anexos_respuesta`. |

Reglas tecnicas:

- Usa `IDapperCrudEngine`.
- Usa `QueryOptions`.
- Recibe la conexion y transaccion activa.
- No usa `ExecuteAsync`, `QueryAsync`, `ExecuteScalarAsync`, SQL interpolado ni SQL concatenado.

## Servicios

### `StorageAnexoRespuestaValidator`

Ruta:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Validation/StorageAnexoRespuestaValidator.cs
```

Valida:

- `AnexoRespuesta == null` permitido.
- `IdRespuestaRadicado > 0`.
- `idAlmacen > 0`.
- `nombreGabinete` requerido y maximo 10.
- `nombreArchivo` requerido.
- caracteres invalidos y separadores de ruta en `nombreArchivo`.
- padre existente/elegible.
- source-of-truth de tabla.

El nombre de archivo largo no se rechaza solo por longitud: se trunca a 120 antes del insert.

### `TrdRulesValidator`

Ruta:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Validation/TrdRulesValidator.cs
```

Regla vigente:

- `APLICA_TRD=1` indica soporte del gabinete, no obligatoriedad de datos.
- `Trd == null` es valido.
- Si `Trd` viene, se rechazan IDs negativos.
- No se exige `IdArea`, `IdSerie` ni `IdTipoDocumento` cuando el usuario no selecciono TRD.

### `ExpedienteUnidadRulesValidator`

Ruta:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Validation/ExpedienteUnidadRulesValidator.cs
```

Regla vigente:

- `ASIGNA_UNIDAD=1` indica soporte del gabinete, no obligatoriedad de datos.
- `Expediente == null` es valido.
- `Expediente` con todos sus IDs null es valido.
- `IdExpediente` e `IdUnidadConservacion` pueden venir simultaneamente.
- Si `IdExpediente > 0`, `IdClaseDocumento > 0` es obligatorio.
- Si `IdUnidadConservacion > 0`, `IdClaseDocumento > 0` es obligatorio.
- IDs informados con valor menor o igual a cero se rechazan.

### `ExpedienteUnidadLegacyBuilder` y `ExpedienteUnidadLegacyService`

Rutas:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Expediente/ExpedienteUnidadLegacyBuilder.cs
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Expediente/ExpedienteUnidadLegacyService.cs
```

Comportamiento:

- Si no hay expediente ni unidad, el plan queda como no ejecutable.
- Si hay expediente, se actualizan los folios del expediente legacy.
- Si hay unidad, se actualizan los folios de la unidad de conservacion legacy.
- Si hay ambos, se actualizan ambos dentro de la misma transaccion.
- `IdTipoUnidadDocumental` enviado por frontend tiene prioridad; si no viene, se infiere por compatibilidad.

### `StorageAnexoRespuestaErrorCatalog`

Ruta:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Errors/StorageAnexoRespuestaErrorCatalog.cs
```

Codigos:

- `STORAGE_ANEXO_RESPUESTA_INVALID`
- `STORAGE_ANEXO_RESPUESTA_NOT_FOUND`
- `STORAGE_ANEXO_RESPUESTA_INACTIVE`
- `STORAGE_ANEXO_RESPUESTA_DUPLICATED`
- `STORAGE_ANEXO_RESPUESTA_INSERT_FAILED`
- `STORAGE_ANEXO_RESPUESTA_FK_INVALID`
- `STORAGE_ANEXO_RESPUESTA_TRANSACTION_FAILED`
- `STORAGE_ANEXO_RESPUESTA_UNEXPECTED`

### `StorageAnexoRespuestaErrorFactory`

Ruta:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Errors/StorageAnexoRespuestaErrorFactory.cs
```

Construye `AppResponses<T?>` y `StorageError` con mensajes seguros. No expone SQL, stack traces ni rutas sensibles.

### `StorageAnexoRespuestaMutationReportBuilder`

Ruta:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/AnexosRespuesta/StorageAnexoRespuestaMutationReportBuilder.cs
```

Normaliza campos y crea el reporte de mutacion.

### `StorageTransactionCoordinator`

Ruta:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Transaction/StorageTransactionCoordinator.cs
```

Integra el flujo de anexo en `TryInsertAnexoRespuestaAsync` antes del `Commit`.

Orden relevante:

1. Insert gabinete.
2. Inventario/TRD si aplica.
3. Expediente/unidad si aplica.
4. Metadata de gabinete.
5. Tipo documento.
6. Indice electronico si aplica.
7. Log workflow si aplica.
8. Validar e insertar anexo de respuesta si aplica.
9. `Commit`.

## Dependency Injection

Ruta:

```text
DocuArchi.Api/Program.cs
```

Servicios registrados:

- `IStorageAnexoRespuestaValidator`
- `IStorageAnexoRespuestaErrorFactory`
- `IStorageAnexoRespuestaMutationReportBuilder`

Repositorio registrado:

- `IRespuestaRadicadoAnexoWriteRepository`

## Rollback

| Escenario | Resultado |
|---|---|
| Payload invalido | Rollback completo. |
| Source-of-truth diferente | Rollback completo antes de insert. |
| Respuesta padre no existe | Rollback completo. |
| Respuesta padre inactiva/no elegible | Rollback completo. |
| Duplicado detectado | Rollback completo y error 409/business. |
| FK invalida | Rollback completo y error 409/business. |
| Insert falla | Rollback completo y error 500/error. |
| `AnexoRespuesta == null` | No se invoca repositorio de anexo. |

## Limpieza temporal

Cambios relacionados al flujo:

- `StorageLargeUploadService.CompleteAsync` conserva archivo final y metadata, pero limpia la carpeta `chunks`.
- `StoragePhysicalPhaseExecutor` invoca `IStorageLargeUploadService.DeleteCompletedAsync` despues de consumir exitosamente el archivo temporal.
- La limpieza fallida no convierte un almacenamiento exitoso en error; se registra warning.

## Limitaciones actuales

- Testcontainers queda omitido si Docker Desktop no esta disponible.
- E2E real requiere API local arriba, Swagger accesible, credenciales validas y fixture de respuesta padre.
- La tabla no almacena `TipoAdjunto` ni `Observacion`.

## Antecedente de diagnóstico SCRUM-330

El commit `29713b5a82ad9c07707b900118c1b1991a431e49` de MiApp.Services amplió el detalle de no elegibilidad de anexos conservando entonces `EstadoRespuesta <= 0`. SCRUM-498 corrige ese límite y el auxiliar privado; la firma pública ValidateParent y los catálogos existentes permanecen. El antecedente se registra por historial Git, no como validación ejecutada de una carga.
