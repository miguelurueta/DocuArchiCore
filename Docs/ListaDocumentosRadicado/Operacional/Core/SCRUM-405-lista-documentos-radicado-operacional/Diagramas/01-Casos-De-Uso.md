# Casos de uso implementados

Alcance base SCRUM-405/SCRUM-407, conservado como antecedente. Para los cinco resolutores y menú ampliado ver [diagrama vigente SCRUM-503](../../SCRUM-503-listado-documental-permisos-acciones/Diagramas/01-Casos-De-Uso.md), [inventario actual](../../SCRUM-503-listado-documental-permisos-acciones/19-Inventario-Tecnico.md) y [contrato](../05-Contratos-Api.md). Esta actualización no atribuye los resultados históricos a la ampliación.


Convención: `EXT:` representa actores externos y `CONCEPT:` casos de uso; por ello no se resuelven contra ensamblados. Los símbolos compilados se escriben entre backticks en las tablas y se trazan a su archivo.

```mermaid
flowchart LR
  Cliente[EXT:Cliente autenticado] -->|ResolutionSource RADICACION| Radicacion[CONCEPT:UC1 listar contexto RADICACION]
  Cliente -->|ResolutionSource WORKFLOW| Workflow[CONCEPT:UC2 listar contexto WORKFLOW]
  Cliente -->|endpoint CONSULTA| Consulta[CONCEPT:UC3 consulta fail closed]
  Radicacion --> Operacional[CONCEPT:POST operacional query]
  Workflow --> Operacional
  Consulta --> ConsultaApi[CONCEPT:POST consulta query]
```

## UC1 — Listar documentos de un radicado autorizado

| Elemento | Implementación comprobada |
|---|---|
| Actor | Cliente con JWT válido. |
| Precondiciones | Claims `defaulalias`, `usuarioid`, `login` e `IdUsuarioRadicador`; `Radicado`; `ResolutionSource=RADICACION`; sin ruta/tarea Workflow; `Tipo` nulo, `entrante` o `saliente`; scope `documentsOnly`. |
| Endpoint | `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query`; `[Authorize]`; body `ListaDocumentosRadicadosTreeQueryRequestDto`; salida `AppResponses<object>`. |
| Flujo principal | `ListaDocumentosRadicadosOperacionalController.Query` → `IListaDocumentosRadicadosOperacionalService.QueryAsync` → `IContextoDocumentalRadicadoService.ResolveAsync` → `IContextoDocumentalRepository.ResolveRadicacionAsync` → `IListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync` → evaluación por fila → HTTP 200. |
| Regla de acceso | El repositorio filtra simultáneamente `r.consecutivo_radicado` e `r.id_usuario_radicado`; una segunda consulta distingue inexistente (404) de existente sin propiedad (403). No hay permiso manager. |
| Alternativas | Tipo informado agrega filtro `t.tipo_tramite_entrante_saliente` (1 entrante, 2 saliente); cero documentos devuelve 200 con `Rows=[]`; `IncludeConfig=false` devuelve `DynamicUiRowsOnlyDto`. |
| Errores | 400 solicitud/contexto inválido; 401 JWT; 403 claim o propiedad; 404 radicado; 409 ambigüedad/gabinete/campo/fuente; 422 scope; 500 datos/configuración/excepción. |
| Resultado | Tabla Dynamic UI o filas; `CanDelete` calculado por documento; `agregar_item` no se anuncia; `eliminar_item` sólo aparece si alguna fila es eliminable. |

## UC2 — Listar documentos de una tarea Workflow autorizada

| Elemento | Implementación comprobada |
|---|---|
| Actor | Cliente con JWT válido y login relacionado con la tarea. |
| Precondiciones | Claims generales y `defaulaliaswf`; `ResolutionSource=WORKFLOW`; `IdRutaWorkflow>0`; `IdTareaWorkflow>0`; `Tipo=null`; `SourceModule=WORKFLOW`; scope `documentsOnly`. |
| Endpoint y participantes | Mismo endpoint/controller/servicio operacional; resolución mediante `WorkflowContextResolver.ResolveAsync`, `IContextoDocumentalRepository.ResolveWorkflowTaskAsync` y `ResolveWorkflowCabinetAsync`. |
| Flujo principal | Resuelve identidad Workflow desde `usuarioid`; resuelve nombre seguro en `rutas_workflow`; consulta la tarea vigente en `estados_tarea_workflow` unida a `DAT_ADIC_TAR{RouteName}`; contrasta radicado, ruta, actividad, estados y asignación según `WorkflowAccessMode`; resuelve gabinete; confirma `ENLASE`; lista y evalúa capacidades. |
| Alternativas/errores | Ruta/tarea/gabinete ausente: 404; más de una tarea/configuración ambigua: 409 o 500 según estado devuelto; radicado distinto: 409; login sin relación: 403; los demás códigos coinciden con UC1. |
| Resultado | HTTP 200 con contrato operacional Dynamic UI y correlación. |

## UC3 — Consulta documental fail closed

| Elemento | Implementación comprobada |
|---|---|
| Actor | Consumidor de consulta autenticado. |
| Endpoint | `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query`. |
| Flujo | `ListaDocumentosRadicadoService.SolicitaListaDocumentosRadicadosTreeAsync` fuerza `SourceModule=CONSULTA` y `DocumentRelationScope=documentsOnly`, aunque el cliente envíe valores operacionales. |
| Resultado | Listado/visualización sin capacidad de eliminación: `MapRows` recibe capacidades nulas y produce `CanDelete=false`. |
| Límite | Este cambio no agrega UI React ni un segundo DELETE. |

## Trazabilidad

UC1/UC2 se respaldan en los archivos del controller operacional, servicio operacional, servicio de contexto y ambos repositorios listados en `../04-Inventario-Tecnico.md`. UC3 se respalda en MiApp.Services `Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadoService.cs`.
