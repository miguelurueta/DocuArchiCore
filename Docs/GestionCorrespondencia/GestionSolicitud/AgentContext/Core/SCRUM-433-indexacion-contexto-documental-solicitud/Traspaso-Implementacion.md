Implementación vigente: [admisión y reconciliación](21-Admision-Y-Reconciliacion.md). Seguimiento durable integrado en los workers existentes; E2E real de recuperación automática aprobada para dos documentos. Regresión249, focal53 y aceptación MySQL controlada aprobadas; Office/multiarchivo, invalidaciones de negocio E2E y CI/reconstrucción siguen pendientes. Los documentos13/15/18/19/20 conservan resultados históricos de sus propios snapshots.

# Traspaso de implementación — SCRUM-433

Coordinador: rama `scrum-433-agente-redactor-respuesta-indexacion`, PR #822. Leer `openspec/context/multi-repo-context.md` regenerado y los artefactos de este cambio. `ID_RESPUESTA_RADICADO` de `ra_respuesta_radicado` es la referencia opcional aclarada por el usuario; no restringir RA/WF a esta tabla.

Obligaciones explícitas para los repos hermanos (AGENTS del coordinador no se hereda):

- [AGENTS.md](../../../../../../AGENTS.md).
- [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md): métodos nuevos/modificados en español, acción y objeto, Async, XML útil en métodos/interfaces/constructores públicos y privados, parámetros y retornos reales. Justificar compatibilidad por miembro y revisar significado con hashes en architecture-review.json.codeReadabilityReview. No renombrado general histórico.
- [DOC-01..08 y radiografia-v1](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md): carpeta propia, rutas/firmas/clases con miembros reales, secuencias por API afectada y flujo textual del proceso; visor y SVG/PNG revisados. Validación local y evidencia vigente, sin nuevos jobs CI.
- [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md): conservar causa original y cancelación, sanitizar antes de truncar, correlación sin secretos/contenido/rutas/SQL. Si cambia contrato/errores HTTP, ejecutar pruebas serializadas, compatibilidad, correlación y Production y registrar evidencia por requisito en architecture-review.json.apiErrorReview con código/prueba/resultado/comandos/hashes y commits revisados. Sin nueva API por defecto; declarar aplicabilidad interna justificada.

Rutas: Services/GestionCorrespondencia/GestionSolicitud/AgentContext para caso de uso e inventario interno; DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud para metadata y preparación comunes. Repository en módulos correspondientes, DapperCrudEngine/QueryOptions parametrizados, sin EF ni duplicación del listado legacy. Api solo composición modular/host si se habilita; no modificar configuración personal, Program.cs o workflows.

Reutilizar las cinco tablas de 432. No ejecutar DDL: el usuario aplica SQL. Inventario >200 o incompleto se rechaza antes de mutar contexto; no tratar páginas como instantáneas completas. Extender preparación existente para rango de un documento, sin barrido implícito de gabinete. La lectura del contexto online sigue sin disparar trabajos.

Ampliación autorizada, tarea 9.13: [conservar la página física real del OCR](14-Tarea-Trazabilidad-Pagina-OCR.md), desde el productor compartido hasta chunks, lector y referencias del índice. No asignar 1 por defecto, no deducirla del orden de chunks ni rellenar históricos por suposición. Exigir regresión y E2E real de una/varias páginas, vacías, fragmentación, solapamiento y procedencia desconocida. El PASS anterior de extracción/referencias no cubre este requisito. Revisar el impacto concreto de contratos y repos antes de implementarlo, aplicando explícitamente las normas enlazadas arriba.

Pruebas en Core: regresión 431/432, unidad/aceptación del nuevo proceso, integración DB propia y extensión de runners existentes; conservar entradas/salidas y tablas antes/después sanitizadas. No llamar E2E a dobles. No cerrar pruebas de lectura preparada de fases posteriores ni afirmar vigencia física solo por una fila candidata. Exigir CI remota en cada repo con código y reconstrucción inmutable antes de merge; conservar los commits finalmente revisados en las evidencias del SCRUM.


## Aclaración vinculante del usuario: campos válidos de respuesta

En SCRUM-433, ra_respuesta_radicado aporta exclusivamente ID_RESPUESTA_RADICADO, RADICADO, ID_REMIT_DEST_INT e ID_AREA. ID_RUTA_WF, ID_TAREA_WF, GABINETE e ID_IMAGEN de esa tabla se descartan: no sirven para resolver contexto, restringir documentos, comparar referencias o formar identidad del índice. La ruta/tarea se acredita desde el request/origen Workflow y el gabinete desde el resolutor canónico; la entrada de Gestión de respuestas sin referencias Workflow explícitas conserva resolución por Radicación autorizada. No deducir referencias ni relajar estados/asignación/ACL. No cambiar columnas físicas ni rellenar datos para forzar un E2E.

Se conserva el DTO público y las propiedades históricas del modelo de lectura por compatibilidad C#; el SELECT excluye las cuatro columnas y Services no consulta sus propiedades. Los tests deben suministrar metadata legacy contradictoria para demostrar su descarte, además de comprobar SQL, coherencia de radicado/propiedad, identidad estable y errores Production.


## Incremento de observabilidad de tarea9.12

MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/Indexing/SolicitudDocumentalContextIndexingService.cs incorpora cobertura completa en el log de commit y decisiones/referencias opacas en Debug. Aplicar expl?citamente [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) seg?n alcance, adem?s de AGENTS.md del coordinador; los repos hermanos no las heredan. Las rutas can?nicas desde Core son Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md, Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md y Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md. No cambia HTTP ni introduce SQL. Evidencia por hashes en Evidencias/Observabilidad-Indexador y architecture-review.json; 235 regresiones/33 focales/46 miembros LEG aprobados localmente. E2E previo conserva snapshot anterior al logging. Commit inmutable y CI por repo a?n pendientes.
