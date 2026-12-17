# Observabilidad y errores — SCRUM-509

Se reutiliza StorageProcessingHttpBoundaryAttribute. Resuelve correlación antes del action y registra Stage, Operation, ErrorCode, MetaStatus, DurationMs y UsuarioId cuando está resuelto. La respuesta contiene meta.RequestId y X-Correlation-ID. Una falla secundaria de logging no sustituye el resultado HTTP.

El catálogo/factory existente conserva causa principal y diagnóstico seguro disponible. Una causa desconocida no se inventa; en el 403 de capacidad no hay una causa de proveedor que publicar. Stage/Operation se conocen en la frontera; TechnicalCode/TechnicalDetail pueden ser null. La sanitización precede al truncado y no publica excepción cruda, SQL, credenciales, rutas ni contenido documental.

Las pruebas Production actuales incluyen errores conocidos/desconocidos, resultados fallidos sin excepción, falla secundaria, sanitización y correlación. [Resultados por caso](Evidencias/Regresion/resultado.json) e [intercambios de denegación](Evidencias/Regresion/intercambios-http.json). Estas observaciones no acreditan aún E2E ni la aprobación final ERR-01..08. No se añaden nuevas tareas CI.
