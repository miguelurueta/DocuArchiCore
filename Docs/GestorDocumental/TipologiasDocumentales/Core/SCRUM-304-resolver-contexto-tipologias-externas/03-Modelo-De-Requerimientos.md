# Modelo De Requerimientos

## Requerimientos funcionales

| ID | Requerimiento | Verificacion |
|---|---|---|
| RF-01 | Mantener compatibilidad con SCRUM-303 | Tests directos por contexto |
| RF-02 | Resolver `WORKFLOW` sin `IdTipoTramite` | Test con `IdTareaWf`; backend resuelve `IdRutaWf` desde `INICIO_TAREAS_WORKFLOW` y luego resuelve `NombreRutaWorkflow` |
| RF-03 | Resolver tramite externo por `nombre_tramite` y `tipo_tramite = 2` | Test de fallback |
| RF-04 | Resolver expediente por `RadicadoExterno` | Test de produccion por expediente |
| RF-05 | Resolver expediente por `Matricula` y `NombreGabinete` | Test SII/cache |
| RF-06 | Retornar error funcional si no hay contexto | Test `TIPDOC-CTX-NOT-RESOLVED` |

## Requerimientos no funcionales

| ID | Requerimiento | Verificacion |
|---|---|---|
| RNF-01 | Usar `DapperCrudEngine + QueryOptions` | Revision de repository |
| RNF-02 | Validar tabla dinamica centralizadamente | Tests de `DynamicTableQueryOptions` |
| RNF-03 | Logs estructurados con fuente de resolucion | Tests/log review |
| RNF-04 | DI modular | Test o inspeccion de `GestorDocumentalServiceCollectionExtensions` |
| RNF-05 | E2E viva opt-in | Reporte `summary.json` |
| RNF-06 | Documentacion por codigo tocado | Revision documental |

## Errores funcionales

| Codigo | Cuando aplica | Mensaje usuario |
|---|---|---|
| `TIPDOC-CTX-NOT-RESOLVED` | No se pudo resolver contexto documental | No fue posible resolver el contexto documental para consultar tipologias. |
| `TIPDOC-PARAM-REQUIRED` | Faltan parametros obligatorios | Faltan parametros requeridos para consultar tipologias. |
| `TIPDOC-CONTEXT-INVALID` | Contexto no canonico | El contexto documental no es valido. |
| `TIPDOC-REPOSITORY-FAILED` | Error tecnico sanitizado | No fue posible consultar tipologias documentales. |

## Invariantes

- `tipo_doc_series.Id_Tipo_Doc_Series` sigue siendo el `Id` publico.
- `ID_TIPO_DOCUMENTAL_CHEQUEO` no sale por API.
- Un resultado vacio exitoso solo es valido cuando el contexto fue resuelto y la consulta real no encontro tipologias.
- Si el contexto no se pudo resolver, la respuesta debe ser error funcional.
