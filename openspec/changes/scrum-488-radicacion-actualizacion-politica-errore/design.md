## Context

- Jira issue key: SCRUM-488
- Jira summary: RADICACION-ACTUALIZACION-POLITICA-ERRORES-TERMINACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-488

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Fuente: Docs/Architecture/Radicacion/TerminarTarea/Exploracion/PromptBackend/02-corregir-diagnostico-errores-politica-terminacion.md SHA256: 57492c2b9da5f604808fbeca1bcb947abf9b7fca0250b5b4970a99b3b74ab9ba # Prompt 02 — Corregir diagnóstico de errores de la política de terminación

Origen: 2026-10-30. Revisado: 2026-11-26. SCRUM-488: diagnóstico del GET pendiente de implementación y E2E; no acredita reparación histórica.

## ROL ESPERADO

Actúa como arquitecto/desarrollador backend senior .NET de Radicación/Workflow. Inspecciona código, consumidores, normas y pruebas; reutiliza infraestructura y conserva cambios ajenos.

## CONTEXTO Y DIAGNÓSTICO

La API de política clasifica la modalidad y prepara la respuesta que consume React. Existen respuestas 409/503 genéricas que no explican la condición detectada: vínculo ausente, consulta sin estado elegible, ambigüedad, propietario incompatible, respuesta incompleta o fallo de dependencia pueden perderse entre capas.

Revalidado: repositorio/servicio pierden causas; gateway agrupa rechazos; adaptador pierde estados no Ready y el servicio remapea códigos. Fábrica sin diagnóstico y regex que rechaza RequestId con dos puntos. Hay logs estructurados del gateway; faltan cobertura integral y contexto del GET. No se encontró logger TEMP.

El estado histórico 271 tenía id_tarea_workflow=0: vínculo ausente, sin demostrar que nunca se creó una tarea. No es fixture ni dato actual certificado; este cambio no repara su alta.

Baseline: Core `0189aec7`, API `72d236d0`, Services `d614447d`, Repository `d8280ca3`, Models `c96faebb`, DTOs `9fd1371b`. Treinta pruebas focales del ensamblado disponible: 30 PASS, cero fallos/omitidas; no son E2E ni certifican diagnóstico. SCRUM-503 no modifica este GET. Revalidar y reconstruir al implementar.

## OBJETIVO Y ALCANCE

Implementar el diagnóstico seguro de errores de la API existente:

Este cambio modifica funciones C# de producción. Aplicar [LEG-01 a LEG-08](../../../../Core/REGLA-LEGIBILIDAD-METODOS.md): exigir nombres descriptivos en español, con verbo y objeto/finalidad coherentes con el comportamiento. Aplicar a funciones nuevas y modificadas; conservar Async, sin renombrado general del histórico intacto. Exigir XML útil encima de métodos públicos y privados, interfaces y constructores incluidos primarios: summary del propósito, param reales no vacíos y returns significativo cuando aplica. Justificar por miembro excepciones de nombre impuestas por framework, dependencia o contrato compatible; mantener XML obligatorio. Inspeccionar código y registrar revisión semántica por miembro/hash SHA256 en architecture-review.json.codeReadabilityReview; PASS textual no certifica significado.

```http
GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion
```

Propagar la condición real hasta HTTP/logs con diagnóstico interno tipado y proyección sanitizada. Conservar código público, message, UserMessage, HTTP y reglas; añadir Stage, Operation, TechnicalCode y TechnicalDetail en meta.Metadata o demostrar equivalencia existente.

Formato requerido para TechnicalDetail:

```text
Descripción del fallo (motivo: condición comprobada).
```

Los paréntesis son texto legible, no un protocolo frontend. TechnicalCode identifica la condición de forma estructurada. No sustituirlo por TecnicalDetail ni incluir códigos o detalles internos crudos en UserMessage.

Conservar la respuesta exitosa y su preparación, incluidos destino/token gestionados y URI de transiciones manual. No cambiar reglas de autorización, selección, respuesta, aprobación o terminación para eliminar errores. Una consulta fallida no debe transformarse en política exitosa parcial.

## ANTECEDENTES Y SEPARACIÓN DE ALCANCES

Leer y enlazar:

Antecedentes implementados: [SCRUM-428](../../../../../Workflow/Terminar/Core/SCRUM-428-propagacion-diagnostico-errores/01-Resumen.md) y [SCRUM-417](../../../../../Radicacion/Terminar/Core/SCRUM-417-gateway-politica-workflow/01-Resumen.md). Reutilizar su implementación y conservar sus evidencias históricas.

- [Exploración de errores, fuente de este prompt](../ANALISIS-CONTRATO-ERRORES-POLITICA-TERMINACION-RADICACION.md), en particular matrices 5/6, pérdidas de causa, límites y contrato exitoso.
- [Diagnóstico de política/envío](../DIAGNOSTICO-POLITICA-Y-ENVIO-RADICACION-2026-10-28.md) y [exploración original](../EXPLORACION-TERMINAR-TAREA-RADICACION-ENTRANTE.md).
- [FE-02: parsing JSON](../PromptFront/02-corregir-contrato-json-politica-terminacion-react.md): el parser actual ya acepta alias PascalCase/camelCase. Conservarlo y probar compatibilidad; no reimplementar esa corrección dentro de SCRUM-488.
- [BE-13: normalización al tomar pendiente](../../../Core/PROMPT-13-BE-NORMALIZAR-SELECCION-WORKFLOW-AL-TOMAR-PENDIENTE.md): otro endpoint, no duplicar.
- [Prompt 17 de errores del POST Workflow](../../../../Workflow/Terminar/Prompt/BackEnd/17-corregir-propagacion-diagnostico-errores-terminacion.md): reutilizar lo implementado y comprobar su regresión al ampliar componentes compartidos.
- [Prompt 18 de envío inicial manual](../../../../Workflow/Terminar/Prompt/BackEnd/18-corregir-envio-inicial-radicacion-terminacion-manual.md): retiro del rechazo de marcador y conexión DA son otro alcance.
- Documentación existente de SCRUM-374 (política), SCRUM-417 (gateway), SCRUM-418 (gestionado) y SCRUM-421 (selección manual). Localizar sus carpetas reales; no documentar como pendiente lo ya implementado.

Fuera de alcance: reparar/crear tareas, cambiar propietarios o fechas; retirar el rechazo de marcador; ejecutar cierre DA o Workflow; modificar filtros de bandejas; cambiar labels Ruta/Flujo; nuevas modalidades/APIs; separar clasificación de preparación; quitar destinatario/token del GET; lectores documentales o reglas nuevas; cambios globales de serialización o Axios. La etiqueta aprobada en la sección 9.3 de la exploración sigue siendo trabajo funcional separado; aquí se conserva la etiqueta vigente.

## RUTAS CANÓNICAS E INSPECCIÓN PREVIA

Desde el coordinador:

```text
../DocuArchi.Api/Controllers/Radicacion/Terminar/RadicationCompletionPolicyController.cs
../DocuArchi.Api/Infrastructure/DependencyInjection/RadicacionTerminarServiceCollectionExtensions.cs
../MiApp.Services/Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs
../MiApp.Services/Service/Radicacion/Terminar/WorkflowTerminationPolicyGateway.cs
../MiApp.Services/Service/Radicacion/Terminar/WorkflowManagedDestinationPolicyResolver.cs
../MiApp.Services/Service/Radicacion/Terminar/Errors/RadicationCompletionPolicyErrors.cs
../MiApp.Repository/Repositorio/Radicacion/Terminar/RadicationCompletionPolicyRepository.cs
../MiApp.Models/Models/Radicacion/Terminar/RadicationCompletionPolicyModels.cs
../MiApp.DTOs/DTOs/Radicacion/Terminar/RadicationCompletionPolicyDtos.cs
../MiApp.Services/Service/Workflow/Terminar/WorkflowPreviewAuthorizationService.cs
../MiApp.Services/Service/Workflow/Terminar/WorkflowManagedDestinationResolver.cs
../MiApp.Services/Service/Workflow/Terminar/WorkflowManagedResponseEvaluator.cs
../MiApp.Services/Service/Workflow/Terminar/Errors/WorkflowTerminationDiagnostics.cs
../MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs
../MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowSelectedTaskQuery.cs
../MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowManagedDestinationRepository.cs
../MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowRadicacionPreparationRepository.cs
```

Localizar además AppResponses/AppMeta, la infraestructura de diagnóstico de datos, tipos de resultado gestionado, correlación HTTP y consumidor React. Identificar contrato serializado y puntos que descartan Cause/Diagnostic, retornan Success=false sin excepción o remapean códigos. Registrar baseline y commits antes de editar.

Controller mantiene `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI. No SQL ni acceso directo a repositorios: delegar a service/use case. Services conserva reglas y compone resultados; Repository conserva DapperCrudEngine + QueryOptions, lecturas parametrizadas y cancelación. No introducir Entity Framework.

Componentes indispensables siguen `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, `MiApp.Services/Service/<Dominio>/<Componente>/`, `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`, `MiApp.Models/Models/<Dominio>/<Componente>/` y `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`, concretados en Radicacion/Terminar y sus subcarpetas vigentes. Diagnósticos internos no deben crear dependencias Models -> Services ni publicar excepciones en DTOs. DI adicional mediante extension method modular en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`; Program.cs solo llama `builder.Services.Add<Modulo>(builder.Configuration)` con el módulo real. Documentar funciones, parámetros, retorno y errores.

## REGLAS DE IMPLEMENTACIÓN

### D-01. Evolución aditiva del contrato público

Inventariar y preservar los códigos/status actuales del GET:

| Código público | HTTP actual |
|---|---:|
| RADICACION_COMPLETION_POLICY_DISABLED | 503 |
| RADICACION_COMPLETION_POLICY_NOT_CONFIGURED | 400 |
| RADICACION_COMPLETION_POLICY_CONFLICT | 409 |
| RADICACION_RECORD_NOT_FOUND_OR_NOT_AVAILABLE | 404 |
| RADICACION_COMPLETION_ACCESS_DENIED | 403 |
| WORKFLOW_TASK_NOT_ACTIVE | 409 |
| WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE | 503 |
| WORKFLOW_COMPLETION_PREVIEW_TOKEN_INVALID | 409 |
| RADICACION_COMPLETION_POLICY_UNEXPECTED | 500 |

Revalidar el catálogo y remapeos del checkout. El código de preview inválido está definido, pero el GET no recibe un preview token para validarlo: no inventar un nuevo fallo ni una prueba live imposible para emitirlo.

Mantener message, errors[].Code/Type/Message/UserMessage/Field, data nula y meta.Status/ResponseVersion conforme al baseline/consumidor. Agregar motivo en meta.Metadata sin sustituir mensajes. No reclasificar 404 técnicos a500 ni503 a409/422 por analogía con Prompt17; documentar deuda y exigir compatibilidad en otro alcance.

La política global del host conserva PascalCase en AppMeta/DTOs y miembros exteriores existentes en minúscula. No normalizar globalmente el JSON para agregar Metadata. Preservar los campos adicionales ya presentes; no sustituir toda la metadata cuando deba conservarse información compatible.

### D-02. Causa interna tipada de extremo a extremo

Ampliar mínimamente resultados internos/fábrica sin alterar éxito. Ya existen AppMeta.Metadata, WorkflowTerminationDiagnostic, WorkflowTerminationDiagnostics y WorkflowPersistenceFailure; reutilizarlos cuando su contrato sea apto, junto con ErrorCatalog, ErrorDescriptor y ErrorResponseFactory actuales. SCRUM-428 implementó diagnóstico del POST Workflow; comprobar su regresión al conectar las piezas al GET, sin duplicar infraestructura.

Conservar código público, etapa/operación originales, condición comprobada, causa técnica y correlación. El remapeo público no borra el diagnóstico de origen. No clasificar negocio por message, prefijos de excepción o SQL; los wrappers agregan contexto sin reemplazar la etapa fallida.

Revisar, en orden:

1. Frontera: bandera apagada, claims requeridos inválidos y catch inesperado producen diagnóstico seguro, aunque no lleguen al servicio o al logger temporal.
2. Usuario Gestión/radicador: distinguir lo disponible entre ausencia, relación inválida y fallo de lectura. No inventar unicidad si la consulta actual devuelve solo una fila sin acreditarla.
3. Repositorio de política: conservar lectura fallida con Cause, cero registros, ambigüedad y excepción. No reemplazar toda falla por registro ausente.
4. Servicio: conservar estado no activo, conflicto de plantilla/configuración, vínculo de tarea ausente y resultados delegados. Si id_tarea_workflow<=0, no llamar al gateway para simular una búsqueda fallida.
5. Gateway: preservar Denied/ConfigurationIncomplete/UnexpectedFailure y Diagnostic de autorización, cero/múltiples estados, propietario ajeno/inconsistente, estructura y vínculo DA. Reject debe transportar la causa que registra.
6. Resolvedor gestionado y adaptador: conservar estados no Ready, respuesta ausente/ambigua/incompatible/incompleta, aprobación pendiente y destino inválido, sin alterar las condiciones que los producen.
7. Guardas finales: si una resolución declara éxito pero incumple su contrato, diagnosticar WORKFLOW_POLICY_RESULT_INCOMPLETE y el campo requerido ausente mediante descriptores controlados; no emitir éxito parcial.
8. Catches: conservar causa disponible, incluida captura sin excepción propagada; OperationCanceledException conserva cancelación y no se transforma en error técnico público.

Conservar la distinción vigente: WorkflowManagedDestination consulta FindActiveAsync y WorkflowConnectorSelection consulta FindSelectedActiveAsync. No unificar consultas ni relajar selección, respuesta o aprobación para eliminar errores. Comprobar regresión de preview y POST al ampliar proyecciones internas de diagnóstico.

### D-03. Matriz de motivos técnicos

Implementar estas familias como TechnicalCode interno tipado; no reemplazan errors[].Code. Reutilizar equivalentes estables y documentar correspondencias; conservar causas específicas como timeout frente al genérico de dependencia.

| TechnicalCode de referencia | Condición que permite afirmarlo |
|---|---|
| RADICATION_TASK_LINK_MISSING | ID Workflow nulo, cero o inválido en el registro consultado. |
| RADICATION_RECORD_NOT_FOUND | Lectura satisfactoria sin registros. |
| RADICATION_RECORD_NOT_ACTIVE | Registro existente fuera del estado requerido 0. |
| RADICATION_RECORD_AMBIGUOUS | Más de una coincidencia observada. |
| RADICATION_RECORD_READ_FAILED | Resultado fallido o excepción de lectura. |
| RADICATION_POLICY_CONFIGURATION_INVALID | Configuración incompleta, módulo no soportado o conflicto comprobado. Precisar el motivo conocido. |
| WORKFLOW_CONTEXT_INVALID | Contexto requerido incompleto/inválido. |
| WORKFLOW_IDENTITY_UNAVAILABLE | Identidad autorizada no disponible. |
| WORKFLOW_IDENTITY_CONFIGURATION_INVALID | Ambigüedad o estructura inválida comprobada de identidad. |
| WORKFLOW_IDENTITY_READ_FAILED | Fallo técnico en la lectura de identidad. |
| WORKFLOW_TASK_LOOKUP_EMPTY | Cero estados elegibles según la consulta filtrada. |
| WORKFLOW_TASK_LOOKUP_AMBIGUOUS | Más de un estado elegible observado. |
| WORKFLOW_TASK_OWNER_DENIED | Propietario efectivo no autorizado para el actor. |
| WORKFLOW_TASK_OWNER_INCONSISTENT | Propietario no resoluble o asignaciones contradictorias. |
| WORKFLOW_TASK_STRUCTURE_INVALID | IDs/relaciones estructurales inválidos. |
| RADICATION_WORKFLOW_LINK_INVALID | Relación DA/WF no única, ausente o incompatible según evidencia disponible. |
| WORKFLOW_MANAGED_RESPONSE_REQUIRED | Falta la solicitud de respuesta requerida. |
| WORKFLOW_MANAGED_RESPONSE_AMBIGUOUS | Múltiples respuestas candidatas. |
| WORKFLOW_MANAGED_RESPONSE_MISMATCH | Relaciones/contexto de respuesta incompatibles. |
| WORKFLOW_MANAGED_RESPONSE_INCOMPLETE | Incumple completitud realmente exigida por el evaluador. |
| WORKFLOW_MANAGED_APPROVAL_PENDING | Se comprobó una aprobación requerida pendiente. |
| WORKFLOW_MANAGED_DESTINATION_INVALID | Relaciones/datos de destino incompatibles o no disponibles. |
| WORKFLOW_POLICY_RESULT_INCOMPLETE | Resultado Success=true sin campos obligatorios de su modo. |
| WORKFLOW_DEPENDENCY_FAILED | Fallo técnico dependiente, preservando la causa específica conocida. |

Bandera y claims deben tener sus motivos controlados en el catálogo reutilizado; no inventar un error de tarea para representar que el gateway nunca se ejecutó. Estas familias no autorizan a sustituir motivos concretos conocidos por “configuración inválida”.

Ejemplo sintético, con valores técnicos definitivos ajustados al catálogo revisado:

```json
{
  "success": false,
  "message": "<mensaje público existente>",
  "data": null,
  "errors": [{
    "Code": "WORKFLOW_TASK_NOT_ACTIVE",
    "UserMessage": "La tarea asociada no está disponible para continuar."
  }],
  "meta": {
    "Status": "workflow_task_not_active",
    "RequestId": "0EXAMPLE:00000001",
    "ResponseVersion": "1.0",
    "Metadata": {
      "Stage": "workflow.task_link",
      "Operation": "ResolveCompletionPolicy",
      "TechnicalCode": "RADICATION_TASK_LINK_MISSING",
      "TechnicalDetail": "No fue posible preparar la terminación (motivo: el registro de Radicación no tiene una tarea Workflow asociada)."
    }
  }
}
```

El ejemplo omite miembros exteriores existentes para abreviar; no eliminarlos ni cambiar su nulabilidad. El 409 y código público se conservan; el motivo adicional explica la comprobación, sin afirmar que nunca se creó una tarea.

### D-04. Límites de inferencia y seguridad del detalle

Un lookup filtrado vacío no prueba inexistencia, cierre o falta de selección. Emitir WORKFLOW_TASK_LOOKUP_EMPTY como falta de elegibilidad. No buscar asignaciones ajenas para inferir causa; mayor precisión requiere evidencia autorizada y pruebas.

Conservar condiciones del evaluador y actor; no exigir confirmación/campos uniformes por añadir TechnicalCode. TransitionsPreviewUri nula es válida en modo gestionado.

Formatear TechnicalDetail desde descriptores y motivos controlados, sanitizar antes de truncar y respetar límites existentes adecuados. Si no hay causa verificable: “No fue posible consultar la política (motivo: no se dispone de una causa técnica verificable).”, conservando etapa conocida. No fabricar un código del proveedor ni inferirlo por texto.

Excluir de TechnicalDetail/logs excepciones, modelos, configuración, DTOs, SQL, identidades/destinatarios ajenos, IDs sensibles, JWT/tokens, credenciales, conexiones, rutas, stack traces y contenido documental. Conservar campos exitosos autorizados.

### D-05. Correlación única y observabilidad definitiva

Inspeccionar el mecanismo HTTP de correlación existente y resolver un RequestId válido una vez. Reutilizar el TraceIdentifier del host o el contexto ya aprobado, incluido formato con dos puntos. Si es necesario sanear/generar otro ID, hacerlo una sola vez antes de propagarlo; respuesta, message y logs deben coincidir. No agregar confianza automática en headers cliente ni modificar globalmente middleware para esta corrección.

Cambiar la fábrica que actualmente regenera IDs válidos por su regex restrictiva; revisar también éxito y errores tempranos para evitar divergencia entre capas. No resolverlo copiando el ID final al log después de haber emitido correlaciones diferentes.

Ampliar logs estructurados del gateway y cubrir bandera/claims/catches del GET con RequestId, Stage, Operation, ErrorCode, TechnicalCode, TechnicalDetail, MetaStatus, duración y usuarioId cuando resuelto y pertinente. No depender de llegar al gateway; evitar duplicación sin contexto. No sustituir un logger TEMP inexistente.

Conservar diagnóstico Production sin registrar DTOs exitosos con token/destino ni prometer Console React. Inventariar errores de autenticación/enrutamiento previos al controller; conservar sus contratos sin reescribir globalmente 401/404.

### D-06. Contrato exitoso preservado

Probar los tres modos y mantener PolicyVersion, Mode, Action.Key/Label/RequiresConfirmation/ConfirmationMessage, Workflow.TaskId/TokenVersion, NextAction.Operation/CommandUri y demás propiedades vigentes.

WorkflowConnectorSelection conserva TransitionsPreviewUri canónica y el recorrido Ruta/Flujo actual. WorkflowManagedDestination conserva DestinationLabel, PreviewToken, versión y CommandUri calculados por servidor; TransitionsPreviewUri puede ser nula. CloseRadication de módulo 3 sigue sin exigir tarea Workflow. No cambiar los campos funcionales del destino por datos parciales para evitar un error, ni separar modalidad/preparación por esta mejora de diagnóstico.

Conservar selección, marcador, versiones, TTL, lecturas, estado DA, permisos y destinos. GET no crea/repara/asigna/normaliza/cierra ni escribe auditoría transaccional, outbox o notificaciones. Mantener emisión del preview token gestionado existente.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente. Alcance: modificar explícitamente diagnóstico, propagación y correlación del GET de política, manteniendo códigos/status/reglas de negocio. Aplicar [ERR-01 a ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) durante diseño, implementación y pruebas; no migrar otras APIs.

Modificar métodos C# de producción del controller, servicios, gateway/adaptador, fábrica y repositorios afectados para propagar diagnóstico seguro del GET; aplicar las obligaciones LEG-01..08 anteriores.

- ERR-01/02: Publicar en respuesta HTTP diagnóstico sanitizado con Stage, Operation, TechnicalCode y TechnicalDetail disponibles; separar errors[].Code estable, errors[].UserMessage funcional, message y meta.RequestId. El motivo entre paréntesis expresa la condición real, no repite el código público ni inventa información desconocida.
- ERR-03: Preservar causa/cadena entre repositorio, servicio, gateway/adaptador y frontera HTTP, incluso resultado fallido sin excepción (Success=false). Diferenciar error principal de fallos secundarios de rollback/compensación cuando existan en dependencias. No introducir compensaciones o escrituras en el GET.
- ERR-04: Sanitización antes de truncar. Prohibir ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces y datos personales/documentales en respuesta y logs. Preferir descriptores controlados si no se puede garantizar limpieza del proveedor.
- ERR-05: Correlacionar por RequestId respuesta/logs; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. Prohibir tokens, passwords, connection strings, contenido documental y SQL sensible.
- ERR-06: Mantener diagnóstico seguro disponible en Production, visible en Network sin depender de stdout ni Development o páginas de excepción. Console requiere comportamiento frontend y no se promete automáticamente.
- ERR-07: Inspeccionar consumidores, serializadores y resolución de HTTP status; conservar message, códigos/status y campos de éxito. Probar compatibilidad del consumidor y remapeos. Identificar y demostrar cualquier contrato equivalente existente sin duplicarlo.
- ERR-08: Ejecutar pruebas de contrato HTTP serializado, causa conocida/desconocida, resultados fallidos sin excepción, sanitización, correlación, compatibilidad y Production. Una aprobación textual o build no acredita ejecución ni resolución del incidente del estado 271.

Registrar architecture-review.json.apiErrorReview: scope existing_api_errors, reason, ocho requisitos ERR-01..08 con explicación, rutas/hash finales de código/pruebas/resultados, comandos y commits. No aprobar pruebas pendientes. Incluir obligaciones/evidencia en traspasos.

## PRUEBAS OBLIGATORIAS

Establecer baseline y ampliar suites existentes:

```text
Tests/TramiteDiasVencimiento.Tests/RadicationCompletionPolicyTests.cs
Tests/TramiteDiasVencimiento.Tests/RadicationCompletionPolicyRepositoryTests.cs
Tests/TramiteDiasVencimiento.Tests/Radicacion/Terminar/WorkflowTerminationPolicyGatewayTests.cs
Tests/TramiteDiasVencimiento.Tests/Radicacion/Terminar/WorkflowManagedDestinationPolicyResolverTests.cs
Tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowPreviewServiceTests.cs
Tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowManagedDestinationResolverTests.cs
Tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowTerminationErrorHostingTests.cs
```

Localizar además pruebas de autorización, evaluador de respuesta, repositorios y error factory afectadas. Ejecutar prueba focal según impacto con el proyecto/filtro reales; por ejemplo:

```powershell
dotnet test Tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RadicationCompletionPolicy|FullyQualifiedName~WorkflowTerminationPolicyGateway|FullyQualifiedName~WorkflowManagedDestinationPolicyResolver"
```

| Escenario | Evidencia requerida |
|---|---|
| Bandera/claims/validaciones | Rechazo HTTP, motivo seguro y correlación. |
| ID tarea ausente/inválido | 409/WORKFLOW_TASK_NOT_ACTIVE + RADICATION_TASK_LINK_MISSING; no llama gateway. |
| DA ausente/no activo/ambiguo/fallo de lectura | Diagnósticos distintos; contrato público baseline. |
| Estados de identidad | Causa y remapeo conservados, sin datos ajenos. |
| Lookup Workflow cero/múltiple | EMPTY/AMBIGUOUS, sin inferir selección/cierre. |
| Propietario ajeno/inconsistente | Motivos distintos, rechazo intacto. |
| Respuesta/aprobación/destino | Causa real, reglas intactas, sin identidades del destino. |
| Success=true incompleto | Rechazo por modo, campo faltante conocido. |
| Causa desconocida/fallo sin excepción | Sin inventar ni perder la causa disponible. |
| RequestId con dos puntos | Igual en respuesta/message/logs. |
| Textos sensibles/extensos | Sanitización antes de truncar, sin secretos. |
| Éxito manual/gestionado/módulo 3 | Campos vigentes, URI nula válida, sin mutaciones. |
| Consumidor/lectores compartidos | Casing/status compatibles y preview/POST sin regresión. |

### E2E REALES OBLIGATORIOS

Realizar inventario E2E en Tools/e2e-agent y registrar la decision con evidencia antes de crear runner. Revisar `Tools/e2e-agent/test/scrum417RadicationWorkflowPolicy.live.e2e.test.js`, `scrum418ManagedDestinationCompletion.live.e2e.test.js` y `scrum428WorkflowTerminationErrors.live.e2e.test.js`; reutilizar auth/httpClient/fixtures aptos. No alterar documentos reales ni evidencias históricas.

Ejecutar las E2E reales con supervisión del usuario y registrar resultados por escenario; las mutaciones de preparación requieren autorización y aislamiento según las restricciones siguientes.

Ejecutar login/JWT reales y API completa Production desde commits/binario revisados, con DI, servicios, repositorios y proveedor reales. Prohibir claims/servicios/respuestas simulados en E2E; TestServer con dobles solo aporta cobertura complementaria.

Preparar fixtures solo en bases/containers y filas propias aisladas, con conexiones/cuenta/entorno autorizados. GET no muta negocio. Login no autoriza modificar documentos del actor: excluir 271/1070/1071 y datos del diagnóstico. Limpiar solo recursos propios creados por la corrida.

Probar al menos estos recorridos alcanzables con configuración/datos reales:

1. Bandera apagada con JWT válido, registro ausente y registros propios no activos: status baseline y motivo correcto.
2. Módulo 2 con tarea ausente, seleccionable y excluida: distinguir vínculo ausente de lookup vacío sin inferir causas no observadas.
3. Propietario ajeno e identidad incompatible con perfiles/fixtures aislados: rechazo intacto, sin divulgar asignaciones.
4. Gestionado: respuesta ausente/incompleta según regla vigente, aprobación pendiente y destino inválido; causa específica hasta HTTP.
5. Fallo controlado real de datos: diagnóstico/correlación y fallo sin excepción si el motor lo expone. Verificar el punto ejercido.
6. Éxitos Ruta, Flujo, gestionado y módulo 3: contrato, tokens/URI y cero mutaciones comprobadas antes/después.
7. Production: RequestId real, con dos puntos cuando lo emite el host, coincide en HTTP/logs; sin secretos/SQL/datos documentales.

Ramas imposibles con esquema/host real, como duplicidad impedida por clave única o éxito incompleto artificial, requieren pruebas focales/HTTP con dobles identificadas. No falsear producción ni llamarlas E2E: no sustituyen los siete recorridos live. Completar infraestructura aislada o dejar validación pendiente.

Guardar comandos/fecha, configuración segura, commits/binario, HTTP/JSON sanitizado, RequestId/logs, asserts SQL antes/después y limpieza. Validar tokens/etiquetas en memoria y redactarlos al persistir. Sin secretos, conexiones ni DTOs con tokens; no certificar navegador.

No aprobar ni cerrar sin ejecutar/aprobar E2E reales obligatorias. Login/API/Docker/permisos faltantes dejan validación pendiente. Justificación, skip, build, unitarios o prompt-review no sustituyen E2E ni certifican proveedores no ejecutados.

## RESTRICCIONES CRÍTICAS

1. No cambiar códigos/status ni reglas para hacer desaparecer errores. Evolución diagnóstica aditiva.
2. No inferir una tarea inexistente/no seleccionada de un lookup vacío ni inventar causas históricas.
3. No exponer propietarios/destinos ajenos, tokens o modelos internos en TechnicalDetail/logs.
4. No modificar éxito, campos gestionados, URI, TTL, versiones o serialización global.
5. No escribir estado DA/WF, fechas, asignaciones, auditorías de transición, outbox o reparaciones desde el GET.
6. No incorporar BE-13, Prompt 18, parsing React ni etiqueta Ruta/Flujo a este cambio de diagnóstico.
7. No regenerar RequestId entre capas ni usar textos de excepción como códigos de negocio.
8. No duplicar catálogos o exigir una migración general de APIs; preservar la infraestructura compartida apta.

## CRITERIOS DE ACEPTACIÓN

Cada causa comprobada llega a HTTP/logs pese a wrappers/remapeos, con TechnicalCode y TechnicalDetail sanitizado entre paréntesis. Conservar correlación, contrato y tres modos exitosos; sin escrituras, nuevas autorizaciones o consultas invasivas.

Demostrar ERR-01..08, Production, compatibilidad y E2E con código/pruebas, no ejemplos. No declarar reparado el estado271, envío inicial o parser React.

## DOCUMENTACIÓN TÉCNICA Y TRASPASO

Ubicar documentación existente y actualizar su navegación hacia SCRUM-488. Preservar historia de SCRUM-374/417/418/421/428. Crear carpeta propia siguiendo `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`, concretada en `Docs/Radicacion/Terminar/Core/SCRUM-488-diagnostico-errores-politica/`; no acumular cambios nuevos en antecedentes. Si no se encuentra documentación previa, solicitar su ruta antes de duplicarla.

Generar 01-Resumen.md, 03-Cambios-Tecnicos.md, 05-Contratos-Api.md, 06-Documento-Tecnico-Frontend.md, 07-Pruebas.md, 08-Observabilidad.md, 09-Riesgos-Y-Compatibilidad.md y diagramas Mermaid renderizables Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md, Diagramas/04-Clases.md. Los antecedentes pueden usar 02-Cambios-Tecnicos.md / 05-Pruebas.md; enlazarlos con sus nombres reales, sin duplicados vacíos.

Documentar matriz código/HTTP → condición → TechnicalCode/TechnicalDetail → etapa/fuente → prueba. Registrar pérdidas corregidas, compatibilidad, causa desconocida, correlación, sanitización y resultados live/límites. Frontend acredita solo cambios realizados.

Cada traspaso a API/Services/Repository/Models/DTOs incluye [AGENTS del coordinador](../../../../../../AGENTS.md), [ERR-01..08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../Core/REGLA-LEGIBILIDAD-METODOS.md), [DOC-01..08](../../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), este prompt, archivos autorizados, rutas de evidencia y commits revisados. Las obligaciones no se heredan automáticamente en repos hermanos. No publicar ni ejecutar código productivo por crear este documento.

## ENTREGABLE FINAL

Entregar commits/archivos por repo, contrato antes/después, catálogo/propagación, apiErrorReview sustentada, pruebas focales/HTTP/E2E, documentación enlazada y riesgos. No atribuir reparaciones de otros alcances.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-488-radicacion-actualizacion-politica-errore.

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