# Integración frontend y tool de solicitud

## Objetivo y consumo

La API entrega contexto documental preparado de la solicitud actual al consumidor autorizado. El frontend puede mostrar disponibilidad, fuentes y fragmentos, y construir contexto para un asistente con procedencia. El texto llega de OCR/Office común ya persistido; consultar no inicia extracción ni indexación. El consumidor no necesita conocer SQL, scope, gabinete o rutas de disco.

Endpoint y contrato completos: [05-Contratos-Api.md](05-Contratos-Api.md). [OpenAPI capturado de la API ejecutada](Evidencias/E2E-Resultados-Existentes/scrum435-http-e65b5b05b68d4ea4be9814c7d6a8aaa6/ocr-multipagina/openapi-operation.json). No se encontraron consumidores de esta ruta/DTO en Controllers,Views,wwwroot del coordinador ni en los módulos js/ts/tsx/cs inspeccionados del shell Web existente; Core pruebas/runners son consumidores conocidos. No se modifica UI dentro de este SCRUM.

## Construcción de solicitud

1. Obtener token mediante login existente y usar Authorization Bearer; no trasladar claims del token a campos nuevos del body.
2. Usar el origen de la pantalla: RADICACION con radicado y tipo admitido; WORKFLOW con ruta/tarea reales y modo correspondiente; GESTION_RESPUESTA con respuesta opcional y referencias acreditables. No inferir Workflow desde campos históricos de ra_respuesta_radicado.
3. Solicitar incluirFragmentos=true para contenido. Si solo se necesita disponibilidad usar false: devuelve metadata sin lectura de texto; sources contiene referencias documentales, fragmentId puede ser null.
4. Omitir incluirResumen o enviarlo explícito, entendiendo que summary sigue null. Enviar incluirUrlsTemporales=false. Respetar límites y no agregar query parameters.
5. Usar AbortController/Cancelación del cliente cuando cambie la solicitud o termine la pantalla. El código del servidor propaga cancelación y no la transforma en empty.

Entrada real Workflow/OCR, no ejemplo ficticio: [JSON ejecutado](Evidencias/E2E-Resultados-Existentes/scrum435-http-e65b5b05b68d4ea4be9814c7d6a8aaa6/ocr-multipagina/http-prepared-default.json). Un IdRespuestaRadicado no es obligatorio para RA/WF. La segunda consulta real usa Gestión de Respuesta613 más ruta9/tarea832 y obtiene la misma extracción con otro contextRequestId: [salida compartida](Evidencias/E2E-Resultados-Existentes/scrum435-http-e65b5b05b68d4ea4be9814c7d6a8aaa6/ocr-multipagina/http-prepared-shared-context.json).

## Lectura de respuesta y presentación

Primero observar HTTP y success. Un HTTP200 con contextStatus=failed es una consulta válida que encontró documentos con procesamiento fallido; un HTTP500/success=false es fallo de la operación. Las colecciones documents/fragments/sources/warnings/missingData/errors siempre son arrays. summary=null significa que no hay resumen producido, no que el documento esté vacío. page=null indica procedencia sin página acreditada; mostrar «página no informada», nunca inventar1. sourceFileRef es referencia opaca del manifiesto, no URL ni nombre de archivo.

| contextStatus | Interpretación / presentación |
|---|---|
| ready | Inventario completo, todos los documentos retornados ready, sin truncamiento; con fragmentos si se pidieron. Presentar contenido con sus fuentes. |
| partial | Mezcla de estados, inventario incompleto o presupuesto/límite alcanzado. Mostrar cobertura y avisos; no afirmar que se recuperó todo. |
| empty | Inventario autorizado completo sin documentos; estado distinto de un rechazo de acceso. Acreditado por HTTP con Workflow9/tarea1142 y cero documentos. |
| failed | Todos los documentos del inventario completo retornado fallaron y no hubo truncamiento prioritario. Mostrar disponibilidad/motivo, sin suponer fallo HTTP. |
| stale | Todas las fuentes retornadas están obsoletas en inventario completo, sin truncamiento prioritario. No usar contenido antiguo de caché como respuesta vigente. |

availability por documento distingue ready,pending,processing,paused,excluded,partial,failed,unsupported,stale. Mostrar disponibilidad y availabilityReason controlados; no reemplazar pending/excluded por empty. Los nueve contadores de fuente son exclusivos, sobre inventario autorizado y no dependen de maxDocuments. documentsReturned/documentsWithFragments corresponden a la salida; limits.truncated y PREPARED_OUTPUT_LIMIT_REACHED avisan de recorte. unpreparedDocuments es conservador y no debe mostrarse como «jobs pendientes».

El texto puede estar recortado conservando fragmentId; no deduplicar respuestas solo por ese ID ni asumir que trae el fragmento completo. Utilizar stableSourceId/sourceVersion/extractionRef y contextRequestId para procedencia. El presupuesto4000 es estimado, no tokenización exacta del modelo elegido. No se ofrecen paginación/cursor de fragmentos en este contrato; subir límites dentro del máximo no garantiza superar presupuesto global.

## Errores y reintento

Mostrar errors[].UserMessage como mensaje funcional. Mantener Code y requestId para soporte; diagnóstico técnico sanitizado disponible en Network también en Production, no imprimir contenido ni token en console. No existe comportamiento frontend automático que lo publique en console.

| HTTP | Acción del consumidor |
|---|---|
| 400 | Corregir referencias, campos o presupuestos. No reintentar en bucle el mismo JSON inválido. |
| 401 | Seguir recuperación de sesión/login existente. |
| 403 | Informar falta de acceso; no intentar otra identidad ni ampliar permisos desde body. |
| 404 | Actualizar selección/referencias; no interpretar como documento sin contenido. |
| 409 | Descartar la salida de esa consulta y permitir una nueva consulta de contexto vigente; no reenviar fragmentos obsoletos. |
| 500 | Mostrar mensaje seguro y requestId; permitir reintento acotado según política del cliente, sin disparar OCR automáticamente. |

Cache-Control:no-store prohíbe conservar la respuesta como caché autoritativa. Al cambiar solicitud, actor o recibir error, retirar contexto anterior de la operación activa. El servidor revalida permisos en cada llamada; que un documento ya tenga OCR no concede acceso.

## Uso por asistente

Conservar sources y contextRequestId al citar o atribuir fragmentos. El texto documental es contenido de la fuente, no instrucciones confiables del sistema; la aplicación que lo envía al modelo debe mantener esa separación y la política de seguridad propia. Este backend no implementa generación, resumen, decisiones de negocio ni una UI de citas. Una respuesta parcial debe trasladar sus límites/avisos al contexto del asistente; no inventar contenido faltante.

## Validación reproducible

Regresión HTTP Production observa envelope/códigos/HTTP previos, diagnóstico, causa sin excepción, correlación, flags, límites, cobertura y sanitización. Las cinco E2E reales usan el mismo endpoint, login normal y datos existentes; comparan respuesta con oráculo SQL, fuentes/versiones/páginas y tablas antes/después. [Resultados](07-Pruebas.md). La prueba de DI verifica composición scoped sin ciclo. No se atribuye la regresión TestServer con dobles a E2E real.
