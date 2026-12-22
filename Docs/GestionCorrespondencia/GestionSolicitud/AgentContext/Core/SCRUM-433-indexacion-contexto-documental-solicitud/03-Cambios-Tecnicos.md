Implementación vigente: [perfiles Office/OCR y resultados reales](26-Resultado-Perfiles-Office-Y-Regresion.md).604 pruebas aprobadas/0fallos/59guardas omitidas,LEG112 y E2E Office/OCR reales aprobadas. Pendientes del SCRUM: multiarchivo mixto, invalidaciones de negocio E2E, revisión visual integral y CI/reconstrucción inmutable. Los documentos previos conservan resultados históricos de sus snapshots.

# Implementación y composición

Services añade SolicitudDocumentalContextIndexingService, disponibilidad persistida sin texto y transporte interno de inventario/causa con JsonIgnore. Repository añade referencia de tarea, demanda de documento sobre el backfill existente, lookup exacto de evento y lectura de referencias que excluye chunk_text del SELECT. Api añade registros scoped en la extensión modular existente. Models incorpora tipos internos de seguimiento/actor/lease y extensión compatible de proyección. Api también integra el reconciliador en los workers OCR/Office existentes. DTOs, Abstractions, Program.cs y workflows no cambian.

El inventario legacy se consulta con Page=1, PageSize=201, filtros y parámetros derivados del contexto autorizado. Más de 200 o listado incompleto produce rechazo antes de preparar o escribir. No se introduce reconciliación masiva paginada ni se trata una página como inventario completo; ampliar ese límite exige otra estrategia probada.

La disponibilidad persistida reusa ContentVersion y DedupeKey del núcleo como versión y referencia de extracción. FragmentId conserva la ReferenceKey canónica del lector común; SourceFileRef toma el ID persistido del archivo del manifiesto. No se deriva una referencia de extracción propia del contexto ni se copia texto.

Una intención/carga candidata no sustituye la comprobación física y la autorización al leer. Este componente consulta metadata confirmada y rechaza cambios observados de intención/referencias/política. La lectura posterior de texto debe seguir pasando por el lector común autorizado que comprueba archivos/artefactos. No se afirma que la doble lectura elimine cualquier carrera entre última comprobación y commit.

El caso de uso conserva admisión interna autorizada y confirma seguimiento durable en el commit de proyección. Los workers OCR/Office existentes consultan pendientes, reconstruyen actor contra cuentas actuales y repiten listado/ACL/disponibilidad con fencing. La preparación física sigue en el núcleo común. Ver21-Admision-Y-Reconciliacion.md para transacciones, errores y límites.


## Complemento tarea 9.13

La tarea 9.13 conserva tramos físicos del PDF o TXT/TSV en RespuestaHistoricalOcrResult.Paginas (JsonIgnore). El processor los transmite a CrearFragmentosPorPaginaAsync; cada chunk conocido pertenece a una página. Nuevas admisiones usan storage-files-v2-pages, con replay compatible de v1. No cambia Dapper ni necesita SQL.


## Aclaración de campos de respuesta — tarea 9.14

El repositorio selecciona solo cuatro columnas de respuesta. El servicio descarta sus referencias legacy incluso si un implementador compatible todavía las devuelve. La normalización del inventario usa ruta/tarea de entrada acreditada, manteniendo estable la identidad RA al añadir una respuesta opcional.

## Perfiles por procesador y conversión Windows

Ver25/26: catálogo, versión de perfil, snapshot, bloqueo/cupo, admisión/backfill/recuperación y perfil explícito del hijo. ProcessorType opcional se omite del JSON OCR nulo; se conserva ProfileVersion histórico. El conversor existente usa consola/proceso directo y perfil temporal corto con limpieza limitada para evitar el fallo MAX_PATH acreditado. No requiere DDL.
