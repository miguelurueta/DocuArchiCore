# Cambios técnicos

ConstruirSolicitudRespuesta resuelve una sola vez el destinatario mediante GetRemitDestInternoId y utiliza ese valor para ID_REMIT_DEST_INT y para el propietario. Prioriza la columna física id_usuario_gestion_propietario; conserva ID_USER como alias de compatibilidad cuando aquella no existe. No utiliza al actor del alta como responsable. Se conservan área y datos documentales, INSERT parametrizado y transacción de RegistrarRadicacionEntranteRepository.

La firma idUsuarioGestion se conserva por compatibilidad; Q07 recibe al autor y lo registra mediante RegistroLogRespuestalBuilder, sin modificar ese escritor. No cambia Program, endpoints, DTO ni reglas HTTP de error. La autorización de Preparación sigue usando responsable, permiso, identidad, empresa, área y asignación Workflow; no prioriza propietario.
