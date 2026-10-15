# SCRUM-376 — Resumen de alcance

SCRUM-375 queda como cambio documental/OpenSpec. Su objetivo es fijar el contrato y
la exploración del preview de capacidades de terminación, sin implementar comandos ni
escrituras.

## Decisiones vigentes

- La política funcional existente de Radicación decide las capacidades disponibles.
- Las tablas `actividades_disponibles_envio` (Ruta) y
  `wf_registro_conectores_actividades_envio_flujo_trabajo` (Flujo) aportan conectores,
  destinos y requisitos técnicos; no determinan por sí solas la operación funcional.
- El cliente solicita explícitamente la capacidad; el backend valida tarea, política,
  origen Ruta/Flujo, conector y reglas mediante resolvers especializados.
- `wf_transicion_clasificacion` y su SQL no pertenecen a este SCRUM.
- Terminación, AutoTerminar ejecutable, Reasignación, Final, DA, eventos, outbox y
  notificaciones quedan para cambios posteriores.

## Evidencia

La trazabilidad completa se encuentra en
`Docs/Architecture/Workflow/Terminar/Exploracion/exploracion-consolidada-legacy-y-flujo-nuevo.md`
y en los prompts backend asociados.

## SCRUM-376 — conectores y reglas

Se implementó la lectura parametrizada de conectores Ruta/Flujo, contratos tipados,
resolución determinista y validación declarativa sin efectos de terminación. El cambio
usa las tablas heredadas confirmadas por DDL y deja la operación de cerrar tareas para
un cambio posterior.

## Límite frente a SCRUM-377

SCRUM-376 es únicamente el antecedente de lectura para los conectores y las reglas.
No abre una transacción de escritura, no cierra `estados_tarea_workflow`, no crea
sucesoras, no actualiza Radicación, no registra auditoría y no reserva idempotencia.
Esas responsabilidades pertenecen al motor SCRUM-377 y sólo pueden activarse después
de las compuertas G-01/G-04 y de su preparación server-side confiable.

## Corrección SCRUM-420 — colección sin máximo funcional

Las consultas Ruta y Flujo retornan todos los conectores que cumplen sus filtros. No
existe un máximo funcional de dos conectores por origen. La ejecución continúa
revalidando en servidor que el conector solicitado pertenece al conjunto autorizado;
ampliar la colección no relaja esa autorización.
