## 1. Discovery and architecture

- [x] 1.1 [S] Confirmar la brecha real contra `origin/main` y separar lo ya resuelto por SCRUM-413. Área/archivos: controllers, DTOs, services y repositories del Editor. Origen: D-01, D-03, RQ-01, RQ-03. Verificación: inventario de símbolos y firmas reales.
- [x] 1.2 [S] Regenerar el contexto multi-repo y confirmar rutas canónicas. Área/archivos: `openspec/context/multi-repo-context.md`, `Docs/OpenSpec_Contexto_Operativo.md`. Origen: D-03, D-06, RQ-06. Verificación: generador finaliza sin error.
- [x] 1.3 [S] Localizar la documentación técnica vigente del ciclo resolve/full-save. Área/archivos: `Docs/GestorDocumental/Editor/DocumentLifecycle/Core/SCRUM-413-actualizacion-contrato-guardar-editor/`. Origen: D-03, RQ-06. Verificación: búsqueda por endpoint y símbolos encuentra la fuente vigente.

## 2. Contract and services

- [x] 2.1 [S] Transportar el ID de definición seleccionado en el resultado de contenido inicial. Área/archivos: `MiApp.DTOs/DTOs/GestorDocumental/Editor/EditorInitialContentResponseDto.cs`. Origen: D-01, D-04, RQ-02. Verificación: build de `MiApp.DTOs` y prueba de serialización/contrato.
- [x] 2.2 [S] Asignar al DTO inicial el ID de la misma definición usada para seleccionar la versión y el HTML. Área/archivos: `MiApp.Services/Service/GestorDocumental/Editor/ServiceInitialContentEditor.cs`. Origen: D-01, D-02, RQ-02. Verificación: prueba focal comprueba ID, versión y código de una sola selección.
- [x] 2.3 [S] Eliminar la segunda resolución por código en modo initial y validar la pareja retornada. Área/archivos: `MiApp.Services/Service/GestorDocumental/Editor/ServiceResolveEditorDocument.cs`. Origen: D-01, D-02, RQ-01, RQ-02. Verificación: mock estricto confirma cero llamadas adicionales a `ITemplateDefinitionsRepository`.

## 3. Automated verification

- [x] 3.1 [M] Cubrir las variantes de metadata existing e initial y el contrato JSON público. Área/archivos: `DocuArchiCore/tests/TramiteDiasVencimiento.Tests/ServiceResolveEditorDocumentContractTests.cs`. Origen: D-01, D-02, RQ-01, RQ-02, RQ-04. Verificación: pruebas focales pasan.
- [x] 3.2 [S] Cubrir que el inicializador devuelve el ID exacto junto con la versión seleccionada. Área/archivos: `DocuArchiCore/tests/TramiteDiasVencimiento.Tests/ServiceInitialContentEditorTests.cs`. Origen: D-01, RQ-02. Verificación: prueba focal pasa con mocks estrictos.
- [x] 3.3 [S] Completar matrices de rechazo previo a conexión en full-save. Área/archivos: `DocuArchiCore/tests/TramiteDiasVencimiento.Tests/ServiceFullSaveEditorDocumentTests.cs`. Origen: D-02, RQ-03. Verificación: ID sin versión, versión sin ID y valores no positivos no abren conexión.
- [x] 3.4 [S] Confirmar traducción HTTP 400/409 y compatibilidad de rutas/autorización. Área/archivos: tests de controllers del Editor. Origen: D-02, D-04, RQ-03, RQ-04. Verificación: pruebas focales de controllers pasan.
- [x] 3.5 [M] Inventariar y ejecutar o dejar reproducible la E2E real del ciclo plantilla/versión. Área/archivos: `Tools/e2e-agent/`. Origen: D-05, RQ-05. Verificación: inventario JSON y resultado real o bloqueo explícito con dry-run.

## 4. Documentation and data audit

- [x] 4.1 [M] Actualizar la documentación vigente de SCRUM-413 con la fuente única de identidad en modo initial. Área/archivos: `Docs/GestorDocumental/Editor/DocumentLifecycle/Core/SCRUM-413-actualizacion-contrato-guardar-editor/`. Origen: D-01, D-03, RQ-06. Verificación: flujo, contratos, frontend y diagramas son consistentes con firmas reales.
- [x] 4.2 [M] Crear la documentación técnica puntual de SCRUM-415 y sus diagramas trazables. Área/archivos: `Docs/GestorDocumental/Editor/DocumentLifecycle/Core/SCRUM-415-correccion-pareja-plantilla-version/`. Origen: D-03, RQ-04, RQ-05, RQ-06. Verificación: inventario y diagram-contract validan símbolos y firmas.
- [x] 4.3 [S] Documentar y, sólo con acceso autorizado, ejecutar la auditoría de metadata persistida. Área/archivos: documentación SCRUM-415. Origen: D-05, RQ-05. Verificación: conteos reales o consulta preparada marcada pendiente, sin escrituras.

## 5. Validation and publication

- [x] 5.1 [M] Ejecutar builds de DTOs, Services, API y Core. Área/archivos: proyectos afectados y solución coordinadora. Origen: D-03, D-06, RQ-04, RQ-06. Verificación: comandos y totales documentados.
- [x] 5.2 [M] Ejecutar pruebas focales, contrato documental y regresión aplicable. Área/archivos: `TramiteDiasVencimiento.Tests`. Origen: D-02, RQ-01, RQ-02, RQ-03, RQ-04, RQ-05. Verificación: total aprobado/fallido/omitido registrado.
- [ ] 5.3 [S] Ejecutar revisión arquitectónica y registrar evidencia ligada a los HEAD implementados. Área/archivos: `architecture-review.json`. Origen: D-03, D-06, RQ-06. Verificación: revisión vigente sin hallazgos bloqueantes.
- [ ] 5.4 [S] Publicar en orden DTO -> Services -> Core sin PRs vacíos para repos de trazabilidad. Área/archivos: estado OPSXJ y PRs. Origen: D-06, RQ-06. Verificación: `opsxj:orchestrate:publish` reporta PRs y dependencias coherentes. <!-- opsxj:post-publish -->
- [ ] 5.5 [S] Entregar resultados, riesgos y pendientes reales. Área/archivos: Jira, OpenSpec y documentación. Origen: D-05, D-06, RQ-05, RQ-06. Verificación: resumen final diferencia pruebas reales, pendientes ambientales y auditoría. <!-- opsxj:post-publish -->
