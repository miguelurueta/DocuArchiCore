# Contratos API

## Autenticacion

Todos los endpoints requieren JWT valido, `[Authorize]`, claim `defaulalias` y al menos un permiso de terceros para catalogos.

## Formulario

`POST /api/PlantillaRadicado/terceros/formulario`

## Request

Formulario:

```json
{ "idScript": 794, "modo": "crear" }
```

Catalogos:

- `idScript`
- `idPais` para departamentos
- `idDepartamento` para municipios

Respuesta relevante:

```json
{
  "success": true,
  "data": {
    "idScript": 794,
    "ubicacion": {
      "habilitada": true,
      "camposRequeridos": ["Pais", "Departamento", "Ciudad"],
      "campos": [
        {
          "nombreCampoLegacy": "Pais",
          "nombreCanonico": "pais",
          "etiqueta": "Pais",
          "control": "select",
          "valorActual": "Colombia",
          "idValorActual": 1,
          "opciones": [{ "id": 1, "valor": "Colombia", "seleccionado": true }]
        }
      ]
    }
  }
}
```

Si la plantilla no habilita ubicacion, `ubicacion.habilitada = false` y no se devuelven opciones.

## Paises

`GET /api/PlantillaRadicado/terceros/ubicacion/paises?idScript=794`

Retorna `AppResponses<List<TerceroCampoOpcionDto>>`.

## Departamentos

`GET /api/PlantillaRadicado/terceros/ubicacion/departamentos?idScript=794&idPais=1`

Retorna departamentos filtrados por pais.

## Municipios

`GET /api/PlantillaRadicado/terceros/ubicacion/municipios?idScript=794&idDepartamento=5`

Retorna municipios filtrados por departamento.

## Codigos HTTP

- 200: respuesta exitosa.
- 400: validacion, claim, permisos o gate deshabilitado.
- 500: error repository/inesperado controlado.

## Codigos Funcionales

## Errores

- `TERCEROS_UBICACION_VALIDATION`
- `TERCEROS_UBICACION_CLAIM_REQUIRED`
- `TERCEROS_UBICACION_DISABLED`
- `TERCEROS_UBICACION_CAMPO_NO_CONFIGURADO`
- `TERCEROS_UBICACION_REPOSITORY_ERROR`
- `TERCEROS_UBICACION_UNEXPECTED`

## Compatibilidad

El contrato conserva nombres legacy mediante `nombreCampoLegacy` y evita que el frontend dependa de columnas fisicas.

## Sanitizacion

Los errores pasan por `TercerosPlantillaValidacionErrorResponseFactory`, que sanitiza rutas, SQL, trazas y secretos.
