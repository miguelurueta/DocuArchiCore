# Tareas SCRUM-452 — Worker y extracción compartida

Origen: decisiones D-01..D-11 en refinement.md; requisitos RQ-01..RQ-12 en specs/jira-scrum-452/spec.md. Complejidad relativa S/M/L; no implica estimación temporal. Las tareas iniciales del generador se conservan en la carpeta técnica, Evidencias/tasks-iniciales.md.

## 1. Descubrimiento y contratos

- [x] 1.1 [S] Identificar alcance fase 3 y dependencias SCRUM-450/451. Área/archivos: prompt 03, README y contrato común. Origen: D-01, RQ-12. Verificación: fuentes y exclusiones registradas en refinement.md.
- [x] 1.2 [S] Regenerar contexto y registrar commits/estado de repos. Área/archivos: openspec/context/multi-repo-context.md y Evidencias/baseline.json. Origen: D-01, RQ-12. Verificación: baseline con HEAD, rama y cambios preexistentes de siete repos.
- [x] 1.3 [S] Inspeccionar persistencia, claim actual, creación de jobs y frontera HTTP. Área/archivos: StorageProcessingIntentRepository, DocumentProcessingServices, DocumentProcessingController. Origen: D-02, D-05, D-09, RQ-01, RQ-05, RQ-11. Verificación: hallazgos referenciados en refinement.md, sin atribuir ejecución funcional.
- [x] 1.4 [S] Registrar reconstrucción completa del workspace. Área/archivos: Evidencias/workspace-reconstruct.json. Origen: D-10, RQ-12. Verificación: comando opsxj:workspace:reconstruct finalizado con restore/build y resultado sanitizado identificado.
- [x] 1.5 [M] Resolver estructura SQL de reserva idempotente y operación/checkpoint antes de crear modelos. Área/archivos: documentación Sql de SCRUM-452 y tests/Sql/StorageProcessingScrum452Sql.Tests.ps1. Origen: D-05, D-08, D-11, RQ-05, RQ-09, RQ-12. Verificación: tres tablas ra_ sin procedimientos, migración aditiva y rollback operativo documentados; 23 comprobaciones correctas en MySQL 5.1.37 aislado, evidencia sql-validation.json.
- [x] 1.6 [M] Inspeccionar idempotencia de colas OCR/Office y contrato del consumidor de jobs. Área/archivos: colas/adaptadores existentes y consumidor React localizado por búsqueda. Origen: D-05, D-09, RQ-05, RQ-11. Verificación: identificar ventana padre/hijo y semántica de message, Code y status antes de editar.

## 2. Claim y política

- [x] 2.1 [M] Implementar selector paginado de intenciones elegibles y leases vencidos en DB. Área/archivos: MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud. Origen: D-02, RQ-01. Verificación: páginas estables por id sin filtrar después de LIMIT ni mezclar bases.
- [x] 2.2 [M] Implementar reserva atómica con presupuesto distribuido por base/perfil. Área/archivos: repositorio de intención y política existentes. Origen: D-02, RQ-01. Verificación: dos conexiones compitiendo obtienen un único dueño y respetan el último cupo.
- [x] 2.3 [M] Implementar heartbeat y finalización condicionados a propietario/revisión. Área/archivos: repositorio y modelos de claim. Origen: D-02, RQ-01. Verificación: dueño vencido no renueva, publica ni libera lease recuperado.
- [x] 2.4 [M] Reevaluar política y conservar snapshot efectivo de cada intento. Área/archivos: StorageProcessingPolicyResolver y servicio de despacho del componente existente. Origen: D-03, RQ-02. Verificación: pausa impide pendientes, permite finalizar en curso y reactivación no lanza backfill.
- [x] 2.5 [M] Clasificar errores y programar backoff acotado. Área/archivos: servicio de despacho y campos attempts/next_attempt_at/last_error_code. Origen: D-07, RQ-10. Verificación: timeout recuperable tiene próxima fecha/presupuesto y error permanente no entra en bucle.

## 3. Fuente y despacho idempotente

- [x] 3.1 [M] Resolver cada archivo del manifiesto conservando identidad documental. Área/archivos: DocumentProcessingServices/StoredDocumentDocumentProcessingResolver y componente de integración. Origen: D-04, RQ-03, RQ-06. Verificación: documento de varios archivos incluye secundarios y formato real sin usar solo ResolvePrimaryStoredFile.
- [x] 3.2 [M] Verificar hashes y estabilidad del conjunto en background. Área/archivos: StorageProcessingPhysicalManifest y servicio de despacho. Origen: D-04, RQ-03. Verificación: cambio de bytes/listado durante lectura impide publicación vigente.
- [x] 3.3 [M] Extender creación interna de DocumentProcessing con reserva idempotente persistida. Área/archivos: MiApp.Repository/Repositorio/DocumentProcessing/Core y MiApp.Services/Service/DocumentProcessing/Core. Origen: D-05, RQ-05. Verificación: replay concurrente recupera el mismo padre y payload diferente da conflicto.
- [x] 3.4 [M] Recuperar creación del hijo OCR sin duplicar encolado. Área/archivos: adaptador/cola OCR existentes. Origen: D-05, RQ-05. Verificación: caída padre/hijo/vínculo en DB real conserva un solo trabajo de extracción.
- [x] 3.5 [M] Recuperar creación del hijo Office sin duplicar encolado. Área/archivos: adaptador/cola Office existentes. Origen: D-05, RQ-05. Verificación: replay tras caída reutiliza trabajo Office y resultado real.
- [x] 3.6 [M] Imponer ejecución asíncrona al camino de integración. Área/archivos: IDocumentProcessingService y su request interno. Origen: D-05, RQ-04. Verificación: metadata sync no ejecuta el procesador inline y consumidores síncronos previos conservan su comportamiento.
- [x] 3.7 [M] Persistir vínculo único por archivo y recuperar jobs sin vínculo. Área/archivos: StorageProcessingExtractionLinkRepository. Origen: D-05, D-07, RQ-05, RQ-10. Verificación: repetir despacho/vínculo no genera otra extracción ni acepta identidad ajena.

## 4. Resultado común y vigencia

- [x] 4.1 [M] Proyectar fragmentos OCR mediante lector existente. Área/archivos: DocumentProcessing/Ocr/Artifacts y contrato interno de integración. Origen: D-06, RQ-07. Verificación: referencia estable conserva archivo/secuencia/PageNumber nullable sin copia autoritativa adicional.
- [x] 4.2 [M] Adaptar resultado Office al mismo contrato de referencias. Área/archivos: DocumentProcessing/Office y componente de integración. Origen: D-06, RQ-07. Verificación: referencia abre un resultado real Office sin segundo extractor.
- [x] 4.3 [M] Agregar completitud y calidad de todos los archivos. Área/archivos: servicio de resultado documental del componente existente. Origen: D-06, RQ-08. Verificación: archivo faltante/no soportado o artefacto ausente impide listo completo.
- [x] 4.4 [M] Reconciliar versión sustituida, borrados y finalizaciones tardías. Área/archivos: reconciliación e IsCurrentAsync existentes. Origen: D-07, RQ-08, RQ-10. Verificación: reextracción fallida no habilita texto antiguo y retención histórica se conserva.

## 5. Backfill y composición

- [x] 5.1 [M] Persistir operación y checkpoint de backfill por base/gabinete. Área/archivos: modelos/repositorios del componente tras resolver 1.5. Origen: D-08, RQ-09. Verificación: nueva conexión recupera checkpoint y replay administrativo no clona operación.
- [x] 5.2 [M] Implementar una página de backfill bajo autorización/política/presupuesto existentes. Área/archivos: servicio interno del componente. Origen: D-08, RQ-09. Verificación: omite vigente y avanza por clave estable sin perder documentos tras interrupción.
- [x] 5.3 [M] Integrar despacho y reconciliación en el host existente con scopes por iteración. Área/archivos: DocuArchi.Api/Infrastructure/HostedServices/OcrWorkerHostedService.cs y extensión DI DocumentProcessing. Origen: D-01, D-10, RQ-04, RQ-10. Verificación: DI resuelve dependencias sin capturar scoped y cancelar host deja trabajo durable recuperable.

## 6. Frontera HTTP y evidencia funcional

- [x] 6.1 [M] Preservar causa y diagnóstico sanitizado del GET de jobs. Área/archivos: DocumentProcessingController y servicios/factory existentes afectados. Origen: D-09, RQ-11. Verificación: sin migración general, contrato/HTTP status previos preservados y sin excepciones crudas en respuesta/log.
- [x] 6.2 [M] Probar respuesta HTTP Production y correlación conforme a ERR-01..08. Área/archivos: tests/TramiteDiasVencimiento.Tests y evidencia propia. Origen: D-09, RQ-11. Verificación: causa conocida/desconocida, resultado fallido sin excepción, fallo secundario aplicable, sanitización antes de truncar y requestId en logs.
- [x] 6.3 [M] Ejecutar pruebas DB/archivos de concurrencia, caídas y replay. Área/archivos: pruebas de integración SCRUM-452. Origen: D-02, D-04, D-05, RQ-01, RQ-03, RQ-05. Verificación: conexiones/procesos independientes observan fencing e idempotencia durable.
- [x] 6.4 [S] Inventariar runner E2E y registrar decisión de reutilización. Área/archivos: Tools/e2e-agent y Evidencias. Origen: D-10, RQ-12. Verificación: npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-452 --format json ejecutado antes del flujo real.
- [x] 6.5 [M] Verificar PDF textual, PDF escaneado y Office con proveedores reales. Área/archivos: pruebas focales y Evidencias SCRUM-452. Origen: D-06, D-10, RQ-06, RQ-07, RQ-08. Verificación: resultados/artefactos reales; proveedores ausentes se declaran bloqueados sin passed.
- [x] 6.6 [M] Ejecutar regresión de consumidores existentes y build de proyectos afectados. Área/archivos: pruebas de DocumentProcessing/OCR/Office/almacenamiento y consumidor real. Origen: D-01, D-09, RQ-04, RQ-11, RQ-12. Verificación: contratos anteriores estables y build final registrado.

## 7. Documentación y revisión

- [x] 7.1 [S] Definir requisitos finales testables y decisiones trazables. Área/archivos: proposal.md, design.md, refinement.md y spec.md. Origen: D-01..D-11, RQ-01..RQ-12. Verificación: cada requisito tiene escenarios y cada tarea declara área/origen/verificación.
- [x] 7.2 [M] Completar documentación técnica propia con funciones, contratos, diagramas y operación/rollback. Área/archivos: Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-452-worker-extraccion-compartida. Origen: D-10, RQ-12. Verificación: documentación describe implementación real y enlaza SCRUM-450/451 sin reescribir su evidencia.
- [x] 7.3 [M] Revisar código y registrar architecture-review con commits y hashes finales. Área/archivos: architecture-review.json y Evidencias propias. Origen: D-09, D-10, RQ-11, RQ-12. Verificación: exactamente ERR-01..08 con código/prueba/resultado ejecutado; ningún pendiente se declara passed.
- [x] 7.4 [S] Reconciliar composición PR y orchestration-state antes de publicar. Área/archivos: design.md, sync.md y orchestration-state.json mediante tooling existente. Origen: D-01, RQ-12. Verificación: plan final, dependencias y modos de validación coinciden con repos realmente modificados; no editar identidad inmutable manualmente.
- [ ] 7.5 [S] Entregar estado verificable y publicar solo tras cumplir gates y autorización de publicación. Área/archivos: PR coordinador y PR satélite con cambios reales. Origen: D-10, RQ-12. Verificación: evidencia y revisión vigentes, sin activación OCR productiva ni cierre con pruebas pendientes. <!-- opsxj:post-publish -->

Publicacion autorizada por la continuacion del usuario. Models PR #139 publicado; Repository/Services/API esperan la dependencia. GitHub Actions no inicio Models por facturacion/limite de gasto. La tarea 7.5 sigue pendiente hasta CI e integracion verificables; evidencia en Evidencias/publication-status.json.
