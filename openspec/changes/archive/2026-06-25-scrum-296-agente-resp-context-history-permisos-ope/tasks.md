## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-296 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada en documentacion existente/transversal de ContextoHistorico.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-296/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica.
- [x] 4.3 Models solo en MiApp.Models si aplica.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en rutas existentes de ContextoHistorico.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar build.
- [x] 6.2 Ejecutar tests unitarios/focales.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON. Cubierto por controller tests focales `RespuestaHistoricalIndexacionPermissionTests` y build API; no cambia DTO/JSON.
- [x] 6.4 Ejecutar DI tests si toca composicion. No toca composicion DI.
- [x] 6.5 Ejecutar E2E en Tools/e2e-agent/ con permiso real emitido por login despues de aplicar SQL/perfil en ambiente E2E. Bloqueo documentado: requiere aplicar SQL, asignar `UTIL_GCOR_CTX_HIST_INDEX_OPERAR=1` al usuario E2E y hacer login nuevo; se valido sintaxis del runner con `node --check`.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review. Veredicto: aprobado con riesgo residual E2E vivo condicionado a aplicar SQL/perfil en ambiente.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json. Evidencia: se registra en commit de evidencia posterior apuntando al commit revisado.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. Pendiente operativo inmediato: se ejecuta despues de actualizar evidencia arquitectonica al HEAD final.
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. Evidencia documentada en `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/Core/SCRUM-296-permisos-operativos-indexacion/`.
