# Integración OCR, almacenamiento y contexto de solicitud

Fecha de exploración: 2026-10-22. Estado: prompts de implementación; no certifican ejecución, despliegue ni tablas existentes en producción.

## Resultado esperado

Almacenamiento confirmado -> intención durable -> DocumentProcessing en segundo plano -> extracción versionada y fragmentos comunes -> consulta documental autorizada y contexto de la solicitud. El núcleo no conoce las páginas React, las tools ni la semántica de respuestas históricas.

## Orden obligatorio

Implementación de fase 1: [SCRUM-450 — política, identidad y persistencia](../../../DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/README.md). Allí se registra la decisión posterior del usuario de gobernar el procesamiento automático por gabinete sin restricción individual, los commits revisados y las pruebas locales. Este enlace no declara desplegadas las fases posteriores.

Trazabilidad posterior: [SCRUM-451 — intención durable y confirmación física](../../../DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-451-intencion-durable-confirmacion-fisica/README.md) y [SCRUM-452 — worker y extracción compartida](../../../DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-452-worker-extraccion-compartida/README.md). SCRUM-452 se encuentra en refinamiento; sus referencias y validaciones documentales no certifican implementación ni activación productiva.

| Orden | Prompt | Capa | Entrega |
|---|---|---|---|
| 1 | [01-politica-identidad-persistencia.md](01-politica-identidad-persistencia.md) | Backend / SQL | Política por base y gabinete, identidad versionada y modelo durable. |
| 2 | [02-almacenamiento-intencion-durable.md](02-almacenamiento-intencion-durable.md) | Backend | Integración transaccional y confirmación física recuperable. |
| 3 | [03-worker-extraccion-compartida.md](03-worker-extraccion-compartida.md) | Backend | Despacho, procesamiento, fragmentos compartidos y recuperación. |
| 4 | [04-api-politicas-consulta-autorizada.md](04-api-politicas-consulta-autorizada.md) | Backend / API | Administración, estados y búsqueda por gabinete con permisos. |
| 5 | [05-adaptador-contexto-solicitud.md](05-adaptador-contexto-solicitud.md) | Backend / API | Solicitud consume la extracción común sin ejecutar OCR propio. |
| 6 | [06-e2e-documentacion-despliegue.md](06-e2e-documentacion-despliegue.md) | Backend / QA | Pruebas reales, regresión, documentación por SCRUM y operación. |

Leer [00-contrato-comun.md](00-contrato-comun.md) antes de cada prompt: es parte normativa de todos. Los prompts 01–06 incluyen expresamente el estándar de implementación y documentación para su revisión individual. README y contrato común son documentos de apoyo, no prompts ejecutables independientes; su evaluación con el revisor de prompts no constituye aceptación ni rechazo de una fase. No implementar estas seis fases simultáneamente sin contratos de la fase 1 estabilizados. No incluye implementación React ni cambio del contexto histórico de respuestas.

## Actualización posterior de autorización

[07 — Autorización administrativa RBAC de StorageProcessing](07-autorizacion-administrativa-rbac-storage.md) define un cambio independiente sobre las nueve APIs administrativas existentes y la regresión de las dos lecturas documentales. Reutiliza los E2E de SCRUM-453 y la infraestructura de login/RBAC, exige evidencia separada de datos existentes y requiere SCRUM propio. Es un prompt preparado; no declara implementada la migración ni ejecutadas sus pruebas.

Publicado en Jira como [SCRUM-509](https://contasoftcompany.atlassian.net/browse/SCRUM-509), sprint `AGENTE-CONTEXTO-SOLICITUD` (1884). Usar este ticket para iniciar la implementación; no crear otro por la referencia a ticket pendiente en la preparación histórica del prompt. [Evidencia de publicación y verificación](Revision/publicacion-jira-scrum-509.json).

## Compatibilidad con prompts anteriores

- DocumentProcessing y SevicioOCR: ampliar código existente; no volver a ejecutar desde cero sus prompts fundacionales.
- Almacenamiento/PdfA-Metadatos-StoragePipeline/Prompts: inspeccionar sus políticas/jobs y cualquier implementación antes de definir persistencia. Reutilizar una infraestructura compatible por operación; no crear dos suscripciones OCR ni hacer que OCR sobrescriba el original. La integración fiable de este paquete exige intención durable, no solo una llamada posterior al guardado.
- ContextoSolicitud/Prompts/01 y 02: contratos y SQL propuestos ya alineados documentalmente con referencias comunes; implementar su migración compatible, sin asumir despliegue.
- ContextoSolicitud/Prompts/03: listado, membresía, estados y reconciliación consumen la extracción compartida.
- ContextoSolicitud/Prompts/04: ahora define el adaptador de resultados comunes; no contiene un segundo extractor. Esta fase 5 integra/reutiliza ese adaptador.
- ContextoSolicitud/Prompts/05 y 06: completar el mismo endpoint/tool y probar disponibilidad, referencias versionadas, autorización y recorrido con almacenamiento.
- Antes de ejecutar fase5/SCRUM-454 deben estar entregados SCRUM-431..435, incluidos contratos, persistencia, indexación, adaptador y API preparada. Esta fase integra productores/preparación durable y corrige brechas concretas; no reconstruye esas bases ni la tool. Si falta un prerrequisito, registrarlo como pendiente antes de implementar, sin simular integración terminada.

## Decisiones de esta propuesta

1. Despliegue inicial con disparo automático deshabilitado por defecto; cada base puede habilitarlo y cada gabinete heredar/habilitar/deshabilitar.
2. Siempre asíncrono. Deshabilitar impide nuevos despachos y pausa los pendientes afectados; un trabajo en ejecución termina sin borrarse. Reactivar no inicia un backfill masivo automáticamente.
3. Deshabilitar no elimina texto previamente extraído ni concede/revoca permisos de consulta.
4. Búsqueda inicialmente exige gabinete; no hay búsqueda global implícita.
5. Procesamiento determinista OCR/Office existente. Proveedor IA externo y búsqueda vectorial quedan fuera.
6. Documento excluido no se marca listo ni se fuerza OCR desde la tool. Contexto comunica cobertura incompleta.
7. Documentos antiguos: backfill administrativo explícito, paginado y reanudable.
8. Las rutas HTTP nuevas y nombres de tablas propuestos deben contrastarse con el checkout real y congelarse en OpenAPI/migraciones en fase 1; nunca tratarlos como ya implementados.

## Refinamiento de integración SCRUM-454

[Diseño y evidencia inicial de SCRUM-454](../../../DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-454-integracion-contexto-solicitud/README.md). El prompt05 distingue admisión/preparación de fondo y consulta HTTP de lectura. Este enlace registra el diseño; todavía no certifica implementación, E2E ni despliegue. La fuente Jira inicial se conserva como contexto histórico y se sincroniza el alcance ejecutable actualizado.
