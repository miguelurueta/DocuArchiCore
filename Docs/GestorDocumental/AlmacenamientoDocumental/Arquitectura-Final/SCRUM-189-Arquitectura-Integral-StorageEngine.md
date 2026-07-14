# SCRUM-189 — Arquitectura Integral StorageEngine

## 1. Contexto
- Sistema: `StorageEngineV2` para reemplazo progresivo de función VB `Almacenamiento`.
- Patrón objetivo: `Controller -> UseCase -> Orchestrator/Engine -> Validation -> Transaction -> Physical/XML -> Compensation`.
- Feature flag: `StorageEngineV2` (API).
- Repos de implementación:
  - `DocuArchi.Api`
  - `MiApp.Services`
  - `MiApp.Repository`
  - `MiApp.Models`
  - `MiApp.DTOs`
  - `DocuArchiCore` (tests/docs/openspec)

## 2. Requisitos Funcionales
1. Validar estructura de request, documentos y reglas por tipo de almacenamiento.
2. Resolver metadata física (`tamaño`, `formato`, `páginas`) antes de persistencia.
3. Leer e integrar preindex (`.txt` / `.xmls`) para flujos batch.
4. Reservar identidad documental (`PROXID`) con bloqueo transaccional.
5. Actualizar cuota de disco/carpeta (`disco_detalle`, `NUMPAG_CARP`) preservando semantica legacy por paginas acumuladas.
6. Insertar inventario documental cuando `system1.INVENTARIO_DOCUMENTAL = 1`.
7. Ejecutar reglas expediente/unidad y actualizar folios.
8. Insertar índice electrónico (`ra_cert_indice_expediente`) y actualizar XML índice cuando aplique.
9. Persistir log workflow (`logdocuarchi`) cuando `IdTareaWorkflow > 0`.
10. Escribir archivos físicos DIG/FXL y aplicar compensación en fallos post-commit.
11. Ejecutar compensación DB post-fallo físico para revertir efectos lógicos persistidos.
12. Asociar opcionalmente el documento almacenado con `ra_respuesta_radicado` mediante `ra_anexos_respuesta` cuando el request incluya `AnexoRespuesta`.
13. Limpiar temporales consumidos después de almacenamiento físico exitoso y limpiar `chunks` después de `CompleteAsync`.
14. Resolver opcionalmente indices de gabinete mediante `CabinetIndexSeed` y providers configurables sin crecer el contrato raiz por modulo.

## 3. Requisitos No Funcionales
- Consistencia transaccional DB: `IsolationLevel.Serializable`.
- Control de concurrencia y colisiones de identidad.
- Observabilidad por `requestId`, fase, duración y errores.
- Trazabilidad de decisiones legacy vs C#.
- Seguridad de rutas (resolución segura y control de traversal).

## 4. Restricciones Técnicas y de Negocio
- No tocar función VB legacy; referencia solo para paridad.
- No usar datos productivos en pruebas.
- Tablas dinámicas de gabinete deben respetar metadata real.
- Las opciones de `system1` gobiernan reglas (sin defaults falsos en diseño final).
- Desde SCRUM-331, la rotación de carpeta fisica no usa una constante unica hardcodeada: `StorageEngine:FolderPolicy` define `MaxPaginasPorCarpeta`, `MaxNumeroCarpeta` y `WarnNumeroCarpetaDesde`.
- La semantica legacy se conserva: `NUMPAG_CARP` representa paginas acumuladas en la carpeta activa y la rotacion usa operador `>`; una suma exactamente igual al maximo no rota.

## 5. Arquitectura Lógica
## Capa API
- `AlmacenamientoDocumentalController`
  - valida claims/feature flag
  - resuelve IP (`IIpHelper`)
  - delega en UseCase

## Capa Aplicación
- `AlmacenarDocumentoUseCase`
  - valida parámetros base
  - construye `StorageContext`
  - maneja `AppResponses` y traducción de excepciones
  - transporta `AnexoRespuesta` hacia el comando transaccional cuando el frontend lo envía
  - transporta `CabinetIndexSeed` hacia el comando/contexto cuando el frontend lo envía
  - traduce errores SCRUM-250 (`STORAGE_ANEXO_RESPUESTA_*`) a respuestas seguras

## Capa Engine/Orquestación
- `DocumentStorageOrchestrator`
  - coordina pipeline (actualmente con evolución incremental)
  - ejecuta `CabinetIndexResolutionPoint` antes de validacion, metadata, identidad y transaccion
  - invoca analizador físico cuando está cableado
  - ejecuta compensación DB al capturar `StoragePhysicalException` post-commit
  - conserva compatibilidad cuando `AnexoRespuesta` es `null`

## Capa Cabinet Index Providers
- `CabinetIndexResolutionPoint`
  - si `CabinetIndexSeed` no viene, construye `EffectiveCamposIndexacion` desde `CamposIndexacion`
  - si `CabinetIndexSeed` viene, valida envelope, resuelve policy, provider y `BuildAsync`
  - aplica `FieldOwnershipPolicy`
  - llena `StorageContext.CabinetIndexResolution` y `StorageContext.EffectiveCamposIndexacion`
- `StorageCabinetIndexProviderPolicyCatalog`
  - lee `StorageCabinetIndexProviders:Providers`
  - valida `ProviderKey + ProviderVersion`
  - define payload permitido/prohibido y ownership
- `StorageCabinetIndexPolicyResolver`
  - no contiene providers hardcodeados
  - delega en el catalogo configurable
- `StorageCabinetIndexProviderResolver`
  - resuelve exactamente un `IStorageCabinetIndexProvider` registrado en DI

## Capa Validación
- `StorageValidationPipeline` + validadores:
  - estructura request
  - reglas básicas
  - preindex
  - campos obligatorios gabinete
  - opciones/trd/expediente/unidad

## Capa Transaccional
- `StorageTransactionCoordinator`
  - reserva identidad (`IStorageIdentityAllocator`)
  - lock/update cuota disco
  - inserta inventario (opcional)
  - ejecuta expediente/unidad (opcional)
  - inserta workflow log (opcional)
  - valida e inserta `ra_anexos_respuesta` antes del commit cuando `AnexoRespuesta` existe
  - hace rollback completo ante payload invalido, schema mismatch, padre no encontrado/inactivo, duplicado, FK invalida o fallo de insert

## Capa Politica de Identidad y Carpetas
- `StorageIdentityPolicy`
  - calcula `PROXID`, `NUMCARP` y `NUMPAG_CARP` a partir del estado bloqueado de `system1`
  - usa `StorageFolderPolicyOptions` para resolver el maximo de paginas por carpeta
  - conserva default tecnico legacy `230` cuando no existe configuracion
  - permite valor operativo recomendado `700` por `StorageEngine:FolderPolicy:MaxPaginasPorCarpeta`
  - bloquea la generacion de carpeta mayor que `MaxNumeroCarpeta` (`99999` por default)
- `StorageIdentityAllocator`
  - mantiene la policy pura sin efectos secundarios de logging
  - emite warning estructurado cuando `NewFolder >= WarnNumeroCarpetaDesde`
  - registra solo campos operacionales: `requestId`, `usuarioId`, `nombreGabinete`, `disco`, carpeta anterior/nueva, paginas del documento y umbrales configurados
- `StorageFolderPolicyOptions`
  - vive en `MiApp.Models`
  - valida que `MaxPaginasPorCarpeta >= 230`, `MaxNumeroCarpeta > 0`, `WarnNumeroCarpetaDesde > 0` y `WarnNumeroCarpetaDesde < MaxNumeroCarpeta`
  - se registra desde `AddStorageEngine` en `StorageServiceCollectionExtensions`, no directamente en `Program.cs`

## Capa Física/XML
- `StoragePhysicalPhaseExecutor`
- `StoragePhysicalPathService`
- `StorageFileWriter`
- `StorageXmlWriter`
- `StorageCompensationManager`
  - después de copia física exitosa, limpia la sesión temporal completada consumida con `DeleteCompletedAsync`

## Capa Compensación DB
- `IStorageDbCompensationService` / `StorageDbCompensationService`
- `IStorageDbCompensationRepository` / `StorageDbCompensationRepository`
- modelos `StorageCompensationDbPlan`, `StorageCompensationDbResult`, `StorageCompensationDbStatus`

## Capa Repositorio
- Acceso SQL vía `IDapperCrudEngine` y repos especializados.
- `RespuestaRadicadoAnexoWriteRepository`
  - valida `information_schema.COLUMNS` para `ra_anexos_respuesta`
  - bloquea y valida `ra_respuesta_radicado`
  - valida duplicado por `IdRespuestaRadicado + IdAlmacen + NombreGabinete`
  - inserta únicamente columnas reales de `ra_anexos_respuesta`
  - recibe `IDbConnection` e `IDbTransaction` activos

## 6. Integraciones Clave
1. `API -> UseCase`: contrato `AlmacenarDocumentoRequest/Response`.
2. `UseCase -> Orchestrator`: `StorageContext`.
3. `Orchestrator -> ValidationPipeline`: resultado `StorageValidationResult`.
4. `Orchestrator -> TransactionCoordinator`: `StorageTransactionResult`.
5. `Orchestrator -> PhysicalPhaseExecutor`: estado físico y XML.
6. `TransactionCoordinator -> Repository`: locks/inserts/updates.
7. `TransactionCoordinator -> RespuestaRadicadoAnexoWriteRepository`: source-of-truth, padre, duplicado e insert de anexo.
8. `Orchestrator -> CabinetIndexResolutionPoint`: resolucion pre-validacion/pre-transaccion de indices dinamicos.
9. `CabinetIndexResolutionPoint -> PolicyCatalog/ProviderResolver`: validacion de provider configurado y ejecucion unica de `BuildAsync`.

## 7. Atomicidad y Consistencia
- DB: atomicidad fuerte en bloque transaccional `Serializable`.
- FileSystem/XML: no transaccional; se maneja compensación post-commit.
- Modelo final: consistencia eventual controlada para fase física.
- `ra_anexos_respuesta` queda dentro de la atomicidad DB: se confirma o revierte junto con gabinete, inventario, expediente, índice y workflow log.
- La limpieza temporal post-consumo ocurre después del almacenamiento físico exitoso; un fallo de limpieza se registra como warning y no convierte una operación exitosa en error.

## 8. Observabilidad
- Logs estructurados en:
  - validation start/end
  - transaction start/end
  - workflow/inventario/expediente toggles
  - rollback y compensación
- Campos base: `requestId`, `usuarioId`, `alias`, `gabinete`, `idAlmacen`, `duracionMs`.
- Para anexos de respuesta se agregan: `idRespuestaRadicado`, `nombreArchivo`, `rowsAffected`, `mutationStep`, `rollbackExecuted`, `anexoRelationCreated`, `anexoRelationDuplicated`.
- `StorageAnexoRespuestaMutationReport` queda como evidencia operacional para logs y pruebas.
- Para Cabinet Index Providers se agregan: `sourceModule`, `providerKey`, `payloadVersion`, `providerName`, `providerVersion`, `fieldsInputCount`, `providerFieldsCount`, `effectiveFieldsCount`, `ownershipConflicts`, `warningsCount`, `durationMs`.
- Para politica de carpeta SCRUM-331 se agrega warning operacional cuando la carpeta calculada alcanza el umbral configurado: `Storage folder rotation warning: folder number near limit`.

## 9. Estado de Implementación vs Prompt 2-21
- Base funcional implementada y documentada en tickets SCRUM-163..188.
- Paridad extendida y suite de auditoría/paridad iniciada en SCRUM-187.
- SCRUM-189 consolida la vista arquitectónica, auditoría integral y criterio Go/No-Go.

## 10. Cierre Arquitectónico Integrado (SCRUM-192)
- Tipo de cierre: auditoría técnica integral (sin implementación funcional nueva).
- Fuente legacy auditada: `D:\imagenesda\GestorDocumental\promp\CORE-API\Almacenamiento\funcion-almacena-consolidad.txt`.
- Resultado de auditoría: **GO CONDICIONADO**.
- Evidencia de pruebas ejecutadas: `131` total, `129` OK, `2` SKIP (Docker), `0` FAIL.

## 10.1 Evolución Post-Cierre (SCRUM-193)
- Se añadió compensación lógica DB post-fallo físico en el orquestador.
- Se incorporó trazabilidad de compensación (`OK|PARTIAL|FAILED`) y duración.
- Se mantiene invariante legacy: no revertir `system1.proxid/numcarp/NUMPAG_CARP`.
- Se conserva y relanza el error físico original como causa raíz.

## 11. Hallazgos de Cierre
- Paridad funcional crítica VB -> C# sin brechas clasificadas como `NO CUMPLE` crítico.
- Persistencia transaccional y fase física están separadas correctamente con compensación post-commit.
- Observabilidad base cumple para `requestId`, `idAlmacen` y trazas por fase.
- Brecha operativa residual: con `StorageEngineV2=false` no existe fallback legacy activo y hoy se retorna error controlado.

## 12. Condiciones para GO Pleno
1. Habilitar adapter/fallback legacy operativo para operación segura cuando `StorageEngineV2=false`.
2. Ejecutar suite de paridad completa en entorno con Docker y anexar evidencia de concurrencia e integración.

## 13. Artefactos Oficiales de Cierre SCRUM-189
- `SCRUM-189-Matriz-Paridad-StorageEngine.md`
- `SCRUM-189-Pruebas-E2E-StorageEngine.md`
- `SCRUM-189-Riesgos-Desviaciones-Aprobadas.md`
- `SCRUM-189-Go-NoGo-StorageEngine.md`
- `SCRUM-189-Metadata.md`

## 14. Evolución SCRUM-200 (Integración gabinete dinámico + índice)
- La secuencia transaccional consolidada queda:
  1. reserva identidad (`system1`),
  2. lock/update cuota (`disco_detalle`),
  3. insert gabinete dinámico,
  4. insert inventario,
  5. reglas expediente/unidad,
  6. insert índice lógico,
  7. workflow log,
  8. commit.
- `DBT` se resuelve por extensión real vía `DA_EXTENSION`.
- En índice lógico/físico se normaliza:
  - `Nombre_documento` con nombre final (`DIG...`),
  - `Tipologia_documental` homologada (sin `NA`),
  - `ruta_documento` final de almacenamiento (no temporal).

## 15. Evolución SCRUM-250 (Anexos de respuesta)

SCRUM-250 agrega una capacidad opcional al contrato de almacenamiento:

```csharp
public AnexoRespuestaStorageDto? AnexoRespuesta { get; init; }
```

Cuando esta sección viene informada:

1. `StorageTransactionCoordinator` toma el `IdAlmacen` ya reservado y el `NombreGabinete` efectivo.
2. El nombre de archivo se toma exclusivamente de `AnexoRespuesta.NombreArchivo`, enviado por el frontend.
3. El nombre se normaliza con `Trim()` y se trunca a 120 caracteres antes de persistir.
4. Se valida la tabla `ra_anexos_respuesta` contra la fuente de verdad.
5. Se valida existencia y elegibilidad de `ra_respuesta_radicado`.
6. Se valida duplicado.
7. Se inserta la relación antes del commit.

Columnas persistidas:

| Columna | Fuente |
|---|---|
| `ra_respuesta_radicado_ID_RESPUESTA_RADICADO` | `AnexoRespuesta.IdRespuestaRadicado` |
| `id_imagen_gabinete` | identidad reservada `IdAlmacen` |
| `nombre_gabinete` | gabinete efectivo del almacenamiento |
| `nombre_archivo` | nombre original enviado por frontend, truncado a 120 |

Campos no persistidos:

- `TipoAdjunto`
- `Observacion`

Estos campos son metadata funcional porque la tabla real no tiene columnas equivalentes.

Regla corregida de metadata de gabinete:

- `APLICA_TRD=1` y `ASIGNA_UNIDAD=1` se interpretan como soporte del gabinete, no como obligatoriedad de datos del frontend.
- `Trd` puede ser null o venir con valores parciales; solo se rechazan IDs informados inválidos.
- `Expediente` puede ser null o venir con IDs null.
- `IdExpediente` e `IdUnidadConservacion` pueden venir simultáneamente.
- `NombreExpediente` se mapea a `EXPEDIENTE`.
- `NombreUnidadConservacion` se mapea a `UNIDADCONSERVA`.
- Si se informa expediente o unidad, `IdClaseDocumento` sigue siendo obligatorio para la consistencia legacy.

La secuencia transaccional consolidada queda:

1. reserva identidad (`system1`),
2. lock/update cuota (`disco_detalle`),
3. insert gabinete dinámico,
4. insert inventario,
5. reglas expediente/unidad,
6. insert índice lógico,
7. workflow log,
8. validación e insert de `ra_anexos_respuesta` cuando aplica,
9. commit.

Errores controlados:

| Código | HTTP | `meta.status` |
|---|---:|---|
| `STORAGE_ANEXO_RESPUESTA_INVALID` | 400 | `validation` |
| `STORAGE_ANEXO_RESPUESTA_NOT_FOUND` | 404 | `business` |
| `STORAGE_ANEXO_RESPUESTA_INACTIVE` | 409 | `business` |
| `STORAGE_ANEXO_RESPUESTA_DUPLICATED` | 409 | `business` |
| `STORAGE_ANEXO_RESPUESTA_FK_INVALID` | 409 | `business` |
| `STORAGE_ANEXO_RESPUESTA_INSERT_FAILED` | 500 | `error` |
| `STORAGE_ANEXO_RESPUESTA_TRANSACTION_FAILED` | 500 | `error` |
| `STORAGE_ANEXO_RESPUESTA_UNEXPECTED` | 500 | `error` |

## 16. Evolución SCRUM-331 (Politica configurable de paginas por carpeta)

SCRUM-331 actualiza la arquitectura de reserva de identidad sin cambiar contrato API ni flujo frontend. El cambio se limita a la politica de calculo de carpeta y a su observabilidad.

Configuracion operativa:

```json
{
  "StorageEngine": {
    "FolderPolicy": {
      "MaxPaginasPorCarpeta": 700,
      "MaxNumeroCarpeta": 99999,
      "WarnNumeroCarpetaDesde": 90000
    }
  }
}
```

Regla final:

```text
rotar = current.NumPagCarp + numeroPaginasDocumento > MaxPaginasPorCarpeta
newFolder = rotar ? current.NumCarp + 1 : current.NumCarp
newFolderPages = rotar ? numeroPaginasDocumento : current.NumPagCarp + numeroPaginasDocumento
```

Restricciones cerradas:

- No se cambia a conteo de archivos.
- No se cambia `>` por `>=`.
- No se genera carpeta `100000`.
- No se modifica delete ni se recalcula historico de `NUMPAG_CARP`.
- Sin configuracion, el comportamiento legacy sigue en `230`.
