## Why

SCRUM-472 entrega la preparación inicial del formulario de respuesta con datos y restricciones resueltos por servidor. Las consultas existentes no constituyen una preparación completa: la de estructura tiene un fallback con escritura, y algunas consultas de catálogos y firmas confunden fallo técnico con ausencia.

## What Changes

- Consulta autorizada sin escrituras de negocio: contexto, correo principal de solo lectura, aprobación, firmantes, tipos activos y política de las tres casillas.
- Distinguir ausencia, bloqueo funcional y fallo técnico, conservando causa segura.
- Validar respuesta-radicado-tarea, empresa y área antes de divulgar datos; resolver plantilla, destinatario y solicitudes por servidor.
- Referencia verificable de documento, política y aprobación para la futura revalidación de 06.
- Confirmación deshabilitada. Sin PDF, firma, expediente, envío, operación durable ni listado/cantidad de adjuntos.

## Capabilities

### New Capabilities

- `jira-scrum-472`: preparación autorizada y sin efectos del formulario de respuesta.

### Modified Capabilities

- Ninguna API existente cambia de contrato por esta propuesta. Las adaptaciones de consultas deben preservar sus consumidores.

## Impact

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-472. PR coordinador: https://github.com/miguelurueta/DocuArchiCore/pull/737.
- Fuente contractual: sección «CONTRATO DE PREPARACION DEL FORMULARIO» de `Docs/Architecture/GestionRespuesta/Respuestas/Core/Implementacion/BackEnd/01-BE-contratos-estados-permisos.md`, versionada en `b7dd8e81`. Se utiliza junto al inventario para concretar DTO/OpenAPI; no exige que el usuario aporte otro archivo ni que SCRUM-473 esté implementado íntegramente.
- Repos previstos: DTOs, Models solo si faltan proyecciones, Repository, Services y API; Core concentra pruebas/documentación/OpenSpec. React 11A es consumidor posterior.
- Contexto regenerado: `openspec/context/multi-repo-context.md`.
- Reglas: `openspec/context/OPSXJ_BACKEND_RULES.md`, DI modular según prompt específico, ERR-01..08 de `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`.
- Documentación propia: `Docs/GestionCorrespondencia/GestionRespuesta/Core/SCRUM-472-preparacion-formulario/`; antecedentes enlazados y conservados.
- Estado: implementación backend en validación final sobre fuentes del repositorio; contrato concretado en documentación SCRUM-472. Aprobación sin requisito/vínculo documental verificable se informa como bloqueo seguro, no como aprobada. Publicación condicionada a revisión y gates vigentes.
