# Revision arquitectonica - 2026-09-10

Alcance: servicio de despacho, fabrica de idempotencia, persistencia de tres entidades, contrato de cola, DI optativa y pruebas. Se revisaron responsabilidades por repo, transaccion/rollback, replay/concurrencia, limites, errores sanitizados y compatibilidad del servicio anterior.

Evidencia: compilacion API completa 0 errores; 43/43 pruebas aprobadas incluyendo MySQL 8.0.45 real. Inventario E2E sin cobertura especifica. No se requiere cambio de DTO o esquema para PartialSuccess/huella de contenido.

## Hallazgos abiertos

| Gravedad | Codigo | Hallazgo | Condicion de cierre |
|---|---|---|---|
| BLOCKER | EMAIL05_IMPLEMENTATION_PENDING | Solo existe IServicioColaCorreo; falta publicador real. | Implementar EMAIL-05 e integrar DI/configuracion del broker. |
| BLOCKER | OUTBOX_RECOVERY_E2E_PENDING | No existe recuperacion comprobada para commit sin publicacion confirmada. | Acordar e implementar recuperacion EMAIL-05/06 y ejecutar escenario de fallo/reintento real. |
| MAJOR | REMOTE_DEPENDENCIES_PENDING | Plan local reconciliado; no hay PR/SHA remotos de los cambios satelite. | Publicar y verificar Repository -> Services -> API -> Core con evidencia inmutable antes de integrar. |

La prueba `DocumentationDiagramsContractTests` valida los cuatro diagramas requeridos y sus referencias estructurales contra las asambleas compiladas. Resultado actual: 1 aprobada. Esta evidencia no elimina los bloqueos de broker ni de recuperacion E2E.

Decision: **blocked para publicacion/aceptacion integral**. Las pruebas del contrato con mocks y la activacion deshabilitada por defecto permiten preparar codigo sin afirmar disponibilidad de broker. No aprobar como passed ni cerrar Jira mientras falten los escenarios reales requeridos.

La evidencia machine-readable architecture-review.json debe identificar el commit del coordinador y los commits satelite revisados. Un commit posterior dedicado a esa evidencia no representa una nueva implementacion.
