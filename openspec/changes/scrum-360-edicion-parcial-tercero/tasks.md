## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-360 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo. No se requiere tabla nueva para esta regla de edicion parcial.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-360/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica. No aplica en esta fase documental; queda como restriccion para implementacion.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica. No aplica en esta fase documental; queda como restriccion para implementacion.
- [x] 4.3 Models solo en MiApp.Models si aplica. No aplica en esta fase documental; queda como restriccion para implementacion.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica. No aplica en esta fase documental; queda como restriccion para implementacion.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions. No aplica en esta fase documental; queda como restriccion para implementacion.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs. No aplica en esta fase documental; queda como restriccion para implementacion.
- [x] 4.7 Si crea o actualiza API, implementar manejo de errores con AppResponses<T>, Code, UserMessage, requestId, sanitizacion y sin ex.Message crudo hacia frontend. No aplica en esta fase documental; queda como restriccion para implementacion.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar build.
- [x] 6.2 Ejecutar tests unitarios/focales.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON. No aplica: no hubo cambio de contrato API/DTO/JSON en esta fase.
- [x] 6.4 Ejecutar DI tests si toca composicion. No aplica: no hubo cambio de composicion DI en esta fase.
- [x] 6.5 Ejecutar E2E en Tools/e2e-agent/ si el cambio es grande o end to end. No aplica en esta fase documental; requerido para la implementacion funcional.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json. No aplica archivo dedicado en esta fase; evidencia registrada en documentacion y reportes opsxj.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. Checklist listo para publish con OpenSpec valido, docs-review PASS, prompt-review PASS, build PASS y tests focales PASS.
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales.

## 9. Bug Encontrado Por E2E Real

- [x] 9.1 Reproducir bug con E2E real sobre `PUT /api/PlantillaRadicado/terceros/7`.
- [x] 9.2 Documentar evidencia: request mantiene `IDENTIFICACION=8920022106` y backend responde `409 TERCEROS_DUPLICIDAD_DETECTADA`.
- [x] 9.3 Implementar correccion en `TercerosPlantillaValidacionService.ActualizarAsync`: cargar registro actual, construir valores efectivos antes de validar obligatorios y calcular campos realmente modificados.
- [x] 9.4 Implementar filtrado en `TercerosDuplicidadValidacionService`: en edicion evaluar solo reglas con interseccion entre campos participantes y campos modificados.
- [x] 9.5 Asegurar que la busqueda de candidatos excluye siempre el registro actual (`idRegistro`) para duplicidad y homonimia.
- [x] 9.6 Agregar pruebas focales unitarias para municipio-only, correo-only, payload completo con reglas sin cambio, sin cambios reales, identificacion duplicada, nombre homonimo y regla compuesta.
- [x] 9.7 Agregar E2E real en `Tools/e2e-agent/` que cubra la matriz completa de edicion parcial y deje evidencia JSON sanitizada.
- [x] 9.8 Ejecutar build, tests focales y E2E real post-fix; E2E real post-fix PASS con 7/7 escenarios reales.
- [x] 9.9 Actualizar `architecture-review.json` y evidencia OPSXJ con E2E real vigente antes de publish/merge final.
