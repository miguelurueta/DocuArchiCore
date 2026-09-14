## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-398 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo. (N/A: no se requiere entidad persistente nueva; la configuración se proyecta en rows internos del repositorio.)

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end. (API nueva y servicio interno reutilizable con validación E2E.)
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/. (`Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-398-instrumentos-calculo-retencion/`.)

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-398/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.
- [x] 3.4 [S] Revisar y confirmar la guia tecnica antes de iniciar cambios de producto. Área/archivos: `openspec/changes/scrum-398-calculo-retencion-instrmentos/implementation-guide.md`, rutas afectadas en API/DTOs/Services/Repository. Origen: D-04, D-05, D-06, RQ-04. Verificación: firmas, filtros y reglas confirmados contra código y legacy.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica.
- [x] 4.3 Models solo en MiApp.Models si aplica. (N/A: no se crea entidad persistente.)
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs.
- [x] 4.7 Si crea o actualiza API, implementar manejo de errores con AppResponses<T>, Code, UserMessage, requestId, sanitizacion y sin ex.Message crudo hacia frontend.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva. (N/A: API nueva.)
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.
- [x] 5.5 [M] Publicar el flujo aprobado como parte de la documentacion tecnica final y sincronizarlo con la implementacion terminada. Flujo, firmas, filtros, códigos y límite del consumo interno contrastados con código.
- [x] 5.6 [S] Enlazar el flujo tecnico final desde el resumen, los cambios tecnicos, el contrato API y el diagrama de secuencia. Enlaces relativos e inventario verificados.

## 6. Pruebas

- [x] 6.1 Ejecutar build.
- [x] 6.2 Ejecutar tests unitarios/focales.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON.
- [x] 6.4 Ejecutar DI tests si toca composicion.
- [x] 6.5 [S] Inventariar la cobertura E2E existente para SCRUM-398 antes de crear el runner. Área/archivos: `Tools/e2e-agent/`. Origen: D-01, RQ-03. Verificación: inventario ejecutado; confirmó `specificCoverageFound=false`, por lo que se creó runner dedicado.
- [x] 6.6 [M] Crear el runner vivo de retencion con autenticacion JWT real, descubrimiento no destructivo de casos TRD/TVD y precondiciones que fallen sin usar `skip`. Ejecutado contra API y MySQL reales: 1 aprobada, 0 omitidas.
- [x] 6.7 [M] Cubrir en el runner vivo los resultados positivos TRD y TVD usando configuracion real y `fechaBase` controlada. TRD por serie y TVD por subserie aprobados con fecha `2024-02-29`.
- [x] 6.8 [M] Cubrir en el runner vivo ausencia de configuracion, `fechaBase` invalida, serie inexistente y acceso anonimo. Escenarios aprobados con HTTP 200 warning, 400, 404 y 401; sin `unexpected_500`.
- [x] 6.9 [S] Generar y documentar evidencia sanitizada de la ejecucion E2E real. Evidencia JSON/HTML generada; inspección automática: cero marcadores sensibles.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review. Veredicto: aprobado con observaciones no bloqueantes.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish. Se agregaron prueba DI y documentos canónicos; no quedan hallazgos bloqueantes.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. Se publicaron e integraron los cinco PR requeridos. <!-- opsxj:post-publish -->
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. Entrega consolidada en la documentación técnica final y evidencia arquitectónica. <!-- opsxj:post-publish -->
