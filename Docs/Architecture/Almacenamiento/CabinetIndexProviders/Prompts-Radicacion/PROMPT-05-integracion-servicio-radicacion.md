# PROMPT ARQUITECTONICO - TICKET BE

# SCRUMCORE-[ID] - INTEGRACION DEL SERVICIO RADICACION CON CABINET INDEX PROVIDERS

# ENTERPRISE FINAL - Service-Scoped Cabinet Index Resolution + Runtime Validation + No Storage Orchestration

## ROL ESPERADO

Actua como Arquitecto de Software Senior Backend .NET especialista en:

- StorageEngineV2
- Radicacion Storage Service
- StorageContext
- Cabinet Index Providers
- Dynamic Cabinets
- Runtime Validation
- Dependency Injection
- Observabilidad Enterprise
- Testing Enterprise
- Documentacion Tecnica

## CONTEXTO

Ya deben existir o quedar disponibles:

```text
PROMPT-26 implementado:
  Docs/Architecture/Almacenamiento/Tiket/PROMPT-26.md
  CabinetIndexSeed
  CabinetIndexProviderExecutionContext
  CommonContext + SpecializedPayload
  StorageContext.CabinetIndexResolution
  StorageContext.EffectiveCamposIndexacion
  FieldOwnershipPolicy

StorageCabinetIndexPolicyResolver
StorageCabinetIndexProviderResolver
RadicacionCabinetIndexProvider
CabinetIndexMergeService
ICabinetIndexValidationService
StorageCabinetIndexResolution
StorageContext.EffectiveCamposIndexacion
```

Flujo actual de almacenamiento, solo como contexto:

```text
DocumentStorageOrchestrator
  -> StorageValidationPipeline
  -> StorageDocumentMetadataAnalyzer
  -> StorageIdentityReservationCoordinator
  -> StorageTransactionCoordinator
  -> StoragePhysicalPhaseExecutor
```

Este ticket NO rediseña ni orquesta el almacenamiento completo.

Este ticket solo integra la resolucion de indices de gabinete que necesita el servicio RADICACION, dejando que el flujo de almacenamiento existente continue consumiendo el `StorageContext` ya enriquecido.

Regla de contrato:

```text
El contrato raiz de almacenamiento ya fue extendido por PROMPT-26.
Este ticket NO vuelve a extender el contrato raiz.
Este ticket solo documenta como RADICACION debe llenar CabinetIndexSeed.
```

## OBJETIVO

Integrar la resolucion de indices RADICACION en el servicio/punto de entrada especifico de RADICACION que construye el `StorageContext` para almacenar el documento.

El objetivo es enriquecer el contexto con:

```text
StorageContext.CabinetIndexResolution
StorageContext.EffectiveCamposIndexacion
```

antes de invocar el flujo de almacenamiento existente.

Flujo objetivo acotado al servicio RADICACION:

```text
RadicacionService / ApplicationService
  -> build StorageContext
  -> PolicyResolver
  -> ProviderResolver
  -> Provider.BuildAsync()
  -> Merge/EffectiveCamposIndexacion
  -> ICabinetIndexValidationService
  -> call existing storage flow with enriched StorageContext
```

El almacenamiento posterior no se modifica en este ticket.

## CONTRATO FRONTEND RADICACION

El frontend conserva el contrato actual de almacenamiento:

```text
NombreGabinete
RutaTemporalId
NombreDocumento
RequestId
Documentos
CamposIndexacion
Inventario
Trd
Expediente
Workflow
AnexoRespuesta
FullText
NumeroPaginasDeclaradas
```

RADICACION solo debe agregar `CabinetIndexSeed` cuando necesite activar la resolucion por provider:

```json
{
  "CabinetIndexSeed": {
    "SourceModule": "RADICACION",
    "ProviderKey": "RADICACION",
    "Version": "1.0.0",
    "Payload": {
      "ModoResolucion": "RespuestaRadicado",
      "IdDocumentoOrigen": 456
    }
  }
}
```

Reglas:

```text
CabinetIndexSeed es opcional.
ProviderKey es hint para PolicyResolver; no selecciona provider directamente.
Version usa semver estricto.
Payload solo contiene parametros especializados que no existan en el contrato comun.
No duplicar en Payload datos que ya existan en Inventario, Trd, Expediente, Workflow o AnexoRespuesta.
```

Ejemplo:

```text
IdRespuestaRadicado ya existe en AnexoRespuesta.
No debe repetirse en CabinetIndexSeed.Payload.

IdDocumentoOrigen no existe en el contrato comun actual.
Puede ir en CabinetIndexSeed.Payload si RADICACION lo necesita para fallback.
```

## CAMPOS REALES REQUERIDOS POR RADICACION

La integracion RADICACION debe construir el contexto del provider usando estos campos reales.

### CommonContext desde contrato actual

| Bloque | Campo | Uso | Requerido | Regla |
| --- | --- | --- | --- | --- |
| `NombreGabinete` | `NombreGabinete` | Gabinete destino para validar metadata y campos efectivos. | Si | No mover a Payload. |
| `RequestId` | `RequestId` | Trazabilidad y correlacion. | Si | Generar si llega vacio solo si el patron actual lo permite. |
| `Inventario` | `IdUsuarioGestion` | Auditoria/contexto usuario gestion. | Si el flujo actual lo exige | No duplicar en Payload. |
| `Inventario` | `IdEmpresa` | Contexto tenant/empresa. | Si el flujo actual lo exige | No duplicar en Payload. |
| `Inventario` | `Radicado` | Fallback para resolver contexto de respuesta/documento origen. | Condicional | Usar si no hay referencia mas fuerte. |
| `Inventario` | `FechaElaboracion` | Campo documental comun; no gobierna TRD. | Condicional | No usar como llave de provider. |
| `Inventario` | `SegundoNombreDocumento` | Metadato comun. | No | No usar para resolver TRD. |
| `Trd` | `IdTipoDocumento` | Tipo documental autorizado por frontend. | Si | `FrontendOwned`. |
| `Trd` | `NombreTipoDocumento` | Nombre tipo documental autorizado por frontend. | Si | `FrontendOwned`. |
| `Trd` | `IdArea`, `IdSerie`, `IdSubSerie` | Seed fallback si no hay expediente ni documento origen. | No | `ProviderOwnedWhenSourceExists`. |
| `Trd` | `NombreArea`, `NombreSerie`, `NombreSubSerie` | Seed fallback si no hay expediente ni documento origen. | No | `ProviderOwnedWhenSourceExists`. |
| `Expediente` | `IdExpediente` | Primera fuente para TRD heredable. | Condicional | Si `> 0`, tiene prioridad sobre documento origen. |
| `Expediente` | Demas campos actuales | Contexto documental comun. | No para resolver TRD | No mover a Payload. |
| `Workflow` | `IdTareaWorkflow` | Resolver documento/gabinete origen si no hay expediente. | Condicional | Entrada para `IRadicacionWorkflowDocumentoOrigenRepository`. |
| `Workflow` | `IdRutaWorkflow` | Apoya resolucion de documento/gabinete origen. | Condicional | Entrada para `IRadicacionWorkflowDocumentoOrigenRepository`. |
| `AnexoRespuesta` | `IdRespuestaRadicado` | Resolver contexto respuesta/radicado/documento origen. | Condicional | No duplicar en Payload. |
| `AnexoRespuesta` | `TipoAdjunto` | Seleccionar modo funcional si aplica. | No | Puede apoyar validacion de `ModoResolucion`. |
| `CamposIndexacion` | `ID_TIPODOCUMENTO`, `TIPODOCUMENTO` | Compatibilidad request seed. | Condicional | Deben alinearse con `Trd`. |

### SpecializedPayload RADICACION

`CabinetIndexSeed.Payload` queda acotado a estos campos:

| Campo | Tipo | Uso | Requerido | Regla |
| --- | --- | --- | --- | --- |
| `ModoResolucion` | `string` | Indica el caso funcional: `RespuestaRadicado`, `DocumentoOrigen`, `Expediente`, `SeedOnly`. | Si se envia `CabinetIndexSeed` | Debe validarse contra valores permitidos. |
| `IdDocumentoOrigen` | `long?` | Referencia explicita al documento/imagen origen cuando no pueda resolverse desde `Workflow`, `AnexoRespuesta` o `Radicado`. | Condicional | No duplicar si ya existe una referencia equivalente en CommonContext. |
| `NombreGabineteOrigen` | `string?` | Gabinete origen explicito para fallback TRD. | Solo excepcion controlada | Requiere validacion contra metadata; no aceptar nombres arbitrarios sin whitelist/catalogo. |
| `IdImagenOrigen` | `long?` | Imagen/documento origen explicito para leer TRD heredable. | Solo excepcion controlada | Si se envia junto con `NombreGabineteOrigen`, validar ambos. |

PROHIBIDO en `CabinetIndexSeed.Payload`:

```text
IdRespuestaRadicado
IdTareaWorkflow
IdRutaWorkflow
IdExpediente
IdTipoDocumento
NombreTipoDocumento
IdArea
IdSerie
IdSubSerie
NombreArea
NombreSerie
NombreSubSerie
```

porque ya existen en el contrato comun o pertenecen a ownership de TRD.

### Orden de resolucion con campos reales

```text
1. Validar Trd.IdTipoDocumento y Trd.NombreTipoDocumento desde frontend.
2. Si Expediente.IdExpediente > 0:
     usar expediente como fuente primaria.
3. Si no hay expediente:
     intentar resolver documento origen con:
       AnexoRespuesta.IdRespuestaRadicado
       Workflow.IdTareaWorkflow
       Workflow.IdRutaWorkflow
       Inventario.Radicado
       Payload.IdDocumentoOrigen si fue enviado
4. Si se obtiene NombreGabineteOrigen + IdImagenOrigen:
     leer TRD heredable desde documento origen.
5. Si no hay fuente heredable:
     usar Trd area/serie/subserie como fallback permitido.
6. Siempre conservar tipo documental desde frontend.
```

La API/backend debe construir:

```text
CabinetIndexProviderExecutionContext
  = CommonContext del contrato actual
  + SpecializedPayload de CabinetIndexSeed.Payload
```

## RESTRICCIONES CRITICAS

PROHIBIDO:

- modificar controllers;
- modificar endpoints;
- agregar propiedades raiz especificas de RADICACION al contrato de almacenamiento;
- redefinir CabinetIndexSeed;
- crear otro ProviderExecutionContext equivalente;
- duplicar datos comunes dentro de CabinetIndexSeed.Payload;
- modificar upload temporal;
- abrir transaccion durante resolucion;
- ejecutar mas de un provider;
- ejecutar `BuildAsync` dos veces;
- reintentos automaticos;
- persistir durante resolucion;
- orquestar almacenamiento fisico;
- modificar `StorageTransactionCoordinator`;
- modificar `StoragePhysicalPhaseExecutor`;
- modificar `StorageIdentityReservationCoordinator`;
- modificar `StorageDocumentMetadataAnalyzer`;
- llamar APIs externas;
- crear repositories nuevos;
- recalcular indices en `StorageTransactionCoordinator`.

OBLIGATORIO:

- provider unico;
- resolucion antes de invocar almacenamiento;
- fail-fast;
- warnings no bloqueantes;
- transporte en `StorageContext`;
- validacion antes de enviar al flujo de almacenamiento;
- no regression del flujo request-only.

## ESTRUCTURA AFECTADA

Rutas canonicas permitidas si el codigo real exige crear o ajustar archivos:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/ = NO APLICA salvo evidencia de contrato HTTP existente que obligue ajuste.
MiApp.DTOs/DTOs/<Dominio>/<Componente>/ = NO APLICA salvo contrato externo existente por PROMPT-26.
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/ = modelos internos de StorageContext, CabinetIndexSeed, resolution y effective fields.
MiApp.Services/Service/GestorDocumental/Radicacion/ = punto de entrada RADICACION que construye StorageContext.
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/ = policy resolver, provider resolver, merge y validation.
MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/ = NO APLICA salvo excepcion aprobada.
MiApp.Repository/Repositorio/Radicacion/ = NO APLICA salvo excepcion aprobada.
```

Services:

```text
MiApp.Services/Service/GestorDocumental/Radicacion/
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/
```

Modificar `DocumentStorageOrchestrator.cs` solo si el codigo actual no ofrece otro punto de extension para recibir `StorageContext.CabinetIndexResolution` y `StorageContext.EffectiveCamposIndexacion`.

Si se modifica, debe ser una adaptacion minima para consumir datos ya resueltos, no para orquestar RADICACION.

Models:

```text
StorageContext.cs
```

DI:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
Program.cs solo llamada de alto nivel
```

Tests:

```text
tests/TramiteDiasVencimiento.Tests/StorageEngine/
```

Docs:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUMCORE-[ID]-integracion-servicio-radicacion/
```

No crear documentos en raiz del repo ni documentos sueltos directamente en `Docs`.

## CONTROLLERS / API / SWAGGER

Este ticket NO debe crear controller nuevo ni endpoint nuevo.

Si durante la implementacion se detecta que es inevitable tocar API/controller, aplicar obligatoriamente:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
[ApiController]
[Authorize]
AppResponses<T>
Swagger/OpenAPI
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
```

Reglas API obligatorias si aplica:

- carpeta fisica, ruta HTTP y Swagger doc coherentes;
- no caer en `cross-cutting` por accidente;
- documentar request/response success/error;
- documentar codigos HTTP;
- documentar `AppResponses<T>`;
- `OperationFilter` si hay archivos, streams, octet-stream, multipart o headers especiales;
- no SQL en controller;
- no acceso directo a repositories/repositorios desde controller;
- delegar a service/use case.

## MANEJO DE ERRORES API

Este ticket no debe modificar el manejo HTTP si no toca API.

Si toca API critica o validacion expuesta al frontend, debe usar o extender el patron:

```text
ErrorCatalog
ErrorDescriptor
ErrorResponseFactory
Tests de catalogo
Tests de controller
Sanitizacion
```

La respuesta publica debe conservar:

```text
requestId
Code
UserMessage
```

Prohibido exponer:

```text
ex.Message crudo
stack trace
SQL
tokens
passwords
connection strings
contenido documental
SQL sensible
```

## REPOSITORIES / PERSISTENCIA

Este ticket NO debe crear repositories ni tocar persistencia.

Si por excepcion aprobada se crea o ajusta repository, debe usar obligatoriamente:

```text
DapperCrudEngine + QueryOptions
```

Reglas obligatorias si aplica:

- SQL parametrizado;
- prohibido SQL concatenado;
- prohibido agregar EF u otro ORM nuevo;
- repository sin reglas de negocio;
- repository sin `AppResponses<T>`;
- repository sin contratos HTTP;
- repository retorna modelos/resultados internos tipados;
- repository diferencia NotFound de error tecnico.

## DEPENDENCY INJECTION

Si se registra resolver, provider, merge service, validation service o integrador RADICACION nuevo, registrar DI en extension method modular:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
builder.Services.Add<Modulo>(builder.Configuration)
```

`Program.cs` solo puede recibir una llamada de alto nivel.

Las altas concretas de servicios (`AddScoped`, `AddTransient`, `AddSingleton`, `AddHostedService`) deben vivir en el extension method modular.
No declarar bindings de servicios concretos en `Program.cs`; esos bindings pertenecen al extension method modular.

## SOURCE OF TRUTH DEL SERVICIO

Antes de invocar almacenamiento desde RADICACION:

```text
StorageContext.CabinetIndexResolution
StorageContext.EffectiveCamposIndexacion
```

Regla:

```text
El servicio RADICACION resuelve y valida indices.
El flujo de almacenamiento existente consume indices ya resueltos.
Ningun coordinador posterior reconstruye indices.
```

## RUNTIME VALIDATION OBLIGATORIA

Validar:

- `StorageContext` null;
- `Command` null;
- policy null;
- policy ambigua;
- provider null;
- provider duplicado;
- options invalidas;
- `BuildAsync` devuelve null;
- resolution null;
- resolution fields null;
- resolution fields vacio;
- provider name/version vacios;
- merge devuelve null;
- effective fields vacio;
- validation result null;
- validation result inconsistente;
- warnings inconsistentes.

Errores:

```text
reutilizar Error Catalog:
CABIDX_POLICY_NOT_FOUND
CABIDX_POLICY_AMBIGUOUS
CABIDX_PROVIDER_NOT_FOUND
CABIDX_PROVIDER_DUPLICATED
CABIDX_PARAMETERS_INVALID
```

## OBSERVABILIDAD OBLIGATORIA

Logs Information:

- policy resolved;
- provider resolved;
- build executed;
- merge completed;
- validation passed.

Logs Warning:

- provider warnings;
- seed fallback used;
- optional fields missing.

Logs Error:

- policy fail;
- provider fail;
- build fail;
- merge fail;
- validation fail.

Campos minimos:

```text
requestId
usuarioId
providerName
providerVersion
cabinetName
sourceModule
fieldsResolved
warningsCount
durationMs
errorCode
metaStatus
```

Prohibido registrar:

```text
tokens
passwords
connection strings
contenido documental
SQL sensible
```

## PRUEBAS OBLIGATORIAS

Servicio RADICACION:

1. Construye `StorageContext`.
2. Ejecuta resolucion antes de invocar el flujo de almacenamiento.
3. Ejecuta `BuildAsync` una sola vez.
4. Ejecuta validation despues de merge.

Fail-fast:

5. Policy not found detiene flujo.
6. Policy ambiguous detiene flujo.
7. Provider not found detiene flujo.
8. Parameters invalid detiene flujo.
9. Validation invalid detiene flujo.

Success:

10. El flujo de almacenamiento recibe `StorageContext` enriquecido.
11. Los coordinadores posteriores consumen indices efectivos sin recalcular.
12. StorageContext transporta resolution.

Regression:

13. Controller no cambia.
14. Endpoint no cambia.
15. Upload temporal no cambia.
16. Fuente frontend/request sin provider sigue funcionando.
17. StorageTransactionCoordinator no cambia salvo adaptacion minima de consumo si ya era necesaria.
18. StoragePhysicalPhaseExecutor no cambia.

Pruebas tecnicas obligatorias:

```text
build
unit
focal
integration
service
mapping si toca DTO/Model
DI si registra servicios nuevos
repository si por excepcion toca persistencia
contract si cambia API/JSON
controller si toca API
```

Validaciones minimas:

- `dotnet build` sobre la solucion o proyecto afectado;
- unit tests de policy resolver, provider resolver, merge y validation si se tocan;
- pruebas focales del servicio RADICACION que prepara `StorageContext`;
- prueba de que `BuildAsync` se ejecuta una sola vez;
- prueba de fail-fast por policy/provider/parameters/validation;
- prueba de no regresion request-only sin provider;
- prueba de que coordinadores posteriores no recalculan indices;
- pruebas de DI si se agrega registro nuevo.

E2E:

```text
Tools/e2e-agent/
```

Este ticket integra un flujo end-to-end del servicio RADICACION hacia almacenamiento. Debe ejecutarse E2E con `Tools/e2e-agent/` cuando exista API/flujo automatizable disponible para RADICACION o almacenamiento documental.

Escenarios E2E obligatorios si existe ambiente/datos:

1. RADICACION con `CabinetIndexSeed.ProviderKey = RADICACION`.
2. RADICACION con `Trd.IdTipoDocumento` y `Trd.NombreTipoDocumento` enviados desde frontend.
3. Expediente presente: TRD heredable se resuelve desde expediente.
4. Expediente ausente y documento origen resoluble: TRD heredable se resuelve desde documento origen.
5. Sin fuente heredable: seed frontend completa faltantes permitidos.
6. `IdTipoDocumento` y `NombreTipoDocumento` se preservan desde frontend en todos los casos.
7. `StorageContext.EffectiveCamposIndexacion` llega al flujo de almacenamiento.
8. El almacenamiento finaliza sin recalcular indices en coordinadores posteriores.
9. Validation fail retorna error controlado con `Code`, `UserMessage` y `requestId`.
10. Request legacy/request-only sin provider mantiene compatibilidad.

Evidencia E2E obligatoria:

```text
comando ejecutado
ambiente usado
request JSON sanitizado
response JSON sanitizado
status HTTP
requestId
providerName
providerVersion
fieldsResolved
warningsCount
resultado final
ruta del reporte generado
```

Prohibido incluir en evidencia:

```text
tokens
passwords
connection strings
contenido documental
SQL sensible
```

Si no puede ejecutarse E2E:

- documentar motivo tecnico concreto;
- documentar brecha funcional no cubierta;
- documentar cobertura alternativa con pruebas focales e integracion;
- dejar recomendacion accionable para habilitar el escenario en `Tools/e2e-agent/`;
- no marcar el ticket como validado E2E.

## DOCUMENTACION TECNICA OBLIGATORIA

Crear:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUMCORE-[ID]-integracion-servicio-radicacion/
```

Con:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
01-Arquitectura.md
02-Diagrama-Secuencia.md
03-Diagrama-Servicio-Radicacion.md
04-Diagrama-Clases.md
04-Contratos.md
05-ADR-Integracion-Servicio.md
05-Pruebas.md
06-Observabilidad.md
07-Metadata.md
08-Changelog.md
```

Si toca API o contrato HTTP, agregar:

```text
02-Modelo-De-Requerimientos.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Los diagramas deben incluir Mermaid o representacion grafica renderizable.

Documentar funciones, parametros, retorno y errores para toda funcion nueva o modificada relevante.

Actualizar:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/02-Arquitectura.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/04-Diagrama-Clases.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/05-Diagramas-Secuencia.md
```

## CRITERIOS DE ACEPTACION

- Resolucion integrada antes de invocar almacenamiento desde RADICACION.
- Provider unico.
- `BuildAsync` una vez.
- Resolution transportada.
- Effective fields validados.
- TransactionCoordinator no se modifica para resolver ni recalcular indices.
- Controller/endpoints/upload intactos.
- Tests verdes.
- Documentacion creada.

## ENTREGABLE FINAL

Entregar:

- archivos modificados por repo;
- punto de integracion RADICACION implementado o ajustado;
- matriz de componentes invocados en el flujo;
- matriz de validaciones fail-fast;
- evidencia de `BuildAsync` una sola vez;
- evidencia de `StorageContext` enriquecido antes de almacenamiento;
- pruebas ejecutadas con comando y resultado;
- documentacion tecnica creada o actualizada;
- confirmacion de endpoints intactos;
- confirmacion de JSON publico intacto;
- confirmacion de upload temporal intacto;
- confirmacion de TransactionCoordinator/PhysicalPhaseExecutor sin recalculo de indices;
- confirmacion de SQL/persistencia intacta;
- confirmacion de DI modular si aplica;
- riesgos residuales;
- justificacion si no se ejecuta E2E.

## INSTRUCCION FINAL

Integrar la resolucion de Cabinet Index Providers solamente en el servicio RADICACION que prepara el `StorageContext`, antes de invocar el flujo de almacenamiento existente, almacenando la resolucion y los campos efectivos en `StorageContext` y garantizando que el almacenamiento posterior solo consuma datos ya resueltos y validados sin orquestar ni modificar la persistencia.
