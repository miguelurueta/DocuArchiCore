## Context

- Jira: SCRUM-396 - LISTA-SERIES; depende del listado/detalle de instrumentos de SCRUM-395.
- Repositorios: `DocuArchi.Api`, `MiApp.DTOs`, `MiApp.Services`, `MiApp.Repository` y `DocuArchiCore` (tests, E2E y docs).
- Paridad legacy revisada en `D:/imagenesda/DocuachiNet/DocuArchiNet`: `Class_series_documentales`, `Class_remit_dest_interno`, `ClassGestionDocumental` y `Class_ra_pro_permisos_niveles`.
- El legacy relaciona series con instrumento y área; maneja área principal, áreas adicionales permitidas y permisos operativos sobre niveles. No se encontró permiso directo por serie.

## Scope

Implementar la consulta autenticada de series de un instrumento aplicando en backend el alcance organizacional. La política será idéntica para TRD y TVD. Quedan fuera CRUD, ciclos, retención, cambios al modelo de permisos, ASMX/WebForms y lógica ajena al endpoint.

## Decisions

### D-01 — Contrato sin área del cliente

```http
GET /api/instrumentos-archivisticos/{idInstrumento}/series
```

No acepta `areaId`: el frontend no define ni amplía autorización.

### D-02 — Contexto resuelto en backend

El servicio obtiene `usuarioId`, alias empresarial y condición manager desde el contexto autenticado; para restringidos consulta el organigrama activo mediante ese alias. La implementación no materializa ni recibe un `empresaId` en este flujo.

### D-03 — Manager

Lista todas las series del instrumento accesible mediante el alias empresarial autenticado, sin filtro ni permiso individual por área. El flujo manager no aplica una comprobación adicional de organigrama.

### D-04 — Usuario restringido

El backend calcula la unión de área principal y áreas adicionales permitidas en el organigrama aplicable. Los permisos sobre niveles/expedientes no son permisos directos sobre series. Un área de propietario efectivo solo aplica cuando otro caso de uso aporta internamente un nivel ya autorizado; este endpoint no recibe ni infiere `idNivel` desde el cliente.

### D-05 — TRD y TVD

Ambos tipos aplican exactamente D-03/D-04. Se reemplaza deliberadamente la diferencia encontrada en un flujo TVD legacy.

### D-06 — Autorización por área

Una serie es visible cuando pertenece al instrumento y a un área autorizada. No hay permiso individual por serie. Si hay alcance autorizado pero no coincidencias, el resultado es lista vacía.

### D-07 — Resultados

- `400`: `idInstrumento <= 0`.
- `401`: sin autenticación válida.
- `403`: usuario restringido sin áreas autorizadas en el organigrama activo.
- `404`: instrumento inexistente o no visible en el contexto empresarial/organizacional, respetando la semántica anti-enumeración de SCRUM-395.
- `200` con `Data=[]`: autorizado sin coincidencias.
- `200` con datos: series reales autorizadas.
- `500`: error inesperado sanitizado.

### D-08 — Salida

`Task<ActionResult<AppResponses<IReadOnlyList<InstrumentoArchivisticoSerieDto>>>>`, donde el DTO contiene `IdSerie:int`, `CodigoSerie:string`, `NombreSerie:string`, `IdInstrumento:int`, `IdArea:int?` y `Seleccionable:bool`. No existe `areaAplicadaId` único porque puede haber múltiples áreas autorizadas.

### D-09 — Capas y datos

Controller: HTTP/Swagger/delegación. Service/policy: contexto y autorización. Repository: instrumento, áreas y series. DTO: serialización. DI: extensión modular existente. El repository usa `DapperCrudEngine`, `QueryOptions`, alias backend y parámetros; quedan prohibidos SQL concatenado, alias/alcance del cliente, `Session`, ASMX y repositories desde controller.

### D-10 — E2E reales

Los E2E arrancan la API integrada y consultan la base configurada. Deben comprobar IDs, nombres y áreas reales, no solo HTTP: manager multiárea cuando existan datos, restringido con área principal/adicional, ausencia de series no autorizadas, misma política TRD/TVD, vacío autorizado e instrumento inexistente. Si falta una precondición obligatoria, fallan o se reportan bloqueados; nunca como falso positivo. Generan reportes JSON/HTML sin secretos.

## Flow

```text
Cliente autenticado
  | GET /api/instrumentos-archivisticos/{idInstrumento}/series
  v
Controller valida id y delega
  v
Servicio resuelve usuario + alias empresarial + manager
  | Restringido: resuelve organigrama activo
  +-- instrumento inexistente o no visible --------------> 404
  v
¿Manager?
  | Sí: todas las áreas del instrumento
  | No: área principal + áreas adicionales permitidas
  |     +-- sin área aplicable ----------------------------> 403
  v
Repository consulta instrumento + alcance calculado
  v
TRD y TVD usan la misma política
  +-- sin coincidencias ----------------------------------> 200 Data=[]
  +-- coincidencias --------------------------------------> 200 series reales
```

## Traceability

| Decisión | Área moderna | Evidencia/razón |
|---|---|---|
| D-01/D-02 | API y Services | área derivada del usuario en legacy |
| D-03 | Services/Repository | consulta legacy por instrumento |
| D-04/D-06 | Services/Repository | área principal y `ra_area_departamento_permitida_usuario_gestion` |
| D-05 | Services/tests | decisión funcional confirmada TRD=TVD |
| D-07/D-08 | API/DTO/tests | contratos de SCRUM-395 y `AppResponses<T>` |
| D-09 | todos los repos | `OPSXJ_BACKEND_RULES.md` |
| D-10 | Core/E2E | escenarios reales de SCRUM-395 como base |

## Risks

- Datos E2E insuficientes: registrar precondiciones y bloqueos reales.
- Fuga entre áreas/empresas: calcular alcance antes de consultar y probar exclusión.
- Semántica 403/404: fijada por contract tests; `404` evita enumerar instrumentos no visibles y `403` identifica ausencia de áreas autorizadas.
- SQL legacy inseguro: conservar solo regla funcional, nunca implementación concatenada.

## PR composition

`multi_repo_compatible_sequence`, plantilla `dto-service-api-core`: DTOs → Repository → Services → API → Core (tests, E2E, docs y evidencia).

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
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO build and contract tests |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs | repository build and focused tests |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | service and policy tests |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Repository, MiApp.Services | API, DI and contract tests |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | complete build, focal tests, E2E, docs and OpenSpec validation |

Impact classification:

- `MiApp.DTOs`, `MiApp.Repository`, `MiApp.Services` y `DocuArchi.Api`: `implementation_required` por diffs funcionales reales.
- `DocuArchiCore`: integración final, pruebas, E2E, documentación y evidencia.
- `MiApp.Models`: `traceability_only`; no hay cambio de modelo.
- `DocuArchiCore.Abstractions` y `DocuArchiCore.Web`: `no_code_change`.
