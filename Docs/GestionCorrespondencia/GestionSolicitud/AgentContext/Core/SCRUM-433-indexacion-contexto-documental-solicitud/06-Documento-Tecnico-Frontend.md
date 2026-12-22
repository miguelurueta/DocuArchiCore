Implementación vigente: [perfiles Office/OCR y resultados reales](26-Resultado-Perfiles-Office-Y-Regresion.md).604 pruebas aprobadas/0fallos/59guardas omitidas,LEG112 y E2E Office/OCR reales aprobadas. Pendientes del SCRUM: multiarchivo mixto, invalidaciones de negocio E2E, revisión visual integral y CI/reconstrucción inmutable. Los documentos previos conservan resultados históricos de sus snapshots.

# Información para frontend

No hay nueva ruta, botón ni llamada HTTP de preparación en SCRUM-433. El frontend mantiene el endpoint y DTOs de SCRUM-431 y no debe inferir que repetir la lectura inicia OCR. La preparación pertenece al proceso interno de fondo.

Las referencias del request conservan su significado: RA usa radicado y tipo opcional; WF online sigue usando radicado/ruta/tarea y modo autorizado; GESTION_RESPUESTA puede resolverse por radicado o idRespuestaRadicado. Este último es opcional para los demás orígenes. La comodidad de tarea sola se implementa exclusivamente en el contrato interno del indexador; no se relajan validaciones públicas ni se agrega idSolicitud al body.

La respuesta pública conserva agentContext/contextStatus y sourceCoverage del contrato previo. En esta fase sigue sin leer el índice preparado ni entregar texto. Un estado ready/processing/paused/excluded guardado en tablas internas no se convierte automáticamente en un campo nuevo frontend. La integración de lectura se prueba en fases posteriores.

Conservar manejo HTTP previo: 400 referencias/límites, 401 autenticación, 403 acceso, 404 contexto no resuelto, 409 ambigüedad/inconsistencia y 500 fallo operativo. No mapear los códigos internos del worker a un HTTP inventado. Correlacionar con meta.RequestId/X-Request-Id según contrato previo, conservar message y mostrar UserMessage de errors sin exponer causas privadas.

No consumir alias, scope interno, claves SQL, fila de persistencia ni el transporte Inventario/Causa. Ambos transportes internos quedan fuera de JSON mediante JsonIgnore. Las regresiones Production prueban que esos detalles no se filtran y que permanecen las salidas existentes.

Documentación previa y contrato completo: ../SCRUM-431-base-contratos-contexto-documental/06-Documento-Tecnico-Frontend.md y 05-Contratos-Api.md. Cualquier integración posterior debe reutilizar este endpoint y verificar compatibilidad, autorización vigente y resultados comunes antes de entregar texto.


## Complemento tarea 9.13

La corrección 9.13 conserva pageNumber físico en las referencias existentes. Mostrarlo solo cuando sea conocido; null significa procedencia desconocida. Varios fragmentos pueden corresponder a la misma página; no convertir chunk_index+1 ni el parámetro HTTP page en página del original. No hay endpoint ni cambio frontend nuevo en esta corrección.


## Aclaración de campos de respuesta — tarea9.14

Al iniciar desde Workflow, enviar resolutionSource=WORKFLOW, radicado, idRutaWorkflow e idTareaWorkflow del contexto Workflow real; idRespuestaRadicado es opcional. No copiar ruta/tarea/gabinete/imagen de ra_respuesta_radicado. Al iniciar desde RA, usar su contexto acreditado. Enviar solo el ID de respuesta no garantiza que exista un contexto RA resoluble o autorizado.

## Selección de perfil y lectura Office

La clave de perfil debe corresponder al procesador del documento. DOC utiliza Office; PDF/imágenes conservan OCR. El backend rechaza una clave incompatible; el frontend presenta Code/UserMessage/RequestId del sobre vigente. No enviar alias, rutas privadas, configuración ejecutable ni ProcessorType. Mantener expectedRevision al guardar política y tratar409 como conflicto de revisión. La indexación continúa siendo interna; no hay botón/endpoint nuevo en433. Para8019 el lector común recuperó2717caracteres/1fragmento y pageNumber=null: no inferir página1. La aceptación mixta Office/OCR sigue pendiente. Ver26 para contratos reales y rutas de evidencia.
