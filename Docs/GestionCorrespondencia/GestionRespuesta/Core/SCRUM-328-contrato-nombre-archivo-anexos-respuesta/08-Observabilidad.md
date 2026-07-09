# Observabilidad

## Logs

No se agregan logs nuevos.

## Justificacion

`NombreArchivo` es parte del contrato funcional, no una senal operacional. Registrar nombres de archivos en logs puede exponer metadatos innecesarios y aumentar ruido.

## Diagnostico

| Sintoma | Validacion |
|---|---|
| UI muestra documento sin nombre | Revisar `ra_anexos_respuesta.nombre_archivo` para el `idRespuestaRadicado`. |
| API retorna lista vacia | Revisar si existen filas en `ra_anexos_respuesta`. |
| Campo ausente en frontend | Revisar normalizador JSON o mapeo de cliente. |
| Campo presente pero vacio | Revisar calidad del dato legacy. |

## Evidencia automatizada

Las pruebas de controller y repository son la evidencia primaria de contrato.

