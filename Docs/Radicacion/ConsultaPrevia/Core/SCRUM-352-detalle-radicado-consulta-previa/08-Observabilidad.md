# Observabilidad

RequestId:
- Se toma de `HttpContext.TraceIdentifier`.
- Se propaga en `data.requestId` y `meta.requestId`.

fase:
- controller.claims
- service.validation
- service.estructura
- repository.detalle
- service.mapping
- response

log:
- Se recomienda log estructurado por fase con `requestId`, `usuarioId`, `defaultDbAlias`, `idPlantilla`, `tipo`, `camposCount`, `destacadosCount`, `errorCode` y `metaStatus`.
- No registrar el radicado completo si contiene datos sensibles; usar hash o valor enmascarado.

Metadata de respuesta:
- `camposCount`
- `destacadosCount`

Sanitizacion:
- `ConsultaPreviaRadicadoErrorResponseFactory` elimina SQL, rutas, secretos y stack traces.

Restricciones:
- No registrar tokens.
- No registrar passwords.
- No registrar connection strings.
- No registrar contenido documental.
- No exponer SQL ni rutas fisicas en payload.
