# SCRUM-508 ? Fallas y mensajes de error

Resultado de la validaci?n controlada: 35/35 (HTTP 30/30 y Repository 5/5). Incluye un fallo real de MySQL 5.1.37 en un esquema temporal propio, eliminado al terminar. No se provocaron fallos de infraestructura en docuarchi.

`message` y `errors[].Code` contienen el c?digo estable; `errors[].UserMessage` contiene el mensaje de usuario.

| HTTP | C?digo | Mensaje exacto | Fallas cubiertas |
|---|---|---|---|
| 400 | SIDEBAR_PREFERENCE_INVALID | La solicitud de preferencias no es válida. | JSON mal formado, cuerpo vac?o/null/array; campos omitidos, repetidos o adicionales; tipos incorrectos; revisi?n negativa/fuera de Int32; color/patr?n fuera del cat?logo; query o cuerpo GET no permitidos. |
| 401 | SIDEBAR_PREFERENCE_UNAUTHORIZED | Debe autenticarse para consultar o guardar sus preferencias. | Token ausente, inv?lido o expirado. |
| 403 | SIDEBAR_PREFERENCE_FORBIDDEN | No se pudo acreditar acceso vigente a sus preferencias. | Identidad o claims inconsistentes; token de recuperaci?n; empresa/m?dulo/alias no acreditados; v?nculo inexistente; usuario inactivo o con acceso vencido. |
| 409 | SIDEBAR_PREFERENCE_CONFLICT | La preferencia cambió. Consulte su estado antes de guardar de nuevo. | Revisi?n obsoleta, colisi?n de guardados o m?ximo de revisiones alcanzado. |
| 500 | SIDEBAR_PREFERENCE_ERROR | No se pudo completar la operación. Consulte el estado antes de repetir un guardado. | Objeto SQL ausente, acceso SQL denegado, resultado de persistencia no acreditado o fallo interno/confirmaci?n incierta seg?n su causa. |
| 503 | SIDEBAR_PREFERENCE_UNAVAILABLE | La dependencia no está disponible. Consulte el estado antes de repetir un guardado. | Timeout, conexi?n no disponible o fallo de bloqueo transaccional. |

El l?mite de revisi?n conserva HTTP 409 y SIDEBAR_PREFERENCE_CONFLICT, con este texto espec?fico: Se alcanz? el m?ximo de versiones de esta preferencia; no repita el guardado autom?ticamente.

Las pruebas controladas verifican el sobre JSON, no-store, correlaci?n, causas conocidas/desconocidas, sanitizaci?n y ausencia de detalles privados. Las pruebas de repositorio cubren fallo con/sin causa, secundarios, rollback y commit incierto.

El E2E previo sobre cuentas existentes confirm? 400 (selector usuarioId en el body), 409 por revisi?n obsoleta y 409 en concurrencia. Los casos 403/500/503 de este informe son controlados; no representan un incidente provocado sobre esas cuentas.

En los errores 400 actuales el mensaje es com?n: el contrato no devuelve un mensaje espec?fico por campo y Field puede ser null.

Para fallos t?cnicos, meta.Metadata puede incluir TechnicalCode, Stage, Operation, CommitAttempted, CommitConfirmed y RollbackFailed seg?n la causa disponible. No se debe interpretar un error HTTP como garant?a de que una escritura no se confirm?.

Evidencia: [resumen](resumen.json), [HTTP](errores-http-production.trx), [Repository candidata](errores-persistencia-candidata.trx), [cat?logo extra?do del c?digo](catalogo-verificado.json).
