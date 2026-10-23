# Exploración del inventario, implementación y brechas de AgentContext

Fecha: 2026-10-22.

Estado: diagnóstico documental basado en inspección de los checkouts locales. No certifica despliegue ni cierre de tickets.

## Alcance y método

Se contrastaron los diseños, el orden de implementación y los prompts de `Docs/Architecture/GestionRespuesta/` con código de los repos hermanos `DocuArchi.Api`, `MiApp.Services`, `MiApp.Repository`, `MiApp.DTOs`, `MiApp.Models` y con `D:/imagenesda/React/DocuArchiCore.react/src`.

La revisión incluyó contratos DTO, controllers, servicios, repositorios, registro de dependencias, integración con DocumentProcessing y pruebas/documentación existentes. Se buscaron nombres de componentes, rutas HTTP y símbolos alternativos de los proveedores y del agente. «No encontrado» se limita a estos checkouts y búsquedas; no afirma ausencia en otras ramas o despliegues.

No se ejecutaron APIs, consultas SQL ni pruebas durante esta exploración. Los resultados de pruebas citados son evidencia documental histórica y se identifican como tales. No se consultó el estado actual de Jira. No se modificó código de implementación.

## Diagnóstico principal

Existe una base implementada de contexto histórico: persistencia, indexación, extracción documental, integración OCR/Office y API de consulta. Esto no equivale a tener implementado el agente redactor completo.

Las brechas principales son normalizar el contrato transversal, resolver las fuentes exactas usadas en una ejecución, implementar los proveedores de solicitud y solicitante, y construir la generación y validación del borrador. La administración del histórico y su frontend constituyen un alcance adicional al de las APIs operativas de indexación existentes.

## Inventario contrastado con implementación

| Componente | Evidencia observada | Pendiente o ajuste | Diagnóstico |
|---|---|---|---|
| Contrato transversal AgentContext | El DTO histórico contiene `RequestId`, `ContextStatus`, `Fuentes`, `DatosFaltantes`, `Warnings` y `Limits`. No tiene `SchemaVersion`; sus fuentes no tienen `ContextRequestId` ni `Confidence`. | Adaptar el contrato preservando consumidores. Resolver explícitamente las diferencias `fuentes/sources` y `datosFaltantes/missingData`. | Parcial; primera brecha de integración. |
| Persistencia histórica | Hay modelos y repositorios de índices, documentos, fragmentos, eventos, operaciones y checkpoints, registrados en DI. | Verificar esquema desplegado y aislamiento por tenant frente al contrato transversal. | Base implementada; entorno no certificado. |
| Backfill e incremental | Hay servicios concretos de backfill, procesamiento incremental y reconciliación, con checkpoints y búsqueda por fuente estable. | Confirmar ejecución operativa y mantenimiento de frescura en el entorno objetivo. | Implementado en código; reutilizar. |
| Extracción y OCR/Office | El adaptador histórico usa `IDocumentProcessingService`, crea jobs, consulta estados y recupera texto. Hay integración OCR/Office y workers. | Verificar motores, storage, configuración efectiva y workers activos en despliegue. | Implementado con dependencias operativas. |
| API operativa de indexación | Controller con `estado`, `backfill`, `reconciliar`, `reindexar`, `reintentar-fallidos` y `extraer-documentos`, con validación de permisos. | Conectar las pantallas pendientes manteniendo contratos. | Implementada. |
| API histórica para tool-calling | Existe `POST api/GestionCorrespondencia/respuestas/contexto-historico`, servicio y repositorio de lectura, límites y advertencias de uso del histórico. | Alinear AgentContext y verificar contrato HTTP. El endpoint no demuestra registro ni consumo por un agente. | API implementada; integración pendiente. |
| Fuentes y fragmentos resolubles | Hay `StableSourceId` y `FragmentId`. El DTO entrega fragmentos como `List<string>`; el documento recibe el identificador del primer fragmento. | Identificar cada fragmento citable y resolver la evidencia exacta por `contextRequestId + sourceType + stableSourceId + fragmentId`. No se encontró ese resolver transversal. | Parcial; bloquea validación sólida de citas. |
| Contexto de solicitud actual | No se encontró el proveedor IA ni su endpoint canónico propuesto. Sí existe `ContextoDocumentalRadicadoController` para resolución documental. | Implementar evidencia de solicitud reutilizando resolución y procesamiento existentes. El endpoint documental no acredita el contrato IA. | Proveedor pendiente; infraestructura aprovechable. |
| Contexto del solicitante | No se encontraron DTOs, servicios ni endpoint correspondientes al proveedor propuesto. | Identidad, antecedentes, indexación, `relationshipReason`, confianza, privacidad y aislamiento. | Pendiente. |
| Contratos, tools y auditoría del agente | No se encontró implementación del componente propuesto, bindings ni ejecución/auditoría de borradores. | Configuración, contratos, persistencia y trazabilidad de ejecuciones y fuentes. | Pendiente. |
| Generación de borrador | No se encontró el orquestador ni el endpoint propuesto. | Integrar proveedores, prioridad de fuentes y estados `draft`, `partial`, `insufficient_context`. | Pendiente. |
| Validación del borrador | No se encontraron los servicios propuestos de validación/matching ni `validate_response_against_context`. | Resolver citas y detectar afirmaciones sin soporte antes de presentar borradores. | Pendiente. |
| API y E2E del agente | No se encontró recorrido completo solicitud → contexto → borrador → validación. | Endpoint, autorización, observabilidad y pruebas integrales. | Pendiente. |
| Consultas administrativas del histórico | Las APIs existentes cubren operaciones de indexación; no se encontró la superficie administrativa propuesta de exploración e integridad. | Consultas de operaciones, documentos, fragmentos, eventos y diagnóstico. | Pendiente; separado de indexación. |
| Administración de configuración | Hay opciones y servicios técnicos OCR/Office/DocumentProcessing. No se encontraron las APIs administrativas propuestas de configuración efectiva, snapshots y drift. | Administrar las capacidades existentes sin duplicar motores, colas o configuración. | Infraestructura parcial; administración pendiente. |
| Frontend administrativo | Hay nueve prompts y HTML. No se encontraron referencias al módulo de contexto histórico/agente en el `src` React revisado. | Módulo, vistas, permisos, integración y pruebas. | Diseñado; implementación no identificada. |
| Errores del histórico | La fábrica recibe `upstreamErrors` pero no los utiliza. Su sanitización filtra palabras específicas, sin eliminación general de rutas absolutas. | Preservar causa, sanitizar y comprobar compatibilidad, correlación y Production al modificar el contrato. | Brecha concreta; no declarar cumplimiento. |
| Pruebas | Hay pruebas .NET y evidencia documental de E2E real de procesamiento histórico. La prueba JavaScript SCRUM-294 inspecciona código con regex; no invoca HTTP. | Separar estáticas, unitarias y E2E reales; completar contrato transversal y agente integral. | Cobertura parcial; no certifica agente listo. |

## Tabla de prompts que cubren los pendientes

Las rutas siguientes son relativas a `Docs/Architecture/GestionRespuesta/`. Los rangos representan archivos numerados dentro de la carpeta, no una certificación de suficiencia de todos sus criterios.

| Pendiente | Ruta relativa | Cobertura |
|---|---|---|
| Contexto de solicitud | `Respuestas/AgentContext/ContextoSolicitud/Prompts/` — 01–06 | Tiene prompts. |
| Contexto del solicitante | `Respuestas/AgentContext/ContextoSolicitante/Prompts/` — 01–05 | Tiene prompts. |
| Configuración, auditoría, generación, validación y API del agente | `Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/` — 01–06 | Tiene prompts. |
| Adaptación de la API histórica | `Respuestas/AgentContext/ContextoHistorico/Prompts/06-api-contexto-historico-tool-calling.md` | Reforzar alineación con el contrato transversal. |
| Fragmentos y trazabilidad histórica | `Respuestas/AgentContext/ContextoHistorico/Prompts/12-operacion-extraccion-e2e-full-pipeline-contexto-historico.md` | Cobertura parcial de resolución exacta de fuentes. |
| Administración del histórico | `AgenteContext/ContextoHistorico/Prompts/` — 01–16 | Tiene prompts. |
| Frontend administrativo | `AgenteContext/ContextoHistorico/Frontend/` — 01–09 | Tiene prompts y `prototipo-admin-contexto-historico.html`. |
| Contrato común y resolución de fuentes | `Respuestas/AgentContext/Integracion-AgentContext-Respuestas-IA.md` | Lineamiento; trasladar obligaciones completas a instrucciones ejecutables de los prompts afectados. |
| Validación del borrador contra fuentes | `Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/05-validacion-borrador-contra-fuentes-agente-redactor-respuesta.md` | Tiene prompt; depende del resolver de fuentes. |
| Pérdida de causa y sanitización histórica | `Respuestas/AgentContext/ContextoHistorico/Prompts/06-api-contexto-historico-tool-calling.md` | Incluir explícitamente defectos detectados y obligaciones ERR-01–ERR-08; instrucciones generales actuales no bastan. |
| Orden consolidado | [Orden-Implementacion-Agente-Redactor-Respuesta.md](../../AgenteContext/Implementacio/Orden-Implementacion-Agente-Redactor-Respuesta.md) | Secuencia de veinte pasos. Ubicado en `GestionRespuesta/AgenteContext/Implementacio/`, fuera de `Respuestas/AgentContext/`. |
| Orden de administracion backend y React | [Orden-Implementacion-Administracion-Contexto-Historico.md](../../AgenteContext/Implementacio/Orden-Implementacion-Administracion-Contexto-Historico.md) | Guia separada con los dieciseis prompts backend y nueve React, enlaces individuales, dependencias y criterios de cierre. |

Los pendientes funcionales principales tienen prompts. No es necesario recrear la serie; sí reforzar los contratos transversales, la resolución de fuentes y los errores antes de ejecutarla.

La cobertura anterior corresponde a los componentes inventariados. Los prompts administrativos cubren contexto historico, no acreditan administracion de solicitud, solicitante ni ejecuciones del agente. Los nueve prompts React tampoco cubren la pantalla de generacion, revision y aprobacion del borrador. Si esas experiencias forman parte de la entrega, requieren alcance y prompts especificos.

## Ajustes del inventario y evidencia histórica

| Hallazgo | Ajuste recomendado |
|---|---|
| El orden mezcla componentes nuevos con capacidades históricas implementadas. | Clasificar cada entrega como existente, adaptación o desarrollo nuevo, con evidencia. |
| El README administrativo enumera frontend 01–08, pero existe el 09 de extracción por rangos. | Incorporar el 09 y sus dependencias operativas al índice. |
| SCRUM-325 documenta SCRUM-294 como pendiente, pero hay código y documentación de SCRUM-294. | Conservar el contexto histórico y actualizar el estado consolidado; no inferir el estado actual de Jira. |
| El cierre terminal documentado de SCRUM-325 usa un radicado, aunque menciona criterios de múltiples fixtures. | No atribuir cobertura de varios radicados sin evidencia adicional. |
| Se exige validación contra fuentes antes del agente, pero su validador aparece en el paso 19. | Distinguir resolver de fuentes previo y validador del borrador posterior. |
| La suite SCRUM-294 denominada E2E lee archivos y ejecuta regex. | Identificarla como verificación estática y añadir evidencia HTTP real antes de certificar integración. |

## Orden recomendado

1. Contrato transversal y resolución de fuentes.
2. Contexto de solicitud actual.
3. Contexto relacionado del solicitante.
4. Adaptación del histórico al contrato común.
5. Configuración, contratos y auditoría del agente.
6. Generación y validación del borrador antes de habilitarlo al usuario.
7. API y E2E del recorrido completo.

La administración y su frontend pueden avanzar en paralelo cuando sus contratos estén definidos, reutilizando las APIs operativas existentes.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: documentación. Este archivo registra una exploración; no modifica APIs ni acredita cumplimiento runtime.

Las futuras modificaciones al contrato o manejo de errores deben aplicar [ERR-01 a ERR-08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md). El traspaso a repos hermanos debe incluir esa norma porque las instrucciones del coordinador no se heredan allí. Se debe identificar contrato serializado y consumidores, preservar códigos y significado de `message`, mantener la causa disponible, sanitizar antes de truncar y correlacionar respuesta y logs. Exigir pruebas de respuesta HTTP, compatibilidad, propagación de causa, sanitización y Production, y evidencia por requisito en `architecture-review.json.apiErrorReview`. No ordenar una migración general ni atribuir cumplimiento a un PASS textual.

## Evidencia técnica consultada

Las rutas de implementación se expresan desde el directorio padre del repositorio coordinador (`D:/imagenesda/GestorDocumental/DocuArchiCore/`). Esta exploración no fija hashes o commits; debe revalidarse si cambian los checkouts.

| Evidencia | Ruta |
|---|---|
| DTO histórico | `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextResponseDto.cs` |
| DTO documental y fragmentos | `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalDocumentContextDto.cs` |
| Consulta y construcción de fuentes | `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextService.cs` |
| Errores históricos | `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextErrorResponseFactory.cs` |
| Registro de implementaciones | `DocuArchi.Api/Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs` |
| Consulta HTTP | `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs` |
| Operaciones HTTP | `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextIndexacionController.cs` |
| Adaptador documental | `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/DocumentProcessing/Adapters/RespuestaHistoricalDocumentProcessingAdapter.cs` |
| Resolución documental existente | `DocuArchi.Api/Controllers/GestorDocumental/ContextoDocumental/ContextoDocumentalRadicadoController.cs` |
| Persistencia y lectura | `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/` |

Evidencia documental y pruebas en el coordinador:

- `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-325-implementacion-pruebas-e2e-integracion-historico/03-e2e-real-cierre-contexto-historico-docproc/07-Pruebas.md`.
- `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Core/SCRUM-294-api-contexto-historico-tool-calling/07-Pruebas.md`.
- `Tools/e2e-agent/test/scrum294ContextHistoryToolCalling.e2e.test.js`.
- `Tests/TramiteDiasVencimiento.Tests/RespuestaHistoricalContextServiceTests.cs` y pruebas relacionadas de persistencia, indexación, extracción, permisos e integración con DocumentProcessing.

La evidencia histórica documenta un cierre terminal OCR/Office y una corrida de concurrencia, pero no sustituye la validación del entorno actual ni la integración de los proveedores aún pendientes.
