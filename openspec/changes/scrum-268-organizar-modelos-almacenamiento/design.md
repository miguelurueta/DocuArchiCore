## Context

- Jira issue key: SCRUM-268
- Jira summary: ORGANIZAR-MODELOS-ALMACENAMIENTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-268

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`
- `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/`
- `Docs/GestorDocumental/AlmacenamientoDocumental/Arquitectura-Final/`

## Problem Statement

`MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/` tiene una raíz
con demasiados modelos de subdominios diferentes. Esto dificulta mantenimiento,
exploración y ownership.

La estructura existente ya tiene subcarpetas claras. El problema no es la
estructura completa, sino los modelos que siguen sueltos en raíz.

Este cambio debe ser estrictamente estructural:

```text
organización física + namespace governance + validación de contratos
```

No debe alterar comportamiento.

## Architecture Principle

```text
Organización física != Cambio funcional
```

El resultado esperado:

```text
Misma funcionalidad
+
Mejor organización
+
Namespaces coherentes
+
Mayor mantenibilidad
```

## Existing Folders To Preserve

No reorganizar ni cambiar semántica interna de:

```text
CabinetIndexProviders
Enums
Exceptions
Expediente
ExpedienteXml
Inventario
Metadata
Physical
TemporaryUpload
```

Si un modelo raíz pertenece naturalmente a una de estas carpetas, debe moverse a
esa carpeta existente. No crear carpetas duplicadas.

## Allowed New Folders

Crear únicamente si son necesarias:

```text
Core
Validation
Options
Identity
DiskQuota
Gabinete
IndiceElectronico
AnexosRespuesta
Workflow
Compensation
Preindex
Xml
Naming
```

No crear carpetas genéricas como:

```text
Dtos
Models
Requests
Responses
Results
Rows
Data
Common
Shared
Misc
Others
```

salvo justificación arquitectónica explícita.

## Initial Movement Matrix

La matriz inicial debe validarse contra el inventario real antes de mover
archivos.

| Archivo raíz actual | Carpeta destino propuesta | Motivo |
|---|---|---|
| `AlmacenarDocumentoCommand.cs` | `Core/` | Entrada interna del caso de uso. |
| `AlmacenarDocumentoResult.cs` | `Core/` | Resultado interno principal. |
| `StorageContext.cs` | `Core/` | Contexto transversal del StorageEngine. |
| `StoragePlanModel.cs` | `Core/` | Plan general de almacenamiento. |
| `StorageTransactionResult.cs` | `Core/` | Resultado transaccional principal. |
| `StorageError.cs` | `Core/` | Error común del StorageEngine. |
| `StorageValidationResult.cs` | `Validation/` | Resultado de validación. |
| `StorageExtensionClassificationModel.cs` | `Validation/` | Clasificación de extensión/documento. |
| `StorageOptionsModel.cs` | `Options/` | Opciones base. |
| `StorageResolvedOptionsModel.cs` | `Options/` | Opciones resueltas. |
| `StorageResolvedDescriptorsModel.cs` | `Options/` | Descriptores resueltos. |
| `StorageSystemOptionsModel.cs` | `Options/` | Opciones de sistema/configuración. |
| `StorageMetadataOptions.cs` | `Options/` | Opciones de metadata. |
| `StoragePathOptions.cs` | `Options/` | Opciones de rutas. |
| `StorageIdentityModel.cs` | `Identity/` | Identidad documental. |
| `StorageIdentityReservationResult.cs` | `Identity/` | Resultado de reserva de identidad. |
| `StorageIdempotencyModel.cs` | `Identity/` | Idempotencia asociada a operación/identidad. |
| `SystemStorageRow.cs` | `Identity/` | Row legacy para reserva `system1`. |
| `DiskQuotaStatusModel.cs` | `DiskQuota/` | Estado de cuota/disco. |
| `DiskQuotaUpdateModel.cs` | `DiskQuota/` | Actualización de cuota/disco. |
| `StoragePhysicalStatusModel.cs` | `DiskQuota/` | Estado físico/capacidad. |
| `GabineteInsertModel.cs` | `Gabinete/` | Inserción en gabinete. |
| `GabineteMetadataResult.cs` | `Gabinete/` | Metadata de gabinete. |
| `GabineteFieldMetadata.cs` | `Gabinete/` | Metadata de campos de gabinete. |
| `StoragePhysicalColumnMetadata.cs` | `Gabinete/` | Metadata de columnas físicas. |
| `IndiceElectronicoInsertModel.cs` | `IndiceElectronico/` | Inserción de índice electrónico. |
| `IndiceElectronicoCalculationResult.cs` | `IndiceElectronico/` | Resultado de cálculo índice electrónico. |
| `StorageAnexoRespuestaExistingRow.cs` | `AnexosRespuesta/` | Row existente de anexo respuesta. |
| `StorageAnexoRespuestaMutationReport.cs` | `AnexosRespuesta/` | Reporte de mutación. |
| `StorageAnexoRespuestaParentValidationRow.cs` | `AnexosRespuesta/` | Validación de padre respuesta. |
| `StorageAnexoRespuestaSchemaColumnRow.cs` | `AnexosRespuesta/` | Metadata de schema. |
| `WorkflowStorageLogModel.cs` | `Workflow/` | Log workflow. |
| `WorkflowStorageLogBuildResult.cs` | `Workflow/` | Resultado construcción log workflow. |
| `StorageCompensationPlan.cs` | `Compensation/` | Plan de compensación. |
| `StorageCompensationDbPlan.cs` | `Compensation/` | Plan de compensación DB. |
| `StorageCompensationDbResult.cs` | `Compensation/` | Resultado de compensación DB. |
| `StoragePreindexFile.cs` | `Preindex/` | Archivo preindexado. |
| `StoragePreindexResult.cs` | `Preindex/` | Resultado de preindexación. |
| `StorageXmlModel.cs` | `Xml/` | Modelo XML general. |
| `StorageNamingResult.cs` | `Naming/` | Resultado naming legacy. |
| `InventarioInsertModel.cs` | `Inventario/` | Carpeta existente natural. |
| `StorageMetadataModel.cs` | `Metadata/` | Carpeta existente natural. |
| `StorageFilePlanModel.cs` | `Physical/` | Carpeta existente natural. |
| `ExpedienteInfoModel.cs` | `Expediente/` | Carpeta existente natural. |
| `UnidadConservacionInfoModel.cs` | `Expediente/` | Unidad asociada a expediente. |

## Namespace Policy

Regla oficial:

```text
Namespace = Ruta física
```

Ejemplo:

```csharp
namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Validation;
```

Prohibido mantener namespace raíz cuando el modelo fue movido, salvo excepción
documentada.

Excepción controlada:

Si una clase es usada por reflection con nombre completo persistido o
configurado, no mover hasta:

- documentar mitigación,
- adaptar lookup de forma segura, o
- justificar permanencia temporal.

## Reflection And Dynamic Lookup Audit

Antes de mover modelos, buscar en la solución:

```text
Assembly.GetTypes
Type.GetType
GetType
AssemblyScan
Scrutor
AddAutoMapper
Profile
CreateMap
Activator.CreateInstance
typeof(...).FullName
typeof(...).Name
GetProperty
GetProperties
JsonSerializer
Newtonsoft
System.Text.Json
```

Validar:

- reflection
- assembly scanning
- type lookup
- serialización/deserialización
- AutoMapper
- DI registration
- logs/métricas por nombre de tipo
- pruebas que validen namespace

## Serialization And Contract Preservation

Mover namespaces no debe cambiar contratos JSON.

Revisar:

- `System.Text.Json`
- `Newtonsoft.Json`
- `[JsonPropertyName]`
- `[JsonProperty]`
- `[DataContract]`
- `[DataMember]`
- getters/setters públicos
- records/init setters
- constructores usados por serializer

No cambiar:

- nombres de propiedades
- atributos JSON
- visibilidad
- constructores
- nullability funcional
- default values
- tipos de propiedades

## Contract Tests

Validar modelos críticos antes/después:

```text
StorageContext
StoragePlanModel
StorageTransactionResult
StorageValidationResult
AlmacenarDocumentoCommand
AlmacenarDocumentoResult
```

Cobertura mínima:

- serialización JSON
- deserialización JSON
- mismas propiedades públicas vía reflection
- mismos tipos públicos
- sin propiedades faltantes
- sin propiedades nuevas no justificadas
- atributos JSON preservados

## Technical Evidence

Crear:

```text
Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/TECHDEBT-Model-Migration-Report.json
```

Campos mínimos:

```json
{
  "modelMoved": 0,
  "namespaceChanged": 0,
  "referencesUpdated": 0,
  "reflectionValidated": true,
  "serializationValidated": true,
  "automapperValidated": true,
  "diValidated": true,
  "testsExecuted": [],
  "e2eReport": "",
  "warnings": [],
  "exceptions": []
}
```

No dejar `migration-report.json` suelto en raíz.

## Documentation

Crear/actualizar:

```text
Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/TECHDEBT-Organizacion-Modelos-AlmacenamientoDocumental.md
Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/TECHDEBT-Model-Namespace-Policy.md
```

Debe incluir estructura anterior, estructura final, matriz de movimientos,
política de namespaces, auditorías, comandos ejecutados, builds, pruebas, E2E,
riesgos y excepciones.

## Validation Plan

Builds obligatorios:

```powershell
dotnet build ..\MiApp.Models\MiApp.Models.csproj --no-restore
dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

Pruebas focales:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~StorageEngine"
```

E2E:

```text
Tools/e2e-agent
```

Escenario recomendado:

```text
SCRUM-250
o
SCRUM-267 sin CabinetIndexSeed
```

El E2E debe validar login, upload init, chunk, status, complete, almacenamiento
y cleanup.

## Risks

- Referencias rotas por namespace.
- Reflection usando full type name.
- AutoMapper profiles que dependan de tipos movidos.
- Tests con `using` antiguos.
- Ruido de Git por movimientos.

Mitigación:

- Inventario previo.
- Matriz de movimiento.
- Auditoría reflection.
- Contract tests.
- Builds por proyecto.
- E2E real.
