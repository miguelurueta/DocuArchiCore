## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-307 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-307/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica.
- [x] 4.3 Models solo en MiApp.Models si aplica.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs.
- [x] 4.7 Crear storage OCR configurable con provider, root key, relative path, layout particionado y manifest.
- [x] 4.8 Crear tabla/repositorio/servicio de chunks OCR consultables sin implementar embeddings.
- [x] 4.9 Proteger `executionMode=sync` con limite configurable y dejar archivos grandes en cola.
- [x] 4.10 Implementar runner OCR productivo opcional con `OcrWorkerHostedService`.
- [x] 4.11 Sincronizar resultado asincrono OCR hacia `ra_docproc_job` y `ra_docproc_artifact`.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.
- [x] 5.5 Documentar configuracion de storage OCR, estrategia de recuperacion, manifest y tabla `ra_ocr_text_chunk`.
- [x] 5.6 Documentar hosted runner OCR, configuracion, estados y evidencia E2E asincrona.

## 6. Pruebas

- [x] 6.1 Ejecutar build.
- [x] 6.2 Ejecutar tests unitarios/focales.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON.
- [x] 6.4 Ejecutar DI tests si toca composicion.
- [x] 6.5 Ejecutar E2E en Tools/e2e-agent/ si el cambio es grande o end to end.
- [x] 6.6 E2E real debe validar archivo OCR, manifest, metadata portable y chunks persistidos.
- [x] 6.7 E2E real debe validar que un job `queued` se procesa por hosted runner y actualiza Document Processing.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish.

## 8. Publicacion

- [ ] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente.
- [ ] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales.
