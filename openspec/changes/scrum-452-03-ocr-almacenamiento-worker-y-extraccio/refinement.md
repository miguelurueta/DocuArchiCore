# Refinamiento SCRUM-452

Fuente funcional: `Docs/Architecture/ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/03-worker-extraccion-compartida.md`, su README y `00-contrato-comun.md`. El texto Jira original se conserva íntegro en la carpeta propia, `Evidencias/design-inicial-jira.md`. El alcance es exclusivamente fase 3.

## Hallazgos de código

1. SCRUM-451 ya conecta confirmación y reconciliación al `OcrWorkerHostedService`, con scope de servicios por iteración. Extenderlo evita otro proceso OCR y conserva cancelación del host.
2. `StorageProcessingIntent` y su tabla tienen lease_owner, lease_until, revision, attempts, next_attempt_at y last_error_code. `TransitionAsync` exige jobs al pasar a dispatched: hace falta una reserva previa con fencing, sin fingir que ya existen jobs.
3. `PendingPageAsync` solo enumera waiting_physical_confirmation; no sirve como selector de ready, paused o leases vencidos. Añadir acceso paginado específico con filtros en DB.
4. `ra_docproc_job.operation_id` tiene índice ordinario, no unicidad. `CreateJobAsync` inserta el padre y luego encola OCR/Office. Deben cubrirse ambas ventanas: padre/encolado y job/vínculo.
5. `StoredDocumentDocumentProcessingResolver.ResolvePrimaryStoredFile` selecciona un archivo. La integración necesita resolver exactamente cada entrada del manifiesto y revalidar el conjunto completo; el comportamiento de consumidores actuales se conserva.
6. `StorageProcessingExtractionLinkRepository.LinkAsync` valida gabinete/documento/base y pertenencia de archivo/artefacto. Su clave incluye job y artifact: por sí sola no impide crear dos jobs para el mismo archivo.
7. `policy_snapshot` es el envelope de admisión v2 de SCRUM-451. No sobrescribirlo para guardar la política aplicada en cada despacho.
8. El GET real está en `../DocuArchi.Api/Controllers/DocumentProcessing/Core/DocumentProcessingController.cs`, ruta `api/document-processing/jobs/{jobId}`. Usa AppResponses y su catch registra la excepción. Inspeccionar y probar sanitización y causa antes de modificar esa frontera.
9. Las siete tablas de SCRUM-450 no incluyen operaciones/checkpoint de backfill. El backfill histórico de respuestas tiene un dominio específico y no debe introducir dependencia desde el núcleo de procesamiento.

## Decisiones de diseño

### D-01 — Alcance y composición

Extender DocumentProcessing en las rutas existentes de Models, Repository y Services, y DI/host/controller existente en API. Core conserva especificación, pruebas, SQL propuesto y evidencia. Sin controlador nuevo para fase 4 ni dependencia de Solicitud. Reutilizar `openspec/context/multi-repo-context.md` y `openspec/context/OPSXJ_BACKEND_RULES.md`; la DI modular exigida por el prompt específico prevalece sobre la indicación general antigua de registrar directamente en Program.cs.

### D-02 — Reserva y fencing

Claim transaccional por ámbito e intención, con propietario, vencimiento, revisión e incremento de intento al adquirir realmente. Admitir recuperación de ready reservado y dispatched con lease vencido. Heartbeat y escrituras finales condicionados a propietario/revisión; un dueño vencido no publica ni libera el trabajo del sucesor. Usar orden fijo de bloqueo y límite distribuido por base/perfil, no solo SemaphoreSlim local. No mantener una transacción abierta durante hashing/procesamiento. MySQL 5.1: sin SKIP LOCKED, CTE ni sintaxis moderna.

### D-03 — Política efectiva

Reevaluar habilitación, pausa, motor, perfil y límites antes de crear trabajo. Pausar pendientes sin borrarlos; trabajos ya en ejecución terminan. Conservar snapshot de admisión y registrar separadamente la política efectiva del intento. Cambiar perfil/versiones no reutiliza una identidad de extracción incompatible. Reactivar solo libera intenciones elegibles existentes; no inicia backfill.

### D-04 — Manifiesto y fuente por archivo

Reutilizar `StorageProcessingPhysicalManifest.VerifyAsync` y versiones de SCRUM-450/451. Preparar/verificar hashes en background y revalidar antes de publicar. Enumerar todos los archivos con su ordinal/nombre lógico/hash/tamaño, incluyendo nombres secundarios sin extensión documental: el routing necesita el formato real autorizado, no asumir que `.0000` es un formato OCR. Mantener identidad almacenada al resolver cada archivo. No sobrescribir originales ni confiar solo en timestamp/nombre.

### D-05 — Idempotencia de extremo a extremo

Clave canónica por identidad de extracción y archivo, persistida con unicidad y comparación de payload. Repetir adquisición, despacho o vínculo retorna el mismo trabajo. La reserva del padre y la creación/recuperación del hijo OCR/Office deben ser consultables e idempotentes; una clave solo en metadata o un SELECT seguido de INSERT no resuelve carreras. Extender el camino interno de `IDocumentProcessingService`, sin convertir operation_id en único para consumidores históricos ni cambiar su rama síncrona legítima. El camino de integración impone modo asíncrono y no admite override sync.

### D-06 — Resultados comunes

Referenciar jobs/artefactos/chunks reales; el texto autoritativo sigue en OCR/Office. Adaptar lectura Office al contrato común sin ejecutar otro extractor. Estado agregado distingue pendiente, procesando, listo, parcial, fallido, no soportado y obsoleto; mapear a estados internos existentes, no añadir estados públicos de jobs sin análisis de compatibilidad. Listo exige todos los archivos elegibles completos y artefactos presentes. Fragmento conserva archivo, secuencia y página nullable, sin inferir página desde chunkIndex ni resumen semántico desde OCR.

### D-07 — Fallos y reconciliación

Backoff acotado y clasificación explícita permanente/transitorio; cancelación del host no se registra como fallo permanente. Reconciliar enlaces, artefactos ausentes, jobs sin vínculo, documento borrado, versión sustituida y finalización tardía de un dueño obsoleto. No habilitar silenciosamente extracción antigua tras fallo de reextracción. Conservación histórica/retención de SCRUM-450; no purga automática.

### D-08 — Backfill

Ejecutor interno explícito por base/gabinete, autorización administrativa existente, batch acotado y checkpoint persistido. Recorrido por clave estable y continuación desde el checkpoint, sin OFFSET sobre conjunto mutable ni estado solo en memoria. Misma política, identidad/idempotencia y presupuesto que el despacho normal; omitir vigente. HTTP para iniciar/consultar/reanudar pertenece a fase 4. El checkpoint y la reserva idempotente requieren resolver estructura SQL antes de crear modelos nuevos.

### D-09 — HTTP y ERR-01..08

Tipo: API existente, scope previsto `existing_api_errors`. Conservar message, errors[].Code/UserMessage, HTTP status y consumidores. Mantener causa conocida/desconocida y resultados fallidos sin excepción; diagnóstico controlado/sanitizado disponible en Production con requestId. Revisar serializadores, catálogo/factory/Sanitizacion existentes y consumidor real. Probar sanitización antes de truncar y correlación con logs. No migración general ni exposición de errores OCR como fallo retrospectivo de guardado. Norma y obligaciones se incluyen en cada traspaso a repos hermanos.

### D-10 — Verificación y entrega

Pruebas unitarias, DB/archivos reales, contrato HTTP Production, DI y proveedores reales disponibles. Inventariar E2E antes de elegir runner. Dos workers, lease vencido, caída tras creación del padre/hijo, replay, varios archivos, cambio de hash, no soportado, timeout, motor deshabilitado y artefacto perdido son aceptación obligatoria. Ausencia de DB/proveedor es bloqueo de su prueba, nunca passed. Documentar commits/hashes y revisión pendiente por ERR. No activar OCR productivo ni ejecutar DDL en la base de aplicación.

### D-11 — Esquema aditivo MySQL 5.1 sin rutinas

El usuario exige prefijo `ra_` en toda tabla nueva y prohíbe procedimientos almacenados. La migración propia usa tres CREATE TABLE directos: `ra_docproc_storage_dispatch_attempt` (política efectiva e historial de claim), `ra_docproc_storage_dispatch` (unicidad por identidad/archivo y referencias padre/hijo) y `ra_docproc_storage_backfill` (operación/checkpoint durable). No modifica tablas SCRUM-450 ni índices históricos de operation_id. Fechas explícitas, InnoDB y seis FK restrictivas; sin rutinas, triggers, eventos, SQL dinámico ni funciones posteriores a MySQL 5.1. Definición y reglas transaccionales en `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-452-worker-extraccion-compartida/Sql/README.md`.

Padre DocumentProcessing, hijo OCR/Office y reserva se insertarán en una misma transacción/conexión mediante ampliación de repositorios existentes; configuración y hashing quedan fuera. La unicidad del DDL no sustituye esa implementación. Checkpoint se confirma junto al avance durable de página con revisión/propietario; política aplicada se conserva separada de admisión. Validación real de esquema: MySQL 5.1.37-community, 23 comprobaciones correctas en base aislada propia eliminada al terminar. No certifica worker, HTTP ni OCR/Office reales.

## Pendientes para implementación

- Estructura SQL definida conforme a las restricciones posteriores del usuario y verificada en base aislada; ya existe archivo de alta ejecutable y preflight/verificación de solo lectura. No se ha aplicado a la base de aplicación ni creado todavía los modelos/repositorios consumidores. La definición elimina el pendiente de estructura previa a modelos; no equivale a aprobación final de arquitectura o despliegue.
- Inspección focal pendiente de contratos de cola OCR/Office, formato real de archivos secundarios y consumidor GET de jobs. Los hallazgos anteriores no certifican esos puntos.
- Reconstrucción completa finalizada: exit 0/WARN, bootstrap restore exit 0, build PASS y API validation PASS; advertencias advisory de higiene/guard/doctor y cero errores. Evidencia propia `Evidencias/workspace-reconstruct.json`. Es baseline, no ejecución funcional de SCRUM-452.

## Trazabilidad

RQ-01..RQ-12 quedan definidos en specs/jira-scrum-452/spec.md. Las tareas se ejecutan tras sus dependencias; no marcar implementación, pruebas o revisión como completas con validación textual. Baseline y copias originales en `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-452-worker-extraccion-compartida/Evidencias/`.
