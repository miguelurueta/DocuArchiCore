# Documento tecnico frontend

El frontend puede seguir enviando `tipoModuloRadicacion` como hasta ahora.

Regla importante:

- El frontend no gobierna si backend inserta en `ra_rad_estados_modulo_radicacion`.
- Backend decide con `tipo_doc_entrante.util_tipo_modulo_envio`.
- Si un tramite no entra al flujo esperado, se debe revisar la configuracion del tipo documental en backend/base de datos.

No se requiere cambio frontend para SCRUM-329.

No se debe intentar forzar soporte documental enviando `tipoModuloRadicacion = 2` si el tramite tiene `util_tipo_modulo_envio = 1`.
