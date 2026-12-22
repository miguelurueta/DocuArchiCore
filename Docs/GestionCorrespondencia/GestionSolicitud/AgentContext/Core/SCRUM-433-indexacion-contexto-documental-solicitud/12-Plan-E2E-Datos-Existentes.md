# Plan E2E completo sobre datos existentes — SCRUM-433

Se extiende el runner existente de SCRUM-509 con `--scrum433`, conservando su host Production, login normal, cliente HTTP, oráculo SQL independiente, comprobación de colas, huellas de filas previas, originales y restauración. La entrada interna del indexador reutiliza ComposicionIndexacionReal y el test de frame existente. No se agrega una API de indexación para aprobar la prueba.

Caso confirmado mediante SELECT y lectura física: gabinete CORRESPO, documento 10077, una página/1266 bytes PDF más XML, radicado 2600466700160, respuesta 767, actor 136. Actor 141 configura la política propia; no se cambian permisos ni relaciones documentales. Perfil existente pdf-scanned-or-corrupt-default, engine 1 OcrMyPdfLocal. La ejecución tiene scope nuevo propio y máximo de un documento. No se crean/copían originales ni se modifican filas de negocio.

Recorrido: login → consulta HTTP de contexto autorizada → política propia habilitada → indexador productivo con JWT validado → demanda durable exacta 10077 → host real despacha/prepara/procesa → lector común autorizado verifica artefactos/referencias → reconciliación del índice → reintento idempotente → política deshabilitada → reutilización del resultado sin nuevo trabajo. Workers arrancan únicamente con colas ajenas vacías y controles del runner existente.

Se conservan requests/responses sanitizados, frames/resultados/TRX, originales antes/después y huellas/filas de tablas antes/después. Los textos extraídos permanecen privados y en evidencia se identifican mediante hashes; referencias/versiones sí se comparan. Al finalizar se detiene el host, se restaura la política propia a inherit/sin pausa y se retienen derivados/auditoría. No DDL, SQL nuevo, cambios de RBAC ni fabricación de estados.

El driver de pruebas invoca el caso de uso interno con un token de login normal que valida firma, emisor, audiencia y vigencia contra el servidor. Esto no acredita admisión automática/host del indexador ni integración del futuro endpoint preparado, que continúan separados en el alcance. Solo el resultado observado podrá declararse aprobado.

## Caso multipágina completo con contexto Workflow vigente

Selección adicional contrastada con SELECT y lectura física: actor Gestión136, usuario Workflow139, ruta9, actividad116, tarea832 activa/sin selección ni fin/asignada directamente al actor. Radicado2300466700003 y gabineteCORRESPO. La entrada utiliza esas referencias Workflow y omite idRespuestaRadicado; no usa las cuatro columnas descartadas de ra_respuesta_radicado.

El inventario completo contiene dos documentos existentes: CORRESPO9701 (PDF de una página, 1469 bytes, y XML) y CORRESPO9702 (PDF de cuatro páginas, 635591 bytes, y XML). El runner limita el alcance a esos dos documentos y admite dos demandas exactas de batch1. Se exige convergencia de los trabajos del contexto, reconciliación e idempotencia del índice, y conservación de página/referencia entre ra_ocr_text_chunk, lector común y ra_contex_solic_document_fragment para9702. El driver compara IdSolicitud=null, coherente con la referencia de respuesta opcional.

Comando: `node Tools/e2e-agent/run-scrum509-existing-data.cjs --live --authorized-shared-test --scrum433 --multipagina`. Se conservan las mismas garantías de originales, política propia, colas ajenas vacías, snapshots y restauración. No se modifican tareas, responsables, permisos ni relaciones de negocio para preparar este caso.
