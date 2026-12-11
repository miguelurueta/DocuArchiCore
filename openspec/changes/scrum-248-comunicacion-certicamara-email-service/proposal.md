## Why

Integrar correo certificado mediante Certimail en el motor Email publicado en SCRUM-246/247. El proveedor reservado sigue bloqueado y los CRUD de evidencia existentes no acreditan transporte ni idempotencia concurrente.

## What Changes

- Reutilizar CertimailEmailProvider, IEmailProvider, EmailProviderResult, EmailProviderResolver y ProcesadorMensajeCorreo, conservando sus contratos.
- Integrar transporte desacoplado y evidencia inicial por destinatario solo tras verificar contrato oficial y esquema real.
- Conservar remitente autorizado persistido, aislamiento por empresa/alias y proteccion contra reenvios ante resultados inciertos.
- Mantener ACS y adjuntos existentes. Excluir frontend, nuevos endpoints, otro Worker/cola, adjuntos Certimail, webhooks, polling y consolidacion automatica PDF/XML.
- Registrar requisitos pendientes sin asumir .rcs2.biz, entrega unica ni evidencia juridica final.

## Capabilities

### New Capabilities
- jira-scrum-248: Envio certificado condicionado a contrato verificado, reserva/evidencia inicial y recuperacion segura sobre el motor existente.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-248
- OpenSpec change path: openspec/changes/scrum-248-comunicacion-certicamara-email-service/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Legibilidad de metodos: Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08).
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Multi-repo context: openspec/context/multi-repo-context.md; diagnostico y HEAD locales en refinement.md.
- DocuArchiCore: coordinacion, pruebas y documentacion del delta.
- MiApp.Services: proveedor/transporte y orquestacion existentes; implementacion pendiente de contrato.
- MiApp.Repository: implementacion de preparacion local atomica sobre tablas existentes; no habilita transporte ni migraciones.
- DocuArchi.Api: extension DI existente si aplica; sin endpoints nuevos.
- MiApp.Models: conservar modelos; cambios solo si el esquema contrastado lo exige.
- MiApp.DTOs: consulta y compatibilidad; sin cambios de contrato previstos.

La matriz automatica actual conserva satelites como traceability_only. Confirmar y persistir impacto de implementacion antes de modificar/publicar fuentes satelite. En esta fase se implementa unicamente la preparacion local atomica en MiApp.Repository y sus pruebas en DocuArchiCore. Servicios, API, Models y DTOs permanecen sin cambios; transporte y normalizacion contractual siguen pendientes.
