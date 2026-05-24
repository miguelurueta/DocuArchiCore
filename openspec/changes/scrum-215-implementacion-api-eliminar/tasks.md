## 1. Discovery and Scope

- [x] 1.1 Confirm Jira objective for SCRUM-215 and align with SCRUM-214 archived baseline.
- [x] 1.2 Confirm impacted repositories and current `sync.md` classification.
- [x] 1.3 Freeze scope for this change: API boundary only (no DB/FS delete execution).

## 2. Design and Spec Refinement

- [x] 2.1 Refine `design.md` with explicit architecture boundaries (`Controller -> UseCase`) for EliminarDocumento.
- [x] 2.2 Refine `specs/jira-scrum-215/spec.md` with testable requirements for route, claims, toggle, validation, observability and non-regression.
- [x] 2.3 Ensure constraints from `openspec/context/OPSXJ_BACKEND_RULES.md` are explicit and enforceable.

## 3. Implementation Tasks (SCRUM-215 Runtime)

- [ ] 3.1 Create controller: `DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteDocumentoController.cs`.
- [ ] 3.2 Create use case contracts and implementation:
  - `MiApp.Services/Service/GestorDocumental/EliminarDocumento/IEliminarDocumentoUseCase.cs`
  - `MiApp.Services/Service/GestorDocumental/EliminarDocumento/EliminarDocumentoUseCase.cs`
- [ ] 3.3 Create internal models:
  - `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteRequest.cs`
  - `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteResult.cs`
- [ ] 3.4 Wire dependencies in API composition root.
- [ ] 3.5 Reuse existing claim/toggle/IP services without moving or duplicating components.
- [ ] 3.6 Keep DB/FS delete logic out of this ticket.

## 4. Tests and Evidence

- [ ] 4.1 Implement controller unit tests for claims, route validation and feature toggle behavior.
- [ ] 4.2 Implement use case unit tests for boundary validation and AppResponses mapping.
- [ ] 4.3 Execute `dotnet build` and `dotnet test` and record pass/fail/skipped evidence.
- [ ] 4.4 Run regression checks for existing upload/storage routes.

## 5. Documentation and Closure

- [ ] 5.1 Update docs under `Docs/GestorDocumental/EliminarDocumento/StorageEngine/` for API boundary phase.
- [ ] 5.2 Update cross-reference in `SCRUM-189-Matriz-Paridad-StorageEngine.md`.
- [ ] 5.3 Validate change: `openspec.cmd validate scrum-215-implementacion-api-eliminar --strict`.
- [ ] 5.4 Publish and archive through orchestrated flow when implementation tasks are complete.
