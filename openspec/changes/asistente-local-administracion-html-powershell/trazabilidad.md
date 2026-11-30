# Trazabilidad de la propuesta

25 requisitos, nueve decisiones y 48 tareas de implementación pendientes. Esta matriz
vincula el plan; no acredita implementación ni ejecución de sus escenarios.

## Requisitos

| Requisito | Especificación | Escenarios | Tareas |
|---|---|---:|---|
| RQ-01 | [Inicio autónomo y dependencias explícitas](specs/admin-assistant-local-runtime/spec.md) | 2 | 1.2, 7.1 |
| RQ-02 | [Sesión local y acceso desde el navegador](specs/admin-assistant-local-runtime/spec.md) | 2 | 2.1, 2.2, 2.3, 6.1, 7.2 |
| RQ-03 | [Frontera de lectura y ausencia de ejecución SQL](specs/admin-assistant-local-runtime/spec.md) | 2 | 2.3, 3.1, 7.1 |
| RQ-04 | [Errores locales observables y sanitizados](specs/admin-assistant-local-runtime/spec.md) | 3 | 2.5, 2.6, 6.1, 7.3, 8.3 |
| RQ-05 | [Límites, expiración y cierre](specs/admin-assistant-local-runtime/spec.md) | 2 | 2.1, 2.2, 2.4, 3.1, 5.6, 7.2 |
| RQ-06 | [Conexión aprobada y aislamiento verificable](specs/admin-assistant-rbac-planning/spec.md) | 2 | 1.3, 3.2 |
| RQ-07 | [Esquema compatible y fallo cerrado](specs/admin-assistant-rbac-planning/spec.md) | 2 | 3.3, 7.5 |
| RQ-08 | [Identidades de Gestión y motivo del cambio](specs/admin-assistant-rbac-planning/spec.md) | 2 | 3.4, 4.1, 4.5 |
| RQ-09 | [Alta de nodo administrativo personalizado](specs/admin-assistant-rbac-planning/spec.md) | 2 | 3.5, 4.2 |
| RQ-10 | [Permisos y asociaciones explícitas](specs/admin-assistant-rbac-planning/spec.md) | 2 | 3.5, 4.3 |
| RQ-11 | [Composición e impacto del perfil](specs/admin-assistant-rbac-planning/spec.md) | 2 | 3.6, 4.4, 6.3, 7.5 |
| RQ-12 | [Asignaciones, equivalencia y revocaciones](specs/admin-assistant-rbac-planning/spec.md) | 3 | 3.4, 3.6, 4.5, 5.2, 5.3, 7.5 |
| RQ-13 | [Revisión ligada al estado consultado](specs/admin-assistant-rbac-planning/spec.md) | 2 | 4.6, 5.6, 6.4, 7.5 |
| RQ-14 | [SQL completo para filas y relaciones necesarias](specs/admin-assistant-sql-packages/spec.md) | 2 | 5.1, 5.2, 5.3, 7.4 |
| RQ-15 | [IDs reservados y borradores no aplicables](specs/admin-assistant-sql-packages/spec.md) | 2 | 4.7, 5.4 |
| RQ-16 | [Ensayo, aplicación manual y precondiciones](specs/admin-assistant-sql-packages/spec.md) | 3 | 5.4, 7.4 |
| RQ-17 | [Exportación confinada, segura y coherente](specs/admin-assistant-sql-packages/spec.md) | 2 | 5.5, 5.6, 5.7, 7.6 |
| RQ-18 | [Reporte y comprobación posterior a la aplicación](specs/admin-assistant-sql-packages/spec.md) | 2 | 5.7, 5.8, 6.5 |
| RQ-19 | [Recorrido íntegramente HTML](specs/admin-assistant-html-workflow/spec.md) | 1 | 6.1, 6.2, 7.7 |
| RQ-20 | [Preguntas según la operación y el estado](specs/admin-assistant-html-workflow/spec.md) | 2 | 4.1, 6.2, 7.7 |
| RQ-21 | [Revisión, edición y árbol sin pérdida de contexto](specs/admin-assistant-html-workflow/spec.md) | 2 | 6.3, 6.4, 7.7 |
| RQ-22 | [Visibilidad y funcionalidad diferenciadas](specs/admin-assistant-html-workflow/spec.md) | 2 | 6.5, 7.7 |
| RQ-23 | [Accesibilidad y presentación adaptable](specs/admin-assistant-html-workflow/spec.md) | 2 | 6.4, 6.6, 7.7 |
| RQ-24 | [Evidencia propia y límites de aceptación](specs/admin-assistant-local-runtime/spec.md) | 2 | 1.1, 7.1, 7.3, 7.4, 8.1, 8.2, 8.3 |
| RQ-25 | [Independencia de compilación y publicación de la API](specs/admin-assistant-local-runtime/spec.md) | 2 | 1.4, 7.8 |

## Decisiones

| Decisión | Diseño | Tareas |
|---|---|---|
| D-01 | Entrega autónoma y dependencias comprobadas | 1.2, 1.4, 3.1, 7.1, 7.8 |
| D-02 | Host local y sesión de operador | 2.1, 2.2, 2.3, 2.4, 6.1, 7.2 |
| D-03 | Conexiones y consultas estrictamente de lectura | 1.3, 3.1, 3.2, 3.3, 3.4, 3.5, 3.6, 7.1 |
| D-04 | Plan del cambio separado del transporte | 3.4, 3.5, 3.6, 4.1, 4.2, 4.3, 4.4, 4.5, 5.3, 6.2, 6.3, 7.5 |
| D-05 | Snapshot, equivalencia y prevención de duplicados | 4.6, 4.7, 6.3, 6.4, 7.5 |
| D-06 | Paquete SQL completo, cerrado y ejecutado por el DBA | 4.7, 5.1, 5.2, 5.3, 5.4, 5.5, 7.4, 7.6 |
| D-07 | Reportes, archivos y comprobación posterior | 5.6, 5.7, 5.8, 6.4, 6.5, 7.6 |
| D-08 | HTTP local y diagnóstico ERR-01..08 | 2.3, 2.5, 2.6, 6.1, 7.2, 7.3, 8.3 |
| D-09 | Pruebas y documentación propia | 1.1, 6.6, 7.1, 7.4, 7.7, 8.1, 8.2, 8.3 |

Complejidad relativa: 7 S y 41 M; sin promesa de horas. Todas las tareas permanecen
sin marcar. La revisión arquitectónica mantiene ERR-01..08 pendientes hasta que
existan código, pruebas HTTP y evidencia de ejecución actuales.
