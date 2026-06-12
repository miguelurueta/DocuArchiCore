# TECHDEBT - Politica de namespaces para modelos de AlmacenamientoDocumental

Ticket: SCRUM-268  
Fecha: 2026-06-11

## Regla oficial

Para modelos de:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/
```

la regla oficial es:

```text
Namespace = ruta fisica
```

## Ejemplos

```text
Models/GestorDocumental/AlmacenamientoDocumental/Core/StorageContext.cs
```

usa:

```csharp
namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core
```

```text
Models/GestorDocumental/AlmacenamientoDocumental/Options/StoragePathOptions.cs
```

usa:

```csharp
namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Options
```

```text
Models/GestorDocumental/AlmacenamientoDocumental/Expediente/ExpedienteInfoModel.cs
```

usa:

```csharp
namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente
```

## Reglas de gobernanza

- Un modelo nuevo debe crearse en la subcarpeta de su subdominio.
- No se deben agregar nuevos DTO/modelos directamente en la raiz de `AlmacenamientoDocumental`.
- Si el modelo pertenece a una carpeta existente, se debe usar esa carpeta.
- Si el modelo no encaja en una carpeta existente, debe justificarse la nueva carpeta en documentacion tecnica.
- No se debe mantener el namespace raiz para archivos ubicados en subcarpetas.
- No se deben mezclar cambios estructurales con cambios funcionales.
- No se deben cambiar nombres de clases, propiedades o atributos JSON durante un movimiento estructural.

## Subdominios actuales

| Carpeta | Responsabilidad |
|---|---|
| Core | Contratos internos centrales del StorageEngine y orquestacion |
| Validation | Resultados y modelos de validacion |
| Options | Opciones resueltas, descriptors y opciones de storage |
| Identity | Identidad, reserva, idempotencia y filas de SystemStorage |
| DiskQuota | Capacidad fisica y estado de cuota |
| Gabinete | Metadata y operaciones de gabinete |
| IndiceElectronico | Insercion y calculo de indice electronico |
| AnexosRespuesta | Filas y reportes de anexos de respuesta |
| Workflow | Modelos de log de workflow |
| Compensation | Planes/resultados de compensacion |
| Preindex | Archivos y resultados de preindexacion |
| Xml | Modelos XML de almacenamiento |
| Naming | Resultado de nombramiento fisico |
| Expediente | Modelos de expediente y unidad de conservacion |
| Inventario | Modelos de inventario documental |
| Metadata | Metadata del documento |
| Physical | Planes fisicos de archivo |
| CabinetIndexProviders | Modelos propios de Cabinet Index Providers |
| Enums | Enumeraciones |
| Exceptions | Excepciones |
| ExpedienteXml | Modelos especificos de indice XML de expediente |
| TemporaryUpload | Modelos de upload temporal |

## Auditoria requerida para futuros movimientos

Antes de mover modelos:

```text
rg -n "Assembly.GetTypes|Type.GetType|GetType\\(|GetProperty|GetProperties|Activator.CreateInstance|Scrutor|AddAutoMapper|CreateMap|JsonSerializer|Newtonsoft"
```

Validar:

- Reflection por full name.
- Reflection por nombre de propiedad.
- Serializacion y deserializacion JSON.
- AutoMapper.
- DI scanning.
- Tests afectados.

## Pruebas minimas para futuros cambios

Ejecutar:

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models\MiApp.Models.csproj --no-restore
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\MiApp.Services.csproj --no-restore
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~StorageModelContractTests"
```

Si el modelo participa en StorageEngine, ejecutar tambien:

```powershell
dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~StorageEngine|FullyQualifiedName~StorageTransactionCoordinator|FullyQualifiedName~StorageValidationPipeline|FullyQualifiedName~StorageContext"
```

## Excepciones

No se aprobaron excepciones de namespace en SCRUM-268.
