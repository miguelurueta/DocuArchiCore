## Context

- Jira issue key: SCRUM-331
- Jira summary: ACTUALIZACION-ALMACENAMIENTO-POLITICA-PAG-CARPETA
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-331

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - TICKET BE SCRUMCORE-[ID] - Politica configurable de paginas por carpeta StorageEngine ROL ESPERADO Actua como arquitecto backend senior especializado en migracion legacy VB.NET/VB6 a .NET moderno, StorageEngine documental, compatibilidad legacy, integridad transaccional, Dapper/QueryOptions, configuracion operacional y pruebas de regresion. Debes implementar una politica configurable para el cambio de carpeta fisica durante almacenamiento, manteniendo la semantica legacy basada en paginas acumuladas, no en cantidad de archivos. CONTEXTO El StorageEngine moderno conserva una regla legacy para decidir cuando avanzar de carpeta fisica: current.NumPagCarp + numeroPaginasDocumento > 230 El valor 230 esta hardcodeado en: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\Identity\StorageIdentityPolicy.cs Codigo actual: private const int MaxPaginasPorCarpeta = 230;

var rotarCarpeta = current.NumPagCarp + numeroPaginasDocumento > MaxPaginasPorCarpeta;
var newFolder = rotarCarpeta ? current.NumCarp + 1 : current.NumCarp;
var newFolderPages = rotarCarpeta
    ? numeroPaginasDocumento
    : current.NumPagCarp + numeroPaginasDocumento; El valor 230 viene de legacy: Valor_Suma_Imagen = Numero_Pag + Numero_Pagina_Carp

If Valor_Suma_Imagen > 230 Then
    numcarpvar = numcarpvar + 1
    Numero_Pagina_Carp = Numero_Pag
Else
    Numero_Pagina_Carp = Valor_Suma_Imagen
End If Conclusion arquitectonica: NUMPAG_CARP representa paginas acumuladas en la carpeta fisica activa. La rotacion historica es por paginas, no por numero de archivos/documentos. El cambio solicitado no debe convertir la politica a conteo de archivos. El objetivo es hacer configurable el umbral para reducir crecimiento acelerado de numcarp . PROBLEMA OPERATIVO Las carpetas fisicas se formatean con zero fill a la izquierda: 00001
00002
...
99999 Por esa convencion, el limite operativo de carpetas por disco/gabinete es 99999 . Con 230 paginas por carpeta: 99999 * 230 = 22.999.770 paginas por disco/gabinete Con 700 paginas por carpeta: 99999 * 700 = 69.999.300 paginas por disco/gabinete Subir el umbral a 700 triplica la vida util del contador de carpeta antes de llegar a 99999 . DECISION ARQUITECTONICA Implementar una politica configurable de maximo de paginas por carpeta. Regla: Mantener semantica por paginas. No usar conteo de archivos. Mantener el operador legacy > : Si NUMPAG_CARP + paginasDocumento > MaxPaginasPorCarpeta , avanzar carpeta. Si el resultado es exactamente igual al maximo, no avanzar carpeta. Permitir configurar MaxPaginasPorCarpeta con valor operativo recomendado 700 . Conservar 230 como default tecnico/legacy si no existe configuracion. Agregar guardrail explicito para no superar carpeta 99999 . OBJETIVO Corregir el hardcode de 230 en StorageIdentityPolicy para que el umbral de paginas por carpeta sea configurable, observable y probado. El cambio debe permitir que ambientes operativos configuren: {
  "StorageEngine": {
    "MaxPaginasPorCarpeta": 700,
    "MaxNumeroCarpeta": 99999,
    "WarnNumeroCarpetaDesde": 90000
  }
} Si no hay configuracion, el sistema debe seguir usando: {
  "StorageEngine": {
    "MaxPaginasPorCarpeta": 230,
    "MaxNumeroCarpeta": 99999,
    "WarnNumeroCarpetaDesde": 90000
  }
} ALCANCE Implementar: Options/configuracion tipada para politica de carpetas. Inyeccion de configuracion en StorageIdentityPolicy . Reemplazo del hardcode 230 por valor configurado validado. Guardrail para numcarp > 99999 . Warning operativo cuando numcarp se acerque al limite. Tests unitarios de calculo de identidad. Documentacion tecnica del cambio. RUTA OBLIGATORIA DE DOCUMENTACION Este ticket debe cumplir la ruta corporativa obligatoria: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ Para este caso, mapearla concretamente a: Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-000-politica-configurable-paginas-carpeta/ Antes de crear documentacion nueva, ubicar documentacion existente sobre AlmacenamientoDocumental , StorageIdentityPolicy , StorageIdentityAllocator , NUMPAG_CARP , numcarp , system1 y politica de carpetas. Actualizar documentacion existente afectada y enlazarla con la carpeta nueva. Si no se encuentra documentacion vigente suficiente, registrar la busqueda y solicitar ruta al usuario antes de duplicar arquitectura. FUERA DE ALCANCE No implementar en este ticket: Rotacion por numero de archivos. Migracion fisica de carpetas existentes. Renombrado de carpetas existentes. Cambio de formato 00001 . Cambio de estructura fisica d{disco}/c{carpeta} o ruta legacy equivalente. Cambio del flujo de eliminacion. Cambio de NUMPAG_CARP durante delete. Cambio de NUMERO_IMAGENES . Cambio de contratos publicos de API. API o controller nuevo. Cambio de tablas legacy. Cambio de TamDisc . Recalculo historico de NUMPAG_CARP . RESTRICCIONES CRITICAS No introducir una politica por cantidad de archivos. No cambiar la semantica legacy de NUMPAG_CARP : sigue siendo paginas acumuladas. No cambiar el operador > por >= . No hardcodear 700 dentro de la politica. No eliminar compatibilidad con 230 . No permitir valores de configuracion invalidos silenciosamente. No registrar contenido documental, bytes, base64, SQL sensible, connection strings, tokens ni passwords. No exponer errores tecnicos al usuario final. No romper almacenamiento existente si la configuracion no existe. No modificar contratos DTO/API salvo que una prueba demuestre necesidad estricta. REGLAS API / CONTROLLER Este ticket no requiere API ni controller nuevo. Si durante la implementacion una prueba demuestra que es estrictamente necesario tocar API/controller, cumplir obligatoriamente: Ruta fisica canonica: DocuArchi.Api/Controllers/<Dominio>/<Componente>/ . Para este dominio, usar DocuArchi.Api/Controllers/GestorDocumental/AlmacenamientoDocumental/ o ruta existente equivalente aprobada. Usar [ApiController] . Usar [Authorize] . Retornar AppResponses<T> . No ejecutar SQL. No acceder directamente a repositories/repositorios desde controller. Delegar a service/use case. Mantener Swagger/OpenAPI actualizado. Documentar request, response, errores, codigos HTTP y AppResponses<T> en 05-Contratos-Api.md . Si no se toca controller, documentar explicitamente en 05-Contratos-Api.md : No hubo cambios de controller/API; el ajuste fue interno de StorageEngine/configuracion. PATRON DE ERRORES Si el cambio toca capa API o respuestas expuestas, respetar el patron existente: ErrorCatalog ErrorDescriptor ErrorResponseFactory Sanitizacion de errores requestId Code UserMessage No exponer trazas tecnicas, nombres internos innecesarios, SQL sensible, rutas fisicas absolutas operativas ni excepciones crudas al usuario final. Para errores internos de configuracion o limite de carpeta, usar error funcional claro y mensaje de usuario sanitizado. El detalle tecnico debe quedar en logs estructurados, no en el mensaje visible al usuario. REGLAS DE REPOSITORY / SQL Este ticket no deberia requerir cambios de repository. Si por validacion se requiere tocar persistencia: Respetar el patron existente con DapperCrudEngine . Usar QueryOptions . Usar transaccion explicita cuando el flujo ya la tenga. Validar conexion segun patron local. No introducir SQL concatenado. No introducir Entity Framework. No mover reglas de negocio de StorageIdentityPolicy hacia repository. No acceder a repository directamente desde controller. REGLAS DE DEPENDENCY INJECTION Si se agregan options, services, validators o politicas nuevas que requieran DI: Usar extension method modular en: DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs Limitar Program.cs a una llamada de alto nivel: builder.Services.Add<Modulo>(builder.Configuration); Program.cs no debe contener llamadas directas a AddScoped , AddTransient , AddSingleton ni AddHostedService para este cambio. Reutilizar composition root existente si el modulo ya tiene extension method. DOCUMENTACION DE FUNCIONES Si se agrega o modifica una funcion auxiliar, documentar de forma concreta: Documentar funciones, parametros, retorno y errores. Funciones. Parametros. Retorno. Errores. Proposito. Razon de compatibilidad legacy cuando aplique. La documentacion puede vivir en 02-Cambios-Tecnicos.md o junto a la seccion tecnica mas cercana. No llenar el codigo con comentarios obvios. ARCHIVOS MODERNOS A REVISAR Servicio: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\Identity\StorageIdentityPolicy.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\Identity\StorageIdentityAllocator.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\Identity\StorageIdentityReservationCoordinator.cs Modelos/configuracion: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models\Models\GestorDocumental\AlmacenamientoDocumental\Options\ DI/composition root, si aplica: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\ Tests: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\ Documentacion: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\GestorDocumental\AlmacenamientoDocumental\Core\SCRUM-000-politica-configurable-paginas-carpeta\ DISEÑO TECNICO ESPERADO Options Crear o extender una clase de options del StorageEngine, por ejemplo: public sealed class StorageFolderPolicyOptions
{
    public const int LegacyMaxPaginasPorCarpeta = 230;
    public const int DefaultMaxNumeroCarpeta = 99999;
    public const int DefaultWarnNumeroCarpetaDesde = 90000;

    public int MaxPaginasPorCarpeta { get; init; } = LegacyMaxPaginasPorCarpeta;
    public int MaxNumeroCarpeta { get; init; } = DefaultMaxNumeroCarpeta;
    public int WarnNumeroCarpetaDesde { get; init; } = DefaultWarnNumeroCarpetaDesde;
} Nombre final puede ajustarse a patrones existentes, pero debe ser claro y pertenecer a almacenamiento documental. Validacion de options Validar: MaxPaginasPorCarpeta > 0 MaxPaginasPorCarpeta >= 230 salvo decision explicita documentada. MaxNumeroCarpeta == 99999 por default. MaxNumeroCarpeta > 0 WarnNumeroCarpetaDesde > 0 WarnNumeroCarpetaDesde < MaxNumeroCarpeta Si se usa IOptions<T> , IOptionsMonitor<T> o patron local equivalente, respetar el estilo existente del repo. StorageIdentityPolicy Modificar StorageIdentityPolicy para recibir la politica configurada. La regla final debe ser equivalente a: var maxPaginasPorCarpeta = options.MaxPaginasPorCarpeta;
var maxNumeroCarpeta = options.MaxNumeroCarpeta;

var rotarCarpeta = current.NumPagCarp + numeroPaginasDocumento > maxPaginasPorCarpeta;
var newFolder = rotarCarpeta ? current.NumCarp + 1 : current.NumCarp;
var newFolderPages = rotarCarpeta
    ? numeroPaginasDocumento
    : current.NumPagCarp + numeroPaginasDocumento;

if (newFolder > maxNumeroCarpeta)
{
    throw new StorageTransactionException("Limite de carpetas alcanzado para el disco/gabinete");
} El mensaje final puede ajustarse al patron de errores existente, pero debe ser operativo y claro. Warning de cercania al limite Cuando newFolder >= WarnNumeroCarpetaDesde , registrar warning estructurado. Campos minimos: RequestId si esta disponible. UsuarioId si esta disponible. NombreGabinete si esta disponible. Disco. CarpetaActual. CarpetaNueva. NumPagCarpActual. PaginasDocumento. MaxPaginasPorCarpeta. MaxNumeroCarpeta. WarnNumeroCarpetaDesde. DurationMs si aplica. MetaStatus si aplica. No registrar payloads ni contenido documental. Si StorageIdentityPolicy no tiene logger ni contexto, ubicar el warning en la capa superior mas cercana que tenga contexto operacional ( StorageIdentityAllocator o StorageIdentityReservationCoordinator ), sin contaminar la politica pura si el diseno local la mantiene sin side effects. CONFIGURACION ESPERADA Agregar configuracion en el host principal correspondiente. Ejemplo esperado: {
  "StorageEngine": {
    "FolderPolicy": {
      "MaxPaginasPorCarpeta": 700,
      "MaxNumeroCarpeta": 99999,
      "WarnNumeroCarpetaDesde": 90000
    }
  }
} Si el repo ya usa otra seccion para almacenamiento documental, reutilizarla. No duplicar secciones de configuracion si existe un options root para AlmacenamientoDocumental . PRUEBAS OBLIGATORIAS Agregar o actualizar pruebas unitarias para StorageIdentityPolicy . Caso 1 - Default legacy sin configuracion Dado: NumPagCarp = 229
numeroPaginasDocumento = 1
MaxPaginasPorCarpeta default = 230 Entonces: No rota carpeta
NewFolder = current.NumCarp
NewFolderPages = 230 Caso 2 - Default legacy rota con mayor a 230 Dado: NumPagCarp = 230
numeroPaginasDocumento = 1
MaxPaginasPorCarpeta default = 230 Entonces: Rota carpeta
NewFolder = current.NumCarp + 1
NewFolderPages = 1 Caso 3 - Configuracion 700 no rota en 700 exacto Dado: MaxPaginasPorCarpeta = 700
NumPagCarp = 699
numeroPaginasDocumento = 1 Entonces: No rota carpeta
NewFolderPages = 700 Caso 4 - Configuracion 700 rota cuando supera 700 Dado: MaxPaginasPorCarpeta = 700
NumPagCarp = 700
numeroPaginasDocumento = 1 Entonces: Rota carpeta
NewFolder = current.NumCarp + 1
NewFolderPages = 1 Caso 5 - Documento grande Dado: MaxPaginasPorCarpeta = 700
NumPagCarp = 650
numeroPaginasDocumento = 80 Entonces: Rota carpeta
NewFolderPages = 80 Caso 6 - Limite 99999 Dado: MaxNumeroCarpeta = 99999
NumCarp = 99999
NumPagCarp = 700
numeroPaginasDocumento = 1 Entonces: Falla con StorageTransactionException o error funcional equivalente.
No devuelve carpeta 100000. Caso 7 - Warning de cercania Dado: WarnNumeroCarpetaDesde = 90000
NumCarp = 89999
rotacion produce NewFolder = 90000 Entonces: Operacion puede continuar.
Se registra warning operativo. Si la politica pura no loguea, probar el warning en la capa que tenga logger. PRUEBAS DE REGRESION Ejecutar: dotnet build Ejecutar pruebas focales de almacenamiento: dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "StorageIdentityPolicy|StorageIdentityAllocator|Almacenamiento" -nologo Ejecutar regresion relacionada con storage/delete para confirmar que el cambio no reabre SCRUM-330: dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "Storage|Almacenamiento|Delete" -nologo Si el proyecto de pruebas tiene fallas no relacionadas o legacy, documentar: comando ejecutado; error exacto; por que no esta relacionado; pruebas focales que si pasaron. DOCUMENTACION TECNICA OBLIGATORIA Crear o actualizar: Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-000-politica-configurable-paginas-carpeta/ Archivos minimos: 01-Resumen.md
02-Cambios-Tecnicos.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Contenido minimo: 01-Resumen.md Explicar por que NUMPAG_CARP sigue siendo paginas. Explicar por que no se cambia a numero de archivos. Explicar riesgo de llegar a carpeta 99999 . Explicar decision de configuracion con default legacy 230 y valor operativo recomendado 700 . 02-Cambios-Tecnicos.md Archivos modificados. Flujo antes/despues. Regla de rotacion. Guardrail de 99999 . Configuracion agregada. Riesgos y rollback. 05-Contratos-Api.md Indicar que no hay cambios de API si no se toca controller. Si se expone administracion futura, declararla fuera de alcance. 05-Pruebas.md Pruebas unitarias agregadas. Pruebas de regresion ejecutadas. Evidencia de que delete no fue modificado. Evidencia de que la regla > se conserva. 06-Documento-Tecnico-Frontend.md Indicar que frontend no cambia. Indicar que no hay nuevo payload. Indicar que el comportamiento es interno de backend/configuracion. Diagramas Incluir Mermaid o representacion renderizable: Caso de uso de almacenamiento con carpeta actual. Secuencia de reserva de identidad. Estados: no rota, rota, limite cercano, limite excedido. Clases: options, policy, allocator/coordinator, repository de system storage. OBSERVABILIDAD Agregar o conservar logs estructurados, sin datos sensibles. Eventos sugeridos: Storage folder policy applied
Storage folder rotation warning: folder number near limit
Storage folder rotation blocked: max folder number reached Campos minimos: requestId usuarioId nombreGabinete disco carpetaActual carpetaNueva numPagCarpActual paginasDocumento maxPaginasPorCarpeta maxNumeroCarpeta warnNumeroCarpetaDesde durationMs metaStatus errorCode si aplica CRITERIOS DE ACEPTACION El cambio se acepta solo si: 230 deja de estar hardcodeado como constante unica de negocio en StorageIdentityPolicy . El umbral se puede configurar. Sin configuracion, se conserva comportamiento legacy 230 . Con configuracion 700 , una suma exacta de 700 no rota. Con configuracion 700 , una suma de 701 rota. La politica sigue basada en paginas, no en archivos. No se genera carpeta 100000 . Hay warning operativo al acercarse al limite configurado. No cambia el flujo de eliminacion. No cambia contrato API. Pruebas focales pasan. Documentacion tecnica queda creada o actualizada. COMANDOS OPSXJ ESPERADOS Crear cambio: npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-[ID] -NonInteractive Validar estado: npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- SCRUM-[ID] -NonInteractive Validar OpenSpec: openspec.cmd validate <change-name> Publicar: npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-[ID] -NonInteractive Archive solo despues de PRs mergeados: npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- SCRUM-[ID] -NonInteractive ENTREGABLE FINAL El agente debe entregar: Resumen de archivos modificados. Valor default aplicado. Valor operativo recomendado. Explicacion de por que sigue siendo control por paginas. Evidencia del guardrail 99999 . Evidencia de pruebas ejecutadas. Confirmacion de que delete no fue modificado. Confirmacion de que no hubo cambios de API/frontend. Riesgos residuales y rollback. INSTRUCCION FINAL Prioridad absoluta: hacer configurable la politica de paginas por carpeta sin romper paridad legacy. No convertir el control a numero de archivos. No hardcodear 700 . Implementar 700 como configuracion operativa recomendada, con default legacy 230 y guardrail de carpeta maxima 99999 .

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-331-actualizacion-almacenamiento-politica-pa.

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
| 1 | MiApp.Models | bridge | repo_build | none | StorageFolderPolicyOptions and StorageIdentityReservationResult compile |
| 2 | MiApp.Services | consumer | repo_build | MiApp.Models | StorageIdentityPolicy/Allocator tests pass |
| 3 | DocuArchi.Api | implementation | repo_build | MiApp.Models, MiApp.Services | AddStorageEngine DI/configuration compiles |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Services, DocuArchi.Api | OpenSpec strict, architecture-review.json passed, focal and regression tests documented |
