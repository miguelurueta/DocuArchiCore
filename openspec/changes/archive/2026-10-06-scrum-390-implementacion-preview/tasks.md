## 1. Descubrimiento y arquitectura

- [x] 1.1 [M] Contrastar SCRUM-390 con codigo actual y evidencia VB legacy de tarea, Ruta y Flujo. Área/archivos: `Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/10-implementacion-preview-workflow.md`, `D:/imagenesda/DocuachiNet/DocuArchiNet/`. Origen: D-03 a D-05, RQ-03 a RQ-07. Verificación: fuentes, filtros y campos comprobados quedan enumerados en design y documentacion.
- [x] 1.2 [S] Confirmar host, repositorios y rutas canonicas sin crear una segunda API. Área/archivos: `DocuArchiCore.csproj`, repos Core/DTOs/Models/Services/Repository. Origen: D-01, D-13, RQ-01, RQ-14. Verificación: matriz `sync.md` declara cinco implementaciones y `DocuArchi.Api` traceability-only.
- [x] 1.3 [M] Refinar requisitos, decisiones, riesgos y composicion multi-repo. Área/archivos: `proposal.md`, `spec.md`, `design.md`, `sync.md`. Origen: D-01 a D-14, RQ-01 a RQ-14. Verificación: OpenSpec estricto reconoce artefactos completos y la estrategia no contiene `pending`.

## 2. Contratos y modelos

- [x] 2.1 [S] Crear DTOs publicos del preview, ruta efectiva, destino, conector y requisito seguro. Área/archivos: `MiApp.DTOs/DTOs/Workflow/Terminar/WorkflowTransitionPreviewDtos.cs`. Origen: D-06, RQ-01, RQ-08. Verificación: serializacion expone el contrato autorizado y omite prioridad, TransitionKind y anexoObligatorio.
- [x] 2.2 [M] Crear modelos internos de identidad, tarea activa, procedencia, conectores y resultados tipados. Área/archivos: `MiApp.Models/Models/Workflow/Terminar/WorkflowPreviewModels.cs`. Origen: D-02 a D-05, D-08, RQ-02 a RQ-07, RQ-10. Verificación: Services y Repository compilan sin depender de DTOs HTTP para persistencia.

## 3. Persistencia de solo lectura

- [x] 3.1 [M] Implementar resolucion parametrizada de identidad Workflow desde usuario autenticado y alias confiable. Área/archivos: `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs`. Origen: D-02, D-05, RQ-02, RQ-11. Verificación: QueryOptions filtra `Relacion_Gestion`, limita duplicados y propaga cancelacion.
- [x] 3.2 [L] Implementar lectura de estado activo, ruta/actividad efectivas y `FLUJO_TRABAJO_WF` con allowlist. Área/archivos: `WorkflowPreviewRepositories.cs`. Origen: D-03, D-04, D-05, RQ-03, RQ-05, RQ-11. Verificación: predicados de actividad, duplicidad y metadato dinamico se prueban sin SQL concatenado por entrada HTTP.
- [x] 3.3 [L] Implementar consultas Ruta y Flujo con filtros de seguridad y destino seguro. Área/archivos: `WorkflowPreviewRepositories.cs`. Origen: D-05, RQ-06, RQ-07, RQ-08, RQ-11. Verificación: Ruta usa grupo/actividad/ruta; Flujo usa flujo/actividad/usuario fuente; no hay operaciones de escritura.

## 4. Caso de uso, seguridad y errores

- [x] 4.1 [M] Implementar autorizacion que resuelva claims normalizados e identidad Workflow persistida. Área/archivos: `MiApp.Services/Service/Workflow/Terminar/WorkflowPreviewAuthorizationService.cs`. Origen: D-02, D-03, D-14, RQ-02, RQ-04. Verificación: contexto ausente o ambiguo produce acceso denegado seguro y no consulta tarea/conectores.
- [x] 4.2 [L] Implementar `ConsultarTransicionesDisponiblesService.ConsultarAsync(long, CancellationToken)`. Área/archivos: `MiApp.Services/Service/Workflow/Terminar/ConsultarTransicionesDisponiblesService.cs`. Origen: D-03 a D-09, RQ-03 a RQ-11. Verificación: cubre 400/403/404/409/500, lista vacia 200, Ruta, Flujo y token opaco sin efectos.
- [x] 4.3 [M] Implementar catalogo y factory sanitizado del preview. Área/archivos: `MiApp.Services/Service/Workflow/Terminar/Errors/WorkflowPreviewErrors.cs`. Origen: D-08, RQ-10. Verificación: codigos/HTTP son unicos y detalles con SQL, rutas, tokens o conexiones no aparecen en AppResponses.
- [x] 4.4 [S] Implementar mapeo interno a DTO publico sin campos tecnicos. Área/archivos: `MiApp.Services/Service/Mapping/Workflow/Terminar/WorkflowTransitionPreviewMapping.cs`. Origen: D-06, RQ-08. Verificación: prueba de mapeo confirma contrato minimo y requisitos con procedencia segura.

## 5. API y composicion

- [x] 5.1 [M] Crear controller autenticado GET con Swagger, cancelacion y mapeo HTTP catalogado. Área/archivos: `Controllers/Workflow/Terminar/WorkflowTransitionPreviewController.cs`. Origen: D-01, D-08, RQ-01, RQ-10. Verificación: reflexion/controller tests confirman ruta, atributos, respuestas y ausencia de acceso a repository.
- [x] 5.2 [M] Registrar dependencias scoped en extension modular y una sola llamada de alto nivel. Área/archivos: `Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs`, `Program.cs`. Origen: D-10, RQ-12. Verificación: DI test resuelve controller y no hay registros nuevos directos del modulo en Program.

## 6. Pruebas automatizadas

- [x] 6.1 [L] Probar repositorios de identidad, tarea, fuente, Ruta y Flujo mediante metadatos estructurados de QueryOptions. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowPreviewRepositoryTests.cs`. Origen: D-05, D-09, RQ-03, RQ-05 a RQ-07, RQ-11, RQ-13. Verificación: filtros, parametros, allowlist, cancelacion y ausencia de escrituras quedan afirmados.
- [x] 6.2 [L] Probar autorizacion y caso de uso para todos los estados funcionales. Área/archivos: `WorkflowPreviewServiceTests.cs`. Origen: D-02 a D-09, RQ-02 a RQ-11, RQ-13. Verificación: casos 400/403/404/409/500, Ruta/Flujo, vacio y token opaco pasan.
- [x] 6.3 [M] Probar catalogo, factory, sanitizacion y mapeo publico. Área/archivos: `WorkflowPreviewErrorAndMappingTests.cs`. Origen: D-06, D-08, RQ-08, RQ-10, RQ-13. Verificación: no se filtran SQL, rutas, secretos, stack ni campos prohibidos.
- [x] 6.4 [M] Probar contrato/controller y composicion DI. Área/archivos: `WorkflowTransitionPreviewControllerTests.cs`, `WorkflowPreviewCompositionTests.cs`. Origen: D-01, D-10, D-14, RQ-01, RQ-12, RQ-13. Verificación: status, AppResponses, atributos y lifetimes scoped coinciden.

## 7. Documentacion tecnica

- [x] 7.1 [M] Crear documentos formales de requerimientos, cambios, funciones, contrato, frontend, pruebas, observabilidad y riesgos. Área/archivos: `Docs/Workflow/Terminar/Core/SCRUM-390-preview-transiciones-workflow/*.md`. Origen: D-12, RQ-01 a RQ-14. Verificación: nueve documentos describen firmas, filtros, errores, resultados y precondicion de autenticacion.
- [x] 7.2 [M] Crear diagramas Mermaid de casos de uso, secuencia, estados y clases con trazabilidad a codigo. Área/archivos: `Docs/Workflow/Terminar/Core/SCRUM-390-preview-transiciones-workflow/Diagramas/*.md`. Origen: D-12, RQ-14. Verificación: cuatro diagramas renderizables coinciden con clases/metodos implementados.
- [x] 7.3 [S] Enlazar la implementacion desde la arquitectura existente de Workflow/Terminar. Área/archivos: `Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/README.md`. Origen: D-12, RQ-14. Verificación: el README diferencia SCRUM-375 documental de SCRUM-390 ejecutable.

## 8. Validacion y publicacion

- [x] 8.1 [S] Ejecutar inventario E2E oficial y registrar escenario live o bloqueo concreto. Área/archivos: `Tools/e2e-agent`, `07-Pruebas.md`. Origen: D-11, RQ-13. Verificación: comando, exit code y decision quedan documentados.
- [x] 8.2 [M] Ejecutar build y pruebas focales de repository, service, contract y DI. Área/archivos: proyectos afectados y `tests/TramiteDiasVencimiento.Tests`. Origen: D-11, RQ-13. Verificación: comandos y conteos reales quedan en `07-Pruebas.md`.
- [x] 8.3 [M] Ejecutar prueba E2E live de 400/401/403/404/200 Ruta/Flujo y cero escrituras, o documentar impedimento reproducible. Área/archivos: `Tools/e2e-agent`. Origen: D-09, D-11, RQ-01 a RQ-13. Verificación: evidencia sanitizada no reemplaza fallos por mocks.
- [x] 8.4 [S] Validar OpenSpec estricto, docs-review, prompt-review y whitespace. Área/archivos: cambio completo. Origen: D-12, RQ-14. Verificación: comandos pasan o registran bloqueo exacto.
- [x] 8.5 [M] Ejecutar revision arquitectonica y registrar evidencia ligada al HEAD. Área/archivos: `architecture-review.json`. Origen: D-01 a D-14, RQ-01 a RQ-14. Verificación: no quedan hallazgos bloqueantes antes de publicar.
- [x] 8.6 [L] Publicar satelites en orden y completar reconstruccion final inmutable. Área/archivos: Models, DTOs, Repository, Services y Core. Origen: D-13, RQ-14. Verificación: PRs y `full_reconstruct` terminan con exito o bloqueo externo explicito. <!-- opsxj:post-publish -->
- [x] 8.7 [S] Entregar contrato, archivos, pruebas, documentacion, riesgos y limitaciones reales. Área/archivos: evidencia final SCRUM-390. Origen: D-01 a D-14, RQ-01 a RQ-14. Verificación: ningun pendiente se presenta como completado. <!-- opsxj:post-publish -->
