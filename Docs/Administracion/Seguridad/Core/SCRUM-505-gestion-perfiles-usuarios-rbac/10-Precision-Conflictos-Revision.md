# Precision de conflictos de estado y revision de impacto

El rechazo 409 de R14 con estado/huella anteriores devolvia un mensaje generico. Se mantiene HTTP 409, message/errors[].Code=RBAC_ESTADO_EN_CONFLICTO, Stage=concurrencia y Operation=comparar_revision. Se precisa UserMessage y el diagnostico solo con causa acreditada, sin alterar el replay, las guardas o la transaccion.

| Causa acreditada | TechnicalCode | Mensaje funcional |
|---|---|---|
| Estado esperado distinto del vigente | RBAC_ESTADO_ESPERADO_DESACTUALIZADO | Indica los estados canonicos actual/esperado del perfil o asignacion y pide volver a consultar/revisar impacto |
| Estado coincide, pero huella recibida distinta de la vigente | RBAC_REVISION_IMPACTO_DESACTUALIZADA | La información usada para revisar el impacto cambió. Vuelva a consultar el perfil y revise el impacto antes de confirmar. |

En el caso visible del perfil 9, actual=activo y esperado=inactivo: «El perfil está activo, pero se esperaba inactivo. Vuelva a consultar el perfil y revise el impacto antes de confirmar.» El detalle tecnico conserva los estados, sin nombres, personas, SQL, hashes o motivos privados. Un cambio de huella no implica que necesariamente cambie el numero de usuarios afectados: indica que cambio informacion cubierta por la revision.

Repository compara primero estado y despues huella. Usa Exception.Data exclusivamente interna con claves cerradas rbac.conflict.reason/resource/expected/actual para transportar la causa sin agregar columnas ni cambiar DTO/firmas. Services exige contexto y valores canonicos antes de proyectarlos; la Data no se serializa. Contexto ausente/desconocido no inventa una causa. El resultado incierto conserva prioridad 503 y su reconciliacion; el replay se resuelve antes del callback, por lo que una clave original valida reproduce su exito y no se rechaza por una huella consumida. Una activacion con estado/huella actuales puede ser no-op 200.

Pruebas: 130/130 correctas, 16/16 APIs TCP; nueve contratos HTTP con host Production y contexto desconocido/no canonico/commit incierto, y MySQL aislado que distingue cada causa por separado en las cuatro operaciones afectadas. Se preservan el 409 de codigo existente y el conflicto de idempotencia. El mensaje de metadatos de R13 (7.9) y las declaraciones Swagger (7.7) siguen pendientes; no se certifica el cierre global.

Aplican [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Evidencia por requisito y por miembro en architecture-review.json. Revisar dos metodos modificados de Repository/Services, mantener su XML y reflejar commits reales. AGENTS del coordinador no se hereda a los hermanos: usar TRASPASO-REPOS.md. No cambiar React ni CI.
