# Modelo de requerimientos — borrador de refinamiento

Los identificadores siguientes delimitan obligaciones confirmadas del prompt; no constituyen un resultado de implementación. D-01 está parcialmente resuelta: el usuario acepta `idRespuestaRadicado` opcional (D-09). El request completo aún debe concretarse. Las 42 tareas genéricas del arranque no se han sustituido todavía.

| ID | Requisito | Situación |
|---|---|---|
| RQ-01 | Una sola ruta POST de contexto de solicitud y contrato tool-calling. | Confirmado por Jira; request pendiente D-01. |
| RQ-02 | Identidad/alias del servidor y autorización de solicitud/documentos antes de datos y conteos. | Resolutores RA/WF existentes; fuente ra_respuesta_radicado pendiente de integrar. idRespuestaRadicado opcional; no equivale a idSolicitud genérico. |
| RQ-03 | Reutilizar SolicitaDocumentosRelacionadosAsync con gabinete/campo/radicado/página acreditados. | Adaptador interno implementado; 22 casos nuevos y 43 de regresión aprobados. Request/HTTP pendientes. |
| RQ-04 | Conservar AgentContextEnvelope, schemaVersion, contextRequestId y SourceRef comunes. | Contratos existentes localizados; mapping de solicitud pendiente. |
| RQ-05 | Identidades opacas del núcleo y referencias de versiones/fragmentos comprobadas. | No inventar IDs ni asumir equivalencia de ejemplos. |
| RQ-06 | Estados ready/partial/empty/failed/stale, colecciones no null y cobertura autorizada. | empty exige inventario completo sin documentos; partial permite falta de preparación. |
| RQ-07 | Prohibir originales, OCR, trabajos y espera en la lectura online. | El lector actual verifica originales; integración directa requiere resolver esta dependencia. |
| RQ-08 | Summary y página desconocida null; no texto/identidades sin procedencia. | Contrato y pruebas por concretar. |
| RQ-09 | Límites de documentos/fragmentos/texto y truncamiento observable. | Presupuestos definitivos por concretar con el request. |
| RQ-10 | Reutilizar errores existentes y cumplir ERR-01..08 con HTTP Production y causa/correlación. | Plan de evidencia; ningún passed atribuido. |
| RQ-11 | DI modular, capas correctas y LEG por miembro afectado. | Rutas proporcionadas en el prompt. |
| RQ-12 | Reutilizar E2E y conservar entradas/salidas/DB reales según ejecución. | Inventario estático listo; sin E2E ejecutado. |
| RQ-13 | Documentación propia DOC/radiografia-v1 y trazabilidad a fuentes/commits. | Carpeta inicial creada; diagramas y revisión de implementación pendientes. |
| RQ-14 | No ejecutar DDL ni implementar persistencia/indexador/extractor de fases siguientes. | Se implementó el adaptador; no se cambió esquema ni datos de aplicación. |
| RQ-15 | Publicación/reconstrucción/entrega final/archivo y Jira con evidencia real. | PR coordinador 817 abierto; cierre global pendiente. |
| RQ-16 | Entregar TXT con cajas/flechas/decisiones y actualizarlo al finalizar contra código y HTTP reales. | Versión parcial contrastada; tarea final 5.10 pendiente. |
| RQ-17 | Admitir idRespuestaRadicado opcional sin reemplazar los recorridos de Radicación y Workflow. | Decisión explícita del usuario D-09; contrato documentado, implementación y pruebas pendientes. |

## Decisiones técnicas ya sustentadas

D-02: respetar rutas GestionCorrespondencia/GestionSolicitud/AgentContext y DI SolicitudDocumentalContext. D-03: reutilizar la consulta legacy detrás de adaptación de dominio, sin SQL en controller. D-04: mapear el envelope transversal real y no congelar el JSON ilustrativo como desplegado. D-05: representar explícitamente preparación faltante y bloquear evidencia textual no vigente. D-06: ejecutar ERR/LEG/DOC localmente y conservar sus límites; sin CI por esta continuación.

D-01 queda parcialmente resuelta por D-09: `idRespuestaRadicado` opcional. Su presencia exige existencia, autorización y coherencia; su ausencia no invalida un recorrido RA/WF válido. No se ha definido una relación persistida para un `idSolicitud` genérico. Detalle y aceptación: [contrato de entrada](05-Contrato-Entrada.md).

Aporte posterior del usuario: ra_respuesta_radicado es una fuente importante para radicados que no pasan por estados de Radicación. D-08 registra su contraste pendiente y la entrega del flujo TXT. No se supone integrado ni se confunden sus campos de origen/respuesta.
