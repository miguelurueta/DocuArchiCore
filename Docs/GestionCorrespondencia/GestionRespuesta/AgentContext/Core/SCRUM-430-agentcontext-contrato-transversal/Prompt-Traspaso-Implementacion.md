# SCRUM-430 — Implementación del contrato transversal AgentContext

## ROL ESPERADO

Actúa como arquitecto backend ASP.NET Core responsable de ejecutar el diseño refinado de SCRUM-430 y sus tareas atómicas, con trazabilidad por requisito y compatibilidad demostrada. Antes de modificar cada repo lee sus instrucciones propias: AGENTS del coordinador no se hereda en repos hermanos.

## OBJETIVO

Adaptar de manera compatible POST api/GestionCorrespondencia/respuestas/contexto-historico al envelope común y entregar contratos reutilizables, referencias comprobables y resolución exacta autorizada. Aplicar design.md D-01..D-08 y specs/jira-scrum-430/spec.md RQ-01..RQ-08 del cambio openspec/changes/scrum-430-agente-redactor-respuesta-integracion/. No construir proveedores completos ni el agente redactor.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente.
Alcance: histórico existente y sus productores de errores tocados. Aplicar ERR-01 a ERR-08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md durante diseño, implementación y pruebas; no ordenar migración general de APIs.

Separar errors[].Code público estable y errors[].UserMessage funcional del diagnóstico técnico; conservar significado de message y meta.RequestId. Publicar en meta.Metadata los valores disponibles de Stage, Operation, TechnicalCode y TechnicalDetail, sin inventar causas desconocidas.

Preservar causa principal y cadena entre repositorio, servicio y frontera HTTP, incluso Success=false sin excepción. Consumir upstreamErrors sin perder la causa y distinguir errores secundarios de rollback o compensación. Reutilizar ErrorCatalog, ErrorDescriptor y ErrorResponseFactory y la infraestructura de sanitización existente; no crear otro mecanismo por defecto.

Sanitizar antes de truncar. No publicar ex.Message crudo, ex.ToString(), SQL, rutas absolutas, stack traces, secretos ni datos personales o documentales. Preferir descripciones controladas cuando no se garantice la limpieza. Aplicar estas prohibiciones a logs y respuestas HTTP.

Correlacionar respuesta y logs por requestId con stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. Mantener diagnóstico público seguro disponible en Production, visible en Network sin depender de stdout ni Development. Console requiere comportamiento frontend y no se promete en esta entrega.

Inspeccionar consumidores, serializadores y resolución de HTTP status antes de cambiar el contrato. Conservar message, Code, UserMessage y estados observados; documentar equivalencia si existe otro diagnóstico seguro. Ejecutar pruebas de respuesta HTTP serializada, contrato, sanitización antes de truncar, propagación de causa, compatibilidad y correlación observable en Production. Cubrir causa conocida/desconocida, resultado fallido sin excepción y fallo secundario de compensación cuando exista; si no existe, demostrar su ausencia.

Registrar ocho entradas de requisitos ERR-01..ERR-08 en architecture-review.json.apiErrorReview con scope=existing_api_errors, explicación de aserciones observadas, código/prueba/resultado y SHA256, comando realmente ejecutado y testOutcome. No declarar passed por prompt-review, compilación o lista de campos. Incorporar norma, evidencia y commits revisados en cada traspaso.

## RESTRICCIONES CRITICAS

- Aplicar las plantillas canónicas `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/` y `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs` a las rutas concretas indicadas abajo. Son patrones de organización, no carpetas literales por crear. El patrón de llamada de DI es `builder.Services.Add<Modulo>(builder.Configuration)`, resuelto al módulo histórico existente.
- En controller: no SQL, no acceso directo a repositorios; delegar a service/use case.
- Conservar nombres, rutas y tipos previos; no renombrar Fuentes/DatosFaltantes ni modificar el casing global. La API usa PropertyNamingPolicy=null. Añadir AgentContext opcional conforme al diseño, con propiedades internas JSON explícitas.
- Ubicar y actualizar documentación existente del componente enlazando antecedentes; mantener separados los cambios/evidencias de este SCRUM. Si no se encuentra el antecedente, solicitar su ruta antes de duplicar documentos.
- Mantener el controller existente en `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs`, con [ApiController], [Authorize], AppResponses<T> y Swagger/OpenAPI. El controller no contiene SQL ni acceso directo a repositorios: delega al service/use case. No crear ruta contexto-agente ni controller sustituto.
- DTOs en `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/`; modelos internos en `MiApp.Models/Models/GestionCorrespondencia/AgentContext/Comun/`. Confirmar rutas y estructura de tablas antes de crear archivos/modelos. Mantener namespaces inspeccionados y compatibilidad entre capas.
- Repository en `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/`, utilizando DapperCrudEngine + QueryOptions y consultas parametrizadas; no Entity Framework. Servicios e interfaces en `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/Comun/`. Reutilizar interfaces y contratos actuales antes de crear otros.
- DI mediante extension method modular en `DocuArchi.Api/Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs`. En Program.cs solo mantener la llamada de alto nivel `builder.Services.AddRespuestaHistoricalContext(builder.Configuration)` conforme al método existente; no registrar servicios/repositorios individuales allí ni crear hosted service.
- Resolver ámbito y usuario desde identidad validada del servidor. Conservar aislamiento de consultas y revisar autorización vigente, documento eliminado y expiración antes de texto, citas o conteos. Alias del cliente no autoriza acceso.
- No inventar IDs de fragmentos, versiones, extractionRef ni confianza. Sin procedencia comprobable, devolver cobertura parcial/source_not_found; jamás sustituir por última versión.
- Evidencia por consulta guarda referencias/hashes sin copiar texto. Retención positiva configurable obligatoria al habilitar; sin TTL productivo arbitrario. Si el usuario cambia esta política, revisar D-05 antes de implementar.
- Reutilizar decisiones de identidad de SCRUM-450, sin otro extractor/cola ni activación OCR. Entregar fixtures para proveedores futuros; no declararlos implementados.
- MySQL 5.1, SQL directo sin procedimientos ni DELIMITER. Confirmar diccionario y esquema real antes de modelos/migración; probar solo DB aislada. No aplicar DDL a la base documental por implementar el plan.

## PRUEBAS OBLIGATORIAS

Ejecutar build, unit tests y prueba focal de mapeo/contrato/DI según capa. Mantener regresiones históricas y verificar el JSON con serializador real. Ejecutar HTTP en Production mediante WebApplicationFactory y E2E HTTP real del histórico adaptado contra API/servicio/repositorio/DB con fixtures sintéticos autorizados.

Antes de añadir escenarios, ejecutar el inventario local E2E `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-430 --format json`, registrar evidencia de la decisión reutilizar/extender/crear, y reutilizar auth/httpClient/runner de SCRUM-294 y negativos de 364. No ejecutar pruebas live contra datos reales por defecto. Regex, inspección de archivos o mocks no certifican E2E HTTP. Si falta infraestructura, documentar bloqueo y no PASS ni cobertura futura fingida.

Cubrir contrato anterior/nuevo, tenant autorizado/denegado, aliases equivalentes, revocación, versión exacta tras reindexación o source_not_found, fuente eliminada, expiración, truncamiento, estados vacío/parcial y errores sanitizados/correlacionados. Probar DB real aislada para persistencia y migración aditiva/rollback con datos ajenos preservados. Probar flag deshabilitado/habilitado y reversión sin borrar evidencia poblada.

## CRITERIOS DE ACEPTACION

La matriz histórica/común es observable en HTTP sin regresiones de nombres/message/Code/status. Las referencias solo anuncian procedencia comprobada y resuelven exactamente o informan ausencia/truncamiento. Ámbito y autorización actuales se comprueban antes de datos/conteos. Los fallos mantienen causa segura y correlación en Production, con evidencia por ERR-01..08.

Las ocho decisiones/requisitos tienen código, prueba y resultado ejecutado. No declarar terminados solicitud, solicitante, generación ni productor/lector integrado de 442/443. Ningún PASS textual aprueba comportamiento runtime.

## DOCUMENTACION TECNICA

Actualizar `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/Core/SCRUM-430-agentcontext-contrato-transversal/` y conservar enlaces previos. Completar 01-Resumen.md, 02-Modelo-De-Requerimientos.md, 03-Cambios-Tecnicos.md, 04-Funciones.md, 05-Contratos-Api.md, 06-Documento-Tecnico-Frontend.md, 07-Pruebas.md, 08-Observabilidad.md y 09-Riesgos-Y-Compatibilidad.md. Frontend queda explícitamente fuera de alcance.

Los nombres 02-Cambios-Tecnicos.md y 05-Pruebas.md son convenciones históricas de otros tickets: mantenerlas allí, sin duplicarlas ni renombrarlas en esta carpeta. Documentar funciones, parámetros, retorno y errores; añadir evidencia sanitizada en Evidencias/.

Mantener Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md y Diagramas/04-Clases.md en Mermaid, distinguiendo diseño propuesto de código implementado.

## ENTREGABLE FINAL

Entregar archivos y commits reales por repo, compatibilidad antes/después, decisiones de ámbito/versionado/retención, matriz RQ->código->prueba->resultado y limitaciones de proveedores futuros. Revisar architecture-review.json ligado al commit final y coordinar PRs según design.md. Publicar solo con autorización vigente; -MeasurePublish aplica a orchestrate:publish, no a orchestrate:new.
