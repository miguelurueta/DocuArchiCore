## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-400 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo. No aplica: el cambio es de lectura y no crea modelo persistente.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-400/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica.
- [x] 4.3 Models solo en MiApp.Models si aplica. No aplica: no se crea entidad persistente.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs.
- [x] 4.7 Si crea o actualiza API, implementar manejo de errores con AppResponses<T>, Code, UserMessage, requestId, sanitizacion y sin ex.Message crudo hacia frontend.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva. No aplica: SCRUM-400 agrega una API y no es FIX.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.
- [x] 5.5 [M] Crear el esquema técnico AS-BUILT en texto plano después de finalizar la implementación. Área/archivos: `Docs/GestorDocumental/Expedientes/Core/SCRUM-400-catalogos-expediente/Diagramas/02-Secuencia.md` y código final de los repositorios impactados. Origen: D-04, RQ-04. Verificación: contiene cajas, flechas y decisiones para cada operación real en el recorrido `Cliente -> Controller -> Service -> Repository -> Respuesta`, con rutas HTTP, clases/interfaces, métodos exactos, parámetros/tipos, retornos, seguridad, claims, validaciones, reglas, filtros, resultados, alternativas y errores HTTP/funcionales; declara las capas que no participen y no usa Mermaid ni imágenes.
- [x] 5.6 [S] Trazar cada símbolo del esquema AS-BUILT a su archivo fuente real. Área/archivos: `Docs/GestorDocumental/Expedientes/Core/SCRUM-400-catalogos-expediente/Diagramas/02-Secuencia.md`. Origen: D-04, RQ-04. Verificación: cada endpoint, clase, interfaz, método y DTO incluye repositorio y ruta relativa comprobable; ninguna referencia queda sin respaldo en código.
- [x] 5.7 [S] Revalidar el esquema contra el código y las pruebas del commit final. Área/archivos: diagrama AS-BUILT, inventario técnico y repositorios impactados. Origen: D-04, RQ-04. Verificación: firmas, condiciones, códigos HTTP y contratos coinciden con el último build y las pruebas finales; cualquier diferencia bloquea la publicación.

## 6. Pruebas

- [x] 6.1 Ejecutar build.
- [x] 6.2 Ejecutar tests unitarios/focales.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON.
- [x] 6.4 Ejecutar DI tests si toca composicion.
- [x] 6.5 [S] Inventariar las capacidades E2E existentes para SCRUM-400 sin crear infraestructura paralela. Área/archivos: `Tools/e2e-agent`, patrones `test/scrum394ExpedientesSeleccion.live.e2e.test.js`, `run-scrum396-real.ps1` y `test/scrum405ListaDocumentosRadicadoOperacional.live.e2e.test.js`. Origen: D-01, RQ-01. Verificación: `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "SCRUM-400 expediente create-model" --format json` identifica runner vivo y dependencias reutilizables.
- [x] 6.6 [M] Implementar la prueba viva de SCRUM-400 reutilizando `auth`, `config`, `httpClient`, `joinUrl`, `mysqlQuery.ps1`, `node:test` y `node:assert/strict`. Área/archivos: `Tools/e2e-agent/test/scrum400ExpedienteCreateModel.live.e2e.test.js`. Origen: D-01, D-03, RQ-01, RQ-02. Verificación: la prueba autentica con JWT real, descubre fixtures reales y falla explícitamente si falta una precondición obligatoria.
- [x] 6.7 [M] Cubrir en la E2E el contrato positivo de `GET /api/gestion-expedientes/create-model` y cada catálogo por dominio finalmente implementado. Área/archivos: `Tools/e2e-agent/test/scrum400ExpedienteCreateModel.live.e2e.test.js`. Origen: D-03, RQ-02. Verificación: HTTP 200, `AppResponses<T>` exitoso, `requestId`, catálogos iniciales y comparaciones deterministas con MySQL pasan con datos reales.
- [x] 6.8 [M] Cubrir autorización, alcance y límites negativos con usuarios reales. Área/archivos: `Tools/e2e-agent/test/scrum400ExpedienteCreateModel.live.e2e.test.js`. Origen: D-03, RQ-02. Verificación: usuario sin permiso obtiene 403 o el error funcional aprobado; áreas respetan organigrama/alcance; búsqueda de responsables aplica texto mínimo y límite defensivo; ninguna respuesta expone datos sensibles.
- [x] 6.9 [S] Verificar que `create-model` no incluya responsables ni series/subseries masivas y que no exista el mega catálogo prohibido. Área/archivos: `Tools/e2e-agent/test/scrum400ExpedienteCreateModel.live.e2e.test.js`. Origen: D-03, RQ-02. Verificación: aserciones del contrato real fallan ante cualquiera de esas colecciones o rutas `/api/gestion-expedientes/catalogos/*` introducidas por SCRUM-400.
- [x] 6.10 [M] Crear el runner vivo reutilizando el ciclo de compilación aislada, arranque oculto, espera de Swagger, timeout, apagado y limpieza de credenciales. Área/archivos: `Tools/e2e-agent/run-scrum400-real.ps1`. Origen: D-01, D-02, RQ-01, RQ-03. Verificación: el runner retorna cero solo cuando build, API, prueba y evidencia terminan aprobados; retorna distinto de cero ante `skip`, timeout, fallo o evidencia ausente.
- [x] 6.11 [S] Generar evidencia E2E sanitizada y auditable. Área/archivos: `Tools/e2e-agent/reports/scrum-400-expediente-create-model-live/summary.json`, `report.html`. Origen: D-01, D-02, RQ-03. Verificación: registra escenario, estado HTTP, `requestId`, duración y contrato de salida sanitizado; no contiene contraseñas, tokens ni cadenas de conexión.
- [x] 6.12 [M] Ejecutar la E2E real completa y registrar su salida en la documentación técnica. Área/archivos: `Tools/e2e-agent/run-scrum400-real.ps1`, `Docs/GestorDocumental/Expedientes/Core/SCRUM-400-catalogos-expediente/05-Pruebas.md`. Origen: D-02, RQ-01, RQ-02, RQ-03. Verificación: ejecución real sin `skip`, evidencia con `status: passed` y documento con comando, ambiente, escenarios, resultados y ruta de evidencia.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review. Resultado: capas, rutas, DI, seguridad, contratos, DapperCrudEngine, pruebas y documentación conformes; cero hallazgos bloqueantes.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json. Se materializa en el commit exclusivo de evidencia inmediatamente posterior al HEAD revisado.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish. No se identificaron bloqueantes; se corrigieron la matriz de impacto, la estrategia PR y el formato Mermaid antes de publicación.

## 8. Publicacion

- [ ] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. <!-- opsxj:post-publish -->
- [ ] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->
