# Funciones y dependencias

La tabla siguiente resume responsabilidades. Las firmas exactas, visibilidad, sobrecargas, funciones privadas/locales, propiedades y relaciones por archivo/repositorio están en [07-Inventario-Tecnico.md](07-Inventario-Tecnico.md), contrastadas con Roslyn. Los casos de uso y alternativas están en [02-Modelo-De-Requerimientos.md](02-Modelo-De-Requerimientos.md). El alcance excluido se declara en [review-scope.json](review-scope.json).

| Función / repo | Parámetros y retorno | Errores y efectos |
|---|---|---|
| Controller `Get` / API | respuesta en ruta, tarea en query, CancellationToken; AppResponses de preparación | 400/401/403/409/500; no-store y X-Request-Id. Sin SQL ni escrituras. |
| `IPreparacionRespuestaService.Preparar` / Services | respuesta/tarea, ActorPreparacion construido del servidor, requestId y cancelación | Autoriza antes de divulgar. Retorna datos/bloqueos funcionales o fallo seguro con causa disponible. |
| `IPoliticaPreparacionRespuesta.Resolver` / Services | proyección nullable de configuración; política y bloqueos | Pura, sin dependencias externas; valores desconocidos no habilitan opciones. |
| `Contexto`, `Identidad`, `Politica` / Repository | IDs/contexto y alias confiable; proyecciones o ausencia | QueryOptions parametrizados; discrepancia de empresa rechazada; errores tipados sin texto de proveedor. |
| `Solicitudes`, `UltimoFirmante`, `Documentos` / Repository | respuesta y alias; lecturas de solicitudes/selección/contexto editor | Sin escritura. Un conjunto truncado de solicitudes nunca demuestra ausencia de pendientes. HTML solo para huella interna. |
| Sobrecargas de correo/firmas/tipos / Repository | parámetros existentes y DatabaseOperationDiagnostics | Mantienen consumidores originales; preparación recibe ausencia/configuración/fallo distintos. |
| `PreparacionRespuestaErrorResponseFactory.Failure` / Services | código permitido, correlación, operación interna y causa opcional | Proyecta diagnóstico controlado; reutiliza clasificador tipado existente de proveedores; no copia texto crudo. |

No hay transacción de escritura, llamada externa de firma/correo, worker, reintento automático de negocio ni operación durable. Recuperación: usuario puede repetir GET; tras corrección autorizada del principal, recargar. 06 deberá repetir autorización/lecturas y rechazar referencia relevante cambiada.

`ComponerPreparacionAsync` es privado; no es endpoint. `LeerOperacionConocidaAsync<T>` envuelve errores de repositorios legacy conservando la operación; `EstadoSolicitud` traduce códigos sin acreditar vigencia documental, `EsCorreo` comprueba formato y coincidencia de dirección, y `Hash` calcula SHA-256. `PreparacionModelStateAttribute.OnActionExecuting` intercepta binding inválido antes del servicio. Los filtros `PreparacionRespuestaOperationFilter.Apply` y `PreparacionRespuestaSecurityFilter.Apply` enriquecen documentación OpenAPI; no ejecutan autorización de negocio.

El constructor inyecta interfaces; las clases concretas de los diagramas corresponden a registros reales de la extensión `AddGestionCorrespondenciaRespuesta`. El diagrama de clases verifica implementaciones y dependencias de constructor, sin presentar conceptos como clases. Las operaciones de commit declaradas en `DatabaseOperationDiagnostics` existen por reutilización del tipo; preparación no las llama.
