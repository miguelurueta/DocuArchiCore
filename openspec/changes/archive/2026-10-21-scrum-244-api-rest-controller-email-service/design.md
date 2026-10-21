# Diseño refinado de SCRUM-244

## Contexto y alcance

Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-244. Entrega de documentación y pruebas contra main fijado por build-manifest.json, sin lógica productiva. Sustituye el borrador que describía cambios locales de SCRUM-245.

Se revisan ControladorCorreo y EmailServiceCollectionExtensions de DocuArchi.Api; despacho/idempotencia/cola local y claims de MiApp.Services; llamadas de IRepositorioCorreo/RepositorioCorreo; contratos de MiApp.DTOs y modelos Email. Coordinación en DocuArchiCore. Rutas exactas y frontera de 32 tipos/410 entradas: review-scope.json e inventario en Docs/Email/Despacho/Core/SCRUM-244-controlador-correo.

## Decisiones implementadas

POST /api/correo/enviar; ApiController/Authorize; límite 512000 bytes. EnviarAsync recibe SolicitudEnvioCorreoDto? y CancellationToken, valida null y CRLF antes de claims defaulalias/emp; empresa entera positiva. Error de empresa: EMAIL_COMPANY_REQUIRED/401. Delega en la sobrecarga de cuatro argumentos con idEmpresa; la de tres argumentos permanece obsoleta.

MapStatus aplica al primer AppError con Code: IDEMPOTENCY_CONFLICT -> 409; QUEUE/REPOSITORY -> 503; INVALID/REQUIRED -> 400; restantes -> 500. No se inventan reglas de sender del borrador local.

Conserva meta.RequestId existente y escribe xRequestId solo como metadata en resultados del servicio. Cancelación se propaga; errores inesperados devuelven mensaje seguro, pero LogError recibe Exception. El helper privado no usa catálogo/factory compartido.

El servicio valida contenido y destinatarios; EnablePartialSuccess permite descartar inválidos si queda To válido. Obtiene proceso, remitente de empresa, proveedor y tipo; FromName procede de configuración. Usa clave suministrada o huella de alias/contenido, sin el prefijo de empresa del borrador. Replay no republica. Persiste outbox/reserva/estado EN_COLA antes de publicar y conserva EN_COLA después; no garantiza entrega. Error de publicación conserva commit y metadata persisted/recoveryRequired/publicationOutcome.

## Composición y límites

La extensión DI registra repositorio/opciones y registra despacho/idempotencia condicionalmente con EnableDispatchService. No registra IServicioColaCorreo ni IMessageBus. Existe MessageBus provisional en memoria; no hay AzureServiceBusMessageBus en las versiones integradas. No se certifica composición desplegada ni envío real.

Fuera de alcance: Worker, proveedores, recuperación, Webhooks, DLQ y adjuntos. Sus pendientes se conservan en documentación y tickets correspondientes. No se cambia producción para convertir el borrador en realidad.

## Validación y diferencias del baseline

Referencia obligatoria: openspec/context/OPSXJ_BACKEND_RULES.md y Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md. Se registra el conflicto de reglas genéricas antiguas con DI modular y el gap de catálogo/factory/logging/telemetría. La revisión de esta entrega solo aprueba documentación y pruebas sin regresión funcional; no afirma cumplimiento productivo nuevo de esas brechas.

Se requieren seis diagramas Mermaid y una vista ASCII con clasificación code/external/concept. Metadatos compilados validan firmas y sobrecargas; Roslyn, fuentes y funciones locales; Mermaid, sintaxis y nodos. La prueba no demuestra fidelidad completa de comportamiento. El run 39672084983 consumió documentos del head y dependencias inmutables del manifiesto usando SatelliteRoot, sin copiar documentación antigua sobre el head, y terminó en success.

Comandos, evidencia y límites en 05-Pruebas.md. E2E histórico se conserva como histórico; esta entrega sin cambios de API/seguridad/persistencia no afirma un E2E nuevo. PR #239 quedó cerrado como redundante, PR #715 se fusionó como 32bc831e y la publicación se registró en tasks/sync/orchestration-state.

## PR Composition Strategy

Strategy: coordinator_only

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/715 (merged)

Full reconstruct policy: required_and_passed_run_39672084983

PR Plan:

Integración final verificada el 2026-10-21.

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | coordinator | full_reconstruct | clean main snapshots in build-manifest.json | run 39672084983 success; PR #715 merged |
