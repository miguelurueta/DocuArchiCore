# SCRUM-378 - Eventos configurables seguros

## Objetivo

Reemplazar la extensibilidad legacy basada en scripts (`PRETERMINARACTIVIDAD`, `TERMINARACTIVIDAD`, `FINALIZAR`) por contratos tipados, catálogo aprobado y outbox transaccional para `Workflow/Terminar`.

## Alcance

- `BeforeTransition`: validaciones puras, previas a la mutación durable, con veto estructurado.
- `AfterTransition`: intención posterior persistida en outbox dentro de la misma transacción de la terminación.
- `CompensableIntegration`: intención posterior crítica, también vía outbox e idempotente.
- Plugins excepcionales y finalización permanecen bloqueados hasta decisión funcional posterior.

## No alcance

- No se compila ni ejecuta VB, CodeDom, scripts, assemblies enviados por cliente ni reflection seleccionada por configuración.
- No se envían correos directamente desde Workflow.
- No se invocan integraciones externas desde controller ni dentro de la transacción.

