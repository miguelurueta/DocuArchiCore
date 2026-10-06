# SCRUM-390 — Riesgos y compatibilidad

## Rollback

Retirar la llamada `AddWorkflowTerminar`, el controller y los registros deshabilita el endpoint sin tocar datos. No hay migraciones ni escrituras que revertir.

- Autenticación: `DocuArchiCore` no registra hoy `AddAuthentication`/`UseAuthentication`; el endpoint sólo es utilizable donde el host o proxy integre un principal y esquema compatibles. No se inventó un proveedor en este ticket.
- Identidad: se exige una fila única y valores positivos; datos ambiguos producen 409.
- Tabla dinámica: `DAT_ADIC_TAR{RouteName}` se deriva de metadato persistido y pasa por allowlist de identificador; no proviene del HTTP.
- Cancelación: `IDapperCrudEngine.GetAllAsync` no recibe token en su firma; el repositorio lo comprueba antes y después de la lectura, por lo que no puede cancelar el comando SQL ya iniciado.
- Consistencia: son lecturas separadas sin snapshot transaccional; un cambio concurrente puede volver obsoleto el preview. `tokenVersion` permite detectar versión en una operación futura, que no está incluida.
- Compatibilidad: no se cambia lógica de terminación ni contrato legacy; no se garantiza equivalencia con WebForms/Session.

Pendiente de validación: E2E live Ruta y Flujo, 401 del middleware real, prueba concurrente contra base de datos y verificación operacional de cero escrituras con snapshots antes/después.
