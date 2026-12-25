## Why

SCRUM-431 a SCRUM-435 entregaron contratos, persistencia, indexador, lectura común y API preparada. La admisión inicial al indexador sigue expuesta solo como operación interna: la búsqueda en Services/Api encuentra su declaración e implementación, pero no un productor productivo. Por eso un contexto puede conservar references_not_prepared aunque el resultado OCR/Office común exista. SCRUM-454 conecta la preparación durable con productores existentes y verifica esa integración.

## What Changes

- Registrar candidatos de contexto desde almacenamiento documental existente, conservando su identidad de operación y referencias de negocio. La admisión se confirma con la transacción propietaria y su recuperación acredita la finalización física.
- Consumir esas admisiones en los workers existentes con identidad actual del servidor; invocar el indexador de SCRUM-433 y conservar su seguimiento/reconciliación.
- Reutilizar la tabla de eventos de SCRUM-432 y el resultado compartido de SCRUM-452/453/434. La pertenencia por contexto continúa separada de la extracción común.
- Probar reintentos, reinicio, eventos duplicados/tardíos, políticas, revocación, varios documentos y dos solicitudes con el mismo resultado. Conservar el contrato HTTP v2 de SCRUM-435 y su consulta de lectura.
- Alinear el prompt fuente, README y Jira con la separación de responsabilidades de la guía consolidada; mantener la fuente histórica y documentación propia de SCRUM-454.

## Capabilities

### New Capabilities

- jira-scrum-454: Admisión durable e integración automática del contexto documental de solicitudes con resultados comunes y productores existentes.

### Modified Capabilities

No se sustituyen los requisitos ya entregados de SCRUM-431..435. La operación HTTP y el índice conservan sus contratos; esta entrega agrega su conexión productiva de fondo.

## Impact

- MiApp.Models: sobre interno de admisión, con referencias y snapshot físico; sin DTO HTTP nuevo.
- MiApp.Repository: registro transaccional y consumo con lease de eventos del nuevo tipo en la tabla existente.
- MiApp.Services: adaptador de admisión en el dominio Solicitud, reconstrucción autorizada de actor y consumo de fondo.
- DocuArchi.Api: composición modular y conexión a workers existentes; las rutas públicas continúan siendo las actuales.
- DocuArchiCore: pruebas, E2E reutilizados, documentación, especificación y reconstrucción final.
- MiApp.DTOs y DocuArchiCore.Abstractions: contratos de contexto, sin cambio productivo planificado.

Contexto multirepo regenerado: openspec/context/multi-repo-context.md. Reglas: openspec/context/OPSXJ_BACKEND_RULES.md; AGENTS.md y normas DOC-01..08, LEG-01..08, ERR-01..08 se transportan explícitamente en el traspaso. Evidencia inicial y baselines en Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-454-integracion-contexto-solicitud/Evidencias/.
