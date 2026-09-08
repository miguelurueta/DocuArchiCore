## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-362 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Confirmar reutilizacion de tabla/modelo de BE-01; no se requiere modelo ni DDL nuevo.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino: DTO/Repository/Services de Administracion y flujo de login existente.
- [x] 2.4 Confirmar proceso end to end de seguridad sin API HTTP nueva.
- [x] 2.5 Confirmar y actualizar ruta existente Docs/Administracion/Seguridad/Core/SCRUM-361-rbac-administrador/; crear detalle puntual SCRUM-362 en el mismo componente.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-362/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 No aplica: no se crea ni modifica controller/API HTTP.
- [x] 4.2 DTOs: agregar resultado interno de disponibilidad RBAC, sin contrato HTTP.
- [x] 4.3 No aplica: se reutilizan modelos RBAC de BE-01.
- [x] 4.4 Services: agregar proveedor de claims administrativo e integrar el orquestador/login de Gestion Documental.
- [x] 4.5 Repository: conservar DapperCrudEngine + QueryOptions y distinguir fuente no disponible de resultado vacio.
- [x] 4.6 DI: registrar proveedor mediante AddDocuArchiSecurity; sin registros individuales nuevos en Program.cs.
- [x] 4.7 No aplica: la respuesta de login y sus contratos HTTP no cambian; la falla RBAC es interna, sanitizada y fail-closed.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/Administracion/Seguridad/Core/SCRUM-362-permisos-claim-base-administracion/.
- [x] 5.2 Actualizar documentacion vigente de SCRUM-361 antes de crear el detalle puntual SCRUM-362.
- [x] 5.3 Crear modelo de requerimientos, contrato JWT, documento frontend y diagramas del proceso end-to-end sin API HTTP nueva.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar build: 0 errores.
- [x] 6.2 Ejecutar tests unitarios/focales: 18/18 correctas.
- [x] 6.3 No aplica contrato HTTP: se valida contrato JWT aditivo mediante pruebas focales y E2E.
- [x] 6.4 Ejecutar prueba DI del registro modular del proveedor.
- [x] 6.5 Ejecutar E2E real de login JWT para usuario sin perfil: 1/1 correcta.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review: aprobada con compuertas externas de despliegue.
- [x] 7.2 Registrar evidencia en architecture-review.json ligada a e92864e1 y los commits satelite revisados.
- [x] 7.3 Corregir hallazgos tecnicos bloqueantes: no hubo hallazgos; quedan dos compuertas externas documentadas antes de publish.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish con revision arquitectonica, composicion y evidencia vigentes.
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales en los PRs de revision.
