## Context

- Jira issue key: SCRUM-393
- Jira summary: IMPLEMENTACION-TIPOLOGIA-OBLIGATORIA
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-393

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt de implementacion - Obligatoriedad de tipologias documentales ROL ESPERADO Actua como arquitecto senior .NET y agente implementador backend de DocuArchi. Trabaja quirurgicamente sobre la capacidad existente, preservando arquitectura, seguridad y compatibilidad. Antes de modificar codigo, lee completamente: EXPLORACION-Obligatoriedad-Tipologias-Documentales.md de esta carpeta. Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-303-tipologias-documentales-carga-archivos/ . Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-304-resolver-contexto-tipologias-externas/ . Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-309-idrutawf-opcional-contexto/ . La implementacion real en DocuArchi.Api , MiApp.DTOs , MiApp.Services , MiApp.Repository y sus pruebas. No inventes nombres ni contratos si el repo ya tiene una convencion. Objetivo Ampliar el endpoint existente: GET /api/gestor-documental/tipologias-documentales
Authorization: Bearer <token> para informar: si cada archivo debe tener alguna tipologia; si cada tipologia es obligatoria para el tramite; si cada tipologia es unica; el contexto y la fuente de configuracion resueltos; el ID canonico consumido por el flujo documental. No crear un endpoint paralelo si la capacidad cabe coherentemente en el GET existente. Alcance Se permite modificar exclusivamente: Controller de Tipologias Documentales por contrato/OpenAPI. DTOs especificos de Tipologias Documentales. Servicio y resolver de contexto de Tipologias Documentales. Repository de Tipologias Documentales. DI modular si se agregan abstracciones. Pruebas focales, contrato, repository y DI. Documentacion tecnica. Ruta fisica canonica obligatoria del controller: DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesController.cs Convencion canonica general que debe respetarse: DocuArchi.Api/Controllers/<Dominio>/<Componente>/ Contrato boundary obligatorio: Controller sin SQL, no SQL en controller; Controller sin acceso directo a repositories, no repository directo; delegar a service/use case. Fuera de alcance obligatorio No modificar: POST /api/gestor-documental/almacenamiento
AlmacenamientoDocumentalController
AlmacenarDocumentoRequest
AlmacenarDocumentoUseCase
StorageValidationPipeline
validadores o repositories transaccionales de almacenamiento No cambiar ni relajar sus validaciones. La comprobacion de completitud al terminar Workflow tambien queda fuera del cambio. Reglas funcionales Politica global: RA_DIG_CONFIG_DIGITALIZACION.OBLIGA_LISTA_CHEQUEO
1 => RequiereTipologia = true
0 o sin configuracion => RequiereTipologia = false Resolverla por tipo de tramite y direccion entrante/saliente. No usar AplicaTrd , AplicaTablaRetencion ni una lista no vacia como sustitutos. Reglas individuales: ra_dig_tipos_docum_lista_chequeo.OBLIGATORIO => Obligatorio
ra_dig_tipos_docum_lista_chequeo.UNICO       => Unico Mantener como ID publico tipo_doc_series.Id_Tipo_Doc_Series . No exponer ID_TIPO_DOCUMENTAL_CHEQUEO . Contrato conceptual Preferir DTOs especificos: public sealed class TipologiasDocumentalesResponseDto
{
    public bool RequiereTipologia { get; init; }
    public string ContextoSolicitado { get; init; } = string.Empty;
    public string ContextoResuelto { get; init; } = string.Empty;
    public string FuenteConfiguracion { get; init; } = string.Empty;
    public IReadOnlyList<TipologiaDocumentalDto> Tipologias { get; init; } = [];
}

public sealed class TipologiaDocumentalDto
{
    public long Id { get; init; }
    public string Descripcion { get; init; } = string.Empty;
    public bool Obligatorio { get; init; }
    public bool Unico { get; init; }
} Ejemplo: {
  "success": true,
  "message": "YES",
  "data": {
    "requiereTipologia": true,
    "contextoSolicitado": "WORKFLOW",
    "contextoResuelto": "WORKFLOW",
    "fuenteConfiguracion": "RA_DIG_CONFIG_DIGITALIZACION",
    "tipologias": [
      { "id": 101, "descripcion": "Documento de identidad", "obligatorio": true, "unico": true }
    ]
  },
  "meta": { "status": "success", "requestId": "...", "total": 1 },
  "errors": []
} No contaminar ResponseDropdownDto o AppMeta compartidos sin demostrar que es seguro. Compatibilidad obligatoria El contrato actual devuelve data como arreglo. Convertirlo en objeto puede romper consumidores. Antes de escribir codigo: localizar consumidores backend, frontend, E2E y documentales; identificar consumidores externos; documentar su expectativa contractual; escoger migracion coordinada, versionamiento o extension aditiva aprobada; probar la estrategia. No cambiar silenciosamente data . Si no se demuestra una estrategia segura, detener el cambio contractual y reportarlo con evidencia. Comportamiento por contexto RADICACION : resolver por idTipoTramite y tipoPlantillaTramite ; devolver politica global y reglas individuales. WORKFLOW : conservar la resolucion existente. Resolver primero el tipo de tramite desde idTareaWf cuando corresponda y despues consultar las reglas. PRODUCCION : conservar serie/subserie; sin tramite inequívoco retornar banderas false y fuente no-aplica-al-contexto . TRD_SERIE , TRD_SUBSERIE , MIGRACION : conservar listado y retornar banderas false ; no inventar relaciones. Repository y deduplicacion Para Radicacion y Workflow, ampliar la proyeccion: tds.Id_Tipo_Doc_Series AS Id,
tds.Descripcion_Documento AS Descripcion,
COALESCE(rdt.OBLIGATORIO, 0) AS Obligatorio,
COALESCE(rdt.UNICO, 0) AS Unico Usar DapperCrudEngine y QueryOptions , con valores parametrizados. Crear una operacion tipada para OBLIGA_LISTA_CHEQUEO si hace falta. Ausencia de configuracion es un resultado valido. Deduplicar por ID canonico aplicando: Obligatorio = true si alguna fila lo marca
Unico = true si alguna fila lo marca Ordenar alfabeticamente despues de agrupar. Arquitectura, errores y observabilidad Mantener Controller -> Service -> Repository . No SQL, no repository directo, delegar a service/use case. Usar AppResponses<T> , [ApiController] , [Authorize] y defaulalias desde claims. La API critica debe usar el patron enterprise existente: TipologiasDocumentalesErrorCatalog como ErrorCatalog, TipologiasDocumentalesErrorDescriptor como ErrorDescriptor y TipologiasDocumentalesErrorResponseFactory como ErrorResponseFactory. Exigir Tests y Sanitizacion del patron de errores. Todo error debe retornar AppResponses<T> con requestId , Code funcional y UserMessage en errores o metadata, ademas de metaStatus consistente. No ex.Message crudo hacia frontend; usar mensaje tecnico sanitizado y UserMessage . Sanitizacion obligatoria de SQL, rutas, secretos, stack trace y ex.Message crudo. No exponer detalles tecnicos aunque el repository falle. Observabilidad obligatoria: requestId , usuarioId , fase o stage , durationMs , errorCode y metaStatus . Adicionalmente registrar contextos solicitado/resuelto, fuente, ID y direccion del tramite, politica y cantidades. No registrar SQL sensible, tokens, passwords, connection strings, contenido documental ni datos personales completos. No exponer SQL, stack traces, rutas fisicas, aliases o secretos. Inyeccion de dependencias Toda registracion nueva debe quedar en el extension method modular canonico: DocuArchi.Api/Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs Program.cs debe permanecer como composition root de alto nivel y limitarse a una llamada equivalente a: builder.Services.AddGestorDocumental(builder.Configuration);
builder.Services.Add<Modulo>(builder.Configuration); No registrar services o repositories concretos directamente en Program.cs . Pruebas obligatorias Exigir build, pruebas unitarias y focales segun impacto, pruebas de contrato, DI, repository y E2E. Los comandos exactos deben ajustarse a las rutas reales del repo y quedar documentados con su resultado. Servicio: Radicacion entrante y saliente con politica activa. Politica inactiva y tramite sin configuracion. Tipologias obligatorias, opcionales y unicas. Duplicados y consolidacion conservadora. Lista vacia con politica activa. Contexto y parametros invalidos. Workflow desde idTareaWf e inconsistencia de ruta. Produccion, TRD y Migracion sin reglas inventadas. Fallos sanitizados. Repository: DapperCrudEngine , QueryOptions y parametrizacion. Seleccion entrante/saliente. Proyeccion de OBLIGATORIO y UNICO . Resolucion de OBLIGA_LISTA_CHEQUEO . ID canonico y ausencia de configuracion. Controller/contrato: [ApiController] , [Authorize] , claim defaulalias y AppResponses<T> . 200 con datos o lista vacia y 400 para entrada invalida. requestId , Swagger/OpenAPI y compatibilidad demostrada. Ejecutar regresion focal de Tipologias Documentales y todos sus contextos. No modificar ni agregar pruebas de almacenamiento en este alcance. Implementar pruebas E2E reales en Tools/e2e-agent/ para el GET, incluyendo autenticacion, Radicacion con politica activa/inactiva, Workflow resuelto, lista vacia, contrato final y error sanitizado. Si un E2E no puede ejecutarse, entregar justificacion formal con comando intentado, bloqueo, evidencia y plan de desbloqueo. No aceptar la omision silenciosa. Antes de crear o modificar pruebas, ejecutar el inventario local E2E y registrar la evidencia de la decision: npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope tipologias-documentales --format json La exploracion E2E debe decidir con evidencia entre runner vivo, escenario declarativo, flow generico o prueba nueva. Documentacion del ticket Antes de crear documentacion nueva, ubicar documentacion existente y actualizar documentacion existente relacionada con el endpoint. Si no se encuentra la fuente documental canonica, detener la creacion y solicitar ruta al usuario; no crear una fuente paralela. Crear en: Docs/GestorDocumental/TipologiasDocumentales/Core/
SCRUM-XXX-obligatoriedad-tipologias-documentales/ Ruta obligatoria de documentacion tecnica conforme al patron enterprise: Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/ Para este cambio, sustituir SCRUM-XXX por el ticket real y crear obligatoriamente: 01-Resumen.md
02-Cambios-Tecnicos.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
05-Pruebas.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Los cuatro diagramas deben usar Mermaid o una representacion renderizable. La documentacion tecnica debe incluir una seccion literal de Funciones, parametros, retorno y errores para cada funcion creada o modificada, indicando tambien dependencias y observabilidad. Incluir resumen, requerimientos, cambios, funciones, contrato API, documento frontend, pruebas, observabilidad, riesgos y diagramas de casos de uso, secuencia, estados y clases. Documentar las reglas diferenciadas, fuentes, comportamiento por contexto, compatibilidad y limites del cambio. RESTRICCIONES CRITICAS No modificar la API ni el pipeline de almacenamiento. No crear un endpoint alterno sin justificacion arquitectonica aprobada. No usar AplicaTrd como obligatoriedad ni inferirla por una lista no vacia. No exponer ID_TIPO_DOCUMENTAL_CHEQUEO . No consumir ASMX legacy desde el backend moderno. No SQL, no repository directo en controller; delegar a service/use case. No concatenar parametros de usuario en SQL. No enviar ex.Message crudo hacia frontend. No registrar SQL sensible, secretos ni contenido documental. No romper el contrato sin estrategia de compatibilidad demostrada. No cambiar nombres ni estructura fisica de tablas. No afirmar que se migro la validacion de terminacion Workflow. No omitir build, unit/focal, contract, DI, repository o E2E segun aplique. No omitir 05-Contratos-Api.md , 06-Documento-Tecnico-Frontend.md ni diagramas renderizables. Criterios de aceptacion El GET informa la politica global. Cada tipologia informa Obligatorio y Unico cuando aplica. Radicacion y Workflow usan configuracion real por tramite. Los demas contextos no inventan reglas. Se conserva el ID canonico. La deduplicacion conserva banderas activas. La compatibilidad esta probada. Las capas mantienen responsabilidades. Errores, Swagger, pruebas y documentacion quedan completos. No hay cambios productivos en Almacenamiento Documental. Entregable final Entregar codigo, DTOs, repository, estrategia de compatibilidad, DI si aplica, Swagger, pruebas, documentacion, diagramas, comandos y resultados de build/test, archivos modificados y riesgos residuales.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-393-implementacion-tipologia-obligatoria.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: dto-service-api-core

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/573

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO V2 camelCase |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs | DapperCrud + QueryOptions |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | reglas y sanitizacion |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Services | V1 preservado y Swagger |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | build, pruebas, E2E, docs y review |
