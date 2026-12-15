# jira-scrum-508 Specification

## Purpose
TBD - created by archiving change scrum-508-prompt-arquitect-nico-preferencias-perso. Update Purpose after archive.
## Requirements
### Requirement: Entrega integrada y trazable de SCRUM-508

La entrega de SCRUM-508 MUST conservar el contrato funcional definido en account-sidebar-preferences y vincular los siete commits backend a evidencia propia de compilación, pruebas y revisión. La orquestación MUST mantener pendientes los pasos de publicación o cierre que no se hayan ejecutado. Esta capacidad describe trazabilidad de entrega; no añade endpoints ni reemplaza RQ-01 a RQ-18.

#### Scenario: Verificación del motor objetivo
- **WHEN** se acredita la persistencia de preferencias en el motor objetivo
- **THEN** las pruebas usan esquemas temporales autorizados, datos sintéticos y limpieza confirmada sin modificar la base operativa

#### Scenario: Integración antes de cierre
- **WHEN** se solicita cerrar la entrega funcional de SCRUM-508
- **THEN** el manifiesto identifica siete commits y existe evidencia vigente de reconstrucción, revisión y entrega local para esa unidad

#### Scenario: E2E adicional autorizado sobre datos existentes
- **WHEN** el usuario instala la tabla operativa y autoriza el recorrido con sus cuentas existentes
- **THEN** se conservan entradas y salidas HTTP reales, lecturas SQL antes/después y revisiones persistidas, diferenciando esta ejecución de los fixtures iniciales y sin declarar que restablecer el par elimina las filas

#### Scenario: Revisión documental del cierre
- **WHEN** se prepara la publicación tras adoptar radiografia-v1
- **THEN** la documentación incluye secuencia propia por API con frontera HTTP, miembros reales en clases, resumen con rutas, visor legible y evidencia semántica/visual vigente comprobada localmente

