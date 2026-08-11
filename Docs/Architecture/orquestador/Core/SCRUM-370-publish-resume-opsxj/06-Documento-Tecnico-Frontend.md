# Documento técnico frontend — no_aplica

## Objetivo

Declarar el contrato CLI/JSON que una futura UI podría consumir, sin requerir cambio frontend en SCRUM-370.

## Seguridad

No se envían tokens al frontend; la ejecución ocurre en el entorno autorizado del operador.

## Tabla De Flujo

| Acción | Entrada | Resultado |
|---|---|---|
| Reanudar | issue + `-Resume` | Estado por repo y siguiente acción. |
| Auto merge | `-Resume -AutoMerge` | Merge solo con checks successful. |

## Request y Response

Request no_aplica HTTP; comando CLI. Response no_aplica HTTP; JSON opcional con `status`, `repos`, SHA y error seguro.

## Estados UI

Una UI futura puede mostrar `waiting_dependencies`, `ci_pending`, `ci_failed`, `ready_to_merge`, `merged` y `blocked`.

## Manejo De Errores

Presentar `errorCode` y `nextAction`; nunca intentar inferir merge desde un diff.

## Valores Que Frontend Debe Conservar

PR URL, SHA, fecha de merge, `dependencySha`, estado y `flowRunId`.

## Checklist

- No aplica endpoint, controller ni DTO frontend.
- Usar salida JSON, no parsear `sync.md`.
- No exponer secretos.

No hay componente frontend, menú, vista ni contrato HTTP que implementar. El operador invoca OPSXJ mediante CLI; el JSON opcional permite a futuras interfaces presentar estado y siguiente acción sin interpretar Markdown.
