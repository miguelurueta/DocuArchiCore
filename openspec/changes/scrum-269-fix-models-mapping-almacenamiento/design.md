## Context

- Jira issue key: SCRUM-269
- Jira summary: FIX-MODELS-MAPPING-ALMACENAMIENTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-269
- Change name: `scrum-269-fix-models-mapping-almacenamiento`

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

El flujo de almacenamiento documental usa DTOs publicos de `MiApp.DTOs` dentro de modelos internos de `MiApp.Models`.

La deuda conocida aparece especialmente en:

- `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Core/AlmacenarDocumentoCommand.cs`
- `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Core/StorageContext.cs`
- `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexCommonContext.cs`
- `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexEffectiveFieldsResult.cs`

La dependencia actual:

```text
MiApp.Models -> MiApp.DTOs
```

convierte contratos HTTP en parte del modelo interno y del proceso de almacenamiento. El objetivo no es imponer una Clean Architecture pura ni reescribir el modulo, sino corregir la direccion de dependencias dentro del estilo real del proyecto.

## Target Architecture

Direccion permitida:

```text
DocuArchi.Api
  -> MiApp.DTOs
  -> MiApp.Services
  -> MiApp.Models
  -> MiApp.Repository
```

Regla estructural:

```text
DTOs       = contratos externos/API
Models     = tablas, rows, inserts, results, dominio/proceso interno
Services   = mapping, casos de uso, reglas, validacion, orquestacion
Repository = SQL, Dapper, transacciones, persistencia
Api        = HTTP, auth, feature flags, DI, traduccion de respuesta
```

Prohibido:

```text
MiApp.Models -> MiApp.DTOs
```

## Official Flow

Flujo esperado para `AlmacenarDocumento`:

```text
HTTP JSON
  -> AlmacenarDocumentoRequest / DTOs publicos
  -> DocuArchi.Api controller
  -> MiApp.Services mapping oficial
  -> AlmacenarDocumentoCommand + modelos internos
  -> StorageEngineV2 services/orchestrators
  -> MiApp.Repository
  -> SQL/Dapper
  -> AppResponses<AlmacenarDocumentoResponse>
```

Despues del mapping inicial, el flujo interno de almacenamiento debe trabajar con modelos internos, no con DTOs publicos.

## Multi-Repo Migration Strategy

La implementacion se aplica en fases para evitar dependencia circular entre PRs y no modificar el workflow de CI:

1. `MiApp.Models` agrega modelos internos `Storage*` y propiedades internas paralelas en los modelos de almacenamiento.
2. `MiApp.Models` conserva temporalmente propiedades legacy DTO en los mismos modelos para que los repos que aun esten en `main` sigan compilando.
3. `MiApp.Services` migra el flujo interno a las propiedades `Storage*`; el mapper inicial alimenta tanto las propiedades internas como las legacy durante la transicion.
4. Despues de mergear `MiApp.Services`, una fase final elimina las propiedades legacy DTO del area de almacenamiento en `MiApp.Models`.

Esta estrategia es aciclica: `MiApp.Services` depende de `MiApp.Models`, pero `MiApp.Models` no depende de `MiApp.Services`. No se debe introducir ninguna dependencia circular ni cambios al workflow para acoplar ramas entre repos.

## Internal Models

Ruta esperada:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Input/
```

Modelos esperados, sujetos a uso real:

- `StorageDocumentInputModel`
- `StorageIndexFieldInputModel`
- `StorageInventoryInputModel`
- `StorageTrdInputModel`
- `StorageExpedienteInputModel`
- `StorageWorkflowInputModel`
- `StorageAnexoRespuestaInputModel`
- `StorageCabinetIndexSeedModel`
- `StorageCabinetIndexPayloadModel`

Reglas:

- Crear solo propiedades realmente usadas.
- No crear campos especulativos.
- Mantener semantica actual.
- No usar `MiApp.DTOs`.

## Mapping Design

Ruta oficial:

```text
MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental/
```

Archivos previstos:

- `StorageCommandMapping.cs`
- `StorageCabinetIndexMapping.cs`
- `StorageTemporaryUploadMapping.cs` solo si existe necesidad real.

Registro:

```csharp
StorageCommandMapping.Register(this);
StorageCabinetIndexMapping.Register(this);
```

en:

```text
MiApp.Services/Service/Mapping/AutoMapperProfile.cs
```

Si un subgrafo complejo no conviene para AutoMapper, se permite mapping manual bajo la misma carpeta oficial, con justificacion por simplicidad o testabilidad.

## DTO To Model Matrix

| Public DTO | Internal Model | Mapping Owner |
|---|---|---|
| `AlmacenarDocumentoRequest` | `AlmacenarDocumentoCommand` | `StorageCommandMapping` |
| `DocumentoEntradaDto` | `StorageDocumentInputModel` | `StorageCommandMapping` |
| `CampoIndexacionDto` | `StorageIndexFieldInputModel` | `StorageCommandMapping` |
| `InventarioDocumentalDto` | `StorageInventoryInputModel` | `StorageCommandMapping` |
| `TrdStorageDto` | `StorageTrdInputModel` | `StorageCommandMapping` |
| `ExpedienteStorageDto` | `StorageExpedienteInputModel` | `StorageCommandMapping` |
| `WorkflowStorageDto` | `StorageWorkflowInputModel` | `StorageCommandMapping` |
| `AnexoRespuestaStorageDto` | `StorageAnexoRespuestaInputModel` | `StorageCommandMapping` |
| `CabinetIndexSeedEnvelope` | `StorageCabinetIndexSeedModel` | `StorageCabinetIndexMapping` |

Si un DTO no se usa realmente en el flujo interno, no debe crearse modelo especulativo; se documenta la decision.

## Dependency Injection Design

Crear:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
```

Metodo:

```csharp
public static IServiceCollection AddStorageEngine(
    this IServiceCollection services,
    IConfiguration configuration)
```

Debe mover registros exclusivos de almacenamiento documental:

- `Configure<StoragePathOptions>`
- `Configure<StorageUploadOptions>`
- `Configure<StorageMetadataOptions>`
- `Configure<CabinetIndexProviderCatalogOptions>`
- services Storage
- repositories Storage
- TemporaryUpload
- CabinetIndex
- Physical infrastructure
- Compensation
- Validators
- Metadata
- Identity
- Transaction
- Workflow storage

`Program.cs` debe quedar como bootstrap de alto nivel:

```csharp
builder.Services.AddStorageEngine(builder.Configuration);
```

Los lifetimes actuales deben preservarse.

## Repository Design

La revision de repositorios es alcance condicionado.

Se permite separar interface/implementation cuando:

- reduce deuda clara;
- no cambia namespace;
- no cambia firmas publicas salvo necesidad estricta;
- no cambia SQL;
- no aumenta riesgo funcional.

Si la separacion no es necesaria para eliminar `Models -> DTOs`, debe quedar documentada como fase 2.

## Constraints

No cambiar:

- endpoints;
- rutas;
- JSON publico;
- DTOs publicos;
- `AppResponses`;
- SQL funcional;
- nombres de tablas;
- reglas de negocio;
- `StorageEngineV2`;
- TemporaryUpload;
- Workflow;
- Expediente;
- AnexoRespuesta;
- Inventario;
- Gabinete;
- XML;
- observabilidad existente.

No introducir:

- Entity Framework;
- infraestructura paralela de mapping;
- AutoMapper fuera de Services;
- refactor cosmetico fuera del modulo.

## Validation Strategy

Arquitectura:

```powershell
rg "MiApp.DTOs" MiApp.Models -g "*.cs"
```

Resultado final esperado: 0 coincidencias en el area de almacenamiento despues de la fase de limpieza legacy. Durante la fase puente, las coincidencias storage deben estar limitadas a propiedades de compatibilidad documentadas y no deben ser usadas por el flujo interno de `MiApp.Services`.

Tambien validar:

```powershell
rg "DocumentoEntradaDto|CampoIndexacionDto|InventarioDocumentalDto|TrdStorageDto|ExpedienteStorageDto|WorkflowStorageDto|AnexoRespuestaStorageDto|CabinetIndexSeedEnvelope" MiApp.Models -g "*.cs"
```

Resultado esperado: 0 coincidencias o excepcion documentada.

Build:

```powershell
dotnet build DocuArchiCore.sln
```

Pruebas:

- mapping DTO -> command/model;
- contract tests de request/response/AppResponses;
- use case/controller para feature flag, claims, status codes y errores;
- transaction coordinator y compensation;
- repository DI/namespaces/compilacion;
- E2E con `Tools/e2e-agent` si el ambiente lo permite.

## Documentation Strategy

Actualizar documentacion tecnica existente relacionada con:

- `Docs/GestorDocumental/AlmacenamientoDocumental/*`
- `Docs/Architecture/MultiRepo/*`
- runbooks/storage engine/e2e/integraciones si contienen referencias al flujo.

Debe quedar explicito:

- `MiApp.Models` no referencia `MiApp.DTOs`;
- mapping oficial vive en `MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental/`;
- DI oficial de Storage vive en `AddStorageEngine(...)`;
- no cambia contrato HTTP/JSON/SQL/comportamiento.

## Risks

- Alto riesgo de regresion si se crean modelos internos con propiedades incompletas.
- Alto riesgo si se toca SQL o reglas de negocio junto con el refactor estructural.
- Riesgo de pruebas E2E bloqueadas por ambiente nuevo, DB, secrets o datos semilla.
- Riesgo de scope creep si Repository split se trata como obligatorio aunque no aporte al objetivo principal.
- La eliminacion completa del `ProjectReference` de `MiApp.Models` a `MiApp.DTOs` esta bloqueada por referencias no-storage en autenticacion y radicacion. Ese cleanup debe tratarse fuera de este cambio si se quiere dejar `MiApp.Models` totalmente independiente a nivel proyecto.

## Decisions

- Prioridad 1: eliminar `MiApp.Models -> MiApp.DTOs`.
- Prioridad 2: mapping oficial en Services.
- Prioridad 3: DI de Storage en `AddStorageEngine(...)`.
- Repository split es condicionado y puede diferirse.
- DTOs publicos deben permanecer intactos.
- Para SCRUM-269, la regla verificable principal queda acotada a `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental`; no se migran modelos de autenticacion ni radicacion.
