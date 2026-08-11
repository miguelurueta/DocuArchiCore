## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-369 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo (no aplica: no hay modelo).

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar actualización de tooling, sin API ni proceso end to end de negocio.
- [x] 2.5 Confirmar ruta Docs/Architecture/orquestador/Core/SCRUM-369-estado-persistido/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-369/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica (no aplica).
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica (no aplica).
- [x] 4.3 Models solo en MiApp.Models si aplica (no aplica).
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica (no aplica).
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions (no aplica).
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs (no aplica).
- [x] 4.7 Si crea o actualiza API, implementar manejo de errores con AppResponses<T>, Code, UserMessage, requestId, sanitizacion y sin ex.Message crudo hacia frontend (no aplica).

## 5. Documentacion Tecnica

- [x] 5.1 Crear documentación en Docs/Architecture/orquestador/Core/SCRUM-369-estado-persistido/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentación existente (no aplica: mejora de tooling).
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas (no aplica: CLI/JSON; se declara explícitamente).
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar build (PASS: 0 errores; 2 advertencias preexistentes tras detener con autorización PID 13900).
- [x] 6.2 Ejecutar tests unitarios/focales (PASS; la suite completa registra aparte un caso Publish/worktree fuera de PROMPT-07).
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON (contrato JSON local cubierto por prueba focal; no aplica HTTP/DTO).
- [x] 6.4 Ejecutar DI tests si toca composicion (no aplica).
- [x] 6.5 Ejecutar E2E en Tools/e2e-agent/ si el cambio es grande o end to end (no aplica; justificado en 07-Pruebas.md).

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review (sin bloqueantes; ver evidencia y riesgo residual en 07-Pruebas.md y 09-Riesgos-Y-Compatibilidad.md).
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json (evidencia inmutable en commit dedicado posterior a este SHA revisado).
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish (no se identificaron bloqueantes).

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente (PASS con `-ForceIncompleteTasks`: cinco satélites quedan como trazabilidad, sin PR adicional).
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales (entrega: estado persistido, proyección compatible, Publish de trazabilidad, evidencia y riesgo PROMPT-08).
