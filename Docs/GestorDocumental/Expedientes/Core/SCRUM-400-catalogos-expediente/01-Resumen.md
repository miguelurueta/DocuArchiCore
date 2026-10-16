# SCRUM-400 - Modelo de creación y catálogos de expediente

> Vigencia SCRUM-424: [actualización as-built](SCRUM-424-Actualizacion-As-Built.md).

## Alcance implementado

API autenticada para preparar el formulario de creación. Expone el modelo inicial, catálogos de tipos, conservación, fondos, ciclos, organigramas y áreas; los cuatro textos genéricos usan autocomplete diferido.

No crea expedientes, no modifica tablas ni precarga series/subseries; el autocomplete retorna sugerencias textuales y no crea una identidad relacional.

## Repositorios revisados

| Repositorio | Responsabilidad |
|---|---|
| DocuArchi.Api | Controllers, rutas HTTP, autorización, mapeo HTTP y DI |
| MiApp.Services | reglas, alcance, permisos, composición y DTO mapping |
| MiApp.Repository | consultas con `IDapperCrudEngine` y `QueryOptions` |
| MiApp.DTOs | contratos de respuesta |
| DocuArchiCore | OpenSpec, pruebas, E2E y documentación |
| MiApp.Models | revisado; sin cambios porque no existe persistencia nueva |

## Seguridad

Todos los controllers tienen `[Authorize]`. El tenant se obtiene exclusivamente del claim `defaulalias`. `ExpedienteCreateModelService.GetAsync` exige `gd.exp.registrar`. El alcance organizacional se calcula con `IInstrumentoArchivisticoScopePolicy`; un `organigramaId` del cliente es filtro solicitado, nunca fuente de autoridad.
