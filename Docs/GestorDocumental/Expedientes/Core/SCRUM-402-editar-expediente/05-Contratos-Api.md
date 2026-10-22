# Contratos API

## GET edit-model

Metodo: `GET`
Ruta: `/api/gestion-expedientes/{idExpediente}/edit-model`
Autenticacion: Bearer, `[Authorize]`
Response: `AppResponses<ExpedienteEditModelDto>`

Claims y permisos: el controller toma `defaulalias` del principal autenticado; services resuelven `usuarioId` mediante el contexto confiable y exigen `GA_EDITA_EXPEDIENTES` o `GA_MANAGER_GESTION`. Ninguno se acepta desde query/body.

Incluye:
- `expediente`
- `capabilities`
- catalogos de tipo expediente, tipo unidad documental, unidades conservacion, fondos, ciclos, organigramas, areas iniciales e instrumentos iniciales

En `expediente`, SCRUM-423 agrega de forma nullable `identificacionResponsable`. `nombreResponsable` e `identificacionResponsable` son valores persistidos; si el responsable histórico ya no puede resolverse, `idResponsable` puede ser `null` sin borrar esos textos. El DTO del detalle general no incorpora este campo.

Cada elemento exitoso de `ciclos` contiene cinco campos válidos: `idCiclo > 0`, `nombreCiclo` no vacío, `idInstrumento > 0`, `idTipoInstrumento > 0` y `tipoInstrumento` no vacío. Su identidad contextual es `(idInstrumento, idCiclo)`. El servicio valida que la pareja persistida del expediente exista en el catálogo visible; no confunde `idCiclo` con `idTipoInstrumento`.

Errores:
- `EXPEDIENTE_EDIT_REQUEST_INVALID`
- `EXPEDIENTE_EDIT_NOT_FOUND`
- `EXPEDIENTE_EDIT_FORBIDDEN`
- `EXPEDIENTE_EDIT_AUTOREG_BLOCKED`
- `EXPEDIENTE_EDIT_INSTRUMENT_NOT_FOUND`
- `EXPEDIENTE_EDIT_REFERENCE_INVALID`
- `EXPEDIENTE_EDIT_ORGANIZATION_INVALID` (HTTP 422)
- `EXPEDIENTE_EDIT_FAILED`

## PUT editar expediente

Metodo: `PUT`
Ruta: `/api/gestion-expedientes/{idExpediente}`
Autenticacion: Bearer, `[Authorize]`
Request: `EditarExpedienteRequestDto`
Response: `AppResponses<EditarExpedienteResponseDto>`

Campos editables:
- `nombreExpediente`
- `aliasExpediente`
- `idTipoExpediente`
- `idTipoUnidadDocumental`
- `idInstrumento`
- `idCiclo`
- `idFondo`
- `idOrganigrama`
- `idArea`
- `idSerie`
- `idSubSerie`
- `fechaExtremaInicial`
- `fechaExtremaFinal`
- `numeroFolios`
- `idResponsable`
- `idUnidadConservacion`
- `rowVersion`

`rowVersion` es obligatorio y opaco. El frontend debe reenviar exactamente el valor recibido en `edit-model`; no debe interpretarlo ni fabricarlo. Un valor ausente o mal formado produce HTTP 400. Una version vencida produce HTTP 409 y obliga a recargar el modelo.

`idResponsable = null` conserva nombre e identificacion persistidos. Solo un ID positivo solicita reemplazo; la eliminacion explicita no forma parte de este contrato.

Campos no aceptados desde body:
- `idExpediente`
- `codigoUnico`

Codigos funcionales principales:
- `EXPEDIENTE_EDIT_FORBIDDEN`
- `EXPEDIENTE_EDIT_NOT_FOUND`
- `EXPEDIENTE_EDIT_AUTOREG_BLOCKED`
- `EXPEDIENTE_EDIT_STATE_BLOCKED`
- `EXPEDIENTE_EDIT_OWNER_BLOCKED`
- `EXPEDIENTE_EDIT_CONCURRENCY`
- `EXPEDIENTE_EDIT_ROW_VERSION_REQUIRED`
- `EXPEDIENTE_EDIT_ROW_VERSION_INVALID`
- `EXPEDIENTE_EDIT_ORGANIZATION_INVALID`
- `EXPEDIENTE_EDIT_RETENTION_NOT_CONFIGURED`
- `EXPEDIENTE_EDIT_REFERENCE_INVALID`
- `EXPEDIENTE_EDIT_RESPONSIBLE_INVALID` (HTTP 422)

OpenAPI declara para `edit-model` 200, 400, 403, 404, 409, 422 y 500. Para PUT declara, entre otros, 400 para `rowVersion` ausente/mal formado, 409 para versión vencida y 422 para responsable positivo no resoluble. Todos conservan `AppResponses<T>`, `meta.RequestId`, `Code` y `UserMessage` sanitizado.

## Codigos HTTP

| HTTP | Uso |
|---|---|
| 200 | Modelo o actualización exitosa |
| 400 | Ruta/body o `rowVersion` inválido |
| 403 | Permiso, scope o propiedad denegados |
| 404 | Expediente/instrumento no disponible |
| 409 | Estado, autorregistro, propietario o concurrencia |
| 422 | Organización, retención, referencia o responsable inválido |
| 500 | Falla inesperada sanitizada |

## Sanitizacion

Los errores públicos incluyen código, `UserMessage` y `meta.RequestId`; nunca incluyen `ex.Message`, stack trace, SQL, ruta física, alias, token, claim completo ni connection string.

Compatibilidad: `identificacionResponsable` es aditivo y exclusivo de `edit-model`; no se retiran campos, no se cambia el wrapper ni se modifica el contrato general de detalle, creación o ciclos.


## Actualización SCRUM-429

La lectura completa del GET, las fuentes/null del DTO y el diagnóstico aditivo se documentan separadamente en [SCRUM-429](../SCRUM-429-expediente-actualizar-detalle/05-Contratos-Api.md). El tipo lee la FK RA y la versión lee fecha_registro (null si ausente). El algoritmo reside en Repository/ExpedienteRowVersionTokenCodec; Services conserva la fachada ExpedienteRowVersionCodec. Detalle y edit-model reutilizan DISTINCT de organigramas positivos y solo aceptan un ID distinto. No cambian las políticas de edición/escritura. Esta nota no sustituye las evidencias históricas de este documento.
