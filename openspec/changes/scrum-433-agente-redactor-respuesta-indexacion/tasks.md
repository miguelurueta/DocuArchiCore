## 1. Discovery

- [x] 1.1 Revisar Jira SCRUM-433 y el prompt 03; alcance de indexacion de fondo, sin nueva API obligatoria.
- [x] 1.2 Inventariar repos/componentes y rutas previstas en 10-Exploracion-Y-Plan.md; revisar impacto definitivo tras resolver brechas.
- [x] 1.3 Revisar estructura versionada y limites de las cinco tablas de SCRUM-432; no se requiere solicitar otra tabla en esta exploracion ni se ejecuto SQL.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Definir responsabilidades previstas: Services/caso de uso, Repository/reconciliacion, Models/internos, Api/DI-host, Core/pruebas-docs; DTOs sin cambio publico previsto.
- [x] 2.3 Registrar rutas canonicas previstas sin crear codigo de produccion antes de resolver contratos pendientes.
- [x] 2.4 Clasificar como proceso de fondo y reconciliacion end to end; sin nuevo endpoint obligatorio ni cambio HTTP de 431 por defecto.
- [x] 2.5 Crear carpeta propia Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud y enlazar 431/432.

## 3. Especificacion

- [x] 3.1 Refinar specs/jira-scrum-433/spec.md con requisitos de dominio y decisiones pendientes explicitas; no aprobar implementacion inexistente.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Definir escenarios de aceptacion testables y matriz de regresion/E2E; ejecucion pendiente.

## 4. Implementacion Por Repo

- [x] 4.1 Controller: sin endpoint nuevo. Api registra DI modular y reutiliza los workers OCR/Office existentes.
- [x] 4.2 DTOs: sin cambio; se conserva contrato HTTP 431.
- [x] 4.3 Models: tipos internos de seguimiento/actor/lease y extensión compatible de proyección432, sin nuevo DTO público.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs.
- [x] 4.7 Si crea o actualiza API, implementar manejo de errores con AppResponses<T>, Code, UserMessage, requestId, sanitizacion y sin ex.Message crudo hacia frontend.
- [x] 4.8 Aplicar LEG-01..08 de Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md: nombres descriptivos en espanol (verbo y objeto/finalidad), Async y XML util en metodos publicos/privados, interfaces y constructores incluidos primarios. summary explica comportamiento, param coincide con cada parametro real y returns describe resultados. Excepciones de nombre justificadas por compatibilidad; sin renombrado general historico.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.
- [x] 5.5 Aplicar DOC-01..08 de Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md al cierre: contrastar documentacion existente con codigo, declarar alcance y diagramas requeridos en documentation-local.json de cada carpeta, inventario/casos de uso en diagram-contract.json y politica local-documentation.json del cambio. No reconstruir documentacion por duplicado ni modificar CI.
- [x] 5.6 Obligatorio radiografia-v1: crear 04-Funciones-Resumen.md con Repo, Ruta, Funcion y Responsabilidad. Mostrar atributos/propiedades y operaciones reales en clases, con members ligados a simbolos y propietario. Una secuencia principal por verbo/ruta, con endpoint y viewRole endpoint, accion real y diagramas adicionales registrados en requiredDiagrams.
- [x] 5.7 Orden, parámetros, retornos y errores contrastados con fuentes vigentes. Secuencia02 sin llamada duplicada y con commit/rollback separados; funciones locales en inventario y notas del método contenedor, sin atribuirlas como métodos de instancia. Alcance de colaboradores y callbacks/serialización documentado en Revision-Calidad-Documental.md.
- [x] 5.8 Inspección visual integral de121vistas:111clases en19hojas y10vistas de secuencia/flujo/estado. Visor, selección, zoom y ajuste verificados;243hashes vigentes y hojas en Evidencias/Multiarchivo/revision-visual.json.
- [x] 5.9 Documentar JSON entrante/saliente, errores y su identificacion en codigo. Si se declara E2E ejecutado, aportar comandos, entradas/salidas reales y tablas antes/despues cuando aplique, con hashes en qualityReview.e2e: un ejemplo, mock o supuesto no es E2E real. Si no se ejecuto, declararlo con motivo. Incluir SQL de creacion/migracion cuando corresponda en qualityReview.sql, o justificar no aplicabilidad.

## 6. Pruebas

- [x] 6.1 Ejecutar build.
- [x] 6.2 Ejecutar tests unitarios/focales.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON.
- [x] 6.4 Ejecutar DI tests si toca composicion.
- [x] 6.5 Ejecutar inventarios E2E locales scope SCRUM-433 y solicitud; registrar salidas y decision de extender runners 431/432/452/453. No equivale a E2E ejecutado.
- [x] 6.6 Ejecutar npm.cmd --prefix Tools/jira-open run opsxj:code-readability -- -RequestPath <request.json> sobre repositorios/base del cambio; inspeccionar inventario y exclusiones, corregir nombres genericos y XML ausente/vacio/inconsistente. No confundir estructura valida con significado correcto.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [ ] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [x] 7.3 Declarar apiErrorReview.scope y reason; para APIs nuevas o cambios de errores aportar evidencia de codigo, pruebas ejecutadas y resultados por ERR-01..08 con SHA256. Un PASS textual no acredita implementacion.
- [ ] 7.4 Corregir hallazgos bloqueantes antes de orchestrate:publish.
- [x] 7.5 Revisar significado en espanol, comportamiento, errores y efectos por miembro afectado; registrar reviewedBy, reviewedAtUtc, id, sourceHash, status y explanation en architecture-review.json.codeReadabilityReview; justificar nombres impuestos por framework/dependencia/contrato. Ejecutar validador con -Verify antes de publish. Traspasar explicitamente LEG-01..08 y AGENTS.md a repos hermanos.
- [x] 7.6 Ejecutar validacion documental final solo local: npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath <documentation-local.json>. Corregir diagramas/simbolos/firmas/inventario/casos y pendientes; conservar reporte vigente por hashes. La prueba estructural no demuestra fidelidad completa del comportamiento. Sin tareas nuevas en CI.

## 8. Publicacion

- [ ] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. <!-- opsxj:post-publish -->
- [ ] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->

## 9. Contratos Y Recorrido Especificos De SCRUM-433

- [x] 9.1 Resolver contrato comun de disponibilidad/version/referencias OCR y Office sin devolver texto ni ejecutar trabajo fisico desde el indexador; conservar identidad y referencias del nucleo real.
- [x] 9.2 Preparación común y seguimiento durable confirmados con el índice; worker existente recuperó lease del evento254 y contexto30 quedó ready con dos documentos sin segunda llamada manual. Evidencia en21-Admision-Y-Reconciliacion.md.
- [x] 9.3 Resolver tarea sola por ruta/actor persistidos sin debilitar HTTP. Aclaración del usuario aplicada: IdSolicitud nullable mapea la fila ID_RESPUESTA_RADICADO acreditada; RA/WF no lo requieren.
- [x] 9.4 Integrar seguimiento con workers existentes: actor/ámbito actuales, cinco reservas por ciclo, lease120s, fencing y recuperación. MySQL real controlado acredita rollback y agotamiento stale; E2E real acredita recuperación automática.
- [x] 9.5 Presupuesto actual explícito: rechazar inventario incompleto o superior a 200 antes de efectos; prueba de 201 aprobada. No se implementó barrido ilimitado ni se guarda cada página como completa.
- [x] 9.6 Regenerar contexto multi-repo y actualizar impacto/dependencias definitivos antes de cambios cruzados; transportar AGENTS, LEG, DOC y ERR explicitamente a hermanos.
- [x] 9.7 Implementar base habilitada de listado autorizado, identidad y asociaciones con estados/causas seguros; fallo de listado nunca es empty y fallo individual no rompe lote.
- [x] 9.8 Office8019 aprobado en26 y multiarchivo real8258/8259 aprobado en27: dos archivos por documento, cuatro trabajos OCR, contexto42 partial,4fragmentos/1051caracteres. Recuperación automática, versiones/referencias, SQL independiente, replay y originales intactos. Cobertura parcial honesta; no exige extracción completa de cualquier mezcla bajo un perfil.
- [x] 9.9 Reconciliar reemplazo, borrado, desvinculación, revocación y eventos duplicados/tardíos con revalidación upstream, CAS y checkpoint atómicos. Aceptación real:30(replays/CAS),33(reemplazo/borrado10077)y35(desvinculación/revocación con precondiciones SQL explícitas y reversibles). Caso35:6HTTP,contexto43/revisiones5–9,4referencias originales recuperadas,permiso/enlace restituidos,6archivos intactos y SQL independiente. No certifica API productora/454.
- [x] 9.10 Regresión vigente611aprobadas/0fallos/59guardas omitidas; focal47 aprobadas. Reproducción previa11PASS/1FAIL y aceptación MySQL histórica conservadas. Invalidaciones reales de negocio E2E permanecen en9.9.
- [x] 9.11 Runner509extendido y E2E real OCR completa: contexto30/evento254, dos documentos9701/9702, recuperación automática por host existente, cinco fragmentos/10.906caracteres, SQL independiente, replay y limpieza aprobados. No acredita Office ni lectura preparada434/435; ver21-Admision-Y-Reconciliacion.md.
- [ ] 9.12 Actualizar radiografia textual del recorrido y diagramas contra implementacion final; ejecutar DOC/LEG/ERR aplicables y CI remota por repo con codigo y reconstruccion inmutable antes de merge/cierre. Incremento de observabilidad resuelto localmente: once contadores, cobertura, contexto/revisión y decisiones con referencias opacas; 33 focales y 235 regresiones aprobadas. Ver 20-Observabilidad-Indexador.md. No cierra los demás controles de esta tarea.
- [x] 9.13 Conservar la página real del OCR desde la extracción hasta ra_ocr_text_chunk.page_number, las referencias comunes y ra_contex_solic_document_fragment.page_number. Obtenerla del productor y fragmentar por página acreditada, sin asignar 1 por defecto ni derivarla de chunk_index; mantener null cuando la página sea realmente desconocida. Incluir regresión/aceptación de una página, varias páginas con vacías intermedias, varios chunks por página, solapamiento y ausencia de metadata; reutilizar el E2E existente con datos reales y comprobar página en SQL, lector común e índice, además de texto/versiones/referencias. Evaluar compatibilidad e identidad/versionado antes de reprocesar; no actualizar históricos por suposición. Detalle y rutas en 14-Tarea-Trazabilidad-Pagina-OCR.md; corrección implementada y verificada (217 regresiones, E2E de una página hasta índice y cuatro páginas hasta lector común). Aceptación multipágina completada en contexto Workflow832 vigente: CORRESPO9701/9702, páginas1–4 del OCR137 hasta índice, SQL independiente e idempotencia; ver 19-Resultado-E2E-Multipagina-Hasta-Indice.md.

- [x] 9.14 Descartar de ra_respuesta_radicado ID_RUTA_WF, ID_TAREA_WF, GABINETE e ID_IMAGEN según aclaración del usuario. Leer solo identificador/radicado/responsable/área, resolver metadata desde RA/WF acreditados, mantener identidad sin valores legacy, probar SELECT/metadata contradictoria/seguridad/Production y actualizar documentación y E2E existentes.

## 10. Corrección Autorizada De Perfiles OCR Y Office

- [x] 10.1 Registrar alcance, contrato, consumidores, compatibilidad y traspaso explícito LEG/DOC/ERR; regenerar contexto multirrepositorio antes de editar.
- [x] 10.2 Implementar huella Office y validación de política por catálogo, conservando identidad/versiones OCR y sin DDL.
- [x] 10.3 Resolver el perfil correspondiente al formato en preparación/backfill, admisión y recuperación; respetar claves administrativas explícitas y rechazar incompatibilidades.
- [x] 10.4 Adaptar bloqueo/versionado/cupo y reintento del dispatcher al catálogo correcto; crear el hijo con el perfil de la intención y mantener atomicidad/idempotencia.
- [x] 10.5 Admitir perfil Office en administración de política conservando DTO/claims/HTTP/códigos; probar compatibilidad y ERR en Production.
- [x] 10.6 Ejecutar build, pruebas focales y regresiones OCR/Office, incluyendo límites, perfil inválido/desactivado, cambios de versión y cancelación.
- [x] 10.7 Repetir la E2E real8019 hasta texto/fragmentos/índice y reutilización; conservar SQL, entradas/salidas y cleanup sin tocar originales.
- [x] 10.8 Actualizar radiografía, diagramas y revisiones LEG/DOC/ERR por hashes; registrar límites y CI pendiente sin declarar cierre prematuro.
- [x] 10.9 Corregir el prerrequisito observado en la E2E Office Windows: perfil temporal corto/único para evitar MAX_PATH, helper existente de consola, ejecución directa y espera/cancelación; conservar proveedor/perfil/límites y limpiar solo el perfil propio. Verificar con diagnóstico comparado y E2E real, sin reemplazar el motor ni cambiar su configuración persistida.
## Estado Actual

60/65 tareas completadas. Corrección de acompañantes de cuatro/cinco dígitos implementada en Services y probada: build sin errores,611regresiones aprobadas/0fallos/59guardas omitidas,47focales y LEG117 verificado.

E2E multiarchivo real8258/8259 aprobada: contexto42 partial,2documentos/4archivos/4OCR/4fragmentos/1051caracteres,5casos/11HTTP. Por documento: un resultado low_quality y uno ready; se conserva partial sin rebajar umbrales. Recuperación automática, SQL independiente, referencias/versiones, replay y cleanup aprobados; originales intactos. Office8019 y OCR9701/9702 anteriores permanecen trazados en26. Ver27 y Evidencias/Multiarchivo/resultados.json.

121diagramas revisados integralmente y243hashes vigentes. Permanecen9.9 invalidaciones reales de negocio, DOC_PENDING por dichos pendientes y revisión de commits/CI remota por repo/reconstrucción inmutable. Sin publicación, merge ni cierre.

Continuación30:6casos E2E/11HTTP aprobados,cuatro replays con tablas idénticas y CAS obsoleto rechazado.68focales y7modos del runner aprobados. No se suma68a611por solapamiento.57/65 tareas;9.9permanecía abierta por cuatro casos;33acredita reemplazo/borrado.

Caso31 autorizado ejecutado: CONTABIL16166reemplazado200,borrado rechazado409DELETE_RADICADO_INVENTORY_BLOCKED yrestituido200.12HTTP,SQL independiente,dos auditorías yrestauración/archivos ajenos verificados. Contexto645,inventario incompleto ysin referencias previas:9.9 sigue pendiente;57/65tareas. Sin cambios de permisos/DDL/producción.

Continuación32: preflight de12reglas/seis combinaciones aprobado sin mutaciones ybaseline real10077aprobada(4casos/10HTTP,contexto44ready,OCR156,173caracteres/página1).141permite en preflight;136rechaza por propiedad. Plan33preparado; autorización de16166no se extiende a10077.57/65tareas,9.9abierta.

Continuación33autorizada: reemplazo/borradoCORRESPO10077HTTP200; contexto44empty/revisión8, asociación72stale/Linked=false, cero fragmentos y checkpoint8. SQL independiente aprobado,OCR156histórico173caracteres conservado, auditorías57626/57627, respaldos/otros archivos verificados. Fallo inicial del verificador preservado; corregido solo el test y repetida la comprobación posterior, sin repetir mutaciones.132focales/0fallos y seis guardas.9.9abierta solo por desvinculación/revocación reales;57/65tareas y CI/reconstrucción inmutable pendientes.

Continuación34: inspección SQL de solo lectura completada;19asociaciones con referencias,ningún ENLASE divergente.194/196tienen Gestión de respuesta0;136/141no acreditados como cuentas exclusivas. Exploración legacy descartada como dependencia por indicación del usuario; pruebas pendientes mediante runner/servicios/repositorios/workers .NET, con cambios de precondición reales, explícitos y reversibles. Sin mutaciones ni E2E nuevo.9.9sigue abierta,57/65tareas; evidencia en34-Preparacion-Desvinculacion-Y-Revocacion.md.

Continuación35: dos E2E reales .NET aprobados,6HTTP; desvinculación/revisión6 yrevocación403/stale/revisión8, restitución finalpartial/revisión9con4referencias originales. Cuatro DML parametrizados/una fila cada uno,sourcehash completo restituido,6archivos intactos,OCR152–155sin cambios. SQL independiente,132focales/0fallos y3guardas.9.9completada;58/65tareas. Pendientes commits/revisión final/CI/reconstrucción inmutable.

Cierre local35: DOC-01..08/radiografia-v1 PASS,851símbolos/121diagramas; corregidas tres funciones locales como notas del método contenedor,con firmas/símbolos conservados y seis exportaciones inspeccionadas.243hashes visuales vigentes. LEG117 Verify PASS y39fuentes/6ensamblados productivos sin cambios.5.5y7.6completadas;60/65tareas. Sin aprobación de commits/CI/merge por este PASS local.

- [ ] 9.15 Corregir el transporte del plan completo entre jobs ante el rechazo real de GitHub por 1.048.576 bytes. Mantener JSON íntegro/artefacto original, unidad/perfiles/checks, compatibilidad Base64 anterior y pruebas de plan real/5.000 rutas; ejecutar regresión OPSXJ y confirmar recepción en CI sin cambiar gates ni añadir validación documental local al workflow.
