# Contratos API completos

Base: `/api/gestion-expedientes`. Todos los endpoints exigen JWT. El alias de base se obtiene del claim `defaulalias`; el frontend no lo envía.

## Autenticación

Bearer JWT obligatorio. `defaulalias` y autorización se resuelven exclusivamente en servidor.

## Request y Response

Las secciones siguientes definen body, path, sobre `AppResponses<T>`, ejemplos y nulabilidad por endpoint.

## Codigos HTTP

200 éxito; 400 validación o error funcional controlado; 401/403 seguridad; 404 detalle inexistente.

## Codigos Funcionales

El catálogo consolidado se encuentra en la tabla “Error normalizado” al final del documento.

## Compatibilidad

La proyección `id/value/label/disabled` es aditiva y el endpoint legacy de PlantillaRadicado permanece disponible.

## Sanitizacion

Las respuestas excluyen SQL, excepciones crudas, tokens, conexiones, rutas internas y contenido documental.

## Endpoints

| Método | Ruta | Request | Éxito | Error |
|---|---|---|---|---|
| POST | `/search` | `ExpedienteSearchRequestDto` | 200 página | 400 validación/consulta; 401/403 |
| GET | `/{idExpediente}` | path ID | 200 detalle completo | 400 ID/lectura; 404 inexistente; 401 |
| POST | `/{idExpediente}/validar-seleccion` | path ID + body | 200 decisión | 400 módulo/expediente; 401/403 |
| GET | `/capabilities` | ninguno | 200 capacidades efectivas | 400 contexto; 401 sin autenticación; 403 alcance; 500 inesperado |

## Búsqueda

```json
{
  "texto": "9097",
  "limit": 20,
  "offset": 0,
  "soloActivos": true,
  "incluirCerrados": false
}
```

| Campo | Tipo | Requerido | Valores permitidos y normalización | Dependencia |
|---|---|---:|---|---|
| `texto` | string | sí | No vacío tras trim | Sin texto no se ejecuta consulta |
| `limit` | integer | no | Default 20; efectivo entre 1 y 50 | Tamaño máximo de página |
| `offset` | integer | no | Default 0; negativo pasa a 0 | Inicio de página |
| `soloActivos` | boolean | no | `true`/`false`; default true | Se combina con `incluirCerrados` |
| `incluirCerrados` | boolean | no | `true`/`false`; default false | `true` evita el filtro de estado |

| soloActivos | incluirCerrados | Comportamiento efectivo de la búsqueda |
|---:|---:|---|
| true | false | Sólo estado 1 |
| false | false | Todos los estados |
| true | true | Todos los estados |
| false | true | Todos los estados |

La búsqueda usa LIKE + OR sobre código, alias, nombre/identificación de persona y nombre/identificación de responsable. La selección final debe revalidarse mediante `/validar-seleccion`.

### Respuesta real abreviada para `9097`

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "items": [{
      "idExpediente": 574,
      "codigoUnico": "C-062-2024",
      "aliasExpediente": "C-062-2024",
      "estadoExpediente": 1,
      "nombreResponsable": "Samuel Soza Angulo",
      "identificacionResponsable": "3310440",
      "seleccionable": true,
      "id": 574,
      "value": "574",
      "label": "C-062-2024 — Samuel Soza Angulo",
      "disabled": false
    }],
    "total": 20,
    "limit": 20,
    "offset": 0
  },
  "meta": { "Status": "success", "RequestId": "<request-id>" },
  "errors": []
}
```

`data.total` representa actualmente las filas de la página, no el total global.

| Campo del item | Tipo | Nullable | Regla | Uso frontend |
|---|---|---:|---|---|
| `idExpediente` | integer | no | ID de dominio | Persistencia/validación |
| `codigoUnico` | string | no | Código público | Visual; no usar como identidad única |
| `aliasExpediente` | string | sí | Alias | Contexto visual |
| `estadoExpediente` | integer | no | Activo = 1 | Regla de dominio |
| `nombreResponsable` | string | sí | Responsable | Contexto visual |
| `identificacionResponsable` | string | sí | Identificación | Contexto de dominio |
| `seleccionable` | boolean | no | Proyección de búsqueda | Decisión preliminar |
| `id` | integer | no | Igual a `idExpediente` | Control con ID numérico |
| `value` | string | no | ID serializado | Valor estable del control |
| `label` | string | no | `código — responsable`; sin responsable, código | Etiqueta visible |
| `disabled` | boolean | no | Inverso de `seleccionable` | Deshabilitar opción |

## Detalle vigente desde SCRUM-429

`GET /api/gestion-expedientes/{idExpediente}` requiere ID entero positivo y JWT; la consulta conserva alias autenticado y filtro por ID. El contrato completo vigente publica las 31 propiedades del DTO existente. La [matriz columna → DTO → JSON y ejemplos HTTP reales](../SCRUM-429-expediente-actualizar-detalle/05-Contratos-Api.md) se mantiene en el dossier propio de la corrección.

| Campo o comportamiento | Fuente / regla vigente |
|---|---|
| nombreExpediente y codigoUnico | CODIGO_UNICO; aliasExpediente sigue leyendo ALEAS_EXPEDIENTE |
| idTipoExpediente | FK RA_TIP_EXPE_ID_TIPO_EXPEDIENTE; no usar TIPO_EXPEDIENTE ni fallback si RA es null |
| idOrganigrama | Relación por área; DISTINCT de positivos y un único candidato, en otro caso null |
| rowVersion | Codec compartido desde fecha_registro persistida; null si falta fecha, sin habilitar edición sin versión |
| estadoPublico | Estado_Publico_Sub_Expediente real, incluyendo cero |
| Campos opcionales y retenciones | Valores persistidos y null originales; sin inventar fechas ni recalcular retención |
| Fallo técnico | HTTP400 y EXPEDIENTE_READ_FAILED conservados; Metadata técnica segura correlacionada por RequestId |

No se publica idResponsable en el DTO vigente; responsable se representa por nombreResponsable e identificacionResponsable. No se expone XML ni contenido documental. [Catálogo vigente de errores de lectura](../SCRUM-429-expediente-actualizar-detalle/10-Catalogo-De-Codigos-De-Error.md).

### Ejemplo histórico de la documentación SCRUM-394

El ejemplo que sigue se conserva como referencia histórica; sus propiedades/defaults no describen el payload vigente. Para integrar consumidores usar el contrato y las capturas SCRUM-429 enlazados arriba.

`GET /api/gestion-expedientes/574`.

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "idExpediente": 574,
    "codigoUnico": "C-062-2024",
    "nombreExpediente": null,
    "aliasExpediente": "C-062-2024",
    "estadoExpediente": 1,
    "idTipoExpediente": null,
    "idInstrumento": null,
    "idArea": null,
    "idSerie": null,
    "idSubSerie": null,
    "idResponsable": null,
    "nombreResponsable": "Samuel Soza Angulo"
  },
  "meta": { "Status": "success", "RequestId": "<request-id>" },
  "errors": []
}
```

Los nulos dependen del registro. No se exponen XML de índice ni documentos.

## Validar selección

`POST /api/gestion-expedientes/574/validar-seleccion`

```json
{
  "moduloOrigen": "RADICACION",
  "operacion": "RELACIONAR_EXPEDIENTE",
  "idTipoTramite": 12,
  "idPlantilla": 8
}
```

| Campo | Tipo | Requerido | Valores permitidos | Dependencia/efecto actual |
|---|---|---:|---|---|
| path `idExpediente` | integer | sí | > 0 y existente | Se consulta detalle |
| `moduloOrigen` | string | sí | `RADICACION`, `PRODUCCION`, `WORKFLOW`, `ALMACENAMIENTO`, `MIGRACION` | Comparación case-insensitive; fuera de lista = error |
| `operacion` | string | no | Default/recomendado: `RELACIONAR_EXPEDIENTE` | Se recibe como contexto; hoy no altera decisión |
| `idTipoTramite` | integer/null | no | ID positivo o null | Enviar para Radicación si está disponible; hoy no altera decisión |
| `idPlantilla` | integer/null | no | ID positivo o null | Enviar si está disponible; hoy no altera decisión |

Ejemplo sin contexto opcional:

```json
{ "moduloOrigen": "WORKFLOW", "operacion": "RELACIONAR_EXPEDIENTE", "idTipoTramite": null, "idPlantilla": null }
```

```json
{
  "success": true,
  "message": "OK",
  "data": { "idExpediente": 574, "seleccionable": true, "warnings": [], "errors": [] },
  "meta": { "Status": "success", "RequestId": "<request-id>" },
  "errors": []
}
```

Un expediente con estado distinto de 1 retorna HTTP 200, `seleccionable=false` y warning `El expediente no esta activo.`.

## Capacidades

`GET /api/gestion-expedientes/capabilities`

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "puedeConsultar": true,
    "puedeRelacionar": true,
    "puedeCrear": true,
    "puedeEditar": true,
    "puedeVerInstrumentosGlobales": false,
    "scopeInstrumentos": "AREAS_AUTORIZADAS"
  },
  "meta": { "Status": "success", "RequestId": "<request-id>" },
  "errors": []
}
```

`puedeCrear` refleja `gd.exp.registrar`; `puedeEditar` refleja `gd.exp.editar` o
`gd.manager.gestion`; `puedeVerInstrumentosGlobales` refleja
`gd.manager.gestion`. `scopeInstrumentos` procede de
`IInstrumentoArchivisticoScopePolicy` y sólo publica `GLOBAL` o
`AREAS_AUTORIZADAS`. `puedeConsultar` y `puedeRelacionar` permanecen en `true`
porque sus operaciones están protegidas únicamente por `[Authorize]`.

El frontend sólo consume estas capacidades; nunca las envía para autorizarse.
Las operaciones POST/PUT vuelven a validar permisos y reglas del expediente.
Un cambio en `remit_dest_interno_perfil_produccion` requiere emitir un JWT nuevo.

## Error normalizado

```json
{
  "success": false,
  "message": "EXPEDIENTE_MODULE_INVALID",
  "errors": [{
    "Code": "EXPEDIENTE_MODULE_INVALID",
    "UserMessage": "El modulo de origen no esta permitido.",
    "RequestId": "<request-id>"
  }],
  "meta": { "Status": "error", "RequestId": "<request-id>" }
}
```

| Código | HTTP actual | Causa |
|---|---:|---|
| `EXPEDIENTE_SEARCH_TEXT_REQUIRED` | 400 | texto vacío |
| `EXPEDIENTE_SEARCH_FAILED` | 400 | fallo sanitizado de búsqueda |
| `EXPEDIENTE_ID_INVALID` | 400 | ID no positivo |
| `EXPEDIENTE_NOT_FOUND` | 404 detalle; 400 validación | expediente inexistente |
| `EXPEDIENTE_READ_FAILED` | 400 | fallo sanitizado de lectura |
| `EXPEDIENTE_MODULE_INVALID` | 400 | módulo no permitido |
| `EXPEDIENTE_CAPABILITIES_CONTEXT_INVALID` | 400 | claims de contexto incompletos |
| `EXPEDIENTE_CAPABILITIES_SCOPE_UNRESOLVED` | 403 | alcance archivístico no resoluble |
| `EXPEDIENTE_CAPABILITIES_UNEXPECTED_ERROR` | 500 | error interno sanitizado |
| seguridad | 401/403 | JWT ausente/inválido o acceso negado |

Nunca se exponen SQL, stack traces, tokens, contraseñas, conexiones, rutas internas ni contenido documental.


## Actualización SCRUM-429

La lectura completa del GET, las fuentes/null del DTO y el diagnóstico aditivo se documentan separadamente en [SCRUM-429](../SCRUM-429-expediente-actualizar-detalle/05-Contratos-Api.md). El tipo lee la FK RA y la versión lee fecha_registro (null si ausente). El algoritmo reside en Repository/ExpedienteRowVersionTokenCodec; Services conserva la fachada ExpedienteRowVersionCodec. Detalle y edit-model reutilizan DISTINCT de organigramas positivos y solo aceptan un ID distinto. No cambian las políticas de edición/escritura. Esta nota no sustituye las evidencias históricas de este documento.
