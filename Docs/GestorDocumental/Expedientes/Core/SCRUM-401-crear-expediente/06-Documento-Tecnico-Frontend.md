# Integración frontend — Crear expediente

> Procedencia SCRUM-424 — Fuente: `SCRUM-401-crear-expediente/06-Documento-Tecnico-Frontend.md`; prompt `PROMPT-08`; API crear expediente; actualización 2026-10-16.

## Contrato vigente desde SCRUM-424

`POST /api/gestion-expedientes` revalida toda la jerarquía; los listados previos no autorizan por sí solos. El creador se toma del JWT y se persiste en `ID_USUARIO_GESTION`. El responsable es texto libre opcional mediante `nombreResponsable` e `identificacionResponsable`; `idResponsable` no existe. Respuestas funcionales: `201` válido, `400` request, `403` alcance, `404` referencia no visible y `422` relación incompatible. Antes de enviar, limpiar descendientes cuando cambie organigrama, área, instrumento o serie.

## Objetivo

Consumir el modelo de creación y enviar el contrato mínimo al POST, conservando dependencias de catálogo y manejando ambos contratos de error reales.

## Seguridad

Enviar Bearer. Nunca enviar alias DB, empresa, usuario, scope, consecutivo ni códigos; el backend los resuelve o genera.

## Tabla De Flujo

| Paso | Operación frontend | Resultado esperado |
|---|---|---|
| 1 | GET `create-model` | defaults y catálogos |
| 2 | cargar dependencias por instrumento/área/serie | IDs compatibles |
| 3 | validar requeridos/tipos/longitud | formulario válido |
| 4 | POST `/api/gestion-expedientes` | `201` o error normalizable |
| 5 | conservar respuesta | confirmación/navegación |

## Estados UI

`idle`, `loading-model`, `editing`, `submitting`, `created`, `validation-error`, `forbidden`, `not-found`, `unprocessable` y `technical-error`. Bloquear doble envío durante `submitting`.

## Valores Que Frontend Debe Conservar

`idExpediente`, `codigoUnico`, `codigoCorto`, `consecutivo`, `aliasExpediente`, `fechaRetencionGestion` y `fechaRetencionCentral`. No recalcularlos localmente.

## Checklist

- [ ] Bearer configurado; sin autoridad duplicada en body.
- [ ] IDs numéricos; opcionales vacíos como `null`.
- [ ] Nombre/alias máximo 120.
- [ ] Manejo de `ValidationProblemDetails` y `AppResponses`.
- [ ] Sin reintento automático del POST.
- [ ] Respuesta `201` conservada.

## Formas de error comprobadas

El frontend debe manejar dos estructuras HTTP 400 existentes:

1. `ValidationProblemDetails` de ASP.NET para obligatoriedad, tipo, rango o longitud. Leer `errors`; sus claves pueden ser nombres CLR como `NombreExpediente` o rutas JSON como `$.idTipoExpediente`.
2. `AppResponses` para reglas de dominio. Leer `message`, `meta.RequestId` y `errors[].Code`, `UserMessage` y `Field`.

Los `404` y `422` producidos por el caso de uso usan `AppResponses`. Esta distinción fue validada mediante 56 casos E2E reales; no se debe asumir que todo error contiene `success`.

## Responsabilidad del frontend

El frontend obtiene opciones desde el create-model/catálogos de SCRUM-400 y envía únicamente selecciones e información capturada. Nunca construye ni conserva autoridad de backend: no envía alias DB, empresa, usuario, scope, nombres de tabla/columna, código ni consecutivo.

## Flujo recomendado

1. Consumir `GET /api/gestion-expedientes/create-model`.
2. Usar `capabilities.puedeCrear`; si es falso, ocultar o bloquear la acción.
3. Cargar series/subseries mediante los endpoints del instrumento seleccionado.
4. Conservar IDs, no nombres, como valores del formulario.
5. Enviar `POST /api/gestion-expedientes` una sola vez; deshabilitar doble submit mientras está pendiente.
6. En `201`, usar `data.idExpediente`, `codigoUnico` y `codigoCorto` devueltos. No recalcularlos.

## Tipos TypeScript sugeridos

```ts
export interface CrearExpedienteRequest {
  nombreExpediente: string;
  aliasExpediente?: string | null;
  idTipoExpediente: number;
  idTipoUnidadDocumental: number;
  idInstrumento: number;
  idCiclo: number;
  idFondo?: number | null;
  idOrganigrama: number;
  idArea: number;
  idSerie: number;
  idSubSerie?: number | null;
  fechaExtremaInicial: string;
  fechaExtremaFinal?: string | null;
  numeroFolios?: number | null;
  nombreResponsable?: string | null;
  identificacionResponsable?: string | null;
  idUnidadConservacion?: number | null;
}

export interface CrearExpedienteResponse {
  idExpediente: number;
  codigoUnico: string;
  codigoCorto: string;
  consecutivo: number;
  aliasExpediente?: string | null;
  fechaRetencionGestion?: string | null;
  fechaRetencionCentral?: string | null;
}
```

## Manejo de errores

Mostrar `errors[0].userMessage` y conservar `meta.requestId` para soporte. No mostrar `message` como texto final: es un código estable. Para 403 bloquear creación; para 422 mantener el formulario y marcar la combinación archivística; para 500 permitir reintento consciente, nunca automático si pudiera duplicar una operación cuyo resultado sea incierto.

## Regresiones a evitar

- No insertar `codigoUnico` o `consecutivo` al request aunque existan en modelos legacy.
- No habilitar áreas fuera de `areasIniciales`/catálogo autorizado.
- Al cambiar instrumento, limpiar serie y subserie; al cambiar serie, limpiar subserie.
- La fecha de retención es sólo de salida; no es editable.

## Contrato HTTP exacto de creación

| Elemento | Valor implementado |
|---|---|
| Método | `POST` |
| Ruta | `/api/gestion-expedientes` |
| Autenticación | `Authorization: Bearer {token}` obligatoria por `[Authorize]` |
| Content-Type | `application/json` |
| Entrada | `CrearExpedienteRequestDto` |
| Salida exitosa | `AppResponses<CrearExpedienteResponseDto>` |
| Método backend | `GestionExpedientesCreateModelController.Create(CrearExpedienteRequestDto, CancellationToken)` |
| Caso de uso | `ICrearExpedienteUseCase.ExecuteAsync(CrearExpedienteRequestDto, string ipAddress, string requestId, CancellationToken)` |

El Controller obtiene `ipAddress` de la conexión y `requestId` de `HttpContext.TraceIdentifier`. La identidad, empresa, login, alias de base de datos y alcance se resuelven desde el contexto autenticado dentro del caso de uso.

## Detalle del request

| Propiedad JSON | Tipo | Obligatoria | Nulos | Validación implementada | Origen UI |
|---|---|---:|---:|---|---|
| `nombreExpediente` | `string` | Sí | No | `[Required]`; longitud entre 1 y 120; whitespace se rechaza | digitación |
| `aliasExpediente` | `string` | No | Sí | máximo 120; whitespace se normaliza a `null` | digitación opcional |
| `idTipoExpediente` | `number` entero | Sí | No | rango `1..Int32.MaxValue`; referencia activa | catálogo tipo expediente |
| `idTipoUnidadDocumental` | `number` entero | Sí | No | rango positivo; referencia existente | catálogo unidad documental |
| `idInstrumento` | `number` entero | Sí | No | rango positivo; instrumento activo y autorizado | instrumento archivístico |
| `idCiclo` | `number` entero | Sí | No | rango positivo; compatible con el tipo de instrumento | catálogo de ciclos |
| `idFondo` | `number` entero | No | Sí | si se informa debe ser positivo y existir | catálogo de fondos |
| `idOrganigrama` | `number` entero | Sí | No | positivo; debe coincidir con el alcance efectivo | create-model/contexto |
| `idArea` | `number` entero | Sí | No | positivo; debe pertenecer al organigrama y alcance | catálogo de áreas |
| `idSerie` | `number` entero | Sí | No | positivo; debe pertenecer a instrumento y área | catálogo de series |
| `idSubSerie` | `number` entero | No | Sí | si se informa debe ser positiva y pertenecer a la serie | catálogo de subseries |
| `fechaExtremaInicial` | `string` fecha | Sí | No | debe deserializar a `DateTime`; no puede ser default | selector de fecha |
| `fechaExtremaFinal` | `string` fecha | No | Sí | si se informa no puede ser anterior a la inicial | selector de fecha |
| `numeroFolios` | `number` entero | No | Sí | rango `0..Int32.MaxValue`; backend usa `0` cuando es `null` | digitación numérica |
| `nombreResponsable` | `string` | No | Sí | máximo 255; trim; texto libre | digitación/autocomplete |
| `identificacionResponsable` | `string` | No | Sí | máximo 120; trim; texto libre | digitación/autocomplete |
| `idUnidadConservacion` | `number` entero | No | Sí | si se informa debe ser positiva/activa; puede ser requerida por el tipo | catálogo conservación |

Para evitar ambigüedad de zona horaria, el frontend debe enviar fechas civiles en formato `YYYY-MM-DD`. El backend persiste la parte de fecha mediante `.Date`.

## Campos prohibidos en el request

No enviar `usuarioId`, `empresaId`, `defaulalias`, `defaultAlias`, `scope`, `codigoUnico`, `codigoCorto`, `consecutivo`, fechas de retención, nombres de tabla/columna ni nombres descriptivos de catálogos. Aunque un cliente los agregue al JSON, no forman parte de `CrearExpedienteRequestDto` ni deben usarse como autoridad.

## Ejemplo real de request E2E

Este cuerpo fue enviado contra la API y base de datos de pruebas el `2026-09-18`:

```http
POST /api/gestion-expedientes HTTP/1.1
Authorization: Bearer <token>
Content-Type: application/json

{
  "nombreExpediente": "SCRUM-401 E2E 2026-09-18T14:55:12.439Z",
  "aliasExpediente": "SCRUM-401 E2E 2026-09-18T14:55:12.439Z",
  "idTipoExpediente": 6,
  "idTipoUnidadDocumental": 1,
  "idInstrumento": 3,
  "idCiclo": 4,
  "idFondo": null,
  "idOrganigrama": 1,
  "idArea": 46,
  "idSerie": 1,
  "idSubSerie": null,
  "fechaExtremaInicial": "2026-09-18",
  "fechaExtremaFinal": null,
  "numeroFolios": 1,
  "nombreResponsable": "Responsable E2E",
  "identificacionResponsable": "SCRUM424",
  "idUnidadConservacion": 3
}
```

## Detalle de la respuesta 201

| Propiedad | Tipo | Nulable | Semántica frontend |
|---|---|---:|---|
| `success` | `boolean` | No | siempre `true` en `201` |
| `message` | `string` | No | código estable `EXPEDIENTE_CREATED` |
| `data.idExpediente` | `number` | No | identidad persistida; usar en navegación posterior |
| `data.codigoUnico` | `string` | No | código generado por backend; sólo lectura |
| `data.codigoCorto` | `string` | No | formato `YY-empresa-usuario-consecutivo`; sólo lectura |
| `data.consecutivo` | `number` | No | consecutivo reservado transaccionalmente |
| `data.aliasExpediente` | `string` | Sí | alias normalizado; puede ser `null` |
| `data.fechaRetencionGestion` | `string` fecha-hora | Sí | calculada según TRD/TVD; sólo lectura |
| `data.fechaRetencionCentral` | `string` fecha-hora | Sí | calculada según TRD/TVD; sólo lectura |
| `meta.RequestId` | `string` | No | correlación para soporte |
| `errors` | `array` | No | vacío en éxito |

## Ejemplo real de respuesta 201

```json
{
  "success": true,
  "message": "EXPEDIENTE_CREATED",
  "data": {
    "idExpediente": 586,
    "codigoUnico": "2600000604",
    "codigoCorto": "26-2-141-604",
    "consecutivo": 604,
    "aliasExpediente": "SCRUM-401 E2E 2026-09-18T14:55:12.439Z",
    "fechaRetencionGestion": "2027-09-18T00:00:00",
    "fechaRetencionCentral": "2037-09-18T00:00:00"
  },
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "success",
    "RequestId": "0HNOLIJ83MFEM:00000002",
    "ResponseVersion": null,
    "RetryAfterMs": null,
    "Metadata": null
  },
  "errors": []
}
```

El resultado fue verificado además en persistencia: expediente `586`, log `CREA EXPEDIENTE` e índice XML existente. Es evidencia de ambiente de pruebas, no un valor fijo para pruebas frontend.

## Contrato de error de model binding

ASP.NET devuelve `ValidationProblemDetails` antes de ejecutar el caso de uso cuando falla la deserialización o una DataAnnotation. No contiene `success`, `data`, `meta` ni el arreglo de errores de `AppResponses`.

Ejemplo real para `nombreExpediente` omitido:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "NombreExpediente": [
      "The NombreExpediente field is required.",
      "The field NombreExpediente must be a string with a minimum length of 1 and a maximum length of 120."
    ]
  },
  "traceId": "00-5aa4d99c19452ecb916000ad105a9e58-6c16a16edd92131d-00"
}
```

Si un tipo JSON es incorrecto, la clave puede ser una ruta como `$.idTipoExpediente`. La UI debe asociar tanto nombres CLR (`NombreExpediente`) como nombres/rutas JSON a su control correspondiente.

## Contrato de error de dominio

Cuando el request pudo deserializarse pero incumple una regla, la API devuelve `AppResponses<CrearExpedienteResponseDto>` con `success=false`, `data=null`, código estable, estado y `RequestId`.

Ejemplo real para `idFondo = 0`:

```json
{
  "success": false,
  "message": "EXPEDIENTE_REQUEST_INVALID",
  "data": null,
  "meta": {
    "Status": "invalid_request",
    "RequestId": "0HNOLIJ83MFEM:0000001C"
  },
  "errors": [
    {
      "Type": "Validation",
      "Code": "EXPEDIENTE_REQUEST_INVALID",
      "Message": "Los identificadores informados deben ser positivos.",
      "UserMessage": "Los identificadores informados deben ser positivos.",
      "Field": "request"
    }
  ]
}
```

## Matriz HTTP y comportamiento UI

| HTTP | Código/forma observada | Acción recomendada |
|---:|---|---|
| `201` | `EXPEDIENTE_CREATED` | confirmar, conservar `data` y navegar |
| `400` | `ValidationProblemDetails` | mapear `errors` por campo |
| `400` | `EXPEDIENTE_*_INVALID` | mostrar `UserMessage`; conservar formulario |
| `401` | middleware de autenticación | renovar sesión o redirigir a login |
| `403` | `EXPEDIENTE_CREATE_FORBIDDEN` / `EXPEDIENTE_SCOPE_FORBIDDEN` | bloquear acción y refrescar contexto/catálogos |
| `404` | `EXPEDIENTE_INSTRUMENT_NOT_FOUND` | invalidar instrumento seleccionado |
| `422` | clasificación, referencia o retención inválida | mantener formulario y recargar catálogos relacionados |
| `500` | `EXPEDIENTE_CREATE_FAILED` | mostrar error con `RequestId`; no reintentar automáticamente |

## Normalizador TypeScript recomendado

```ts
type ApiFieldErrors = Record<string, string[]>;

export function normalizeCrearExpedienteError(body: unknown) {
  const value = body as any;
  if (value?.status === 400 && value?.errors && !Array.isArray(value.errors)) {
    return {
      kind: "validation" as const,
      requestId: value.traceId as string | undefined,
      fieldErrors: value.errors as ApiFieldErrors,
    };
  }

  const first = Array.isArray(value?.errors) ? value.errors[0] : undefined;
  return {
    kind: "domain" as const,
    requestId: value?.meta?.RequestId ?? value?.meta?.requestId,
    code: first?.Code ?? first?.code ?? value?.message,
    field: first?.Field ?? first?.field,
    userMessage:
      first?.UserMessage ?? first?.userMessage ?? "No fue posible crear el expediente.",
  };
}
```

Se toleran ambas capitalizaciones en `meta` y `errors[]` porque la evidencia live actual serializa esas propiedades CLR en PascalCase, mientras otros consumidores o configuraciones pueden normalizarlas. Esta tolerancia no autoriza al frontend a inferir códigos inexistentes.
# Actualización SCRUM-412

Antes de crear, frontend obtiene idSubSerie del endpoint dependiente de instrumento y serie. Para conservación toma idTipoUnidadConservacion de GET /api/archivo/unidades-conservacion y envía ese valor como idUnidadConservacion; el cambio de nombre es una particularidad del contrato actual.

## SCRUM-426 — diagnóstico seguro

Se ejecutaron las funciones reales de `src/shared/api/appResponseError.ts` y `src/modules/gestionExpedientes/utils/gestionExpedientesError.ts`, compiladas en memoria sin modificar React, contra cuatro respuestas HTTP capturadas: lookup conocido, causa desconocida, limpieza secundaria y lookup MySQL 5.7. Para cada una se comparó el mismo JSON con y sin Metadata: mensaje, código público, RequestId, tipo y status permanecen iguales; el código técnico no se muestra como notificación.

[frontend-compatibility.json](evidencias/scrum426/frontend-compatibility.json) contiene resultados y hashes de los archivos inspeccionados. `errors[].UserMessage` sigue siendo la fuente funcional. Metadata es visible en Network → Response; no se añadió `console.error` automático ni se ejecutó un recorrido visual en navegador. Las discrepancias previas de validación del nombre en React permanecen fuera de este cambio.
