## Context

- Jira issue key: SCRUM-397
- Jira summary: LISTA-CICLOS-ARCHIVO-INSTRUMENTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-397

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT-04-BE-INSTRUMENTOS-CICLOS-ARCHIVO

## Objetivo

Extender instrumentos archivisticos para consultar ciclos de archivo por instrumento.

Endpoint:

```http
GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos
```

Wrapper:

```text
AppResponses<List<CicloArchivoDto>>
```

## Rol Esperado

Actua como arquitecto backend senior .NET. Aplicar `AppResponses<T>`, `[ApiController]`, `[Authorize]`, Swagger/OpenAPI, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Sanitizacion, `DapperCrudEngine`, `QueryOptions`, DI modular, pruebas focales y documentacion tecnica.

## CONTEXTO

Depende de la base de PROMPT-02. No mezclar con retencion: ciclos es catalogo/consulta; retencion es calculo.

Legacy obligatorio:

```text
ClassGaExpediente.Lista_ciclo_archivo_instrumento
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
MiApp.DTOs/DTOs/GestionDocumental/InstrumentosArchivisticos/CicloArchivoDtos.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoCicloService.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoCicloService.cs
MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoCicloRepository.cs
MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoCicloRepository.cs
```

## DTO

```csharp
public sealed class CicloArchivoDto
{
    public int IdCiclo { get; set; }
    public string NombreCiclo { get; set; } = string.Empty;
    public int IdInstrumento { get; set; }
    public int IdTipoInstrumento { get; set; }
    public string TipoInstrumento { get; set; } = string.Empty;
    public bool Activo { get; set; }
}
```

## Reglas Funcionales

- Validar `idInstrumento > 0`.
- Resolver tipo de instrumento desde backend.
- Filtrar ciclos por tipo/instrumento segun legacy.
- No inventar ciclos si no hay configuracion.
- No retornar ciclos inactivos salvo requerimiento explicito.

## Acceso A Datos

Usar `DapperCrudEngine`, `QueryOptions`, parametros y `DefaultAlias` backend. Prohibido concatenar SQL con input del usuario.

## RESTRICCIONES CRITICAS

- No implementar listado/detalle, series ni retencion en este prompt.
- No inventar ciclos si no existen en metadata.
- No aceptar alias de base de datos desde frontend.
- No acceder a repositories desde controller.
- No consumir ASMX legacy ni usar Session.
- Prohibido concatenar SQL.

## Pruebas Obligatorias

- Prueba unit: normalizacion de tipo de instrumento antes de consultar ciclos.
- Instrumento TRD retorna ciclos esperados.
- Instrumento TVD retorna ciclos esperados.
- Instrumento inexistente retorna error funcional.
- Sin ciclos retorna lista vacia o error funcional documentado.
- Repository sanitiza errores.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "InstrumentoArchivisticoCiclo"
dotnet build DocuArchiCore.sln
```

## Observabilidad

Registrar `requestId`, `usuarioId`, `fase/stage`, `durationMs`, `errorCode`, `metaStatus`. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

## CRITERIOS DE ACEPTACION

- Endpoint retorna `AppResponses<List<CicloArchivoDto>>`.
- Ciclos se filtran por instrumento/tipo.
- Controller no contiene SQL.
- Pruebas focales pasan.
- Documentacion tecnica actualizada.

## DOCUMENTACION TECNICA

Ruta:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-000-instrumentos-ciclos-archivo/
```

Debe contener `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`. Documentar funciones, parametros, retorno y errores.

## Entregable Final

Endpoint de ciclos, DTO, service, repository, pruebas individualizadas y documentacion.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-397-lista-ciclos-archivo-instrumento.

## PR Composition Strategy

Strategy: pending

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

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |