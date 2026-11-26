# Riesgos y compatibilidad

- Estas entregas backend no implementan React. El consumidor debe preparar handlers explícitos antes de solicitar `DocumentActionsVersion=2`; ausente/1 conserva el menú anterior. No inferir despliegue/uso UI a partir de la documentación.
- Sólo `documentsOnly` tiene semántica probada; otros scopes retornan 422.
- `CanDelete=false` observado en los fixtures reales indica que las restricciones funcionaron fail-closed; no demuestra un caso real eliminable.
- DELETE, auditoría y compensación no fueron ejecutados porque no hubo fixture desechable creado por la prueba.
- CONSULTA conserva lectura/tabla directa y compatibilidad del menú anterior; en versión 2 ofrece solo versiones y publica `meta.ResponseVersion="2.0"`. El recorrido compatible del listado identifica `1.0`. Su resolución Workflow previa de bandeja no es intercambiable con Gestión de Respuesta operacional.
- La autorización de Radicación utiliza el claim específico `IdUsuarioRadicador`, no `usuarioid` de gestión.
- La autorización Workflow usa exclusivamente la tarea vigente (`estados_tarea_workflow` y `DAT_ADIC_TAR{ruta}`) y la identidad efectiva obtenida desde `usuarioid`. `wf_gestion_tarea_usuario` es historial y no concede acceso.
- El paquete `Microsoft.OpenApi 2.3.0` genera una advertencia NU1903 preexistente de vulnerabilidad alta y requiere actualización separada.

PR/DA/MIG disponen de resolutores, no de nuevos escritores. El PATCH WF/RA y el catálogo del DELETE no se amplían por inferencia. Conservar IDs unsigned PR/MIG como string y la clave compuesta de Producción. La dependencia H03 de reemplazo y los handlers pendientes siguen en [traspaso SCRUM-503](../SCRUM-503-listado-documental-permisos-acciones/22-Prompt-Integracion-Frontend.md).

Una incidencia de la integración del menú puede desactivar el opt-in v2 del consumidor sin retirar el endpoint original SCRUM-405. Revertir código multirrepo requiere un plan sobre los commits reales; no ejecutar automáticamente el rollback histórico de eliminación del controller. Mantener Consulta y no conceder capacidades localmente. [SQL y rollback](10-SQL-Y-Rollback.md).
