# Riesgos y compatibilidad

## Riesgos y compatibilidad

- Defaults ambiguos permanecen `null`; elegir arbitrariamente generaría expedientes inválidos.
- La falta de candidato real “solo serie no pública” impide declarar esa rama E2E aunque Repository la cubre.
- La consulta autocomplete usa índices existentes y no agrega DDL; vigilar p95 con crecimiento de datos.
- El POST protege contra estado frontend obsoleto y concurrencia del consecutivo.
- No se modifican rutas existentes, esquema ni históricos. El modo global de instrumentos se conserva.
- `idResponsable` se elimina sin adaptador porque no existen consumidores vigentes; responsable queda como snapshot textual opcional.

## Rollback

Cada PR satélite puede revertirse en orden inverso: API → Services → Repository → DTOs. No existe migración DDL ni transformación de datos que deshacer. Ante una falla transaccional del POST, Repository ejecuta rollback y el servicio compensa el XML; para despliegue, no mezclar una API nueva con contratos satélite anteriores.
