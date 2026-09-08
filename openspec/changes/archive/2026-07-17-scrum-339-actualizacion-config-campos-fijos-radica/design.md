## Context

- Jira issue key: SCRUM-339
- Jira summary: ACTUALIZACION-CONFIG-CAMPOS-FIJOS-RADICACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-339

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT-08-BE-CONFIG-CAMPOS-FIJOS-RADICACION Objetivo Implementar una politica configurable para campos fijos de radicacion entrante, iniciando con Asunto y Anexos_Cor , de forma que sus longitudes funcionales puedan cambiarse sin recompilar codigo y que la creacion del formulario y la validacion backend usen la misma fuente de verdad. ROL ESPERADO Actua como arquitecto backend senior .NET del ecosistema DocuArchiCore, especializado en configuracion por appsettings , DI, validaciones de radicacion, compatibilidad legacy, pruebas unitarias focales y cambios incrementales sin ruptura de contrato. Contexto Actualmente existen longitudes hardcodeadas en dos puntos distintos: MiApp.Services/Service/Radicacion/PlantillaRadicado/PlantillaRadicacionL.cs
MiApp.Services/Service/Radicacion/Tramite/ValidaDimensionCamposService.cs El formulario de radicacion se construye en PlantillaRadicacionL.cs y define manualmente: ASUNTO      -> max_leng_campo = 60
ANEXOS_COR  -> max_leng_campo = 60 La validacion de dimension se ejecuta en ValidaDimensionCamposService.cs . El repositorio obtiene longitudes desde: information_schema.columns
detalle_plantilla_radicado.tam_campo Pero para campos fijos de negocio se requiere poder aplicar una longitud funcional independiente, sin tocar BD y sin recompilar. Caso actual: Anexos_Cor fisico = VARCHAR(100)
Anexos_Cor funcional esperado = 60 La politica debe permitir que Asunto y Anexos_Cor sean configurables desde archivo externo. Alcance Implementar una fuente configurable para campos fijos de radicacion mediante appsettings y un servicio central de politica. Campos iniciales obligatorios: Asunto / ASUNTO
Anexos_Cor / ANEXOS_COR El cambio debe afectar: creacion del formulario de radicacion; validacion de longitud de campos fijos; canonizacion de equivalentes tecnicos; pruebas unitarias focales. Rutas Canonicas Esperadas Rutas por repo o ruta de tooling explicita: Codigo backend: MiApp.Services/Service/Radicacion/Tramite/Configuracion/RadicacionCamposFijosOptions.cs
MiApp.Services/Service/Radicacion/Tramite/Configuracion/IRadicacionCampoFijoPolicyService.cs
MiApp.Services/Service/Radicacion/Tramite/Configuracion/RadicacionCampoFijoPolicyService.cs
MiApp.Services/Service/Radicacion/Tramite/ValidaDimensionCamposService.cs
MiApp.Services/Service/Radicacion/PlantillaRadicado/PlantillaRadicacionL.cs
DocuArchi.Api/Infrastructure/DependencyInjection/RadicacionServiceCollectionExtensions.cs
DocuArchi.Api/Program.cs Estandar canonico general: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ Pruebas: tests/TramiteDiasVencimiento.Tests/ValidaDimensionCamposServiceTests.cs
tests/TramiteDiasVencimiento.Tests/RadicacionCampoFijoPolicyServiceTests.cs Documentacion tecnica obligatoria: Docs/Radicacion/Tramite/Core/Configuracion-Campos-Fijos/
Docs/Radicacion/Tramite/Core/Configuracion-Campos-Fijos/01-Resumen.md
Docs/Radicacion/Tramite/Core/Configuracion-Campos-Fijos/02-Cambios-Tecnicos.md
Docs/Radicacion/Tramite/Core/Configuracion-Campos-Fijos/03-Reglas-De-Configuracion.md
Docs/Radicacion/Tramite/Core/Configuracion-Campos-Fijos/04-Funciones.md
Docs/Radicacion/Tramite/Core/Configuracion-Campos-Fijos/05-Pruebas.md
Docs/Radicacion/Tramite/Core/Configuracion-Campos-Fijos/06-Documento-Tecnico-Frontend.md
Docs/Radicacion/Tramite/Core/Configuracion-Campos-Fijos/Diagramas/01-Casos-De-Uso.md
Docs/Radicacion/Tramite/Core/Configuracion-Campos-Fijos/Diagramas/02-Secuencia.md
Docs/Radicacion/Tramite/Core/Configuracion-Campos-Fijos/Diagramas/03-Estados.md
Docs/Radicacion/Tramite/Core/Configuracion-Campos-Fijos/Diagramas/04-Clases.md No se debe crear 05-Contratos-Api.md salvo que se autorice un endpoint nuevo. Si se crea API nueva excepcionalmente, ese documento pasa a ser obligatorio. Configuracion Esperada Agregar seccion en appsettings.json o archivo equivalente: {
  "Radicacion": {
    "CamposFijos": {
      "Asunto": {
        "alias": "Asunto",
        "maxLength": 60,
        "equivalentes": ["ASUNTO"]
      },
      "Anexos_Cor": {
        "alias": "Anexos del Radicado",
        "maxLength": 60,
        "equivalentes": ["ANEXOS_COR"]
      }
    }
  }
} Si la seccion no existe o viene incompleta, el sistema debe conservar los defaults actuales: Asunto = 60
Anexos_Cor = 60 Diseno Esperado Crear un modelo de opciones, por ejemplo: MiApp.Services/Service/Radicacion/Tramite/Configuracion/RadicacionCamposFijosOptions.cs Crear un servicio central, por ejemplo: IRadicacionCampoFijoPolicyService
RadicacionCampoFijoPolicyService Responsabilidades: resolver campo canonico desde equivalentes ( ASUNTO -> Asunto , ANEXOS_COR -> Anexos_Cor ); resolver alias funcional; resolver maxLength configurado; aplicar defaults seguros si falta configuracion; exponer una API interna simple para formulario y validacion. Ejemplo conceptual: string Canonicalizar(string nombreCampo);
string ResolverAlias(string nombreCampo);
int? ResolverMaxLengthFuncional(string nombreCampo); Reglas De Longitud La longitud efectiva debe respetar la configuracion funcional y la columna fisica: longitudEfectiva = Math.Min(longitudFisica, longitudFuncionalConfigurada); Si no existe longitud funcional configurada, se debe usar la longitud fisica o de detalle_plantilla_radicado segun el flujo actual. Si la configuracion trae valores invalidos ( 0 , negativos, no numericos o ausentes), usar fallback seguro y registrar el caso de forma controlada si ya existe logging disponible. Implementacion Esperada 1. Configuracion y DI Registrar opciones mediante extension method modular. Crear o actualizar: DocuArchi.Api/Infrastructure/DependencyInjection/RadicacionServiceCollectionExtensions.cs La extension debe exponer una llamada de alto nivel: public static IServiceCollection AddRadicacionCore(
    this IServiceCollection services,
    IConfiguration configuration)
{
    services.Configure<RadicacionCamposFijosOptions>(
        configuration.GetSection("Radicacion:CamposFijos"));

    services.AddScoped<IRadicacionCampoFijoPolicyService, RadicacionCampoFijoPolicyService>();

    return services;
} Program.cs debe limitarse a una llamada de alto nivel: builder.Services.AddRadicacionCore(builder.Configuration); No introducir una nueva dependencia externa. 2. PlantillaRadicacionL Inyectar IRadicacionCampoFijoPolicyService . Reemplazar longitudes hardcodeadas de: ASUNTO
ANEXOS_COR por la politica: max_leng_campo = _campoFijoPolicy.ResolveMaxLengthOrDefault("Asunto", 60)
max_leng_campo = _campoFijoPolicy.ResolveMaxLengthOrDefault("Anexos_Cor", 60) El formulario debe seguir devolviendo: ASUNTO
ANEXOS_COR No cambiar contratos del frontend. 3. ValidaDimensionCamposService Inyectar IRadicacionCampoFijoPolicyService . Reemplazar la canonizacion hardcodeada: ASUNTO -> Asunto
ANEXOS_COR -> Anexos_Cor por la politica central. Reemplazar la resolucion de longitud hardcodeada por una resolucion configurada: var maxLengthFuncional = _campoFijoPolicy.ResolverMaxLengthFuncional(nombreCampo);
if (maxLengthFuncional.HasValue)
{
    maxLength = Math.Min(maxLength, maxLengthFuncional.Value);
} Mantener el comportamiento actual para campos no configurados. 4. AliasCamposRadicacionEntrante No duplicar logica si la politica ya resuelve alias. Si se toca este componente, hacerlo de forma incremental y con fallback al diccionario actual. Restricciones No crear tablas nuevas. No depender de BD para esta configuracion. No cambiar contratos publicos HTTP. No crear API nueva, controller nuevo ni endpoint nuevo. Si se crea controller por excepcion, debe ubicarse en DocuArchi.Api/Controllers/<Dominio>/<Componente>/ . Todo controller debe cumplir: No SQL, no repository directo, delegar a service/use case. No cambiar DTOs del request de radicacion. No cambiar nombres enviados por frontend: ASUNTO y ANEXOS_COR deben seguir siendo validos. No cambiar nombres fisicos usados por insert: Asunto y Anexos_Cor . No reemplazar la validacion fisica existente de information_schema . No permitir que configuracion funcional exceda silenciosamente la columna fisica. No modificar reglas de Remitente_Cor , Destinatario_Cor ni fecha limite en este prompt, salvo que sea estrictamente necesario para abstraer sin cambiar comportamiento. No introducir cache distribuido ni infraestructura adicional. No usar repositorios, DapperCrudEngine ni QueryOptions para leer esta configuracion porque la fuente definida es appsettings . RESTRICCIONES CRITICAS Este prompt no debe crear API nueva, controller nuevo, endpoint nuevo ni contrato HTTP nuevo. Este prompt no debe crear una UI administrativa. Este prompt no debe modificar persistencia ni migraciones SQL. Este prompt no debe crear repository nuevo. Este prompt no debe usar SQL, DapperCrudEngine ni QueryOptions . Este prompt debe registrar DI mediante extension method modular en DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs . Program.cs debe quedar limitado a una llamada de alto nivel con el patron builder.Services.Add<Modulo>(builder.Configuration) . Si se decide mover mas campos fijos a configuracion, debe hacerse con defaults que preserven exactamente los valores actuales. Si se detecta incompatibilidad entre longitud funcional y longitud fisica, no truncar datos. La validacion debe fallar de forma controlada o usar Math.Min . No registrar en logs valores capturados del usuario en campos de radicacion si pueden contener datos personales. No registrar tokens, passwords, connection strings, contenido documental, SQL sensible, rutas fisicas ni stack traces completos. No exponer datos sensibles adicionales en errores. Mantener observabilidad existente si el flujo ya la maneja: requestId , usuarioId , durationMs , errorCode y metaStatus . No introducir observabilidad nueva fuera del alcance de este prompt. Restricciones Para API Excepcional Este prompt no requiere API nueva. Si durante la implementacion se descubre que es imprescindible crear o modificar controller, detener el cambio y solicitar decision arquitectonica. Si excepcionalmente se autoriza API/controller, debe cumplir: ruta fisica canonica: DocuArchi.Api/Controllers/Radicacion/<Componente>/<Nombre>Controller.cs ; [ApiController] ; [Authorize] ; respuesta AppResponses<T> ; Swagger/OpenAPI completo; controller sin SQL y sin acceso directo a repositories; delegacion obligatoria a service/use case; errores con ErrorCatalog , ErrorDescriptor , ErrorResponseFactory , sanitizacion, requestId , UserMessage , errorCode y metadata segura; documentacion obligatoria adicional: 05-Contratos-Api.md ; diagramas actualizados en la carpeta Diagramas/ . Pruebas Obligatorias Agregar o ajustar pruebas unitarias en: tests/TramiteDiasVencimiento.Tests/ValidaDimensionCamposServiceTests.cs Casos minimos: Asunto usa maxLength configurado desde opciones. ANEXOS_COR se canoniza a Anexos_Cor . Anexos_Cor usa Math.Min(longitudFisica, longitudConfigurada) . Si configuracion no existe, se conserva default 60 . Campo no configurado mantiene longitud retornada por repositorio. Agregar prueba para el servicio de politica: RadicacionCampoFijoPolicyServiceTests.cs Validar: equivalentes case-insensitive; fallback de Asunto ; fallback de Anexos_Cor ; alias configurado; longitud invalida no rompe el flujo. Si existe prueba de PlantillaRadicacionL , agregar cobertura para que ASUNTO y ANEXOS_COR salgan con max_leng_campo desde configuracion. Documentacion De Funciones Documentar funciones, parametros, retorno y errores en XML comments para: IRadicacionCampoFijoPolicyService
RadicacionCampoFijoPolicyService
RadicacionCamposFijosOptions No agregar comentarios narrativos innecesarios en codigo trivial. Comando De Prueba Ejecutar pruebas focales: dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ValidaDimensionCamposServiceTests|RadicacionCampoFijoPolicyServiceTests" Si el filtro por OR no funciona en el runner local, ejecutar por separado: dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter FullyQualifiedName~ValidaDimensionCamposServiceTests
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter FullyQualifiedName~RadicacionCampoFijoPolicyServiceTests Documentacion Tecnica Crear documentacion tecnica en: Docs/Radicacion/Tramite/Core/Configuracion-Campos-Fijos/ Debe explicar: fuente de configuracion; precedencia de longitud; campos iniciales soportados; como cambiar longitud sin recompilar; validaciones esperadas; limites fisicos vs limites funcionales. Documentos minimos: 01-Resumen.md
02-Cambios-Tecnicos.md
03-Reglas-De-Configuracion.md
04-Funciones.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md 06-Documento-Tecnico-Frontend.md debe explicar que el frontend no cambia contrato y recibe max_leng_campo desde el endpoint existente de estructura de radicacion. ENTREGABLE FINAL El cierre debe incluir: resumen de archivos modificados; seccion de configuracion agregada; comportamiento por defecto si falta configuracion; pruebas ejecutadas y resultado; documentacion tecnica creada; confirmacion de que no se crearon endpoints, controllers, repositorios ni tablas; riesgos residuales, especialmente diferencia entre longitud funcional y longitud fisica. Criterios De Aceptacion Asunto y Anexos_Cor pueden cambiar su longitud funcional desde configuracion externa. El formulario y la validacion backend usan la misma politica. Si la columna fisica tiene longitud mayor, la politica funcional puede limitarla. Si la columna fisica tiene longitud menor, no se permite aceptar mas de lo que la BD soporta. El contrato HTTP de radicacion no cambia. Pruebas focales pasan. Defaults actuales se conservan si no hay configuracion.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-339-actualizacion-config-campos-fijos-radica.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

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
| 1 | MiApp.Services | implementation | repo_build | none | dotnet test focal 20/20 |
| 2 | DocuArchi.Api | implementation | repo_build | MiApp.Services | dotnet build API 0 errors |
| 3 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Services, DocuArchi.Api | openspec validate strict + architecture-review passed |
