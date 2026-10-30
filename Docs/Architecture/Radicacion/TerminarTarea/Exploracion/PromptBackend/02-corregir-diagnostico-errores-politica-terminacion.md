# Prompt 02 — Corregir diagnóstico de errores de la política de terminación

Fecha: 2026-10-30. Estado: prompt para implementación posterior; no acredita cambios runtime, reparación histórica ni publicación Jira. Asignar un SCRUM nuevo.

## ROL ESPERADO

Actúa como arquitecto y desarrollador backend senior .NET de Radicación/Workflow. Inspecciona código, consumidores, instrucciones locales y pruebas antes de editar. Corrige la propagación y presentación segura de errores reutilizando catálogos, diagnósticos y repositorios existentes. Conservar cambios ajenos.

## CONTEXTO Y DIAGNÓSTICO

La API de política clasifica la modalidad y prepara la respuesta que consume React. Existen respuestas 409/503 genéricas que no explican la condición detectada: vínculo ausente, consulta sin estado elegible, ambigüedad, propietario incompatible, respuesta incompleta o fallo de dependencia pueden perderse entre capas.

Hallazgos a revalidar contra los commits actuales: repositorio/servicio descartan causas de lectura; el gateway agrupa autorización, cardinalidad, propietario y vínculo; el adaptador gestionado pierde estados no Ready; ResolveWorkflowErrorCode remapea por modo. Guardas y catches devuelven errores genéricos. La fábrica no agrega diagnóstico y su regex rechaza RequestId con dos puntos. El logger TEMP no cubre todos los rechazos. D-02 detalla las correcciones por capa.

El estado histórico 271 tenía id_tarea_workflow=0: vínculo ausente, sin demostrar que nunca se creó una tarea. No es fixture ni dato actual certificado; este cambio no repara su alta.

## OBJETIVO Y ALCANCE

Implementar el diagnóstico seguro de errores de la API existente:

```http
GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion
```

Propagar la condición disponible desde su origen hasta HTTP y logs mediante diagnóstico interno tipado y una proyección pública sanitizada. En errores conservar código público, significado de message, UserMessage, HTTP status y reglas vigentes; añadir Stage, Operation, TechnicalCode y TechnicalDetail en meta.Metadata, o demostrar el contrato equivalente existente.

Formato requerido para TechnicalDetail:

```text
Descripción del fallo (motivo: condición comprobada).
```

Los paréntesis son texto legible, no un protocolo frontend. TechnicalCode identifica la condición de forma estructurada. No sustituirlo por TecnicalDetail ni incluir códigos o detalles internos crudos en UserMessage.

Conservar la respuesta exitosa y su preparación, incluidos destino/token gestionados y URI de transiciones manual. No cambiar reglas de autorización, selección, respuesta, aprobación o terminación para eliminar errores. Una consulta fallida no debe transformarse en política exitosa parcial.

## ANTECEDENTES Y SEPARACIÓN DE ALCANCES

Leer y enlazar:

- [Exploración de errores, fuente de este prompt](../ANALISIS-CONTRATO-ERRORES-POLITICA-TERMINACION-RADICACION.md), en particular matrices 5/6, pérdidas de causa, límites y contrato exitoso.
- [Diagnóstico de política/envío](../DIAGNOSTICO-POLITICA-Y-ENVIO-RADICACION-2026-10-28.md) y [exploración original](../EXPLORACION-TERMINAR-TAREA-RADICACION-ENTRANTE.md).
- [FE-02: parsing JSON](../PromptFront/02-corregir-contrato-json-politica-terminacion-react.md): independiente; mejorar errores backend no corrige el parser de respuestas exitosas.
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

Mantener message, errors[].Code, Type, Message, UserMessage, Field, data nula, meta.Status/ResponseVersion según su semántica y consumidor actuales. El nuevo motivo va en meta.Metadata, no reemplaza mensajes funcionales. Este corte no convierte todos los 404 técnicos en 500 ni cambia 503 a 409/422 por analogía con el Prompt 17. Documentar la deuda semántica conocida y reservar cualquier cambio público de clasificación para un alcance con compatibilidad explícita.

La política global del host conserva PascalCase en AppMeta/DTOs y miembros exteriores existentes en minúscula. No normalizar globalmente el JSON para agregar Metadata. Preservar los campos adicionales ya presentes; no sustituir toda la metadata cuando deba conservarse información compatible.

### D-02. Causa interna tipada de extremo a extremo

Ampliar mínimamente resultados internos/fábrica para transportar diagnóstico, sin duplicar la capa de datos ni alterar el contrato HTTP de éxito. Reutilizar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, diagnósticos de datos y WorkflowTerminationDiagnostics cuando su contrato sea apto; no crear otra infraestructura por cumplir nombres.

Conservar por separado código público, etapa/operación originales, condición comprobada, causa técnica disponible y correlación. El remapeo público por modo no debe borrar el diagnóstico de origen. No analizar cadenas de message, prefijos de excepción o SQL para decidir el código funcional. Los wrappers pueden agregar contexto interno, pero no sustituir la etapa que falló por un éxito o un error genérico posterior.

Revisar, en orden:

1. Frontera: bandera apagada, claims requeridos inválidos y catch inesperado producen diagnóstico seguro, aunque no lleguen al servicio o al logger temporal.
2. Usuario Gestión/radicador: distinguir lo disponible entre ausencia, relación inválida y fallo de lectura. No inventar unicidad si la consulta actual devuelve solo una fila sin acreditarla.
3. Repositorio de política: conservar lectura fallida con Cause, cero registros, ambigüedad y excepción. No reemplazar toda falla por registro ausente.
4. Servicio: conservar estado no activo, conflicto de plantilla/configuración, vínculo de tarea ausente y resultados delegados. Si id_tarea_workflow<=0, no llamar al gateway para simular una búsqueda fallida.
5. Gateway: preservar Denied/ConfigurationIncomplete/UnexpectedFailure y Diagnostic de autorización, cero/múltiples estados, propietario ajeno/inconsistente, estructura y vínculo DA. Reject debe transportar la causa que registra.
6. Resolvedor gestionado y adaptador: conservar estados no Ready, respuesta ausente/ambigua/incompatible/incompleta, aprobación pendiente y destino inválido, sin alterar las condiciones que los producen.
7. Guardas finales: si una resolución declara éxito pero incumple su contrato, diagnosticar WORKFLOW_POLICY_RESULT_INCOMPLETE y el campo requerido ausente mediante descriptores controlados; no emitir éxito parcial.
8. Catches: conservar causa disponible, incluida captura sin excepción propagada; OperationCanceledException conserva cancelación y no se transforma en error técnico público.

No cambiar consultas compartidas para permitir tareas no seleccionadas ni relajar reglas de respuesta/aprobación. Si el GET requiere nuevas proyecciones internas para transportar causa, comprobar regresión de preview y POST que comparten esas fuentes.

### D-03. Matriz de motivos técnicos

Implementar las familias de la exploración como catálogo/resultado tipado interno. Estos identificadores son TechnicalCode, no reemplazos de errors[].Code. Preferir códigos técnicos existentes equivalentes si ya hay contrato estable y documentar la correspondencia; conservar una causa más específica disponible, por ejemplo timeout, sin degradarla al identificador genérico de dependencia.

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

Un lookup vacío con filtros/joins no demuestra que la tarea no exista, esté cerrada o no seleccionada. Publicar WORKFLOW_TASK_LOOKUP_EMPTY con motivo de falta de elegibilidad. No introducir búsquedas amplias adicionales para adivinar una causa o revelar asignaciones ajenas; una precisión mayor requiere evidencia autorizada explícita y pruebas, no conocimiento del fixture.

La completitud/aprobación gestionada depende del evaluador y del contexto del actor. Mantener sus condiciones actuales: no exigir confirmación o los mismos campos a todos por introducir un nuevo código técnico. Que TransitionsPreviewUri esté ausente en modo gestionado es válido y no produce resultado incompleto.

Formatear TechnicalDetail desde descriptores y motivos controlados, sanitizar antes de truncar y respetar límites existentes adecuados. Si no hay causa verificable: “No fue posible consultar la política (motivo: no se dispone de una causa técnica verificable).”, conservando etapa conocida. No fabricar un código del proveedor ni inferirlo por texto.

No volcar exceptions, modelos internos, configuración, DTO completo, SQL ni respuesta gestionada dentro de paréntesis. Excluir propietarios/destinatarios ajenos, nombres, IDs sensibles, JWT, preview tokens, credenciales, conexiones, rutas, stack traces y datos documentales de errores/logs. Esta restricción no elimina los campos funcionales autorizados de una respuesta exitosa.

### D-05. Correlación única y observabilidad definitiva

Inspeccionar el mecanismo HTTP de correlación existente y resolver un RequestId válido una vez. Reutilizar el TraceIdentifier del host o el contexto ya aprobado, incluido formato con dos puntos. Si es necesario sanear/generar otro ID, hacerlo una sola vez antes de propagarlo; respuesta, message y logs deben coincidir. No agregar confianza automática en headers cliente ni modificar globalmente middleware para esta corrección.

Cambiar la fábrica que actualmente regenera IDs válidos por su regex restrictiva; revisar también éxito y errores tempranos para evitar divergencia entre capas. No resolverlo copiando el ID final al log después de haber emitido correlaciones diferentes.

Reemplazar el logger TEMP por observabilidad estructurada definitiva del GET: RequestId, Stage, Operation, ErrorCode, TechnicalCode, TechnicalDetail, MetaStatus, duración y usuarioId del actor cuando esté resuelto y sea pertinente. El rechazo por bandera/claims y los catches deben quedar cubiertos; no depender de pasar por la línea posterior al servicio. Evitar logs redundantes sin etapa ni contexto; se admite el trazado correlacionado por capas.

Conservar diagnosticabilidad Production y no registrar el DTO completo en éxito: contiene token y etiqueta del destino. No prometas Console en React por agregar logs backend. El servidor puede emitir errores de autenticación/enrutamiento antes del controller; inventariarlos y conservar su contrato actual, sin reescribir globalmente 401/404 del host para aparentar cobertura de esta factoría.

### D-06. Contrato exitoso preservado

Probar los tres modos y mantener PolicyVersion, Mode, Action.Key/Label/RequiresConfirmation/ConfirmationMessage, Workflow.TaskId/TokenVersion, NextAction.Operation/CommandUri y demás propiedades vigentes.

WorkflowConnectorSelection conserva TransitionsPreviewUri canónica y el recorrido Ruta/Flujo actual. WorkflowManagedDestination conserva DestinationLabel, PreviewToken, versión y CommandUri calculados por servidor; TransitionsPreviewUri puede ser nula. CloseRadication de módulo 3 sigue sin exigir tarea Workflow. No cambiar los campos funcionales del destino por datos parciales para evitar un error, ni separar modalidad/preparación por esta mejora de diagnóstico.

No cambiar selección, marcador, versiones, TTL de token, lecturas canónicas, estado DA, permisos o destinos. GET sigue sin mutaciones de negocio: ni alta, reparación, asignación, normalización, cierre, auditoría transaccional de éxito, outbox ni notificaciones de terminación. La emisión del preview token gestionado existente se conserva.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente. Alcance: modificar explícitamente diagnóstico, propagación y correlación del GET de política, manteniendo códigos/status/reglas de negocio. Aplicar [ERR-01 a ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) durante diseño, implementación y pruebas; no migrar otras APIs.

- ERR-01/02: Publicar en respuesta HTTP diagnóstico sanitizado con Stage, Operation, TechnicalCode y TechnicalDetail disponibles; separar errors[].Code estable, errors[].UserMessage funcional, message y meta.RequestId. El motivo entre paréntesis expresa la condición real, no repite el código público ni inventa información desconocida.
- ERR-03: Preservar causa/cadena entre repositorio, servicio, gateway/adaptador y frontera HTTP, incluso resultado fallido sin excepción (Success=false). Diferenciar error principal de fallos secundarios de rollback/compensación cuando existan en dependencias. No introducir compensaciones o escrituras en el GET.
- ERR-04: Sanitización antes de truncar. Prohibir ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces y datos personales/documentales en respuesta y logs. Preferir descriptores controlados si no se puede garantizar limpieza del proveedor.
- ERR-05: Correlacionar por RequestId respuesta/logs; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. Prohibir tokens, passwords, connection strings, contenido documental y SQL sensible.
- ERR-06: Mantener diagnóstico seguro disponible en Production, visible en Network sin depender de stdout ni Development o páginas de excepción. Console requiere comportamiento frontend y no se promete automáticamente.
- ERR-07: Inspeccionar consumidores, serializadores y resolución de HTTP status; conservar message, códigos/status y campos de éxito. Probar compatibilidad del consumidor y remapeos. Identificar y demostrar cualquier contrato equivalente existente sin duplicarlo.
- ERR-08: Ejecutar pruebas de contrato HTTP serializado, causa conocida/desconocida, resultados fallidos sin excepción, sanitización, correlación, compatibilidad y Production. Una aprobación textual o build no acredita ejecución ni resolución del incidente del estado 271.

Registrar architecture-review.json.apiErrorReview con scope existing_api_errors, reason y ocho requisitos ERR-01..08, explicación de comportamiento observado, referencias/hash finales de código/pruebas/resultados, comandos ejecutados y commits revisados. No marcar passed con pruebas pendientes. Los traspasos a repos hermanos incluyen estas obligaciones y rutas de evidencia.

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

Realizar inventario E2E en Tools/e2e-agent y registrar la decisión antes de crear runner. Revisar `Tools/e2e-agent/test/scrum417RadicationWorkflowPolicy.live.e2e.test.js`, `scrum418ManagedDestinationCompletion.live.e2e.test.js` y `scrum428WorkflowTerminationErrors.live.e2e.test.js` como antecedentes, reutilizando auth/httpClient/fixtures aptos. No ejecutar variantes que alteren documentos reales ni sobrescribir evidencias históricas.

Ejecutar login real, JWT real, API completa desde commits/binario revisados, DI/servicios/repositorios reales y proveedor real, con host Production para diagnóstico. No simular claims, servicios, repositorios ni respuestas HTTP. TestServer con autenticación/servicios simulados es complementario, no satisface el E2E real.

Mutaciones de preparación de fixtures solo en bases/containers y filas propias aisladas, con conexiones verificadas y cuenta/entorno autorizados. Las llamadas GET bajo prueba no deben mutar negocio. La cuenta de login no autoriza modificar sus documentos; no usar 271, 1070, 1071 u otros datos del diagnóstico. Limpiar únicamente recursos creados por la ejecución.

Probar al menos estos recorridos alcanzables con configuración/datos reales:

1. Bandera apagada con JWT válido, registro ausente y registros propios no activos: status baseline y motivo correcto.
2. Módulo 2 con tarea ausente, seleccionable y excluida: distinguir vínculo ausente de lookup vacío sin inferir causas no observadas.
3. Propietario ajeno e identidad incompatible con perfiles/fixtures aislados: rechazo intacto, sin divulgar asignaciones.
4. Gestionado: respuesta ausente/incompleta según regla vigente, aprobación pendiente y destino inválido; causa específica hasta HTTP.
5. Fallo controlado real de datos: diagnóstico/correlación y fallo sin excepción si el motor lo expone. Verificar el punto ejercido.
6. Éxitos Ruta, Flujo, gestionado y módulo 3: contrato, tokens/URI y cero mutaciones comprobadas antes/después.
7. Production: RequestId real, con dos puntos cuando lo emite el host, coincide en HTTP/logs; sin secretos/SQL/datos documentales.

Las ramas internas no provocables con el esquema/host real, por ejemplo una duplicidad impedida por una clave única o una resolución exitosa artificialmente incompleta, se verifican mediante pruebas focales/HTTP con dobles y se identifican como tales. No falsear el esquema de producción ni llamar E2E real a un mock; esa cobertura no exime los siete recorridos live anteriores. Si un fallo no puede ejercerse con el runner actual, completar el fixture/infraestructura aislada o dejar la validación pendiente.

Guardar comandos, fecha, configuración segura, versiones/commits/binario, status/JSON sanitizado, RequestId/logs, consultas/asserts antes/después y limpieza. Redactar tokens/etiquetas personales al persistir evidencia, validándolos en memoria. Sin credenciales, conexiones ni DTOs completos con tokens; no atribuir prueba de navegador a este E2E de API.

No aprobar la implementación ni declarar completo el SCRUM sin ejecutar/aprobar los E2E reales obligatorios. Falta de login, API, Docker o permisos deja precondiciones pendientes: una justificación, skip, build, unitario o PASS de prompt-review no reemplaza su ejecución. Proveedores no ejecutados no quedan certificados.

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

Cada causa comprobada cubierta llega a HTTP y logs sin perderse por wrappers/remapeos; TechnicalCode es estructurado y TechnicalDetail contiene motivo sanitizado entre paréntesis. Se conserva correlación única y contrato anterior, incluidos los tres modos exitosos y sus campos. No hay escrituras de negocio ni nuevas autorizaciones/consultas invasivas.

Revisión de código y pruebas demuestra ERR-01..08 en Production, compatibilidad y E2E reales. Una matriz de campos o ejemplos JSON no acredita cumplimiento. No declarar solucionados el alta incompleta del estado 271, el envío inicial o el parser React.

## DOCUMENTACIÓN TÉCNICA Y TRASPASO

Ubicar documentación existente y actualizar documentación existente de navegación con referencias al nuevo SCRUM. Preservar historia de SCRUM-374/417/418/421 y crear carpeta propia siguiendo `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`, concretada en `Docs/Radicacion/Terminar/Core/SCRUM-[ID]-diagnostico-errores-politica/`, con ID real antes de implementar.

Generar 01-Resumen.md, 03-Cambios-Tecnicos.md, 05-Contratos-Api.md, 06-Documento-Tecnico-Frontend.md, 07-Pruebas.md, 08-Observabilidad.md, 09-Riesgos-Y-Compatibilidad.md y diagramas Mermaid renderizables Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md, Diagramas/04-Clases.md. Los antecedentes pueden usar 02-Cambios-Tecnicos.md / 05-Pruebas.md; enlazarlos con sus nombres reales, sin duplicados vacíos.

Documentar matriz código público/HTTP -> condición -> TechnicalCode/TechnicalDetail -> etapa/fuente -> prueba/evidencia; puntos de pérdida corregidos; compatibilidad exitosa y fallida; motivos conocidos/desconocidos; formato de correlación, límites y sanitización; comando/resultado live y limitaciones. Frontend documenta compatibilidad, sin atribuir cambios no realizados.

Cada traspaso a API/Services/Repository/Models/DTOs incluye [AGENTS del coordinador](../../../../../../AGENTS.md), [ERR-01..08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), este prompt, archivos autorizados, rutas de evidencia y commits revisados. Las obligaciones no se heredan automáticamente en repos hermanos. No publicar ni ejecutar código productivo por crear este documento.

## ENTREGABLE FINAL

Entregar commits/archivos por repo, contrato antes/después, catálogo y propagación de causa, revisión apiErrorReview sustentada, resultados focales/HTTP/E2E con evidencia, documentación propia enlazada y riesgos pendientes. No atribuir implementación o reparación de otros alcances a esta mejora de diagnóstico.
