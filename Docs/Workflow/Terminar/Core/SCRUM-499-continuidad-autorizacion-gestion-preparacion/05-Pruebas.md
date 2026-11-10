# Pruebas y evidencia

## Ejecutado

Evidencias/01-Pruebas-Focales.json conserva comandos, resultados por prueba y hashes de fuentes y TRX privados, sin stack ni rutas físicas. El baseline falla exactamente en la autorización del responsable con propietario histórico distinto. Tras la corrección, la ejecución ampliada pasa 605 pruebas y omite una prueba opcional de contenedor SQL Server 2022. No se ejecutaron indiscriminadamente suites live ni integración sobre DA/WF compartidos.

Cobertura: responsable B distinto de propietario A; rechazo A/C y misma área; responsable ausente; permiso, identidad, empresa y área; relación/estado Workflow ausentes, ajenos o ambiguos; tarea/ruta cruzadas y orden antienumeración; lectura fallida con causa conocida/desconocida y Success=false; cancelación; GET repetido sin escrituras; contrato HTTP serializado Production, headers, sanitización y correlación; DI en ambos órdenes de módulos. Las regresiones focales conservan terminación normal/gestionada, tokens, replay, conflicto y concurrencia. El GET no incorpora escrituras. El ajuste posterior de D-08 modifica valores del INSERT existente y tiene integración MySQL propia y E2E HTTP desde alta.

Evidencias/02-Inventario-Legibilidad.json conserva el inventario previo a excepciones; Evidencias/03-Revision-Legibilidad.json registra PASS de los 10 miembros afectados con revisión semántica vigente. El request/review justifica firmas públicas compatibles individualmente. Se excluye del cambio el controlador API preexistente modificado por el usuario, usando una copia limpia para ese análisis, sin borrar su diff local.

## E2E real — aprobada

Tools/e2e-agent/test/scrum499ContinuidadAutorizacion.live.e2e.test.js enlaza el recorrido gestionado existente con Preparación antes de limpiar el contexto. Reutiliza auth.js, config.js, httpClient.js, workflowLiveFixtures.js y startApi de SCRUM-485. El helper scrum499ContinuidadFixtures.cjs prepara únicamente bases propias con definición de tablas existente y filas sintéticas: no copia datos históricos ni cambia responsable/propietario después del POST.

Cinco logins reales (A/B/C/sin permiso/otra empresa), preview y POST gestionado pasaron con API completa Production. E2E-01..05 verifican entrega a B y GET 200, rechazo A/C 403, propietario/responsable coincidentes 200, GET repetido sin escrituras y replay sin sucesor adicional, negativos de permiso/empresa 403 y tarea cruzada 409. El propietario A permanece intacto. Evidencias/04-E2E-Real.json conserva resultados, correlación, snapshots y hashes; Historial/ conserva los intentos previos sin convertirlos en aprobados.

El diagnóstico inicial encontró fechas cero heredadas del esquema legacy en el fixture sintético, incompatibles con la lectura de locks. Tras reconciliar que no había entrega, se corrigieron exclusivamente las fechas del estado sintético propio y el generador; no se repararon propietario/responsable ni filas del incidente. La ejecución posterior completa aprobó los cinco escenarios.

Comando real: `$env:RUN_SCRUM499_LIVE_E2E='1'; node --test Tools/e2e-agent/test/scrum499ContinuidadAutorizacion.live.e2e.test.js`.

## Límites y limpieza

RequestId HTTP, client_request_id idempotente e IDs Gestión/Workflow se mantienen separados. La API propia se detuvo al finalizar. Evidencias/05-Limpieza-E2E.json registra la eliminación y verificación de ausencia de las dos bases sintéticas; los manifiestos con credenciales permanecen privados en .tmp y no se publican. No se modificaron radicados, respuestas ni tareas del incidente, ni datos compartidos. La suite live histórica de Preparación y el smoke opcional SQL Server no se presentan como ejecutados; no hay cobertura UI.

## Proyección operativa y compatibilidad de huella

La regresión previa de huella falló para propietario recibido null/0/A y pasó con ambos IDs iguales. La corrección conserva la propiedad en la referencia con el contenido del responsable y mantiene la referencia canónica completa capturada antes del cambio cuando los IDs coincidían. Pruebas HTTP Production observan 200/no-store/correlación, contexto original intacto y cambios de referencia por radicado/vencimiento/documento. La prueba MySQL real usa un esquema propio y propietario físico null/0/A/B, verifica siempre ambos IDs operativos B y conserva el valor físico original tras cada SELECT. El fixture limpia el esquema. Resultados actuales en Evidencias/11-Pruebas-Proyeccion.json.

## E2E completa desde alta HTTP — D-08

Evidencias/14-E2E-Desde-Alta-Real.json registra un POST de radicación real de A para B, política y terminación gestionada, y Preparación con sesiones separadas. El alta y auditoría productivas dejaron responsable=10002, propietario=10002, área=9002 y autor=10001. El radicado sintético 269002900100001 y los IDs devueltos/resueltos por backend se usaron en todo el recorrido; no se prefijó propietario ni se repararon datos después del POST. E2E-01..05 pasaron en Production con cinco logins reales, correlación, snapshots, replay estable y hashes de los cinco archivos productivos y binarios. La API propia se detuvo y las dos bases propias fueron eliminadas y verificadas ausentes. No es una prueba UI ni una reproducción del fallo manual pendiente.

Los intentos fallidos y sus conciliaciones/limpiezas permanecen en Evidencias/Historial. Las correcciones del fixture completaron fechas válidas, relaciones de campos obligatorios y definiciones de configuración de correo; no relajaron constraints ni cambiaron código productivo para aprobar.

## Validación manual confirmada por el usuario

El usuario reportó haber completado satisfactoriamente el recorrido del radicado 2600456700156 desde radicación, con envío a Gestión y resultado «todo OK». Evidencias/17-Validacion-Manual-Usuario.json conserva su declaración y la procedencia del resultado. La tarea 4.8 se cierra por esta aceptación expresa posterior; no se inventan URL, identidad autenticada, HTTP, RequestId, binario ni correlación del fallo histórico. La E2E automatizada sigue siendo evidencia separada de sus cinco escenarios y controles. El asistente no reejecutó el radicado, no reparó datos ni realizó un despliegue.

## Revisión final en repos principales

Evidencia 19: controles DOC/LEG/ERR reales sobre los checkouts principales, con contexto DTO explícito fijado al commit revisado. Se inspeccionaron los diffs productivos y se comprobaron sus hashes contra la E2E completa y las pruebas focales. Los cambios API ajenos se resguardan y restauran sin publicarlos. El ajuste de tooling y sus fronteras se documentan separadamente en Docs/Architecture/Core/SCRUM-499-publicacion. La aprobación local no acredita publicación, CI ni merges remotos.
