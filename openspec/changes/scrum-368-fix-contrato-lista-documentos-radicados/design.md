## Context

- Jira issue key: SCRUM-368
- Jira summary: FIX-CONTRATO-LISTA-DOCUMENTOS-RADICADOS
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-368

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Decision: SourceModule supplied by frontend

El frontend enviará `SourceModule` en el body del `POST query`. El service lo recorta y normaliza con `DeleteSourceModuleCatalog.TryNormalize`; solamente el valor normalizado se propaga a la fila. El valor sigue siendo contexto de UI, no autorización: el DELETE existente vuelve a validar sus tres parámetros, permisos, ownership y reglas de negocio. Si falta o es inválido, la consulta conserva sus resultados con `CanDelete=false` y no entrega una acción de borrado operable.

## Problem Statement

PROMPT-03 — Corregir contrato de eliminación en ListaDocumentosRadicados ROL ESPERADO Actúa como arquitecto e implementador backend .NET del ecosistema DocuArchi. Debes ejecutar una corrección compatible, mínima y verificable del contrato de ListaDocumentosRadicados , respetando la separación Controller -> Service -> Repository , las convenciones existentes y el contrato de eliminación documental. No avances con supuestos funcionales sobre el origen del documento. Si después del discovery no existe una fuente confiable para resolver SourceModule , conserva la consulta de documentos, pero deja la eliminación no disponible para esas filas y documenta la decisión. CONTEXTO El endpoint existente: POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query devuelve para cada documento Meta.DocumentId , pero no entrega el contrato que necesita el frontend para ejecutar la eliminación real. El endpoint existente de eliminación exige: DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}?nombreGabinete={nombreGabinete}&sourceModule={sourceModule} La fila ya contiene un ID proveniente de la tabla de gabinete. En esta consulta, el mismo ID se usa para relacionar ra_anexos_respuesta.id_imagen_gabinete ; por ello se debe exponer explícitamente como IdAlmacen sin retirar DocumentId . El método POST .../ListaDocumentosRadicados/action hoy puede responder Operation=deleted para eliminar_item sin ejecutar el caso de uso de eliminación. Ese resultado es incorrecto y no puede mantenerse. OBJETIVO Actualizar el contrato de respuesta de POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query para que cada fila habilitada para eliminación entregue, de forma consistente y segura: {
  "meta": {
    "documentId": 10071,
    "idAlmacen": 10071,
    "nombreGabinete": "CORRESPO",
    "sourceModule": "DOCUARCHI",
    "canDelete": true
  }
} El frontend debe poder construir el DELETE real con IdAlmacen , NombreGabinete y SourceModule . La eliminación siempre debe atravesar el endpoint y las validaciones existentes de DeleteDocumentoController ; la metadata de la fila no sustituye autorización, ownership ni reglas de negocio. ALCANCE FUNCIONAL Mantener sin cambio la ruta HTTP existente de query y su envelope AppResponses<T> . Conservar Meta.DocumentId para ver_documento y consumidores legacy. Publicar Meta.IdAlmacen con el mismo valor de ID / DocumentId de la fila. Publicar Meta.NombreGabinete normalizado desde el gabinete validado de la consulta. Resolver Meta.SourceModule únicamente desde contexto explícito y validado. No se permite deducirlo de ID , DBT , NombreGabinete , nombre de tabla, tipo documental ni de una constante global. Si no se puede resolver un SourceModule válido, la query sigue funcionando, pero retorna CanDelete=false , no entrega una acción de eliminación operable para la fila y explica el estado mediante metadata/contrato documentado. No debe inventar un valor. Cuando CanDelete=true , el SourceModule debe estar normalizado con DeleteSourceModuleCatalog.TryNormalize y ser uno permitido por el DELETE. Reconfigurar eliminar_item como integración de cliente hacia el DELETE real, con mapeo explícito de los tres campos. Si el adaptador Dynamic UI actual no soporta componer ruta y query parameters DELETE, exponer una configuración de evento cliente documentada y dejar la llamada HTTP en frontend; no crear una ruta paralela. Si POST .../action continúa recibiendo ActionId=eliminar_item , no puede responder Operation=deleted a menos que invoque el caso de uso real de eliminación. Para esta corrección, devolver una validación controlada que indique usar el DELETE real, o eliminar esa acción del dispatch si la compatibilidad permite hacerlo. No devolver éxito ficticio. RUTAS Y COMPONENTES A REVISAR No crear un controller, endpoint, modelo persistente ni tabla nuevos. Modificar los componentes existentes después de confirmar las rutas reales: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/GestorDocumental/Documentos/ListaDocumentosRadicadoController.cs
DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteDocumentoController.cs

MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosDtos.cs

MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Services/Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadoService.cs
MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/DeleteSourceModuleCatalog.cs

MiApp.Repository/Repositorio/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/IListaDocumentosRadicadosRepository.cs

DocuArchiCore/tests/TramiteDiasVencimiento.Tests/ No se requiere modificación del repository si ID ya se obtiene como identificador de almacenamiento. Si se modifica la consulta, conservar DapperCrudEngine + QueryOptions , SQL parametrizado y los allowlists existentes; no introducir Entity Framework ni SQL concatenado. DISEÑO DEL CONTRATO SourceModule Define y documenta una fuente única y verificable de SourceModule para la pantalla que consume este endpoint. Puede ser un contexto explícito de la solicitud, siempre que el service lo normalice y valide antes de exponerlo. El valor recibido del cliente no concede permisos: el DELETE debe seguir validando todas sus reglas en cada solicitud. No usar RADICACION como sustituto, porque no es un valor válido del catálogo de eliminación. No usar DOCUARCHI , PRODUCCION o WORKFLOW como default implícito. Si el contexto confiable no está disponible o el valor es inválido: Meta.CanDelete = false
Meta.SourceModule = null o ausente, según el contrato documentado Metadata de fila Conservar los nombres legacy y agregar los canónicos sin romper consumidores: Values.ID = row.ID
Values.NOMBRE_GABINETE = gabinete normalizado
Meta.DocumentId = row.ID
Meta.IdAlmacen = row.ID
Meta.NombreGabinete = gabinete normalizado
Meta.SourceModule = sourceModule normalizado cuando exista
Meta.CanDelete = sourceModule válido y acción disponible La acción ver_documento mantiene el mapeo existente de IdDocumento y NombreGabinete . La acción eliminar_item debe declarar cómo obtiene IdAlmacen , NombreGabinete y SourceModule ; nunca debe reutilizar ambiguamente DocumentId como único dato de eliminación. RESTRICCIONES CRITICAS No cambiar la semántica de DocumentId ni remover campos legacy. No inferir ni hardcodear SourceModule desde datos de la fila. No permitir que CanDelete=true exista sin los tres valores válidos: IdAlmacen > 0 , NombreGabinete no vacío y SourceModule normalizado. No ejecutar borrado desde la query ni desde un response de metadata. No devolver Operation=deleted sin que se ejecute el use case real de eliminación y este responda éxito. No crear una API nueva ni cambiar la ruta del DELETE existente. No SQL en controller, no acceso directo a repositorios y delegar a service/use case. Mantener [ApiController] , [Authorize] y AppResponses<T> en los controllers afectados. No ex.Message crudo al frontend. Aplicar Sanitizacion de SQL, rutas, secretos, stack traces y excepciones técnicas; entregar Code funcional, UserMessage seguro y requestId trazable en errores/metadata. Para la API crítica de eliminar documento, reutilizar o extender el patrón ErrorCatalog , ErrorDescriptor y ErrorResponseFactory ; no crear errores ad-hoc sin tests. No loguear tokens, passwords, connection strings, contenido documental ni SQL sensible. No introducir dependencias, migraciones, tablas ni registros globales nuevos para resolver este contrato. CONTROLLER Y ERRORES El controller de query conserva su responsabilidad de frontera HTTP. Mantener los claims existentes y delegar a service/use case. El cambio no autoriza acceso directo a repository, construcción de queries o reglas de eliminación en controller. Actualizar el contrato Swagger/OpenAPI del endpoint existente —sin anunciar una API nueva— con la forma de metadata, request/response, códigos HTTP, AppResponses<T> y ejemplos sanitizados. Documentar que la fila habilita la llamada posterior al DELETE, pero no garantiza que el DELETE sea autorizado. Si se toca el flujo de error de query o action, toda respuesta de error debe ser sanitizada y cumplir: AppResponses<T>
errors[].Code
errors[].UserMessage
meta.requestId o requestId equivalente
metaStatus Conservar la clasificación HTTP y funcional actual cuando no sea necesario cambiarla. Las validaciones de SourceModule que solo afectan la disponibilidad de eliminar no deben convertir por defecto una consulta válida en error global. OBSERVABILIDAD Agregar o ajustar logs estructurados, sin datos sensibles, para el inicio, resolución de source y final de query/action. Incluir, cuando aplique: requestId
usuarioId
durationMs
errorCode
metaStatus
idAlmacen
nombreGabinete
sourceModule
canDelete No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. Registrar SourceModule únicamente normalizado y sin payloads completos del cliente. PRUEBAS OBLIGATORIAS Ejecutar build de cada proyecto impactado y registrar el comando/resultados. Agregar o actualizar pruebas unit de service para: Fila válida: Meta.DocumentId , Meta.IdAlmacen y sus valores idénticos. Meta.NombreGabinete normalizado. SourceModule válido normalizado y CanDelete=true . SourceModule ausente o inválido: query exitosa, CanDelete=false y sin acción de eliminación operable. Compatibilidad de ver_documento con DocumentId e IdDocumento . eliminar_item no retorna deleted ficticio. Agregar pruebas focal del contrato Dynamic UI para ambos ViewMode ( flatDocuments y hierarchical ) y para IncludeConfig=true/false . Agregar pruebas contract del controller que confirmen el envelope success/message/data/meta/errors , metadata nueva, validaciones sanitizadas y preservación de campos legacy. Si el repository cambia, agregar pruebas unit e integración con Dapper + MySQL/Testcontainers para verificar ID , filtros, paginación y relación ra_anexos_respuesta ; si Docker no está disponible, dejar la integración como skipped con mensaje explícito. Ejecutar las pruebas build, unit y focal afectadas. Incluir una justificación formal si no aplica una prueba E2E en Tools/e2e-agent/ . DOCUMENTACION TECNICA Antes de escribir documentación nueva, ubicar documentación existente y actualizar documentación existente de ListaDocumentosRadicados y de EliminarDocumento . Si no se encuentra la ruta necesaria, solicitar ruta al usuario antes de inventar documentación paralela. Usar como patrón obligatorio: Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/ Para este cambio, crear o actualizar la carpeta específica acordada bajo: Docs/GestorDocumental/Documentos/ListaDocumentosRadicados/Core/SCRUM-[ID]-contrato-delete-lista-documentos-radicados/ La documentación debe incluir como mínimo: 01-Resumen.md
02-Cambios-Tecnicos.md
03-Modelo-De-Requerimientos.md
04-Funciones.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
07-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md 04-Funciones.md debe describir funciones, parámetros, retorno y errores. 05-Contratos-Api.md y 06-Documento-Tecnico-Frontend.md deben documentar el mapeo de la fila, el DELETE posterior, valores permitidos de SourceModule , ejemplos de éxito/error y compatibilidad legacy. Los diagramas deben ser Mermaid o representación renderizable. CRITERIOS DE ACEPTACION El query existente conserva su ruta, claims, [ApiController] , [Authorize] y envelope AppResponses<T> . Cada fila tiene Meta.DocumentId y Meta.IdAlmacen ; ambos son iguales al ID consultado. Cada fila contiene Meta.NombreGabinete normalizado. Solo una fila con IdAlmacen , NombreGabinete y SourceModule válidos y normalizados puede informar CanDelete=true . Ausencia o invalidez de SourceModule no inventa defaults ni elimina documentos; deja CanDelete=false y preserva la respuesta de consulta. La configuración de eliminar_item transporta explícitamente los tres campos al DELETE real, o queda deshabilitada si no puede resolverlos. POST .../action no reporta deleted sin borrado real. ver_documento sigue funcionando con el contrato actual. No se exponen detalles técnicos, ex.Message crudo ni secretos al frontend o logs. Swagger/OpenAPI, pruebas y documentación reflejan el contrato final. ENTREGABLE FINAL Entregar: Código y pruebas actualizados en los repos realmente impactados. Resumen de la fuente confiable adoptada para SourceModule o evidencia de que la eliminación queda deshabilitada cuando no exista. Evidencia de build, pruebas unit, pruebas focales y contract; integración solo si cambia repository. Swagger/OpenAPI y documentación técnica actualizados. Matriz de compatibilidad que confirme preservación de DocumentId , NombreGabinete , ver_documento y comportamiento seguro de eliminar_item . Riesgos residuales y decisiones pendientes, especialmente si el módulo de origen debe definirse por una pantalla todavía no integrada.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-368-fix-contrato-lista-documentos-radicados.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/490

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO aditivo compila contra main |
| 2 | MiApp.Services | implementation | repo_build | MiApp.DTOs | normalización y contrato compilan contra el DTO publicado |
| 3 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services | controller compila contra el contrato y service publicados |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Services, DocuArchi.Api | reconstrucción completa y pruebas focales sin éxito ficticio en eliminar_item |
