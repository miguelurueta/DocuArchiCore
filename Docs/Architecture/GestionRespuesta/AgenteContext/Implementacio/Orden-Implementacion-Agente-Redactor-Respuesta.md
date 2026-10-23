# Orden de implementacion - Agente redactor de respuesta IA

## Dependencia OCR compartida — 2026-10-22

Para la integración de extracción con almacenamiento, seguir el [paquete de seis fases](../../../ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/README.md). La fase transversal 1 define identidad/política antes de Solicitud 01–02; fases transversales 2–3 habilitan almacenamiento y lector común antes de integrar Solicitud 03–04. Solicitud 04 ahora es adaptador de resultados, sin extractor propio; Solicitud 05 completa el mismo controller de 01. La fase transversal 5 integra/reutiliza estas entregas y la 6 verifica almacenamiento → extracción → consulta → contexto. El [diseño actualizado](../../Respuestas/AgentContext/ContextoSolicitud/Diseno-API-Contexto-Documental-Solicitud-IA.md) precisa referencias, SQL y estados; no hay dependencia circular ni implementación duplicada. Este paquete es backend y su alineación documental no demuestra despliegue.

Estado: guia de ejecucion ajustada a la exploracion local del 2026-10-22. No certifica despliegue ni estado actual de Jira.

## Proposito

### Contexto del solicitante: prerrequisitos de los pasos 8–12

Seguir el [diseño actualizado](../../Respuestas/AgentContext/ContextoSolicitante/Diseno-Contexto-Solicitante-Respuestas-IA.md) y el [inventario de fuentes reales](../../Respuestas/AgentContext/ContextoSolicitante/Fuentes-Reales-Contexto-Solicitante.md). Mantener orden 01 contratos/fuentes/roles → 02 persistencia e identidad versionada → 03 proveedor paginado e indexación → 04 misma API autorizada → 05 verificación integrada. Autorización y pruebas se implementan desde el inicio, no al llegar al último paso.

La base de antecedentes estructurados puede avanzar sin OCR. La rama que entrega fragmentos necesita lector común, permisos y referencias versionadas de DocumentProcessing; no crear extractor propio. Las fuentes con mapeo de persona/rol o autorización no comprobados no se exponen. La alineación de prompts/SQL es documental y no certifica esos prerrequisitos en producción.

Consolidar el orden recomendado para implementar el agente redactor de respuestas IA y sus dependencias de contexto, evitando construir el agente antes de contar con evidencia trazable, validacion contra fuentes y contratos transversales estables.

## Como seguir esta guia

El orden funcional es valido, pero no debe ejecutarse como veinte desarrollos desde cero. La base historica ya tiene implementaciones de persistencia, indexacion, consulta y procesamiento documental. Los pasos 13 y 14 son adaptaciones de esa base. El contrato transversal del paso 1 es un lineamiento que debe concretarse antes de delegar implementacion.

Leer primero la [exploracion de implementacion y brechas](../../Respuestas/AgentContext/Exploracion-Inventario-Implementacion-Y-Brechas-AgentContext.md), que contiene evidencia de codigo y limites de la revision. No se ejecutaron APIs ni pruebas nuevas para elaborar esta guia. Revalidar los checkouts y registrar commits al iniciar cada entrega.

| Fase | Tecnologia | Pasos del inventario inferior | Accion a seguir | Condicion para continuar |
|---|---|---|---|---|
| 0. Preparar alcance | Documentacion / revision backend y consumidores | Previo al 1 | Identificar codigo existente, contratos HTTP, consumidores, commits y entorno objetivo. Separar reutilizacion, adaptacion y desarrollo nuevo. | Alcance concreto por entrega y evidencia de partida; no usar estado documental como prueba de despliegue. |
| 1. Cerrar contrato comun | Arquitectura / contratos backend | 1 | Convertir el lineamiento transversal en instrucciones ejecutables y actualizar los prompts afectados: version, estados, SourceRef, identidad por tenant, resolucion de fuentes y compatibilidad. | Contrato y pruebas esperadas definidos; ninguna dependencia critica queda como un nombre de campo sin comportamiento. |
| 2. Solicitud actual | Backend ASP.NET Core | 2–7, prompts Solicitud 01–06 | Implementar el proveedor factual primario reutilizando resolucion documental y DocumentProcessing. | API real, extraccion, permisos y fuentes comprobados; evidencia HTTP/E2E, incluidos contexto vacio y parcial. |
| 3. Solicitante | Backend ASP.NET Core | 8–12, prompts Solicitante 01–05 | Implementar antecedentes, identidad, motivos de relacion y confianza. | No mezclar personas/tenants; fuentes resolubles y pruebas de privacidad/aislamiento. |
| 4. Adaptar historico | Backend ASP.NET Core | 13–14, prompts Historico 06 y 12 | Modificar lo existente para cumplir contrato comun, identificar fragmentos individualmente y resolver evidencia usada por ejecucion. Corregir errores identificados dentro del alcance del contrato tocado. | Compatibilidad de consumidores y resolucion exacta de fuentes demostradas; HTTP/E2E real. |
| 5. Base del agente | Backend ASP.NET Core | 15–17, prompts Agente 01–03 | Contratos, tools/bindings, configuracion y auditoria. | Cada tool apunta a un proveedor real y cada ejecucion conserva referencias suficientes para verificar sus fuentes. |
| 6. Generar y validar | Backend ASP.NET Core | 18–19, prompts Agente 04–05 | Implementar orquestacion y validador como entrega integrada antes de habilitar borradores al usuario. | Citas resolubles, afirmaciones sin soporte detectadas, estados parciales y revision humana; no presentar un borrador sin validar. |
| 7. Entrega integral | Backend ASP.NET Core | 20, prompt Agente 06 | API, observabilidad, pruebas integrales y documentacion de uso. | Recorrido real solicitud → proveedores → borrador → validacion, con evidencia accesible y contratos publicados. |

La fase 4 puede adelantarse despues de cerrar la fase 1, porque adapta una base existente; la numeracion inferior se conserva como identificador del inventario. Antes de la fase 5 deben estar cerrados los tres proveedores y su resolucion de fuentes.

### Primer trabajo concreto

Empezar por el paso 1, no por el generador. Usar [Integracion-AgentContext-Respuestas-IA.md](../../Respuestas/AgentContext/Integracion-AgentContext-Respuestas-IA.md) y convertir estas brechas en criterios verificables de los prompts afectados:

- El DTO historico no tiene `schemaVersion`; sus fuentes no tienen `contextRequestId` ni `confidence`. Decidir una evolucion compatible, sin renombrar o retirar campos consumidos sin evidencia.
- El historico entrega fragmentos como texto y una referencia al primer fragmento del documento. Definir identidad individual y resolucion por `contextRequestId + sourceType + stableSourceId + fragmentId`, vinculada al tenant autorizado y a la evidencia efectivamente consultada.
- Especificar comportamiento ante fuente ausente, contexto truncado/desactualizado y dependencias fallidas. No inventar evidencia ni tratar historico como hechos del caso actual.
- Precisar almacenamiento/retencion de referencias o snapshots suficientes para revalidar fuentes; no confundir registro de un requestId con reconstruccion de su contenido.
- Incorporar las obligaciones de errores y pruebas de la seccion normativa inferior a cada entrega que cambie APIs.

Esta guia no modifica por si sola los prompts fuente: la preparacion anterior sigue siendo una tarea pendiente.

### Que reutilizar

No volver a implementar backfill, incremental, reconciliacion, OCR, Office ni DocumentProcessing como requisito del agente. Inspeccionar y extender los componentes existentes solo donde la brecha lo requiera. Verificar workers, motores y storage en el entorno objetivo; codigo registrado en DI no garantiza operacion habilitada.

La evidencia historica de SCRUM-325 no sustituye pruebas actuales. La suite JavaScript SCRUM-294 revisada inspecciona archivos con regex; no cuenta como prueba HTTP real.

## Proveedores de contexto y agente redactor

Los tres proveedores entregan evidencia; el agente redactor la consume y produce un borrador sujeto a validacion y revision humana. Ningun proveedor debe redactar, radicar, enviar comunicaciones ni decidir juridicamente.

| Componente | Tecnologia / pasos | Responsabilidad y fuentes | Salida y restricciones | Estado y cierre esperado |
|---|---|---|---|---|
| Contrato transversal | Arquitectura y backend / 1 | Definir envelope, estados, identidad por tenant y referencias comunes de todos los proveedores. | Version, requestId, warnings, missingData, limits y fuentes trazables. Evolucion compatible del historico existente. | Lineamiento disponible; falta concretarlo en prompts y codigo con pruebas de contrato. |
| Contexto de solicitud actual | Backend ASP.NET Core / 2–7 | Obtener evidencia documental y metadata del caso actual; reutilizar resolucion documental y DocumentProcessing. | Hechos y fragmentos del caso, referencias y datos faltantes. Es la fuente factual primaria; no completar datos ausentes con conocimiento general. | Proveedor IA no identificado en la revision. Cerrar contratos, persistencia/indexacion, extraccion y API con permisos y E2E real. |
| Contexto relacionado del solicitante | Backend ASP.NET Core / 8–12 | Resolver antecedentes de la persona con gobierno de identidad y privacidad. | Antecedentes con relationshipReason, confidence y SourceRef. Misma persona no significa mismos hechos. | Proveedor no identificado. Cerrar identidad, aislamiento por tenant, evidencia de relacion, permisos y E2E real. |
| Contexto historico institucional | Backend ASP.NET Core / 13–14 | Consultar read model de respuestas previas y sus documentos; reutilizar indexacion y extraccion existentes. | Patrones y referencias institucionales con limites y calidad. No prueba hechos actuales; consulta online no debe disparar extraccion. | Base implementada. Adaptar version/contrato y referencias de fragmentos, preservar consumidores y verificar HTTP real. |
| Resolucion de fuentes | Backend transversal / 1 y entregas de proveedores, antes del 15 | Reconstruir la evidencia usada por una ejecucion segun contextRequestId, sourceType, stableSourceId y fragmentId, dentro del tenant autorizado. | Fuente resoluble o hallazgo explicito de ausencia/truncamiento. Definir retencion/versionado suficiente; un ID aislado no prueba contenido. | No se identifico resolver transversal completo. Demostrar que cada cita recupera la evidencia efectivamente consultada. |
| Agente redactor | Backend ASP.NET Core / 15–20 | Orquestar tools reales, priorizar solicitud actual y producir borrador auditable. | Borrador, referencias, advertencias y estado. Generacion y validacion deben integrarse antes de exponerlo al usuario; requiere revision humana. | No identificado como implementacion completa. Cerrar contratos/configuracion/auditoria, generacion, validacion y API integral. |

### API y tools: distinguir propuesta de implementacion

| Proveedor o agente | Tool conceptual / funcion | Endpoint canonico propuesto | Estado observado |
|---|---|---|---|
| Solicitud | get_solicitud_document_context | POST api/GestionCorrespondencia/solicitudes/contexto-documental | Pendiente; no confundir con GET del contexto documental del radicado existente. |
| Historico | get_historical_response_context | POST api/GestionCorrespondencia/respuestas/contexto-historico | Endpoint implementado; no acredita binding del agente ni contrato transversal completo. |
| Solicitante | get_solicitante_related_context | POST api/GestionCorrespondencia/solicitantes/contexto-relacionado | Pendiente. |
| Agente | Generar y validar borrador | POST api/GestionCorrespondencia/respuestas/agente-redactor/borrador | Pendiente. validate_response_against_context es una tool conceptual; no se presupone un endpoint adicional. |

Las rutas propuestas provienen del [lineamiento transversal](../../Respuestas/AgentContext/Integracion-AgentContext-Respuestas-IA.md). Los archivos exactos y su secuencia estan en la tabla de veinte pasos de esta guia. No inventar nuevas rutas por analogia con sus nombres.

## Administracion: guia separada

Seguir [Orden-Implementacion-Administracion-Contexto-Historico.md](Orden-Implementacion-Administracion-Contexto-Historico.md) para los dieciseis prompts backend y nueve React, detallados uno a uno con enlaces, dependencias y criterios de cierre.

Esta separacion evita mezclar generacion de respuestas con operacion y soporte. El frente administrativo puede avanzar en paralelo con contratos definidos. El inventario administrativo actual cubre contexto historico; no acredita administracion de solicitud, solicitante ni ejecuciones del agente.

Los nueve prompts React cubren el administrador historico. La pantalla de generacion, revision y aprobacion del borrador requiere definir alcance y prompt especifico si forma parte de la entrega al usuario.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: documentacion. Esta guia no cambia contratos runtime. Las entregas futuras que creen APIs o modifiquen contratos/errores deben aplicar [ERR-01 a ERR-08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y trasladar ese enlace a repos hermanos, donde AGENTS del coordinador no se hereda.

Antes de implementar, identificar serializacion, consumidores y puntos de perdida de causa. Preservar el significado de `message`, codigos y HTTP status existentes; separar mensaje funcional de diagnostico tecnico seguro y reutilizar mecanismos actuales. Preservar causas de excepciones y resultados fallidos, distinguir compensacion secundaria, sanitizar antes de truncar y correlacionar respuesta/logs por requestId. Mantener diagnostico seguro en Production.

Exigir pruebas HTTP serializadas de propagacion, sanitizacion, correlacion, compatibilidad y Production. Registrar evidencia por requisito en `architecture-review.json.apiErrorReview`, con rutas, resultados y commits revisados. Un PASS de prompt-review o una compilacion no certifican cumplimiento. No ordenar migracion general de APIs.

## Cierre de cada entrega

1. Registrar implementaciones reutilizadas y cambios concretos, con commits revisados.
2. Ejecutar pruebas correspondientes al contrato y comportamiento afectados; distinguir estaticas, unitarias y E2E reales.
3. Actualizar la documentacion tecnica indicada en la tabla y el estado del inventario con evidencia. No marcar implementado por existir un prompt.
4. Entregar al siguiente paso contratos reales, permisos, errores, ejemplos sanitizados, limitaciones y comandos/resultados de verificacion.

## Ruta de publicacion de este documento

Ruta local absoluta:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\GestionRespuesta\AgenteContext\Implementacio\Orden-Implementacion-Agente-Redactor-Respuesta.md
```

Ruta relativa en el repo:

```text
Docs/Architecture/GestionRespuesta/AgenteContext/Implementacio/Orden-Implementacion-Agente-Redactor-Respuesta.md
```

## Regla de orden

No implementar `AgenteRedactorRespuesta` como generador de borradores antes de tener:

- contrato transversal `AgentContext`;
- contexto documental de solicitud actual;
- contexto relacionado del solicitante;
- contexto historico alineado al contrato transversal;
- fuentes resolubles por `contextRequestId + sourceType + stableSourceId + fragmentId`;
- mecanismo de resolucion de fuentes para la posterior validacion del borrador.

Si una dependencia no existe, el agente solo debe poder retornar `partial` o `insufficient_context`.

El resolver de fuentes debe estar disponible antes de integrar el generador. El validador del texto generado se construye en el paso 19 y debe integrarse con el paso 18 antes de habilitar borradores al usuario. Esta distincion evita exigir el validador completo antes de construir su entrada.

## Orden para Jira/Sprint

Actualizacion pasos 15–20 (2026-10-22): los seis prompts del agente fueron contrastados y ajustados entre si, con contratos de contexto/OCR y el codigo local. Se mantiene el orden: 01 contratos/controller deshabilitado hasta completar dependencias; 02 configuracion/interfaces; 03 unica persistencia de configuracion/auditoria; 04 generacion sin publicacion hasta integrar 05; 05 validacion obligatoria; 06 cierre del mismo controller y E2E. El SQL asociado se adapto como propuesta de instalacion nueva a MySQL 5.1.37 observado en DA, sin ejecutarlo. Los seis prompt-review pasan; esto no certifica implementacion ni despliegue. La integracion React queda fuera de estos pasos backend.

Actualizacion del paso 14 (2026-10-22): prompt 12 revisado y ajustado a la operacion existente. Exige aceptacion durable sin espera OCR en HTTP, transicion compatible de consumidores, publicacion consistente y referencias versionadas, en coordinacion con el paso 13. No certifica implementacion runtime. Los pasos 15–20 se revisaron en la actualizacion conjunta indicada arriba.

Actualizacion del paso 13 (2026-10-22): adaptar la API historica existente, no crearla otra vez. El [contraste de codigo y base configurada DA](../../Respuestas/AgentContext/ContextoHistorico/Exploracion-Compatibilidad-API-Historica-20261022.md) confirma persistencia de fragmentos y diferencias con los IDs reconstruidos por la API. El prompt 06 completa las brechas que no haya cerrado el paso 1. Acordar las referencias/versionado con el paso 14 antes de implementar su consumo; la integracion no se considera cerrada hasta probar resolucion exacta, compatibilidad HTTP y permisos. El paso 14 cuenta con el contraste documental descrito arriba; los prompts del agente cuentan con el contraste conjunto indicado arriba. Ninguna de estas revisiones certifica compatibilidad runtime.

Los pasos 1–20 corresponden al contrato y la implementacion backend del agente. React se identifica con FE-01–FE-09 en la guia administrativa enlazada; esos prompts no implementan la pantalla de redaccion del agente.

| Orden | Tecnologia | Tema Jira/Sprint | Prompt fuente | Ruta del prompt | Ruta esperada de publicacion tecnica |
|---|---|---|---|---|---|
| 1 | Arquitectura / contratos backend | Normalizacion transversal AgentContext | `Integracion-AgentContext-Respuestas-IA.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/Integracion-AgentContext-Respuestas-IA.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/Core/<SCRUM>-agentcontext-contrato-transversal/` |
| 2 | Backend ASP.NET Core | Contexto documental de solicitud - contratos | `01-diseno-base-contratos-contexto-solicitud.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/01-diseno-base-contratos-contexto-solicitud.md` | `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/ContextoSolicitud/Core/<SCRUM>-contexto-solicitud-contratos/` |
| 3 | Backend ASP.NET Core | Contexto documental de solicitud - persistencia | `02-persistencia-tablas-contexto-solicitud.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/02-persistencia-tablas-contexto-solicitud.md` | `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/ContextoSolicitud/Core/<SCRUM>-contexto-solicitud-persistencia/` |
| 4 | Backend ASP.NET Core | Contexto documental de solicitud - indexacion | `03-indexacion-contexto-documental-solicitud.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/03-indexacion-contexto-documental-solicitud.md` | `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/ContextoSolicitud/Core/<SCRUM>-contexto-solicitud-indexacion/` |
| 5 | Backend ASP.NET Core | Contexto documental de solicitud - adaptador de extracción compartida | `04-extraccion-documental-contexto-solicitud.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/04-extraccion-documental-contexto-solicitud.md` | `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/ContextoSolicitud/Core/<SCRUM>-contexto-solicitud-adaptador-extraccion/` |
| 6 | Backend ASP.NET Core | Contexto documental de solicitud - API tool-calling | `05-api-contexto-solicitud-tool-calling.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/05-api-contexto-solicitud-tool-calling.md` | `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/ContextoSolicitud/Core/<SCRUM>-contexto-solicitud-api-tool-calling/` |
| 7 | Backend ASP.NET Core | Contexto documental de solicitud - observabilidad y E2E | `06-observabilidad-pruebas-e2e-contexto-solicitud.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Prompts/06-observabilidad-pruebas-e2e-contexto-solicitud.md` | `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/ContextoSolicitud/Core/<SCRUM>-contexto-solicitud-observabilidad-e2e/` |
| 8 | Backend ASP.NET Core | Contexto solicitante - contratos | `01-diseno-base-contratos-contexto-solicitante.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Prompts/01-diseno-base-contratos-contexto-solicitante.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoSolicitante/Core/<SCRUM>-contexto-solicitante-contratos/` |
| 9 | Backend ASP.NET Core | Contexto solicitante - persistencia | `02-persistencia-sql-contexto-solicitante.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Prompts/02-persistencia-sql-contexto-solicitante.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoSolicitante/Core/<SCRUM>-contexto-solicitante-persistencia/` |
| 10 | Backend ASP.NET Core | Contexto solicitante - indexacion de antecedentes | `03-indexacion-antecedentes-contexto-solicitante.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Prompts/03-indexacion-antecedentes-contexto-solicitante.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoSolicitante/Core/<SCRUM>-contexto-solicitante-indexacion/` |
| 11 | Backend ASP.NET Core | Contexto solicitante - API tool-calling | `04-api-tool-calling-contexto-solicitante.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Prompts/04-api-tool-calling-contexto-solicitante.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoSolicitante/Core/<SCRUM>-contexto-solicitante-api-tool-calling/` |
| 12 | Backend ASP.NET Core | Contexto solicitante - seguridad, observabilidad y E2E | `05-seguridad-observabilidad-pruebas-contexto-solicitante.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Prompts/05-seguridad-observabilidad-pruebas-contexto-solicitante.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoSolicitante/Core/<SCRUM>-contexto-solicitante-seguridad-e2e/` |
| 13 | Backend ASP.NET Core | Contexto historico - alineacion a contrato transversal | `06-api-contexto-historico-tool-calling.md` + lineamiento transversal | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Prompts/06-api-contexto-historico-tool-calling.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Core/<SCRUM>-contexto-historico-contrato-transversal/` |
| 14 | Backend ASP.NET Core | Contexto historico - fragmentos resolubles para agente | `12-operacion-extraccion-e2e-full-pipeline-contexto-historico.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Prompts/12-operacion-extraccion-e2e-full-pipeline-contexto-historico.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Core/<SCRUM>-contexto-historico-fragmentos-resolubles/` |
| 15 | Backend ASP.NET Core | Agente redactor - contratos base | `01-diseno-base-contratos-agente-redactor-respuesta.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/01-diseno-base-contratos-agente-redactor-respuesta.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Core/<SCRUM>-agente-redactor-contratos/` |
| 16 | Backend ASP.NET Core | Agente redactor - configuracion, catalogo de tools y bindings | `02-configuracion-tools-agente-redactor-respuesta.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/02-configuracion-tools-agente-redactor-respuesta.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Core/<SCRUM>-agente-redactor-configuracion-tools/` |
| 17 | Backend ASP.NET Core | Agente redactor - persistencia y auditoria | `03-persistencia-auditoria-agente-redactor-respuesta.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/03-persistencia-auditoria-agente-redactor-respuesta.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Core/<SCRUM>-agente-redactor-persistencia-auditoria/` |
| 18 | Backend ASP.NET Core | Agente redactor - orquestacion y generacion de borrador | `04-orquestacion-generacion-borrador-agente-redactor-respuesta.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/04-orquestacion-generacion-borrador-agente-redactor-respuesta.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Core/<SCRUM>-agente-redactor-orquestacion-generacion/` |
| 19 | Backend ASP.NET Core | Agente redactor - validacion contra fuentes | `05-validacion-borrador-contra-fuentes-agente-redactor-respuesta.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/05-validacion-borrador-contra-fuentes-agente-redactor-respuesta.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Core/<SCRUM>-agente-redactor-validacion-fuentes/` |
| 20 | Backend ASP.NET Core | Agente redactor - API, observabilidad, E2E y documentacion | `06-api-observabilidad-pruebas-e2e-agente-redactor-respuesta.md` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/AgenteRedactorRespuesta/Prompts/06-api-observabilidad-pruebas-e2e-agente-redactor-respuesta.md` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Core/<SCRUM>-agente-redactor-api-e2e-documentacion/` |

## Rutas canonicas de arquitectura

Prompts y disenos de arquitectura:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/
```

Administracion operativa de contexto historico:

```text
Docs/Architecture/GestionRespuesta/AgenteContext/ContextoHistorico/
```

Plan consolidado de implementacion:

```text
Docs/Architecture/GestionRespuesta/AgenteContext/Implementacio/
```

## Rutas canonicas de documentacion por Sprint/Jira

Contexto documental de solicitud:

```text
Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/ContextoSolicitud/Core/<SCRUM>-<slug>/
```

Contexto historico de respuestas:

```text
Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Core/<SCRUM>-<slug>/
```

Contexto relacionado del solicitante:

```text
Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoSolicitante/Core/<SCRUM>-<slug>/
```

Agente redactor de respuesta:

```text
Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/AgenteRedactorRespuesta/Core/<SCRUM>-<slug>/
```

## Archivos minimos por cada Sprint/Jira

Cada ticket debe crear o actualizar, como minimo:

```text
00-Contexto-Del-Ticket/01-Jira.md
00-Contexto-Del-Ticket/02-Alcance.md
00-Contexto-Del-Ticket/03-Componentes-Existentes.md
00-Contexto-Del-Ticket/04-Reglas-Criticas.md
00-Contexto-Del-Ticket/05-Criterios-De-Aceptacion.md
00-Contexto-Del-Ticket/06-Decision-De-Implementacion.md
01-Resumen.md
02-Modelo-De-Requerimientos.md
03-Cambios-Tecnicos.md
04-Funciones.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
07-Pruebas.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

## Dependencias funcionales

```text
Contrato transversal AgentContext
  -> SolicitudDocumentalContext
  -> SolicitanteRelatedContext
  -> RespuestaHistoricalContext alineado
  -> AgenteRedactorRespuesta contratos/configuracion/persistencia
  -> Orquestacion de borrador
  -> Validacion contra fuentes
  -> API y E2E del agente
```

## Criterio de listo para iniciar el agente redactor

Antes del item 15 deben estar listos:

- `get_solicitud_document_context` con fuentes de solicitud actual.
- `get_historical_response_context` con `SourceRef` compatible.
- `get_solicitante_related_context` con `relationshipReason` y `confidence`.
- `schemaVersion` en todos los proveedores.
- `contextRequestId` en fuentes.
- `fragmentId` resoluble cuando existan fragmentos.
- pruebas E2E reales de cada proveedor.

## Riesgo si se altera el orden

Si se implementa el agente redactor antes de sus proveedores de contexto, el resultado esperado no debe ser `draft`; debe ser `partial` o `insufficient_context`, porque no existira evidencia factual primaria suficiente para sostener un borrador confiable.
