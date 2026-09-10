## 1. Baseline and specification

- [x] 1.1 [S] Confirmar SCRUM-404 como FIX end-to-end y registrar causa/evidencia real. Área/archivos: `proposal.md`, prompt rector. Origen: D-01, D-02, RQ-01, RQ-02. Verificación: propuesta registra 500 por índice y 200 por ENLASE.
- [x] 1.2 [S] Regenerar el contexto multirrepositorio y confirmar responsabilidades. Área/archivos: `openspec/context/multi-repo-context.md`, `Docs/OpenSpec_Contexto_Operativo.md`. Origen: D-04, D-07, RQ-06. Verificación: contexto actualizado y referenciado.
- [x] 1.3 [M] Refinar requisitos y decisiones trazables. Área/archivos: `proposal.md`, `design.md`, `specs/jira-scrum-404/spec.md`. Origen: D-01–D-07, RQ-01–RQ-06. Verificación: `openspec validate --strict`.

## 2. Backend policy and persistence

- [x] 2.1 [S] Definir la política canónica `ENLASE` sin ampliar allowlists de índices. Área/archivos: `MiApp.Models/Models/GestorDocumental/ContextoDocumental/ContextoDocumentalModels.cs`. Origen: D-02, D-04, RQ-02. Verificación: prueba demuestra ENLASE aunque el índice sea NUMERORADICA/RECIBOCAJA.
- [x] 2.2 [M] Separar índice funcional y validación física de relación. Área/archivos: `MiApp.Repository/Repositorio/GestorDocumental/ContextoDocumental/IContextoDocumentalRepository.cs`. Origen: D-02, D-03, D-04, RQ-02, RQ-03. Verificación: tests cubren ENLASE presente/ausente sin usar `CAMPO_RADICADO=1` para listar.
- [x] 2.3 [S] Deduplicar candidatos antes de validar metadata física. Área/archivos: repository/service `ContextoDocumental`. Origen: D-03, RQ-03, RQ-06. Verificación: filas equivalentes producen una validación y un contexto.

## 3. Service, API and security

- [x] 3.1 [M] Aplicar ENLASE y validación física en resolvers Radicación/Workflow. Área/archivos: `MiApp.Services/Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs`. Origen: D-01–D-04, RQ-01–RQ-03. Verificación: tests retornan ENLASE y preservan 404/409.
- [x] 3.2 [S] Clasificar metadata inválida como `GD_DOCUMENT_CONTEXT_CONFIGURATION_INVALID`. Área/archivos: service y factory de errores. Origen: D-03, RQ-03, RQ-06. Verificación: 500 sanitizado con requestId y `configuration_invalid`.
- [x] 3.3 [M] Revalidar contexto y política CONSULTA en el POST. Área/archivos: service/repository de `ListaDocumentosRadicados`. Origen: D-05, RQ-04. Verificación: manipulación se rechaza y `CanDelete=false`.
- [x] 3.4 [S] Ajustar DI/Controller sólo si cambian interfaces. Área/archivos: `AddGestorDocumental`, controller existente. Origen: D-04, D-06, RQ-01, RQ-06. Verificación: contract/DI tests y ningún registro directo nuevo en `Program.cs`.
- [x] 3.5 [M] Hacer explícita la fuente en el POST y reutilizar el resolver canónico Radicación/Workflow. Área/archivos: DTO, service y controller de `ListaDocumentosRadicados`. Origen: D-01, D-05, RQ-01, RQ-04. Verificación: pruebas de Workflow, fuente ausente y valores legacy.

## 5. Validation

- [x] 5.1 [M] Actualizar pruebas focales, repository, contrato, seguridad y DI. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ContextoDocumentalRadicadoTests.cs` y relacionadas. Origen: RQ-01–RQ-06. Verificación: suite focal pasa.
- [x] 5.2 [S] Corregir el runner E2E para modelar ENLASE como relación. Área/archivos: `Tools/e2e-agent/test/scrum392ContextoDocumental.live.e2e.test.js`. Origen: D-02, RQ-02, RQ-06. Verificación: inventario y sintaxis Node pasan.
- [x] 5.3 [M] Ejecutar E2E real GET→POST con ambos radicados. Área/archivos: runner/reporte E2E. Origen: RQ-06. Verificación: `2500496700021` devuelve documentos y `2600496700085` registra resultado real.
- [x] 5.4 [M] Ejecutar build y suites multirrepositorio backend. Área/archivos: workspace backend completo. Origen: D-07, RQ-06. Verificación: build, focales, contrato y DI pasan.

## 6. Documentation and delivery

- [x] 6.1 [M] Actualizar documentación viva y crear expediente SCRUM-404 enlazado. Área/archivos: `Docs/ListaDocumentosRadicado/ContextoDocumental/Core/`. Origen: D-02, D-06, RQ-02, RQ-05, RQ-06. Verificación: documentos explican índice vs ENLASE, contratos, pruebas y riesgos.
- [x] 6.2 [S] Sincronizar OpenAPI/spec vigente sin editar el histórico SCRUM-392. Área/archivos: Swagger/XML si aplica y delta spec. Origen: D-06, RQ-01, RQ-06. Verificación: la adición del POST queda documentada, los `ProducesResponseType` vigentes cubren 200/400/401/403/404/409/500 y el histórico permanece intacto.
- [x] 6.3 [M] Ejecutar revisión arquitectónica y corregir bloqueantes. Área/archivos: cambio completo, `architecture-review.json`. Origen: D-04–D-07, RQ-01–RQ-06. Verificación: evidencia aprobada ligada a HEAD.
- [x] 6.4 [S] Publicar después de fijar SHAs y pasar gate integrado. Área/archivos: estado/sync/PRs. Origen: D-07, RQ-06. Verificación: ramas publicadas, cinco PRs satélite merged y PR final #584 abierto.
- [x] 6.5 [S] Entregar inventario y riesgos antes de archive. Área/archivos: reporte final, `tasks.md`. Origen: D-06, D-07, RQ-06. Verificación: inventario fijado en `sync.md`, pruebas documentadas y validación strict.
