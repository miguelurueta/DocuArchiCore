# Observabilidad SCRUM-434

La lectura preparada registra requestId, usuarioId cuando está resuelto, stage, operation, errorCode, metaStatus y durationMs. El resultado exitoso registra documentos, fragmentos y tokens estimados. El detalle por documento usa sourceId y hashes de versión/extracción; no copia radicado, gabinete, contenido ni valores upstream a logs.

Los requestId internos inválidos se sustituyen por invalid-request-id en el log de rechazo. Los códigos registrados se restringen a un patrón de código controlado. Las excepciones desconocidas se conservan en InnerException y se envuelven con un código seguro; el logger no recibe la excepción ni ex.ToString(). Un TechnicalCode seguro disponible en un AppResponses fallido sin excepción se conserva como causa interna, sin copiar TechnicalDetail.

La correlación HTTP previa se obtiene de TraceIdentifier del host y se refleja en meta.RequestId/X-Request-Id. La correlación interna del driver aparece en entrada-adaptador.json y agentContext.requestId. El nuevo adaptador no tiene aún frontera HTTP propia: no se afirma diagnóstico preparado en Network hasta SCRUM-435.

Las pruebas verifican causa, logs sin secretos/rutas y conservación de códigos, junto con la regresión HTTP de Production. Las evidencias publicables ocultan texto documental y JWT; las salidas completas quedan en carpetas .tmp propias y no se publican. Los intentos fallidos previos se conservan con su estado real.
