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

Errores:
- `EXPEDIENTE_EDIT_REQUEST_INVALID`
- `EXPEDIENTE_EDIT_NOT_FOUND`
- `EXPEDIENTE_EDIT_FORBIDDEN`
- `EXPEDIENTE_EDIT_AUTOREG_BLOCKED`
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
- `EXPEDIENTE_EDIT_RETENTION_NOT_CONFIGURED`
- `EXPEDIENTE_EDIT_REFERENCE_INVALID`
