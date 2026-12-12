## 1. Descubrimiento y contrato

- [x] 1.1 Contrastar Jira/BE-04, reglas comunes, SCRUM-504/505 y esquema existente; alcance exclusivo R10/R11.
- [x] 1.2 Regenerar openspec/context/multi-repo-context.md y registrar ramas, commits y hashes de archivos locales ajenos.
- [x] 1.3 Confirmar rutas homólogas Administracion/Seguridad/Rbac del ticket y carpeta propia SCRUM-506-api-permisos-perfil.
- [x] 1.4 Aplicar ERR-01..08, LEG-01..08 y DOC-01..08; usar el contrato compartido de auditoría aceptado en SCRUM-504.
- [x] 1.5 Ejecutar inventario E2E; registrar vacío específico y reutilizar runner/fixture/login existentes.
- [x] 1.6 Completar y validar propuesta/diseño/specs y escenarios observables.

## 2. Contratos y persistencia

- [x] 2.1 Implementar DTO cerrado, resultado de siete campos y modelo interno de estado transaccional.
- [x] 2.2 R10: asignar ausente/reactivar inactivo sin renovar autoría en no-op.
- [x] 2.3 R11: revocar solo activo, conservando asignado_en/por y relación; no-op de ausente/inactivo.
- [x] 2.4 Consumir registro compartido: evento/no-op/replay, clave global y rollback de auditoría.
- [x] 2.5 Extender solo la lista cerrada de inserción de la sesión para adm_perfil_permiso; sin DDL/bootstrap runtime.

## 3. Casos de uso y HTTP

- [x] 3.1 Validar códigos, UUID D, motivo Trim/longitud/latin1 y expectativa; actor/alias del servidor.
- [x] 3.2 Aplicar guardas de perfil propio/reservado y permiso no delegable antes del DML.
- [x] 3.3 Agregar dos POST con capacidades separadas y rechazo de binding/query/headers de identidad o ámbito.
- [x] 3.4 Registrar componentes/mapping en AddAdministracion; conservar envelope y fábrica de errores existentes.

## 4. Pruebas observables

- [x] 4.1 Compilar API/dependencias y ejecutar los 36 casos unitarios/HTTP Production nuevos.
- [x] 4.2 MySQL aislado: seis transiciones/no-op, autoría real, eventos, replay, conflictos y vías alternativas.
- [x] 4.3 MySQL aislado: autoridad revocada, destinos ausentes/inactivos/propios/reservados y auditoría fallida.
- [x] 4.4 Concurrencia de key/relación, cancelación y dos bases con códigos iguales e IDs distintos.
- [x] 4.5 E2E con login real existente y HTTP Production sobre fixture aislado; cero mutaciones RBAC en la base operativa.
- [x] 4.6 Regresión administrativa 504/505 y pruebas ERR: causa/resultado fallido/rollback secundario/sanitización/logs/correlación.

- [x] 4.7 Recorrido adicional autorizado en docuarchi: revocar/replay/reactivar/replay del vínculo 6/1, estado final activo y dos eventos reales; siete solicitudes RBAC y 24 comprobaciones.

## 5. Documentación y revisión

- [x] 5.1 Documentar SCRUM-506 con antecedentes enlazados, contratos, funciones, pruebas, matriz E2E y cuatro diagramas.
- [x] 5.2 Exportar inventario semántico y validar DOC-01..08 localmente, sin cambios CI.
- [x] 5.3 Ejecutar LEG contra main y aceptar significado/XML por miembro/hash vigente.
- [x] 5.4 Registrar revisión arquitectónica y apiErrorReview ERR-01..08 con evidencia vigente.
- [x] 5.5 Verificar archivos ajenos preservados, trazabilidad y diff limitado a R10/R11.

## 6. Entrega

- [x] 6.1 Preparar commits y evidencia por repo para revisión.
- [ ] 6.2 Publicar por orquestador tras aprobación/revisión vigente. <!-- opsxj:post-publish -->
- [x] 6.3 Entregar resultados y límites reales sin certificar frontend ni merge.
