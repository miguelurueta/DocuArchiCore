# SCRUM-375 — Resumen de alcance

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
