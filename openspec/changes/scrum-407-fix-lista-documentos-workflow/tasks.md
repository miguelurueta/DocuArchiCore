## 1. Exploración y decisiones

- [x] 1.1 [M] Inspeccionar fuentes modernas, documentación SCRUM-405 y legacy obligatorio. Área/archivos: paquete SCRUM-405, API, Services, Repository y fuentes legacy de Jira. Origen: D-02, D-03, RQ-02, RQ-03. Verificación: matriz de reglas con referencias exactas.
- [x] 1.2 [S] Confirmar repositorios y archivos realmente afectados. Área/archivos: `sync.md`, `design.md`. Origen: D-11, RQ-12. Verificación: matriz sin placeholders.
- [x] 1.3 [M] Resolver con código, legacy y datos reales la regla `FechaSeleccion`. Área/archivos: Services, Repository y documentación SCRUM-405. Origen: D-06, RQ-05, RQ-06. Verificación: decisión documentada con evidencia.
- [x] 1.4 [S] Completar PR Composition Strategy y secuencia `full_reconstruct`. Área/archivos: `design.md`, `sync.md`. Origen: D-11, RQ-12. Verificación: auditoría OPSXJ PASS.

## 2. Contrato DTO y errores

- [x] 2.1 [S] Agregar `WorkflowAccessMode` nullable sin identidades ni aliases del cliente. Área/archivos: `MiApp.DTOs/DTOs/GestorDocumental/Documentos/ListaDocumentosRadicados/`. Origen: D-01, RQ-01, RQ-02. Verificación: serialización y ausencia de propiedades prohibidas.
- [x] 2.2 [S] Implementar normalización y validación cerrada de fuente/modo. Área/archivos: DTO y servicio operacional. Origen: D-01, RQ-01. Verificación: default compatible y combinaciones inválidas 400.
- [x] 2.3 [S] Conservar o extender descriptores sin cambiar códigos públicos. Área/archivos: catálogo/fábrica de errores operacional. Origen: D-07, RQ-04, RQ-08. Verificación: contract tests 400/403/404/409/422/500.

## 3. Identidad y tarea canónicas

- [x] 3.1 [M] Reutilizar o extraer el único resolvedor de identidad Workflow. Área/archivos: `MiApp.Services/Service/Workflow/BandejaCorrespondencia/WorkflowInboxContextResolverService.cs`. Origen: D-02, RQ-02. Verificación: tests usuarioid→usuario/grupo/actividad/ruta.
- [x] 3.2 [S] Definir el contexto autenticado interno sin exponerlo en JSON. Área/archivos: Services o Models según responsabilidad confirmada. Origen: D-02, RQ-02. Verificación: compilación y test de contrato público.
- [x] 3.3 [M] Consultar tarea/contexto desde `estados_tarea_workflow` y `DAT_ADIC_TAR{ruta}`. Área/archivos: `MiApp.Repository/Repositorio/GestorDocumental/ContextoDocumental/`. Origen: D-03, RQ-03, RQ-04. Verificación: QueryOptions, columnas, join y parámetros exactos.
- [x] 3.4 [S] Validar el identificador de tabla solo desde ruta backend. Área/archivos: repositorio de contexto. Origen: D-03, RQ-03. Verificación: entrada inválida no alcanza SQL.
- [x] 3.5 [S] Preservar cardinalidad cero/uno/múltiple sin `LIMIT 1`. Área/archivos: Repository y Service. Origen: D-04, RQ-04. Verificación: 404 para cero y 409 para duplicidad.
- [x] 3.6 [S] Impedir que la consulta de autorización use `wf_gestion_tarea_usuario`. Área/archivos: pruebas Repository. Origen: D-03, RQ-03. Verificación: análisis estructural del plan/query generado.

## 4. Políticas y servicio

- [x] 4.1 [M] Implementar política pura `GESTION_RESPUESTA`. Área/archivos: Services de contexto documental. Origen: D-05, D-06, RQ-05. Verificación: propia permite; ajena, grupal, otra actividad, cerrada o inoperable deniegan.
- [x] 4.2 [M] Implementar política pura `WORKFLOW_INBOX`. Área/archivos: Services de contexto/Workflow. Origen: D-05, D-06, RQ-06. Verificación: directa permite; grupal sin asignar, otra actividad y otro usuario deniegan; estado DAT 0 salvo actividad ENLASE.
- [x] 4.3 [M] Integrar identidad, tarea y política en `ContextoDocumentalService.ResolveAsync`. Área/archivos: `ContextoDocumentalService.cs`. Origen: D-02 a D-05, RQ-02 a RQ-06. Verificación: matriz focal de bifurcaciones y códigos PASS.
- [x] 4.4 [M] Publicar `RADICACION` y traducirla a la política efectiva `PRODUCCION`. Área/archivos: catálogo de fuente, servicio operacional y endpoint/pipeline de eliminación. Origen: D-01, D-12, RQ-01, RQ-07. Verificación: respuesta publica RADICACION; restricciones y eliminación ejecutan PRODUCCION; modo informado retorna 400.
- [x] 4.5 [S] Garantizar que listar no escribe ni asigna tareas. Área/archivos: Services y Repository. Origen: D-05, D-09, RQ-06, RQ-09. Verificación: ausencia de operaciones write y estado persistido invariable.
- [x] 4.6 [S] Registrar DI en la extensión modular existente. Área/archivos: `DocuArchi.Api/Infrastructure/DependencyInjection/*ServiceCollectionExtensions.cs`. Origen: RQ-02, RQ-03. Verificación: test DI PASS y `Program.cs` sin registros de bajo nivel.

## 5. Controller, seguridad y observabilidad

- [x] 5.1 [S] Conservar ruta, `[ApiController]`, `[Authorize]`, claims y delegación. Área/archivos: `ListaDocumentosRadicadosOperacionalController.cs`. Origen: D-01, D-07, RQ-01, RQ-08. Verificación: controller tests y cero acceso a Repository.
- [x] 5.2 [S] Mapear solo errores implementados mediante `AppResponses<T>`. Área/archivos: Controller/Service. Origen: D-07, RQ-04, RQ-08. Verificación: status, Code, UserMessage, metadata y requestId.
- [x] 5.3 [S] Registrar regla, decisión y denialReason sin datos sensibles. Área/archivos: Services/logging. Origen: D-08, RQ-08. Verificación: captura de logs sin JWT, SQL ni radicado completo.
- [x] 5.4 [S] Actualizar Swagger con modos, default, ejemplos y respuestas. Área/archivos: DTO/Controller/OpenAPI. Origen: D-01, D-07, RQ-01, RQ-08. Verificación: OpenAPI documenta ambos modos y códigos reales.

## 6. Pruebas automatizadas focales

- [x] 6.1 [M] Probar serialización, normalización y combinaciones inválidas. Área/archivos: pruebas DTO/contrato. Origen: D-01, RQ-01. Verificación: suite focal PASS.
- [x] 6.2 [M] Probar identidad y políticas con casos propios, ajenos, grupales y cerrados. Área/archivos: pruebas Services. Origen: D-02, D-05, D-06, RQ-02, RQ-05, RQ-06. Verificación: matriz focal PASS.
- [x] 6.3 [M] Probar QueryOptions, parámetros, tabla segura, cardinalidad y fuente canónica. Área/archivos: pruebas Repository. Origen: D-03, D-04, RQ-03, RQ-04. Verificación: suite Repository PASS.
- [x] 6.4 [S] Probar DI, Controller y sanitización. Área/archivos: pruebas API. Origen: D-07, RQ-08. Verificación: suite API focal PASS.
- [x] 6.4.1 [M] Probar la traducción `RADICACION -> PRODUCCION` sin omitir reglas. Área/archivos: pruebas de catálogo, servicio operacional, propiedad, inventario, override y controller de eliminación. Origen: D-12, RQ-07. Verificación: fuente pública RADICACION, política efectiva PRODUCCION y fail-closed para fuentes desconocidas.
- [x] 6.5 [M] Ejecutar build multirrepositorio y suites relacionadas. Área/archivos: solución y proyectos impactados. Origen: RQ-01 a RQ-08. Verificación: comandos, SHA y resultados registrados sin ocultar fallos basales.

## 7. E2E live real obligatoria

- [x] 7.1 [S] Ejecutar inventario E2E antes de editar el escenario. Área/archivos: `Tools/e2e-agent/`, reporte SCRUM-407. Origen: D-09, RQ-09. Verificación: `e2e:inventory --scope SCRUM-407 --format json` conservado.
- [x] 7.2 [M] Implementar focalmente el escenario live SCRUM-407 reutilizando la infraestructura SCRUM-405 sin alterar su escenario histórico. Área/archivos: `Tools/e2e-agent/test/scrum407ListaDocumentosWorkflow.live.e2e.test.js`, `Tools/e2e-agent/run-scrum407-real.ps1`. Origen: D-09, RQ-09, RQ-10. Verificación: usa E2E_BASE_URL, login/JWT/API reales y ningún servidor simulado.
- [x] 7.3 [M] Implementar preflight real para API, login, credenciales, claims, aliases, bases y tablas. Área/archivos: escenario/utilidades E2E. Origen: D-09, RQ-09. Verificación: cada precondición queda PASS o blocked sin secretos.
- [x] 7.4 [M] Descubrir fixtures read-only desde identidad, tarea y DAT_ADIC_TAR canónicos. Área/archivos: E2E SCRUM-407. Origen: D-03, D-09, RQ-03, RQ-09. Verificación: no usa endpoint bajo prueba ni historial para decidir autorización.
- [x] 7.5 [M] Ejecutar GESTION_RESPUESTA: directa 200, propia sin historial 200, historial sobre ajena 403, ajena 403 y grupal 403. Área/archivos: E2E live. Origen: D-05, D-09, RQ-05, RQ-10. Verificación: directa, propia sin historial, ajena y grupal cuentan con respuestas HTTP reales independientes y requestId. `gestion-historial-no-concede-403` queda omitido por decisión explícita del solicitante el 2026-09-20, por ausencia de contexto/fixture; se conserva como `blocked/not-run` y no se declara PASS.
- [x] 7.6 [M] Ejecutar WORKFLOW_INBOX: directa con estado Workflow 200, grupal sin asignar 403, otra actividad 403 y ajena 403. Área/archivos: E2E live. Origen: D-05, D-09, RQ-06, RQ-10. Verificación: cuatro respuestas HTTP reales independientes con requestId.
- [x] 7.7 [M] Ejecutar fronteras: radicado alterado 409, sin JWT 401 y RADICACION+RADICACION válido 200. Área/archivos: E2E live. Origen: D-07, D-09, D-12, RQ-04, RQ-07, RQ-10. Verificación: respuesta real publica RADICACION y contiene filas para validar capacidades; los tres escenarios se ejecutan aunque otro falle.
- [x] 7.8 [M] Demostrar el falso 403 corregido. Área/archivos: reporte E2E SCRUM-407. Origen: D-10, RQ-03, RQ-11. Verificación: tarea propia, ausencia de historial y HTTP 200 explícitos.
- [x] 7.9 [S] Verificar cero writes de negocio. Área/archivos: E2E/reporte. Origen: D-09, RQ-09, RQ-11. Verificación: asignación, estado y fechas iguales antes/después.
- [x] 7.10 [M] Emitir evidencia JSON/HTML acumulativa. Área/archivos: `Tools/e2e-agent/reports/`. Origen: D-10, RQ-10, RQ-11. Verificación: no `scenarios: []`; incluye fixture, modo, precondición, HTTP, código, requestId, duración y status.

## 8. Documentación AS-BUILT

- [x] 8.1 [M] Actualizar transversalmente el paquete técnico SCRUM-405 con la sección SCRUM-407. Área/archivos: `Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-405-lista-documentos-radicado-operacional/`. Origen: D-11, RQ-12. Verificación: todos los archivos exigidos actualizados y ninguna carpeta paralela.
- [x] 8.2 [M] Actualizar contratos frontend, seguridad, observabilidad, SQL/rollback, riesgos y resultados reales. Área/archivos: paquete SCRUM-405. Origen: D-01 a D-11, RQ-01 a RQ-12. Verificación: contratos coinciden con código final.
- [x] 8.3 [M] Actualizar diagramas Mermaid y contrato estructural. Área/archivos: `Diagramas/` del paquete SCRUM-405. Origen: D-02 a D-05, D-11, RQ-12. Verificación: prueba estructural PASS contra firmas compiladas.
- [x] 8.4 [S] Actualizar flujo textual Cliente→Controller→Service→Repository→Respuesta. Área/archivos: `03-Flujo-Tecnico-Detallado.md`. Origen: D-01 a D-08, RQ-01 a RQ-08. Verificación: firmas, filtros, decisiones y HTTP coinciden con código.

## 9. Validación, publicación y cierre

- [x] 9.1 [S] Validar OpenSpec estricto y registrar aprobación. Área/archivos: cambio SCRUM-407. Origen: RQ-12. Verificación: `openspec.cmd validate scrum-407-fix-lista-documentos-workflow --strict` PASS.
- [x] 9.2 [M] Ejecutar revisión arquitectónica ligada al commit funcional. Área/archivos: `architecture-review.json`. Origen: D-01 a D-11, RQ-01 a RQ-12. Verificación: revisión vigente sin bloqueantes; evidencia ligada al commit funcional y observación no bloqueante `NU1903` registrada.
- [x] 9.3 [M] Publicar PRs y manifiesto con SHA reales. Área/archivos: `sync.md`, `orchestration-state.json`, `build-manifest.json`. Origen: D-11, RQ-12. Verificación: manifiesto remoto PASS. <!-- opsxj:post-publish -->
- [x] 9.4 [M] Ejecutar CI full reconstruct y comparar unidad inmutable. Área/archivos: CI multirrepositorio. Origen: RQ-01 a RQ-12. Verificación: manifiesto, SHA, validationUnitId, perfiles, comandos y digest coinciden. Run `35547862827`: los cuatro checks PASS. <!-- opsxj:post-publish -->
- [ ] 9.5 [S] Archivar solo después de merges, E2E real, AS-BUILT y CI aprobados. Área/archivos: OpenSpec/Jira. Origen: D-09 a D-11, RQ-09 a RQ-12. Verificación: Jira finalizado y archivo remoto confirmado. <!-- opsxj:post-publish -->
