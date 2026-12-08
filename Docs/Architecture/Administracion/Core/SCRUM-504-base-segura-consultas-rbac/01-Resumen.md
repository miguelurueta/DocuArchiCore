# SCRUM-504 — Base segura y ocho consultas RBAC

Implementación local en cinco repositorios, coordinada desde Core. R01..R07/R16 usan el modelo adm_* existente y conservan login, claims y menú. Agrega contexto acreditado, capacidades, unidad transaccional y registro compartido para SCRUM-505/506. No implementa sus comandos.

Se conserva trazabilidad con [el plan previo](../SCRUM-PENDIENTE-plan-implementacion-rbac/README.md), [la exploración](../SCRUM-PENDIENTE-plan-implementacion-rbac/EXPLORACION-EXHAUSTIVA-RBAC.md) y [el SQL histórico BE-04](../SCRUM-PENDIENTE-api-permisos-perfil/README.md). Esta carpeta contiene exclusivamente cambios y evidencia SCRUM-504.

El provisionamiento es manual y el catálogo de ámbitos no tiene fallback: ausencia de acreditación produce 503 para quien ya presenta la capacidad requerida. No se modificaron configuraciones privadas ni se escribieron bases reales. No se publica/mergea automáticamente.

Aceptación local y límites se describen en 05-Pruebas.md. MySQL 5.1 y login real permanecen separados del fixture sintético; no se certifican por compilación ni por prompt-review.
