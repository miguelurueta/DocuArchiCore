# SCRUM-303 - Contratos API

## Endpoint

Metodo HTTP: `GET`
Ruta: `/api/gestor-documental/tipologias-documentales`
Controller: `SolicitaListaTipologiasDocumentalesController`
Accion: `Get`
Autenticacion: requerida
Autorizacion: `[Authorize]`
Swagger/OpenAPI: la ruta `api/gestor-documental/` cae en documento `gestor-documental` segun configuracion existente de `Program.cs`.

## Claims

| Claim | Requerido | Uso |
|---|---|---|
| `defaulalias` | Si | Alias de base de datos para `IDbConnectionFactory` |
| `usuarioid` | No | Trazabilidad en logs |

## Headers

No se agregan headers funcionales nuevos. Se mantiene autenticacion Bearer existente del API.

## Query params

| Parametro | Tipo | Requerido | Contexto | Regla |
|---|---|---|---|---|
| `contexto` | string | Si | Todos | Debe ser canonico |
| `idExpediente` | long | Condicional | `PRODUCCION` | Debe ser mayor a 0 |
| `idTipoTramite` | long | Condicional | `RADICACION`, `WORKFLOW` | Debe ser mayor a 0 |
| `tipoPlantillaTramite` | string | No | `RADICACION`, `WORKFLOW` | Si contiene `SALIENTE`, usa columna saliente |
| `idSerie` | long | Condicional | `TRD_SERIE`, `MIGRACION` | Mayor a 0; en migracion requerido si no hay subserie |
| `idSubSerie` | long | Condicional | `TRD_SUBSERIE`, `MIGRACION` | Mayor a 0; en migracion tiene prioridad |

## Contextos validos

```text
PRODUCCION
RADICACION
WORKFLOW
TRD_SERIE
TRD_SUBSERIE
MIGRACION
```

No se aceptan slugs legacy como `produccion-expediente`, `radicacion-tramite` o `workflow-tramite`.

## Response success

Status HTTP: `200 OK`
Tipo: `AppResponses<List<ResponseDropdownDto>>`

```json
{
  "success": true,
  "message": "YES",
  "data": [
    {
      "id": 15,
      "descripcion": "Acta"
    }
  ],
  "meta": {
    "status": "success",
    "requestId": "0HMS...",
    "total": 1
  },
  "errors": []
}
```

## Response empty

Status HTTP: `200 OK`

```json
{
  "success": true,
  "message": "Sin resultados",
  "data": [],
  "meta": {
    "status": "empty",
    "requestId": "0HMS...",
    "total": 0
  },
  "errors": []
}
```

## Response error

Status HTTP actual: `400 BadRequest` cuando `success=false` llega al controller.

```json
{
  "success": false,
  "message": "Contexto invalido | code=TIPDOC-VAL-CONTEXT-INVALID | requestId=0HMS...",
  "data": [],
  "meta": {
    "status": "error",
    "requestId": "0HMS...",
    "total": 0
  },
  "errors": [
    {
      "type": "Validation",
      "code": "TIPDOC-VAL-CONTEXT-INVALID",
      "field": "contexto",
      "message": "El contexto indicado no esta soportado",
      "userMessage": "El contexto indicado no esta soportado"
    }
  ]
}
```

Nota: el factory contiene `HttpStatus`, pero el controller actual trata `success=false` como `BadRequest`. Si se requiere mapear 500 para infraestructura desde controller, debe agregarse ajuste posterior para resolver status desde `TipologiasDocumentalesErrorResponseFactory.ResolveHttpStatus`.

## Matriz de errores

| Codigo | HTTP esperado | Escenario | Mensaje UI sugerido | Accion UI |
|---|---|---|---|---|
| `TIPDOC-AUTH-ALIAS-REQUIRED` | 400 | Falta `defaulalias` | No fue posible identificar la base de datos de trabajo | Reintentar sesion o contactar soporte |
| `TIPDOC-VAL-CONTEXT-REQUIRED` | 400 | Falta `contexto` | Debe indicar un contexto valido | Corregir integracion |
| `TIPDOC-VAL-CONTEXT-INVALID` | 400 | Contexto no soportado | El contexto indicado no esta soportado | Enviar contexto canonico |
| `TIPDOC-VAL-PARAM-REQUIRED` | 400 | Falta parametro por contexto | Debe completar los parametros requeridos | Revisar formulario/origen |
| `TIPDOC-DB-QUERY-FAILED` | 500 catalogado, 400 actual en controller | Falla repository | No fue posible consultar las tipologias documentales | Mostrar error y permitir reintento |
| `TIPDOC-UNEXPECTED-ERROR` | 500 catalogado, 400 actual en controller | Falla no clasificada | Ocurrio un error inesperado | Registrar soporte |

## Compatibilidad hacia atras

- El endpoint reemplaza listas legacy de tipologias usadas por carga documental.
- El cambio es intencionalmente no compatible con `ID_TIPO_DOCUMENTAL_CHEQUEO` como identificador publico.
- Consumidores nuevos deben persistir/enviar `ResponseDropdownDto.Id` como `Id_Tipo_Doc_Series`.

## Ejemplos

### TRD serie

```http
GET /api/gestor-documental/tipologias-documentales?contexto=TRD_SERIE&idSerie=10
Authorization: Bearer <token>
```

### Radicacion entrante

```http
GET /api/gestor-documental/tipologias-documentales?contexto=RADICACION&idTipoTramite=4&tipoPlantillaTramite=RADICACION%20ENTRANTE
Authorization: Bearer <token>
```

### Migracion por subserie

```http
GET /api/gestor-documental/tipologias-documentales?contexto=MIGRACION&idSubSerie=25
Authorization: Bearer <token>
```

## Campos prohibidos en respuesta

```text
ID_TIPO_DOCUMENTAL_CHEQUEO
IdTipoDocumentalChequeo
tipoDocChequeoId
```
