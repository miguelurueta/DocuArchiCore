# Riesgos y compatibilidad

- El total paginado representa filas retornadas por la consulta actual; un conteo global dedicado queda como mejora futura.
- Capabilities se derivan del usuario autenticado; la granularidad final depende del catálogo RBAC vigente.
- Se preserva el endpoint legacy de PlantillaRadicado.
- No se exponen nombres defectuosos de columnas legacy ni contenido documental.
- La vulnerabilidad NU1903 de Microsoft.OpenApi es preexistente y queda fuera del alcance de SCRUM-394.

## Rollback
Revertir los PR satélite y retirar `AddGestionExpedientes`; el endpoint legacy continúa operativo y permite volver al flujo anterior.
# Riesgos de integración frontend

El modo libre de `AppInputTags` permanece habilitado por defecto para no afectar consumidores actuales. Expedientes debe activar explícitamente el modo estricto. La identidad se basa en `idExpediente`; usar `codigoUnico` como `value` produciría colisiones cuando existan códigos repetidos.
