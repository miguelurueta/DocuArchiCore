## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-399 y confirmar alcance. Alcance refinado a validación documental transversal de SCRUM-398.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones. Solo DocuArchiCore cambia; satélites son trazabilidad.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo. No aplica: no se crea modelo ni tabla.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo. DocuArchiCore documenta/valida; satélites no cambian.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end. Validación documental de API existente, sin cambio funcional.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-399/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica. No aplica cambio: implementación SCRUM-398 inspeccionada.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica. No aplica cambio: implementación SCRUM-398 inspeccionada.
- [x] 4.3 Models solo en MiApp.Models si aplica. No aplica: no existe cambio de modelo.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica. No aplica cambio: implementación SCRUM-398 inspeccionada.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions. Implementación existente verificada, sin cambio SCRUM-399.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs. Registro modular existente verificado; sin DI nuevo.
- [x] 4.7 Si crea o actualiza API, implementar manejo de errores con AppResponses<T>, Code, UserMessage, requestId, sanitizacion y sin ex.Message crudo hacia frontend. Contrato existente verificado; no se actualiza API.

## 5. Documentacion Tecnica

Trazabilidad adicional: `D-02` = la documentación se reconcilia después de implementar y toma el código final como única fuente técnica; `RQ-04` = requisito explícito de entregar un flujo completo Cliente → Controller → Service → Repository → Respuesta, con decisiones, seguridad y errores reales.

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/. Ruta SCRUM-399 creada.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva. No aplica: no es FIX.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.
- [x] 5.5 [S] Delimitar los repositorios y módulos implementados que respaldan el flujo técnico. Área/archivos: código final en `DocuArchi.Api/`, `MiApp.Services/`, `MiApp.Repository/`, `MiApp.DTOs/` y documentación SCRUM-399. Origen: D-02, RQ-04. Verificación: el documento enumera únicamente repositorios y rutas inspeccionados y marca expresamente cualquier elemento que no pueda verificarse.
- [x] 5.6 [M] Crear el diagrama textual detallado Cliente → Controller → Service → Repository → Respuesta con cajas, flechas y decisiones. Área/archivos: `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-399-instrumentos-calculo-retencion/03-Flujo-Tecnico-Detallado.md`. Origen: D-02, RQ-04. Verificación: cada bloque contiene nombres exactos de clases y métodos implementados, parámetros con tipos, retornos, validaciones, reglas de negocio, seguridad, filtros y resultados obtenidos directamente del código final.
- [x] 5.7 [M] Representar todos los caminos alternativos implementados en el diagrama. Área/archivos: `03-Flujo-Tecnico-Detallado.md`. Origen: D-02, RQ-04. Verificación: el flujo muestra bifurcaciones TRD/TVD, presencia o ausencia de subserie/configuración, autenticación/autorización efectiva y cada salida de error con su HTTP y código funcional real; no incluye decisiones propuestas o no implementadas.
- [x] 5.8 [S] Incorporar trazabilidad verificable entre cada bloque del diagrama y el código fuente. Área/archivos: `03-Flujo-Tecnico-Detallado.md`, inventario técnico SCRUM-399. Origen: D-02, RQ-04. Verificación: controller, servicios, repositorios, DTOs y métodos referencian repositorio y ruta relativa reales, y cada método pertenece a la clase o interfaz indicada.
- [x] 5.9 [S] Reconciliar el diagrama después de finalizar código, pruebas y composición DI. Área/archivos: documentación técnica SCRUM-399 y diff final multirrepositorio. Origen: D-02, RQ-04. Verificación: una revisión contra el commit funcional final elimina nombres provisionales, confirma firmas/retornos y registra inconsistencias o pendientes sin declarar cobertura no comprobada.
- [x] 5.10 [M] Validar automáticamente las referencias estructurales del diagrama reutilizando la infraestructura documental existente. Área/archivos: `Diagramas/`, contrato documental y `tests/TramiteDiasVencimiento.Tests/`. Origen: D-02, RQ-04. Verificación: 4/4 pruebas aprobadas contra assemblies compilados.

## 6. Pruebas

Trazabilidad de esta sección: `D-01` = enfoque end-to-end definido en `design.md`; `RQ-01` = reglas backend y de pruebas exigidas por `specs/jira-scrum-399/spec.md`; `RQ-02` = escenarios TRD/TVD y errores obligatorios del requerimiento Jira; `RQ-03` = reutilizar la E2E real aprobada en SCRUM-398 y reejecutarla únicamente si existe un cambio funcional o la evidencia deja de ser aplicable.

- [x] 6.1 Ejecutar build. `workspace:reconstruct`: Build PASS y ApiValidation PASS.
- [x] 6.2 Ejecutar tests unitarios/focales. Resultado focal: 10/10 aprobadas.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON. Cubiertos por suite focal y contrato documental; sin contrato funcional nuevo.
- [x] 6.4 Ejecutar DI tests si toca composicion. Prueba DI existente incluida en 10/10; sin composición nueva.
- [x] 6.5 [S] Confirmar que SCRUM-399 no cambia el comportamiento validado por la E2E de SCRUM-398. Área/archivos: diffs de `DocuArchi.Api/`, `MiApp.Services/`, `MiApp.Repository/`, `MiApp.DTOs/`, DI y configuración. Origen: D-01, RQ-01, RQ-03. Verificación: checkouts limpios en los commits funcionales de SCRUM-398; no existe diff funcional SCRUM-399.
- [x] 6.6 [S] Reutilizar la evidencia E2E real de SCRUM-398 cuando la equivalencia funcional esté confirmada. Área/archivos: `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-398-instrumentos-calculo-retencion/Evidencias/`, documentación SCRUM-399. Origen: D-01, RQ-02, RQ-03. Verificación: evidencia enlazada y aplicabilidad documentada en `05-Pruebas.md`.
- [x] 6.7 [S] Decidir de forma reproducible si la E2E debe reejecutarse. Área/archivos: diff funcional y registro de pruebas SCRUM-399. Origen: D-01, RQ-01, RQ-03. Verificación: no reejecutada; evidencia SCRUM-398 vigente y sin cambios funcionales.
- [x] 6.8 [S] Ejecutar las pruebas automáticas de documentación propias de SCRUM-399. Área/archivos: contrato de diagramas y `tests/TramiteDiasVencimiento.Tests/`. Origen: D-01, RQ-01, RQ-03. Verificación: 4 aprobadas, 0 fallidas, 0 omitidas; no se presentan como nueva E2E.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish. No se identificaron hallazgos bloqueantes; los riesgos residuales quedan documentados.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. Publicación docs_only completada; satélites diferidos como traceability_only. <!-- opsxj:post-publish -->
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. Registrados en la documentación técnica final y architecture-review.json. <!-- opsxj:post-publish -->
