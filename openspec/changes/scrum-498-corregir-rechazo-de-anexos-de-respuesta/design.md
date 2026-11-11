## Context

SCRUM-498 — Corregir rechazo de anexos de respuesta en estado inicial 0. Fuente original íntegra: evidence/initial-plan/design.md y prompt arquitectónico versionado. Bases actuales: evidence/baseline-repositories.json.

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md
- Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- openspec/context/multi-repo-context.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Goals / Non-Goals

Permitir anexos durante preparación respetando padre, autorización, payload y transacción existentes. Conservar HTTP/DTO/DI/React/esquema y datos del incidente. No formalizar la respuesta para desbloquear anexos.

## Decisions

- **D-01 Permitir estado inicial 0**: Un padre existente con ID positivo admite estado 0 con aprobación null, 0 o positiva. Cambiar únicamente el límite <= 0 a < 0.
- **D-02 Compatibilidad de la matriz**: Mantener estados positivos y null; rechazar padre inexistente, ID no positivo, estado negativo y aprobación negativa. No bautizar estados negativos como anulación sin evidencia.
- **D-03 Detalle y firma compatible**: Conservar IStorageAnexoRespuestaValidator.ValidateParent y documentar su excepción de nombre por contrato. Renombrar solo el auxiliar privado a DescribirRestriccionDelPadre, con XML útil; detalle controlado que no llame inactivo al estado 0.
- **D-04 Transacción intacta**: Conservar el bloqueo FOR UPDATE, la conexión y transacción, la validación de esquema, duplicados, FK, inserción única y commit/rollback. D-11 autoriza cambios en el diagnóstico del mismo recorrido.
- **D-05 HTTP y diagnóstico**: Caracterizar respuesta serializada y correlación Production; catálogo de anexos declara 404/409 pero el controlador usa el catálogo genérico y devuelve fallback 500. Registrar H-01 sin repararlo ni crear otro ticket. Reutilizar contrato alternativo actual: meta.RequestId, errors[].Code/UserMessage y message sanitizado.
- **D-06 E2E reales propias**: Reutilizar auth/HTTP/upload/flowRunner y arranque Production existentes. Ejecutar init/chunks/status/complete/POST con cinco fixtures aislados; comprobar MySQL, archivo físico y rollback antes de limpiar únicamente recursos propios. Docker no es prerrequisito.
- **D-07 Protección del incidente**: No cargar el PDF original, invocar su POST ni escribir sobre respuesta 758, tarea 1124 o radicado 2600456700139. No deducir HTTP histórico de observaciones estáticas.
- **D-08 Documentación propia**: Aplicar DOC/LEG/ERR con fuentes y hashes vigentes. Mantener antecedentes SCRUM-250/330, su historial y enlaces a la carpeta técnica SCRUM-498; no sumar nuevas tareas CI.
- **D-09 Entrega por impacto real**: Repository conserva la causa interna, Services proyecta el diagnóstico y Core integra pruebas y evidencia. Secuencia Repository → Services → Core. API, Models, DTOs y Abstractions aportan contexto.
- **D-11 Corrección ERR autorizada en fase 7**: Usar la causa interna del resultado de Dapper y el diagnóstico existente del repositorio. Emitir detalles controlados y correlacionar el código público, etapa, operación y estado en los logs. Distinguir fallo primario, rollback y compensación. Conservar endpoint, códigos públicos, mensaje funcional, resolución HTTP y reglas transaccionales.
- **D-10 Entrega local y aprobación**: Activar checkpoints development/final en checkouts principales. Publicación solo después de pruebas focales, cinco E2E reales y revisión vigente. No afirmar validación con skips, mocks o compilación; los merges requieren autorización correspondiente.

## Regla de elegibilidad

| Estado respuesta | Aprobación | Resultado con ID positivo y padre existente |
|---|---|---|
| 0 | null / 0 / positiva | Permitido: corrección autorizada |
| null / positiva | null / 0 / positiva | Permitido: compatibilidad existente |
| negativa | cualquiera | Rechazo existente |
| null / 0 / positiva | negativa | Rechazo independiente existente |

Padre inexistente conserva NOT_FOUND; ID no positivo conserva INACTIVE en ValidateParent y validación de payload previa.

## Recorrido y contrato

POST /api/gestor-documental/almacenamiento → AlmacenarDocumentoUseCase → DocumentStorageOrchestrator → StorageTransactionCoordinator → ValidateRespuestaRadicadoAsync (FOR UPDATE) → ValidateParent → ExistsAnexoRespuestaAsync → InsertAnexoRespuestaAsync → commit → fase física. Se reutiliza la misma conexión/transacción.

Errores: contrato alternativo del StorageEngine, meta.RequestId y errors[].Code/UserMessage con message sanitizado. H-01: status real debe observarse, no inferirse del catálogo de anexos. No se autoriza cambiar status ni migrar la infraestructura de errores.

## Verification

Matriz focal int? de estado/aprobación; padre nulo/ID inválido; transacción con relación única/commit y negativos con rollback; contrato HTTP serializado Production y sanitización/correlación. E2E-01 0/null, E2E-02 0/0, E2E-03 positivo, E2E-04 0/negativa, E2E-05 padre inexistente, siempre con PDF y recursos propios. Inventario previo: evidencia e2e-inventory.json.

## Documentation

Carpeta propia: Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-498-anexos-respuesta-estado-inicial/. Mantener enlaces a SCRUM-250 y antecedentes SCRUM-330. Cuatro diagramas canónicos e inventario/casos con Roslyn; LEG y ERR por fuente/prueba/resultado/hash.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: DocuArchiCore (#768)

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Repository | implementation | repo_build | none | Resultado fallido conserva la causa interna. Revisión LEG y ERR vigente |
| 2 | MiApp.Services | implementation | repo_build | MiApp.Repository | Elegibilidad, transacción y contrato compatibles. Revisión LEG y ERR vigente |
| 3 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Services | Cinco E2E reales, revisión DOC/LEG/ERR, conjunto coherente y entrega local verificada |
