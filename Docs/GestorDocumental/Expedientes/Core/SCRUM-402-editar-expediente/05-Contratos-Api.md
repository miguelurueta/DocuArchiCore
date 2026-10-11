# Contratos API

## GET edit-model

Metodo: `GET`
Ruta: `/api/gestion-expedientes/{idExpediente}/edit-model`
Autenticacion: Bearer, `[Authorize]`
Response: `AppResponses<ExpedienteEditModelDto>`

Incluye:
- `expediente`
- `capabilities`
- catalogos de tipo expediente, tipo unidad documental, unidades conservacion, fondos, ciclos, organigramas, areas iniciales e instrumentos iniciales

Cada elemento exitoso de `ciclos` contiene cinco campos válidos: `idCiclo > 0`, `nombreCiclo` no vacío, `idInstrumento > 0`, `idTipoInstrumento > 0` y `tipoInstrumento` no vacío. Su identidad contextual es `(idInstrumento, idCiclo)`. El servicio valida que la pareja persistida del expediente exista en el catálogo visible; no confunde `idCiclo` con `idTipoInstrumento`.

Errores:
- `EXPEDIENTE_EDIT_REQUEST_INVALID`
- `EXPEDIENTE_EDIT_NOT_FOUND`
- `EXPEDIENTE_EDIT_FORBIDDEN`
- `EXPEDIENTE_EDIT_AUTOREG_BLOCKED`
- `EXPEDIENTE_EDIT_INSTRUMENT_NOT_FOUND`
- `EXPEDIENTE_EDIT_REFERENCE_INVALID`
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
