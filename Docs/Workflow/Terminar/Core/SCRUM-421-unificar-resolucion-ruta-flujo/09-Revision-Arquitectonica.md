# Revisión arquitectónica SCRUM-421

Revisión del diff multi-repo contra `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`, diseño y especificación aprobados. Cambio de un componente existente; se actualiza documentación SCRUM-390 y SCRUM-377, conservando aquí el detalle y evidencia del ajuste.

## Resultado de inspección

| Área | Evidencia y conclusión |
|---|---|
| Responsabilidad por repo | Models: proyecciones/contratos internos; Repository: QueryOptions parametrizados y lectura seleccionada común; Services: política única, proyección y preparación; Core: pruebas/docs/tooling. API y DTOs no requieren código nuevo. |
| Política única | GET y preparación invocan `ResolveSelectionAsync`; `ResolveAsync` adapta el resultado para la revalidación del motor. `WorkflowConnectorPreviewRepository` delega a la consulta canónica; no mantiene SQL independiente. |
| Datos confiables | Identidad obtenida por autorización vigente, propietario comprobado, grupo no tomado del caller, nombre dinámico de ruta validado por allowlist. Estado y dato dinámico deben coincidir; no hay fallback de Flujo. |
| Persistencia | Se usa DapperCrudEngine/QueryOptions y parámetros. La única nueva consulta lee la actividad de flujo por ID. No hay DDL, migraciones ni escritura de configuración. |
| Normalización | Valida antes de agrupar; compara reglas y colecciones por contenido. Conserva alcance del usuario fuente, destino, prioridad y flags. Orden ordinal por nombre e ID. |
| Contrato público | Sin campos nuevos en request/DTOs; StateId numérico conservado. Los estados internos se traducen por catálogos existentes; las pruebas HTTP incluyen 409 de configuración, concurrencia y conector, 403, 404 y sanitización. |
| Composición | Pruebas DI resuelven ambos consumidores sin modificar Program.cs. Se evita un PR vacío de API. |
| Motor | El diff de CompleteWorkflowTaskService se limita a enums y traducción de estados de preparación. No cambia transacción, CAS, replay, rollback, auditoría, eventos/outbox ni notificaciones. La modalidad gestionada conserva su selección/token y clasificación previa de tarea ambigua o token obsoleto. |
| Evidencia | 433 pruebas aprobadas, 8 omitidas por infraestructura; 113 focales aprobadas. Paridad de componentes reales, no resultado canónico simulado. Ver `07-Pruebas.md`. |

## Hallazgos corregidos durante la revisión

- Se detectó que una actividad de flujo ausente podía clasificarse como concurrencia. Se valida la integridad del estado antes de comparar el contexto; prueba `IncompleteFlowRejectsWithoutRouteFallback` y matriz de fuente aprobadas.
- Se detectó que la nueva clasificación de tarea múltiple afectaba también a la modalidad gestionada. Se restringió a manual y se conservó `PreparationUnavailable` para gestionada; regresión completa aprobada.
- El plan inicialmente preveía cambios API. La inspección y pruebas DI/HTTP demostraron que no son necesarios; se ajustó impacto a trazabilidad, manteniendo el archivo local `.csproj.user` ajeno a SCRUM-421 fuera del cambio.

Clasificación final de código: **cero hallazgos bloqueantes abiertos**. No se generaron tareas correctivas pendientes. La evidencia formal ligada al commit y los gates de publicación se emiten después de las validaciones finales; este informe por sí solo no acredita publicación.

## Limitaciones explícitas

Actualización 2026-10-20: se ejecutaron 78 casos E2E autenticados con Kestrel/MySQL reales y limpieza verificada; la matriz y los intentos preservados están en `38-Matriz-Resultados-Por-Caso.md`. Las ocho omisiones de la regresión unitaria/integración anterior siguen registradas como omisiones. Los cuatro casos defensivos no representables bajo el esquema y outbox deshabilitado quedaron aceptados como límites por instrucción del usuario, sin contarlos como E2E. La garantía de identidad depende del procedimiento administrativo acordado: eliminar primero y crear un ID nuevo al cambiar destino/grupo. Modificar tablas por SQL directo conservando el ID está fuera de esa garantía.

La renovación revisó el ejecutor, la recuperación de clones, el host separado de fallo transaccional y las evidencias finales. Los HEAD funcionales de Models/Repository/Services/API se mantienen en los SHA ensayados. El host de fallo usa repositorio y transacción reales y declara la inyección; no modifica el producto. La observación de cancelación excluye su propia conexión y cuenta un POST en espera. No hay hallazgos arquitectónicos bloqueantes abiertos. Cinco controles de integridad y OpenSpec estricto pasan. GitHub Actions y los merges permanecen como gates operativos independientes.

Las correcciones de línea base SCRUM-424 y workspace-doctor se documentan por separado en `02-Continuacion-Linea-Base.md`; son prerrequisitos de verificación, no cambios funcionales adicionales de Workflow.
