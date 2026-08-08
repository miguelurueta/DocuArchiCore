# Riesgos, compatibilidad y rollback

| Riesgo | Mitigacion | Riesgo residual |
|---|---|---|
| Esquema no provisionado en destino | Fail closed sin DDL; validar manualmente antes de desplegar. | No se emiten `ADM_*` hasta provisionar. |
| Alias incorrecto | Alias resuelto por backend y usado en `QueryOptions.DefaultAlias`. | El ambiente debe conservar su configuracion correcta. |
| Revocacion no inmediata | Nuevo login emite el conjunto actualizado. | JWT previo conserva permisos hasta expirar. |
| Regresion legacy | Composicion aditiva y pruebas de preservacion. | Riesgo controlado por pruebas de login. |
| Observabilidad sensible | Solo metadatos y conteos sanitizados. | La politica central de logging sigue aplicando. |

Rollback: revertir las piezas de SCRUM-362 deja el esquema BE-01 sin cambios y detiene la emision de `ADM_*`; no elimina asignaciones ni auditoria en base de datos. No hay migracion que revertir desde la aplicacion.
