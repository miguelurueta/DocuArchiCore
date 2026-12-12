# Contratos HTTP

Prefijo /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/permisos/{permisoCodigo}.

| Operación | Método y sufijo | Capacidad |
| --- | --- | --- |
| R10 asignar/reactivar | POST /asignar | ADM_RBAC_ASIGNAR |
| R11 revocar | POST /revocar | ADM_RBAC_REVOCAR |

Idempotency-Key: UUID D no cero, normalizado por Guid a minúsculas para almacenamiento. Cuerpo cerrado: {"motivo":"Cambio autorizado","estadoEsperado":"ausente"}. Motivo Trim 1..250 latin1; estados exactos ausente/activo/inactivo. Perfil 1..80 y permiso 1..120, A-Z inicial y A-Z/0-9/underscore; no se renombran registros históricos. Query y cabeceras de identidad/ámbito se rechazan.

200 incluso no-op/replay: AppResponses success=true, message=OK, data con PerfilCodigo, PermisoCodigo, EstadoAnterior, EstadoActual, CambioAplicado, UsuariosAfectados y RequiereNuevoLogin; meta.Status=success y meta.RequestId actual. No se agrega Reproducido al contrato de siete campos. El evento conserva su requestId original.

| HTTP | Code/message |
| --- | --- |
| 400 | RBAC_SOLICITUD_INVALIDA |
| 401 | RBAC_NO_AUTENTICADO en la frontera administrativa existente |
| 403 | RBAC_OPERACION_NO_AUTORIZADA o RBAC_DELEGACION_NO_PERMITIDA |
| 404 | RBAC_RECURSO_NO_ENCONTRADO |
| 409 | RBAC_ESTADO_EN_CONFLICTO |
| 503 | RBAC_DEPENDENCIA_NO_DISPONIBLE; incertidumbre de commit conserva RBAC_RESULTADO_INCIERTO compartido |
| 500 | RBAC_OPERACION_FALLIDA |

El error conserva AppResponses, errors[].Code/UserMessage y meta.RequestId/Metadata.Stage/Operation/TechnicalCode/TechnicalDetail seguros en Production. Causa privada y secundaria se preservan internamente; no se exponen SQL, stack, secretos ni motivo. No se reemplazan globalmente challenge ni consumidores existentes.

UsuariosAfectados cuenta miembros con asignación activa, incluso cuando conservan otra vía del permiso; no equivale a sesiones invalidadas. RequiereNuevoLogin señala que cambió la relación. EstadoEsperado no es una revisión completa/ABA. La misma key se reusa tras respuesta perdida; no reintentar automáticamente con una key nueva.
