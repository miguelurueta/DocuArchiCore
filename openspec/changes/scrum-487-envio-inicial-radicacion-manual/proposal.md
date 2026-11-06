## Why

El POST manual de terminación rechaza automáticamente el marcador de Radicación 1 en Normal y Final. Con marcador 0 tampoco prepara el cierre DA; por ello el envío inicial por Ruta o Flujo puede quedar bloqueado o dejar activo el radicado. SCRUM-487 implementa el Prompt 18, separado del productor SCRUM-485.

## What Changes

- Resolver en servidor la procedencia inicial, vínculo único, propietario y autorización de plantilla/tipo antes de preparar DA 0 → 2.
- Retirar los dos vetos automáticos del marcador conservando selección, versión, autorización, conectores y requisitos canónicos.
- Revalidar el contexto confiable dentro de la transacción existente; conservar replay, rollback, auditoría y outbox.
- Mantener Workflow puro/posterior y ManagedDestination con sus contratos existentes y diagnóstico seguro compatible.
- Registrar documentación propia, pruebas focales y evidencia local. Las E2E reales con efectos de negocio requieren aprobación individual del usuario.

## Capabilities

### New Capabilities

- `envio-inicial-radicacion-manual`: preparación y confirmación atómica del envío inicial de Radicación por conector Ruta/Flujo, Normal/Final.

### Modified Capabilities

No se identificó una especificación canónica publicada con este alcance en `openspec/specs`; los antecedentes son los documentos y pruebas de SCRUM-377/418/421 y Prompt 18.

## Impact

- DocuArchiCore: OpenSpec, pruebas y `Docs/Workflow/Terminar/Core/SCRUM-487-envio-inicial-radicacion-manual/`.
- MiApp.Services: preparación manual y clasificación del contexto inicial.
- MiApp.Repository: lectura de vínculo/configuración y revalidación transaccional.
- DocuArchi.Api: composición DI si se requiere; contrato HTTP existente sin cambios de request.
- MiApp.Models, MiApp.DTOs y Abstractions: inspección y compilación; cambios únicamente si el diseño los justifica.

Contexto regenerado: `openspec/context/multi-repo-context.md`. Reglas: `openspec/context/OPSXJ_BACKEND_RULES.md`, AGENTS.md y ERR-01..08, LEG-01..08, DOC-01..08. Trabajar en checkouts aislados; preservar SCRUM-485. No modificar React, productor del alta, bandejas, Gestión de Respuesta ni carga documental. Sin Docker ni nuevas tareas CI. No publicar ni modificar Jira durante esta implementación local.
