# Riesgos y compatibilidad

## Riesgos y compatibilidad

- Defaults ambiguos permanecen `null`; elegir arbitrariamente generaría expedientes inválidos.
- La rama “solo serie no pública” requiere un fixture temporal porque el catálogo permanente no aporta el candidato; la prueba lo identifica, elimina por ID+marcador y exige cero filas residuales.
- La consulta autocomplete usa índices existentes y no agrega DDL; vigilar p95 con crecimiento de datos.
- El POST protege contra estado frontend obsoleto y concurrencia del consecutivo.
- No se modifican rutas existentes, esquema ni históricos. El modo global de instrumentos se conserva.
- `idResponsable` se elimina sin adaptador porque no existen consumidores vigentes; responsable queda como snapshot textual opcional.

## Rollback

Cada PR satélite puede revertirse en orden inverso: API → Services → Repository → DTOs. No existe migración DDL ni transformación de datos que deshacer. Ante una falla transaccional del POST, Repository ejecuta rollback y el servicio compensa el XML; para despliegue, no mezclar una API nueva con contratos satélite anteriores.
