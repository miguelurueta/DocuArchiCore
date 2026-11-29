# Plan ejecutable SCRUM-453

S/M/L expresan complejidad relativa. Cada tarea tiene un entregable y una verificación principal. Sustituye las 38 tareas genéricas iniciales; no había tareas completadas previamente. Rutas con puntos suspensivos se resuelven dentro del componente DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud de la capa indicada.

## 1. Descubrimiento y diseño

- [x] 1.1 [S] Contrastar Jira, fase04 y contratos450–452. Área/archivos: `refinement.md`. Origen: D-01, RQ-08. Verificación: rutas y brechas enlazadas a código real.
- [x] 1.2 [S] Definir matriz de impacto y secuencia de PRs. Área/archivos: `design.md y orchestration-state.json`. Origen: D-01, D-08, RQ-08. Verificación: seis repos de implementación y DAG sin ciclos.
- [x] 1.3 [S] Concretar requisitos y decisiones de autorización/frescura. Área/archivos: `specs/jira-scrum-453/spec.md y design.md`. Origen: D-04, D-05, RQ-03, RQ-04, RQ-05. Verificación: escenarios incluyen revocación y OCR deshabilitado.
- [x] 1.4 [S] Sincronizar el criterio E2E de salida del núcleo en prompt y Jira. Área/archivos: `prompt fase04 y SCRUM-453`. Origen: D-07, RQ-09. Verificación: fuente/Jira exigen consulta autorizada antes de Solicitud.
- [x] 1.5 [S] Inventariar runners reutilizables y registrar selección. Área/archivos: `Tools/e2e-agent y 07-Pruebas.md`. Origen: D-07, RQ-09. Verificación: e2e:inventory ejecutado y runner452 diferenciado de dobles.
- [x] 1.6 [S] Incorporar la estrategia E2E aprobada y su matriz de 11 endpoints. Área/archivos: `Pruebas/Matriz-E2E.md, design.md y specs/jira-scrum-453/spec.md`. Origen: D-09, RQ-09. Verificación: E2E-01..11 cubren exactamente las 11 rutas en tres flujos con resultados esperados y criterio de cierre, sin marcar ejecución aprobada.

## 2. Contratos y persistencia

- [x] 2.1 [M] Definir DTOs de política y pausa con validación de revisión/límites. Área/archivos: `MiApp.DTOs/DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. Origen: D-02, D-06, RQ-01. Verificación: serialización y límites inválidos cubiertos.
- [x] 2.2 [M] Definir DTOs de intención y operación asíncrona. Área/archivos: `MiApp.DTOs/DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. Origen: D-03, D-06, RQ-02. Verificación: 202 incluye operationId/statusUrl sin campo sensible.
- [x] 2.3 [M] Definir DTOs de texto y búsqueda con referencias seguras. Área/archivos: `MiApp.DTOs/DTOs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. Origen: D-05, D-06, RQ-04, RQ-06. Verificación: contratos expresan disponibilidad y límites sin paths.
- [x] 2.4 [M] Añadir modelos internos de consulta y comando administrativo. Área/archivos: `MiApp.Models/Models/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. Origen: D-03, D-05, RQ-02, RQ-05. Verificación: modelo corresponde al DDL revisado y no depende de HTTP.
- [x] 2.5 [M] Preparar migración administrativa aditiva con preflight y verificación. Área/archivos: `carpeta SCRUM-453/Sql`. Origen: D-03, RQ-02. Verificación: SQL válido en MySQL5.1; rollback no borra evidencia.
- [x] 2.6 [M] Persistir comandos administrativos con replay canónico. Área/archivos: `MiApp.Repository/.../StorageProcessingAdministrativeOperationRepository.cs`. Origen: D-03, RQ-02. Verificación: misma clave/payload devuelve mismo ID y distinto produce conflicto controlado en DB real; el HTTP409 se verifica al implementar la frontera.
- [x] 2.7 [M] Implementar transición retry y registro de comando atómicos. Área/archivos: `MiApp.Repository/.../StorageProcessingAdministrativeOperationRepository.cs y StorageProcessingDispatchRepository.cs`. Origen: D-03, RQ-02. Verificación: conflicto/lease activo no crea comando ni duplica job.
- [x] 2.8 [M] Añadir lecturas acotadas de intenciones/operaciones por scope. Área/archivos: `MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. Origen: D-02, D-03, RQ-01, RQ-02. Verificación: lista/detalle no mezclan bases ni snapshots privados.

## 3. Autorización y consulta

- [x] 3.1 [M] Extraer autorización documental común preservando precedencia. Área/archivos: `MiApp.Repository y adaptador histórico existente`. Origen: D-04, RQ-03, RQ-08. Verificación: grupo/usuario/ambigüedad/revocación mantienen semántica previa.
- [x] 3.2 [M] Construir selección de candidatos autorizados por gabinete. Área/archivos: `MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. Origen: D-04, D-05, RQ-03, RQ-04. Verificación: candidatos completos dentro de presupuesto y SQL parametrizado.
- [x] 3.3 [M] Verificar vigencia de lectura sin escrituras ni bypass de flag. Área/archivos: `MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. Origen: D-05, RQ-05. Verificación: archivo reemplazado excluido incluso con integración apagada.
- [x] 3.4 [M] Buscar fragmentos OCR/Office literalmente sobre conjunto permitido. Área/archivos: `MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. Origen: D-05, RQ-04. Verificación: wildcards escapados, total/página coherentes y exceso rechazado.
- [x] 3.5 [M] Proyectar texto, disponibilidad y referencias de archivo/fragmento. Área/archivos: `MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. Origen: D-05, D-06, RQ-05, RQ-06. Verificación: solo versión vigente; pending/excluded distintos de cero coincidencias.

## 4. Administración y frontera HTTP

- [x] 4.1 [M] Orquestar actualización de política y pausa con actor servidor. Área/archivos: `MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. Origen: D-02, RQ-01. Verificación: perfil inválido o revisión vencida no altera política/auditoría.
- [x] 4.2 [M] Orquestar retry/backfill/resume con operaciones existentes. Área/archivos: `MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. Origen: D-03, RQ-02. Verificación: replay y operación pausada no disparan trabajo HTTP.
- [x] 4.3 [M] Extender catálogo/factory de errores reutilizando sanitización. Área/archivos: `MiApp.Services/Service/DocumentProcessing y diagnóstico Dapper`. Origen: D-06, RQ-07. Verificación: causa conocida/desconocida y rollback secundario preservados.
- [x] 4.4 [M] Exponer política, pausa y estados administrativos. Área/archivos: `DocuArchi.Api/Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. Origen: D-02, D-06, RQ-01, RQ-02. Verificación: HTTP serializado aplica autenticación/permiso/status.
- [x] 4.5 [M] Exponer comandos retry/backfill/resume con Location. Área/archivos: `DocuArchi.Api/Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. Origen: D-03, D-06, RQ-02. Verificación: 202 y Location refieren misma operación durable.
- [x] 4.6 [M] Exponer lectura textual y búsqueda autorizadas. Área/archivos: `DocuArchi.Api/Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. Origen: D-04, D-05, D-06, RQ-03, RQ-04, RQ-05, RQ-06. Verificación: denegaciones no revelan texto/conteos y GET no escribe.
- [x] 4.7 [S] Registrar composición modular y metadata OpenAPI. Área/archivos: `DocuArchi.Api/Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs`. Origen: D-01, D-06, RQ-08. Verificación: contenedor real resuelve servicios con lifetimes correctos.

## 5. Verificación ejecutable

- [x] 5.1 [M] Verificar concurrencia/auditoría/replay con MySQL real. Área/archivos: `tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationMySqlTests.cs`. Origen: D-02, D-03, RQ-01, RQ-02. Verificación: competidores y replays dejan una escritura/operación coherente.
- [x] 5.2 [M] Verificar aislamiento, ACL, revocación y paginación real. Área/archivos: `tests/TramiteDiasVencimiento.Tests/StorageProcessingAuthorizedQueryTests.cs`. Origen: D-04, D-05, RQ-03, RQ-04. Verificación: totales y páginas excluyen documentos ajenos antes de limitar.
- [x] 5.3 [M] Verificar frescura y pureza de GET con flags apagados. Área/archivos: `tests/TramiteDiasVencimiento.Tests/StorageProcessingTextReadTests.cs`. Origen: D-05, RQ-05, RQ-06. Verificación: versiones obsoletas no aparecen y tablas de jobs/intenciones no cambian.
- [x] 5.4 [M] Verificar ERR-01..08 en HTTP serializado Production y logs. Área/archivos: `tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs`. Origen: D-06, RQ-07. Verificación: aserciones observan causa, sanitización antes de truncar y correlación.
- [x] 5.5 [M] Ejecutar regresión de jobs, almacenamiento y adaptador histórico. Área/archivos: `tests/TramiteDiasVencimiento.Tests`. Origen: D-01, D-04, RQ-08. Verificación: rutas/message/Code/status y precedencia de permisos permanecen compatibles.
- [x] 5.6.1 [S] Preparar fixtures y ciclo de vida aislado del runner vivo. Área/archivos: `Tools/e2e-agent/run-scrum453-live.cjs`. Origen: D-07, D-09, RQ-09. Verificación: API Production, MySQL, autenticación/proveedores reales y limpieza en finally preservan API/configuración del usuario.
- [x] 5.6.2 [M] Implementar F-01 de política/herencia/pausa. Área/archivos: `Tools/e2e-agent/run-scrum453-live.cjs, casos E2E-01..03`. Origen: D-02, D-09, RQ-01, RQ-09. Verificación: tres endpoints con HTTP/persistencia/auditoría y conflictos de revisión, permisos y pausa observados.
- [x] 5.6.3 [M] Implementar F-02 de operaciones durables. Área/archivos: `Tools/e2e-agent/run-scrum453-live.cjs, casos E2E-04..09`. Origen: D-03, D-09, RQ-02, RQ-09. Verificación: seis endpoints con replay, estados, checkpoint tras reinicio y ausencia de jobs/documentos duplicados.
- [x] 5.6.4 [M] Implementar F-03 de almacenamiento/extracción/consulta. Área/archivos: `Tools/e2e-agent/run-scrum453-live.cjs, casos E2E-10..11`. Origen: D-04, D-05, D-09, RQ-03, RQ-04, RQ-05, RQ-06, RQ-09. Verificación: PDF escaneado/textual y DOCX recuperables, revocación, aislamiento, frescura y conteos antes de página aun con OCR apagado.
- [x] 5.6.5 [S] Emitir resultados y referencias de evidencia por endpoint. Área/archivos: `Tools/e2e-agent/run-scrum453-live.cjs y Evidencias/ de SCRUM-453`. Origen: D-07, D-09, RQ-09, RQ-10. Verificación: reporte registra expected/observed, requestId, HTTP sanitizado y comprobación durable por E2E-01..11 sin secretos.
- [x] 5.6.6 [M] Ejecutar los tres flujos y verificar el cierre E2E completo. Área/archivos: `Tools/e2e-agent/run-scrum453-live.cjs y 07-Pruebas.md`. Origen: D-07, D-09, RQ-09, RQ-10. Verificación: E2E-01..11 y F-01..03 aprobados con código/proveedores reales y limpieza confirmada; pendiente/fallo/skipped/sin evidencia impide declarar cierre.
- [x] 5.7 [S] Medir consultas y confirmar presupuestos con DB/archivos reales. Área/archivos: `evidencias SCRUM-453 y consulta D-05`. Origen: D-05, D-07, RQ-04, RQ-09. Verificación: duraciones/dataset/límites registrados sin rendimiento inventado.

## 6. Documentación y revisión

- [x] 6.1 [M] Documentar contratos, casos, funciones y cuatro diagramas. Área/archivos: `carpeta propia SCRUM-453, documentos01..09 y Diagramas`. Origen: D-07, RQ-10. Verificación: enlaces a450–452 y fuentes/símbolos exactos.
- [x] 6.2 [M] Validar legibilidad y revisión semántica de miembros afectados. Área/archivos: `architecture-review.json.codeReadabilityReview`. Origen: D-07, RQ-10. Verificación: opsxj:code-readability -Verify con nombres/XML/hash vigentes.
- [x] 6.3 [M] Registrar revisión ejecutada por ERR-01..08. Área/archivos: `architecture-review.json.apiErrorReview`. Origen: D-06, D-07, RQ-07, RQ-10. Verificación: scope justificado, código/prueba/resultado/comando/hash por requisito.
- [x] 6.4 [M] Validar documentación local DOC-01..08 contra fuentes finales. Área/archivos: `local-documentation.json y documentación SCRUM-453`. Origen: D-07, RQ-10. Verificación: docs-validate-local sin pendientes, sin tareas nuevas de CI.
- [x] 6.5 [S] Reconstruir solución completa con commits finales y validar entrega local. Área/archivos: `coordinador y cinco satélites; evidencia full_reconstruct`. Origen: D-01, D-08, RQ-08, RQ-10. Verificación: build/tests reales y entrega local verificada; no reutilizar baseline como cierre.

## 7. Publicación y cierre

- [ ] 7.1 [S] Publicar PRs con revisión vigente y dependencias fijadas. Área/archivos: `opsxj:orchestrate:publish y sync.md`. Origen: D-08, RQ-10. Verificación: gates previos aprobados y PRs reales por repo; <!-- opsxj:post-publish -->.
- [ ] 7.2 [S] Completar CI/merge final y restaurar privacidad. Área/archivos: `comando existente de visibilidad y repos declarados`. Origen: D-08, RQ-10. Verificación: siete repos privados al final y commits MERGED comprobados; <!-- opsxj:post-publish -->.
- [ ] 7.3 [S] Cerrar documentación/Jira tras entrega y archivo verificados. Área/archivos: `opsxj:orchestrate:archive, evidencias y Jira`. Origen: D-07, D-08, RQ-10. Verificación: solo cerrar tras todos los PRs merged, archivo remoto y entrega local; <!-- opsxj:post-publish -->.
