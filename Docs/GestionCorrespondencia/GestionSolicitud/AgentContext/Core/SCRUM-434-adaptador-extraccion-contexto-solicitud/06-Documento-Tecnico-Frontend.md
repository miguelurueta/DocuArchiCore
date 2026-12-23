# Documento técnico frontend SCRUM-434

Este SCRUM prepara el servicio interno de lectura. El frontend conserva el POST de metadata actual; no existe en este cambio una ruta nueva para obtener texto preparado. La integración HTTP pendiente de SCRUM-435 debe respetar el contrato y no simular fragments ni summary.

## Consumo de la API disponible

Enviar JWT por Authorization: Bearer y JSON en el body, sin query parameters. Las referencias válidas y restricciones por origen figuran en [05-Contratos-Api.md](05-Contratos-Api.md). idRespuestaRadicado es opcional y no reemplaza la autorización: su presencia puede añadir validación de responsable/área/empresa. No enviar gabinete, aliases, scope, usuario, sourceVersion o extractionRef como parámetros adicionales: el DTO rechaza miembros desconocidos.

WORKFLOW requiere ruta y tarea. El modo null conserva GESTION_RESPUESTA; WORKFLOW_INBOX tiene otra comprobación operativa. No reintentar cambiando el modo automáticamente para superar un 403. GESTION_RESPUESTA requiere workflowAccessMode null; si se aporta ruta/tarea se usa el resolutor WF real, y si no, el resolutor RA. Un 404 no permite tomar gabinete ni tarea de campos históricos inválidos de ra_respuesta_radicado.

## Interpretación de la respuesta

| Información | Tratamiento del cliente |
|---|---|
| success/message/errors | message es código estable, no texto para mostrar sin interpretar. Mostrar UserMessage seguro del error. |
| meta.RequestId y X-Request-Id | Conservar para soporte y correlación. No registrar JWT, cuerpo documental ni credenciales en consola. |
| agentContext.contextStatus | ready acredita cobertura de esta respuesta; partial exige mostrar límites/faltantes. empty solo significa inventario autorizado completo sin documentos. failed/stale no son texto utilizable. |
| warnings/missingData/limits.truncated | No ocultar que faltan fuentes o se ha recortado texto. PREPARED_CONTEXT_NOT_INTEGRATED indica el alcance real del endpoint vigente. |
| documents[].availability | Mantener ready/partial/pending/processing/paused/excluded/failed/unsupported/stale como estados de disponibilidad; no suponer que pending dispara OCR online. |
| summary | null significa que no hay resumen generado; no reemplazarlo por texto inventado. |
| fragments[].fragmentId/page/text | Contrato preparado interno: conservar procedencia; page null no equivale a página 1. Un ID común estable no garantiza texto íntegro si truncated=true. |
| sourceCoverage | Conteos exclusivamente autorizados. La lectura preparada cuenta como no acreditados los documentos no evaluados por límite; no presentarlo como total global de jobs. |
| sourceVersion/extractionRef/sourceRefs | Identidades del resultado común, no rutas de descarga, no HTML ni instrucciones a ejecutar. No mezclar respuestas de contextos/versiones distintos. |

La respuesta preparada interna está probada con datos reales, pero el POST disponible todavía responde metadata sin esos textos. No desplegar una pantalla que espere OCR en esta ruta hasta implementar y validar SCRUM-435.

## Errores y recuperación

400: corregir body, origen, referencias o límites; no reintentar idéntico. 401: aplicar el flujo de autenticación existente. 403: mostrar falta de acceso, sin inventar permisos ni cambiar el contexto. 404: revisar referencias legítimas, sin acudir a los campos históricos descartados. 409: pedir un contexto coherente o refrescar con autorización vigente. 500: mostrar mensaje seguro y requestId; nunca mostrar SQL, stack, rutas o ex.Message.

No hay polling nuevo, callback frontend ni OCR síncrono implementado en este SCRUM. No asumir que volver a llamar hará aparecer texto. No cachear contenido de contexto entre usuarios: la API emite Cache-Control: no-store. Una revocación durante lectura descarta la salida; el frontend no debe conservar como sustituto contenido de una respuesta anterior.

## Validación y evidencia

Contrato serializado/Production y callbacks se verifican en la regresión HTTP existente. El runner real usa login normal y el endpoint actual para acreditar el contexto; después invoca la composición productiva .NET del adaptador, con MySQL y oráculo de fragmentos. Esto no es una prueba de integración HTTP preparada ni una prueba de interfaz visual frontend. No se modificó código frontend.

Entradas/salidas reales: [07-Pruebas.md](07-Pruebas.md). Recorrido textual: [Flujo-Tecnico-Operacion.txt](Diagramas/Flujo-Tecnico-Operacion.txt). [Visor de clases/secuencias con zoom](Diagramas/Visor.html).
