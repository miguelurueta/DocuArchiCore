# Contrato API de preparación v1

`GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/preparacion?idTareaWf={positivo}`

JWT requerido y permiso existente `ra.gestion.respuesta`. Claims del servidor: usuarioid (según resolución existente), emp y defaulalias. No se recibe body ni Idempotency-Key. IDs son referencias cuya pertenencia se comprueba. Cache-Control no-store; respuesta incluye X-Request-Id y meta.RequestId correlacionados.

| HTTP | Comportamiento |
|---|---|
| 200 | Consulta correcta; message OK, datos y bloqueos funcionales. El DTO admite meta.Status blocked/success, pero ComponerPreparacionAsync siempre agrega un bloqueo de aprobación: el resultado actual es blocked. |
| 400 | IDs/claims requeridos inválidos; también model binding de tarea no numérica usa AppResponses. |
| 401 | Autenticación requerida, comportamiento estándar del host. |
| 403 | Permiso/empresa/área/propiedad no autorizados o respuesta no accesible, sin divulgar existencia/datos. |
| 409 | Respuesta autorizada con relación de tarea/ruta/radicado inconsistente. |
| 500 | Lectura fallida, sin transformar error en datos vacíos; PREPARACION_READ_FAILED. |

La ruta real lleva restricción `{idRespuestaRadicado:long}`: un segmento no numérico puede terminar en 404 antes del controlador. No se garantiza envelope de preparación para ese 404 ni para el 401 del host. `Get` recibe `CancellationToken`, pero la firma del motor de lectura no lo admite; no se garantiza aborto del SQL. No hay DTO de entrada: los dos IDs son parámetros primitivos. El [inventario](07-Inventario-Tecnico.md) documenta atributos y firmas exactas.

`data` del DTO de éxito contiene:

| Campo | Tipo / condición |
|---|---|
| contexto | idRespuestaRadicado/idTareaWf long, radicado string, destinatario string nullable, fechaVence DateTime |
| correoPrincipal | valor string nullable, estado VALIDO/AUSENTE/INVALIDO/CONFIGURACION_INSUFICIENTE, soloLectura true |
| aprobacion | estado PENDIENTE/EVIDENCIA_NO_VERIFICADA, requerida bool nullable, solicitudes con id/estado/versionDocumentoVerificada |
| firmantes | lista id long/nombre/cargo; no IDs fabricados |
| firmanteSeleccionadoId | long nullable; solo último firmante aún autorizado |
| razonSeleccionFirmante | razón funcional de selección o solicitud de elección |
| tiposRespuesta | lista de id/descripcion activos |
| politica | envioElectronico/firmaDigitalPdf/centroEnvio: valorInicial/aplicable/obligatoria/editable/razon; correoCertificado nullable; canalElectronicoOperativo false |
| referenciaPreparacion | string v1:SHA256 del estado consultado; no reemplaza revalidación |
| bloqueos | lista code/userMessage funcionales |
| puedeConfirmar | false en toda esta entrega |

No incluye documentos/HTML, listado o cantidad de adjuntos, operationId, corrección local del principal ni certificados. La nulabilidad de requerida no significa false: indica evidencia insuficiente y se acompaña de bloqueo.

Ejemplo sintético de fallo, sin datos reales:

```json
{"success":false,"message":"PREPARACION_READ_FAILED","data":null,"meta":{"Status":"error","RequestId":"ejemplo-472","Metadata":{"Stage":"preparacion","Operation":"Correo","TechnicalDetail":"No fue posible completar la lectura de Correo."}},"errors":[{"Type":"Technical","Code":"PREPARACION_READ_FAILED","Message":"No fue posible preparar el formulario. Intente nuevamente.","UserMessage":"No fue posible preparar el formulario. Intente nuevamente."}]}
```

TechnicalCode se incluye cuando el clasificador dispone de causa conocida (p.ej. DEPENDENCY_TIMEOUT); se omite para desconocida. No se inventan causas ni se exponen SQL, paths, secretos, stack o contenido documental. El filtro OpenAPI describe este endpoint y su seguridad Bearer en los documentos que lo incluyan; los esquemas proceden de DTO/ProducesResponseType y se verifican en prueba Swagger.
