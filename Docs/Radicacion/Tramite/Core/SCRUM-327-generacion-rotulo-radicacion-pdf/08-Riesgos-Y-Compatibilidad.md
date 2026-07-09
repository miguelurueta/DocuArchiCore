# Riesgos y compatibilidad

## Compatibilidad legacy

La implementacion mantiene compatibilidad inicial con la fuente legacy:

- `plantilla_impresion_radicacion`
- `system_plantilla_radicado`
- tabla dinamica por plantilla
- campo especial `NOMBRE_EMPRESA`

## Riesgos residuales

| Riesgo | Mitigacion |
| --- | --- |
| Plantillas con mas de 64 campos activos. | Se retorna error funcional de plantilla demasiado grande. |
| Campos configurados que no existen en tabla dinamica. | Se retorna error funcional sanitizado. |
| Diferencias exactas de layout frente al rotulo legacy. | Se mantiene formato secuencial inicial; coordenadas quedan disponibles para fase posterior. |
| `launchSettings.json` contiene comentarios no validos para `dotnet run`. | No bloquea E2E; se documenta en logs. |

## Compatibilidad frontend

El contrato exitoso es binario PDF. Frontend debe usar `responseType: 'blob'` y no esperar `AppResponses` en HTTP 200.

