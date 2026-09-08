# Contratos API

> SCRUM-393 conserva este contrato por defecto y agrega V2 opt-in mediante `versionContrato=2`; véase `../SCRUM-393-obligatoriedad-tipologias-documentales/05-Contratos-Api.md`.

## Endpoint

`GET /api/gestor-documental/tipologias-documentales`

## Headers

| Header | Obligatorio | Descripcion |
|---|---|---|
| `Authorization` | Si | Token Bearer valido |

## Claims

| Claim | Obligatorio | Uso |
|---|---|---|
| `defaulalias` | Si | Alias de base de datos |
| `defaulaliaswf` | No | Alias de base de datos workflow; requerido funcionalmente para ambientes donde `configuracion_listado_ruta` y `dat_adic_tar{NombreRutaWorkflow}` viven fuera del alias documental |
| `usuarioid` | No | Observabilidad |

## Query parameters

| Parametro | Tipo | Obligatorio | Uso |
|---|---|---|---|
| `contexto` | string | Si | Uno de `PRODUCCION`, `RADICACION`, `WORKFLOW`, `TRD_SERIE`, `TRD_SUBSERIE`, `MIGRACION` |
| `idExpediente` | long | Condicional | Consulta directa/fallback `PRODUCCION` |
| `idTipoTramite` | long | Condicional | Consulta directa `RADICACION` o `WORKFLOW` |
| `tipoPlantillaTramite` | string | No | Define entrante/saliente |
| `idSerie` | long | Condicional | Consulta `TRD_SERIE` o `MIGRACION` |
| `idSubSerie` | long | Condicional | Consulta `TRD_SUBSERIE` o `MIGRACION` |
| `idTareaWf` | long | Condicional | Resolucion workflow |
| `idRutaWf` | int | No | Hint opcional workflow. Si llega `null` o `0`, backend resuelve la ruta desde `idTareaWf`; si llega positivo, backend valida que coincida con la tarea |
| `nombreRutaWorkflow` | string | No | Compatibilidad legacy; frontend no debe enviarlo. Backend resuelve el nombre de ruta por la ruta efectiva obtenida desde `idTareaWf` |
| `radicado` | string | No | Trazabilidad o fuentes existentes |
| `radicadoExterno` | string | Condicional | Expediente por radicado externo |
| `matricula` | string | Condicional | SII/cache |
| `nombreGabinete` | string | Condicional | SII/cache |

## Reglas De Obligatoriedad Por Escenario

| Escenario | Parametros minimos | Contexto final esperado | Error si falta |
|---|---|---|---|
| RADICACION directa | `contexto=RADICACION`, `idTipoTramite > 0` | `RADICACION` | `idTipoTramite=0` o contexto invalido retorna error funcional |
| WORKFLOW directo | `contexto=WORKFLOW`, `idTipoTramite > 0` | `WORKFLOW` | `idTipoTramite=0` o contexto invalido retorna error funcional |
| WORKFLOW dinamico | `contexto=WORKFLOW`, `idTareaWf > 0` | `WORKFLOW` | `TIPDOC-WF-ROUTE-NOT-RESOLVED` si no resuelve ruta, `TIPDOC-WF-ROUTE-MISMATCH` si `idRutaWf` no coincide, `TIPDOC-CTX-NOT-RESOLVED` si no resuelve tramite |
| Radicado externo | `radicadoExterno` existente | `PRODUCCION` | `TIPDOC-CTX-NOT-RESOLVED` si no hay expediente ni otro fallback |
| SII/cache | `matricula`, `nombreGabinete` existentes | `PRODUCCION` | `TIPDOC-CTX-NOT-RESOLVED` si no hay cache ni otro fallback |
| PRODUCCION directa | `contexto=PRODUCCION`, `idExpediente > 0` | `PRODUCCION` | Error de parametro si no hay expediente positivo |
| TRD serie | `contexto=TRD_SERIE`, `idSerie > 0` | `TRD_SERIE` | Error de parametro `idSerie` |
| TRD subserie | `contexto=TRD_SUBSERIE`, `idSubSerie > 0` | `TRD_SUBSERIE` | Error de parametro `idSubSerie` |

## Codigos HTTP

| HTTP | Condicion | Body |
|---:|---|---|
| 200 | Consulta resuelta, con o sin filas | `AppResponses<List<ResponseDropdownDto>>` con `success=true` |
| 400 | Claim obligatorio faltante, contexto invalido, parametro invalido o contexto no resuelto | `AppResponses<List<ResponseDropdownDto>>` con `success=false` |
| 500 | Excepcion tecnica no recuperable | Error sanitizado segun catalogo/factory del modulo |

## Respuesta exitosa

```json
{
  "success": true,
  "data": [
    {
      "id": 101,
      "descripcion": "Solicitud"
    }
  ],
  "message": "YES",
  "meta": {
    "status": "success",
    "requestId": "0H..."
  },
  "errors": []
}
```

## Respuesta error funcional

```json
{
  "success": false,
  "data": [],
  "message": "No fue posible resolver el contexto documental para consultar tipologias.",
  "meta": {
    "status": "validation_error",
    "requestId": "0H..."
  },
  "errors": [
    {
      "code": "TIPDOC-CTX-NOT-RESOLVED",
      "field": "contexto",
      "userMessage": "No fue posible resolver el contexto documental para consultar tipologias."
    }
  ]
}
```

## Ejemplos De Consumo Funcional

### RADICACION directa

```http
GET /api/gestor-documental/tipologias-documentales?contexto=RADICACION&idTipoTramite=1&tipoPlantillaTramite=RADICACION+ENTRANTE
Authorization: Bearer <token>
```

Retorno esperado:

```json
{
  "success": true,
  "data": [
    { "id": 101, "descripcion": "Solicitud" }
  ],
  "message": "YES",
  "meta": { "status": "success" },
  "errors": []
}
```

### WORKFLOW dinamico sin `idTipoTramite`

```http
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf=156
Authorization: Bearer <token>
```

Retorno esperado:

```json
{
  "success": true,
  "data": [
    { "id": 101, "descripcion": "Solicitud" }
  ],
  "message": "YES",
  "meta": { "status": "success" },
  "errors": []
}
```

Variantes compatibles:

```http
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf=156&idRutaWf=0
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf=156&idRutaWf=9
```

Regla: `idRutaWf` no es obligatorio para frontend. Si se envia positivo, el backend lo trata como hint y lo valida contra `INICIO_TAREAS_WORKFLOW.Rutas_Workflow_id_Ruta`.

Error por ruta inconsistente:

```json
{
  "success": false,
  "data": [],
  "meta": {
    "status": "error",
    "requestId": "0H..."
  },
  "errors": [
    {
      "code": "TIPDOC-WF-ROUTE-MISMATCH",
      "field": "idRutaWf",
      "userMessage": "La ruta workflow enviada no corresponde a la tarea workflow"
    }
  ]
}
```

### Radicado externo

```http
GET /api/gestor-documental/tipologias-documentales?contexto=RADICACION&radicadoExterno=S001541210
Authorization: Bearer <token>
```

Retorno esperado:

```json
{
  "success": true,
  "data": [
    { "id": 201, "descripcion": "Documento expediente" }
  ],
  "message": "YES",
  "meta": { "status": "success" },
  "errors": []
}
```

### SII/cache

```http
GET /api/gestor-documental/tipologias-documentales?contexto=RADICACION&matricula=213876&nombreGabinete=MERCANTIL
Authorization: Bearer <token>
```

Retorno esperado:

```json
{
  "success": true,
  "data": [
    { "id": 201, "descripcion": "Documento expediente" }
  ],
  "message": "YES",
  "meta": { "status": "success" },
  "errors": []
}
```

### PRODUCCION por expediente

```http
GET /api/gestor-documental/tipologias-documentales?contexto=PRODUCCION&idExpediente=521
Authorization: Bearer <token>
```

Retorno esperado:

```json
{
  "success": true,
  "data": [
    { "id": 201, "descripcion": "Documento expediente" }
  ],
  "message": "YES",
  "meta": { "status": "success" },
  "errors": []
}
```

### TRD_SERIE

```http
GET /api/gestor-documental/tipologias-documentales?contexto=TRD_SERIE&idSerie=10
Authorization: Bearer <token>
```

Retorno esperado:

```json
{
  "success": true,
  "data": [
    { "id": 301, "descripcion": "Documento de serie" }
  ],
  "message": "YES",
  "meta": { "status": "success" },
  "errors": []
}
```

### TRD_SUBSERIE

```http
GET /api/gestor-documental/tipologias-documentales?contexto=TRD_SUBSERIE&idSubSerie=25
Authorization: Bearer <token>
```

Retorno esperado:

```json
{
  "success": true,
  "data": [
    { "id": 302, "descripcion": "Documento de subserie" }
  ],
  "message": "YES",
  "meta": { "status": "success" },
  "errors": []
}
```

### MIGRACION por subserie

```http
GET /api/gestor-documental/tipologias-documentales?contexto=MIGRACION&idSubSerie=25
Authorization: Bearer <token>
```

Retorno esperado:

```json
{
  "success": true,
  "data": [
    { "id": 302, "descripcion": "Documento de subserie" }
  ],
  "message": "YES",
  "meta": { "status": "success" },
  "errors": []
}
```

### MIGRACION por serie

```http
GET /api/gestor-documental/tipologias-documentales?contexto=MIGRACION&idSerie=10
Authorization: Bearer <token>
```

Retorno esperado:

```json
{
  "success": true,
  "data": [
    { "id": 301, "descripcion": "Documento de serie" }
  ],
  "message": "YES",
  "meta": { "status": "success" },
  "errors": []
}
```

Regla `MIGRACION`: si el frontend tiene `idSubSerie`, debe preferirlo sobre `idSerie`. Usar `idSerie` solo cuando no exista subserie.

### Error controlado

```http
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW
Authorization: Bearer <token>
```

Retorno esperado:

```json
{
  "success": false,
  "data": [],
  "message": "No fue posible resolver el contexto documental para consultar tipologias.",
  "meta": { "status": "error" },
  "errors": [
    {
      "code": "TIPDOC-CTX-NOT-RESOLVED",
      "field": "contexto",
      "userMessage": "No fue posible resolver el contexto documental para consultar tipologias."
    }
  ]
}
```

## Compatibilidad

No se cambia el shape publico de `ResponseDropdownDto`. La metadata de resolucion (`contextoFinal`, `fuenteResolucion`) debe quedar en logs; solo puede incluirse en metadata interna si el contrato existente lo soporta sin romper clientes.
