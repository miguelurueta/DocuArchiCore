# Observabilidad

## SCRUM-391

El log de éxito agrega únicamente `referenciasEspecialesCount` junto con `requestId`, tipo, modo, conteos y duración. No debe contener texto del remitente/destinatario ni IDs técnicos. Los fallos de persistencia mantienen el manejo sanitizado existente.

El servicio registra eventos estructurados:

## Fase

Fases principales: `validacion`, `inicio`, `cargar_origen`, `cargar_destino`, `mapping`, `success`, `repository_error`, `unexpected_error`.

| Evento | Campos |
|---|---|
| Request invalido | `requestId`, `usuarioId`, `idPlantillaOrigen`, `idPlantillaDestino`, `tipoDestino`, `modo`, `radicadoOrigenHash`. |
| Inicio copia | `requestId`, `usuarioId`, `defaultDbAlias`, `idPlantillaOrigen`, `idPlantillaDestino`, `tipoDestino`, `modo`, `radicadoOrigenHash`. |
| Sin campos compatibles | `requestId`, plantillas, `camposNoMapeados`, `elapsedMs`. |
| Exito | `requestId`, plantillas, tipo, modo, `camposMapeadosCount`, `camposNoMapeadosCount`, `requiereConfirmacionSobrescritura`, `elapsedMs`. |
| Error repository/unexpected | `requestId`, `elapsedMs`, excepcion en log interno. |

Protecciones:

- El radicado se registra como hash SHA-256 corto.
- No se registran tokens, connection strings, SQL ni payload documental.
- Los errores publicos salen por `ConsultaPreviaRadicadoErrorResponseFactory`.
