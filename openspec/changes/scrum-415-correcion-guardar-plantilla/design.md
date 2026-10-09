## Context

- Jira issue key: SCRUM-415
- Jira summary: CORRECION-GUARDAR-PLANTILLA
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-415

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT BACKEND — Corrección de pareja plantilla/versión en document/resolve Estado: prompt de implementación. Este documento define trabajo por realizar; no constituye evidencia de que el código, las pruebas o el despliegue estén terminados. Rol esperado Actúa como arquitecto y desarrollador backend .NET senior. Implementa y verifica una corrección mínima, compatible y trazable para garantizar la coherencia entre templateDefinitionId y templateVersion en el ciclo resolve -> full-save del editor. No entregues solamente análisis o pseudocódigo. Antes de modificar archivos, inspecciona el código vigente, confirma las firmas reales y preserva cualquier cambio ajeno existente en el working tree. Incidente Al guardar un documento, el frontend muestra: La plantilla y su versión deben enviarse juntas o ambas nulas. El bloqueo ocurre porque: GET /api/gestor-documental/editor/document/resolve puede entregar una pareja contractual incompleta, por ejemplo: {
  "templateDefinitionId": 12,
  "templateVersion": null
} o el caso inverso. El frontend conserva correctamente su validación y no debe enviar esa pareja inválida a: POST /api/gestor-documental/editor/document/full-save Evidencia verificada en el código base Revisar como mínimo: DocuArchi.Api/Controllers/GestorDocumental/Editor/
  ResolveEditorDocumentController.cs
  FullSaveEditorDocumentController.cs

MiApp.DTOs/DTOs/GestorDocumental/Editor/
  EditorResolveDocumentResponseDto.cs
  EditorInitialContentResponseDto.cs
  EditorDocumentDetailByContextResponseDto.cs
  FullSaveEditorDocumentRequestDto.cs

MiApp.Services/Service/GestorDocumental/Editor/
  ServiceResolveEditorDocument.cs
  ServiceInitialContentEditor.cs
  ServiceFullSaveEditorDocument.cs

MiApp.Repository/Repositorio/GestorDocumental/Editor/
  SolicitaEditorDocumentByContextRepository.cs
  GuardaEditorDocumentRepository.cs
  TemplateDefinitionsRepository.cs

DocuArchiCore/tests/TramiteDiasVencimiento.Tests/ Hechos que deben reconfirmarse contra la revisión que se vaya a modificar: La consulta de documento por contexto ya obtiene template_id AS TemplateId y template_version AS TemplateVersion desde ra_editor_documents . EditorResolveDocumentResponseDto expone TemplateDefinitionId , pero no expone TemplateVersion . TemplateDefinitionId es no anulable y la ausencia puede terminar representada como 0 . En modo existing , ServiceResolveEditorDocument recibe ambos valores persistidos, pero descarta TemplateVersion al proyectar la respuesta. En modo initial , EditorInitialContentResponseDto conoce la versión seleccionada, pero no transporta conjuntamente el identificador de la definición elegida. FullSaveEditorDocumentRequestDto ya recibe TemplateId y TemplateVersion como anulables. ServiceFullSaveEditorDocument no valida de forma explícita que ambos campos estén presentes juntos o ausentes juntos antes de abrir la conexión/transacción. Si algún hecho cambió, documenta la diferencia y adapta la solución al símbolo real. No crees una segunda ruta, DTO o servicio para evadir el flujo existente. Causa raíz La persistencia dispone de la pareja plantilla/versión, pero la capa de resolución no conserva esa identidad completa al construir el contrato público: ra_editor_documents
  TemplateId + TemplateVersion
              |
              v
servicio de consulta por contexto
  TemplateId + TemplateVersion
              |
              v
ServiceResolveEditorDocument
  proyecta sólo TemplateDefinitionId
              |
              v
frontend recibe una pareja parcial y bloquea full-save En contenido inicial existe un riesgo adicional: resolver posteriormente la definición por TemplateCode y tomar la versión desde otra operación puede mezclar fuentes. La definición y la versión deben proceder de la misma selección de plantilla. Objetivo contractual document/resolve debe respetar siempre esta invariante: has(templateDefinitionId) == has(templateVersion) Estados exitosos permitidos: Documento con plantilla {
  "templateDefinitionId": 12,
  "templateVersion": 1
} Documento legítimamente sin plantilla {
  "templateDefinitionId": null,
  "templateVersion": null
} Estados prohibidos: { "templateDefinitionId": 12, "templateVersion": null }
{ "templateDefinitionId": null, "templateVersion": 1 }
{ "templateDefinitionId": 0, "templateVersion": 1 }
{ "templateDefinitionId": 12, "templateVersion": 0 } No convertir fallas de resolución en 0 , no asumir la versión 1 y no fabricar IDs. RESTRICCIONES CRITICAS Mantener las rutas físicas canónicas por capa: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/ Conservar [ApiController] , [Authorize] y el contrato AppResponses<T> . El Controller no puede contener SQL ni acceder directamente a repositories; debe delegar al service/use case. Regla explícita de frontera: no SQL, no repository directo, delegar a service/use case. El Service contiene la invariante de negocio y no debe introducir SQL. No crear DTOs, controllers, services o repositories paralelos si ya existe una pieza con esa responsabilidad. No modificar rutas públicas, autenticación, permisos, auditoría, imágenes ni reglas ajenas a la pareja plantilla/versión. No revertir cambios ajenos ni formatear masivamente archivos no relacionados. No usar valores mágicos, inferencias del frontend ni defaults para reparar silenciosamente metadata incompleta. No ejecutar escrituras correctivas sobre datos reales sin autorización explícita. Todo SQL nuevo debe ser parametrizado; nunca concatenar entradas externas. Si excepcionalmente se requiere modificar o crear persistencia CRUD convencional, usar DapperCrudEngine + QueryOptions . Si el caso transaccional/especializado no es soportado, conservar el patrón especializado vigente y documentar formalmente la excepción, su riesgo y sus pruebas. Para esta corrección no se espera crear un repository nuevo. Fronteras de arquitectura y controller La ruta del controller sigue siendo DocuArchi.Api/Controllers/GestorDocumental/Editor/ . Mantener los endpoints canónicos existentes; no crear alias ni versiones paralelas. El controller sólo valida la frontera HTTP, claims ya requeridos y traducción de resultado a estado HTTP. La decisión ambos presentes o ambos ausentes pertenece al service y debe ser reutilizable por cualquier consumidor. No acceder a base de datos desde el controller. No cambiar DI salvo que una dependencia nueva sea indispensable. Si aplica, usar la extensión modular existente y no registrar implementaciones concretas nuevas directamente en Program.cs . Si DI cambia, la ubicación obligatoria es DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs y Program.cs sólo puede contener una llamada de alto nivel como builder.Services.Add<Modulo>(builder.Configuration) . Alcance requerido 1. Contrato de respuesta de resolve Actualizar el DTO equivalente a EditorResolveDocumentResponseDto para representar explícitamente: public long? TemplateDefinitionId { get; set; }
public int? TemplateVersion { get; set; }
public string? TemplateCode { get; set; } Conservar las demás propiedades y el casing JSON vigente. Verificar mediante una prueba de serialización que la respuesta pública contiene: templateDefinitionId
templateVersion
templateCode 2. Resolución de documento existente Cuando mode=existing : tomar templateDefinitionId de documento.TemplateId ; tomar templateVersion de documento.TemplateVersion ; ambos deben provenir del mismo documento consultado; si ambos son null , devolver ambos null y no consultar una definición con ID 0 ; si ambos son positivos, validar que la definición exista y resolver templateCode ; si sólo existe uno, alguno es no positivo o la definición referenciada no existe, no devolver success=true . La inconsistencia persistida debe producir un error funcional controlado. Usar el catálogo vigente; si no existe un código equivalente, introducir uno único y estable, por ejemplo: GD_EDITOR_TEMPLATE_METADATA_INCONSISTENT Recomendación HTTP: 409 Conflict , porque el request de lectura es válido pero el estado persistido viola la invariante del recurso. 3. Resolución de contenido inicial Cuando mode=initial : transportar desde el inicializador el ID exacto de la definición seleccionada; transportar la versión exacta usada para hidratar el HTML; no volver a inferir la definición únicamente por TemplateCode si el inicializador ya realizó la selección; validar que ID y versión pertenecen a la misma selección; si la selección de plantilla ocurrió pero no puede producir una pareja positiva completa, devolver un error funcional controlado; sólo devolver ambos null si el caso de negocio soporta explícitamente contenido inicial sin plantilla. La fuente de verdad debe ser la selección efectuada dentro de ServiceInitialContentEditor , no dos búsquedas independientes realizadas en momentos diferentes. 4. Defensa en full-save Antes de abrir conexión o transacción, validar: TemplateId presente     <=> TemplateVersion presente
TemplateId presente     => TemplateId > 0
TemplateVersion presente => TemplateVersion > 0 Una pareja parcial o no positiva enviada por el cliente debe responder 400 Bad Request mediante el contrato AppResponses<T> vigente y no debe ejecutar escrituras. La validación del backend es obligatoria aunque el frontend ya valide, porque pueden existir otros consumidores. 5. Datos existentes Realizar primero una auditoría de sólo lectura sobre el esquema real para identificar documentos con pareja parcial o valores no positivos. No ejecutar correcciones masivas ni migraciones destructivas sin autorización explícita. Consulta orientativa; adaptar nombres y sintaxis al esquema confirmado: SELECT
  document_id,
  template_id,
  template_version
FROM ra_editor_documents
WHERE
  (template_id IS NULL AND template_version IS NOT NULL)
  OR (template_id IS NOT NULL AND template_version IS NULL)
  OR (template_id IS NOT NULL AND template_id <= 0)
  OR (template_version IS NOT NULL AND template_version <= 0); Reportar cantidad y clasificación de anomalías sin exponer contenido documental ni datos sensibles. Si existen filas inconsistentes, proponer su reparación como tarea explícita; no ocultarlas asignando defaults. Semántica de errores Mantener AppResponses<T> y el patrón real de errores del módulo. Caso HTTP recomendado Semántica Request full-save con pareja parcial/no positiva 400 Entrada inválida Documento persistido con pareja parcial/no positiva 409 Estado del recurso inconsistente Definición persistida inexistente/inactiva 409 Referencia de plantilla inconsistente Contexto o documento inexistente Convención vigente No cambiar por este ticket Falla inesperada 500 Mensaje público sanitizado No exponer Exception.Message , SQL, conexión, alias, rutas físicas, HTML, tokens ni JWT al cliente. Registrar el detalle técnico usando el logger y requestId conforme al patrón vigente. Esta API se considera crítica para persistencia documental. Reutilizar o extender el patrón enterprise vigente compuesto por: ErrorCatalog
ErrorDescriptor
ErrorResponseFactory
Sanitizacion
Tests Cada error público debe mantener AppResponses<T> e incluir, según las capacidades reales del contrato, Code funcional, UserMessage seguro y requestId en metadata. No ex.Message crudo hacia frontend; usar mensaje sanitizado y UserMessage. La sanitización debe impedir exposición de SQL, rutas, secretos, stack trace y detalles de conexión. Observabilidad Registrar eventos estructurados sólo cuando aporten diagnóstico, usando como mínimo: requestId
usuarioId
fase/stage
durationMs
errorCode
metaStatus No registrar passwords, connection strings, SQL sensible, JWT, headers de autorización, HTML del documento, imágenes ni contenido completo de tokens. Para una inconsistencia de plantilla, registrar IDs técnicos únicamente si la política vigente permite esos identificadores y sin adjuntar el documento. Compatibilidad No cambiar las rutas públicas. No modificar el frontend. No agregar un endpoint alternativo. La incorporación de templateVersion a la respuesta es aditiva para consumidores JSON. El cambio de TemplateDefinitionId de long a long? debe revisarse contra consumidores .NET tipados y OpenAPI generado. Mantener templateId como nombre del request de full-save ; no renombrarlo silenciosamente a templateDefinitionId . No modificar auditoría, permisos, claims, imágenes, política de cambio de plantilla ni reglas de contexto dentro de este ticket. No introducir migraciones de base de datos salvo evidencia de que el esquema no puede representar el contrato requerido y exista aprobación explícita. Fuera de alcance Cambiar createdBy o updatedBy . Rediseñar autenticación o autorización. Corregir permisos del editor. Cambiar carga, lectura o sincronización de imágenes. Crear nuevas tablas o endpoints. Rediseñar todo el ciclo documental. Permitir o prohibir el cambio de plantilla durante una actualización. Corregir hallazgos no relacionados detectados durante la inspección. Los hallazgos fuera de alcance deben reportarse por separado y no incorporarse silenciosamente. Pruebas obligatorias Agregar o actualizar pruebas focales sin borrar cobertura existente. Ejecutar build , pruebas unit /focales y pruebas de contrato. Evaluar pruebas de repository únicamente si se modifica persistencia y pruebas de DI únicamente si cambia composición. ServiceResolveEditorDocument existing con ID y versión positivos devuelve la pareja completa. existing con ambos valores null devuelve ambos null y no consulta una definición con ID 0 . existing con ID sin versión devuelve error controlado. existing con versión sin ID devuelve error controlado. existing con valores no positivos devuelve error controlado. existing con definición inexistente devuelve error controlado. initial devuelve exactamente el ID y la versión seleccionados por el inicializador. initial no vuelve a resolver otra definición sólo por código. initial con metadata parcial devuelve error controlado. ServiceFullSaveEditorDocument ID sin versión se rechaza antes de abrir conexión. Versión sin ID se rechaza antes de abrir conexión. Valores no positivos se rechazan antes de abrir conexión. Ambos null se aceptan cuando el contrato permite documento sin plantilla. Pareja positiva completa conserva el flujo transaccional existente. Controller y contrato La inconsistencia persistida se traduce al HTTP acordado. La pareja inválida del request se traduce a 400 . Serialización JSON contiene templateDefinitionId y templateVersion en camelCase. Las respuestas exitosas nunca contienen una pareja parcial. Regresión funcional Secuencia resolve initial -> full-save create -> resolve existing conserva definición y versión. Documento legítimamente sin plantilla puede guardarse y resolverse con ambos campos null , si el contexto lo permite. No afirmar que una prueba pasó sin ejecutar el comando correspondiente. Reportar comando, total aprobado, fallido y omitido. Si una prueba E2E requiere credenciales o un ambiente no disponible, declararla pendiente; no sustituirla por una afirmación documental. E2E Por tratarse de un contrato consumido por frontend, ejecutar un escenario reproducible desde: Tools/e2e-agent/ Antes de decidir el escenario, ejecutar e2e:inventory o realizar una exploración E2E equivalente y registrar la evidencia de la decisión, incluyendo escenarios existentes reutilizados, brechas detectadas y motivo de crear o no crear uno nuevo. El recorrido mínimo es: resolve initial
-> full-save create
-> resolve existing
-> comprobar que definición y versión son idénticas Si no existe ambiente, JWT o datos autorizados, incluir una justificación formal en 07-Pruebas.md , indicar exactamente qué faltó, conservar el escenario en dry-run cuando sea posible y describir la cobertura alternativa. No declarar la E2E aprobada si no se ejecutaron peticiones reales. DOCUMENTACION TECNICA Este cambio es un FIX sobre componentes existentes. Antes de crear documentación final: Buscar documentación existente por endpoint, DTO, servicio, resolve , full-save , plantilla y versión usando rg . Identificar y actualizar la fuente técnica vigente afectada. Crear la carpeta puntual del ticket sólo después de conocer el identificador oficial. Si no se encuentra la documentación vigente, detener la creación documental y solicitar al usuario la ruta correcta. Regla explícita: ubicar documentación existente, actualizarla y solicitar ruta si no se encuentra. Ruta canónica obligatoria: Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/ Para este caso, reemplazar los placeholders por GestorDocumental/Editor/DocumentLifecycle y el ID oficial. La documentación del ticket debe incluir: 01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
07-Pruebas.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Los diagramas deben contener Mermaid o una representación renderizable. 03-Funciones.md debe documentar cada función pública modificada con nombre, ruta, repo, namespace, clase, firma, responsabilidad, parámetros, retorno, errores, validaciones, dependencias, observabilidad, compatibilidad y pruebas. 05-Contratos-Api.md debe mostrar request/response, autenticación, claims, estados HTTP, códigos funcionales, ejemplos exitosos y de error. 06-Documento-Tecnico-Frontend.md debe explicar que frontend conserva su validación y consume la pareja sin inventar datos. Criterios de aceptación resolve devuelve ambos campos completos o ambos null . ID y versión proceden de la misma plantilla seleccionada o persistida. Una plantilla sin versión nunca produce una respuesta exitosa parcial. No se usan 0 , 1 u otros defaults mágicos para ocultar ausencia o error. full-save rechaza parejas parciales antes de abrir conexión/transacción. El frontend mantiene su validación actual y puede construir el request sin inventar datos. No se modifican rutas ni responsabilidades de otros módulos. Build y pruebas focales finalizan sin errores introducidos por el cambio. Cualquier anomalía de datos existente queda cuantificada y documentada. ENTREGABLE FINAL Al finalizar, entregar: causa raíz confirmada con símbolos y archivos reales; lista de archivos modificados por repositorio; contrato final de resolve y validación final de full-save ; origen exacto de ID y versión en modos initial y existing ; códigos y estados HTTP utilizados; resultado real de build y pruebas; resultado de la auditoría de datos o consulta preparada para ejecución autorizada; riesgos y pendientes reales. No presentar documentación de propuesta como evidencia de implementación y no declarar el ticket terminado si queda pendiente la verificación contra un ambiente autorizado.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-415-correcion-guardar-plantilla.

## PR Composition Strategy

Strategy: pending

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |