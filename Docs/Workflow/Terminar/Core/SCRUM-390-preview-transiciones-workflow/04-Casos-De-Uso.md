# SCRUM-390 — Casos de uso implementados

## CU-01 Consultar preview autorizado

- Actor: usuario autenticado Workflow.
- Precondiciones: principal con `usuarioid` y `defaulaliaswf`; identidad Workflow única; tarea seleccionada, activa, abierta y propiedad del usuario.
- Flujo: GET → autorización → estado efectivo → `FLUJO_TRABAJO_WF` → conectores Ruta o Flujo → DTO seguro.
- Alternativas: sin conectores retorna 200 con `transiciones: []`; fuente 0 usa Ruta; fuente positiva usa Flujo.
- Errores: 400 identificador inválido, 403 contexto/propietario, 404 tarea no activa, 409 configuración ambigua/inválida, 500 fallo inesperado.
- Resultado: lectura sin efectos y `tokenVersion` numérico igual al `StateId` activo.
- Trazabilidad: endpoint `GetAsync`; servicios `ResolveAsync` y `ConsultarAsync`; repositorios `FindSelectedActiveAsync`, `ResolveConnectorSourceAsync`, `FindRouteAsync`/`FindFlowAsync`.

## CU-02 Rechazar acceso ajeno

- Actor: usuario autenticado distinto del propietario efectivo.
- Precondición: la tarea activa puede resolverse en el alias confiable.
- Flujo: se compara propietario persistido con `WorkflowUserId` resuelto.
- Resultado: 403; no se leen fuente ni conectores.

## CU-03 Rechazar configuración no determinista

- Actor: usuario autenticado.
- Condiciones: identidad/tarea/fuente duplicada, metadato incompleto, flags no binarios o conectores duplicados.
- Resultado: 409 seguro; no se inventa una transición.
