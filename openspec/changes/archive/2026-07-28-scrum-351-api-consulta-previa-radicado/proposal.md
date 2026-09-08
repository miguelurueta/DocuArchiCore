## Why

SCRUM-351 requiere implementar la consulta paginada de radicados previos para el workbench de radicacion, compatible con el patron frontend `useDynamicUiTableQuery` + `AppTable`.

La fuente tecnica obligatoria es:

```text
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-02-QUERY-RADICADOS-CONSULTA-PREVIA-APPTABLE.md
```

El alcance migra la consulta legacy asociada a `Button_consulta_val_radicacion` y `GridView_val_radicacion`, pero sin trasladar WebForms, postbacks, HTML, ids legacy, `FindControl`, SQL concatenado ni paginacion/sort por `__doPostBack`.

## What Changes

- Crear endpoint `POST /api/radicacion/consulta-previa/query`.
- Retornar `AppResponses<DynamicUiTableDto>`, no DTO plano de filas/paginacion.
- Validar `idPlantilla`, `tipo`, paginacion, filtros y sort contra metadata de la estructura BE-01.
- Soportar busqueda general por `search` sin exigir `nombreCanonico`, aplicandola a campos fijos y dinamicos visibles/consultables de tipo texto.
- Construir columnas, filas, paginacion, sorting, `CellActions` y `MenuActions` compatibles con AppTable.
- Incluir columna `acciones` y las acciones de fila:
  - `detalle_radicado`
  - `copiar_datos_radicado`
  - `anexar_expediente`
  - `relacionar_radicado`
- Implementar controller, DTOs, modelos internos, services, repositories, DI modular, catalogo/factory de errores, Swagger/OpenAPI, pruebas focales y E2E real.
- Crear documentacion tecnica enterprise bajo `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-351-query-radicados-consulta-previa-apptable/`.

## Capabilities

### New Capabilities

- `jira-scrum-351`: Consulta previa de radicados con filtros dinamicos, paginacion server-side y contrato AppTable.

### Modified Capabilities

- `consulta-previa-radicado`: se agrega el flujo de query paginado sobre la estructura de campos ya definida por BE-01/SCRUM-350.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-351
- OpenSpec change path: `openspec/changes/scrum-351-api-consulta-previa-radicado/`
- Prompt fuente: `Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-02-QUERY-RADICADOS-CONSULTA-PREVIA-APPTABLE.md`
- Repos impactados:
  - `DocuArchi.Api`
  - `MiApp.DTOs`
  - `MiApp.Models`
  - `MiApp.Services`
  - `MiApp.Repository`
  - `DocuArchiCore`
- Frontend esperado: `DocuArchiCore.react` consume el contrato mediante `DynamicUiTableDto`; no se implementa frontend en este cambio backend.
