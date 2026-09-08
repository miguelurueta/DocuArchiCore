## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-393 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Confirmar que no se requiere modelo nuevo; se usan tablas/campos legacy documentados.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Clasificar como actualizacion compatible de API existente con E2E.
- [x] 2.5 Confirmar ruta documental canonica de TipologiasDocumentales.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-393/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller actualizado solo en DocuArchi.Api.
- [x] 4.2 DTOs creados solo en MiApp.DTOs.
- [x] 4.3 Confirmar que MiApp.Models no requiere cambio.
- [x] 4.4 Service V2 implementado solo en MiApp.Services.
- [x] 4.5 Repository actualizado en MiApp.Repository usando DapperCrudEngine + QueryOptions.
- [x] 4.6 Confirmar DI existente modular; no se agregan registros en Program.cs.
- [x] 4.7 Mantener AppResponses, catalogo/factory, Code, UserMessage, requestId y sanitizacion.

## 5. Documentacion Tecnica

- [x] 5.1 Crear documentacion en la ruta canonica SCRUM-393.
- [x] 5.2 Ubicar y enlazar documentacion vigente SCRUM-303/SCRUM-304.
- [x] 5.3 Crear modelo, contratos, frontend y cuatro diagramas Mermaid.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar build: correcto, 0 errores.
- [x] 6.2 Ejecutar tests unitarios/focales: 44/44.
- [x] 6.3 Ejecutar contrato V1/V2 mediante tests y E2E real.
- [x] 6.4 Verificar DI modular existente mediante suite arquitectonica focal.
- [x] 6.5 Ejecutar inventario y runner E2E real: 1/1; evidencia versionada.

## 7. Revision Arquitectonica Antes De Publish

- [ ] 7.1 Ejecutar revision contra backend-architecture-review.
- [ ] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [ ] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish.

## 8. Publicacion

- [ ] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. <!-- opsxj:post-publish -->
- [ ] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->
