# SCRUM-256 - Desacople DocuArchiCore.Web

## Metadata

| Campo | Valor |
| --- | --- |
| Jira | SCRUM-256 |
| Cambio OpenSpec | `scrum-256-desacople-docuarchicore-web` |
| Fecha | 2026-06-04 |
| Alcance | Build hygiene / solution hygiene |

## Decision

`DocuArchiCore.Web` se desacopla de la solucion principal `DocuArchiCore.sln` porque la inspeccion confirma que no participa como dependencia runtime/productiva de los proyectos principales.

No se elimina fisicamente `DocuArchiCore.Web`. Queda disponible como shell UI/MVC independiente.

## Evidence

### Antes

`dotnet sln DocuArchiCore.sln list` listaba:

```text
..\DocuArchi.Api\DocuArchi.Api.csproj
..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj
..\DocuArchiCore.Web\DocuArchiCore.Web.csproj
..\MiApp.DTOs\MiApp.DTOs.csproj
..\MiApp.Models\MiApp.Models.csproj
..\MiApp.Repository\MiApp.Repository.csproj
..\MiApp.Services\MiApp.Services.csproj
DocuArchiCore.csproj
```

`dotnet list ..\DocuArchiCore.Web\DocuArchiCore.Web.csproj reference`:

```text
No hay ninguna referencia Proyecto a proyecto en el proyecto ..\DocuArchiCore.Web\DocuArchiCore.Web.csproj.
```

### Despues

`dotnet sln DocuArchiCore.sln list` lista:

```text
..\DocuArchi.Api\DocuArchi.Api.csproj
..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj
..\MiApp.DTOs\MiApp.DTOs.csproj
..\MiApp.Models\MiApp.Models.csproj
..\MiApp.Repository\MiApp.Repository.csproj
..\MiApp.Services\MiApp.Services.csproj
DocuArchiCore.csproj
```

`..\DocuArchiCore.Web\DocuArchiCore.Web.csproj` permanece fisicamente en disco.

## Reference Graph

### Antes

```text
DocuArchiCore.sln
  +-- DocuArchi.Api
  +-- DocuArchiCore
  +-- DocuArchiCore.Abstractions
  +-- DocuArchiCore.Web
  +-- MiApp.DTOs
  +-- MiApp.Models
  +-- MiApp.Repository
  +-- MiApp.Services
```

### Despues

```text
DocuArchiCore.sln
  +-- DocuArchi.Api
  +-- DocuArchiCore
  +-- DocuArchiCore.Abstractions
  +-- MiApp.DTOs
  +-- MiApp.Models
  +-- MiApp.Repository
  +-- MiApp.Services

DocuArchiCore.Web
  +-- proyecto fisico preservado
  +-- fuera de la solucion principal
```

## Project Decision Table

| Proyecto | Antes | Despues | Motivo | Riesgo |
| --- | --- | --- | --- | --- |
| `DocuArchiCore.Web` | Incluido en `DocuArchiCore.sln` | Fuera de `DocuArchiCore.sln`; preservado en disco | No tiene ProjectReferences requeridos desde los proyectos principales | Uso manual como shell independiente |
| `DocuArchiCore` | En solucion principal | Sin cambio de referencia productiva | Aplicacion MVC legacy principal | Bajo |
| `DocuArchi.Api` | En solucion principal | Sin cambio | API productiva | Bajo |
| `MiApp.Services` | En solucion principal | Sin cambio | Servicios productivos | Bajo |
| `MiApp.Repository` | En solucion principal | Sin cambio | Repositorios productivos | Bajo |
| `MiApp.DTOs` | En solucion principal | Sin cambio | Contratos DTO | Bajo |
| `MiApp.Models` | En solucion principal | Sin cambio | Modelos compartidos | Bajo |
| `DocuArchiCore.Abstractions` | En solucion principal | Sin cambio | Contratos de sesion productivos | Bajo si se preserva |

## Razor Dependency

`DocuArchiCore.csproj` no contiene link a:

```xml
<None Include="..\DocuArchiCore.Web\_ViewImports.cshtml" Link="_ViewImports.cshtml" />
```

El archivo `..\DocuArchiCore.Web\_ViewImports.cshtml` existe pero esta vacio. No se crea copia local porque no hay contenido que preservar ni dependencia activa en `DocuArchiCore.csproj`.

## Residual Risks

| Riesgo | Mitigacion |
| --- | --- |
| Usuarios o pipelines externos compilan `DocuArchiCore.Web` manualmente | El proyecto fisico no se elimina |
| Referencias textuales historicas a `DocuArchiCore.Web` aparecen en docs/tools | Se clasifican como tooling/documentacion, no dependencia runtime |
| Futuro cambio intente borrar `DocuArchiCore.Web` | Requiere ticket separado con validacion funcional explicita |
