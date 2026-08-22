# Observabilidad y riesgos

No se agrega observabilidad de API. La trazabilidad del cambio queda en el reporte local, la atestación remota y los PRs satélite.

## Riesgos residuales

- `Microsoft.OpenApi 2.3.0` emite la advertencia heredada `NU1903` por una vulnerabilidad alta conocida. No se modifica en este ticket porque actualizar una dependencia de negocio exige revisión separada y sus propios lock-file diffs.
- El PR final no debe fusionarse hasta que los tres PRs satélite estén integrados; de lo contrario el restore bloqueado del manifiesto final fallará o no cubrirá el grafo completo.
- Una fuente privada futura requiere autorización administrativa y una revisión de `NuGet.config`; este cambio no agrega feeds, secretos ni permisos.
