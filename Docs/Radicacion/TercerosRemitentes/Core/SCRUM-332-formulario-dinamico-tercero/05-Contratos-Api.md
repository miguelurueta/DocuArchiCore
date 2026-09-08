# Contratos API

## POST /api/PlantillaRadicado/terceros/formulario

Controller: `TercerosPlantillaValidacionController`
Autenticacion: Bearer JWT
Claim requerido: `defaulalias`
Content-Type: `application/json`

### Request Crear

```json
{
  "IdScript": 794,
  "Modo": "crear"
}
```

### Request Editar

```json
{
  "IdScript": 794,
  "Modo": "editar",
  "IdRegistro": 2
}
```

### Response 200

```json
{
  "success": true,
  "message": "YES",
  "data": {
    "IdScript": 794,
    "IdRegistro": 2,
    "NombrePlantillaValidacion": "destinatario_externo",
    "CampoPrimaryKey": "id_dest_ext",
    "Campos": [
      {
        "NombreCampo": "IDENTIFICACION",
        "AliasCampo": "Identificacion",
        "TipoCampo": "VARCHAR(40)",
        "MaxLength": 40,
        "Orden": 2,
        "Visible": true,
        "Obligatorio": true,
        "ValidaCapitalText": false,
        "EsPrimaryKey": false,
        "EsCampoNombre": false,
        "EsCampoIdentificacion": true,
        "Control": "input",
        "Autocomplete": null,
        "Valor": "..."
      }
    ],
    "Permisos": {
      "PuedeAdicionar": false,
      "PuedeEditar": true,
      "PuedeEliminar": false
    }
  },
  "meta": {
    "Status": "OK",
    "RequestId": "trace-id"
  },
  "errors": []
}
```

### Reglas Del Response

- `NombrePlantillaValidacion` y `CampoPrimaryKey` se resuelven desde la plantilla asociada al `IdScript`.
- `Campos[]` contiene unicamente campos con `campos_plantilla_validacion.Visible_Campo = 1`.
- `Campos[]` no debe incluir campos ocultos solo para transportar metadata tecnica.
- Desde SCRUM-356, cada campo visible retorna `MaxLength` resuelto desde tipos textuales `VARCHAR(n)`, `CHAR(n)` y `NVARCHAR(n)`.
- Desde SCRUM-356, cada campo visible retorna `ValidaCapitalText` desde `campos_plantilla_validacion.valida_capital_text`.
- `MaxLength` retorna `null` para tipos sin longitud textual confiable como `TEXT`, `INT`, `DECIMAL`, `DATE` y `DATETIME`.
- `CampoPrimaryKey` puede referenciar una columna que no aparece en `Campos[]`; el frontend debe conservarla como metadata y no renderizarla como campo editable.
- `Visible_Campo_pqr` no es el criterio de visibilidad de este endpoint.

### Actualizacion SCRUM-356

El contrato de `Campos[]` se enriquece sin romper propiedades existentes:

| Campo response | Fuente | Regla |
|---|---|---|
| `MaxLength` | `Tipo_Campo` | `VARCHAR(n)`, `CHAR(n)`, `NVARCHAR(n)` retornan `n`; otros tipos retornan `null` |
| `ValidaCapitalText` | `valida_capital_text` | `1` retorna `true`; cualquier otro valor retorna `false` |
| `Obligatorio` | `Obligatorio_Campo` | conserva la semantica existente |

Ejemplo:

```json
{
  "NombreCampo": "CORREO_ELECTRONICO",
  "AliasCampo": "Correo electronico",
  "TipoCampo": "VARCHAR(135)",
  "MaxLength": 135,
  "Orden": 10,
  "Visible": true,
  "Obligatorio": false,
  "ValidaCapitalText": false,
  "EsPrimaryKey": false,
  "EsCampoNombre": false,
  "EsCampoIdentificacion": false,
  "Control": "autocomplete",
  "Autocomplete": true,
  "Valor": null
}
```

Consulta funcional equivalente para validar conteo, usando la plantilla resuelta por `IdScript`:

```sql
SELECT COUNT(*) AS totalCamposVisibles
FROM campos_plantilla_validacion
WHERE Plantilla_Validacion_Id_Plantilla_Validacion = :idPlantillaValidacion
  AND Visible_Campo = 1;
```

### Errores Funcionales

## Codigos HTTP

| HTTP | Resultado |
|---|---|
| 200 | Formulario resuelto correctamente |
| 400 | Validacion funcional, claim faltante, no encontrado o duplicado funcional |
| 500 | Error de repository o inesperado sanitizado |

## Codigos Funcionales

| HTTP | Codigo | Escenario |
|---|---|---|
| 400 | `TERCEROS_FORMULARIO_VALIDATION` | Request invalido |
| 400 | `TERCEROS_FORMULARIO_CLAIM_REQUIRED` | Falta `defaulalias` |
| 400 | `TERCEROS_FORMULARIO_FORBIDDEN` | Permiso insuficiente |
| 400 | `TERCEROS_FORMULARIO_NOT_FOUND` | Script, campos o registro inexistente |
| 400 | `TERCEROS_FORMULARIO_DUPLICATED_PK` | Primary key retorna mas de una fila |
| 500 | `TERCEROS_FORMULARIO_REPOSITORY_ERROR` | Error controlado de persistencia |
| 500 | `TERCEROS_FORMULARIO_UNEXPECTED` | Excepcion inesperada sanitizada |

## Compatibilidad

No modifica rutas existentes de `PlantillaRadicado`. Es un endpoint aditivo.

## Actualizacion SCRUM-337

Desde SCRUM-337, el nodo `Permisos` del response se calcula desde claims JWT reales y usa el contrato `TerceroPermisosDto`.

| Flag | Claim backend |
|---|---|
| `PuedeAdicionar` | `ra.interna.tercero.adicionar` |
| `PuedeEditar` | `ra.interna.tercero.editar` |
| `PuedeEliminar` | `ra.interna.tercero.eliminar` |

El endpoint de formulario bloquea `modo=crear` sin permiso de adicionar y `modo=editar` sin permiso de editar. Ver detalle en `Docs/Radicacion/TercerosRemitentes/Core/SCRUM-337-contrato-permisos-tercero/`.

## Sanitizacion

Los errores publicos eliminan SQL, rutas fisicas, stack traces y secretos antes de retornar `message`.
