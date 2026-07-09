# Contratos API

## Endpoint legacy

Metodo: `GET`

Ruta:

```txt
/api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado?idRespuestaRadicado={idRespuestaRadicado}
```

## Autenticacion

Header:

```txt
Authorization: Bearer <token>
```

Claim requerido:

| Claim | Uso |
|---|---|
| `defaulalias` | Resolver conexion a base de datos. |

## Parametros

| Parametro | Tipo | Requerido | Regla |
|---|---|---|---|
| `idRespuestaRadicado` | `long` | Si | Mayor que cero. |

## Respuesta exitosa

Tipo:

```txt
AppResponses<List<DocumentoAdjuntoRespuestaRadicadoDto>>
```

Ejemplo:

```json
{
  "success": true,
  "message": "YES",
  "data": [
    {
      "IdAnexoRespuesta": 91,
      "IdRespuestaRadicado": 552,
      "Radicado": "",
      "Asunto": "",
      "TipoAdjunto": "AnexoRespuesta",
      "IdImagen": 9981,
      "Gabinete": "ARCHIVO",
      "NombreArchivo": "respuesta-firmada.pdf"
    }
  ],
  "meta": {
    "Status": "success"
  },
  "errors": []
}
```

## Campo `NombreArchivo`

| Atributo | Valor |
|---|---|
| Nombre JSON | `NombreArchivo` |
| Tipo | `string` |
| Fuente BD | `ra_anexos_respuesta.nombre_archivo` |
| Null policy | Cadena vacia |
| Uso UI | Texto visible del adjunto |

## Respuesta vacia

```json
{
  "success": true,
  "message": "Sin resultados",
  "data": [],
  "meta": {
    "Status": "empty"
  },
  "errors": []
}
```

## Errores

| HTTP | Escenario |
|---|---|
| `400` | Claim invalido o `idRespuestaRadicado <= 0`. |
| `500` | Falla no controlada en acceso a datos o servicio. |

