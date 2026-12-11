# Precision de validaciones de comandos RBAC

El rechazo 400 de R09 omitiendo la clave o enviando Motivo vacio no explicaba el dato invalido. Se corrigen las seis operaciones que comparten el caso de uso y la fabrica existentes: asignar, revocar, crear, editar, activar y desactivar. El actor se acredita antes de validar; una validacion rechazada no llama al repositorio ni registra evento de comando.

| Causa acreditada | TechnicalCode | UserMessage |
|---|---|---|
| Clave ausente o vacia | RBAC_CLAVE_IDEMPOTENCIA_AUSENTE | Falta la clave de idempotencia. Envie el encabezado Idempotency-Key con un UUID valido para esta operacion. |
| UUID sin formato D o distinto de cero incumplido | RBAC_CLAVE_IDEMPOTENCIA_INVALIDA | La clave de idempotencia no es valida. Envie Idempotency-Key como UUID con guiones, distinto de cero. |
| Motivo nulo, vacio o solo espacios | RBAC_MOTIVO_OBLIGATORIO | El motivo es obligatorio. Escriba una explicacion de la operacion antes de confirmar. |
| Motivo mayor de 250 caracteres | RBAC_MOTIVO_DEMASIADO_LARGO | El motivo supera los 250 caracteres. Reduzca la explicacion y vuelva a confirmar. |
| Motivo no representable en latin1 o con NUL | RBAC_MOTIVO_CARACTERES_INVALIDOS | El motivo contiene caracteres que el sistema no admite. Quite simbolos no compatibles, como emojis, y caracteres nulos. |

La tabla resume el texto; las respuestas reales conservan tildes. No se cambian HTTP 400, message/errors[].Code=RBAC_SOLICITUD_INVALIDA, DTO/envelope, Stage=validacion ni Operation=validar_clave|validar_intencion. Field mantiene el comportamiento existente. Exception.Data transporta exclusivamente una categoria cerrada interna; no se serializa. La fabrica exige codigo, etapa y operacion conocidos y ausencia de causa de dependencia. Una categoria desconocida, contexto distinto o dato no textual no se reclasifica. La confirmacion incierta conserva prioridad 503 y su reconciliacion. El resto de validaciones mantiene fallback; esto no precisa todos los errores RBAC ni resuelve el conflicto de metadatos R13/7.9.

Los valores de motivo/clave no aparecen en respuesta ni logs. Se usan descripciones controladas antes de cualquier truncado. Los logs conservan requestId/stage/operation/errorCode/metaStatus/durationMs/usuarioId y se contrastan con el RequestId HTTP en Production. No hay SQL, campos nuevos, cambios React ni CI adicional. Los consumidores actuales conservan Code/HTTP y reciben mensajes mas utiles sin cambiar el significado de message. Las respuestas 409 ya precisadas se mantienen en regresion.

Validacion ejecutada: 198/198 pruebas y 16/16 APIs HTTP TCP contra fixture MySQL aislado (64 solicitudes); fixture eliminado. Sesenta casos recorren las seis acciones con cinco variantes de clave y cinco de motivo. Ocho prueban fallback, contexto incorrecto, dependencia y commit incierto. El historial anterior y sus mensajes genericos se conserva. La comprobacion visible del host primario actualizado y las filas/eventos del 136 se documenta al ejecutarse, sin atribuirla al fixture.

Aplican ERR-01..08, LEG-01..08 y DOC-01..08 enlazados en [traspaso](TRASPASO-REPOS.md). Evidencia por requisito, tres metodos modificados y hashes/commits en architecture-review.json; la aprobacion integral de SCRUM-505 permanece pendiente.

## Verificacion visible posterior al build

La entrega local de desarrollo quedo verificada el 2026-12-10T22:55:19.805Z con Debug completo; tambien paso Release con referencias faltantes como error. El host propio se actualizo y los siete errores reales pasaron (129 comprobaciones), sin cambios en vinculo ni auditoria del 136. [Evidencia real](evidencias/errores-revocacion-real-136-precisos.json). Se conservaron las primeras ejecuciones, incluida una expectativa afectada por codificacion del script. La tarea 7.11 queda completa; no cierra R13/7.9, Swagger/7.7 ni publicacion/reconstruccion final.
