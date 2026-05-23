## 1. Scope and Alignment

- [x] 1.1 Confirmar alcance funcional de `SCRUM-212`: hardening de validación y eliminación de fallback silencioso en `ListaDocumentosRadicados`.
- [x] 1.2 Confirmar trazabilidad Jira/OpenSpec y referencia a `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 1.3 Refinar `design.md`, `spec.md` y `tasks.md` con criterios verificables.

## 2. Service and Controller Changes

- [x] 2.1 Actualizar `ListaDocumentosRadicadoService` para validar temprano `NombreGabinete`, `CampoRadicado`, `Radicado`, request nulo y contrato parcial.
- [x] 2.2 Asegurar que en validación fallida se retorne `AppResponses` tipo `validation` sin invocar repository.
- [x] 2.3 Asegurar `try/catch` y logging estructurado en controller/service sin exponer stacktrace.
- [x] 2.4 Validar claims obligatorios (`defaulalias`, `usuarioid`) según política vigente del endpoint.

## 3. Repository Hardening

- [x] 3.1 Eliminar fallback implícito (`CampoRadicado -> ENLASE`, `Radicado -> Search`) en repository.
- [x] 3.2 Mantener validación defensiva en repository para evitar bypass desde callers alternos.
- [x] 3.3 Ejecutar consultas únicamente con `QueryOptions` + `DapperCrudEngine` y parámetros seguros.
- [x] 3.4 Bloquear explícitamente consultas amplias por gabinete cuando `Radicado` no es válido.

## 4. Dependency Registration and Wiring

- [x] 4.1 Verificar interfaces y clases en mismo archivo (patrón del repo).
- [x] 4.2 Verificar registro DI en `DocuArchi.Api/Program.cs` en secciones `// Services (L)` y `// Repositories (R)` si aplica.
- [x] 4.3 Confirmar que no hay cambios de endpoint, DTO ni contrato requerido por frontend.

## 5. Automated Tests

- [x] 5.1 Unit tests de service: `CampoRadicado` vacío/inválido, `Radicado` vacío/whitespace, `NombreGabinete` inválido, request nulo/parcial, caso válido.
- [x] 5.2 Unit tests de controller: claims inválidos, respuesta `validation`, respuesta de éxito.
- [x] 5.3 Repository/integration tests: `QueryOptions` correcto, sin consulta general, sin fallback silencioso.
- [x] 5.4 Agregar aserción `Dapper never` cuando la validación falla antes de data access.
- [x] 5.5 Ejecutar `dotnet build` y `dotnet test` (si Docker no disponible, marcar integración como `skipped` con mensaje explícito).

## 6. Documentation and Evidence

- [x] 6.1 Actualizar documentación técnica en `Docs/GestorDocumental/Documentos/ListaDocumentosRadicados/` (implementación, seguridad, pruebas, integración frontend, observabilidad, metadata).
- [x] 6.2 Registrar evidencia de casos bloqueados (sin fallback, sin query amplia) y de casos válidos.
- [x] 6.3 Confirmar consistencia de mensajes de validación canónicos definidos en el diseño.

## 7. OpenSpec Validation and Flow

- [x] 7.1 Ejecutar `openspec validate scrum-212-fix-validacion-campos-lista-documentos`.
- [x] 7.2 Verificar checklist de revisión y actualizar estado de tareas completadas.
- [x] 7.3 Continuar flujo con `opsxj:orchestrate:publish` y luego `opsxj:orchestrate:archive` cuando la implementación esté aprobada.
