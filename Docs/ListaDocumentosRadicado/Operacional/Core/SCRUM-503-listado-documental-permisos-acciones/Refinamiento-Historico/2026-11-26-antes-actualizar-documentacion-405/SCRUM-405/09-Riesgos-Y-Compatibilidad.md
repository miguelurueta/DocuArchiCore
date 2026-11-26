# Riesgos y compatibilidad

- React no se modificó: ningún consumidor UI usa todavía la API operacional por efecto de este cambio.
- Sólo `documentsOnly` tiene semántica probada; otros scopes retornan 422.
- `CanDelete=false` observado en los fixtures reales indica que las restricciones funcionaron fail-closed; no demuestra un caso real eliminable.
- DELETE, auditoría y compensación no fueron ejecutados porque no hubo fixture desechable creado por la prueba.
- CONSULTA conserva tabla directa y sus acciones históricas, pero no permite eliminación; su `meta.ResponseVersion` heredado puede ser nulo.
- La autorización de Radicación utiliza el claim específico `IdUsuarioRadicador`, no `usuarioid` de gestión.
- La autorización Workflow usa exclusivamente la tarea vigente (`estados_tarea_workflow` y `DAT_ADIC_TAR{ruta}`) y la identidad efectiva obtenida desde `usuarioid`. `wf_gestion_tarea_usuario` es historial y no concede acceso.
- El paquete `Microsoft.OpenApi 2.3.0` genera una advertencia NU1903 preexistente de vulnerabilidad alta y requiere actualización separada.

Rollback: retirar Controller/registro operacional y revertir la ampliación de contexto; la ruta CONSULTA debe permanecer fail-closed.
