# Aplicabilidad de tareas SCRUM-248

Fecha: 2026-12-10. Alcance aprobado: backend, sin endpoint nuevo, sin contrato DTO/HTTP paralelo, sin modelos nuevos previstos, sin otro Worker. El proveedor permanece bloqueado.

| Tarea | Decision y fundamento |
|---|---|
| 1.3 | No aplica al alcance aprobado: se reutilizan los modelos y el DDL real ya inspeccionado; si el contrato exige otra estructura, reabrir esta tarea antes de implementarla. |
| 4.1 | No aplica: no se crean ni modifican endpoints; se reutiliza ControladorCorreo y el flujo existente. |
| 4.2 | No aplica: se conservan DTO y contratos HTTP/cola publicados; no hay DTO paralelo para Certimail. |
| 4.3 | No aplica al alcance aprobado: se reutiliza RaEmailEvidenciaCertificada y Outbox; cambios futuros de esquema/modelo requieren reabrir esta tarea con contrato verificado. |
| 4.7 | No aplica: no se modifica API ni su contrato de errores. apiErrorReview conserva scope=not_applicable y motivo; no se declara conformidad de APIs nuevas. |
| 5.2 | No aplica como FIX productivo: se desarrolla una capacidad interna sobre el componente existente. Su documentacion previa fue contrastada y enlazada; las correcciones documentales quedan en la carpeta propia 248. |
| 5.3 | No aplica la parte API/frontend: backend sin endpoints nuevos. Requerimientos, casos de uso y diagramas internos existentes siguen obligatorios; el cierre documental final permanece en 5.5. |
| 6.3 | No aplica la condicion HTTP/DTO/JSON: no cambia ese contrato. Las pruebas del contrato externo Certimail y del transporte siguen pendientes; no se dan por ejecutadas. |
| 7.3 | Declaracion verificada: apiErrorReview.scope=not_applicable, sin cambio de API/errores HTTP. La aprobacion arquitectonica global sigue pendiente. |

Se mantienen 4.6 y 6.4: el transporte podria requerir cliente/opciones y registro modular DI; no puede descartarse sin contrato. 4.4/4.5, 5.5 y 7/8 conservan su trabajo real pendiente. Si el contrato obliga nuevos modelos/columnas, reabrir 1.3 y 4.3 con esquema verificado antes de programar. Los estados no aplica se marcan [x] porque la plantilla OpenSpec usa casillas binarias, con justificacion explicita; no se cuenta una implementacion inexistente.
