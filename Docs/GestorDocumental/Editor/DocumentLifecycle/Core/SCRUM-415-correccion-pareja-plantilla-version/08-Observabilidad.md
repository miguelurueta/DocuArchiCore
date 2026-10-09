# Observabilidad

- Fase: `resolve-initial`, `full-save-create`, `resolve-existing` o validación previa.
- Log: estructurado y correlacionable por `requestId`; este cambio no agrega logging de contenido.
- `requestId` se conserva en `meta` y errores funcionales.
- No se registran HTML, JWT, connection strings ni SQL.
- Códigos relevantes: `GD_EDITOR_TEMPLATE_PAIR_INVALID`, `GD_EDITOR_TEMPLATE_RESOLUTION_INVALID`, `GD_EDITOR_UNEXPECTED_ERROR`.
- El reporte E2E redacta claves que contengan `token`, `password` o `connection`.
- La evidencia reproducible queda en `Tools/e2e-agent/reports/scrum-413-editor-document-lifecycle-live/` cuando se ejecuta localmente.
