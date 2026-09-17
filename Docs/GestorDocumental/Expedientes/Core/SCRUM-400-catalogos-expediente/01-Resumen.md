# SCRUM-400 - Modelo de creación y catálogos de expediente

## Alcance implementado

API autenticada de solo lectura para preparar el formulario de creación de expediente. Expone un modelo inicial agregado y catálogos independientes de tipos de expediente, tipos de unidad documental, unidades de conservación, fondos, ciclos, organigramas, áreas y búsqueda diferida de responsables.

No crea expedientes, no modifica tablas, no precarga responsables, series ni subseries y no incorpora el frontend en este cambio.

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
