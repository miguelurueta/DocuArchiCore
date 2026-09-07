## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-392 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Confirmar que no se requieren tablas nuevas; se usarán estructuras existentes y prechecks del SQL aprobado.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Clasificar el cambio como API nueva y proceso end-to-end multi-repositorio.
- [x] 2.5 Confirmar ruta `Docs/ListaDocumentosRadicado/ContextoDocumental/Core/SCRUM-392-lista-contexto-global-radicado/`.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-392/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller autenticado implementado en DocuArchi.Api con ruta canónica, claims confiables y contrato Swagger. Evidencia: PR #209.
- [x] 4.2 DTOs implementados exclusivamente en `MiApp.DTOs/DTOs/GestorDocumental/ContextoDocumental/` con contrato JSON explícito.
- [x] 4.3 Models y catálogos implementados exclusivamente en `MiApp.Models/Models/GestorDocumental/ContextoDocumental/`; CONSULTA se reconoce para auditoría y permanece excluido de eliminación.
- [x] 4.4 Services/UseCases implementados en MiApp.Services mediante orquestador y resolvers explícitos, política CONSULTA y observabilidad sanitizada. Evidencia: PR #270; build sin errores.
- [x] 4.5 Repository implementado exclusivamente en `MiApp.Repository` usando `IDapperCrudEngine + QueryOptions` para Radicación, Workflow, gabinete y campo documental.
- [x] 4.6 DI registrado dentro de `AddGestorDocumental`; `Program.cs` conserva únicamente la llamada modular existente.
- [x] 4.7 Manejo de errores implementado con catálogo, descriptor, factory, `AppResponses<T>`, Code, UserMessage, requestId y respuesta pública sanitizada.

## 5. Documentacion Tecnica

- [ ] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [ ] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva.
- [ ] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [ ] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar build. Evidencia: API #209, workflow multi-repo `34143980268`, build y tests remotos aprobados; builds locales de Services/API sin errores.
- [x] 6.2 Ejecutar tests unitarios/focales. Evidencia: filtro `ContextoDocumentalRadicado`, 8/8 pruebas superadas.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON. Evidencia: camelCase explícito y envelope canónico verificados en el set focal.
- [x] 6.4 Ejecutar DI tests si toca composicion. Evidencia: registros del servicio, ambos resolvers y repository verificados en el set focal.
- [x] 6.5 Inventario E2E ejecutado para `SCRUM-392 contexto documental radicado workflow permisos visor lista documentos`: 0 coberturas específicas. Se creó y ejecutó un runner live especializado reutilizando autenticación, `appsettings` y utilidades MySQL existentes. Aprobación funcional real: el contexto de Radicación alimentó `ListaDocumentosRadicados/query`, que retornó HTTP 200, `success=true`, `rows=3` y `total=3`; además se verificaron Workflow 200, tipo no coincidente 404, mismatch 409, fuente inválida 400 y sin token 401. La prueba falla si la colección o el total son cero. Los radicados se persisten únicamente como hashes. Carga/concurrencia no aplica al endpoint GET inicial.

## 7. Revision Arquitectonica Antes De Publish

- [ ] 7.1 Ejecutar revision contra backend-architecture-review.
- [ ] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [ ] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish.

## 8. Publicacion

- [ ] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. <!-- opsxj:post-publish -->
- [ ] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->
