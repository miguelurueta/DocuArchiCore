# Manual técnico de integración con sistemas externos

## Servicio de recepción de cambios de estado de radicados

**DocuArchi API de Integraciones — Versión 1.0**

---

### Control del documento

| Atributo | Información |
|---|---|
| Nombre | Manual técnico de integración con sistemas externos |
| Servicio | Recepción de cambios de estado de radicados |
| Versión | 1.0 |
| Estado | Borrador para validación y certificación |
| Fecha | Septiembre de 2026 |
| Audiencia | Proveedores, aliados y equipos técnicos de sistemas externos |
| Formato de integración | API REST sobre HTTPS, mensajes JSON |
| Sistema receptor | DocuArchi |

### Historial de versiones

| Versión | Fecha | Descripción |
|---|---|---|
| 1.0 | Septiembre de 2026 | Versión inicial del servicio de recepción de cambios de estado. |

---

## Tabla de contenido

1. Objetivo
2. Alcance
3. Descripción general
4. Requisitos para la integración
5. Ambientes y URL de publicación
6. Seguridad y autenticación
7. Servicio `recibirCambioEstadoRadicado`
8. Respuestas del servicio
9. Códigos de resultado
10. Idempotencia y reintentos
11. Límites de consumo
12. Ejemplos de consumo
13. Pruebas de certificación
14. Recomendaciones de operación
15. Soporte de la integración
16. Glosario

---

## 1. Objetivo

Este documento describe el procedimiento técnico que debe seguir un sistema externo para reportar a DocuArchi el cambio de estado de un radicado.

Está dirigido a arquitectos, desarrolladores, responsables de infraestructura, seguridad y soporte del tercero encargado de implementar o mantener la integración.

Al finalizar la lectura, el integrador estará en capacidad de:

- Solicitar y utilizar un token de acceso.
- Construir correctamente la solicitud de cambio de estado.
- Interpretar las respuestas y códigos retornados.
- Ejecutar reintentos sin generar registros duplicados.
- Preparar la integración para el proceso de certificación.

## 2. Alcance

El servicio permite informar a DocuArchi los siguientes datos:

- Número de radicado.
- Código de barras.
- Nuevo estado.
- Fecha y hora del cambio de estado.
- Tipo de registro.
- Matrícula asociada.

El servicio recibe un cambio de estado por solicitud. La habilitación para cargas masivas, consulta documental u otras operaciones requiere acuerdos y permisos independientes.

## 3. Descripción general

DocuArchi proporciona una API REST para el intercambio de información con aplicaciones externas autorizadas. Los mensajes se transmiten en formato JSON mediante HTTPS.

El flujo general es el siguiente:

```text
Sistema externo                    DocuArchi
      │                                │
      │  1. Solicitud de token         │
      ├───────────────────────────────►│
      │  2. Token de acceso            │
      │◄───────────────────────────────┤
      │                                │
      │  3. Cambio de estado + token   │
      ├───────────────────────────────►│
      │  4. Evento aceptado / error    │
      │◄───────────────────────────────┤
      │                                │
      │  5. Consulta del resultado     │
      ├───────────────────────────────►│
      │  6. Estado del procesamiento   │
      │◄───────────────────────────────┤
```

La respuesta de aceptación confirma que DocuArchi recibió y almacenó el mensaje para procesamiento. El resultado final podrá verificarse mediante el identificador de evento retornado.

## 4. Requisitos para la integración

Antes de consumir el servicio, la organización solicitante debe completar el proceso de registro y habilitación con el administrador de DocuArchi.

### 4.1 Información requerida del tercero

- Razón social de la organización.
- Nombre y descripción de la aplicación consumidora.
- Responsable técnico y datos de contacto.
- Responsable de seguridad y datos de contacto.
- Ambientes que serán utilizados.
- Volumen promedio y máximo estimado de solicitudes.
- Direcciones IP públicas de salida, cuando se acuerde una lista autorizada.
- Certificado cliente, cuando se acuerde autenticación mutua TLS.

### 4.2 Información entregada al tercero

Una vez aprobada la solicitud, DocuArchi entregará por un canal seguro:

- URL del ambiente autorizado.
- Identificador de cliente (`client_id`).
- Credencial de cliente (`client_secret`) o mecanismo equivalente.
- Scopes o permisos habilitados.
- Datos de prueba para el ambiente de certificación.
- Contactos y procedimiento de soporte.

Las credenciales son exclusivas de la aplicación registrada. No deben compartirse entre organizaciones, aplicaciones o ambientes.

## 5. Ambientes y URL de publicación

Las URL definitivas serán informadas durante el proceso de habilitación.

| Ambiente | URL base |
|---|---|
| Certificación | `https://[host-certificacion]/api/integraciones/v1` |
| Producción | `https://[host-produccion]/api/integraciones/v1` |

Los corchetes representan valores que serán reemplazados en la versión aprobada para publicación.

No se deben utilizar credenciales de certificación en producción ni credenciales de producción en ambientes de prueba.

## 6. Seguridad y autenticación

### 6.1 Condiciones obligatorias

- Todas las solicitudes deben realizarse mediante HTTPS.
- La versión mínima admitida del protocolo es TLS 1.2.
- Cada operación requiere un token de acceso vigente.
- El token debe enviarse exclusivamente en la cabecera `Authorization`.
- No se deben enviar credenciales, tokens o información sensible en la URL.
- El tercero debe proteger sus credenciales en una bóveda de secretos o mecanismo equivalente.
- No se deben registrar tokens ni secretos en archivos de log.

DocuArchi podrá requerir un certificado de cliente para autenticación mutua TLS —mTLS— como control adicional. Cuando aplique, el certificado y su procedimiento de renovación serán entregados durante el alistamiento.

### 6.2 Solicitud de token

La autenticación de aplicaciones utiliza el flujo `client_credentials`. El token obtenido es de tipo Bearer y tiene una vigencia limitada.

```http
POST https://[host]/api/integraciones/v1/autenticacion/token
Content-Type: application/x-www-form-urlencoded
Accept: application/json
```

Parámetros enviados:

| Parámetro | Tipo | Obligatorio | Descripción |
|---|---|:---:|---|
| `grant_type` | Alfanumérico | Sí | Valor fijo: `client_credentials`. |
| `client_id` | Alfanumérico | Sí | Identificador asignado a la aplicación. |
| `client_secret` | Alfanumérico | Sí | Credencial secreta asignada a la aplicación. |
| `scope` | Alfanumérico | Sí | Permisos solicitados, separados por espacio. |

Scope requerido para reportar cambios:

```text
radicados.estado.write
```

Ejemplo:

```bash
curl --request POST "https://[host]/api/integraciones/v1/autenticacion/token" \
  --header "Content-Type: application/x-www-form-urlencoded" \
  --data-urlencode "grant_type=client_credentials" \
  --data-urlencode "client_id=[CLIENT_ID]" \
  --data-urlencode "client_secret=[CLIENT_SECRET]" \
  --data-urlencode "scope=radicados.estado.write"
```

Respuesta satisfactoria:

```json
{
  "access_token": "[TOKEN_JWT]",
  "token_type": "Bearer",
  "expires_in": 300,
  "scope": "radicados.estado.write"
}
```

`expires_in` indica la vigencia del token en segundos. La aplicación debe solicitar uno nuevo antes de su vencimiento; no debe asumir una duración fija.

### 6.3 Uso del token

```http
Authorization: Bearer [TOKEN_JWT]
```

El token no debe enviarse dentro del JSON de negocio. Un token vencido, alterado, emitido para otra audiencia o sin el permiso requerido será rechazado.

## 7. Servicio `recibirCambioEstadoRadicado`

### 7.1 Descripción

Recibe la información de un cambio de estado de un radicado gestionado por un sistema externo.

### 7.2 Método y recurso

```http
POST /api/integraciones/v1/radicados/cambios-estado
```

### 7.3 Cabeceras de la solicitud

| Cabecera | Obligatoria | Descripción |
|---|:---:|---|
| `Authorization` | Sí | Token en formato `Bearer [TOKEN_JWT]`. |
| `Content-Type` | Sí | Debe ser `application/json`. |
| `Accept` | Recomendado | Debe ser `application/json`. |
| `Idempotency-Key` | Sí | UUID único para el evento lógico. |
| `X-Correlation-ID` | Recomendado | UUID generado por el tercero para trazabilidad extremo a extremo. |

Ejemplo:

```http
POST https://[host]/api/integraciones/v1/radicados/cambios-estado HTTP/1.1
Authorization: Bearer [TOKEN_JWT]
Content-Type: application/json
Accept: application/json
Idempotency-Key: 4fd8f786-d04e-4858-9328-8a2825af04b0
X-Correlation-ID: 7cf4d710-8b8a-49cf-a71c-65328115f1f4
```

### 7.4 JSON enviado

```json
{
  "RADICADO": "202600001234",
  "CODIGOBARRAS": "7701234567890",
  "ESTADO": "APROBADO",
  "FECHACAMBIOESTADO": "2026-09-14T15:42:18-05:00",
  "REGISTRO": "MERCANTI",
  "MATRICULA": "0001234567"
}
```

### 7.5 Definición de campos

| Campo | Tipo y tamaño máximo | Obligatorio | Descripción |
|---|---|:---:|---|
| `RADICADO` | Alfanumérico, 50 | Sí | Número único del radicado en el sistema origen. Debe enviarse como texto. |
| `CODIGOBARRAS` | Alfanumérico, 100 | Sí | Código de barras asociado al radicado. Debe enviarse como texto. |
| `ESTADO` | Alfanumérico, 30 | Sí | Código del nuevo estado según el catálogo acordado con DocuArchi. |
| `FECHACAMBIOESTADO` | Fecha y hora ISO 8601 | Sí | Fecha y hora efectiva del cambio, incluyendo zona horaria. |
| `REGISTRO` | Alfanumérico, 10 | Sí | Tipo de registro. Valores admitidos: `ESAL`, `MERCANTI`, `PROPONENTE`. |
| `MATRICULA` | Alfanumérico, 50 | Sí | Número de matrícula o expediente asociado. Debe enviarse como texto. |

### 7.6 Consideraciones de formato

- Los nombres de las propiedades deben enviarse exactamente como aparecen en el contrato.
- Todos los identificadores se envían como cadenas de texto para conservar ceros a la izquierda.
- No se deben incluir espacios antes o después de los valores.
- `ESTADO` y `REGISTRO` se envían en mayúsculas.
- El cuerpo debe contener únicamente las propiedades documentadas.
- La codificación debe ser UTF-8.
- Los valores `null`, vacíos o compuestos solo por espacios no son válidos para campos obligatorios.

### 7.7 Formato de fecha

`FECHACAMBIOESTADO` debe usar ISO 8601 e incluir el desplazamiento horario.

Ejemplos válidos:

```text
2026-09-14T15:42:18-05:00
2026-09-14T20:42:18Z
```

Ejemplos no válidos:

```text
20260914
14/09/2026 15:42
2026-09-14T15:42:18
```

La última expresión no es válida porque no declara zona horaria.

### 7.8 Catálogo del campo `REGISTRO`

| Código | Descripción |
|---|---|
| `ESAL` | Entidades sin ánimo de lucro. |
| `MERCANTI` | Registro mercantil. |
| `PROPONENTE` | Registro Único de Proponentes. |

Los códigos son sensibles al contrato. No se deben enviar abreviaturas o descripciones diferentes.

### 7.9 Catálogo del campo `ESTADO`

El catálogo definitivo de estados será entregado como anexo durante la habilitación del servicio. El sistema externo solo podrá enviar códigos incluidos en dicho catálogo.

El envío de un código válido no garantiza que cualquier transición sea admitida. DocuArchi verificará que el paso desde el estado vigente al nuevo estado esté permitido.

## 8. Respuestas del servicio

### 8.1 Evento aceptado

Código HTTP: `202 Accepted`

```json
{
  "success": true,
  "message": "Evento recibido para procesamiento.",
  "data": {
    "eventoId": "0e868639-3d3f-4ea8-b8d5-daa556462565",
    "estadoRecepcion": "ACEPTADO",
    "radicado": "202600001234",
    "recibidoEnUtc": "2026-09-14T20:42:19Z"
  },
  "errors": [],
  "meta": {
    "status": "accepted",
    "requestId": "7cf4d710-8b8a-49cf-a71c-65328115f1f4"
  }
}
```

El código `202` confirma que el evento fue recibido y almacenado. El procesamiento funcional puede continuar de manera asíncrona.

El tercero debe conservar `eventoId`, `Idempotency-Key` y `requestId` para seguimiento y soporte.

### 8.2 Consulta del procesamiento

Cuando el servicio de consulta esté habilitado:

```http
GET /api/integraciones/v1/radicados/cambios-estado/{eventoId}
Authorization: Bearer [TOKEN_JWT]
Accept: application/json
```

Scope requerido:

```text
radicados.estado.read
```

Estados posibles:

| Estado | Descripción |
|---|---|
| `ACEPTADO` | Evento recibido y pendiente de procesamiento. |
| `PROCESANDO` | Evento en ejecución. |
| `APLICADO` | Cambio aplicado correctamente. |
| `RECHAZADO` | El evento incumple una regla de negocio y no será reintentado. |
| `ERROR_REINTENTABLE` | Se presentó una condición temporal y DocuArchi realizará otro intento. |
| `ERROR_DEFINITIVO` | El evento no pudo aplicarse después de los intentos establecidos. |

Ejemplo de evento aplicado:

```json
{
  "success": true,
  "message": "Consulta realizada correctamente.",
  "data": {
    "eventoId": "0e868639-3d3f-4ea8-b8d5-daa556462565",
    "estadoProcesamiento": "APLICADO",
    "radicado": "202600001234",
    "recibidoEnUtc": "2026-09-14T20:42:19Z",
    "procesadoEnUtc": "2026-09-14T20:42:21Z"
  },
  "errors": [],
  "meta": {
    "status": "success",
    "requestId": "84070962-e55e-47cb-b374-174765286142"
  }
}
```

### 8.3 Respuesta con error

```json
{
  "success": false,
  "message": "La solicitud contiene información inválida.",
  "data": null,
  "errors": [
    {
      "type": "Validation",
      "code": "INTEGRATION_REQUEST_INVALID",
      "field": "FECHACAMBIOESTADO",
      "message": "La fecha debe utilizar formato ISO 8601 e incluir zona horaria.",
      "userMessage": "La fecha debe utilizar formato ISO 8601 e incluir zona horaria."
    }
  ],
  "meta": {
    "status": "invalid_request",
    "requestId": "7cf4d710-8b8a-49cf-a71c-65328115f1f4"
  }
}
```

## 9. Códigos de resultado

| HTTP | Código de integración | Descripción | Acción recomendada |
|---:|---|---|---|
| 202 | — | Evento aceptado para procesamiento. | Conservar los identificadores y consultar el resultado. |
| 400 | `INTEGRATION_REQUEST_INVALID` | Solicitud mal formada o campos inválidos. | Corregir la solicitud. No reintentar sin cambios. |
| 401 | `INTEGRATION_UNAUTHENTICATED` | Token ausente, vencido o inválido. | Obtener un token nuevo y reintentar. |
| 403 | `INTEGRATION_FORBIDDEN` | La aplicación no tiene permiso para la operación. | Verificar scopes y habilitación con soporte. |
| 404 | `RADICADO_NOT_FOUND` | El radicado no fue localizado en el alcance autorizado. | Verificar los identificadores enviados. |
| 409 | `IDEMPOTENCY_KEY_CONFLICT` | La llave ya fue utilizada con información diferente. | Generar una llave nueva solo si se trata de otro evento. |
| 409 | `STATE_TRANSITION_INVALID` | La transición de estado no está permitida. | Revisar el estado actual y el catálogo. |
| 422 | `BUSINESS_VALIDATION_FAILED` | Los datos no son consistentes entre sí. | Corregir radicado, código de barras, registro o matrícula. |
| 429 | `INTEGRATION_RATE_LIMITED` | Se excedió el límite de consumo. | Esperar el tiempo indicado y reintentar. |
| 500 | `INTEGRATION_INTERNAL_ERROR` | Error interno no esperado. | Reintentar con la misma llave; escalar si persiste. |
| 503 | `INTEGRATION_TEMPORARILY_UNAVAILABLE` | Servicio temporalmente no disponible. | Reintentar con la misma llave y backoff. |

Cuando se retorne la cabecera `Retry-After`, el consumidor deberá respetar el tiempo indicado antes de ejecutar un nuevo intento.

## 10. Idempotencia y reintentos

### 10.1 Llave de idempotencia

Cada evento debe incluir una cabecera `Idempotency-Key` con un UUID generado por el sistema externo.

```text
Idempotency-Key: 4fd8f786-d04e-4858-9328-8a2825af04b0
```

Reglas:

- Un evento lógico conserva la misma llave en todos sus reintentos.
- Un evento nuevo debe utilizar una llave nueva.
- Reenviar el mismo cuerpo con la misma llave no genera un segundo cambio.
- Utilizar la misma llave con un cuerpo diferente produce `409 Conflict`.

Si el tercero presenta un timeout y no recibe respuesta, debe reintentar exactamente la misma solicitud con la misma llave.

### 10.2 Política recomendada

Se recomienda backoff exponencial con variación aleatoria:

```text
Intento 1: 2 segundos
Intento 2: 5 segundos
Intento 3: 15 segundos
Intento 4: 30 segundos
Intento 5: 60 segundos
```

Se permiten reintentos automáticos ante timeout, `401` después de renovar el token, `429`, `500` y `503`.

No se deben reintentar automáticamente respuestas `400`, `403`, `404`, `409` o `422` sin corregir su causa.

## 11. Límites de consumo

Los límites finales serán informados al habilitar la aplicación. Como referencia inicial:

| Control | Valor inicial |
|---|---:|
| Solicitudes | 60 por minuto por aplicación |
| Tamaño máximo del JSON | 16 KB |
| Eventos por solicitud | 1 |
| Tiempo máximo recomendado del cliente | 15 segundos |

La aplicación debe establecer tiempos de conexión y lectura, controlar el número de conexiones concurrentes y evitar ciclos de reintentos sin límite.

## 12. Ejemplos de consumo

### 12.1 cURL

```bash
curl --request POST "https://[host]/api/integraciones/v1/radicados/cambios-estado" \
  --header "Authorization: Bearer [TOKEN_JWT]" \
  --header "Content-Type: application/json" \
  --header "Accept: application/json" \
  --header "Idempotency-Key: 4fd8f786-d04e-4858-9328-8a2825af04b0" \
  --header "X-Correlation-ID: 7cf4d710-8b8a-49cf-a71c-65328115f1f4" \
  --data '{
    "RADICADO": "202600001234",
    "CODIGOBARRAS": "7701234567890",
    "ESTADO": "APROBADO",
    "FECHACAMBIOESTADO": "2026-09-14T15:42:18-05:00",
    "REGISTRO": "MERCANTI",
    "MATRICULA": "0001234567"
  }'
```

### 12.2 C# con `HttpClient`

```csharp
using System.Net.Http.Headers;
using System.Net.Http.Json;

using var request = new HttpRequestMessage(
    HttpMethod.Post,
    "https://[host]/api/integraciones/v1/radicados/cambios-estado");

request.Headers.Authorization =
    new AuthenticationHeaderValue("Bearer", accessToken);
request.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
request.Headers.Add("X-Correlation-ID", Guid.NewGuid().ToString());

request.Content = JsonContent.Create(new
{
    RADICADO = "202600001234",
    CODIGOBARRAS = "7701234567890",
    ESTADO = "APROBADO",
    FECHACAMBIOESTADO = "2026-09-14T15:42:18-05:00",
    REGISTRO = "MERCANTI",
    MATRICULA = "0001234567"
});

using var response = await httpClient.SendAsync(request);
var responseBody = await response.Content.ReadAsStringAsync();
```

La aplicación debe revisar tanto el código HTTP como el campo `success`. No debe considerar exitosa una operación basándose únicamente en que se recibió contenido JSON.

## 13. Pruebas de certificación

Antes de habilitar producción, el tercero deberá ejecutar satisfactoriamente al menos estos casos:

| Caso | Resultado esperado |
|---|---|
| Token válido y evento correcto | `202 Accepted`. |
| Token ausente | `401 Unauthorized`. |
| Token vencido | `401 Unauthorized`. |
| Token sin scope de escritura | `403 Forbidden`. |
| Campo obligatorio ausente | `400 Bad Request`. |
| Fecha sin zona horaria | `400 Bad Request`. |
| `REGISTRO` fuera del catálogo | `400 Bad Request`. |
| Radicado inexistente | `404 Not Found`. |
| Datos que no corresponden entre sí | `422 Unprocessable Content`. |
| Transición de estado no permitida | `409 Conflict`. |
| Reenvío idéntico con la misma llave | Sin efecto duplicado. |
| Misma llave con datos diferentes | `409 Conflict`. |
| Exceso del límite acordado | `429 Too Many Requests`. |
| Timeout y reintento con la misma llave | Un único evento registrado. |

DocuArchi y el tercero deben conservar evidencias de la certificación: fecha, ambiente, identificadores de correlación y resultado de cada caso. Las evidencias no deben contener secretos ni tokens completos.

## 14. Recomendaciones de operación

- Mantener sincronizados los relojes de los servidores mediante NTP.
- Renovar el token antes de vencer, evitando solicitar uno por cada evento.
- Almacenar credenciales mediante un administrador seguro de secretos.
- Rotar credenciales cuando DocuArchi lo solicite o ante sospecha de exposición.
- Conservar `eventoId`, `Idempotency-Key` y `requestId` durante el periodo acordado.
- Implementar métricas de solicitudes, errores, latencia y reintentos.
- Configurar alertas ante incrementos sostenidos de respuestas `401`, `403`, `429` o `5xx`.
- No registrar el contenido de `Authorization`, `client_secret` ni información sensible completa.
- No modificar automáticamente un evento rechazado sin verificar la causa funcional.

## 15. Soporte de la integración

Para reportar un incidente se debe suministrar:

- Ambiente afectado.
- Fecha y hora con zona horaria.
- Nombre de la aplicación o `client_id`; nunca el `client_secret`.
- Recurso y método HTTP utilizado.
- Código HTTP y código de integración recibido.
- `requestId`, `eventoId`, `Idempotency-Key` y `X-Correlation-ID`, cuando estén disponibles.
- Descripción del comportamiento esperado y observado.

Nunca se deben remitir tokens o credenciales mediante correo electrónico, herramientas de soporte o capturas de pantalla.

| Canal | Información |
|---|---|
| Mesa de servicio | `[POR DEFINIR]` |
| Correo técnico | `[POR DEFINIR]` |
| Horario de atención | `[POR DEFINIR]` |
| Escalamiento crítico | `[POR DEFINIR]` |

## 16. Glosario

| Término | Definición |
|---|---|
| API | Interfaz que permite la comunicación controlada entre aplicaciones. |
| Bearer token | Credencial temporal enviada en la cabecera `Authorization`. |
| `client_id` | Identificador público de la aplicación registrada. |
| `client_secret` | Credencial confidencial utilizada para autenticar la aplicación. |
| Idempotencia | Propiedad que permite repetir una solicitud sin producir efectos duplicados. |
| JWT | Formato firmado utilizado para representar el token de acceso. |
| mTLS | Autenticación mutua mediante certificados durante el establecimiento TLS. |
| Scope | Permiso concedido a una aplicación para ejecutar una operación. |
| TLS | Protocolo que protege la confidencialidad e integridad de la comunicación. |
| UUID | Identificador universal utilizado para idempotencia, eventos y correlación. |

---

## Información pendiente antes de publicación

Los siguientes elementos deben reemplazarse o anexarse antes de entregar la versión definitiva al tercero:

1. URL reales de certificación y producción.
2. Catálogo completo de `ESTADO` y transiciones permitidas.
3. Confirmación formal del código contractual `MERCANTI`.
4. Datos de la mesa de servicio y esquema de escalamiento.
5. Límites de consumo y niveles de servicio definitivos.
6. Confirmación de obligatoriedad de mTLS para el tercero.
7. Archivo OpenAPI de la versión publicada.

**Fin del documento**
