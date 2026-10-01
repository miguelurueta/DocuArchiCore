# Modelo de requerimientos

## Objetivo

Terminar una tarea mediante un conector final confiable, sin crear otra tarea y sin permitir decisiones terminales desde el cliente.

## Actores

- Usuario Workflow autenticado y dueño efectivo del estado seleccionado.
- API y servicio de terminación.
- Base Workflow y, cuando corresponda, base DA en la misma topología atómica.

## Precondiciones

La tarea está activa y seleccionada, el token coincide, el conector pertenece al contexto actual y la ruta tiene exactamente una actividad final.

## Postcondiciones

El estado anterior queda cerrado, existe un estado final no asignado sobre la misma tarea y la intención idempotente conserva el resultado canónico.

## Reglas

- RQ-01: resolver exactamente una actividad final por ruta; ausencia o ambigüedad falla de forma controlada.
- RQ-02: conservar `id_Tarea` y crear un estado final, no una tarea sucesora.
- RQ-03: ejecutar cierre, estado final, DA aplicable, auditoría e idempotencia en una unidad atómica.
- RQ-04: replay devuelve el resultado canónico y no duplica estados.
- RQ-05: usar `BeforeFinalization` y `AfterFinalization` para eventos aprobados.
- RQ-06: el cliente no decide tipo, actividad final, usuario, grupo ni reapertura.
- RQ-07: mantener compatibilidad aditiva con Normal y con nombres físicos históricos.
- RQ-08: verificar repositorios, contratos, motores, regresión y E2E real sin ocultar skips.

## Flujo

Autenticar → preparar desde datos persistidos → clasificar el conector → ejecutar UoW → cerrar estado → crear estado final → auditar/completar idempotencia → commit → responder o reproducir.

## Criterios de aceptación

Final solo se activa por la marca canónica; `idTareaSucesora` es nulo; `idEstadoCreado` identifica el nuevo estado; replay no escribe y una falla atómica revierte.

## Fuera de alcance

Reapertura, selección automática de conectores, ejecución de scripts legados, cambios de frontend y migraciones destructivas de nombres físicos.

Decisiones completas: [design.md](../../../../../openspec/changes/scrum-379-conectores-finales/design.md) y [spec.md](../../../../../openspec/changes/scrum-379-conectores-finales/specs/jira-scrum-379/spec.md).
