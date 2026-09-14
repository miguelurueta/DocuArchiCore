## Context

- Jira issue key: SCRUM-399
- Jira summary: IMPLEMENTACION-TRANSVERSAL-APIS
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-399

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT-05-BE-INSTRUMENTOS-CALCULO-RETENCION

## Objetivo

Implementar calculo de retencion archivistica por instrumento, serie/subserie y fecha base.

Endpoint:

```http
GET /api/instrumentos-archivisticos/{idInstrumento}/retencion?idSerie=20&idSubSerie=30&fechaBase=2026-07-28
```

Wrapper:

```text
AppResponses<InstrumentoArchivisticoRetencionDto>
```

## Rol Esperado

Actua como arquitecto backend senior .NET. Aplicar `AppResponses<T>`, `[ApiController]`, `[Authorize]`, Swagger/OpenAPI, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Sanitizacion, `DapperCrudEngine`, `QueryOptions`, DI modular, pruebas unitarias/focales y documentacion tecnica.

## CONTEXTO

Depende de PROMPT-02 y puede consumir series/ciclos si ya existen. Retencion es calculo de negocio, no catalogo plano.

Legacy obligatorio:

```text
ClassGaExpediente.Retorna_tiempos_de_retencion_tablas_retencion
ClassGaExpediente.Retorna_tiempos_de_retencion_tablas_de_valoracion
```

## Contrato Del Controller

Ruta:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs
```

Exigir `[ApiController]`, `[Authorize]`, `ActionResult<AppResponses<T>>`, Swagger/OpenAPI. No SQL, no acceso directo a repositories, delegar a service/use case.

## Contrato De Errores

Usar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Tests y Sanitizacion. Errores con `requestId`, `Code`, `UserMessage`, `metaStatus`.

## Inyeccion De Dependencias

Registrar servicios solo mediante extension method modular:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/InstrumentosArchivisticosServiceCollectionExtensions.cs
```

`Program.cs` debe limitarse a llamada de alto nivel:

```csharp
builder.Services.Add<Modulo>(builder.Configuration)
builder.Services.AddInstrumentosArchivisticos(builder.Configuration)
```

## Rutas Canonicas Esperadas

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
```

```text
MiApp.DTOs/DTOs/GestionDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionDtos.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRetencionService.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionService.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionRules.cs
MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRetencionRepository.cs
MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRetencionRepository.cs
```

## DTO

```csharp
public sealed class InstrumentoArchivisticoRetencionDto
{
    public int IdInstrumento { get; set; }
    public int IdTipoInstrumento { get; set; }
    public string TipoInstrumento { get; set; } = string.Empty;
    public int IdSerie { get; set; }
    public int? IdSubSerie { get; set; }
    public DateTime FechaBase { get; set; }
    public DateTime? FechaRetencionGestion { get; set; }
    public DateTime? FechaRetencionCentral { get; set; }
    public List<string> Warnings { get; set; } = new();
}
```

## Reglas Funcionales

- Validar `idInstrumento > 0`, `idSerie > 0`.
- Resolver tipo de instrumento desde backend.
- `TRD` calcula retencion gestion y central si existe configuracion.
- `TVD` calcula retencion central; gestion puede quedar `null` segun legacy.
- No hardcodear retencion.
- No inventar fechas si no hay configuracion.
- `fechaBase` debe validarse y normalizarse.

## Acceso A Datos

Usar `DapperCrudEngine`, `QueryOptions`, parametros y `DefaultAlias` backend. Prohibido concatenar SQL con input del usuario.

## RESTRICCIONES CRITICAS

- No implementar listado/detalle, series ni ciclos en este prompt.
- No hardcodear retencion.
- No inventar fechas si no existe configuracion.
- No aceptar alias de base de datos desde frontend.
- No acceder a repositories desde controller.
- No consumir ASMX legacy ni usar Session.
- Prohibido concatenar SQL.

## Pruebas Obligatorias

- Prueba unit: regla TRD calcula gestion y central desde configuracion.
- TRD calcula gestion y central.
- TVD no fuerza gestion cuando legacy no la calcula.
- Falta configuracion retorna warning/error documentado.
- `fechaBase` invalida retorna error funcional.
- Serie inexistente retorna error funcional.
- Repository sanitiza errores.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "InstrumentoArchivisticoRetencion"
dotnet build DocuArchiCore.sln
```

## Observabilidad

Registrar `requestId`, `usuarioId`, `fase/stage`, `durationMs`, `errorCode`, `metaStatus`. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

## CRITERIOS DE ACEPTACION

- Endpoint retorna `AppResponses<InstrumentoArchivisticoRetencionDto>`.
- Reglas TRD/TVD quedan cubiertas por pruebas.
- Controller no contiene SQL.
- Retencion no se hardcodea.
- Pruebas focales pasan.
- Documentacion tecnica actualizada.

## DOCUMENTACION TECNICA

Ruta:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-000-instrumentos-calculo-retencion/
```

Debe contener `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`. Documentar funciones, parametros, retorno y errores.

## Entregable Final

Endpoint de retencion, DTO, service, rules, repository, pruebas individualizadas y documentacion.

## Approach

- D-01: reutilizar la implementación y evidencia E2E publicadas por SCRUM-398 mientras el diff funcional permanezca vacío.
- D-02: tratar el código compilado como fuente de verdad para diagramas, inventario y firmas.
- Limitar SCRUM-399 a documentación, contrato documental, evidencia y configuración de CI estrictamente necesaria.
- Aplicar las restricciones de OPSXJ_BACKEND_RULES y la revisión arquitectónica antes de publish.
- Validar con `openspec validate scrum-399-implementacion-transversal-apis --strict`.

## PR Composition Strategy

Strategy: docs_only

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore

Full reconstruct policy: not_required

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | documentation | docs_only | none | OpenSpec válido y pruebas documentales aprobadas |
