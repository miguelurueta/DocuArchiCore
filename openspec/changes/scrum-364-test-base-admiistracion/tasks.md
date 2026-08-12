## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-364 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Confirmar que no se requiere modelo nuevo ni estructura de tabla para este cambio QA.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar que es un cambio de evidencia y pruebas end to end, sin API nueva.
- [x] 2.5 Confirmar ruta Docs/Administracion/Seguridad/Core/SCRUM-364-rbac-administrador/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-364/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 No aplica: no se crea ni actualiza controller.
- [x] 4.2 No aplica: no se crean DTOs.
- [x] 4.3 No aplica: no se crean modelos.
- [x] 4.4 No aplica: no se modifican services/use cases; se verifica MenuL existente.
- [x] 4.5 No aplica: no se modifican repositories; se verifica el contrato RBAC existente.
- [x] 4.6 No aplica: no hay DI nueva; se ejecuta la prueba DI existente.
- [x] 4.7 No aplica: no se crea ni actualiza API; se documenta el contrato y la sanitizacion a verificar live.

## 5. Documentacion Tecnica

- [x] 5.1 Crear documentación en Docs/Administracion/Seguridad/Core/SCRUM-364-rbac-administrador/.
- [x] 5.2 No aplica: el cambio no es un FIX de comportamiento existente.
- [x] 5.3 Crear modelo de requerimientos, contratos API, documento frontend y diagramas para la matriz end-to-end.
- [x] 5.4 Documentar funciones, rutas, pruebas, bloqueos y riesgos residuales.

## 6. Pruebas

- [x] 6.1 Ejecutar build mediante dotnet test --no-restore de las pruebas focales.
- [x] 6.2 Ejecutar tests unitarios/focales (10 PASS: menú RBAC, claims y DI).
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON. SCRUM-364 no cambia DTO, ruta, método ni JSON público. `contractValidator.test.js` PASS 5/5 y las E2E live verifican respuestas `AppResponses` de menú, estado y 403 contra una API externa disponible.
- [x] 6.4 Ejecutar DI tests: AddAdministracion y AddDocuArchiSecurity cubiertos en RbacPermissionServiceTests.
- [x] 6.5 Ejecutar E2E en Tools/e2e-agent/ si el cambio es grande o end to end. Runner live ejecutado con datos SCRUM-293 en estados de perfil independientes: consulta Contexto con menú 200, GET estado 200 y POST backfill 403; y usuario sin Administrador con 0 ADM_*, menú sin Administrador y POST backfill 403 frente a tampering. Evidencia sanitizada registrada en 05-Pruebas.md.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [x] 7.3 Confirmar que no hay hallazgos arquitectonicos bloqueantes; los E2E externos permanecen como gate operativo.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. Publish ejecutado para la PR limpia #504; ventana pública temporal restaurada para seis repos y workflow `Multi Repo Backend Build` finalizó SUCCESS en el intento 4. <!-- opsxj:post-publish -->
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. Entrega: PR limpia #504, E2E live y documentación RBAC; `dotnet build` 0 errores, pruebas RBAC 10 PASS, contratos 5 PASS y CI SUCCESS. Riesgos externos documentados: SQL DBA/idempotencia, Homonimia, aislamiento por alias y FE-01 React. La PR queda en borrador a la espera de revisión y autorización de merge. <!-- opsxj:post-publish -->
