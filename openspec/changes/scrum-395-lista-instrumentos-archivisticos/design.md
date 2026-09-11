## Context

- Jira issue key: SCRUM-395
- Jira summary: LISTA-INSTRUMENTOS-ARCHIVISTICOS
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-395

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT-02-BE-INSTRUMENTOS-ARCHIVISTICOS-LISTADO-DETALLE

Ruta absoluta:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Expediente\PROMPT-02-BE-INSTRUMENTOS-ARCHIVISTICOS-LISTADO-DETALLE.md
```

## Objetivo

Implementar la base backend de instrumentos archivisticos: listado gobernado por scope y detalle por `idInstrumento`. Esta es la base compartida que luego consumen series, ciclos, retencion, crear expediente y editar expediente.

No implementar en este prompt series, ciclos ni calculo de retencion.

## Rol Esperado

Actua como arquitecto backend senior .NET del ecosistema DocuArchiCore, especialista en Gestion Documental, TRD/TVD, permisos por alcance, `DapperCrudEngine`, `QueryOptions` y migracion quirurgica de reglas legacy VB.NET.

Debe aplicar el estandar enterprise del backend: `AppResponses<T>`, `[ApiController]`, `[Authorize]`, Swagger/OpenAPI, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, sanitizacion, extension method modular de DI, pruebas unitarias, pruebas focales y documentacion tecnica completa.

## CONTEXTO

El instrumento archivistico no es un catalogo plano. Condiciona organigrama, area, tipo TRD/TVD, series, ciclos y retencion. Este prompt crea solo el nucleo de consulta de instrumentos y la policy de scope.

La API debe quedar en Gestion Documental, no en Radicacion.

## Evidencia Legacy A Preservar

Ruta raiz legacy:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\
```

Referencias obligatorias:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\ClassGaGestionInstrumento.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\Class_ra_registro_instrumento_archivistico.vb
```

Funciones legacy:

```text
ClassGaGestionInstrumento.Lista_instrumentos_archivisticos
ClassGaGestionInstrumento.Lista_instrumentos_archivisticos_activos
ClassGaGestionInstrumento.Lista_instrumentos_archivisticos_activos_default
ClassGaGestionInstrumento.Lista_instrumentos_producion_documental_manager
ClassGaGestionInstrumento.Lista_instrumentos_producion_documental
ClassGaGestionInstrumento.Solicita_id_organigrama_instrumento
Class_ra_registro_instrumento_archivistico.Retorna_id_instrumento_activo
Class_ra_registro_instrumento_archivistico.Retorna_id_tipo_instrumento
Class_ra_registro_instrumento_archivistico.Retorna_nombre_instrumento
```

## Endpoints Propuestos

```http
GET /api/instrumentos-archivisticos?organigramaId=1&soloActivos=true
GET /api/instrumentos-archivisticos/{idInstrumento}
```

Wrappers obligatorios:

```text
AppResponses<List<InstrumentoArchivisticoDto>>
AppResponses<InstrumentoArchivisticoDetalleDto>
```

## Contrato Del Controller

Ruta fisica canonica obligatoria:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs
```

El controller debe exigir:

- `[ApiController]`.
- `[Authorize]`.
- `ActionResult<AppResponses<T>>`.
- Swagger/OpenAPI con request, response, codigos HTTP y `AppResponses<T>`.
- `requestId` desde `HttpContext.TraceIdentifier`.
- usuario actual desde servicios de seguridad.
- permisos antes de ejecutar casos de uso.

No SQL, no acceso directo a repositories, delegar a service/use case.

## Contrato De Errores

Usar:

```text
ErrorCatalog
ErrorDescriptor
ErrorResponseFactory
Tests
Sanitizacion
```

Errores con `requestId`, `Code`, `UserMessage`, `metaStatus` o `meta.Status`. No exponer SQL, stack traces, rutas fisicas, tokens, passwords, connection strings, contenido documental ni SQL sensible.

## Inyeccion De Dependencias

Registrar por extension method:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/InstrumentosArchivisticosServiceCollectionExtensions.cs
```

`Program.cs` solo:

```csharp
builder.Services.Add<Modulo>(builder.Configuration)
builder.Services.AddInstrumentosArchivisticos(builder.Configuration)
```

## DTOs Sugeridos

```csharp
public sealed class InstrumentoArchivisticoDto
{
    public int IdInstrumento { get; set; }
    public string NombreInstrumento { get; set; } = string.Empty;
    public int IdTipoInstrumento { get; set; }
    public string TipoInstrumento { get; set; } = string.Empty;
    public int? IdOrganigrama { get; set; }
    public bool Activo { get; set; }
    public string ScopeEfectivo { get; set; } = "ORGANIGRAMA";
}

public sealed class InstrumentoArchivisticoDetalleDto : InstrumentoArchivisticoDto
{
    public string? Descripcion { get; set; }
}
```

## Rutas Canonicas Esperadas

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
```

```text
DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs
MiApp.DTOs/DTOs/GestionDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoDtos.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoQueryService.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoQueryService.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoScopePolicy.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoScopePolicy.cs
MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoRepository.cs
MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRepository.cs
```

## Reglas Funcionales

- `soloActivos=true` filtra `Estado_instrumento = 1`.
- Manager (`GA_MANAGER_GESTION` o permiso moderno equivalente) lista instrumentos activos globales.
- No manager lista por organigrama/area permitidos.
- El frontend no decide `scope=GLOBAL`.
- Normalizar tipo: `1 => TRD`, `2 => TVD`, otro => `DESCONOCIDO`.
- `GET /{idInstrumento}` valida `idInstrumento > 0`, existencia y estado.

## Reglas De Acceso A Datos

- Usar `DapperCrudEngine`.
- Usar `QueryOptions`.
- Usar parametros; queda prohibido concatenar SQL con input del usuario.
- `DefaultAlias` viene del backend/claim, nunca del frontend.
- No copiar SQL legacy literalmente si existe forma segura con `QueryOptions`.

## RESTRICCIONES CRITICAS

- No implementar series, ciclos ni retencion en este prompt.
- No ubicar estas APIs bajo Radicacion.
- No confiar scope al frontend.
- No aceptar alias de base de datos desde frontend.
- No exponer nombres legacy defectuosos en DTOs publicos.
- No acceder a repositories desde controller.
- No consumir ASMX legacy ni usar Session.
- Prohibido concatenar SQL.

## Pruebas Obligatorias

- Prueba unit: policy manager resuelve scope global.
- Manager lista todos los instrumentos activos.
- No manager filtra por organigrama.
- No manager no puede forzar global desde querystring.
- `soloActivos=true` filtra inactivos.
- Tipo `1` se normaliza a `TRD`.
- Tipo `2` se normaliza a `TVD`.
- Detalle inexistente retorna error funcional.
- Error repository queda sanitizado.
- E2E real de listado y detalle con usuario manager y usuario restringido por organigrama.
- Evidencia E2E registra status HTTP, requestId, contrato sanitizado y commit probado.

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "InstrumentoArchivisticoQuery|InstrumentoArchivisticoScope"
dotnet build DocuArchiCore.sln
```

## Observabilidad

Registrar `requestId`, `usuarioId`, `fase/stage`, `durationMs`, `errorCode`, `metaStatus`. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

## CRITERIOS DE ACEPTACION

- Listado y detalle usan `AppResponses<T>`.
- Controller usa `[ApiController]`, `[Authorize]` y Swagger/OpenAPI.
- Controller no contiene SQL ni repository directo.
- Repository usa `DapperCrudEngine`, `QueryOptions` y parametros.
- Scope efectivo se resuelve en backend.
- Pruebas focales pasan.
- Build pasa.
- Documentacion tecnica queda actualizada.

## DOCUMENTACION TECNICA

Ruta obligatoria:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-000-instrumentos-archivisticos-listado-detalle/
```

Debe contener `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `03-Modelo-De-Requerimientos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`.

La documentacion de funciones, parametros, retorno y errores debe cubrir controller, service, policy y repository. Si existe documentacion previa, ubicar documentacion existente y actualizar documentacion existente; si no se encuentra, solicitar ruta al usuario.

## Entregable Final

Endpoints de listado/detalle, DTOs, query service, scope policy, repository, DI, errores, pruebas focales, build, Swagger/OpenAPI y documentacion.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-395-lista-instrumentos-archivisticos.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: dto-service-api-core

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: required in `DocuArchiCore` after satellite PRs merge.

Full reconstruct policy: final_pr_only

The DocuArchiCore implementation PR must validate the complete solution against the merged satellite repositories without creating implementation PRs in traceability-only repositories.

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO build and contract tests |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs | repository build and focused tests |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | service/policy tests |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services, MiApp.Repository | API/DI build and contract tests |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | complete build, focal tests, docs and OpenSpec validation |

### Impact classification

- `MiApp.DTOs`: implementation required for public list/detail DTOs.
- `MiApp.Repository`: implementation required for `DapperCrudEngine`/`QueryOptions` access.
- `MiApp.Services`: implementation required for query service and scope policy.
- `DocuArchi.Api`: implementation required for controllers and module DI registration.
- `DocuArchiCore`: integration required for full reconstruct, tests and technical documentation.
- `MiApp.Models`: implementation only if inspection proves the persistence model is absent; otherwise traceability only.
- `DocuArchiCore.Abstractions` and `DocuArchiCore.Web`: no code change unless compile-time inspection proves a contract dependency.

The implementation PR must not expand into the traceability-only repositories without a separately approved design change.
