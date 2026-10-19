# SCRUM-390 — Casos de uso implementados

## CU-01 Consultar preview autorizado

- Actor: usuario autenticado Workflow.
- Precondiciones: principal con `usuarioid` y `defaulaliaswf`; identidad Workflow única; tarea seleccionada, activa, abierta y propiedad del usuario.
- Flujo vigente desde SCRUM-421: GET → autorización → estado efectivo → `TransitionConnectorResolver.ResolveSelectionAsync` → DTO seguro. El mismo resolvedor se usa en la preparación manual del POST.
- Alternativas: sin conectores retorna 200 con `transiciones: []`; `ID_FLUJO_TRABAJO=0` usa Ruta y un valor positivo usa Flujo. Debe coincidir con `FLUJO_TRABAJO_WF` de `DAT_ADIC_TAR{NombreRuta}`; NULL, ausencia, multiplicidad o contradicción producen 409. La actividad de flujo debe pertenecer al flujo y a la actividad Workflow del estado. No hay fallback a Ruta.
- Errores: 400 identificador inválido, 403 contexto/propietario, 404 tarea no activa, 409 configuración ambigua/inválida, 500 fallo inesperado.
- Resultado: lectura sin efectos y `tokenVersion` numérico igual al `StateId` activo.
- Trazabilidad: endpoint `GetAsync`; servicios `ResolveAsync`, `ResolveSelectionAsync` y `ConsultarAsync`; repositorios `FindSelectedActiveAsync`, `ResolveConnectorSourceAsync`, `FindFlowActivityAsync`, `GetRouteConnectorsAsync`/`GetFlowConnectorsAsync`.

## CU-02 Rechazar acceso ajeno

- Actor: usuario autenticado distinto del propietario efectivo.
- Precondición: la tarea activa puede resolverse en el alias confiable.
- Flujo: se compara propietario persistido con `WorkflowUserId` resuelto.
- Resultado: 403; no se leen fuente ni conectores.

## CU-03 Rechazar configuración no determinista

- Actor: usuario autenticado.
- Condiciones: identidad/tarea/fuente duplicada, metadato incompleto, flags no binarios o conectores duplicados incompatibles. Duplicados equivalentes se consolidan; IDs distintos con igual destino se conservan. Orden: nombre destino ordinal y luego ID, sin límite funcional ni prioridad numérica.
- Resultado: 409 seguro; no se inventa una transición.
