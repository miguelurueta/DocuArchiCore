## Why
SCRUM-504 entrega la base segura para administrar RBAC y ocho consultas productivas. Los lectores internos y claims ADM ya existen; no hay fronteras HTTP administrativas ni proyecciones paginadas con procedencia.

## What Changes
- Implementar R01..R07/R16 bajo `/api/administracion/seguridad/rbac`.
- Acreditar identidad de Gestión y ámbito aislado desde configuración/claims validados, y permisos actuales desde base de datos.
- Entregar unidad transaccional, capacidades, auditoría/idempotencia compartidas y SQL incremental manual.
- Conservar login, claims, menú y contratos internos actuales; preparar soporte para SCRUM-505/506 sin implementar sus ocho comandos.

## Capabilities
### New Capabilities
- jira-scrum-504: Consultas administrativas RBAC y base segura compartida.
### Modified Capabilities
- None.

## Impact
- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-504 ; PR coordinador #805.
- Contexto regenerado: openspec/context/multi-repo-context.md.
- Reglas de contexto: openspec/context/OPSXJ_BACKEND_RULES.md. Las rutas y DI modular del prompt específico prevalecen sobre ejemplos genéricos de esa base.
- Fuente aprobada: Docs/Architecture/Administracion/Core/SCRUM-PENDIENTE-plan-implementacion-rbac/PROMPT-01-BASE-Y-CONSULTAS-RBAC.md y REGLAS-COMUNES-RBAC.md.
- API, DTOs, Models, Services y Repository en sus repos canónicos; Core coordina pruebas/documentación.
- Documentación propia: Docs/Administracion/Seguridad/Core/SCRUM-504-base-segura-consultas-rbac/.
- Ninguna instalación automática ni escritura en bases reales; sin publicación/merge automáticos.
Normas obligatorias: `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md` ERR-01..08, `Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md` LEG-01..08 y `Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md` DOC-01..08. Aplicarlas al diseño, código y pruebas; conservar causa, diagnóstico público controlado en Production, correlación y compatibilidad. Registrar evidencia real por requisito en architecture-review.json.apiErrorReview y revisión semántica por miembro/hash en codeReadabilityReview. Nombres C# nuevos/modificados en español y XML útil con parámetros/retornos reales; excepciones de compatibilidad justificadas. Sin renombrado histórico general. Documentación propia por SCRUM contrastada con código, símbolos, firmas, cuatro diagramas y casos. Los repos hermanos deben recibir estos enlaces explícitos, porque AGENTS del coordinador no se hereda. Un PASS de prompt-review, inventario o build no acredita comportamiento.

## Ampliación de lectura autorizada
Añadir catálogo contextual y selección mínima de usuarios (dos GET), agregados, descripciones de efectivos e identidad exacta de auditoría según D-13..D-17/RQ-18..RQ-22. React queda expresamente sin cambios. Preservar las ocho rutas, claims y menú existentes.
