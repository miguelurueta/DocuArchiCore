# Funciones

## TramiteController.SolicitaFechaLimiteRespuesta

- Ruta: `DocuArchi.Api/Controllers/Radicacion/Tramite/TramiteController.cs`
- Firma: `Task<ActionResult<AppResponses<FechaLimiteRespuestaDto>>> SolicitaFechaLimiteRespuesta(int idTipoTramite, DateTime? fechaBase = null)`
- Metodo HTTP: `GET`
- Ruta HTTP: `/api/tramite/tramites/solicitaFechaLimiteRespuesta`
- Responsabilidad: validar claim `defaulalias` y delegar al service.
- Parametros: `idTipoTramite` requerido, `fechaBase` opcional.
- Retorno: `AppResponses<FechaLimiteRespuestaDto>`.

## IFechaLimiteRespuestaService.SolicitaFechaLimiteRespuesta

- Ruta: `MiApp.Services/Service/Radicacion/Tramite/FechaLimiteRespuestaService.cs`
- Firma: `Task<AppResponses<FechaLimiteRespuestaDto>> SolicitaFechaLimiteRespuesta(int idTipoTramite, string defaultDbAlias, DateTime? fechaBase = null)`
- Responsabilidad: contrato de calculo de fecha limite por tramite.
- Parametros: tipo de tramite, alias de BD, fecha base opcional.
- Retorno: respuesta con fecha limite o `data=null` si no aplica.

## FechaLimiteRespuestaService.SolicitaFechaLimiteRespuesta

- Valida `idTipoTramite > 0`.
- Valida `defaultDbAlias`.
- Consulta plantilla default.
- Consulta `numero_dias_vence`.
- Consulta feriados activos.
- Calcula `startDate = (fechaBase ?? _todayProvider()).Date`.
- Calcula dias habiles desde el dia siguiente.
- Sanitiza errores inesperados.

