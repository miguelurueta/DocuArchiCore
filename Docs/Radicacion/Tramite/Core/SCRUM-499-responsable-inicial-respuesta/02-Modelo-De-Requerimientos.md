# Requerimientos

## UC-ALTA-01

Actores: A autenticado realiza el alta para B destinatario validado.
Precondiciones: solicitud canónica validada por el servicio; identidad y destinatario resueltos; el trámite requiere una solicitud de respuesta.
Principal: construir campos con B en responsabilidad y propietario; Q06 inserta la respuesta y Q07 conserva a A en auditoría dentro de la transacción existente.
Alternativas: A igual a B conserva la igualdad; los aliases de campos existentes mantienen compatibilidad; la modalidad sin respuesta conserva la decisión de política previa.
Errores: se conserva la propagación y traducción de errores existentes del alta; el builder no añade un código HTTP nuevo.
Resultados: responsabilidad B y propietario B, área del destinatario preservada y autor A en auditoría; sin actualización de datos históricos.

Firma contrastada:

`ConstruirSolicitudRespuesta(request: MiApp.DTOs.DTOs.Radicacion.Tramite.RegistrarRadicacionEntranteRequestDto, parametrosBackendResult: MiApp.DTOs.DTOs.Radicacion.Tramite.ParametrosRadicadosDto, idUsuarioRadicador: int, idUsuarioGestion: int, idRadicadoPlantilla: int, radicadoTexto: string): MiApp.Repository.Repositorio.Radicador.Tramite.RegistroSolicitudRespuestaBuildResult`
