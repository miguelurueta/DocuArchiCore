# SCRUM-402 Editar expediente

SCRUM: SCRUM-402
Modulo: Gestion Documental / Expedientes
Objetivo: exponer el modelo de edicion y la actualizacion backend de un expediente existente preservando permisos, propiedad, estado, auto-registro, clasificacion archivistica, retencion, log funcional y errores sanitizados.

Repos impactados:
- DocuArchi.Api
- MiApp.DTOs
- MiApp.Services
- MiApp.Repository

Endpoints:
- GET `/api/gestion-expedientes/{idExpediente}/edit-model`
- PUT `/api/gestion-expedientes/{idExpediente}`

Reglas preservadas desde legacy:
- `GA_EDITA_EXPEDIENTES` permite editar; `GA_MANAGER_GESTION` actua como rol administrador.
- Expedientes creados por auto-registro quedan bloqueados.
- Expedientes de produccion documental publicados para otro usuario quedan bloqueados.
- La clasificacion, fechas e instrumento recalculan retencion.
- La escritura es transaccional y registra `ra_log_expediente`.
- El body no puede actualizar `IdExpediente` ni `CodigoUnico`.

Riesgos residuales:
- La concurrencia usa `fecha_registro` como `rowVersion` compatible con el esquema actual, no un timestamp nativo de base de datos.
- La edicion se autoriza exclusivamente cuando `ESTADO_EXPEDIENTE = 1`; `ESTADO_ARCHIVO_EXPEDIENTE` representa archivo fisico y no autoriza la operacion.
- El organigrama se deriva desde `CODIGO_AREA_TRD`; una relacion ausente o ambigua falla de forma controlada.
- `idResponsable = null` conserva el responsable historico y no significa eliminarlo.
- `rowVersion` es obligatorio, opaco y participa en el mismo `UPDATE` que modifica el expediente.
