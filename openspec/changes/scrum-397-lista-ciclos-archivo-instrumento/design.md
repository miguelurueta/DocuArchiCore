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
}
```

## Reglas Funcionales

- Validar `idInstrumento > 0`.
- Resolver tipo de instrumento desde backend.
- Filtrar ciclos por tipo/instrumento segun legacy.
- No inventar ciclos si no hay configuracion.
- No interpretar `estado_ciclo_archivo` como booleano: el esquema real lo usa como código de ciclo y el legacy lo compara con `id_tipo_instrumento`.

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

## Decisiones De Diseño Verificadas

- **D-01 — Contrato HTTP.** Se agregará `GET /api/instrumentos-archivisticos/{idInstrumento:int}/ciclos`; el cliente solo aporta el identificador del instrumento. El alias empresarial y el contexto de usuario se obtienen en backend.
- **D-02 — Fuente del tipo.** El servicio valida `idInstrumento > 0`, resuelve la existencia y el tipo del instrumento en la conexión empresarial autenticada, y no confía en un tipo enviado por el cliente.
- **D-03 — Semántica legacy.** `ClassGaExpediente.Lista_ciclo_archivo_instrumento(Integer, DropDownList, UpdatePanel)` consulta `ra_de_tipos_ciclos_archivo` mediante `estado_ciclo_archivo = id_tipo_instrumento`. El comportamiento verificable es un catálogo por tipo de instrumento, aunque el nombre de la columna sugiera estado.
- **D-04 — Sin ciclos inventados.** Una consulta válida sin filas retorna `200` con colección vacía. No se agrega el elemento visual vacío que el legacy añadía al `DropDownList`.
- **D-05 — Sin campo Activo.** El esquema real solo contiene `Id_tipos_ciclo_archivo:int unsigned`, `Nombre_Tipo_ciclo_archivo:varchar(60)` y `estado_ciclo_archivo:int`; no existe una fuente booleana de actividad. `CicloArchivoDto` no incluirá `Activo` y ninguna capa fabricará ese valor.
- **D-06 — Errores.** ID inválido produce `400`, ausencia de autenticación `401`, instrumento inexistente en el contexto empresarial `404` y fallo inesperado `500` sanitizado. Los errores conservan `requestId`, `Code`, `UserMessage` y `metaStatus`.
- **D-07 — Capas.** Controller → service → repository → `DapperCrudEngine`; no habrá SQL en controller/service, alias desde frontend, Session ni consumo del ASMX/VB legacy.
- **D-08 — Datos.** Las consultas usan `QueryOptions` y parámetros. El repository proyecta filas internas y el servicio construye el DTO público.
- **D-09 — Pruebas focales.** Habrá tests unitarios, repository, contrato HTTP/JSON, arquitectura, DI y sanitización con filtro `InstrumentoArchivisticoCiclo`.
- **D-10 — E2E real obligatoria.** El runner levanta una API integrada aislada, autentica un usuario real, descubre instrumentos reales TRD y TVD, obtiene el tipo desde MySQL, compara respuesta completa con `ra_de_tipos_ciclos_archivo`, valida vacío y 400/401/404, y emite un contrato JSON sin secretos. Si falta TRD, TVD o cualquier precondición declarada obligatoria, la prueba falla o queda bloqueada; nunca aprueba por omisión.
- **D-11 — Diagrama técnico como entregable ejecutable.** La documentación incluirá un esquema de texto con cajas, flechas y decisiones para el recorrido Cliente → Controller → Service → Repository → Respuesta. La versión final identificará únicamente clases, interfaces, métodos, parámetros, retornos, validaciones, seguridad, filtros, bifurcaciones y códigos HTTP presentes en el código terminado. Cada símbolo tendrá trazabilidad a archivo y firma, y la prueba documental estructural impedirá aprobar referencias inexistentes o desactualizadas.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-397-lista-ciclos-archivo-instrumento.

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

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO y contract tests aprobados |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs | repository tests y consulta parametrizada aprobados |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | pruebas de servicio y errores aprobadas |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Repository, MiApp.Services | contrato, DI y Swagger aprobados |
| 5 | DocuArchiCore | final_integration | full_reconstruct | todos los anteriores | suite focal, E2E real, documentación y reconstrucción completa aprobadas |
