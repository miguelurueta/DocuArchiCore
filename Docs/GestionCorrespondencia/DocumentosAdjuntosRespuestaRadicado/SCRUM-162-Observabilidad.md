# SCRUM-162 Observabilidad

## objetivo de observabilidad
Permitir trazabilidad completa de la consulta de adjuntos por tarea y diagnóstico rápido de fallos funcionales/técnicos.

## logs agregados
- controller: inicio de solicitud con `idRespuestaRadicado` y alias
- repository: cantidad de filas y tiempo de ejecución

## niveles de logs
- Information: flujo normal
- Error: excepción capturada en capas de negocio/datos

## estructura de logs
Mensajes estructurados con placeholders (`{idRespuestaRadicado}`, `{Alias}`, `{Rows}`, `{Ms}`).

## campos capturados
- requestId / correlation id: vía contexto HTTP (disponible en pipeline)
- alias capturado: sí
- usuarioId capturado: no en este endpoint
- idSolicitudAprobacion capturado: no aplica
- idSolicitudAprobacion equivalente (`idRespuestaRadicado`): sí
- cantidad de registros: sí
- indicador de truncamiento: implícito por regla `Take(100)` (recomendado explicitar en mejora futura)
- nombre de archivo: no se registra en logs para evitar ruido y exposición innecesaria de metadatos de documentos; se valida en contrato y pruebas.

## puntos de trazabilidad
- controller: validación claim y parámetros
- service: validaciones, deduplicación, límite
- repository: SQL, tiempo y total de filas

## troubleshooting
- sin resultados: revisar existencia de `idRespuestaRadicado` y datos en `id_imagen_gabinete`
- nombre visible vacío: revisar `ra_anexos_respuesta.nombre_archivo` para el `idRespuestaRadicado` consultado
- usuario no autorizado: validar token y claim `defaulalias`
- duplicados detectados: esperado; se deduplica en service
- error del engine: revisar conexión alias/db y excepción repository
- truncamiento: si hay más de 100, paginar en endpoint futuro

## ejemplos de logs
- `SolicitaDocumentosAdjuntosRespuestaRadicado: idRespuestaRadicado=1250 alias=WF`
- `SolicitaDocumentosAdjuntosRespuestaRadicado: idRespuestaRadicado=1250 alias=WF rows=48 ms=22`

## recomendaciones operativas
- agregar métrica explícita de truncamiento (`isTruncated`, `originalCount`)
- centralizar `correlation-id` en middleware y propagarlo a todos los logs de GestiónCorrespondencia
