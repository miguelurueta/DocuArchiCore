# PROMPT ARQUITECTONICO - TICKET BE

# SCRUMCORE-[ID] - RADICACIONCABINETINDEXPROVIDER

# ENTERPRISE FINAL - TRD Priority + Frontend Document Type Authority + Provider Resolution

## ROL ESPERADO

Actua como Arquitecto de Software Senior Backend .NET especialista en:

- StorageEngineV2
- Cabinet Index Providers
- Radicacion
- Dynamic Cabinets
- Dynamic Indexes
- Runtime Validation
- Clean Architecture
- Observabilidad Enterprise
- Testing Enterprise
- Documentacion Tecnica

## CONTEXTO

Ya deben existir o quedar disponibles por tickets previos:

```text
IStorageCabinetIndexProvider
StorageCabinetIndexResolution
RequestIndexSeed
RequestTrdSeed
IRadicacionCabinetIndexSourceRepository
IStorageGabineteMetadataProvider
StorageCabinetIndexProviderOptionsValidationService
```

Este ticket implementa el provider RADICACION.

No integra todavia el servicio RADICACION ni el punto de resolucion que invoca almacenamiento; ese trabajo pertenece al ticket de integracion acotada del servicio.

## OBJETIVO

Implementar:

```text
RadicacionCabinetIndexProvider
```

para construir una `StorageCabinetIndexResolution` aplicando la prioridad oficial:

```text
1. Expediente relacionado para TRD heredable.
2. Documento/radicado origen si no existe expediente.
3. Seed frontend para completar faltantes permitidos.
4. IdTipoDocumento y NombreTipoDocumento siempre desde frontend.
```

## RESTRICCIONES CRITICAS

PROHIBIDO:

- modificar controllers;
- modificar endpoints;
- modificar upload temporal;
- abrir transacciones;
- persistir;
- llamar APIs externas;
- crear repositories nuevos si ya existen los del ticket anterior;
- consultar SQL directamente desde el provider;
- ejecutar mas de un provider;
- ejecutar `BuildAsync` recursivamente;
- pisar `IdTipoDocumento`;
- pisar `NombreTipoDocumento`.

OBLIGATORIO:

- provider unico para RADICACION;
- fail-fast en configuracion invalida;
- warnings no bloqueantes cuando fuente opcional falte;
- trazabilidad de fuente por campo;
- tests de prioridad;
- documentacion por ticket.

## ESTRUCTURA AFECTADA

Rutas canonicas permitidas si el codigo real exige crear o ajustar archivos:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/ = NO APLICA salvo evidencia de contrato HTTP existente que obligue ajuste.
MiApp.DTOs/DTOs/<Dominio>/<Componente>/ = NO APLICA salvo contrato externo existente.
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/ = modelos internos de provider, resolucion, diagnosticos y warnings.
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/ = provider RADICACION, validacion runtime y composicion de resolucion.
MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/ = NO APLICA salvo que falte contrato del ticket anterior.
MiApp.Repository/Repositorio/Radicacion/ = NO APLICA salvo que falte contrato del ticket anterior.
```

Services:

```text
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/
```

Models:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/
```

DI:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
Program.cs solo llamada de alto nivel
```

Tests:

```text
tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/
```

Docs:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUMCORE-[ID]-radicacion-provider-prioridad-trd/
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

Este ticket NO debe crear repositories ni tocar persistencia. El provider debe consumir contratos ya existentes del ticket anterior.

Si por excepcion aprobada se crea o ajusta repository, debe usar obligatoriamente:

```text
DapperCrudEngine + QueryOptions
```

Reglas obligatorias si aplica:

- SQL parametrizado;
- validacion explicita de metadata antes de tabla dinamica;
- prohibido SQL concatenado;
- prohibido agregar EF u otro ORM nuevo;
- repository sin reglas de negocio;
- repository sin `AppResponses<T>`;
- repository sin contratos HTTP;
- repository retorna modelos/resultados internos tipados;
- repository diferencia NotFound de error tecnico.

## DEPENDENCY INJECTION

Si se registra el provider RADICACION o un servicio auxiliar nuevo, registrar DI en extension method modular:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
builder.Services.Add<Modulo>(builder.Configuration)
```

`Program.cs` solo puede recibir una llamada de alto nivel.

Las altas concretas de servicios (`AddScoped`, `AddTransient`, `AddSingleton`, `AddHostedService`) deben vivir en el extension method modular.
No declarar bindings de servicios concretos en `Program.cs`; esos bindings pertenecen al extension method modular.

## FLUJO OFICIAL DEL PROVIDER

```text
BuildAsync(context, seed)
  -> validate context
  -> validate RADICACION options
  -> validate frontend-owned document type seed
  -> try expediente source
      -> if found: use expediente TRD heredable
  -> if expediente not found:
      -> try documento origen source
      -> if found: use documento origen TRD heredable
  -> apply seed fallback for allowed empty fields
  -> force document type from frontend seed
  -> build StorageCabinetIndexResolution
  -> return resolution with warnings
```

## CAMPOS GOBERNADOS

Provider puede resolver:

```text
ID_AREA
ID_SERIE
ID_SUB_SERIE
NOMBREAREA
NOMBRESERIE
NOMBRESUBSERIE
```

Provider debe conservar desde frontend:

```text
ID_TIPODOCUMENTO
TIPODOCUMENTO
NombreTipoDocumento
IdTipoDocumento
```

Si documento origen trae:

```text
ID_TIPODOCUMENTO != seed.IdTipoDocumento
TIPODOCUMENTO != seed.NombreTipoDocumento
```

Resultado:

```text
NO bloquear por defecto.
NO sobrescribir.
Registrar warning tecnico con source=documento_origen_ignored_document_type.
```

## SALIDA ESPERADA

La resolucion debe incluir:

```text
ProviderName = RadicacionCabinetIndexProvider
ProviderVersion
CabinetName
SourceModule = RADICACION
Fields
Warnings
Diagnostics opcional
```

Cada field debe incluir:

```text
logicalName
physicalColumn
value
source
isRequired si aplica
ownership
```

Fuentes validas:

```text
EXPEDIENTE
DOCUMENTO_ORIGEN
REQUEST_SEED
RADICACION_PROVIDER
```

## RUNTIME VALIDATION OBLIGATORIA

Validar:

- `StorageContext` null;
- seed null;
- TRD seed null cuando document type obligatorio;
- `IdTipoDocumento <= 0`;
- `NombreTipoDocumento` vacio;
- gabinete destino vacio;
- metadata gabinete vacia;
- repository result null;
- result `Found=true` sin campos;
- fields duplicados por columna fisica;
- provider version vacia;
- source module distinto de RADICACION;
- warnings null si el contrato exige lista vacia;
- campos obligatorios sin valor despues del provider.

Errores:

```text
usar Error Catalog de Cabinet Index Providers.
no crear codigos equivalentes si ya existe uno.
```

## OBSERVABILIDAD OBLIGATORIA

Logs Information:

- provider start;
- expediente source checked;
- documento origen source checked;
- resolution built.

Logs Warning:

- expediente not found;
- documento origen not found;
- document type from documento origen ignored;
- optional field missing.

Logs Error:

- seed invalido;
- source inconsistente;
- resolution invalida.

Campos minimos:

```text
requestId
usuarioId
providerName
providerVersion
cabinetName
sourceModule
expedienteFound
documentoOrigenFound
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

1. Con expediente: area/serie/subserie vienen de expediente.
2. Con expediente: no consulta documento origen.
3. Sin expediente y con documento origen: area/serie/subserie vienen de documento origen.
4. Sin expediente ni documento origen: usa seed permitido.
5. `IdTipoDocumento` siempre queda desde frontend.
6. `NombreTipoDocumento` siempre queda desde frontend.
7. Documento origen con tipo distinto genera warning.
8. Seed sin tipo documental obligatorio falla.
9. Provider retorna warnings sin bloquear.
10. Provider no abre transaccion.
11. Provider no usa controller ni HTTP.

Pruebas tecnicas obligatorias:

```text
build
unit
focal
provider
mapping si toca DTO/Model
DI si registra provider o servicios auxiliares
repository si por excepcion toca persistencia
contract si cambia API/JSON
controller si toca API
```

Validaciones minimas:

- `dotnet build` sobre la solucion o proyecto afectado;
- unit tests de prioridad TRD;
- pruebas focales de `RadicacionCabinetIndexProvider`;
- pruebas de document type frontend-owned;
- pruebas de warnings no bloqueantes;
- pruebas de runtime validation;
- pruebas de DI si se agrega registro nuevo.

E2E:

```text
Tools/e2e-agent/
```

No ejecutar E2E si el cambio se limita al provider interno sin endpoint nuevo ni flujo funcional end-to-end. Si se toca API, StorageEngineV2 funcional, frontend o flujo completo, ejecutar E2E o documentar justificacion formal.

## DOCUMENTACION TECNICA OBLIGATORIA

Crear:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUMCORE-[ID]-radicacion-provider-prioridad-trd/
```

Con:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
01-Arquitectura.md
02-Prioridad-TRD.md
03-Diagrama-Secuencia.md
04-Diagrama-Clases.md
04-Contratos.md
05-Runtime-Validation.md
05-Pruebas.md
06-Observabilidad.md
07-Changelog.md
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

Actualizar si aplica:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/02-Arquitectura.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/04-Diagrama-Clases.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/05-Diagramas-Secuencia.md
```

## CRITERIOS DE ACEPTACION

- `RadicacionCabinetIndexProvider` implementado.
- Prioridad expediente -> documento origen -> seed aplicada.
- Tipo documental frontend-owned preservado.
- Warnings no bloquean.
- Runtime validation implementada.
- Tests verdes.
- Documentacion creada.

## ENTREGABLE FINAL

Entregar:

- archivos modificados por repo;
- provider implementado o ajustado;
- matriz de fuentes aplicadas por prioridad;
- matriz de campos frontend-owned y provider-owned;
- validaciones runtime implementadas;
- warnings funcionales implementados;
- pruebas ejecutadas con comando y resultado;
- documentacion tecnica creada o actualizada;
- confirmacion de endpoints intactos;
- confirmacion de JSON publico intacto;
- confirmacion de SQL/persistencia intacta;
- confirmacion de DI modular si aplica;
- riesgos residuales;
- justificacion si no se ejecuta E2E.

## INSTRUCCION FINAL

Implementar `RadicacionCabinetIndexProvider` para construir indices de gabinete RADICACION antes de transaccion, heredando TRD desde expediente si existe, usando documento origen solo como fallback, y preservando siempre `IdTipoDocumento` y `NombreTipoDocumento` del frontend.
