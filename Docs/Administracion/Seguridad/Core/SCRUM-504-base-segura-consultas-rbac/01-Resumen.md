# SCRUM-504 — Base segura y ocho consultas RBAC

Implementación local en cinco repositorios, coordinada desde Core. R01..R07/R16 usan el modelo adm_* existente y conservan login, claims y menú. Agrega contexto acreditado, capacidades, unidad transaccional y registro compartido para SCRUM-505/506. No implementa sus comandos.

Se conserva trazabilidad con [el plan previo](../../../../Architecture/Administracion/Core/SCRUM-PENDIENTE-plan-implementacion-rbac/README.md), [la exploración](../../../../Architecture/Administracion/Core/SCRUM-PENDIENTE-plan-implementacion-rbac/EXPLORACION-EXHAUSTIVA-RBAC.md) y [el SQL histórico BE-04](../../../../Architecture/Administracion/Core/SCRUM-PENDIENTE-api-permisos-perfil/README.md). Esta carpeta contiene exclusivamente cambios y evidencia SCRUM-504.

El provisionamiento es manual y el catálogo de ámbitos no tiene fallback: ausencia de acreditación produce 503 para quien ya presenta la capacidad requerida. La configuración original se conservó; los perfiles privados dedicados y los lotes autorizados sobre la base local se describen en 10-Perfiles-E2E-Preparados.md. No se publica/mergea automáticamente.

Aceptación local y límites se describen en 05-Pruebas.md. Se verificaron 71 pasos con tres logins reales, revocación con JWT previo y doce pruebas de integración del proveedor actual sobre MySQL 5.1 en base sintética aislada. La evidencia runtime permanece separada de la validación documental y del prompt-review.
