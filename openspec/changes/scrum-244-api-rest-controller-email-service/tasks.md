## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-244 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 No se requiere tabla ni modelo nuevo; se reutilizan DTOs y servicio existentes.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Clasificar el cambio como API nueva, sin proceso E2E implementado.
- [x] 2.5 Confirmar ruta Docs/Email/Despacho/Core/SCRUM-244-controlador-correo/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-244/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller implementado solo en DocuArchi.Api.
- [x] 4.2 No se requieren DTOs nuevos; se reutilizan los existentes.
- [x] 4.3 No se requieren Models nuevos.
- [x] 4.4 Se consume IServiceDespachoCorreo existente.
- [x] 4.5 No se agregan repositorios; el Controller no accede a persistencia.
- [x] 4.6 DI existente se conserva en extension modular.
- [x] 4.7 Errores AppResponses<T>, Code, UserMessage, requestId y sanitizacion implementados.

## 5. Documentacion Tecnica

- [x] 5.1 Crear documentacion en la ruta canonica de SCRUM-244.
- [x] 5.2 No aplica como FIX; se verifico que no habia documentacion especifica previa.
- [x] 5.3 Crear contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar build: API compilada, 0 errores.
- [x] 6.2 Ejecutar tests unitarios/focales: 9 aprobadas.
- [x] 6.3 Ejecutar contract tests aplicables: contratos incluidos en suite focal.
- [x] 6.4 Ejecutar DI tests aplicables: resolucion/regresion incluida en suite focal.
- [x] 6.5 Ejecutar inventario E2E local; findings documentales, sin cobertura especifica y sin afirmar E2E.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review; resultado bloqueado por E2E HTTP y PR satelite pendientes.
- [x] 7.2 Registrar evidencia de revision en architecture-review.json.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish. E2E autenticada aprobada; PRs satélite fusionados.

## 8. Publicacion

- [ ] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. <!-- opsxj:post-publish -->
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->
