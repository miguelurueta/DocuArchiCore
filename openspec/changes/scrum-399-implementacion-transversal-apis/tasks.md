## 1. Discovery

- [ ] 1.1 Revisar el issue Jira SCRUM-399 y confirmar alcance.
- [ ] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [ ] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo.

## 2. Validacion Arquitectonica Inicial

- [ ] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [ ] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [ ] 2.3 Confirmar rutas destino antes de crear archivos.
- [ ] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end.
- [ ] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [ ] 3.1 Completar specs/jira-scrum-399/spec.md con requisitos finales.
- [ ] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [ ] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [ ] 4.1 Controller solo en DocuArchi.Api si aplica.
- [ ] 4.2 DTOs solo en MiApp.DTOs si aplica.
- [ ] 4.3 Models solo en MiApp.Models si aplica.
- [ ] 4.4 Services/UseCases solo en MiApp.Services si aplica.
- [ ] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions.
- [ ] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs.
- [ ] 4.7 Si crea o actualiza API, implementar manejo de errores con AppResponses<T>, Code, UserMessage, requestId, sanitizacion y sin ex.Message crudo hacia frontend.

## 5. Documentacion Tecnica

Trazabilidad adicional: `D-02` = la documentación se reconcilia después de implementar y toma el código final como única fuente técnica; `RQ-04` = requisito explícito de entregar un flujo completo Cliente → Controller → Service → Repository → Respuesta, con decisiones, seguridad y errores reales.

- [ ] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [ ] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva.
- [ ] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [ ] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.
- [x] 5.5 [S] Delimitar los repositorios y módulos implementados que respaldan el flujo técnico. Área/archivos: código final en `DocuArchi.Api/`, `MiApp.Services/`, `MiApp.Repository/`, `MiApp.DTOs/` y documentación SCRUM-399. Origen: D-02, RQ-04. Verificación: el documento enumera únicamente repositorios y rutas inspeccionados y marca expresamente cualquier elemento que no pueda verificarse.
- [x] 5.6 [M] Crear el diagrama textual detallado Cliente → Controller → Service → Repository → Respuesta con cajas, flechas y decisiones. Área/archivos: `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-399-instrumentos-calculo-retencion/03-Flujo-Tecnico-Detallado.md`. Origen: D-02, RQ-04. Verificación: cada bloque contiene nombres exactos de clases y métodos implementados, parámetros con tipos, retornos, validaciones, reglas de negocio, seguridad, filtros y resultados obtenidos directamente del código final.
- [x] 5.7 [M] Representar todos los caminos alternativos implementados en el diagrama. Área/archivos: `03-Flujo-Tecnico-Detallado.md`. Origen: D-02, RQ-04. Verificación: el flujo muestra bifurcaciones TRD/TVD, presencia o ausencia de subserie/configuración, autenticación/autorización efectiva y cada salida de error con su HTTP y código funcional real; no incluye decisiones propuestas o no implementadas.
- [x] 5.8 [S] Incorporar trazabilidad verificable entre cada bloque del diagrama y el código fuente. Área/archivos: `03-Flujo-Tecnico-Detallado.md`, inventario técnico SCRUM-399. Origen: D-02, RQ-04. Verificación: controller, servicios, repositorios, DTOs y métodos referencian repositorio y ruta relativa reales, y cada método pertenece a la clase o interfaz indicada.
- [x] 5.9 [S] Reconciliar el diagrama después de finalizar código, pruebas y composición DI. Área/archivos: documentación técnica SCRUM-399 y diff final multirrepositorio. Origen: D-02, RQ-04. Verificación: una revisión contra el commit funcional final elimina nombres provisionales, confirma firmas/retornos y registra inconsistencias o pendientes sin declarar cobertura no comprobada.
- [ ] 5.10 [M] Validar automáticamente las referencias estructurales del diagrama reutilizando la infraestructura documental existente. Área/archivos: `Diagramas/`, contrato documental y `tests/TramiteDiasVencimiento.Tests/`. Origen: D-02, RQ-04. Verificación: la prueba falla ante diagrama requerido ausente, sintaxis inválida, clase/método/DTO inexistente, propietario incorrecto o firma discordante, y pasa contra el código compilado final.

## 6. Pruebas

Trazabilidad de esta sección: `D-01` = enfoque end-to-end definido en `design.md`; `RQ-01` = reglas backend y de pruebas exigidas por `specs/jira-scrum-399/spec.md`; `RQ-02` = escenarios TRD/TVD y errores obligatorios del requerimiento Jira; `RQ-03` = requisito explícito de ejecutar y conservar evidencia de una E2E real para SCRUM-399.

- [ ] 6.1 Ejecutar build.
- [ ] 6.2 Ejecutar tests unitarios/focales.
- [ ] 6.3 Ejecutar contract tests si toca API/DTO/JSON.
- [ ] 6.4 Ejecutar DI tests si toca composicion.
- [ ] 6.5 [S] Inventariar la cobertura E2E existente antes de crear un runner nuevo. Área/archivos: `Tools/e2e-agent/`. Origen: D-01, RQ-01, RQ-03. Verificación: ejecutar `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-399 --format json` y registrar runner reutilizable, brecha encontrada y decisión tomada.
- [ ] 6.6 [M] Crear o adaptar un runner E2E vivo para el endpoint de retención sin duplicar infraestructura existente. Área/archivos: `Tools/e2e-agent/test/`, `Tools/e2e-agent/run-scrum399-real.ps1`. Origen: D-01, RQ-02, RQ-03. Verificación: el runner inicia o consume la API real, obtiene JWT por el mecanismo existente y no usa mocks del Controller, Service, Repository ni base de datos.
- [ ] 6.7 [M] Descubrir fixtures positivos TRD y TVD desde la base configurada sin insertar ni modificar datos. Área/archivos: `Tools/e2e-agent/`, conexiones locales existentes. Origen: D-01, RQ-02, RQ-03. Verificación: registrar identificadores sanitizados de instrumento, serie y subserie realmente vigentes, junto con los años de retención leídos de MySQL.
- [ ] 6.8 [M] Validar el camino positivo TRD contra API y persistencia reales. Área/archivos: runner E2E SCRUM-399. Origen: D-01, RQ-02, RQ-03. Verificación: HTTP 200 y fechas de gestión/central iguales al cálculo independiente basado en `fechaBase` y configuración recuperada de MySQL.
- [ ] 6.9 [M] Validar el camino positivo TVD con subserie contra API y persistencia reales. Área/archivos: runner E2E SCRUM-399. Origen: D-01, RQ-02, RQ-03. Verificación: HTTP 200, retención central coincidente con MySQL y retención de gestión `null` cuando la configuración legacy no la calcula.
- [ ] 6.10 [M] Cubrir caminos alternativos y seguridad de la operación real. Área/archivos: runner E2E SCRUM-399. Origen: D-01, RQ-01, RQ-02, RQ-03. Verificación: comprobar configuración ausente sin fechas inventadas y respuestas reales 400 para fecha inválida, 401 sin JWT y 404 para serie inexistente.
- [ ] 6.11 [S] Ejecutar la suite E2E real y conservar evidencia sanitizada. Área/archivos: `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-399-instrumentos-calculo-retencion/Evidencias/`, `05-Pruebas.md`. Origen: D-01, RQ-03. Verificación: comando finaliza con código 0 y evidencia JSON/HTML registra fecha, duración, total, aprobadas, fallidas, omitidas y parámetros funcionales sin tokens, credenciales, cadenas de conexión ni SQL sensible.
- [ ] 6.12 [S] Incorporar el runner SCRUM-399 al flujo de CI existente o documentar un bloqueo reproducible. Área/archivos: `.github/workflows/`, documentación técnica SCRUM-399. Origen: D-01, RQ-01, RQ-03. Verificación: workflow ejecutado con resultado trazable; si la infraestructura impide ejecutarlo, registrar causa y enlace/log sin afirmar que la E2E pasó en CI.

## 7. Revision Arquitectonica Antes De Publish

- [ ] 7.1 Ejecutar revision contra backend-architecture-review.
- [ ] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [ ] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish.

## 8. Publicacion

- [ ] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. <!-- opsxj:post-publish -->
- [ ] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->
