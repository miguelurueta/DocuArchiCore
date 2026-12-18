## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-431 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo. Esquema ra_respuesta_radicado ya aportado por el usuario; solo proyección de lectura, sin DDL.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-431/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica.
- [x] 4.3 Models solo en MiApp.Models si aplica.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs.
- [x] 4.7 Si crea o actualiza API, implementar manejo de errores con AppResponses<T>, Code, UserMessage, requestId, sanitizacion y sin ex.Message crudo hacia frontend.
- [x] 4.8 Aplicar LEG-01..08 de Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md: nombres descriptivos en espanol (verbo y objeto/finalidad), Async y XML util en metodos publicos/privados, interfaces y constructores incluidos primarios. summary explica comportamiento, param coincide con cada parametro real y returns describe resultados. Excepciones de nombre justificadas por compatibilidad; sin renombrado general historico.
- [x] 4.9 [M] Implementar y probar el adaptador interno de resolución/listado independiente del request HTTP. Área/archivos: `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalConsultaAdapter.cs; Tests/TramiteDiasVencimiento.Tests/SolicitudDocumentalConsultaAdapterTests.cs`. Origen: D-03, D-07, RQ-03. Verificación: contexto antes de listado, campos canónicos, fallo/causa/cancelación preservados y pruebas focales ejecutadas; sin afirmar HTTP ni E2E.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva. No aplica FIX: API nueva con carpeta propia SCRUM-431 y enlaces a dependencias previas.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.
- [x] 5.5 Aplicar DOC-01..08 de Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md al cierre: contrastar documentacion existente con codigo, declarar alcance y diagramas requeridos en documentation-local.json de cada carpeta, inventario/casos de uso en diagram-contract.json y politica local-documentation.json del cambio. No reconstruir documentacion por duplicado ni modificar CI.
- [x] 5.6 Obligatorio radiografia-v1: crear 04-Funciones-Resumen.md con Repo, Ruta, Funcion y Responsabilidad. Mostrar atributos/propiedades y operaciones reales en clases, con members ligados a simbolos y propietario. Una secuencia principal por verbo/ruta, con endpoint y viewRole endpoint, accion real y diagramas adicionales registrados en requiredDiagrams.
- [x] 5.7 Contrastar orden, parametros, retornos y errores con codigo: incluir filtros, middleware y helpers consumidos, distinguir callbacks MVC de llamadas del controlador, excepciones condicionales, cortocircuitos sin continuar la accion y serializacion posterior. Revisar colaboradores en qualityReview.endpoints; no esconder codigo como concepto ni afirmar radiografia completa con llamadas agrupadas sin justificar alcance.
- [x] 5.8 Entregar Diagramas/Visor.html con zoom y todas las vistas SVG/PNG legibles. Registrar revision semantica/visual vigente en Evidencias/Revision-Calidad-Documental.md y qualityReview.visualReview con SHA256. Declarar qualityPolicy radiografia-v1 en cada documentation-local.json; el gate local bloquea omisiones antes de publish.
- [x] 5.9 Documentar JSON entrante/saliente, errores y su identificacion en codigo. Si se declara E2E ejecutado, aportar comandos, entradas/salidas reales y tablas antes/despues cuando aplique, con hashes en qualityReview.e2e: un ejemplo, mock o supuesto no es E2E real. Si no se ejecuto, declararlo con motivo. Incluir SQL de creacion/migracion cuando corresponda en qualityReview.sql, o justificar no aplicabilidad.
- [x] 5.10 [M] Actualizar y entregar el flujo técnico textual contra la implementación final. Área/archivos: `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-431-base-contratos-contexto-documental/Diagramas/Flujo-Tecnico-Operacion.txt; Evidencias/Flujo-Textual/revision.json; documentation-local.json.requiredDocuments`. Origen: D-08, RQ-16. Verificación: cajas/flechas/decisiones Cliente→Controller→Service→Repository→Respuesta con clases/métodos/parámetros reales, roles/condiciones/filtros, errores y HTTP serializados contrastados; incluir la resolución real desde ra_respuesta_radicado, revisar commits/hashes y conservar el TXT en el mismo cambio. Actualización final contrastada con 132 pruebas y 11 intercambios E2E reales; evidencia en Evidencias/Flujo-Textual/revision.json.

## 6. Pruebas

- [x] 6.1 Ejecutar build.
- [x] 6.2 Ejecutar tests unitarios/focales.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON.
- [x] 6.4 Ejecutar DI tests si toca composicion.
- [x] 6.5 Si el cambio es grande o end to end, ejecutar primero el inventario local npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope <modulo-o-ticket> --format json y registrar en pruebas la decision/evidencia: runner vivo, escenario declarativo, flow generico, carga/concurrencia o justificacion de no aplica. El orquestador solo genera esta tarea; no ejecuta Node, login, API ni configuracion local.
- [x] 6.6 Ejecutar npm.cmd --prefix Tools/jira-open run opsxj:code-readability -- -RequestPath <request.json> sobre repositorios/base del cambio; inspeccionar inventario y exclusiones, corregir nombres genericos y XML ausente/vacio/inconsistente. No confundir estructura valida con significado correcto.

- [x] 6.7 Corregir el falso positivo de CancellationToken en parameters del inventario; ejecutar 9 casos específicos, 11 regresiones del guard y escaneo estricto sin baseline nuevo. Evidencia en Evidencias/Control-Publicacion/resultado.json.

- [x] 6.8 Ejecutar CI remoto exitoso en todos los repositorios con código y reconstrucción completa en Core mediante manifiesto inmutable; registrar SHA, runId, URL, conclusión y artefactos. Se ejecuta sobre ramas/PR publicados y es obligatorio antes de cada merge; las pruebas locales no sustituyen CI. <!-- opsxj:post-publish -->

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [x] 7.3 Declarar apiErrorReview.scope y reason; para APIs nuevas o cambios de errores aportar evidencia de codigo, pruebas ejecutadas y resultados por ERR-01..08 con SHA256. Un PASS textual no acredita implementacion.
- [x] 7.4 Corregir hallazgos bloqueantes antes de orchestrate:publish.
- [x] 7.5 Revisar significado en espanol, comportamiento, errores y efectos por miembro afectado; registrar reviewedBy, reviewedAtUtc, id, sourceHash, status y explanation en architecture-review.json.codeReadabilityReview; justificar nombres impuestos por framework/dependencia/contrato. Ejecutar validador con -Verify antes de publish. Traspasar explicitamente LEG-01..08 y AGENTS.md a repos hermanos.
- [x] 7.6 Ejecutar validacion documental final solo local: npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath <documentation-local.json>. Corregir diagramas/simbolos/firmas/inventario/casos y pendientes; conservar reporte vigente por hashes. La prueba estructural no demuestra fidelidad completa del comportamiento. Sin tareas nuevas en CI.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. <!-- opsxj:post-publish -->
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->
