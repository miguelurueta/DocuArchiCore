# SCRUM-451 — Propuesta de tareas atómicas

Propuesta de sustitución completa de las 33 tareas genéricas pendientes de tasks.md. No modifica ese archivo ni inicia implementación. Complejidad relativa: 3 S, 27 M, 0 L. Las tareas de publicación se difieren con la marca del flujo.

Fuentes: design.md, refinement.md D-01..D-08, specs/jira-scrum-451/spec.md RQ-01..RQ-10, openspec/context/OPSXJ_BACKEND_RULES.md y norma ERR-01..08.

## 1. Contratos y preparación

- [ ] 1.1 [S] Fijar baseline y ramas por repo preservando cambios locales ajenos. Área/archivos: `sync.md`, `Evidencias/baseline.json`. Origen: D-01, D-08, RQ-09, RQ-10. Verificación: SHA/rama/estado de cada repo identificados y csproj.user de API excluido de cambios funcionales.
- [ ] 1.2 [M] Congelar el contrato durable del conjunto esperado y su ubicación en el esquema SCRUM-450. Área/archivos: `MiApp.Models/Models/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`, documentación propia `Sql/` si corresponde. Origen: D-02, D-03, RQ-01, RQ-02. Verificación: campos, nulabilidad, nombres relativos, compatibilidad MySQL 5.1 y migración/rollback están definidos sin confundir plan con manifiesto confirmado.
- [ ] 1.3 [M] Registrar contrato HTTP y consumidor reales antes del cambio. Área/archivos: `AlmacenarDocumentoUseCase`, controller almacenamiento y consumidor React `almacenamientoDocumentalUpload.service.ts`. Origen: D-01, D-08, RQ-08. Verificación: ejemplos serializados fijan success/message/data/meta/errors, Code, UserMessage, requestId y HTTP status.

## 2. Persistencia

- [ ] 2.1 [M] Permitir admisión con conexión y transacción externas sin administrar su ciclo de vida. Área/archivos: `MiApp.Repository/.../StorageProcessingStore.cs`, `StorageProcessingIntentRepository.cs`. Origen: D-02, RQ-01, RQ-09. Verificación: prueba DB demuestra que rollback documental elimina también la intención sin commit independiente.
- [ ] 2.2 [M] Persistir el conjunto esperado y la decisión auditable en admisión. Área/archivos: `MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. Origen: D-02, D-03, RQ-01, RQ-02, RQ-05. Verificación: tras cerrar la conexión del request, el conjunto y exclusión se recuperan sin depender de memoria ni rutas absolutas.
- [ ] 2.3 [M] Implementar consulta de pendientes mediante cursor ordenado y parámetros. Área/archivos: `StorageProcessingIntentRepository`, `StorageProcessingStore.Session`. Origen: D-04, RQ-03, RQ-09. Verificación: más de dos páginas con estados cambiantes se recorren sin omisiones ni cruce de scope.
- [ ] 2.4 [M] Hacer confirmación/materialización idempotente con revisión esperada y exclusión de cancelación. Área/archivos: `StorageProcessingManifestRepository`, `StorageProcessingIntentRepository`. Origen: D-03, D-05, RQ-02, RQ-04. Verificación: carrera DB real deja una versión canónica o cancelación, nunca ready sobre contenido cancelado.
- [ ] 2.5 [M] Añadir invalidación por identidad y versión conservando evidencia histórica. Área/archivos: repositorio de intenciones y vínculos de extracción existentes. Origen: D-05, D-07, RQ-04, RQ-07. Verificación: actualización con revisión vencida no afecta la versión vigente ni elimina extracciones históricas.

## 3. Integración del almacenamiento

- [ ] 3.1 [M] Resolver política y preparar admisión sin invocar procesadores OCR. Área/archivos: `MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. Origen: D-01, D-02, RQ-05, RQ-09. Verificación: política deshabilitada conserva guardado y decisión auditable; procesador OCR no recibe llamadas.
- [ ] 3.2 [M] Integrar escritura de intención en el commit documental existente. Área/archivos: `StorageTransactionCoordinator.ExecuteAsync`. Origen: D-02, RQ-01. Verificación: fallo de admisión provoca rollback documental y conserva causa primaria.
- [ ] 3.3 [M] Verificar el conjunto físico completo contra el plan durable. Área/archivos: `StoragePlanBuilder`, `StorageFileWriter`, servicio de confirmación. Origen: D-03, RQ-02. Verificación: archivo faltante, .tmp, hash o tamaño distinto impiden confirmación de la versión.
- [ ] 3.4 [M] Confirmar después de la fase física preservando éxito documental ante fallo de confirmación. Área/archivos: `DocumentStorageOrchestrator`, `StoragePhysicalPhaseExecutor`. Origen: D-03, D-06, RQ-02, RQ-05, RQ-06. Verificación: fallo post-guardado mantiene contrato exitoso y una intención recuperable.
- [ ] 3.5 [M] Preservar causa primaria ante fallo de compensación física o DB. Área/archivos: catches de `StoragePhysicalPhaseExecutor` y `DocumentStorageOrchestrator`. Origen: D-05, RQ-04, RQ-08. Verificación: error secundario no sustituye excepción/código primarios y no se publican mensajes crudos.
- [ ] 3.6 [M] Vincular cancelación de intención al recorrido de compensación. Área/archivos: `DocumentStorageOrchestrator`, servicios de compensación existentes. Origen: D-05, RQ-04. Verificación: cancelación precede destrucción y una caída intermedia no habilita despacho de contenido compensado.
- [ ] 3.7 [M] Clasificar inconsistencias de contenido y del índice derivado. Área/archivos: confirmación y `StoragePhysicalPhaseExecutor.TryUpdateExpedienteIndiceXmlAsync`. Origen: D-06, RQ-06. Verificación: prueba distingue XML índice expediente fallido de documento/XML propio incompleto.
- [ ] 3.8 [M] Implementar reconciliador acotado con revalidación de registro y archivos. Área/archivos: `MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud`. Origen: D-04, RQ-03. Verificación: reanudación tras caída confirma solo conjuntos completos sin saltar páginas.

## 4. Mutaciones, errores y composición

- [ ] 4.1 [M] Inventariar rutas de reemplazo PDF, editor y borrado y conectar invalidación a sus puntos comunes. Área/archivos: servicios de reemplazo y eliminación reales identificados en inventario. Origen: D-07, RQ-07. Verificación: matriz ruta/hook/prueba/límite demuestra cobertura concreta, sin afirmar cobertura universal.
- [ ] 4.2 [M] Impedir lecturas vigentes de texto obsoleto en rutas cubiertas sin hook fiable. Área/archivos: `DocumentProcessingOcrTextReadService` y guardia de versión compartida si es necesaria. Origen: D-07, RQ-07. Verificación: reemplazo/borrado fuera del flujo inicial devuelve indisponibilidad en vez de texto de la versión anterior.
- [ ] 4.3 [M] Propagar diagnóstico seguro disponible desde persistencia a la respuesta existente. Área/archivos: `AlmacenarDocumentoUseCase`, `StorageErrorResponseFactory`, catálogo y sanitización existentes. Origen: D-01, D-05, RQ-08. Verificación: código público y message mantienen significado; causa conocida/desconocida y fallo sin excepción se distinguen sin inventar información.
- [ ] 4.4 [M] Integrar reconciliación en el ciclo hosted existente con scope por iteración y configuración deshabilitada por defecto. Área/archivos: `DocuArchi.Api/Infrastructure/HostedServices/OcrWorkerHostedService.cs`, `Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs`. Origen: D-04, D-08, RQ-03, RQ-09. Verificación: DI valida lifetimes, worker detenido no bloquea cargas y reinicio recupera pendientes sin activar OCR productivo.

## 5. Pruebas ejecutadas

- [ ] 5.1 [S] Ejecutar inventario E2E y decidir qué escenario existente extender. Área/archivos: `Tools/e2e-agent/`, documentación `07-Pruebas.md`. Origen: D-08, RQ-10. Verificación: evidencia de inventory distingue escenario vivo/declarativo, fixture y vacíos.
- [ ] 5.2 [M] Ejecutar fallos antes/después de commit con DB real aislada. Área/archivos: `tests/TramiteDiasVencimiento.Tests`, pruebas MySQL StorageProcessing existentes. Origen: D-02, D-08, RQ-01, RQ-09. Verificación: rollback/admisión, persistencia tras caída e identidades entre bases/gabinetes se observan en DB.
- [ ] 5.3 [M] Ejecutar fallos de copia múltiple y recuperación con filesystem real. Área/archivos: pruebas de StorageFileWriter, fase física y reconciliador. Origen: D-03, D-04, D-06, RQ-02, RQ-03, RQ-06. Verificación: pausa a mitad de copia y tras confirmación nunca procesa parciales ni duplica versión.
- [ ] 5.4 [M] Ejecutar carreras de confirmación, cancelación y mutaciones con persistencia real. Área/archivos: pruebas de integración StorageProcessing y mutaciones. Origen: D-05, D-07, RQ-04, RQ-07. Verificación: transición ganadora y lectura vigente permanecen coherentes ante reintentos.
- [ ] 5.5 [M] Ejecutar regresión HTTP Production y consumidor existente. Área/archivos: tests HTTP almacenamiento, `StorageErrorResponseFactory`, prueba consumidor React localizada. Origen: D-01, D-05, D-08, RQ-08. Verificación: respuesta serializada, logs/requestId, causas, compensación, sanitización antes de truncar y códigos/status compatibles acreditan ERR-01..08.
- [ ] 5.6 [M] Ejecutar carga real con OCR deshabilitado, worker detenido y motor caído. Área/archivos: escenario de almacenamiento `Tools/e2e-agent/`. Origen: D-01, D-08, RQ-05, RQ-10. Verificación: guardado exitoso sin ejecución OCR síncrona ni obligación de disponibilidad del motor.
- [ ] 5.7 [M] Validar builds, DI y reconstrucción de los commits finales afectados. Área/archivos: solución, tests DI y manifiesto de validación SCRUM-451. Origen: D-08, RQ-09, RQ-10. Verificación: PASS ligado a SHA de esta implementación; no reutilizar caché de SCRUM-472 ni baseline como aceptación funcional.

## 6. Documentación y publicación

- [ ] 6.1 [M] Completar documentación ampliada, contratos, diagramas y operación/rollback propios. Área/archivos: `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-451-intencion-durable-confirmacion-fisica/`. Origen: D-01..D-08, RQ-01..RQ-10. Verificación: índice enlaza 01..09, cuatro diagramas, antecedente SCRUM-450 y evidencias sanitizadas con límites explícitos.
- [ ] 6.2 [M] Registrar revisión arquitectónica vigente y evidencia por ERR-01..08. Área/archivos: `architecture-review.json`, `Evidencias/`. Origen: D-08, RQ-08, RQ-10. Verificación: exactamente ocho entradas con explicación/código/prueba/resultado/comando ejecutado/SHA256 y commits finales inspeccionados; bloqueados no se declaran passed.
- [ ] 6.3 [S] Publicar PRs con gates aprobados y entregar resultados por repo. Área/archivos: `sync.md`, PR coordinador #748 y PRs satélite reales. Origen: D-08, RQ-10. Verificación: publish sin bypass y entrega separa implementado/verificado/bloqueado, sin activar OCR productivo. <!-- opsxj:post-publish -->

## Cobertura

| Decisión | Tareas principales | Requisitos |
|---|---|---|
| D-01 | 1.1, 1.3, 3.1, 4.3, 5.5, 5.6 | RQ-05, RQ-08, RQ-09, RQ-10 |
| D-02 | 1.2, 2.1, 2.2, 3.1, 3.2, 5.2 | RQ-01, RQ-02, RQ-05 |
| D-03 | 1.2, 2.2, 2.4, 3.3, 3.4, 5.3 | RQ-01, RQ-02, RQ-05 |
| D-04 | 2.3, 3.8, 4.4, 5.3 | RQ-03, RQ-09 |
| D-05 | 2.4, 2.5, 3.5, 3.6, 4.3, 5.4, 5.5 | RQ-02, RQ-04, RQ-07, RQ-08 |
| D-06 | 3.4, 3.7, 5.3 | RQ-02, RQ-05, RQ-06 |
| D-07 | 2.5, 4.1, 4.2, 5.4 | RQ-04, RQ-07 |
| D-08 | 1.1, 4.4, 5.1..5.7, 6.1..6.3 | RQ-01..RQ-10 |
