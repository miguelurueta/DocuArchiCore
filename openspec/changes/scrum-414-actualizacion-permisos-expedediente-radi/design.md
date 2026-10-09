## Context

- Jira issue key: SCRUM-414
- Jira summary: ACTUALIZACION-PERMISOS-EXPEDEDIENTE-RADICACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-414

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT-12-BE-CAPABILITIES-PERMISOS-REALES Ruta absoluta de este prompt: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Expediente\PROMPT-12-BE-CAPABILITIES-PERMISOS-REALES.md Objetivo Corregir el endpoint: GET /api/gestion-expedientes/capabilities para que informe las capacidades efectivas del usuario autenticado y deje de devolver valores fijos que contradicen los permisos aplicados por los endpoints de creación y edición de expedientes. El resultado debe permitir que el frontend habilite o deshabilite acciones sin duplicar reglas de autorización y sin consultar directamente tablas de permisos. Rol Esperado Actúa como arquitecto backend senior .NET del ecosistema DocuArchiCore, especialista en autorización basada en claims, contratos REST, compatibilidad con datos legacy, seguridad, pruebas y documentación técnica verificable. Contexto Este trabajo es un FIX sobre una API crítica existente consumida por frontend. No crea una ruta nueva: corrige la semántica de autorización publicada por el endpoint y debe conservar compatibilidad estructural con el wrapper y los nombres JSON actuales. Antes de implementar, ubicar y actualizar la documentación existente de Gestión de Expedientes. Si no se encuentra la documentación técnica vigente o no puede determinarse cuál es la fuente canónica, detener el trabajo y solicitar al usuario la ruta correcta. No duplicar documentación arquitectónica para evitar actualizar la existente. Regla explícita para este FIX: ubicar documentación existente, actualizar documentación existente y solicitar ruta al usuario si no se encuentra. Estructura Afectada Y Rutas Canónicas Mantener la organización por bounded context: DocuArchi.Api/Controllers/GestorDocumental/Expedientes/
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/GestorDocumental/Expedientes/
MiApp.Services/Service/GestorDocumental/Expedientes/
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/
MiApp.Repository/Repositorio/GestorDocumental/Expedientes/
DocuArchi.Api/Infrastructure/DependencyInjection/GestionExpedientesServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs El controller canónico permanece en: DocuArchi.Api/Controllers/GestorDocumental/Expedientes/CapacidadesExpedientesController.cs Debe conservar [ApiController] , [Authorize] , una ruta HTTP coherente y ActionResult<AppResponses<ExpedienteCapabilitiesDto>> o su equivalente asíncrono. El controller no puede contener SQL, acceder directamente a repositories ni implementar reglas de permisos; debe delegar a service/use case. Todo registro nuevo o modificado debe quedar en el extension method modular AddGestionExpedientes . Program.cs debe limitarse a la llamada de alto nivel: builder.Services.AddGestionExpedientes(builder.Configuration);
builder.Services.Add<Modulo>(builder.Configuration) No agregar registros AddScoped , AddTransient o AddSingleton específicos de este FIX directamente en Program.cs . Problema Confirmado La implementación actual de ExpedienteService.Capabilities construye la respuesta con valores constantes: PuedeConsultar = true;
PuedeRelacionar = true;
PuedeCrear = false;
PuedeEditar = false;
PuedeVerInstrumentosGlobales = false; Además, no asigna explícitamente ScopeInstrumentos , por lo que el consumidor recibe el valor predeterminado del DTO ( ORGANIGRAMA ) aunque ese valor no haya sido resuelto mediante la política de alcance real. Este comportamiento produce una contradicción observable: JWT con gd.exp.registrar → POST puede estar autorizado → capabilities informa puedeCrear=false
JWT con gd.exp.editar    → PUT puede estar autorizado  → capabilities informa puedeEditar=false
JWT con gd.manager.gestion → alcance global efectivo   → capabilities informa alcance no global Evidencia AS-BUILT Obligatoria Antes de modificar código, revisar nuevamente estos símbolos y documentar cualquier diferencia encontrada: DocuArchi.Api/Controllers/GestorDocumental/Expedientes/CapacidadesExpedientesController.cs
DocuArchi.Api/Infrastructure/DependencyInjection/GestionExpedientesServiceCollectionExtensions.cs
MiApp.DTOs/DTOs/GestorDocumental/Expedientes/ExpedienteDtos.cs
MiApp.Services/Service/GestorDocumental/Expedientes/ExpedienteService.cs
MiApp.Services/Service/GestorDocumental/Expedientes/CrearExpedienteUseCase.cs
MiApp.Services/Service/GestorDocumental/Expedientes/EditarExpedienteUseCase.cs
MiApp.Services/Service/GestorDocumental/Expedientes/ExpedienteCreateModelService.cs
MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoScopePolicy.cs
MiApp.Services/Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs
MiApp.Services/Service/Seguridad/Autorizacion/Permisos/DocuArchiPermissionsGD.cs
MiApp.Services/Service/Seguridad/Autorizacion/Constructoras/GestionDocumentalClaimsBuilder.cs
MiApp.Repository/Repositorio/GestorDocumental/usuario/RemitDestInternoPerfilProduccionR.cs
MiApp.Models/Models/GestorDocumental/usuario/RemitDestInternoPerfilProduccion.cs Fuente De Verdad De Permisos La autorización de la solicitud debe resolverse exclusivamente desde los claims del usuario autenticado mediante ICurrentUserService.HasPermission . El endpoint capabilities no debe consultar directamente tablas de perfiles, aceptar permisos desde query/body ni volver a construir el JWT. La procedencia vigente de los claims debe conservarse: Capacidad Columna legacy Claim canónico Crear expediente REGISTRA_EXPEDIENTES gd.exp.registrar Editar expediente EDITA_EXPEDIENTES gd.exp.editar Administrar gestión y ver instrumentos globales MANAGER_GESTION gd.manager.gestion Tabla legacy: remit_dest_interno_perfil_produccion La tabla se consulta al construir los claims usando: remit_dest_interno_idremit_dest_interno = idUsuarioGestion
ORDER BY id_perfil_produccion DESC
LIMIT 1 No agregar tablas, columnas ni migraciones para esta corrección. Después de cambiar permisos persistidos, el usuario debe obtener un JWT nuevo para que cambien sus claims. Mapeo Funcional Obligatorio La respuesta debe usar exactamente las mismas reglas que protegen las operaciones reales. PuedeCrear currentUser.HasPermission(DocuArchiPermissionsGD.GA_REGISTRA_EXPEDIENTES) Debe coincidir con la autorización funcional de: POST /api/gestion-expedientes
GET  /api/gestion-expedientes/create-model PuedeEditar currentUser.HasPermission(DocuArchiPermissionsGD.GA_EDITA_EXPEDIENTES)
|| currentUser.HasPermission(DocuArchiPermissionsGD.GA_MANAGER_GESTION) Debe coincidir con IExpedientePermissionPolicy.CanEdit() y con: PUT /api/gestion-expedientes/{idExpediente} puedeEditar representa permiso general. La edición de un expediente concreto todavía puede ser bloqueada por estado, propietario, autorregistro, concurrencia u otras reglas que deben seguir informándose mediante edit-model o la operación correspondiente. PuedeVerInstrumentosGlobales currentUser.HasPermission(DocuArchiPermissionsGD.GA_MANAGER_GESTION) Debe coincidir con IInstrumentoArchivisticoScopePolicy y con los catálogos de instrumentos. ScopeInstrumentos No conservar el valor predeterminado del DTO sin resolverlo. Reutilizar IInstrumentoArchivisticoScopePolicy.ResolveAsync(alias) y devolver su ScopeEfectivo . La implementación debe resolver defaulalias mediante ICurrentUserService ; nunca debe recibir el alias desde el navegador. Valores actuales esperables según la política real: GLOBAL
AREAS_AUTORIZADAS No inventar ORGANIGRAMA como alcance efectivo si la política no lo retorna. Si la resolución de alcance falla, aplicar el catálogo de error seguro ya utilizado por Instrumentos Archivísticos o definir uno equivalente dentro del dominio Expedientes. No devolver un alcance ficticio. PuedeConsultar Y PuedeRelacionar Verificar primero las políticas realmente aplicadas por: POST /api/gestion-expedientes/search
GET  /api/gestion-expedientes/{idExpediente}
POST /api/gestion-expedientes/{idExpediente}/validar-seleccion Si estas operaciones continúan disponibles para cualquier usuario autenticado, ambos valores pueden permanecer true , pero la decisión debe quedar documentada como consecuencia de [Authorize] , no como una asociación inventada con una columna legacy. Si se decide exigir permisos funcionales, la misma política debe aplicarse simultáneamente en las operaciones protegidas y en capabilities . Está prohibido cambiar solamente el booleano y dejar que la operación real autorice algo distinto. No asumir que CONSULTA_EXPEDIENTE , GESTION_EXPEDIENTE o GA_ASIGNA_EXPEDIENTE_DOCUMENTOS son equivalentes sin demostrarlo contra el comportamiento vigente y la regla legacy. Diseño Técnico Requerido Inyectar ICurrentUserService en el componente responsable de construir ExpedienteCapabilitiesDto . Reutilizar IInstrumentoArchivisticoScopePolicy para el alcance efectivo. Convertir IExpedienteService.Capabilities a una operación asíncrona si la política de alcance requiere acceso asíncrono. Propagar CancellationToken desde el controller hasta cualquier operación asíncrona introducida. Mantener el controller delgado, sin construir permisos ni consultar repositories. Conservar AppResponses<ExpedienteCapabilitiesDto> y meta.requestId . No duplicar cadenas de claims; usar DocuArchiPermissionsGD . No leer permisos desde sesión mutable cuando ya existen claims canónicos en el principal autenticado. Firma orientativa, que debe ajustarse a las convenciones reales del código: Task<AppResponses<ExpedienteCapabilitiesDto>> CapabilitiesAsync(
    string requestId,
    CancellationToken cancellationToken = default); Contrato Esperado Ejemplo para un usuario con permiso de crear y editar, sin rol manager y con áreas autorizadas: {
  "success": true,
  "message": "OK",
  "data": {
    "puedeConsultar": true,
    "puedeRelacionar": true,
    "puedeCrear": true,
    "puedeEditar": true,
    "puedeVerInstrumentosGlobales": false,
    "scopeInstrumentos": "AREAS_AUTORIZADAS"
  },
  "meta": {
    "status": "success",
    "requestId": "..."
  },
  "errors": []
} Ejemplo para manager: {
  "success": true,
  "message": "OK",
  "data": {
    "puedeConsultar": true,
    "puedeRelacionar": true,
    "puedeCrear": false,
    "puedeEditar": true,
    "puedeVerInstrumentosGlobales": true,
    "scopeInstrumentos": "GLOBAL"
  },
  "meta": {
    "status": "success",
    "requestId": "..."
  },
  "errors": []
} No otorgar implícitamente puedeCrear=true al manager salvo que el contrato real de POST /api/gestion-expedientes también autorice al manager. La capability debe reflejar exactamente la regla efectiva, no una expectativa de interfaz. Seguridad Obligatoria Mantener [Authorize] . Resolver identidad, alias y permisos únicamente desde el principal autenticado. No aceptar usuarioId , defaulalias , permisos, roles ni scope desde query, headers personalizados o body. No consultar la tabla de perfiles en cada llamada a capabilities . No confiar en booleanos enviados por el frontend para proteger POST, PUT u otras operaciones. Mantener las validaciones de permiso dentro de los casos de uso aunque el frontend oculte botones. No devolver nombres de tablas, SQL, datos internos del perfil ni todos los claims del usuario. Sanitizar errores inesperados y conservar requestId para diagnóstico. No ex.Message crudo hacia frontend; los detalles técnicos deben sanitizarse y los errores públicos deben incluir Code y UserMessage dentro del contrato institucional. Contrato De Errores Obligatorio La API debe conservar AppResponses<T> tanto en éxito como en errores controlados. Toda salida de error debe incluir requestId , Code estable y UserMessage seguro, sin stack trace, SQL, conexión, alias físico ni excepción interna. Por tratarse de una API crítica de seguridad, reutilizar o extender el patrón del dominio: ErrorCatalog
ErrorDescriptor
ErrorResponseFactory
Sanitizacion Agregar pruebas del catálogo/factory y pruebas de controller para cada HTTP realmente producido. No crear respuestas anónimas paralelas. Si ya existe un catálogo aplicable en Expedientes, ampliarlo; si no existe para esta capacidad, crear el mínimo coherente en la ruta canónica del dominio y documentarlo. Como mínimo deben quedar definidos los errores reales para claim/contexto inválido, alcance no resoluble y error inesperado. No anunciar códigos HTTP que la implementación final no produzca. Persistencia Y Repositories Este FIX no requiere un repository nuevo ni una consulta adicional a base de datos para resolver permisos. capabilities debe leer claims y reutilizar la política de alcance existente. Si durante la implementación se demuestra imprescindible modificar un repository, debe permanecer en MiApp.Repository/Repositorio/GestorDocumental/<Componente>/ , usar DapperCrudEngine + QueryOptions , filtros parametrizados y cancelación cuando el motor la soporte. No introducir Entity Framework. También están prohibidos SQL concatenado, conexiones manuales o una lectura directa de remit_dest_interno_perfil_produccion desde el controller/service de capabilities. Observabilidad Obligatoria Registrar una finalización estructurada de la operación sin datos sensibles. La evidencia mínima debe contener: requestId
usuarioId
stage
durationMs
errorCode
metaStatus
httpStatus No registrar tokens, passwords, connection strings, contenido documental, SQL sensible, claims completos ni alias de tenant. Los logs de fallo deben conservar la excepción para observabilidad interna mediante el logger, pero la respuesta pública debe estar sanitizada. Pruebas Obligatorias Ejecutar prueba focal según el impacto, además de build, pruebas unitarias, contrato HTTP, DI y regresión. Como el cambio afecta seguridad, claims y un contrato consumido por frontend, la E2E real es obligatoria salvo bloqueo técnico explícito y verificable. Antes de crear o modificar una prueba E2E, ejecutar e2e:inventory y registrar evidencia de la exploración E2E existente. Reutilizar Tools/e2e-agent/ ; no crear otro runner. Unitarias Del Servicio Cubrir como mínimo esta matriz: gd.exp.registrar gd.exp.editar gd.manager.gestion puedeCrear puedeEditar Global 0 0 0 false false false 1 0 0 true false false 0 1 0 false true false 1 1 0 true true false 0 0 1 false true true 1 0 1 true true true Verificar además: ScopeInstrumentos usa exactamente ScopeEfectivo retornado por la política. La política recibe el alias resuelto desde claims. Un scope no resoluble no produce una respuesta exitosa con un valor inventado. Los nombres de permisos salen de DocuArchiPermissionsGD . Controller Y Contrato Usuario no autenticado: 401 . Usuario autenticado: wrapper AppResponses<ExpedienteCapabilitiesDto> . requestId presente y consistente. El controller delega al servicio y propaga CancellationToken . OpenAPI conserva la ruta y declara los HTTP realmente producidos. Consistencia Entre Capabilities Y Operaciones Con gd.exp.registrar , puedeCrear=true y el caso de uso de creación supera la validación de permiso. Sin gd.exp.registrar , puedeCrear=false y creación falla con su error funcional autorizado. Con gd.exp.editar , puedeEditar=true y la política general de edición autoriza. Con gd.manager.gestion , puedeEditar=true , puedeVerInstrumentosGlobales=true y scope GLOBAL . Sin permisos de edición ni manager, puedeEditar=false y IExpedientePermissionPolicy.CanEdit() es false . Agregar una prueba de composición DI que resuelva el controller y el servicio con el grafo real registrado por AddGestionExpedientes . Regresión Ejecutar las pruebas existentes de: selección y consulta de expedientes
create-model
creación de expediente
edit-model
edición de expediente
instrumentos archivísticos y alcance La evidencia en 07-Pruebas.md debe incluir comando ejecutado, escenario, datos sanitizados, resultado esperado, resultado obtenido, ubicación del reporte y toda prueba no ejecutada con su motivo y cobertura alternativa. Documentación Obligatoria Ubicar y actualizar primero la documentación técnica existente de Gestión de Expedientes. Además, crear la carpeta formal del ticket cuando se conozca su identificador: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestorDocumental/Expedientes/Core/SCRUM-000-capabilities-permisos-reales/
  01-Resumen.md
  02-Modelo-De-Requerimientos.md
  02-Cambios-Tecnicos.md
  03-Cambios-Tecnicos.md
  04-Funciones.md
  04-Contratos.md
  05-Contratos-Api.md
  05-Pruebas.md
  06-Documento-Tecnico-Frontend.md
  06-Observabilidad.md
  07-Pruebas.md
  08-Observabilidad.md
  09-Riesgos-Y-Compatibilidad.md
  Diagramas/
    01-Casos-De-Uso.md
    02-Secuencia.md
    03-Estados.md
    04-Clases.md Reemplazar SCRUM-000 por el ID real. Los diagramas deben usar Mermaid cuando aplique y distinguir símbolos reales, actores externos y conceptos. Rutas completas obligatorias de los diagramas: Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md 05-Contratos-Api.md debe documentar método, ruta, controller, autenticación, claims, response success/error, AppResponses<T> , códigos HTTP, códigos funcionales, compatibilidad y ejemplos. 06-Documento-Tecnico-Frontend.md debe explicar cómo consumir las capabilities, cuándo regenerar JWT, estados de UI, manejo de errores y por qué las capabilities no sustituyen la autorización backend. 04-Funciones.md debe documentar por cada función modificada: nombre, ruta, repo, namespace, clase, firma, responsabilidad, parámetros, retorno, errores/excepciones, validaciones, dependencias, observabilidad y pruebas. Actualizar la documentación para dejar explícito: Qué capability corresponde a cada claim. Qué permisos vienen de remit_dest_interno_perfil_produccion durante la emisión del JWT. Que capabilities consume claims y no consulta directamente la tabla. Que modificar la tabla requiere regenerar el JWT. Que puedeEditar=true no garantiza que un expediente concreto sea editable. Que ocultar una acción en frontend no sustituye la autorización backend. Corregir cualquier documento que todavía afirme o ejemplifique valores fijos incompatibles con el código final. Flujo Oficial Cliente autenticado
  → CapacidadesExpedientesController [ApiController] [Authorize]
  → IExpedienteService / caso de uso
  → ICurrentUserService.HasPermission
  → IInstrumentoArchivisticoScopePolicy.ResolveAsync
  → AppResponses<ExpedienteCapabilitiesDto> Swagger/OpenAPI debe documentar request, response success/error, códigos HTTP y autenticación Bearer. La ruta debe permanecer dentro del documento/tag de Gestor Documental y no caer accidentalmente en CrossCutting . Restricciones Críticas No hardcodear capacidades que tengan una regla de permiso existente. No crear un segundo catálogo de permisos. No agregar columnas ni tablas. No recibir permisos o alias desde el frontend. No retirar la validación de permisos de POST o PUT. No duplicar la lógica de IExpedientePermissionPolicy ni de IInstrumentoArchivisticoScopePolicy . No conceder permisos por ausencia de claim. No usar MANAGER_GESTION como sustituto automático de creación si el caso de uso de creación no lo admite. No declarar terminada la corrección sólo porque el endpoint devuelve 200 ; validar la matriz de claims y la coherencia con las operaciones reales. Criterios De Aceptación GET /api/gestion-expedientes/capabilities deja de retornar valores fijos para crear, editar y alcance global. puedeCrear refleja gd.exp.registrar . puedeEditar refleja gd.exp.editar o gd.manager.gestion . puedeVerInstrumentosGlobales refleja gd.manager.gestion . scopeInstrumentos proviene de la política de alcance real. Consultar y relacionar coinciden con la autorización efectiva de sus endpoints y la decisión queda documentada. El endpoint no consulta directamente remit_dest_interno_perfil_produccion . POST y PUT conservan validación backend independiente de las capabilities. Las pruebas de matriz, contrato, DI y regresión pasan. La documentación final coincide con el código implementado. Entregable Final Entregar: Lista de archivos modificados. Tabla final capability → claim → columna legacy → operación protegida . Evidencia de pruebas ejecutadas y resultados. Ejemplos sanitizados para usuario sin permisos, creador, editor y manager. Riesgos o elementos no verificables explícitamente enumerados. No presentar como implementado ningún comportamiento que no pueda demostrarse mediante código y pruebas.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-414-actualizacion-permisos-expedediente-radi.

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

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO keeps structure and removes fictitious default |
| 2 | MiApp.Services | implementation | repo_build | MiApp.DTOs | claim matrix and safe errors pass |
| 3 | DocuArchi.Api | implementation | repo_build | MiApp.Services | route, auth and status mapping pass |
| 4 | DocuArchiCore | final_integration | full_reconstruct | all previous | architecture review, reconstructed build, tests and E2E pass |

## As-built decisions

- The existing controller remains in `DocuArchi.Api` and contains no permission or SQL logic.
- `IExpedienteService.CapabilitiesAsync(string, CancellationToken)` is the application boundary.
- The obsolete `IExpedienteService.Capabilities(string)` bridge delegates to the async boundary only to preserve compatible DTOs → Services → API merge order; the final API does not call it.
- `ICurrentUserService.ResolveUsuarioIdOrThrow`, `ResolveAliasOrThrow` and `HasPermission` are reused; no HTTP identity inputs were added.
- `IInstrumentoArchivisticoScopePolicy.ResolveAsync` is reused; no repository was added.
- `ExpedienteCapabilitiesErrorCatalog` and `ExpedienteCapabilitiesErrorResponseFactory` define 400, 403 and 500 responses.
- Existing SCRUM-394 documentation is corrected first; SCRUM-414 documentation adds traceability and executable diagram contracts.

## Verified limitations

- Capabilities are general UI guidance and do not replace record-level authorization.
- Stored permission changes require a new JWT.
- The real E2E profile verifies the manager/global combination; the other claim combinations are covered by the six-row unit matrix.
