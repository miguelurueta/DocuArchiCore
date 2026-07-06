# Contratos API

## Autenticacion y autorizacion

Autenticacion: Bearer JWT.  
Claims requeridos:

| Claim | Uso |
|---|---|
| `defaulalias` | Alias de base gestion documental. |
| `usuarioid` | Usuario autenticado para validacion funcional y auditoria. |

Feature flags: no aplica.

Headers relevantes:

| Header | Requerido | Uso |
|---|---|---|
| `Authorization: Bearer <token>` | Si | Autenticacion. |
| `X-Request-Id` | No | Trazabilidad si el cliente lo suministra. |

## Endpoint legacy

Metodo HTTP: `GET`  
Ruta: `/api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado`  
Controller: `SolicitaDocumentosAdjuntosRespuestaRadicadoController`  
Accion: `Get`  
Compatibilidad: se mantiene para pantallas existentes.

Query:

| Parametro | Tipo | Requerido | Regla |
|---|---|---|---|
| `idRespuestaRadicado` | `long` | Si | Mayor que cero. |

Ejemplo:

`GET /api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado?idRespuestaRadicado=552`

Nota: `2200466700018` es el radicado de negocio usado en E2E; en la fuente real `ra_respuesta_radicado` resuelve a `ID_RESPUESTA_RADICADO=552`.

Respuesta `200`:

```json
{
  "success": true,
  "message": "YES",
  "data": [
    {
      "IdAnexoRespuesta": 1,
      "IdRespuestaRadicado": 552,
      "Radicado": "",
      "Asunto": "",
      "TipoAdjunto": "AnexoRespuesta",
      "IdImagen": 99,
      "Gabinete": "GAB",
      "NombreArchivo": "anexo.pdf"
    }
  ],
  "meta": { "Status": "success" },
  "errors": []
}
```

## Endpoint canonico

Metodo HTTP: `GET`  
Ruta: `/api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/documentos-adjuntos`  
Controller: `DocumentosAdjuntosRespuestaController`  
Accion: `Get`  
Swagger/tag: `GestionCorrespondencia`  
Content-Type respuesta: `application/json`

Route params:

| Parametro | Tipo | Requerido | Regla |
|---|---|---|---|
| `idRespuestaRadicado` | `long` | Si | Mayor que cero y debe existir en `ra_respuesta_radicado`. |

Query params:

| Parametro | Tipo | Requerido | Default | Regla |
|---|---|---|---|---|
| `page` | `int` | No | `1` | Si llega `<= 0`, backend usa `1`. |
| `pageSize` | `int` | No | `25` | Si llega `<= 0`, backend usa `25`; maximo `100`. |
| `sortField` | `string` | No | `idAnexoRespuesta` | Permitidos: `idAnexoRespuesta`, `idImagen`, `nombreArchivo`, `gabinete`. |
| `sortDir` | `string` | No | `DESC` | Permitidos: `ASC`, `DESC`; invalido se normaliza a `DESC`. |
| `includeTotal` | `bool` | No | `true` | Calcula `TotalRecords`. |

Ejemplo:

`GET /api/gestion-correspondencia/respuestas/552/documentos-adjuntos?page=1&pageSize=25&sortField=idAnexoRespuesta&sortDir=DESC&includeTotal=true`

Respuesta `200`:

```json
{
  "success": true,
  "message": "YES",
  "data": {
    "IdRespuestaRadicado": 552,
    "Page": 1,
    "PageSize": 25,
    "TotalRecords": 1,
    "Items": [
      {
        "IdAnexoRespuesta": 1,
        "IdRespuestaRadicado": 552,
        "IdImagen": 99,
        "Gabinete": "GAB",
        "NombreArchivo": "anexo.pdf",
        "TipoAdjunto": "AnexoRespuesta",
        "Radicado": null,
        "Asunto": null,
        "PermiteVisualizar": true,
        "PermiteEliminar": true
      }
    ]
  },
  "meta": { "Total": 1, "Page": 1, "PageSize": 25, "Status": "success" },
  "errors": []
}
```

Respuesta sin anexos:

```json
{
  "success": true,
  "message": "Sin resultados",
  "data": {
    "IdRespuestaRadicado": 552,
    "Page": 1,
    "PageSize": 25,
    "TotalRecords": 0,
    "Items": []
  },
  "meta": { "Total": 0, "Page": 1, "PageSize": 25, "Status": "empty" },
  "errors": []
}
```

## Codigos HTTP y errores

| HTTP | Escenario | `meta.Status` | Accion frontend |
|---|---|---|---|
| `200` | Consulta correcta con o sin anexos. | `success` o `empty` | Renderizar tabla o estado vacio. |
| `400` | Falta claim, claim invalido o `idRespuestaRadicado <= 0`. | `invalid` | Mostrar error de validacion y no reintentar automaticamente. |
| `403` | Respuesta no accesible o no existente para el contexto autorizado. | `forbidden` | Mostrar mensaje de permisos/no acceso. |
| `500` | Error no controlado o falla de repositorio. | `error` | Mostrar error tecnico recuperable y permitir reintento. |

## Validaciones

- El cliente no debe enviar radicado de negocio en `{idRespuestaRadicado}`.
- El cliente debe resolver o recibir previamente `ID_RESPUESTA_RADICADO`.
- El backend no expone rutas fisicas ni bytes de documentos.
- `Gabinete` es ubicacion logica.
- `PermiteVisualizar` y `PermiteEliminar` son flags para acciones UI; no reemplazan permisos del endpoint que ejecute esas acciones.
