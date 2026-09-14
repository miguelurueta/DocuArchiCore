# Especificación técnica de integración

## API de recepción de cambios de estado de radicados

| Atributo | Valor |
|---|---|
| Sistema receptor | DocuArchi |
| Tipo de integración | Sistema a sistema (B2B / machine-to-machine) |
| Versión del contrato | 1.0 |
| Estado del documento | Propuesta para aprobación |
| Clasificación | Uso interno y terceros autorizados |
| Tecnología objetivo | ASP.NET Core 10 / REST / JSON / HTTPS |
| Propietario técnico | Arquitectura DocuArchi |

## 1. Propósito

Definir el contrato, la arquitectura y los controles obligatorios para que un sistema tercero notifique a DocuArchi cambios de estado asociados a un radicado.

La solución debe garantizar autenticidad del consumidor, confidencialidad, integridad, idempotencia, trazabilidad, aislamiento por empresa/base de datos y capacidad de auditoría. El tercero no podrá elegir libremente el alias de conexión, el usuario interno ni el alcance funcional.

## 2. Alcance

La versión 1 contempla:

- Recepción de un evento individual por solicitud.
- Validación sintáctica y semántica del mensaje.
- Autenticación de aplicaciones mediante token JWT de corta duración.
- Asociación controlada del cliente con una empresa y un alias de base de datos.
- Registro durable e idempotente del evento.
- Actualización del estado mediante un servicio de aplicación.
- Respuesta homogénea basada en `AppResponses<T>`.
- Consulta posterior del resultado de procesamiento.
- Auditoría técnica y funcional sin almacenar secretos en logs.

No se incluyen en esta versión cargas masivas, archivos, actualización manual de catálogos ni exposición directa de información documental.

## 3. Información recibida

| Campo de negocio | Propiedad JSON | Tipo | Obligatorio | Regla inicial |
|---|---|---:|:---:|---|
| RADICADO | `radicado` | string | Sí | 1 a 50 caracteres. Se trata como texto para preservar ceros y separadores. |
| CODIGOBARRAS | `codigoBarras` | string | Sí | 1 a 100 caracteres. Debe corresponder al radicado según las reglas del dominio. |
| ESTADO | `estado` | string | Sí | Código normalizado contra catálogo acordado; no se aceptan textos libres. |
| FECHACAMBIOESTADO | `fechaCambioEstado` | string date-time | Sí | ISO 8601 con zona horaria. Se normaliza a UTC. No puede exceder la tolerancia futura configurada. |
| REGISTRO | `registro` | string enum | Sí | `ESAL`, `MERCANTIL` o `PROPONENTE`. |
| MATRICULA | `matricula` | string | Condicional | Requerida cuando el tipo de registro o la regla de negocio aplicable así lo determine. Máximo inicial: 50 caracteres. |

Los tamaños definitivos y el catálogo de estados deberán validarse con el propietario funcional antes de congelar el contrato.

## 4. Diseño del recurso REST

### 4.1 Recepción del evento

```http
POST /api/integraciones/v1/radicados/cambios-estado
Authorization: Bearer {access_token}
Content-Type: application/json
Accept: application/json
Idempotency-Key: 4fd8f786-d04e-4858-9328-8a2825af04b0
X-Correlation-ID: 7cf4d7108b8a49cfa71c65328115f1f4
```

`Idempotency-Key` es obligatorio, debe ser un UUID y debe ser único por evento lógico. `X-Correlation-ID` es recomendado; cuando no se envíe, DocuArchi generará uno.

#### Cuerpo de solicitud

```json
{
  "radicado": "RAD-2026-00001234",
  "codigoBarras": "7701234567890",
  "estado": "APROBADO",
  "fechaCambioEstado": "2026-09-14T15:42:18-05:00",
  "registro": "MERCANTIL",
  "matricula": "0001234567"
}
```

No se admitirán propiedades desconocidas. Esta regla evita errores silenciosos y permite detectar tempranamente incompatibilidades del consumidor.

### 4.2 Respuesta de aceptación

La API registra primero el evento en una bandeja durable de integración. Solo después de confirmar esa persistencia responde `202 Accepted`.

```json
{
  "success": true,
  "message": "Evento recibido para procesamiento.",
  "data": {
    "eventoId": "0e868639-3d3f-4ea8-b8d5-daa556462565",
    "estadoRecepcion": "ACEPTADO",
    "radicado": "RAD-2026-00001234",
    "recibidoEnUtc": "2026-09-14T20:42:19Z"
  },
  "errors": [],
  "meta": {
    "status": "accepted",
    "requestId": "7cf4d7108b8a49cfa71c65328115f1f4"
  }
}
```

La recepción exitosa no implica que el cambio funcional haya sido aplicado; implica que DocuArchi asumió responsabilidad durable sobre el evento.

### 4.3 Consulta del resultado

```http
GET /api/integraciones/v1/radicados/cambios-estado/{eventoId}
Authorization: Bearer {access_token}
```

Estados posibles:

- `ACEPTADO`: persistido y pendiente.
- `PROCESANDO`: ejecución en curso.
- `APLICADO`: cambio aplicado correctamente.
- `RECHAZADO`: incumplimiento de una regla funcional no reintentable.
- `ERROR_REINTENTABLE`: fallo temporal; DocuArchi realizará nuevos intentos.
- `ERROR_DEFINITIVO`: agotó la política de reintentos y requiere intervención.

El cliente solo podrá consultar eventos creados con su propio `client_id`.

## 5. Protocolo obligatorio de seguridad

### 5.1 Transporte

- HTTPS obligatorio con TLS 1.2 como mínimo; TLS 1.3 preferido.
- HTTP debe rechazarse, no redireccionarse para integraciones B2B.
- Certificados emitidos por una autoridad confiable, con cadena completa y renovación controlada.
- No se permiten tokens, credenciales ni datos de negocio en query strings.
- Se recomienda mTLS cuando la infraestructura del tercero lo soporte. mTLS complementa al JWT, no lo reemplaza.

### 5.2 Autenticación de aplicación

Se adopta OAuth 2.0 `client_credentials` con JWT Bearer como token de acceso. Es compatible con el middleware JWT existente de DocuArchi, pero requiere un emisor o broker de identidad para integraciones.

```http
POST /oauth2/token
Content-Type: application/x-www-form-urlencoded

grant_type=client_credentials&client_id={client_id}&client_secret={client_secret}&scope=radicados.estado.write radicados.estado.read
```

Condiciones obligatorias del token:

- Firma asimétrica `RS256` o `ES256`; el tercero nunca recibe la llave privada del emisor.
- Vigencia máxima recomendada de 5 minutos y nunca superior a 15 minutos.
- Validación de `iss`, `aud`, `exp`, `nbf`, `iat`, `jti`, `client_id` y `scope`.
- Audiencia exclusiva para la API de integraciones.
- Rotación de credenciales y llaves con periodo de convivencia controlado.
- Relojes sincronizados mediante NTP.
- Prohibido reutilizar credenciales de usuarios humanos o compartir la clave JWT simétrica actualmente utilizada por la aplicación.

El `client_id` se aprovisiona en DocuArchi con:

- Empresa autorizada.
- Alias de base de datos permitido.
- Scopes permitidos.
- Estado activo/inactivo.
- Opcionalmente, rangos IP y huellas de certificados mTLS.

El alias se resuelve en servidor desde este registro confiable. No se acepta `defaulalias` enviado por el tercero ni se confía en un alias arbitrario incluido en el payload.

### 5.3 Autorización

| Operación | Scope requerido |
|---|---|
| Crear evento | `radicados.estado.write` |
| Consultar evento | `radicados.estado.read` |

Además del scope, se valida que el cliente esté activo, pertenezca a la empresa configurada y tenga acceso al tipo de registro indicado.

### 5.4 Protección contra replay y duplicados

- `Idempotency-Key` obligatorio.
- Restricción única por `client_id + Idempotency-Key`.
- Registro y validación del claim `jti` durante la vida útil del token cuando la infraestructura lo permita.
- Repetir exactamente el mismo evento devuelve el resultado originalmente registrado.
- Reutilizar la misma llave con un cuerpo diferente devuelve `409 Conflict`.
- La huella del cuerpo debe calcularse sobre una representación canónica y almacenarse con SHA-256.

### 5.5 Protección operativa

- Límite inicial sugerido: 60 solicitudes por minuto por cliente, ajustable por contrato.
- Tamaño máximo del cuerpo: 16 KB.
- Tiempo máximo de solicitud: 15 segundos.
- Bloqueo temporal ante patrones anómalos de autenticación o volumen.
- Allowlist IP como defensa adicional, nunca como único mecanismo de autenticación.
- Secretos únicamente en una bóveda o variables seguras; quedan prohibidos en `appsettings`, código, documentación y logs.

## 6. Validaciones y reglas de negocio

La validación se ejecuta en este orden:

1. Transporte seguro.
2. Firma y claims del token.
3. Cliente, scopes, empresa y alias autorizados.
4. Cabeceras técnicas e idempotencia.
5. Esquema JSON y tipos.
6. Catálogo de `registro` y `estado`.
7. Existencia y correspondencia de radicado, código de barras y matrícula.
8. Validez de la transición desde el estado actual.
9. Control temporal del evento.
10. Persistencia durable y procesamiento.

Reglas recomendadas:

- Normalizar `registro` y `estado` a mayúsculas, sin alterar los identificadores.
- Rechazar fechas sin offset o zona horaria.
- No permitir una transición anterior al último cambio aplicado, salvo regla funcional explícita.
- Un evento idéntico ya aplicado debe considerarse idempotente, no un error.
- La transición de estado debe definirse en catálogo/configuración y no quedar codificada en el controlador.
- Radicado, código de barras y matrícula deben pertenecer a la misma entidad dentro del tenant resuelto.

## 7. Contrato de errores

Todas las respuestas de error conservan el formato `AppResponses<T>` y un código estable orientado a integración.

| HTTP | Código | Uso |
|---:|---|---|
| 400 | `INTEGRATION_REQUEST_INVALID` | JSON o campos inválidos. |
| 401 | `INTEGRATION_UNAUTHENTICATED` | Token ausente, inválido o vencido. |
| 403 | `INTEGRATION_FORBIDDEN` | Cliente sin scope o sin acceso al tenant/registro. |
| 404 | `RADICADO_NOT_FOUND` | No existe dentro del alcance autorizado. |
| 409 | `IDEMPOTENCY_KEY_CONFLICT` | Misma llave con contenido distinto. |
| 409 | `STATE_TRANSITION_INVALID` | Transición funcional no permitida. |
| 422 | `BUSINESS_VALIDATION_FAILED` | Datos válidos sintácticamente pero inconsistentes. |
| 429 | `INTEGRATION_RATE_LIMITED` | Límite de consumo excedido. |
| 500 | `INTEGRATION_INTERNAL_ERROR` | Error no controlado. |
| 503 | `INTEGRATION_TEMPORARILY_UNAVAILABLE` | Dependencia no disponible. |

Ejemplo:

```json
{
  "success": false,
  "message": "La transición de estado solicitada no está permitida.",
  "data": null,
  "errors": [
    {
      "type": "BusinessRule",
      "code": "STATE_TRANSITION_INVALID",
      "field": "estado",
      "message": "La transición de estado solicitada no está permitida.",
      "userMessage": "La transición de estado solicitada no está permitida."
    }
  ],
  "meta": {
    "status": "conflict",
    "requestId": "7cf4d7108b8a49cfa71c65328115f1f4"
  }
}
```

Nunca se devolverán excepciones, SQL, rutas físicas, cadenas de conexión, stack traces ni identificadores internos innecesarios.

## 8. Arquitectura propuesta

```text
Tercero
  │ HTTPS + OAuth2/JWT (+ mTLS)
  ▼
API Gateway / Reverse Proxy
  │ TLS, rate limit, tamaño, IP/mTLS
  ▼
IntegrationStatusChangesController
  │ contrato y autorización
  ▼
IntegrationStatusChangeApplicationService
  │ validación + idempotencia + tenant
  ▼
Integration Inbox Repository ─────► tabla durable de auditoría
  │
  ▼
Worker / Processor
  │ regla de transición
  ▼
Repositorio del dominio ──────────► base seleccionada por alias confiable
```

Distribución sugerida por proyecto:

| Proyecto | Responsabilidad |
|---|---|
| `DocuArchi.Api` | Controlador, filtros HTTP, configuración de autenticación y registro DI modular. |
| `MiApp.DTOs` | Request, response, estado del evento y errores públicos. |
| `MiApp.Services` | Caso de uso, política de cliente/tenant, validación funcional y procesamiento. |
| `MiApp.Repository` | Inbox, idempotencia, auditoría y actualización transaccional. |
| `MiApp.Models` | Entidades persistentes si son requeridas por la convención vigente. |
| `DocuArchiCore.Abstractions` | Contratos transversales de identidad/tenant solo si deben compartirse. |

El registro DI debe implementarse como `AddThirdPartyStatusIntegration(...)`, evitando ampliar el bloque legado de `Program.cs`.

## 9. Persistencia y consistencia

Se recomienda una tabla de inbox con, como mínimo:

- `EVENTO_ID` UUID.
- `CLIENT_ID`.
- `IDEMPOTENCY_KEY`.
- `PAYLOAD_HASH`.
- Datos normalizados del evento.
- `TENANT_ALIAS_ID` o referencia indirecta segura; nunca credenciales.
- Estado de procesamiento.
- Número de intentos y próxima ejecución.
- Fechas UTC de recepción, inicio, aplicación y cierre.
- Código de resultado y detalle técnico sanitizado.
- `CORRELATION_ID` y `TRACE_ID`.

Índices/restricciones mínimos:

- Único: `(CLIENT_ID, IDEMPOTENCY_KEY)`.
- Índice de procesamiento: `(ESTADO_PROCESAMIENTO, PROXIMO_INTENTO_UTC)`.
- Índice funcional: `(RADICADO, FECHA_CAMBIO_ESTADO_UTC)`.

La actualización funcional y el marcado `APLICADO` deben ocurrir en una misma transacción cuando compartan base de datos. Si se usan almacenes distintos, se aplicará inbox/outbox con consistencia eventual y reconciliación.

## 10. Reintentos

- El tercero reintenta ante timeout, `429`, `500` o `503` usando la misma `Idempotency-Key`.
- Backoff exponencial con jitter: 2 s, 5 s, 15 s, 30 s y 60 s.
- No debe reintentar automáticamente errores `400`, `401`, `403`, `404`, `409` o `422` sin corregir la causa.
- DocuArchi reintenta fallos internos transitorios del procesador.
- Al agotar intentos, el evento pasa a `ERROR_DEFINITIVO` y genera alerta operativa.

## 11. Observabilidad y auditoría

Cada operación debe registrar estructuradamente:

- `RequestId`, `CorrelationId` y `EventoId`.
- `ClientId` seudonimizado o identificador técnico no secreto.
- Empresa/tenant lógico, sin cadena de conexión.
- Radicado enmascarado cuando la política de datos lo requiera.
- Endpoint, resultado, código funcional, latencia e intento.
- Estado anterior y nuevo estado en auditoría funcional protegida.

Queda prohibido registrar:

- Token JWT o cabecera `Authorization`.
- Client secret.
- Cadenas de conexión.
- Payload completo en logs generales.
- Stack traces o SQL en respuestas al tercero.

Métricas mínimas:

- Solicitudes y errores por cliente/código HTTP.
- Latencias p50, p95 y p99.
- Eventos pendientes, aplicados, rechazados y en error.
- Antigüedad del evento pendiente más antiguo.
- Conflictos de idempotencia y fallos de autenticación.

## 12. Disponibilidad y niveles de servicio propuestos

| Indicador | Objetivo inicial |
|---|---:|
| Disponibilidad mensual | 99,5 % |
| Respuesta p95 de recepción | Menor a 1 segundo |
| Aplicación p95 del evento | Menor a 60 segundos |
| Retención de auditoría | Según política corporativa y normativa aplicable |
| RPO de la bandeja de integración | 0 para solicitudes confirmadas con `202` |
| RTO | Definido por infraestructura antes de producción |

Estos valores deben formalizarse en el acuerdo de servicio con el tercero.

## 13. Versionamiento y compatibilidad

- La versión mayor forma parte de la URL: `/v1/`.
- Agregar propiedades opcionales es compatible dentro de v1, aunque el receptor inicialmente rechaza propiedades desconocidas; cualquier adición requiere coordinación y actualización contractual.
- Cambiar semántica, obligatoriedad, tipo o eliminar campos exige `/v2/`.
- Las versiones en retiro deben anunciarse mediante documentación y encabezados de deprecación.
- El contrato OpenAPI aprobado será la fuente de verdad intercambiada con el tercero.

## 14. Ambientes y habilitación

Se requieren credenciales, audiencias y URLs diferentes para desarrollo, certificación y producción.

Proceso mínimo:

1. Intercambio de contactos técnicos y de seguridad.
2. Registro del cliente y asignación de scopes.
3. Entrega segura de credenciales iniciales o certificados.
4. Pruebas de conectividad y sincronización horaria.
5. Certificación de casos exitosos, errores, duplicados y reintentos.
6. Prueba de carga acordada.
7. Aprobación de seguridad.
8. Ventana controlada de salida a producción.
9. Monitoreo reforzado y acta de aceptación.

## 15. Casos mínimos de certificación

- Evento válido para cada tipo de registro.
- Token ausente, vencido, con audiencia incorrecta y sin scope.
- Cliente intentando operar sobre otra empresa.
- Radicado inexistente.
- Código de barras o matrícula que no corresponden al radicado.
- Estado fuera de catálogo y transición no permitida.
- Fecha inválida, sin zona, futura y anterior al último evento.
- Reenvío idéntico con la misma llave de idempotencia.
- Misma llave con payload diferente.
- Timeout seguido de reintento.
- Rate limit excedido.
- Dependencia temporalmente caída y recuperación.
- Verificación de que respuestas y logs no exponen secretos.

## 16. Criterios de aceptación técnica

- El tráfico sin TLS es rechazado.
- Solo tokens de aplicación válidos y con scopes permiten operar.
- El alias de base de datos se obtiene de configuración confiable del cliente.
- Ningún dato del request permite cambiar tenant o elevar privilegios.
- Todo `202` corresponde a un evento persistido durablemente.
- Dos solicitudes idénticas con la misma llave producen un único efecto.
- Los parámetros de consulta se encuentran parametrizados.
- Los códigos y formatos de error son estables y están documentados.
- Existe trazabilidad desde la solicitud hasta la actualización funcional.
- La suite incluye pruebas unitarias, integración con base real compatible y pruebas end-to-end autenticadas.
- Secretos y claves privadas no se encuentran en el repositorio.
- El contrato OpenAPI y el runbook operativo han sido aprobados antes de producción.

## 17. Decisiones pendientes de negocio

Antes de iniciar implementación deben quedar aprobadas:

1. Catálogo exacto de valores de `estado` y matriz de transiciones permitidas.
2. Ortografía contractual definitiva: `MERCANTIL` frente al valor recibido originalmente `MERCANTI`.
3. Regla de obligatoriedad y unicidad de `matricula` por tipo de registro.
4. Relación exacta entre radicado, código de barras, registro y matrícula.
5. Tratamiento de eventos fuera de orden.
6. Sistema dueño del estado y mecanismo de resolución de conflictos.
7. Volumen promedio, picos y límite contractual.
8. SLA, ventanas de mantenimiento y retención de auditoría.
9. Proveedor de identidad OAuth 2.0 y obligatoriedad de mTLS.
10. Catálogo de contactos, escalamiento y soporte.

## 18. Recomendación de arquitectura

Se aprueba conceptualmente una API REST versionada con recepción asíncrona durable, OAuth 2.0 `client_credentials`, JWT de corta duración, autorización por scopes, tenant resuelto en servidor e idempotencia obligatoria.

No se recomienda exponer el esquema de autenticación de usuarios humanos al tercero, compartir la llave JWT simétrica actual, aceptar alias de base de datos desde la solicitud ni actualizar directamente el dominio desde el controlador.

La implementación debe comenzar únicamente después de aprobar las decisiones del numeral 17 y producir el contrato OpenAPI definitivo.
