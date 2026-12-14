# Modulo Email del backend

Mapa de referencia actualizado el 2026-12-10. La [auditoria integral](SCRUM-248-proveedor-certimail/12-Auditoria-Integral-Email.md) relaciona Git, Jira, dependencias, pruebas y pendientes. La [correccion documental](SCRUM-248-proveedor-certimail/14-Correccion-Validadores-Documentales.md) supera los 13 fallos anteriores: 337 pruebas correctas, cero fallidas y cinco omitidas. CI y reconstruccion final siguen pendientes de verificacion; el bloqueo financiero documentado corresponde a la auditoria anterior. No considerar terminada la integracion Certimail.

| Etapa | Documentacion | Estado actual comprobado |
|---|---|---|
| Servicio y transaccion | [SCRUM-242](SCRUM-242-servicio-despacho-correo/11-Cierre-Y-Trazabilidad.md) | Jira Finalizado; codigo integrado con 245 y cierre #755. |
| Entrada HTTP | [SCRUM-244](SCRUM-244-controlador-correo/01-Resumen.md) | Jira Finalizado; #715 mergeado. |
| Cola y remitente empresarial | [SCRUM-245](SCRUM-245-mensaje-cola/01-Resumen.md) | Jira Finalizado; #752 y repositorios satelite integrados. |
| Worker, Outbox y adjuntos | [SCRUM-246](SCRUM-246-worker-procesamiento-asincrono/01-Resumen.md) | Jira Finalizado; #756 integrado. Textos 28/41 son historicos. Herramientas recuperadas en #794, aun borrador. |
| Proveedor ACS reforzado | [SCRUM-247](SCRUM-247-proveedor-azure-acs/11-Publicacion-Y-Cierre.md) | Jira Finalizado; #787 y satelites integrados. |
| Correo certificado | [SCRUM-248](SCRUM-248-proveedor-certimail/00-Alcance.md) | Jira En revision; #793/#231 borradores; 33/46 tareas; contrato ausente y proveedor bloqueado. |

Recorrido normal: API → servicio de despacho → Outbox, reserva y estado → publicador Service Bus → consumidor/Worker → resolver → ACS. La preparacion local de evidencias de 248 todavia no esta conectada al Worker. El acuse PDF/XML no esta implementado por tener campos reservados en el modelo.

Prioridades: verificar/restablecer CI, conciliar estados historicos y relaciones Jira, revisar herramientas manuales y completar contrato/integracion Certimail. Los commits historicos conservados no deben aplicarse sobre la version moderna sin revisar sus diferencias. Detalle y evidencias en la auditoria.

Preparacion actual: [tres puntos verificados](SCRUM-248-proveedor-certimail/18-Resultado-De-Preparacion-Y-Revision.md). La copia Git limpia reproduce las referencias y valida 247/248; se revisaron escritores y condiciones de tareas. La unicidad global, el transporte y la integracion Certimail siguen pendientes. Los estados Jira historicos conservan la fecha de la consulta anterior.
