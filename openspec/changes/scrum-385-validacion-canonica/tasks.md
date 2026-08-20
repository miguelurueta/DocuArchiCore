## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-385 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino: solo DocuArchiCore/Tools/jira-open, fixtures y documentación.
- [x] 1.3 No aplica: no se requiere nuevo modelo ni tabla.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer el estándar backend architecture review.
- [x] 2.2 Confirmar responsabilidad: tooling local en DocuArchiCore; satélites traceability-only.
- [x] 2.3 Confirmar rutas destino.
- [x] 2.4 Clasificar como tooling/preflight, no API ni proceso E2E vivo.
- [x] 2.5 Confirmar ruta `Docs/Architecture/Core/Opsxj/SCRUM-385-validacion-canonica/`.

## 3. Especificacion

- [x] 3.1 Completar spec con el contrato local y salida sanitizada.
- [x] 3.2 Incluir referencia explícita a `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 3.3 Verificar escenarios testables mediante fixture focal.

## 4. Implementacion Por Repo

- [x] 4.1 No aplica: no hay Controller.
- [x] 4.2 No aplica: no hay DTO.
- [x] 4.3 No aplica: no hay Model.
- [x] 4.4 No aplica: no hay Service/UseCase.
- [x] 4.5 No aplica: no hay Repository.
- [x] 4.6 No aplica: no hay DI.
- [x] 4.7 No aplica: no se crea ni actualiza API.

## 5. Documentacion Tecnica

- [x] 5.1 Crear documentación técnica en la ruta canónica de SCRUM-385.
- [x] 5.2 Revisar documentación existente de orquestador; esta entrega agrega la página específica de tooling sin duplicar contratos.
- [x] 5.3 No aplica: no es API ni E2E vivo.
- [x] 5.4 Documentar uso, contratos, salida, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar validación sintáctica y prueba focal del tooling.
- [x] 6.2 Añadir prueba focal local `test-ci-validate.ps1`.
- [x] 6.3 Ejecutar contract tests de manifiesto/plan como dependencia de la prueba focal.
- [x] 6.4 No aplica: no toca composición DI.
- [x] 6.5 No aplica: es un entrypoint local de tooling, sin API/E2E vivo.

## 7. Revision Arquitectonica Antes De Publish

- [ ] 7.1 Ejecutar revisión contra backend-architecture-review.
- [ ] 7.2 Registrar evidencia ligada al commit HEAD en architecture-review.json.
- [ ] 7.3 Corregir hallazgos bloqueantes antes de publish.

## 8. Publicacion

- [ ] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. <!-- opsxj:post-publish -->
- [ ] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->
