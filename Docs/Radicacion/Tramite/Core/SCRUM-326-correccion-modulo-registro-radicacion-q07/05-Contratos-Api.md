# Contratos API

## Endpoint

- Metodo: `POST`
- Ruta: `/api/radicacion/registrar-entrante?tipoModuloRadicacion=1`
- Controller: `DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionController.cs`
- Autenticacion: Bearer JWT, se conserva el contrato existente.
- Content-Type: `application/json`

## Request

No cambia. El frontend debe seguir enviando el contrato actual de `RegistrarRadicacionEntranteRequestDto`.

Campos relevantes para esta correccion:

```json
{
  "IdPlantilla": 67,
  "TipoPlantillaRadicado": {
    "IdTipoPlantillaRdicado": 2
  },
  "Tipo_tramite": {
    "tipo_doc_entrante": 23
  }
}
```

## Response

No cambia. Se mantiene `AppResponses<RegistrarRadicacionEntranteResponseDto>`.

## Contrato Backend Interno

- El service consulta `SolicitaConfiguracionPlantillaAsync(IdPlantilla, IdTipoPlantillaRdicado, defaultDbAlias)`.
- El service valida que `Descripcion_tipo_radicacion` exista.
- El repository recibe `moduloRegistro = RADICACION`.
- Q07 persiste `MODULO_REGISTRO = RADICACION`.

## Compatibilidad

No hay breaking change HTTP/JSON. No se agrega campo, query param ni header.

