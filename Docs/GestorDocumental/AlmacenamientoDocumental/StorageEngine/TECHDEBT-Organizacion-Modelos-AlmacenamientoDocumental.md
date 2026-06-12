# TECHDEBT - Organizacion de modelos AlmacenamientoDocumental

Ticket: SCRUM-268  
Tipo: deuda tecnica / refactor estructural controlado  
Fecha de implementacion: 2026-06-11

## Objetivo

Organizar los modelos ubicados directamente en:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/
```

en subcarpetas por subdominio funcional, manteniendo cero cambio funcional:

- No se cambiaron endpoints.
- No se cambiaron contratos JSON.
- No se cambiaron nombres de clases.
- No se cambiaron nombres de propiedades.
- No se cambiaron constructores ni visibilidad.
- No se cambio SQL ni repositories funcionales.
- Solo se actualizaron rutas fisicas, namespaces y `using`.

## Estructura anterior

Antes del cambio existian 45 archivos `.cs` directamente en la raiz de `AlmacenamientoDocumental`. Esto mezclaba modelos de comando, identidad, validacion, opciones, expediente, inventario, gabinete, compensacion, anexos, workflow, preindex y XML en un mismo nivel.

Se conservaron sin reorganizar las carpetas ya existentes:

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

## Estructura final

Carpetas nuevas creadas:

```text
AnexosRespuesta
Compensation
Core
DiskQuota
Gabinete
Identity
IndiceElectronico
Naming
Options
Preindex
Validation
Workflow
Xml
```

Modelos movidos a carpetas existentes:

```text
Expediente
Inventario
Metadata
Physical
```

## Politica aplicada

La regla oficial aplicada fue:

```text
Namespace = ruta fisica
```

Ejemplo:

```csharp
MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core
```

para:

```text
Models/GestorDocumental/AlmacenamientoDocumental/Core/
```

## Matriz de movimientos

| Modelo | Origen | Destino | Namespace anterior | Namespace nuevo | Impacto |
|---|---|---|---|---|---|
| AlmacenarDocumentoCommand | Raiz | Core | AlmacenamientoDocumental | AlmacenamientoDocumental.Core | Namespace/using |
| AlmacenarDocumentoResult | Raiz | Core | AlmacenamientoDocumental | AlmacenamientoDocumental.Core | Namespace/using |
| StorageContext | Raiz | Core | AlmacenamientoDocumental | AlmacenamientoDocumental.Core | Namespace/using |
| StoragePlanModel | Raiz | Core | AlmacenamientoDocumental | AlmacenamientoDocumental.Core | Namespace/using |
| StorageTransactionResult | Raiz | Core | AlmacenamientoDocumental | AlmacenamientoDocumental.Core | Namespace/using |
| StorageError | Raiz | Core | AlmacenamientoDocumental | AlmacenamientoDocumental.Core | Namespace/using |
| StorageValidationResult | Raiz | Validation | AlmacenamientoDocumental | AlmacenamientoDocumental.Validation | Namespace/using |
| StorageExtensionClassificationModel | Raiz | Validation | AlmacenamientoDocumental | AlmacenamientoDocumental.Validation | Namespace/using |
| StorageOptionsModel | Raiz | Options | AlmacenamientoDocumental | AlmacenamientoDocumental.Options | Namespace/using |
| StorageResolvedOptionsModel | Raiz | Options | AlmacenamientoDocumental | AlmacenamientoDocumental.Options | Namespace/using |
| StorageResolvedDescriptorsModel | Raiz | Options | AlmacenamientoDocumental | AlmacenamientoDocumental.Options | Namespace/using |
| StorageSystemOptionsModel | Raiz | Options | AlmacenamientoDocumental | AlmacenamientoDocumental.Options | Namespace/using |
| StorageMetadataOptions | Raiz | Options | AlmacenamientoDocumental | AlmacenamientoDocumental.Options | Namespace/using |
| StoragePathOptions | Raiz | Options | AlmacenamientoDocumental | AlmacenamientoDocumental.Options | Namespace/using |
| StorageIdentityModel | Raiz | Identity | AlmacenamientoDocumental | AlmacenamientoDocumental.Identity | Namespace/using |
| StorageIdentityReservationResult | Raiz | Identity | AlmacenamientoDocumental | AlmacenamientoDocumental.Identity | Namespace/using |
| StorageIdempotencyModel | Raiz | Identity | AlmacenamientoDocumental | AlmacenamientoDocumental.Identity | Namespace/using |
| SystemStorageRow | Raiz | Identity | AlmacenamientoDocumental | AlmacenamientoDocumental.Identity | Namespace/using |
| DiskQuotaStatusModel | Raiz | DiskQuota | AlmacenamientoDocumental | AlmacenamientoDocumental.DiskQuota | Namespace/using |
| DiskQuotaUpdateModel | Raiz | DiskQuota | AlmacenamientoDocumental | AlmacenamientoDocumental.DiskQuota | Namespace/using |
| StoragePhysicalStatusModel | Raiz | DiskQuota | AlmacenamientoDocumental | AlmacenamientoDocumental.DiskQuota | Namespace/using |
| GabineteInsertModel | Raiz | Gabinete | AlmacenamientoDocumental | AlmacenamientoDocumental.Gabinete | Namespace/using |
| GabineteMetadataResult | Raiz | Gabinete | AlmacenamientoDocumental | AlmacenamientoDocumental.Gabinete | Namespace/using |
| GabineteFieldMetadata | Raiz | Gabinete | AlmacenamientoDocumental | AlmacenamientoDocumental.Gabinete | Namespace/using |
| StoragePhysicalColumnMetadata | Raiz | Gabinete | AlmacenamientoDocumental | AlmacenamientoDocumental.Gabinete | Namespace/using |
| IndiceElectronicoInsertModel | Raiz | IndiceElectronico | AlmacenamientoDocumental | AlmacenamientoDocumental.IndiceElectronico | Namespace/using |
| IndiceElectronicoCalculationResult | Raiz | IndiceElectronico | AlmacenamientoDocumental | AlmacenamientoDocumental.IndiceElectronico | Namespace/using |
| StorageAnexoRespuestaExistingRow | Raiz | AnexosRespuesta | AlmacenamientoDocumental | AlmacenamientoDocumental.AnexosRespuesta | Namespace/using |
| StorageAnexoRespuestaMutationReport | Raiz | AnexosRespuesta | AlmacenamientoDocumental | AlmacenamientoDocumental.AnexosRespuesta | Namespace/using |
| StorageAnexoRespuestaParentValidationRow | Raiz | AnexosRespuesta | AlmacenamientoDocumental | AlmacenamientoDocumental.AnexosRespuesta | Namespace/using |
| StorageAnexoRespuestaSchemaColumnRow | Raiz | AnexosRespuesta | AlmacenamientoDocumental | AlmacenamientoDocumental.AnexosRespuesta | Namespace/using |
| WorkflowStorageLogModel | Raiz | Workflow | AlmacenamientoDocumental | AlmacenamientoDocumental.Workflow | Namespace/using |
| WorkflowStorageLogBuildResult | Raiz | Workflow | AlmacenamientoDocumental | AlmacenamientoDocumental.Workflow | Namespace/using |
| StorageCompensationPlan | Raiz | Compensation | AlmacenamientoDocumental | AlmacenamientoDocumental.Compensation | Namespace/using |
| StorageCompensationDbPlan | Raiz | Compensation | AlmacenamientoDocumental | AlmacenamientoDocumental.Compensation | Namespace/using |
| StorageCompensationDbResult | Raiz | Compensation | AlmacenamientoDocumental | AlmacenamientoDocumental.Compensation | Namespace/using |
| StoragePreindexFile | Raiz | Preindex | AlmacenamientoDocumental | AlmacenamientoDocumental.Preindex | Namespace/using |
| StoragePreindexResult | Raiz | Preindex | AlmacenamientoDocumental | AlmacenamientoDocumental.Preindex | Namespace/using |
| StorageXmlModel | Raiz | Xml | AlmacenamientoDocumental | AlmacenamientoDocumental.Xml | Namespace/using |
| StorageNamingResult | Raiz | Naming | AlmacenamientoDocumental | AlmacenamientoDocumental.Naming | Namespace/using |
| InventarioInsertModel | Raiz | Inventario | AlmacenamientoDocumental | AlmacenamientoDocumental.Inventario | Namespace/using |
| StorageMetadataModel | Raiz | Metadata | AlmacenamientoDocumental | AlmacenamientoDocumental.Metadata | Namespace/using |
| StorageFilePlanModel | Raiz | Physical | AlmacenamientoDocumental | AlmacenamientoDocumental.Physical | Namespace/using |
| ExpedienteInfoModel | Raiz | Expediente | AlmacenamientoDocumental | AlmacenamientoDocumental.Expediente | Namespace/using |
| UnidadConservacionInfoModel | Raiz | Expediente | AlmacenamientoDocumental | AlmacenamientoDocumental.Expediente | Namespace/using |

## Auditoria reflection, DI, AutoMapper y serializacion

Busqueda ejecutada sobre codigo consumidor:

```text
Assembly.GetTypes
Type.GetType
GetType
GetProperty
GetProperties
Activator.CreateInstance
Scrutor
AddAutoMapper
Profile
CreateMap
System.Text.Json
Newtonsoft.Json
```

Hallazgos:

- No se encontro lookup de estos modelos por nombre completo de tipo.
- No se encontro seleccion de estos modelos mediante `Type.GetType("namespace.clase")`.
- Existen usos genericos de reflection por propiedades en infraestructura y pruebas, pero dependen de nombres de propiedades, no del namespace fisico.
- Existen serializaciones JSON, por lo que se agregaron pruebas de contrato para preservar shape publico.
- No se cambiaron atributos JSON ni nombres de propiedades.
- No se cambiaron registros DI ni discovery por assembly para estos modelos.

Mitigacion:

- Se agrego `StorageModelContractTests` con validacion de propiedades publicas y roundtrip JSON.
- Se ejecuto build de Models, Services y Api.
- Se ejecuto suite focal de StorageEngine.
- Se ejecuto E2E real de almacenamiento con upload temporal, almacenamiento final y cleanup.

## Validaciones ejecutadas

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models\MiApp.Models.csproj --no-restore
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\MiApp.Services.csproj --no-restore
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~StorageModelContractTests"
dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~StorageEngine|FullyQualifiedName~StorageTransactionCoordinator|FullyQualifiedName~StorageValidationPipeline|FullyQualifiedName~StorageContext"
```

Resultado:

- `MiApp.Models`: passed, 0 warnings, 0 errores.
- `MiApp.Services`: passed, 0 warnings, 0 errores.
- `DocuArchi.Api`: passed, 0 warnings, 0 errores.
- `StorageModelContractTests`: 9 passed, 0 failed.
- Pruebas focales StorageEngine: 62 passed, 2 skipped por ambiente Docker, 0 failed.

## Evidencia E2E

Escenario usado:

```text
Tools/e2e-agent/fixtures/scrum-267-storage-without-cabinet-index-seed.inputs.json
```

Comando operativo:

```powershell
node Tools/e2e-agent/src/cli.js e2e-agent --config Tools/e2e-agent/.tmp/config.scrum268.local.json --flow auto --no-interactive --target almacenamiento --input-file Tools/e2e-agent/fixtures/scrum-267-storage-without-cabinet-index-seed.inputs.json --fixture smallPdf --allow-mutations --allow-destructive
```

Reporte:

```text
Tools/e2e-agent/reports/api-e2e-auto-20260611T235820Z-almacenamiento/api-e2e-auto-20260611T235820Z.summary.json
Tools/e2e-agent/reports/api-e2e-auto-20260611T235820Z-almacenamiento/api-e2e-auto-20260611T235820Z.report.html
```

Resultado:

- Flow status: `passed`.
- Login: passed.
- Upload init: 200.
- Upload chunk: 200.
- Status: 200.
- Complete: 200.
- POST almacenamiento: 200.
- Cleanup DELETE: ejecutado con `--allow-destructive` sobre recurso creado por el agente.

## Riesgos

- El principal riesgo del cambio era romper consumidores por namespace. Mitigado por builds transversales y pruebas.
- El segundo riesgo era romper serialization shape. Mitigado por `StorageModelContractTests`.
- El tercer riesgo era reflection por full name. No se detecto en los modelos movidos.

## Decision

El cambio queda aprobado como refactor estructural: mejora organizacion fisica y gobernanza de namespaces sin introducir comportamiento nuevo.
