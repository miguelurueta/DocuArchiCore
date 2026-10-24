## Why
SCRUM-416 corrige POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar: hoy obtiene Workflow para cualquier módulo, acepta antes la tarea del request y exige tarea positiva para activar. Módulo 3 debe activar Radicación sin Workflow; módulo 2 conserva la relación persistida o la recuperación backend existente. Contexto Jira original conservado en el commit de inicialización 98595486fc3f42907e43340b62ca217aad4fc485.

## What Changes
- Leer util_tipo_modulo_envio desde el join existente de tipo_doc_entrante, nunca desde el cliente.
- Separar módulo 2, módulo 3 y módulo no soportado; ignorar el hint de tarea del request como autoridad.
- Permitir tarea nullable en respuesta y update interno; null en update significa conservar la columna de tarea, no borrarla.
- Conservar autorización, plantilla, estado pendiente, activo existente y update condicional. Rechazar cero filas por concurrencia y más de una por integridad.
- Aplicar diagnóstico seguro ERR-01..08 al recorrido tocado, sin migración general ni cambios en DapperCRUD base. Conservar códigos/message y HTTP existentes salvo el 403 de pertenencia expresamente solicitado.
- Reutilizar pruebas y agente E2E con fixtures aislados, snapshots SQL y host Production; no repetir la mutación de activos arbitrarios del antiguo runner 322.
- Documentar este corte en su propia carpeta, enlazando y corrigiendo las premisas vigentes de SCRUM-322 sin reescribir evidencia histórica.

- Extender explícitamente el tratamiento de errores en /tomar y su recuperación con una proyección local compartida, sin reenviar errores delegados crudos; catálogo y pruebas de causas reales/serialización Production.

## Capabilities
### New Capabilities
- `jira-scrum-416`: política por módulo de TomarRadicadoPendiente y contrato/error compatible del endpoint existente.
### Modified Capabilities
- None.

## Impact
Implementación requerida: MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api y DocuArchiCore. Models/Abstractions se reutilizan; React y Core.Web fuera del cambio. Sin DDL productivo, endpoint nuevo, cambio de registro inicial/Enviar pendiente/terminación ni atomicidad distribuida. Norma: openspec/context/OPSXJ_BACKEND_RULES.md y Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md.

D-12/RQ-13: corrección diagnóstica limitada a métodos compartidos de consultas DA/WF, servicio de ruta y registro Workflow inventariados; firmas anteriores compatibles y SQL/reglas sin cambios. Preservar causa antes de conversión, distinguir ausencia de fallo y conservar secundarios reales. Ver evidence/database-error-chain-audit.json y documentación 11-Auditoria-Cadena-Base-Datos.md. La prueba de integración vacía/Skip no acredita aceptación. Implementación y E2E pendientes.

Contexto multi-repo vigente: openspec/context/multi-repo-context.md.

Implementación local en curso: D-13/RQ-14 exceptúa exclusivamente Cause=ex del update base, pérdida reproducida por trigger real. No es una migración del motor. Documentación técnica propia actualizada; publicación/merge/Jira pendientes.
