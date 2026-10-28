# Consumo frontend

SCRUM-452 no cambia React. Se inspeccion? D:/imagenesda/React/DocuArchiCore.react/src buscando document-processing, docproc y DocumentProcessing; no se encontr? consumidor directo del endpoint de jobs. La b?squeda OCR tiene coincidencias de autoCrop y no prueba consumo OCR. Tambi?n se inspeccion? DocuArchiCore.Web sin consumidor directo. Consumidores backend reales: coordinadores y DocumentProcessingOcrTextReadService; runners hist?ricos de Tools/e2e-agent consumen creaci?n/estados de jobs. La regresi?n conserva el camino s?ncrono previo y la prueba HTTP verifica el contrato serializado.

Un guardado documental exitoso no implica OCR terminado. Los estados comunes internos son pendiente, procesando, listo, parcial, fallido, no soportado y obsoleto. No se cambian por inferencia los estados p?blicos del GET. Un job fallido encontrado sigue devolviendo HTTP 200/message OK con su estado fallido en data.

No se afirma regresi?n React ejecutada ni diagn?stico en consola del navegador. El diagn?stico seguro del GET est? en la respuesta Network de Production, con requestId y metadatos aditivos. Nunca se abren rutas f?sicas desde el cliente.

| Request/acci?n | Respuesta y comportamiento |
|---|---|
| Guardar documento | ?xito documental; extracci?n as?ncrona independiente. |
| Consultar job | Conserva success/message/data/errors/meta, HTTP status y c?digo funcional. |
| Consultar resultado com?n interno | Referencias versionadas con archivo/secuencia y PageNumber nullable. |

Manejo de errores: conservar mensaje funcional y requestId; no convertir fallos OCR posteriores en fallos retrospectivos del guardado. Valores que frontend debe conservar: job p?blico, estado, Code/UserMessage y correlaci?n cuando consume esa frontera.

Objetivo: conservar la consulta compatible de jobs. Seguridad: autorizaci?n y alias se mantienen resueltos por servidor; ning?n path ni alias del cliente concede acceso.

## Tabla De Flujo

Response y Estados UI: la tabla anterior describe contrato backend, sin a?adir pantallas ni inferir una UI implementada. Checklist de revisi?n: b?squeda del consumidor realizada, ausencia de consumo directo documentada, contrato HTTP Production comprobado y estado as?ncrono separado del guardado. No se ejecut? suite React porque no hay cambio de ese repositorio.
