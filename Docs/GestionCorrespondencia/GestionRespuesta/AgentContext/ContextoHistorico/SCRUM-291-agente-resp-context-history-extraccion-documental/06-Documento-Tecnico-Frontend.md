# Documento Tecnico Frontend

## Impacto

No hay cambio frontend en SCRUM-291.

## Motivo

El ticket entrega un servicio backend interno para extraccion documental controlada. No se crea endpoint publico, no se modifica contrato de consulta visible para usuario y no se expone contenido documental extraido directamente.

## Implicaciones Futuras

Una UI administrativa futura podria consumir una API operativa separada para:

- iniciar lote de extraccion;
- consultar conteos por estado;
- consultar errores por documento;
- reintentar con `force=true` y `Reason`;
- visualizar solo resumen/estado, nunca path fisico ni bytes.

## Reglas Para UI Futura

- Mostrar `stableSourceId`, `idDocumento`, `gabinete`, `extension`, estado y `errorCode`.
- No mostrar texto completo extraido.
- No mostrar path fisico.
- No permitir `force=true` sin justificacion.
- Incluir estado `pending_ocr` como pendiente de capacidad OCR futura.

