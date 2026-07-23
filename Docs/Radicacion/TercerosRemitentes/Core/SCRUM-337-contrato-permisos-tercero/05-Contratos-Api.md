# Contratos API

Autenticacion: Bearer JWT.
Claim comun: `defaulalias`.
Permisos: claims en `DocuArchiClaimTypes.permisos`.

## Formulario

`POST /api/PlantillaRadicado/terceros/formulario`

| Modo | Claim requerido |
|---|---|
| `crear` | `ra.interna.tercero.adicionar` |
| `editar` | `ra.interna.tercero.editar` |

Response incluye:

```json
{
  "Permisos": {
    "PuedeAdicionar": true,
    "PuedeEditar": false,
    "PuedeEliminar": false
  }
}
```

## Autocomplete

`POST /api/PlantillaRadicado/terceros/campos/autocomplete`

Requiere al menos uno:

- `ra.interna.tercero.adicionar`
- `ra.interna.tercero.editar`
- `ra.interna.tercero.eliminar`

## Mutaciones

| Metodo | Ruta | Claim requerido |
|---|---|---|
| `POST` | `/api/PlantillaRadicado/terceros` | `ra.interna.tercero.adicionar` |
| `PUT` | `/api/PlantillaRadicado/terceros/{idRegistro}` | `ra.interna.tercero.editar` |
| `DELETE` | `/api/PlantillaRadicado/terceros/{idRegistro}` | `ra.interna.tercero.eliminar` |

## Codigos De Error

| HTTP | Codigo | Escenario |
|---|---|---|
| 400 | `TERCEROS_PERMISOS_CLAIM_REQUIRED` | Claim de permisos no disponible |
| 400 | `TERCEROS_PERMISOS_FORBIDDEN` | Permiso requerido no presente |
| 400 | `TERCEROS_PERMISOS_VALIDATION` | Request invalido para validar permiso |
| 500 | `TERCEROS_PERMISOS_UNEXPECTED` | Error inesperado validando permisos |

## Compatibilidad

No cambia rutas ni shape de `AppResponses<T>`. El nombre JSON `Permisos` y sus flags se mantiene.
