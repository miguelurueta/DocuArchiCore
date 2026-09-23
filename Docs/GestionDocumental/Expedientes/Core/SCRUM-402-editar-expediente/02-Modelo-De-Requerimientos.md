# Modelo de requerimientos

Objetivo funcional: permitir que frontend cargue un formulario de edicion de expediente y envie una actualizacion valida sin mezclar consulta y escritura.

Actores:
- Usuario autenticado con permiso de gestion documental.
- Administrador de gestion documental.
- API DocuArchi.

Precondiciones:
- El usuario tiene claim `defaulalias`.
- El usuario tiene contexto de empresa y usuario gestion.
- El expediente existe.

Postcondiciones:
- El expediente queda actualizado en `expediente_archivo`.
- Se registra log en `ra_log_expediente`.
- No se regenera `CODIGO_UNICO`.

Reglas de negocio:
- Sin permiso `GA_EDITA_EXPEDIENTES` o `GA_MANAGER_GESTION`, la edicion falla.
- Auto-registro bloquea edicion.
- Estado no editable bloquea edicion.
- Propiedad legacy bloquea produccion documental de otro usuario salvo administrador.
- Cambio de instrumento, serie, subserie o fecha recalcula retencion.
- Referencias archivisticas deben existir y estar activas.

Fuera de alcance:
- Consumo de ASMX legacy.
- Uso de Session legacy.
- Regeneracion de codigo unico.
- Devolver XML o contenido documental.
