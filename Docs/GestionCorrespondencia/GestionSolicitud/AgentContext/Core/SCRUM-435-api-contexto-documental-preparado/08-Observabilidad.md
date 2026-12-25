# Observabilidad y diagnóstico

FronteraHttpSolicitudDocumental publica Cache-Control:no-store y X-Request-Id desde TraceIdentifier saneado; admite ASCII alfanumérico y -_:., longitud1..120; genera GUID si no es válido. El body no controla la identidad de logging.

El orquestador y el adaptador registran requestId,usuarioId,stage,operation,errorCode,metaStatus,durationMs y conteos. El log documental de Debug utiliza IDs opacos y referencias de versión/extracción hasheadas; no texto ni radicado. NormalizarCodigoRegistroPreparado usa lista cerrada, no acepta una cadena arbitraria por parecer código. CrearErrorSolicitud reutiliza DiagnosticoListadoDocumental y StorageErrorResponseFactory.Sanitize; no registra el objeto Exception, SQL, credenciales, rutas o contenido.

HTTP publica Stage/Operation/TechnicalCode/TechnicalDetail disponibles y seguros también en Production. Operación prepared-read: ConsultarContextoPreparadoSolicitud. Causas originales de metadata conservan su etapa. Resultado fallido sin excepción con código numérico distinto preserva RESULTADO_n, incluidos negativos; causa desconocida mantiene TechnicalCode null. Fallos secundarios disponibles se cuentan en SecondaryFailureCount sin sustituir causa principal.

Regresión Production verifica correlación del header/envelope/log, mensajes grandes con SQL/credenciales/rutas canario, códigos de apariencia sensible, cadena de causas y ausencia de excepciones crudas en logger. No se promete console del navegador ni observabilidad total de dependencias compartidas fuera del alcance.
