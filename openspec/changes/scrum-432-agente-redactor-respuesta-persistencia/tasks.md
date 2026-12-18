## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-432 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Contrastar el esquema real de las cinco tablas antes de cerrar modelos o migracion. Tras «aplicado» del usuario se verificaron con SELECT las cinco tablas InnoDB, 100 columnas, 22 indices requeridos y dos FK en MySQL 5.1.37; evidencia en Evidencias/Sql/Verificacion-Aplicacion. No se ejecuto DDL por el agente.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-432/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 No aplica Controller nuevo: fase interna de persistencia; endpoint de SCRUM-431 intacto.
- [x] 4.2 No aplica DTO HTTP: comandos internos solo en Models.
- [x] 4.3 Models solo en MiApp.Models si aplica.
- [x] 4.4 No aplica Service nuevo: el indexador consumidor corresponde a fase dependiente.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions.
- [x] 4.6 No hay composicion runtime nueva: el consumidor dependiente registrara los repositorios en la extension de su modulo. Pruebas instancian el motor y factoria existentes; no se altera Program.cs.
- [x] 4.7 Sin cambio HTTP; diagnosticos internos controlados y causas privadas verificados por pruebas. ERR HTTP conserva evidencia y regresion de SCRUM-431, sin anticipar lector integrado.
- [x] 4.8 Aplicar LEG-01..08 de Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md: nombres descriptivos en espanol (verbo y objeto/finalidad), Async y XML util en metodos publicos/privados, interfaces y constructores incluidos primarios. summary explica comportamiento, param coincide con cada parametro real y returns describe resultados. Excepciones de nombre justificadas por compatibilidad; sin renombrado general historico.
- [x] 4.9 Preparar 001-inventario-esquema-contexto-solicitud.sql y 002-crear-tablas-contexto-solicitud.sql en la carpeta propia SCRUM-432, con instrucciones de aplicacion manual por el usuario y revision estatica con hashes. No ejecutar DDL ni declarar pruebas de motor/E2E por inspeccion de archivos.
- [x] 4.10 Resolver necesidad de migracion contra el esquema real: despues de la aplicacion informada por el usuario, la estructura actual coincide con el contrato entregado y las cinco tablas estan vacias. No se requiere adaptacion estructural adicional para este contrato. No se afirma el estado anterior ni se aplican ALTER, backfill o borrados supuestos.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.
- [x] 5.5 Aplicar DOC-01..08 de Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md al cierre: contrastar documentacion existente con codigo, declarar alcance y diagramas requeridos en documentation-local.json de cada carpeta, inventario/casos de uso en diagram-contract.json y politica local-documentation.json del cambio. No reconstruir documentacion por duplicado ni modificar CI.
- [x] 5.6 Obligatorio radiografia-v1: crear 04-Funciones-Resumen.md con Repo, Ruta, Funcion y Responsabilidad. Mostrar atributos/propiedades y operaciones reales en clases, con members ligados a simbolos y propietario. Una secuencia principal por verbo/ruta, con endpoint y viewRole endpoint, accion real y diagramas adicionales registrados en requiredDiagrams.
- [x] 5.7 Contrastar orden, parametros, retornos y errores con codigo: incluir filtros, middleware y helpers consumidos, distinguir callbacks MVC de llamadas del controlador, excepciones condicionales, cortocircuitos sin continuar la accion y serializacion posterior. Revisar colaboradores en qualityReview.endpoints; no esconder codigo como concepto ni afirmar radiografia completa con llamadas agrupadas sin justificar alcance.
- [x] 5.8 Entregar Diagramas/Visor.html con zoom y todas las vistas SVG/PNG legibles. Registrar revision semantica/visual vigente en Evidencias/Revision-Calidad-Documental.md y qualityReview.visualReview con SHA256. Declarar qualityPolicy radiografia-v1 en cada documentation-local.json; el gate local bloquea omisiones antes de publish.
- [x] 5.9 Documentar JSON entrante/saliente, errores y su identificacion en codigo. Si se declara E2E ejecutado, aportar comandos, entradas/salidas reales y tablas antes/despues cuando aplique, con hashes en qualityReview.e2e: un ejemplo, mock o supuesto no es E2E real. Si no se ejecuto, declararlo con motivo. Incluir SQL de creacion/migracion cuando corresponda en qualityReview.sql, o justificar no aplicabilidad.

## 6. Pruebas

- [x] 6.1 Ejecutar build.
- [x] 6.2 Ejecutar tests unitarios/focales.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON.
- [x] 6.4 Ejecutar DI tests si toca composicion.
- [x] 6.5 Si el cambio es grande o end to end, ejecutar primero el inventario local npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope <modulo-o-ticket> --format json y registrar en pruebas la decision/evidencia: runner vivo, escenario declarativo, flow generico, carga/concurrencia o justificacion de no aplica. El orquestador solo genera esta tarea; no ejecuta Node, login, API ni configuracion local.
- [x] 6.6 Ejecutar npm.cmd --prefix Tools/jira-open run opsxj:code-readability -- -RequestPath <request.json> sobre repositorios/base del cambio; inspeccionar inventario y exclusiones, corregir nombres genericos y XML ausente/vacio/inconsistente. No confundir estructura valida con significado correcto.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [x] 7.3 Declarar apiErrorReview.scope y reason; para APIs nuevas o cambios de errores aportar evidencia de codigo, pruebas ejecutadas y resultados por ERR-01..08 con SHA256. Un PASS textual no acredita implementacion.
- [x] 7.4 Corregir hallazgos bloqueantes antes de orchestrate:publish.
- [x] 7.5 Revisar significado en espanol, comportamiento, errores y efectos por miembro afectado; registrar reviewedBy, reviewedAtUtc, id, sourceHash, status y explanation en architecture-review.json.codeReadabilityReview; justificar nombres impuestos por framework/dependencia/contrato. Ejecutar validador con -Verify antes de publish. Traspasar explicitamente LEG-01..08 y AGENTS.md a repos hermanos.
- [x] 7.6 Ejecutar validacion documental final solo local: npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath <documentation-local.json>. Corregir diagramas/simbolos/firmas/inventario/casos y pendientes; conservar reporte vigente por hashes. La prueba estructural no demuestra fidelidad completa del comportamiento. Sin tareas nuevas en CI.

## 8. Publicacion

- [ ] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. <!-- opsxj:post-publish -->
- [ ] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->
