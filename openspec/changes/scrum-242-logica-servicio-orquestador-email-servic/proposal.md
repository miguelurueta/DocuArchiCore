## Why

SCRUM-242 requiere un servicio de negocio que valide solicitudes de correo, reserve su identidad de forma idempotente y publique el despacho despues de persistir Outbox, Idempotencia y Estado inicial de forma atomica. El servicio existente solo registra el envio; no cubre el despacho completo requerido.

## What Changes

- Implementar IServiceDespachoCorreo, ServicioDespachoCorreo, IIdempotencyKeyFactory, IdempotencyKeyFactory y EmailDispatchOptions en MiApp.Services/Service/Email/.
- Validar catalogos, trazabilidad por proceso, destinatarios, contenido, opciones e idempotencia; consultar estados por MessageId.
- Integrar la transaccion de EMAIL-02 y la publicacion/recuperacion de EMAIL-05, sin implementar Worker, proveedores, webhooks, DLQ ni endpoints nuevos.
- Extender el registro DI modular existente y agregar pruebas y documentacion del servicio.
- Resolver primero las dependencias bloqueantes documentadas en revision-dependencias.md. No simular atomicidad ni disponibilidad de cola.

## Capabilities

### New Capabilities
- jira-scrum-242: Despacho de correo validado, idempotente, observable y recuperable.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-242
- OpenSpec change path: openspec/changes/scrum-242-logica-servicio-orquestador-email-servic/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Implementacion prevista: MiApp.Services y composicion en DocuArchi.Api; coordinacion, pruebas y documentos en DocuArchiCore.
- Dependencias: EMAIL-01 (contratos), EMAIL-02 (persistencia atomica completa) y EMAIL-05 (cola y recuperacion); no inventar PRs o SHAs de dependencias.
- Documentacion: Docs/Email/Despacho/Core/SCRUM-242-servicio-despacho-correo/.
- La clasificacion generada traceability_only para Services y API requiere reconciliacion con el estado de orquestacion antes de publicar.
