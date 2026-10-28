# Refinamiento SCRUM-451

Estado: diseño y mapa de tareas aplicados por el usuario; implementación en curso en ramas SCRUM-451. El resultado PASS de reconstrucción inicial corresponde al baseline, no a aceptación funcional de esta fase. Evidencia actual y brechas en la carpeta propia de documentación de SCRUM-451.

## Fuentes y límites

- Fuente del ticket conservada en el Problem Statement original de design.md; prompt canónico: `Docs/Architecture/ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/02-almacenamiento-intencion-durable.md`, junto a README y contrato común.
- Reutilizar SCRUM-450: `StorageProcessingStore`, repositorios de política/intención/manifiesto, identidad, versionado y matriz de estados. Sus tablas ya están descritas en la documentación propia de SCRUM-450; no inventar otra cola.
- Código inspeccionado: `StorageTransactionCoordinator`, `DocumentStorageOrchestrator`, `StoragePlanBuilder`, `StoragePhysicalPhaseExecutor`, `StorageFileWriter`, `AlmacenarDocumentoUseCase`, `StorageErrorResponseFactory`, repositorios de integración y DI DocumentProcessing/Storage, worker OCR y contratos de QueryOptions.
- Referencias adicionales localizadas: `DocumentProcessingServices.cs`, `DocumentProcessingOcrTextReadService.cs`, configuración OCR, rutas de reemplazo PDF y pruebas de almacenamiento/StorageProcessing del coordinador. Las referencias localizadas requieren completar lectura focal antes de sus cambios; localizar no equivale a validar.
- Consumidor localizado: `D:/imagenesda/React/DocuArchiCore.react/src/modules/almacenamientoDocumental/services/almacenamientoDocumentalUpload.service.ts` y su prueba. Inspección de serialización/errores pendiente antes de cambiar el contrato.

## Hallazgos verificables

1. `StorageTransactionCoordinator.ExecuteAsync` abre conexión y transacción Serializable, inserta documento y relaciones y realiza commit. No admite una intención actualmente.
2. `StorageProcessingStore.Transaction` abre otra conexión/transacción ReadCommitted. `StorageProcessingIntentRepository.RegisterAsync` la usa siempre. Conectarlo tal cual no proporciona atomicidad documental.
3. `StoragePlanBuilder` calcula todos los orígenes y el naming. `StorageFileWriter` copia secuencialmente con temporal y rename; un fallo a mitad del conjunto no acredita completitud.
4. `StoragePhysicalPhaseExecutor` devuelve Completed aunque la actualización del XML de índice de expediente reporte POST_COMMIT_INCONSISTENCY. Ese fallo no prueba daño del contenido, pero debe clasificarse separadamente de fallos del documento/XML propio.
5. La compensación física no protege la excepción principal frente a un fallo de compensación. El catch físico del orchestrator tampoco protege la causa si falla compensación DB; su catch transaccional sí dispone de protección secundaria, aunque usa mensajes crudos internamente/logs.
6. El store ya conserva `QueryResult.Cause` mediante `StorageProcessingException`; la frontera HTTP no debe perder esa cadena ni publicar texto del proveedor.
7. QueryOptions ofrece AdvancedFilters, RawParameters y OrderByFields: la paginación debe resolverse mediante el motor existente, con parámetros, no con SQL interpolado ni ListAsync limitado a 100 seguido de filtrado en memoria.

## Decisiones propuestas

### D-01 — Alcance y compatibilidad

Solo fase 2. Reutilizar identidad ámbito/base + gabinete canónico + documento y política por gabinete sin restricción individual de admisión, conforme a SCRUM-450. Sin acoplar a Solicitud, sin motor/cola/worker OCR nuevo y sin procesamiento síncrono. Mantener `success/message/data/meta/errors`, códigos y HTTP status; diagnóstico aditivo conforme a ERR-01..08. No cambiar APIs ajenas.

### D-02 — Admisión atómica

Preparar decisión de política y conjunto esperado antes del commit; insertar la intención usando exactamente la conexión y transacción documental activas. Añadir una vía transaccional al repositorio existente; el repositorio no debe hacer commit/rollback/dispose de recursos del coordinador. Guardar decisión y metadatos de recuperación de forma durable, versionada, sin rutas absolutas ni datos documentales. Una política deshabilitada no crea job ni depende de un servicio externo. Ausencia de configuración mantiene el comportamiento previo deshabilitado; fallo de admisión requerida revierte la transacción.

### D-03 — Conjunto esperado y confirmación

Persistir antes del commit una descripción inequívoca de cada archivo esperado: ordinal, nombre relativo seguro, tamaño/hash y resolución de ubicación por metadatos del servidor. No confundir este plan con un manifiesto confirmado. Contrastar el esquema SCRUM-450 y decidir de forma documentada si necesita migración aditiva; no usar un JSON opaco sin contrato ni mezclar datos de recuperación con secretos de perfil. Tras copia/XML propio, verificar conjunto completo, hashes y tamaños; registrar manifiesto e impedir que la materialización compita con cancelación o cambio de revisión. Confirmar no ejecuta OCR. Un fallo post-guardado conserva éxito documental e intención pendiente recuperable.

### D-04 — Recuperación acotada

Reconciliador con páginas estables ordenadas por id y cursor parametrizado por ámbito; incluye identidad de gabinete/documento en toda operación. No descargar todas las intenciones ni usar OFFSET sobre filas que desaparecen al procesar. Revalida existencia del registro documental, archivos, conjunto esperado y revisión antes de confirmar. Ausente/parcial/alterado no pasa a ready. Integrar ejecución periódica con el hosted service existente mediante scope por iteración y configuración explícita; no activar OCR productivo ni crear otro extractor. Worker detenido no impide guardar; reanudación retoma pendientes.

### D-05 — Compensación y concurrencia

Cancelar/bloquear intención antes de destruir el contenido cubierto; operación atómica por identidad + estado + revisión, con el mismo orden de bloqueo que confirmación/despacho. Preservar excepción principal y capturar causa secundaria separada. Una caída antes de la cancelación debe poder detectarse al reconciliar existencia documental y conjunto físico. No habilitar despachos que ignoren esa exclusión; pruebas de carrera obligatorias.

### D-06 — POST_COMMIT_INCONSISTENCY

Clasificar inconsistencias: copia incompleta, hash distinto, falta de XML propio o registro documental impiden confirmar. Fallo aislado del índice XML del expediente no invalida bytes completos; debe conservar su señal de reconciliación y nunca suponer completitud a partir de Completed. Pruebas deben demostrar ambas ramas.

### D-07 — Mutaciones y lectura vigente

Inventariar reemplazo PDF, editor, almacenamiento de reemplazo y borrado. Reutilizar sus puntos comunes reales para invalidar/versionar sin migración general. Si alguna ruta cubierta carece de hook fiable, la lectura del texto de documentos admitidos exige revalidar manifiesto vigente y devolver indisponibilidad cuando no puede comprobarse. No afirmar cobertura universal ni eliminar extracciones históricas. Las APIs de consulta nuevas siguen fuera de fase 2.

### D-08 — Evidencia y despliegue

Pruebas de fallos antes/después de commit, copia múltiple, confirmación y compensación con DB/archivos reales aislados; HTTP serializado y correlación en Production; DI/lifetimes; consumidor existente. Inventario E2E primero. Credenciales solo desde configuración local existente y sin imprimirlas; ausencia de infraestructura se declara bloqueada, nunca passed. Sin DDL sobre la base de aplicación ni activación productiva automática. Documentación independiente y hashes finales; baseline build/Swagger no sustituye estas pruebas.

## Estado de aprobación

`tasks.md` contiene las 30 tareas atómicas aplicadas y su avance verificado. `tasks-proposed.md` conserva el mapa presentado originalmente. No hay aprobación arquitectónica final ni autorización de activación productiva; la revisión de errores debe distinguir las pruebas ejecutadas de la aceptación integrada pendiente.
