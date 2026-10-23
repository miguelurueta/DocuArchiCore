# Prompt 03 - Proveedor real de casos e indexación de antecedentes

## ROL ESPERADO

Actúa como arquitecto senior .NET especializado en adaptadores legacy, workers, identidad y consistencia eventual. Prerrequisitos: 01–02.

## OBJETIVO

Implementar SolicitanteCaseCandidateProvider, SolicitanteRelatedContextIndexingService y SolicitanteMatchScoringService usando fuentes concretas, paginación y reconciliación. No replicar búsquedas globales de terceros como si fueran antecedentes.

## TRABAJO REQUERIDO

1. Convertir matriz de fuentes en adaptadores por origen/tipo. Para cada join registrar tabla/vista, PK, columna de persona con rol real, vínculo de caso, filtro de ámbito, permiso y cursor. Revalidar contra esquema/fixture reales; fuente desconocida no se inventa.
2. Reutilizar lectura/metadata de TercerosPlantillaValidacionRepository. SolicitaPlantillasRadicacionConReferenciaAsync solo descubre nombres por existencia y tiene ambigüedad de rol: no usarlo directamente como listado de casos. BuscarCandidatosAsync de duplicidad está limitado a 1.000; no representa todos los antecedentes.
3. Implementar consulta inversa paginada de persona/origen hacia radicados y ra_respuesta_radicado, basada en mapeo comprobado. codigo_dest_externo es candidato respaldado por escritor de entrada, no columna garantizada en todo despliegue. No asumir idSolicitud a partir de ID_RESPUESTA_RADICADO.
4. Reutilizar lectura por ID_TAREA_WF cuando la tarea sea conocida y resolver documentos por respuesta/anexos si se necesita evidencia. No invocar ActualizaIdTareaWfPorRadicadoAsync ni otros writes para construir una consulta.
5. Construir caso canónico y roles (solicitante/representante/destinatario si están documentados); la mera pertenencia al mismo expediente o relación workflow no confirma identidad. Registrar razón, evidencia de identidad y procedencia, no solo un score.
6. Matching fuerte solo si mismo ámbito/tipo/origen coherentes. Conflictos fuertes -> evento/motivo controlado y no asociación automática. Candidatos por correo/nombre/dirección no fusionan sujetos; default de consulta excluye débiles.
7. Identidad técnica del worker autorizada por partición; obtener datos mínimos, sin indexar según un usuario final arbitrario. Proyección no otorga permisos. Leer con autorización actual y excluir caso actual en API.
8. Paginación por cursor determinista y límites configurados. Registrar límite/continuación; no marcar inventario completo al agotar límite fijo. Un fallo de fuente produce cobertura incompleta, no empty global.
9. Upserts transaccionales, dedupe de eventos, checkpoint tras commit, reintentos acotados y lease recuperable. Reconciliar correcciones de identidad, enlaces anulados, borrado de fuente, desvinculación y cambios de versión. Evitar restauración de estado por eventos viejos.
10. Metadata y referencias estructuradas no requieren OCR. Rama documental solo usa lector/resultados comunes; documentar disponibilidad pendiente/excluida/fallida sin bloquear indexación. Preparación se delega al flujo común fuera de la tool, sin segunda cola OCR.

## RESTRICCIONES CRÍTICAS

No barridos sin límite dentro de HTTP, joins por nombre libre, roles inferidos por nombre físico, fusión automática, datos sensibles completos o extracción propia. No reutilizar métodos de existencia como autorización. No convertir error de fuente en ausencia de antecedentes.

## FLUJO OFICIAL

Partición autorizada -> candidatos por origen y rol comprobado -> identidad normalizada -> reglas de conflicto -> vínculo sujeto/caso canónico -> referencias y revisión -> evento -> checkpoint -> reconciliación.
La consulta posterior vuelve a autorizar cada caso/documento.

## PRUEBAS OBLIGATORIAS

Build, unit, focal de provider/scoring/indexador; inventario local E2E Tools/e2e-agent/. Fixtures de escritor/lector de entrada con responsable interno distinto del remitente externo, otras plantillas/tipos, mismo ID entre tablas y scopes. Dos roles en caso, alias de mismo caso, identificador fuerte contradictorio, correo compartido, más de 1.000 candidatos, fallo parcial, crash antes/después de checkpoint, evento duplicado/tardío y corrección de persona. Verificar fuentes SQL reales autorizadas; mocks no certifican los joins.

## CRITERIOS DE ACEPTACIÓN

Cada relación entregada tiene origen, rol, identidad y caso trazables; paginación/reconciliación funcionan sin duplicados ni pérdida de avance. Ningún método genérico de duplicidad o existencia se presenta como proveedor terminado.

## CONTEXTO Y FUENTES OBLIGATORIAS

Leer el [diseño actualizado](../Diseno-Contexto-Solicitante-Respuestas-IA.md), el [inventario de fuentes reales](../Fuentes-Reales-Contexto-Solicitante.md), el [SQL propuesto](../Sql/estructura-tablas-contexto-solicitante.sql) y la [integración transversal](../../Integracion-AgentContext-Respuestas-IA.md). Las rutas son evidencia de código inspeccionado, no de datos ni despliegue; registrar commits y revalidar el checkout antes de implementar.

El componente devuelve antecedentes, no prueba hechos de la solicitud actual ni decide duplicidad. Metadata de casos puede funcionar sin OCR. Para fragmentos documentales consumir resultados versionados comunes de DocumentProcessing/OCR/Office; no crear motor, resolver físico ni cola propia. La tool nunca dispara ni espera extracción.

## REGLAS COMUNES DE IDENTIDAD Y AUTORIZACIÓN

- Resolver ámbito, solicitud actual y su persona/rol desde fuentes autorizadas. No aceptar que documento, alias, idTercero o nombre enviados por cliente concedan acceso. Parámetros de identidad deben coincidir con la identidad resuelta; búsquedas administrativas de otra persona requieren permiso explícito separado.
- Construir identidad con ámbito + origen/plantilla + tipo/rol + registro. Documento incluye tipo y emisor/país cuando la fuente lo conozca. No equiparar IDs de tablas/plantillas diferentes ni inferir rol por nombre de columna.
- En RegistroPlantillaBuilder de entrada, Destinatario_Externo_id_Dest_Ext recibe responsable interno y Remit_Dest_Interno_id_Remit_Dest_Int recibe remitente externo. Otras consultas usan nombres semánticos opuestos: comprobar plantilla/tipo/escritor/lector con fixtures; no generalizar ese mapeo a todos los históricos.
- Usar clave de sujeto opaca estable independiente del token de matching. HMAC-SHA-256 para identificadores personales, secreto fuera de DB, namespace de ámbito/tipo/origen, normalización y key_version explícitos. No SHA-256 simple de cédula/correo; tampoco un salt aleatorio por fila que impida igualdad. No guardar claves ni PII en logs.
- Identificadores fuertes contradictorios no se fusionan; marcar conflicto y excluir asociación automática. Correo/dirección compartidos o similitud de nombre son señales débiles, no identidad confirmada. Default de la tool excluye candidatos débiles; habilitarlos exige permiso/política y advertencias, sin fusionar sujetos.
- Aplicar autorización vigente por ámbito, caso y documento antes de ranking, paginación, conteos y lectura de fuentes. La identidad del solicitante no es autorización. El índice común se construye con identidad técnica limitada; no según los permisos del primer usuario que lo consulte.
- UsuarioTieneAccesoRespuestaRadicadoAsync revisado valida usuario positivo y existencia de respuesta, no ACL suficiente. No usarlo como única autorización. Si no se encuentra una regla efectiva, bloquear exposición del caso/documento afectado y documentar el requisito; no asumir acceso permitido.
- Excluir el caso actual usando identidad canónica; consolidar sus registros de solicitud/tarea/respuesta para no presentar el mismo antecedente varias veces. Revisar relaciones múltiples, anulaciones, cambios de identidad, borrados y revocaciones con reconciliación idempotente.
- sourceCoverage distingue cobertura de antecedentes y disponibilidad documental. ready metadata no promete OCR; si se solicitaron fragmentos y faltan, partial con motivo. empty solo tras consulta autorizada completa sin antecedentes; fallo, índice pendiente o identidad ambigua no equivalen a empty.

## ESTRUCTURA AFECTADA

Rutas canónicas por responsabilidad:
- DocuArchi.Api/Controllers/<Dominio>/<Componente>/
- MiApp.DTOs/DTOs/<Dominio>/<Componente>/
- MiApp.Models/Models/<Dominio>/<Componente>/
- MiApp.Services/Service/<Dominio>/<Componente>/
- MiApp.Repository/Repositorio/<Dominio>/<Componente>/

Dominio: GestionCorrespondencia. Componente: Solicitantes/AgentContext/ContextoSolicitante.
Conservar rutas existentes si ya están implementadas; no crear tipos duplicados.
DI modular en DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs, módulo SolicitanteRelatedContext. Program.cs solo invoca builder.Services.Add<Modulo>(builder.Configuration). Verificar lifetimes de worker/scoped.

## REPOSITORIOS Y FRONTERA HTTP

Usar IDapperCrudEngine, DapperCrudEngine y QueryOptions; SQL parametrizado y nombres dinámicos procedentes de metadata autorizada/allowlist. No introducir Entity Framework. No SQL en controller ni acceso directo a repositorios; delegar a service/use case.
Para el endpoint afectado usar [ApiController], [Authorize], AppResponses<T>, Swagger/OpenAPI y ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Sanitizacion existentes. No crear controller adicional en fases internas para satisfacer la plantilla. Definir requestId, Code y UserMessage según contrato real.

## OBSERVABILIDAD OBLIGATORIA

Registrar requestId, usuarioId cuando resuelto, stage, operation, durationMs, errorCode, metaStatus, conteos y códigos de motivo. Correlacionar jobs/eventos sin revelar persona. No registrar tokens, passwords, connection strings, contenido documental, SQL sensible, cédula/correo/dirección, claves HMAC, hash de matching ni texto completo. Los identificadores operativos deben ser opacos y sujetos a retención.

## DOCUMENTACIÓN TÉCNICA

Ubicar documentación existente y actualizar documentación existente afectada mediante enlaces y cambios, preservando evidencia histórica. Cada implementación tiene su SCRUM real: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/. Para este módulo mantener la ruta técnica acordada en la guía del agente; resolver ID real antes de cerrar, no inventarlo.

Para entrega API/E2E crear 01-Resumen.md, 02-Modelo-De-Requerimientos.md, 03-Cambios-Tecnicos.md, 04-Funciones.md, 05-Contratos-Api.md, 06-Documento-Tecnico-Frontend.md, 07-Pruebas.md, 08-Observabilidad.md y 09-Riesgos-Y-Compatibilidad.md. Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md y Diagramas/04-Clases.md en Mermaid.
02-Cambios-Tecnicos.md y 05-Pruebas.md son nombres históricos: enlazarlos si existen, sin crear copias duplicadas de la estructura ampliada. El documento frontend explica consumo y estados; no autoriza implementación React.

Documentar funciones, parámetros, retorno y errores; tablas/columnas/filtros, fuentes y rol real, permisos, composición, contratos, migraciones, rollback y pruebas. Iniciar cambios técnicos con tabla de repos/rutas/piezas/entradas/salidas. Código, prueba y resultado deben identificarse por commit/hash.

## ENTREGABLE FINAL

Archivos/repos modificados, mapa fuente → identidad → caso → evidencia, pruebas ejecutadas y resultados, documentación por SCRUM, architecture-review.json y limitaciones. Separar implementado/verificado/bloqueado. No ejecutar backfill productivo, publicar ni modificar Jira automáticamente.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API nueva.
Alcance: contribuir desde esta fase al POST api/GestionCorrespondencia/solicitantes/contexto-relacionado propuesto, incluida propagacion de errores y privacidad. Inventariar implementación real: si el endpoint ya existe, reclasificar como API existente y exigir compatibilidad. Las entregas internas prueban causa/contratos de su capa y vinculan la evidencia HTTP a 04–05, sin crear controller para simular cierre.

Aplicar ERR-01 a ERR-08 de `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md` durante diseno, implementacion y pruebas. Incluir esta ruta en el traspaso a cada repo hermano: AGENTS del coordinador no se hereda alli. Reutilizar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory y Sanitizacion existentes; no crear otro mecanismo por defecto ni ordenar migracion general de APIs.

ERR-01/02: Se debe publicar en la respuesta HTTP diagnostico sanitizado con etapa (Stage), operacion (Operation), codigo tecnico (TechnicalCode) y detalle (TechnicalDetail) disponibles, preferentemente en meta.Metadata. Separar errors[].Code estable y errors[].UserMessage funcional, conservar message y meta.RequestId. No inventar informacion desconocida.

ERR-03: Preservar la causa y cadena interna entre repositorio, servicio y frontera HTTP, incluso un resultado fallido (Success=false). Conservar la causa principal y distinguir fallos secundarios de compensacion o rollback. No descartar upstreamErrors sin extraer la causa segura disponible.

ERR-04: Exigir sanitizacion antes de truncar. No exponer ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Preferir descripciones controladas cuando no se pueda garantizar la limpieza del proveedor.

ERR-05: Correlacionar respuesta y logs por RequestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

ERR-06: Mantener diagnostico seguro disponible en Production, visible en Network sin depender de stdout ni Development. Console requiere comportamiento frontend y no se promete automaticamente.

ERR-07: Inspeccionar consumidores, serializadores y resolucion de HTTP status; conservar significado de message, codigos y estados existentes. Exigir evidencia y pruebas de compatibilidad. Si existe diagnostico equivalente, documentar contrato alternativo y evidencia de equivalencia sin migrarlo. Para API nueva registrar el contrato inicial y la compatibilidad de infraestructura compartida; justificar cualquier requisito no aplicable conforme a la norma.

ERR-08: Ejecutar pruebas de contrato, sanitizacion, propagacion de causa, compatibilidad y correlacion observable. Una aprobacion textual no demuestra cumplimiento runtime ni resuelve el incidente original.

Inspeccionar codigo y ejecutar pruebas de respuesta HTTP serializada: causa conocida/desconocida, resultado fallido sin excepcion, fallo secundario de compensacion cuando exista, secretos/rutas/datos personales, sanitizacion antes del truncado y configuracion Production. Registrar por requisito en architecture-review.json.apiErrorReview explicacion, referencias y hashes de codigo/prueba/resultado, comando ejecutado y resultado, con commits revisados. No declarar passed sin ejecutar y examinar las aserciones. En entregas internas de persistencia/configuracion, probar la propagacion interna y vincular la verificacion HTTP a la entrega de API dependiente; no inventar un controller para aprobar esta fase ni declarar cierre HTTP anticipado.

## EXPLORACION E2E Y EVIDENCIA DE ENTREGA

Antes de implementar, realizar inventario local E2E de `Tools/e2e-agent/` y pruebas .NET relacionadas. Registrar rutas, contratos cubiertos, entorno requerido y decision de reutilizar/extender/crear en la documentacion del ticket. Distinguir inspeccion estatica de archivos, unit tests con dobles e integracion HTTP real. Un test que busca texto con regex no acredita E2E HTTP.

Ejecutar build, unit tests y prueba focal segun la capa afectada. Ejecutar E2E real del recorrido que esta entrega habilita, con fixtures sinteticos autorizados y evidencia sanitizada; documentar dependencias pendientes sin declarar el recorrido completo aprobado. Las verificaciones de seguridad y errores son incrementales, no se posponen al ultimo prompt.

## DOCUMENTACION Y TRAZABILIDAD DE ESTA ENTREGA

Ubicar documentacion existente y actualizar documentacion existente cuando cambie el componente; conservar sus enlaces y no duplicar reportes. Para tickets nuevos usar `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`, sustituyendo placeholders por el dominio/componente y ticket reales segun la guia de orden de implementacion.

Para nuevas entregas, la numeracion canonica es: `01-Resumen.md`, `02-Modelo-De-Requerimientos.md`, `03-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `07-Pruebas.md`, `08-Observabilidad.md`, `09-Riesgos-Y-Compatibilidad.md`, mas contexto del ticket y `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md` en Mermaid. Documentar funciones, parametros, retorno y errores.

Los nombres `02-Cambios-Tecnicos.md` y `05-Pruebas.md` presentes en instrucciones anteriores son convenciones historicas: actualizar esos archivos si ya existen en el ticket, pero no crear una segunda copia junto a `03-Cambios-Tecnicos.md` y `07-Pruebas.md`. Esta regla resuelve la numeracion documental anterior de este prompt; no renombrar historicos sin actualizar enlaces. Los documentos de Architecture conservan el diseno; la evidencia de implementacion va en la carpeta tecnica del ticket. Registrar matriz requisito → codigo → prueba → resultado y los commits de repos hermanos.
