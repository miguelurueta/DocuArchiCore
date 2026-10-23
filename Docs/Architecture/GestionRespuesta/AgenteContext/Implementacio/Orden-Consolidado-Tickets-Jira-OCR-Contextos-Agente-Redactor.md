# Orden consolidado de implementación de tickets Jira: OCR, contextos y agente redactor

Fecha: 2026-10-23. Proyecto Jira: SCRUM (DocuAchiCore).

## Alcance y estado verificado

Esta es la ruta de ejecución recomendada para los 26 tickets SCRUM-430 a SCRUM-455. Todos son backend ASP.NET Core, persistencia o contratos de arquitectura; no incluye implementación React. La numeración del ticket y los veinte pasos del inventario anterior no representan este nuevo orden de ejecución.

La consulta real de Jira del 2026-10-23 encontró los 26 tickets en **Por hacer**, sin enlaces de incidencias ni padre. Existen permisos de enlace/transición y el tipo Blocks. SCRUM-450 permite la transición a **En curso**. El listado oficial de Automation devolvió cero reglas, sin siguiente página, con cuenta administradora. Esto describe la configuración consultada; no certifica ausencia de integraciones externas ni configuraciones futuras.

**Actualización de ejecución (2026-10-23): creados y verificados los 30 enlaces Blocks de la tabla entre los 26 tickets.** Se comprobaron ambos extremos de cada enlace, sin duplicados ni ciclos; los 26 estados permanecen sin cambios. No se modificaron descripciones, sprints ni automatizaciones. La observación anterior sin enlaces corresponde a la consulta previa a esta operación. Los enlaces Blocks documentan precedencia; por sí solos no garantizan bloqueo automático de transiciones ni compatibilidad de código.

Referencias: [inventario publicado en Jira](Inventario-Jira-Prompts-Agente-Redactor-20261022.md), [guía de arquitectura e inventario de veinte pasos](Orden-Implementacion-Agente-Redactor-Respuesta.md), [paquete OCR](../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/README.md). Evidencia de consulta local: `.tmp/jira-compatibility-audit/` (no sustituye una consulta actual al ejecutar).

## Orden recomendado

Seguir las filas si trabaja un solo equipo. Con varios equipos, usar los frentes paralelos indicados más abajo. Una dependencia se satisface con la entrega y pruebas descritas, no solamente cambiando su estado a Finalizado. Las dependencias de esta ruta incluyen decisiones conservadoras de secuenciación, no todas son impedimentos para empezar a diseñar.

| Orden | Ticket | Entrega (backend) | Predecesores / condición | Por qué va aquí y criterio para entregar al siguiente |
|---|---|---|---|---|
| 1 | [SCRUM-450](https://contasoftcompany.atlassian.net/browse/SCRUM-450) | OCR: política, identidad y persistencia | — | Identidad por ámbito/gabinete/documento y versión; política y referencias comunes estables. |
| 2 | [SCRUM-430](https://contasoftcompany.atlassian.net/browse/SCRUM-430) | Contrato transversal AgentContext | [SCRUM-450](https://contasoftcompany.atlassian.net/browse/SCRUM-450) | Adaptar SourceRef al contrato OCR; acordar snapshots, permisos y resolución exacta sin acoplar el núcleo al agente. |
| 3 | [SCRUM-451](https://contasoftcompany.atlassian.net/browse/SCRUM-451) | Almacenamiento: intención durable | [SCRUM-450](https://contasoftcompany.atlassian.net/browse/SCRUM-450) | Persistir intención y confirmar disponibilidad física; probar recuperación de caídas y no bloquear la carga por OCR. |
| 4 | [SCRUM-452](https://contasoftcompany.atlassian.net/browse/SCRUM-452) | Worker y extracción compartida | [SCRUM-451](https://contasoftcompany.atlassian.net/browse/SCRUM-451) | Procesar en segundo plano, reintentos e idempotencia; publicar resultado versionado reutilizable de OCR/Office. |
| 5 | [SCRUM-453](https://contasoftcompany.atlassian.net/browse/SCRUM-453) | Políticas y consulta autorizada | [SCRUM-452](https://contasoftcompany.atlassian.net/browse/SCRUM-452) | Probar almacenamiento → worker → resultado → consulta autorizada antes de integrar consumidores. |
| 6 | [SCRUM-431](https://contasoftcompany.atlassian.net/browse/SCRUM-431) | Solicitud: contratos | [SCRUM-430](https://contasoftcompany.atlassian.net/browse/SCRUM-430), [SCRUM-453](https://contasoftcompany.atlassian.net/browse/SCRUM-453) | Definir contrato del proveedor usando identidad/versiones reales del núcleo. |
| 7 | [SCRUM-432](https://contasoftcompany.atlassian.net/browse/SCRUM-432) | Solicitud: persistencia | [SCRUM-431](https://contasoftcompany.atlassian.net/browse/SCRUM-431) | Guardar pertenencia y referencias al resultado común; migración comprobada, sin copiar un segundo índice OCR. |
| 8 | [SCRUM-433](https://contasoftcompany.atlassian.net/browse/SCRUM-433) | Solicitud: indexación | [SCRUM-432](https://contasoftcompany.atlassian.net/browse/SCRUM-432) | Preparación durable en segundo plano; vincular documentos del caso y reconciliar cambios de versión. |
| 9 | [SCRUM-434](https://contasoftcompany.atlassian.net/browse/SCRUM-434) | Solicitud: adaptador de resultados | [SCRUM-433](https://contasoftcompany.atlassian.net/browse/SCRUM-433) | Leer resultado compartido y estados parciales; sin motor ni espera OCR propios. |
| 10 | [SCRUM-435](https://contasoftcompany.atlassian.net/browse/SCRUM-435) | Solicitud: API/tool | [SCRUM-434](https://contasoftcompany.atlassian.net/browse/SCRUM-434) | Completar el mismo controller; HTTP de lectura, permisos y referencias resolubles. |
| 11 | [SCRUM-454](https://contasoftcompany.atlassian.net/browse/SCRUM-454) | Integración OCR con contexto de solicitud | [SCRUM-435](https://contasoftcompany.atlassian.net/browse/SCRUM-435) | Integrar las entregas anteriores y corregir brechas de conexión; no reconstruir proveedor, controller ni persistencia. |
| 12 | [SCRUM-436](https://contasoftcompany.atlassian.net/browse/SCRUM-436) | Solicitud: observabilidad y E2E | [SCRUM-454](https://contasoftcompany.atlassian.net/browse/SCRUM-454) | Cerrar recorrido del proveedor real, datos ausentes, permisos, versiones y fallo de extracción. |
| 13 | [SCRUM-455](https://contasoftcompany.atlassian.net/browse/SCRUM-455) | OCR: cierre integral y operación | [SCRUM-436](https://contasoftcompany.atlassian.net/browse/SCRUM-436) | Validar almacenamiento → extracción → consulta → solicitud y operación: políticas, reintentos, despliegue y recuperación. |
| 14 | [SCRUM-437](https://contasoftcompany.atlassian.net/browse/SCRUM-437) | Solicitante: contratos e identidad | [SCRUM-430](https://contasoftcompany.atlassian.net/browse/SCRUM-430) | Comprobar fuentes y roles; no unir personas por nombre/correo débil. |
| 15 | [SCRUM-438](https://contasoftcompany.atlassian.net/browse/SCRUM-438) | Solicitante: persistencia | [SCRUM-437](https://contasoftcompany.atlassian.net/browse/SCRUM-437) | Identidad y tokens versionados por ámbito; migración y aislamiento. |
| 16 | [SCRUM-439](https://contasoftcompany.atlassian.net/browse/SCRUM-439) | Solicitante: antecedentes e indexación | [SCRUM-438](https://contasoftcompany.atlassian.net/browse/SCRUM-438) | Producir antecedentes autorizados; datos estructurados no dependen del OCR. |
| 17 | [SCRUM-440](https://contasoftcompany.atlassian.net/browse/SCRUM-440) | Solicitante: API/tool | [SCRUM-439](https://contasoftcompany.atlassian.net/browse/SCRUM-439); [SCRUM-453](https://contasoftcompany.atlassian.net/browse/SCRUM-453) para fragmentos | Exponer antecedentes con relación/confianza; rama textual reutiliza resultados y referencias del núcleo. |
| 18 | [SCRUM-441](https://contasoftcompany.atlassian.net/browse/SCRUM-441) | Solicitante: seguridad y E2E | [SCRUM-440](https://contasoftcompany.atlassian.net/browse/SCRUM-440) | Probar aislamiento de personas, ámbito, permisos, exclusión del caso actual y resolución de evidencia. |
| 19 | [SCRUM-442](https://contasoftcompany.atlassian.net/browse/SCRUM-442) | Histórico: adaptar API existente | [SCRUM-430](https://contasoftcompany.atlassian.net/browse/SCRUM-430), [SCRUM-453](https://contasoftcompany.atlassian.net/browse/SCRUM-453) | Corregir lectura/IDs y compatibilidad del contrato; acordar productor con 443. Cierre integrado se verifica en 443. |
| 20 | [SCRUM-443](https://contasoftcompany.atlassian.net/browse/SCRUM-443) | Histórico: extracción asíncrona y evidencia | [SCRUM-442](https://contasoftcompany.atlassian.net/browse/SCRUM-442) | Integrar productor → persistencia → API de 442 con fragmentos reales y versión exacta; no cerrar solo con pendientes. |
| 21 | [SCRUM-444](https://contasoftcompany.atlassian.net/browse/SCRUM-444) | Agente: contratos y base API | [SCRUM-455](https://contasoftcompany.atlassian.net/browse/SCRUM-455), [SCRUM-441](https://contasoftcompany.atlassian.net/browse/SCRUM-441), [SCRUM-443](https://contasoftcompany.atlassian.net/browse/SCRUM-443) | Proveedores cerrados y resolución de fuentes demostrada; controller único sin habilitar generación incompleta. |
| 22 | [SCRUM-445](https://contasoftcompany.atlassian.net/browse/SCRUM-445) | Agente: configuración y tools | [SCRUM-444](https://contasoftcompany.atlassian.net/browse/SCRUM-444) | Bindings permitidos, identidad del servidor y presupuestos; auditoría/validación obligatorias. |
| 23 | [SCRUM-446](https://contasoftcompany.atlassian.net/browse/SCRUM-446) | Agente: persistencia y auditoría | [SCRUM-445](https://contasoftcompany.atlassian.net/browse/SCRUM-445) | Una implementación de persistencia; conservar configuración, snapshots, revisión y hash de borrador. |
| 24 | [SCRUM-447](https://contasoftcompany.atlassian.net/browse/SCRUM-447) | Agente: generación | [SCRUM-446](https://contasoftcompany.atlassian.net/browse/SCRUM-446) | Consumir evidencia preparada; no publicar borrador al usuario hasta integrar 448. |
| 25 | [SCRUM-448](https://contasoftcompany.atlassian.net/browse/SCRUM-448) | Agente: validación | [SCRUM-447](https://contasoftcompany.atlassian.net/browse/SCRUM-447) | Validar afirmaciones contra versión exacta con permisos vigentes; editar invalida validación previa. |
| 26 | [SCRUM-449](https://contasoftcompany.atlassian.net/browse/SCRUM-449) | Agente: API y E2E final | [SCRUM-448](https://contasoftcompany.atlassian.net/browse/SCRUM-448) | Recorrido real completo, compatibilidad, observabilidad y documentación; habilitación solo tras aceptación. |

## Trabajo paralelo sin ciclos

- **Núcleo OCR:** 450 → 451 → 452 → 453. Coordinar el diseño de 430 con 450; el núcleo conoce documentos, gabinetes, políticas y resultados, sin depender de entidades de AgentContext. El cierre de 430 toma como entrada el contrato estable de 450.
- **Solicitud:** 431 → 432 → 433 → 434 → 435 → 454 → 436 → 455. La ruta conservadora empieza después de 453; contratos y persistencia pueden adelantarse tras 430/450 si no simulan una integración terminada.
- **Solicitante:** 437 → 438 → 439 puede avanzar después de 430, en paralelo al núcleo/solicitud. La rama estructurada de 440 no requiere OCR; su rama textual y el cierre correspondiente requieren 453. Cerrar 441 cuando estén verificadas las ramas comprometidas.
- **Histórico:** acordar juntos los contratos de 442 y 443 después de 430/450; avanzar la adaptación en paralelo a solicitud tras 453. En Jira se creó 442 bloquea 443, y usar 443 como cierre integrado de ambos. No crear dos bloqueos opuestos. 442 puede cerrar su adaptación con pruebas de contrato; el proveedor histórico completo no se declara listo hasta 443.
- **Agente:** 444 → 445 → 446 → 447 → 448 → 449. El diseño puede adelantarse; esta ruta exige proveedores/resolver integrados antes de cerrar la base operativa. 447 entrega generación interna para integrar 448; no significa habilitación al usuario.

## Ajustes de alcance pendientes antes de ejecutar

La consolidación no modifica automáticamente los prompts ni las descripciones ya publicadas. Registrar estos ajustes en ambos antes de delegar los tickets afectados:

| Ticket / documento | Ajuste necesario | Responsabilidad única |
|---|---|---|
| 453 | Hacer explícita la prueba de salida del núcleo almacenamiento → extracción → consulta con autorización. | Núcleo utilizable por cualquier consumidor antes de construir contextos. |
| 454 y README del paquete OCR | Retirar la posibilidad de implementar aquí las bases de Solicitud 01–03 o completar nuevamente su tool. Exigir 431–435 entregados; cubrir únicamente integración y brechas identificadas. | 431–435 construyen el proveedor; 454 integra con el núcleo. |
| 454 | Distinguir preparación/suscripción durable en segundo plano de consulta HTTP/tool de lectura. | La petición de contexto no espera ni ejecuta OCR. |
| 455 | Mantener cierre integral y operación, sin diferir hasta este ticket las pruebas exigidas en 451–453. | 453 valida el núcleo; 436 valida solicitud; 455 valida su recorrido integrado y operación. |
| 442 y 443 | Compartir identidad, versión y formato de fragmentos; asignar a 443 el cierre productor → persistencia → HTTP real de 442. | No aceptar una API que inventa IDs ni una extracción cuyo resultado el consumidor no puede interpretar. |

Si un prompt contradice esta separación, resolver la discrepancia y sincronizar Jira antes de ejecutarlo; no asumir que esta guía ya actualizó el contrato fuente.

## Pruebas de acoplamiento y cierre

| Frontera | Evidencia mínima exigible |
|---|---|
| Almacenamiento → intención → worker | Caída entre escritura física y confirmación, recuperación, reintento sin duplicación y carga independiente del tiempo OCR. |
| Worker → consulta común | Resultado real recuperable por ámbito, gabinete, documento y versión; conjunto multifichero/perfil; permisos antes de conteos y fragmentos; políticas activadas/desactivadas. |
| Consulta común → solicitud | Pertenencia al caso comprobada, referencias a evidencia exacta, pendientes/parciales/fallidos explícitos, ninguna extracción sincrónica desde HTTP. |
| Resultados/metadata → solicitante | Identidad fuerte, aislamiento, permisos actuales y distinción entre antecedentes y hechos del caso actual. |
| Productor histórico → API histórica | Al menos una extracción con texto y fragmentos persistidos que la API devuelve y permite resolver; compatibilidad de consumidores existentes. |
| Proveedores → agente → validador | Resolver misma evidencia/revisión utilizada al generar, detectar falta de soporte y permisos revocados; ninguna publicación sin validación; edición invalida el resultado previo. |

Cada ticket entrega contrato serializado o interfaz interna real, migraciones/configuración necesarias, commits de repos hermanos, comandos y resultados de pruebas, límites conocidos y documentación técnica propia identificada por SCRUM. Conservar y enlazar evidencia histórica; no acumular distintos tickets dentro de la carpeta de la implementación original. Un prompt-review o una compilación no demuestran integración runtime.

Aplicabilidad de errores: este archivo es una guía documental y no cambia APIs. Para entregas que creen APIs o cambien contratos/manejo de errores, aplicar [ERR-01 a ERR-08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md): inspeccionar consumidores y propagación de causa, probar HTTP serializado, sanitización, correlación, compatibilidad y Production, y registrar evidencia por requisito en `architecture-review.json.apiErrorReview`. Incluir el enlace y obligaciones en cada traspaso a repos hermanos. No ordenar una migración general de APIs existentes.

## Tickets, sprints y prompts fuente

Sprint 1884: AGENTE-REDACTOR-RESPUESTA (contrato/solicitud). Sprint 1885: AGENTE-CONTEXTO-SOLICITANTE. Sprint 1886: AGENTE-REDACTOR-RESPUESTA (histórico/agente; mismo nombre, distinto ID). Sprint 1887: INTEGRACION-OCR-ALMACENAMIENTO. El sprint organiza trabajo, no sustituye dependencias.

| Orden de esta guía | Ticket | Sprint ID | Prompt fuente |
|---|---|---|---|
| 1 | [SCRUM-450](https://contasoftcompany.atlassian.net/browse/SCRUM-450) | 1887 | [01-politica-identidad-persistencia.md](../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/01-politica-identidad-persistencia.md) |
| 2 | [SCRUM-430](https://contasoftcompany.atlassian.net/browse/SCRUM-430) | 1884 | [Integracion-AgentContext-Respuestas-IA.md](../../Respuestas/AgentContext/Integracion-AgentContext-Respuestas-IA.md) |
| 3 | [SCRUM-451](https://contasoftcompany.atlassian.net/browse/SCRUM-451) | 1887 | [02-almacenamiento-intencion-durable.md](../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/02-almacenamiento-intencion-durable.md) |
| 4 | [SCRUM-452](https://contasoftcompany.atlassian.net/browse/SCRUM-452) | 1887 | [03-worker-extraccion-compartida.md](../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/03-worker-extraccion-compartida.md) |
| 5 | [SCRUM-453](https://contasoftcompany.atlassian.net/browse/SCRUM-453) | 1887 | [04-api-politicas-consulta-autorizada.md](../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/04-api-politicas-consulta-autorizada.md) |
| 6 | [SCRUM-431](https://contasoftcompany.atlassian.net/browse/SCRUM-431) | 1884 | [01-diseno-base-contratos-contexto-solicitud.md](../../Respuestas/AgentContext/ContextoSolicitud/Prompts/01-diseno-base-contratos-contexto-solicitud.md) |
| 7 | [SCRUM-432](https://contasoftcompany.atlassian.net/browse/SCRUM-432) | 1884 | [02-persistencia-tablas-contexto-solicitud.md](../../Respuestas/AgentContext/ContextoSolicitud/Prompts/02-persistencia-tablas-contexto-solicitud.md) |
| 8 | [SCRUM-433](https://contasoftcompany.atlassian.net/browse/SCRUM-433) | 1884 | [03-indexacion-contexto-documental-solicitud.md](../../Respuestas/AgentContext/ContextoSolicitud/Prompts/03-indexacion-contexto-documental-solicitud.md) |
| 9 | [SCRUM-434](https://contasoftcompany.atlassian.net/browse/SCRUM-434) | 1884 | [04-extraccion-documental-contexto-solicitud.md](../../Respuestas/AgentContext/ContextoSolicitud/Prompts/04-extraccion-documental-contexto-solicitud.md) |
| 10 | [SCRUM-435](https://contasoftcompany.atlassian.net/browse/SCRUM-435) | 1884 | [05-api-contexto-solicitud-tool-calling.md](../../Respuestas/AgentContext/ContextoSolicitud/Prompts/05-api-contexto-solicitud-tool-calling.md) |
| 11 | [SCRUM-454](https://contasoftcompany.atlassian.net/browse/SCRUM-454) | 1887 | [05-adaptador-contexto-solicitud.md](../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/05-adaptador-contexto-solicitud.md) |
| 12 | [SCRUM-436](https://contasoftcompany.atlassian.net/browse/SCRUM-436) | 1884 | [06-observabilidad-pruebas-e2e-contexto-solicitud.md](../../Respuestas/AgentContext/ContextoSolicitud/Prompts/06-observabilidad-pruebas-e2e-contexto-solicitud.md) |
| 13 | [SCRUM-455](https://contasoftcompany.atlassian.net/browse/SCRUM-455) | 1887 | [06-e2e-documentacion-despliegue.md](../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/06-e2e-documentacion-despliegue.md) |
| 14 | [SCRUM-437](https://contasoftcompany.atlassian.net/browse/SCRUM-437) | 1885 | [01-diseno-base-contratos-contexto-solicitante.md](../../Respuestas/AgentContext/ContextoSolicitante/Prompts/01-diseno-base-contratos-contexto-solicitante.md) |
| 15 | [SCRUM-438](https://contasoftcompany.atlassian.net/browse/SCRUM-438) | 1885 | [02-persistencia-sql-contexto-solicitante.md](../../Respuestas/AgentContext/ContextoSolicitante/Prompts/02-persistencia-sql-contexto-solicitante.md) |
| 16 | [SCRUM-439](https://contasoftcompany.atlassian.net/browse/SCRUM-439) | 1885 | [03-indexacion-antecedentes-contexto-solicitante.md](../../Respuestas/AgentContext/ContextoSolicitante/Prompts/03-indexacion-antecedentes-contexto-solicitante.md) |
| 17 | [SCRUM-440](https://contasoftcompany.atlassian.net/browse/SCRUM-440) | 1885 | [04-api-tool-calling-contexto-solicitante.md](../../Respuestas/AgentContext/ContextoSolicitante/Prompts/04-api-tool-calling-contexto-solicitante.md) |
| 18 | [SCRUM-441](https://contasoftcompany.atlassian.net/browse/SCRUM-441) | 1885 | [05-seguridad-observabilidad-pruebas-contexto-solicitante.md](../../Respuestas/AgentContext/ContextoSolicitante/Prompts/05-seguridad-observabilidad-pruebas-contexto-solicitante.md) |
| 19 | [SCRUM-442](https://contasoftcompany.atlassian.net/browse/SCRUM-442) | 1886 | [06-api-contexto-historico-tool-calling.md](../../Respuestas/AgentContext/ContextoHistorico/Prompts/06-api-contexto-historico-tool-calling.md) |
| 20 | [SCRUM-443](https://contasoftcompany.atlassian.net/browse/SCRUM-443) | 1886 | [12-operacion-extraccion-e2e-full-pipeline-contexto-historico.md](../../Respuestas/AgentContext/ContextoHistorico/Prompts/12-operacion-extraccion-e2e-full-pipeline-contexto-historico.md) |
| 21 | [SCRUM-444](https://contasoftcompany.atlassian.net/browse/SCRUM-444) | 1886 | [01-diseno-base-contratos-agente-redactor-respuesta.md](../../Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/01-diseno-base-contratos-agente-redactor-respuesta.md) |
| 22 | [SCRUM-445](https://contasoftcompany.atlassian.net/browse/SCRUM-445) | 1886 | [02-configuracion-tools-agente-redactor-respuesta.md](../../Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/02-configuracion-tools-agente-redactor-respuesta.md) |
| 23 | [SCRUM-446](https://contasoftcompany.atlassian.net/browse/SCRUM-446) | 1886 | [03-persistencia-auditoria-agente-redactor-respuesta.md](../../Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/03-persistencia-auditoria-agente-redactor-respuesta.md) |
| 24 | [SCRUM-447](https://contasoftcompany.atlassian.net/browse/SCRUM-447) | 1886 | [04-orquestacion-generacion-borrador-agente-redactor-respuesta.md](../../Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/04-orquestacion-generacion-borrador-agente-redactor-respuesta.md) |
| 25 | [SCRUM-448](https://contasoftcompany.atlassian.net/browse/SCRUM-448) | 1886 | [05-validacion-borrador-contra-fuentes-agente-redactor-respuesta.md](../../Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/05-validacion-borrador-contra-fuentes-agente-redactor-respuesta.md) |
| 26 | [SCRUM-449](https://contasoftcompany.atlassian.net/browse/SCRUM-449) | 1886 | [06-api-observabilidad-pruebas-e2e-agente-redactor-respuesta.md](../../Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/06-api-observabilidad-pruebas-e2e-agente-redactor-respuesta.md) |

Los seis prompts OCR requieren además el [contrato común 00](../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/00-contrato-comun.md). Para documentación técnica por ticket, diseños y SQL de apoyo, seguir el prompt enlazado y las rutas de publicación de la guía de arquitectura. Este orden no acredita entrega React ni despliegue del backend.

## Evidencia de vínculos creados

Verificación mediante lectura posterior de cada ticket. Dirección: el predecesor **bloquea** al sucesor; el sucesor aparece **bloqueado por** el predecesor. El vínculo 453 → 440 representa el requisito para integrar fragmentos y cerrar ese alcance; no impide desarrollar en paralelo los antecedentes estructurados. Los ajustes de prompts y descripciones enumerados arriba siguen pendientes.

| Predecesor | Sucesor | ID del vínculo Jira |
|---|---|---|
| [SCRUM-450](https://contasoftcompany.atlassian.net/browse/SCRUM-450) | [SCRUM-430](https://contasoftcompany.atlassian.net/browse/SCRUM-430) | 10039 |
| [SCRUM-450](https://contasoftcompany.atlassian.net/browse/SCRUM-450) | [SCRUM-451](https://contasoftcompany.atlassian.net/browse/SCRUM-451) | 10040 |
| [SCRUM-451](https://contasoftcompany.atlassian.net/browse/SCRUM-451) | [SCRUM-452](https://contasoftcompany.atlassian.net/browse/SCRUM-452) | 10041 |
| [SCRUM-452](https://contasoftcompany.atlassian.net/browse/SCRUM-452) | [SCRUM-453](https://contasoftcompany.atlassian.net/browse/SCRUM-453) | 10042 |
| [SCRUM-430](https://contasoftcompany.atlassian.net/browse/SCRUM-430) | [SCRUM-431](https://contasoftcompany.atlassian.net/browse/SCRUM-431) | 10043 |
| [SCRUM-453](https://contasoftcompany.atlassian.net/browse/SCRUM-453) | [SCRUM-431](https://contasoftcompany.atlassian.net/browse/SCRUM-431) | 10044 |
| [SCRUM-431](https://contasoftcompany.atlassian.net/browse/SCRUM-431) | [SCRUM-432](https://contasoftcompany.atlassian.net/browse/SCRUM-432) | 10045 |
| [SCRUM-432](https://contasoftcompany.atlassian.net/browse/SCRUM-432) | [SCRUM-433](https://contasoftcompany.atlassian.net/browse/SCRUM-433) | 10046 |
| [SCRUM-433](https://contasoftcompany.atlassian.net/browse/SCRUM-433) | [SCRUM-434](https://contasoftcompany.atlassian.net/browse/SCRUM-434) | 10047 |
| [SCRUM-434](https://contasoftcompany.atlassian.net/browse/SCRUM-434) | [SCRUM-435](https://contasoftcompany.atlassian.net/browse/SCRUM-435) | 10048 |
| [SCRUM-435](https://contasoftcompany.atlassian.net/browse/SCRUM-435) | [SCRUM-454](https://contasoftcompany.atlassian.net/browse/SCRUM-454) | 10049 |
| [SCRUM-454](https://contasoftcompany.atlassian.net/browse/SCRUM-454) | [SCRUM-436](https://contasoftcompany.atlassian.net/browse/SCRUM-436) | 10050 |
| [SCRUM-436](https://contasoftcompany.atlassian.net/browse/SCRUM-436) | [SCRUM-455](https://contasoftcompany.atlassian.net/browse/SCRUM-455) | 10051 |
| [SCRUM-430](https://contasoftcompany.atlassian.net/browse/SCRUM-430) | [SCRUM-437](https://contasoftcompany.atlassian.net/browse/SCRUM-437) | 10052 |
| [SCRUM-437](https://contasoftcompany.atlassian.net/browse/SCRUM-437) | [SCRUM-438](https://contasoftcompany.atlassian.net/browse/SCRUM-438) | 10053 |
| [SCRUM-438](https://contasoftcompany.atlassian.net/browse/SCRUM-438) | [SCRUM-439](https://contasoftcompany.atlassian.net/browse/SCRUM-439) | 10054 |
| [SCRUM-439](https://contasoftcompany.atlassian.net/browse/SCRUM-439) | [SCRUM-440](https://contasoftcompany.atlassian.net/browse/SCRUM-440) | 10055 |
| [SCRUM-453](https://contasoftcompany.atlassian.net/browse/SCRUM-453) | [SCRUM-440](https://contasoftcompany.atlassian.net/browse/SCRUM-440) | 10056 |
| [SCRUM-440](https://contasoftcompany.atlassian.net/browse/SCRUM-440) | [SCRUM-441](https://contasoftcompany.atlassian.net/browse/SCRUM-441) | 10057 |
| [SCRUM-430](https://contasoftcompany.atlassian.net/browse/SCRUM-430) | [SCRUM-442](https://contasoftcompany.atlassian.net/browse/SCRUM-442) | 10058 |
| [SCRUM-453](https://contasoftcompany.atlassian.net/browse/SCRUM-453) | [SCRUM-442](https://contasoftcompany.atlassian.net/browse/SCRUM-442) | 10059 |
| [SCRUM-442](https://contasoftcompany.atlassian.net/browse/SCRUM-442) | [SCRUM-443](https://contasoftcompany.atlassian.net/browse/SCRUM-443) | 10060 |
| [SCRUM-455](https://contasoftcompany.atlassian.net/browse/SCRUM-455) | [SCRUM-444](https://contasoftcompany.atlassian.net/browse/SCRUM-444) | 10061 |
| [SCRUM-441](https://contasoftcompany.atlassian.net/browse/SCRUM-441) | [SCRUM-444](https://contasoftcompany.atlassian.net/browse/SCRUM-444) | 10062 |
| [SCRUM-443](https://contasoftcompany.atlassian.net/browse/SCRUM-443) | [SCRUM-444](https://contasoftcompany.atlassian.net/browse/SCRUM-444) | 10063 |
| [SCRUM-444](https://contasoftcompany.atlassian.net/browse/SCRUM-444) | [SCRUM-445](https://contasoftcompany.atlassian.net/browse/SCRUM-445) | 10064 |
| [SCRUM-445](https://contasoftcompany.atlassian.net/browse/SCRUM-445) | [SCRUM-446](https://contasoftcompany.atlassian.net/browse/SCRUM-446) | 10065 |
| [SCRUM-446](https://contasoftcompany.atlassian.net/browse/SCRUM-446) | [SCRUM-447](https://contasoftcompany.atlassian.net/browse/SCRUM-447) | 10066 |
| [SCRUM-447](https://contasoftcompany.atlassian.net/browse/SCRUM-447) | [SCRUM-448](https://contasoftcompany.atlassian.net/browse/SCRUM-448) | 10067 |
| [SCRUM-448](https://contasoftcompany.atlassian.net/browse/SCRUM-448) | [SCRUM-449](https://contasoftcompany.atlassian.net/browse/SCRUM-449) | 10068 |
