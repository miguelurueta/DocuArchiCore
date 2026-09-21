# Observabilidad

Los logs estructurados correlacionan `requestId`, usuario, contexto solicitado/resuelto, fuente, alias, fase, duracion, estado y filas. No registran tokens, credenciales ni payloads completos.

Las excepciones conservan stack y mensaje solo en logging interno. La respuesta publica usa el catalogo de Tipologias y el `requestId`, sin SQL ni mensajes crudos del provider.
