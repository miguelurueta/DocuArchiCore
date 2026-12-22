# Observabilidad del indexador

Incremento de tarea9.12: hallazgo433-LOG resuelto localmente. No cierra SCRUM433 ni activa el host.

## Código y comportamiento

Ruta: `../MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/Indexing/SolicitudDocumentalContextIndexingService.cs`, método `IndexarContextoSolicitudAsync`. No añade firmas, tablas, SQL ni cambios al JSON HTTP.

- Information después del commit: requestId, usuarioId, stage=commit, operation, errorCode, metaStatus, durationMs, contextId, contextVersion, idTareaWf, inventoryComplete y los once contadores encontrados/indexados/listos/pendientes/procesando/pausados/excluidos/parciales/fallidos/no soportados/obsoletos. Los valores provienen de la fila confirmada; no se recalculan para el log.
- Debug por documento tras validar la proyección: documento, sourceId, referencias opacas de versión/extracción y policyDecision. Decisiones controladas: preparation_requested, result_reused, excluded, paused u observed. Una observación no acredita commit; la validación o persistencia posterior aún puede rechazar el lote. Requiere habilitar Debug para esta categoría mediante la configuración existente; este cambio no modifica appsettings.
- Warning de fallo individual permitido: código de la lista controlada, documento y sourceId; continúa el lote. La excepción privada no se pasa al logger.
- Radicado, versión y extracción se correlacionan con digests; no se registran sus valores crudos. Ausencia de versión/extracción permanece null, sin inventar jobId. No se registra texto OCR, gabinete, alias, SQL, rutas ni credenciales.
- Repetir un evento ya confirmado conserva el retorno temprano existente: no vuelve a confirmar ni emite otro log de commit.

## Validación ejecutada

Compilación de Services: cero errores. Pruebas focales:33 aprobadas. Regresión:235 aprobadas,0 fallidas,1 omitida (guard del E2E live sin frame configurado). Incluye HTTP serializado Production, causa, sanitización, correlación, persistencia y OCR. Las nuevas pruebas inspeccionan los campos y mensajes reales recibidos por ILogger con dependencias de prueba; son pruebas unitarias, no otro E2E.

Evidencia: [resultado.json](Evidencias/Observabilidad-Indexador/resultado.json), [focal.trx](Evidencias/Observabilidad-Indexador/focal.trx), [regresion.trx](Evidencias/Observabilidad-Indexador/regresion.trx), snapshots de código y revisión LEG en esa carpeta.

El [E2E multipágina previo](19-Resultado-E2E-Multipagina-Hasta-Indice.md) conserva entradas/salidas/snapshots históricos. No se reejecutó en este incremento de logging ni se modificó la base.

## Continuación pendiente

La admisión durable/host necesita fijar el disparador inicial: comando interno explícito por radicado/tarea, con seguimiento posterior, o integración con eventos documentales. La consulta HTTP continúa de lectura. Siguen abiertas invalidaciones completas, Office y CI/reconstrucción/revisión final.
