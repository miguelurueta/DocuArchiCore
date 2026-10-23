# Guia de implementacion - Administracion de contexto historico

Fecha: 2026-10-22. Estado: guia documental; no certifica despliegue, pruebas actuales ni estado de Jira.

## Alcance y relacion con el agente

Esta guia organiza el backend administrativo y su frontend React. La [guia de proveedores y agente redactor](Orden-Implementacion-Agente-Redactor-Respuesta.md) conserva los veinte pasos del agente. Ambas usan la [exploracion de codigo y brechas](../../Respuestas/AgentContext/Exploracion-Inventario-Implementacion-Y-Brechas-AgentContext.md).

Los prompts administrativos inventariados cubren **contexto historico**. No acreditan administracion completa de contexto de solicitud, contexto del solicitante, tools del agente, ejecuciones o borradores. Ampliar el panel a esos componentes requiere explorar sus contratos y definir alcance/prompts adicionales; no asumir que quedan cubiertos por los 25 prompts históricos; FE-10 agrega la política compartida por gabinete.

El panel permite consultar salud, diagnosticar problemas, gobernar configuracion y ejecutar operaciones autorizadas. No genera ni aprueba respuestas. El funcionamiento de los proveedores no debe depender de que exista una pantalla administrativa.

## Punto de partida

| Capacidad | Estado observado | Accion |
|---|---|---|
| Indexacion y extraccion | Existen APIs `estado`, `backfill`, `reconciliar`, `reindexar`, `reintentar-fallidos`, `extraer-documentos`. | Reutilizar; comprobar contrato serializado y permisos antes de integrar React. |
| Procesamiento | Hay DocumentProcessing, OCR/Office, workers y configuracion tecnica. | Verificar despliegue/configuracion efectiva; construir administracion sobre esta infraestructura. |
| Consultas administrativas y gobierno | No se encontro la superficie completa propuesta de consultas, snapshots y drift. | Implementar segun prompts BE. |
| React administrativo | Existen diez prompts y HTML; implementacion no identificada en el checkout revisado. | Implementar vistas contra contratos reales. |

## Orden de trabajo

1. Leer BE-01 y cerrar contratos con BE-02. Definir permisos con BE-06/16 antes de habilitar endpoints o pantallas.
2. Implementar lectura BE-03/04/05. Documentar y probar con BE-07/08 durante la entrega.
3. Preparar React FE-01/07. Integrar FE-02/03/04 cuando las consultas correspondientes esten disponibles.
4. Implementar BE-09 y luego BE-10 a BE-15 segun dependencias. Integrar FE-05/06 por capacidad terminada.
5. Integrar FE-09 después del contrato asíncrono implementado de SCRUM-443; no usar el resultado síncrono anterior como contrato final. Integrar FE-10 después de SCRUM-450/453 y sus permisos; FE-05 permanece de solo lectura.
6. Consolidar FE-08 y pruebas reales de API, autorizacion y operacion. No posponer seguridad ni pruebas hasta este ultimo paso.

BE y FE son identificadores de esta guia; conservan el numero de cada prompt fuente. La numeracion no sustituye las dependencias de la tabla.

## Backend: prompts y entregables

Todos los siguientes son **backend ASP.NET Core / SQL**, incluidos los que documentan contratos para React.

| ID | Prompt fuente | Trabajo y dependencia | Criterio de cierre |
|---|---|---|---|
| BE-01 | [Alcance y arquitectura](../ContextoHistorico/Prompts/01-alcance-arquitectura-consultas-admin-contexto-historico.md) | Separar consultas, diagnostico, configuracion y operaciones existentes. | Endpoints, responsabilidades y reutilizacion identificados. |
| BE-02 | [DTOs y controller](../ContextoHistorico/Prompts/02-contratos-dtos-controller-consultas-admin-contexto-historico.md) | Definir contrato HTTP sobre BE-01. | Filtros, paginacion, errores y ejemplos serializados disponibles. |
| BE-03 | [Repositorios](../ContextoHistorico/Prompts/03-repositorios-queryoptions-consultas-admin-contexto-historico.md) | Implementar lectura con QueryOptions sobre contratos definidos. | Consultas acotadas, orden estable y aislamiento verificados. |
| BE-04 | [Operaciones, documentos, fragmentos y eventos](../ContextoHistorico/Prompts/04-consultas-operaciones-documentos-fragmentos-eventos.md) | Integrar consultas con BE-02/03. | Navegacion por identidades reales sin ejecutar operaciones al consultar. |
| BE-05 | [Integridad y fallidos](../ContextoHistorico/Prompts/05-consultas-integridad-diagnostico-fallidos.md) | Diagnosticar fallos y estados inconsistentes sobre lectura existente. | Diferenciar fallo, pendiente y reprocesable con evidencia; no reprocesar al leer. |
| BE-06 | [Seguridad y auditoria](../ContextoHistorico/Prompts/06-seguridad-auditoria-observabilidad-consultas-admin.md) | Aplicar transversalmente desde BE-02; coordinar BE-16. | Permisos y sanitizacion comprobados en servidor, con correlacion. |
| BE-07 | [Documentacion para frontend y soporte](../ContextoHistorico/Prompts/07-documentacion-frontend-soporte-operativo-consultas-admin.md) | Publicar contratos implementados de BE-02–06. | React dispone de rutas, DTOs, filtros, errores y ejemplos reales sanitizados. |
| BE-08 | [E2E administrativo](../ContextoHistorico/Prompts/08-pruebas-e2e-consultas-admin-contexto-historico.md) | Validar consultas y seguridad durante su entrega. | Evidencia HTTP real; distinguir pruebas estaticas y unitarias. |
| BE-09 | [Configuracion efectiva](../ContextoHistorico/Prompts/09-inventario-configuracion-efectiva-contexto-historico.md) | Inventariar resolucion real de configuracion antes de administrar motores. | Origen y valores efectivos sanitizados; no confundir DB con valor en uso. |
| BE-10 | [OCR](../ContextoHistorico/Prompts/10-admin-config-ocr-contexto-historico.md) | Administrar configuracion OCR sobre BE-09 y permisos. | Validacion y efectos documentados; reutilizar motor existente. |
| BE-11 | [Office](../ContextoHistorico/Prompts/11-admin-config-office-extraction-contexto-historico.md) | Administrar Office sobre BE-09 y permisos. | Configuracion y fallback verificables sin duplicar extraccion. |
| BE-12 | [Workers](../ContextoHistorico/Prompts/12-admin-workers-document-processing-contexto-historico.md) | Consultar salud/configuracion sobre BE-09 y procesamiento existente. | Distinguir configurado, habilitado y operativo; no deducir salud de DI. |
| BE-13 | [Storage y retencion](../ContextoHistorico/Prompts/13-admin-storage-retencion-artefactos-contexto-historico.md) | Gobernar artefactos y retencion sobre infraestructura existente. | Diagnostico seguro sin revelar rutas, secretos ni contenido documental. |
| BE-14 | [Chunking, calidad y limites](../ContextoHistorico/Prompts/14-admin-politicas-chunking-calidad-limites-contexto-historico.md) | Administrar politicas y documentar su efecto en nuevas extracciones. | Cambios validados; efecto sobre documentos existentes explicitado, sin reprocesamiento implicito. |
| BE-15 | [Snapshots y drift](../ContextoHistorico/Prompts/15-admin-auditoria-snapshots-drift-config-contexto-historico.md) | Auditar configuracion efectiva y cambios de BE-09–14. | Diferencias atribuibles y sanitizadas; evidencia de quien/cuando cuando disponible. |
| BE-16 | [Menu y permisos](../ContextoHistorico/Prompts/16-admin-menu-permisos-modulo-administrador-contexto-historico.md) | Preparar RBAC/menu con BE-06, antes de exponer acceso React. | Menu compatible y autorizacion backend efectiva, incluso con llamadas directas. |

## Frontend: prompts y entregables

Todos los siguientes son **frontend React**. Usar el [HTML de referencia](../ContextoHistorico/Frontend/prototipo-admin-contexto-historico.html) para disposicion visual; no inferir APIs ni capacidades implementadas desde el prototipo.

| ID | Prompt fuente | Dependencias | Criterio de cierre |
|---|---|---|---|
| FE-01 | [Arquitectura del modulo](../ContextoHistorico/Frontend/01-fe-arquitectura-modulo-administrador-contexto-historico.md) | BE-01/02, coordinacion BE-16. | Modulo integrado con estructura, navegacion y servicios existentes del frontend. |
| FE-07 | [Seguridad y permisos](../ContextoHistorico/Frontend/07-fe-seguridad-sanitizacion-permisos.md) | FE-01, BE-06/16; transversal. | Controles UI coherentes con servidor; no mostrar informacion sensible ni confiar solo en ocultar botones. |
| FE-02 | [Dashboard](../ContextoHistorico/Frontend/02-fe-dashboard-consultas-admin-contexto-historico.md) | FE-01/07 y consultas BE verificadas. | Estados de carga, vacio, error y datos reales diferenciados. |
| FE-03 | [Operaciones y documentos](../ContextoHistorico/Frontend/03-fe-operaciones-documentos-fragmentos-eventos.md) | BE-04/07. | Listados y detalles correlacionados, filtros/paginacion compatibles. |
| FE-04 | [Fallidos e integridad](../ContextoHistorico/Frontend/04-fe-fallidos-integridad-artefactos.md) | BE-05 y contratos de artefactos requeridos, incluido BE-13 cuando aplique. | Diagnostico interpretable; solo ofrecer acciones respaldadas por API/permisos. |
| FE-05 | [Configuracion](../ContextoHistorico/Frontend/05-fe-configuracion-ocr-office-workers-storage.md) | BE-09–14 segun cada vista. | Solo consulta y validación; reflejar valor efectivo y errores. Política mutable por gabinete en FE-10. |
| FE-06 | [Auditoria y drift](../ContextoHistorico/Frontend/06-fe-auditoria-snapshots-drift.md) | BE-15. | Comparacion y trazabilidad reales, sin datos sensibles. |
| FE-09 | [Extraccion operativa](../ContextoHistorico/Frontend/09-fe-extraccion-documental-operativa-rangos.md) | FE-01/07, SCRUM-443, operaciones asíncronas y permisos verificados. | Tab Extraccion por respuesta/rango/fuentes, dryRun, resultado correlacionado y refresco de estado. |
| FE-08 | [Vitest y Playwright](../ContextoHistorico/Frontend/08-fe-pruebas-vitest-playwright-contexto-historico.md) | Incremental con FE-01–10; cierre integral al final. | Pruebas de permisos, lectura, errores y operaciones; distinguir mocks de integracion real. |

## Integración actualizada — 2026-10-23

Aplicar el [contrato común](../ContextoHistorico/Contrato-Administracion-Historica-Nucleo-OCR.md). BE-01/02/06/16 cierran rutas y permisos primero; BE-03–08 entregan consultas. BE-09–15 consultan servicios compartidos sin mutar perfiles/workers. Usar /admin/consultas en BE/FE de consultas. Seguridad se aplica desde el inicio.

FE-09 requiere aceptación/seguimiento de SCRUM-443; FE-10 requiere contratos congelados por 450 e implementados por 453. Las rutas y DTOs pendientes no se inventan desde React. El núcleo puede funcionar antes del panel. Los 26 tickets OCR/contextos/agente no acreditan entrega de este administrador.

| ID adicional | Prompt | Dependencias | Cierre |
|---|---|---|---|
| FE-10 | [Política OCR por gabinete](../ContextoHistorico/Frontend/10-fe-politica-ocr-por-gabinete.md) | 450/453 y seguridad/navegación real | Política efectiva, concurrencia, permisos y aislamiento probados sin backfill implícito. |

La matriz RBAC canónica está en el contrato común. BE-16 debe actualizar semillas DIAGNOSTICO/PREVIEW; el SQL previo es propuesta, no migración ejecutada ni certificada. Preservar operaciones gcor.ctxhist.index.*; ADM_CTX_HIST_OPERAR no es alias. El prototipo es visual y no acredita contrato ni operación real.

## Traspaso y aceptacion

Antes de cada vista, entregar contrato HTTP implementado, permisos, estados, errores, paginacion, ejemplos sanitizados y evidencia de API. No crear adaptadores frontend basados exclusivamente en contratos propuestos.

Las consultas son solo lectura. Extraccion, reindexacion, retries y cambios de configuracion deben usar operaciones explicitas autorizadas; nunca ejecutarse como efecto de abrir un dashboard. El dryRun no acredita una mutacion exitosa y aceptar un job no acredita extraccion terminal.

Registrar cambios y commits, pruebas ejecutadas y limitaciones, actualizar documentacion tecnica de cada ticket y enlazarla desde el inventario. Reutilizar el patron documental de la guia del agente; conservar las rutas tecnicas prescritas por cada prompt administrativo.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: documentacion. Esta guia no cambia APIs. Para implementaciones nuevas o cambios de contrato/errores aplicar [ERR-01 a ERR-08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) e incluir el enlace en traspasos a repos hermanos.

Identificar contrato serializado y consumidores; preservar significado de message, codigos y HTTP status existentes. Reutilizar mecanismos, conservar causa disponible y distinguir compensacion secundaria. Sanitizar antes de truncar; correlacionar diagnostico seguro HTTP y logs por requestId y mantenerlo disponible en Production. Exigir pruebas de propagacion, sanitizacion, correlacion, compatibilidad y Production, con evidencia por requisito en `architecture-review.json.apiErrorReview` y commits revisados. React debe preservar consumidores existentes y mostrar mensajes funcionales; no atribuir cumplimiento runtime a una revision textual. No ordenar migracion general de APIs.

## Publicación Jira — 2026-10-23

Backend publicado: **SCRUM-456–471**, sprint **1888 ADMIN-CONTEXTO-HISTORICO-BE**, sin iniciar, asignado a Miguel Angel Urueta Miranda. Ver [inventario y 28 dependencias verificadas](Inventario-Jira-Administracion-Historica-Backend-20261023.md). FE-01–10 no se publicaron en esta operación.
