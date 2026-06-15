## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-276 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Confirmar que no se requiere estructura de tabla porque no hay nuevos modelos de base de datos.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar que el cambio es tooling OPSXJ, no API nueva ni proceso end to end.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada `Docs/Architecture/Core/Opsxj/SCRUM-276-prompt-review-before-jira/`.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-276/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller no aplica.
- [x] 4.2 DTOs no aplica.
- [x] 4.3 Models no aplica.
- [x] 4.4 Services/UseCases no aplica.
- [x] 4.5 Repositories no aplica; el comando valida textualmenta la regla DapperCrudEngine + QueryOptions.
- [x] 4.6 DI no aplica; no se modifica `Program.cs`.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en `Docs/Architecture/Core/Opsxj/SCRUM-276-prompt-review-before-jira/`.
- [x] 5.2 FIX de documentacion existente no aplica; es comando nuevo de tooling documentado en Core/Opsxj.
- [x] 5.3 API/end-to-end no aplica.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Build de producto no aplica; se ejecutan pruebas de tooling.
- [x] 6.2 Ejecutar tests unitarios/focales de `prompt-review`.
- [x] 6.3 Contract tests API/DTO/JSON no aplican.
- [x] 6.4 DI tests no aplican.
- [x] 6.5 E2E no aplica porque no es implementacion grande ni end to end funcional.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente.
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales.
