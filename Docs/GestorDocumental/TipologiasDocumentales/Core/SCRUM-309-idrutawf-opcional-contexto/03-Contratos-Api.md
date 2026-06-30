# Contrato API

## Endpoint

```http
GET /api/gestor-documental/tipologias-documentales
Authorization: Bearer <token>
```

## Parametros WORKFLOW

| Parametro | Tipo | Obligatorio | Regla |
|---|---|---|---|
| `contexto` | string | Si | Debe ser `WORKFLOW` |
| `idTipoTramite` | long | No | Si llega positivo, se usa flujo directo |
| `idTareaWf` | long | Condicional | Requerido cuando no hay `idTipoTramite` |
| `idRutaWf` | int | No | Hint opcional; `null` o `0` se resuelve por tarea; positivo se valida |
| `nombreRutaWorkflow` | string | No | No debe enviarse desde frontend |

## Consumos

### Minimo recomendado

```http
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf=156
```

### Ruta cero

```http
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf=156&idRutaWf=0
```

### Ruta disponible

```http
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf=156&idRutaWf=9
```

### Ruta inconsistente

```http
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf=156&idRutaWf=999999
```

Respuesta:

```json
{
  "success": false,
  "errors": [
    {
      "code": "TIPDOC-WF-ROUTE-MISMATCH",
      "field": "idRutaWf",
      "userMessage": "La ruta workflow enviada no corresponde a la tarea workflow"
    }
  ]
}
```

