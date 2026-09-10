# Riesgos y compatibilidad

## Riesgos

| Riesgo | Control |
|---|---|
| Gabinete sin columna ENLASE | Validación explícita de metadata y error funcional sanitizado. |
| Cliente manipula gabinete/campo | Revalidación servidor a partir del radicado. |
| Confundir índice con relación | Constante y predicado canónicos en Models. |
| Duplicados de metadata | Deduplicación antes de validar/resolver. |
| Despliegue parcial | Secuencia compatible: Models → Repository → Services → Core. |

## Compatibilidad

Rutas, DTO y códigos HTTP continúan vigentes. `NUMERORADICA` y `RECIBOCAJA` siguen siendo índices funcionales válidos donde la configuración los defina, pero dejan de ser campos de relación documental. SCRUM-392 permanece como evidencia histórica y este expediente prevalece solo sobre esa regla.

## Rollback

Rollback por ensamblado en orden inverso Core → Services → Repository → Models. No existe rollback de datos porque no hay migración ni DDL. Revertir parcialmente Services sin sus dependencias compatibles no está soportado.
