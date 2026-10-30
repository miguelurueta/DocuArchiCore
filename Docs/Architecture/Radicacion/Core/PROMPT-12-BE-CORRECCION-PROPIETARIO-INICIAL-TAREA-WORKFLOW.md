# PROMPT 12 — Corrección del propietario inicial de la tarea Workflow en Radicación Entrante

Fecha de elaboración: 2026-10-29.  
Estado: prompt de implementación; no constituye una corrección ejecutada ni evidencia de cumplimiento runtime.  
SCRUM de implementación: asignar el identificador real del nuevo cambio; no reutilizar el de los antecedentes.

## ROL ESPERADO

Actúa como arquitecto y desarrollador backend senior .NET especializado en Radicación, Workflow, migración funcional de VB/WebForms, identidad autenticada, Dapper, contratos HTTP compatibles y pruebas de regresión.

Implementa una corrección focal sobre el alta existente de Radicación Entrante:

```http
POST /api/radicacion/registrar-entrante
```

Conserva la ruta, el request y la respuesta pública existentes, incluido el query string compatible `tipoModuloRadicacion`. Inspecciona primero código, consumidores, configuración y pruebas reales. Reutiliza los mecanismos existentes de identidad, lectura y persistencia; no crees una API paralela ni traslades la decisión de propietario al frontend.

## CONTEXTO Y PROBLEMA COMPROBADO

El alta maneja dos roles funcionales distintos:

| Rol | Fuente autoritativa | Responsabilidad |
|---|---|---|
| Actor que radica | Usuario de Gestión autenticado y relaciones persistidas verificadas por backend. | Originar la operación, identificar al radicador y ser el propietario de la actividad inicial de Radicación en Workflow. |
| Destinatario de gestión | Destinatario seleccionado y validado por el servidor. | Recibir la gestión posterior y conservar su responsabilidad en la solicitud de respuesta según el contrato vigente. |

El código revisado obtiene correctamente el radicador desde el actor, pero resuelve al usuario Workflow inicial desde el destinatario:

```text
usuarioid autenticado
  -> idUsuarioGestion
  -> Relacion_Id_Usuario_Radicacion
  -> propietario del registro de Radicación

requestCanonico.Destinatario.id_Remit_Dest_Int
  -> remit_dest_interno.Relacion_Workflow
  -> usuario_workflow.idU_suario
  -> grupo del destinatario
  -> actividad del grupo del destinatario
  -> propietario y actividad inicial de la tarea Workflow
```

La desviación está en `RegistrarRadicacionEntranteService.ValidarUsuarioWorkflowInternoAsync`, que consulta al destinatario, y en el uso posterior de ese resultado para resolver grupo/actividad y llamar a `RegistrarTareaWorkflowAsync`.

El repositorio recibe `idUsuarioWorkflow` y lo escribe como `estados_tarea_workflow.Id_Usuario`. No decide qué identidad debe ser propietaria. Cambiar solamente el repositorio o relajar la autorización posterior no corrige la selección del actor en el alta.

### Caso de diagnóstico: tarea 1071 / estado de Radicación 255

Resultados registrados durante la revisión del 2026-10-29 mediante consultas `SELECT` a las conexiones locales configuradas. Son una fotografía de esa revisión; no se deben tratar como datos inmutables, fixtures de prueba ni una instrucción de reparación.

| Dato | Actor: `luz.aguilera` | Destinatario: `carolina.cruz` |
|---|---:|---:|
| ID Gestión | 141 | 136 |
| ID Workflow | 137 | 139 |
| Grupo Workflow | 44 | 63 |
| Ruta del usuario Workflow | 9 | 9 |
| Actividad relacionada al grupo | 91 | 116 |
| Relación de usuario radicador en Gestión | 27 | 30 |

La tarea 1071 tenía un único estado consultado, ID 2742, con `Id_Usuario = 139`, `Id_Actividad = 116`, ruta 9, flujo 19, actividad de flujo 91 y `ID_USUARIO_WORKFLOW_FLUJO_TRABAJO = 0`. Estaba abierta, con selección inicial informada y marcador de Radicación cero.

El estado de Radicación 255, radicado `2600466700080`, tenía `id_usuario_radicado = 27`, estado 0 y vínculo a la tarea 1071. La respuesta 735 tenía `ID_REMIT_DEST_INT = 136`; esa cuenta de Gestión tiene `Relacion_Workflow = 139`.

Estos datos son consistentes con la selección del destinatario en el código actual. No se capturó el JWT ni la traza original del alta y no se certificó el binario que creó históricamente la fila. No atribuyas un escritor/despliegue concreto sin evidencia adicional.

Mantén separado este caso de la tarea 968 / estado 223 y de la tarea 1070 / estado 254. El problema de selección previa de 1070 no explica por sí mismo el propietario 139 de 1071.

## OBJETIVO

Cuando el alta de Radicación deba crear una tarea Workflow inicial, resolver en backend su usuario propietario, grupo y actividad desde el actor autenticado, manteniendo separado al destinatario de gestión.

Resultado requerido para datos de prueba equivalentes al caso observado:

```text
Actor Gestión A -> Workflow A -> grupo A -> actividad inicial A
  -> nueva tarea inicial perteneciente a A

Destinatario Gestión B -> responsabilidad/destino de gestión B
  -> permanece B en los registros donde corresponde al destinatario
```

Los números 141, 137, 44, 91, 136, 139, 63 y 116 son evidencia del caso, nunca constantes de implementación. No deben incorporarse como reglas ni excepciones por login, plantilla, tarea o ambiente.

## ALCANCE

Incluye:

1. La resolución del actor Workflow en `RegistrarRadicacionEntranteService` y su integración con la creación de la tarea inicial.
2. La validación de las relaciones Gestión/Workflow, grupo, actividad y ruta aplicables al actor antes de las escrituras del alta.
3. La revisión de coherencia con la configuración de flujo inicial, incluido el usuario específico de flujo cuando esté informado.
4. La preservación del destinatario y del responsable de respuesta, del radicador, de la configuración canónica y de los contratos existentes.
5. Los ajustes mínimos a repositorios o DI que se demuestren necesarios para reutilizar una resolución segura de identidad.
6. El tratamiento compatible y diagnosticable de los fallos introducidos o afectados por esta resolución, con pruebas HTTP y evidencia ERR-01 a ERR-08.
7. Pruebas unitarias, de integración y de regresión del recorrido afectado, con datos aislados.

No incluye reasignar tareas existentes, corregir datos productivos, implementar el envío posterior ni rediseñar el motor de terminación.

## ANTECEDENTES Y TRAZABILIDAD OBLIGATORIA

Leer y enlazar en la documentación del nuevo SCRUM:

| Antecedente | Uso en esta corrección |
|---|---|
| [SCRUM-92 — Integración Backend](../../../Radicacion/Tramite/SCRUM-92-Integracion-Backend.md) | Resolución histórica del usuario Workflow interno. El `git blame` revisado ubica la consulta por destinatario en el commit de Services `c8877ee` (`SCRUM-92 actualizar preregistro workflow`). |
| [SCRUM-93 — Integración Backend](../../../Radicacion/Tramite/SCRUM-93-Integracion-Backend.md) | Resolución de la actividad relacionada al grupo del usuario Workflow. |
| [SCRUM-95 — Integración Backend](../../../Radicacion/Tramite/SCRUM-95-Integracion-Backend.md) | Evolución histórica de la decisión por tipo de envío. Su descripción no sustituye el código actual ni la regla vigente de módulos 2 y 3. |
| [SCRUM-98 — Integración Backend](../../../Radicacion/Tramite/SCRUM-98-Integracion-Backend.md) | Integración de `RegistrarTareaWorkflowAsync`, sus argumentos y reutilización de tareas existentes. |
| [SCRUM-329 — Fuente del tipo de módulo](BE-06-fuente-tipo-modulo-envio-radicacion/01-Resumen.md) | Conservación de la configuración canónica del backend. |
| [PROMPT-11 — Tomar pendiente, módulos 2 y 3](PROMPT-11-BE-CORRECCION-TOMAR-PENDIENTE-MODULOS-2-Y-3.md) | Delimitación con el caso de uso de tomar pendiente y su recuperación de tarea ausente. |
| [Exploración de Terminar Tarea, sección 15](../TerminarTarea/Exploracion/EXPLORACION-TERMINAR-TAREA-RADICACION-ENTRANTE.md#15-diagnóstico-de-identidad-y-propietario-de-la-tarea-968) | Antecedente del desacoplamiento entre actor inicial y destinatario; corresponde a otro caso de datos. |
| [Diagnóstico de política y envío](../TerminarTarea/Exploracion/DIAGNOSTICO-POLITICA-Y-ENVIO-RADICACION-2026-10-28.md) | Diferencia entre clasificación, selección y ejecución; restricciones para evitar regresiones de Workflow. |

Consulta también los contratos y pruebas de los SCRUM de política y envío ya implementados, especialmente SCRUM-417, SCRUM-418 y SCRUM-421. No describas como pendientes componentes que ya estén implementados en el checkout revisado.

Las referencias históricas registran decisiones de su momento. Si contradicen el comportamiento requerido actual, explica la diferencia en el nuevo SCRUM; no reescribas sus evidencias ni acumules la corrección en sus carpetas.

## EVIDENCIA LEGACY OBLIGATORIA

Revisar en modo de solo lectura:

```text
D:/imagenesda/DocuachiNet/DocuArchiNet/
  radicador/Class_ra_rad_estados_modulo_radicacion.vb
  workflow/ClassWorkflow.vb
```

En `Asignar_radicado`, la llamada a `Registra_flujo_documento`, alrededor de las líneas 1475-1482 del archivo revisado, entrega como usuario y actividad iniciales:

```vb
HttpContext.Current.Session.Item("Id_actividad_Workflow")
HttpContext.Current.Session.Item("Id_Usuario_Workflow")
```

Verificar el origen de esos valores de sesión y distinguirlos del destinatario y del usuario específico de flujo. No deducir toda la política funcional únicamente del nombre de las variables.

Documentar cómo se separan creación inicial y envío posterior. La paridad funcional no autoriza copiar `Session`, WebForms, SQL concatenado ni acceso legacy dentro de la solución moderna.

## RUTAS CANÓNICAS A REVISAR

Las rutas siguientes se resuelven desde el coordinador `DocuArchiCore`, salvo las rutas del frontend y legado indicadas expresamente. Comprobar su existencia y registrar los commits reales revisados antes de editar.

```text
../DocuArchi.Api/
  Controllers/Radicacion/Tramite/RadicacionController.cs

../MiApp.Services/
  Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs
  Service/Radicacion/Tramite/TomarRadicadoPendienteService.cs
  Service/Workflow/Terminar/WorkflowPreviewAuthorizationService.cs
  Service/Radicacion/Terminar/WorkflowTerminationPolicyGateway.cs

../MiApp.Repository/
  Repositorio/GestorDocumental/usuario/RemitDestInternoR.cs
  Repositorio/Workflow/Usuario/UsuarioWorkflowR.cs
  Repositorio/Workflow/Grupo/GruposWorkflowR.cs
  Repositorio/Workflow/Flujo/SolicitaDatosActividadInicioFlujoRepository.cs
  Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs
  Repositorio/Workflow/RutaTrabajo/RegistroRadicadoTareaWorkflowRepository.cs
  Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs
  Repositorio/Radicador/Tramite/RegistroSolicitudRespuestaBuilder.cs

tests/TramiteDiasVencimiento.Tests/
  RegistrarRadicacionEntranteServiceTests.cs
  RegistrarRadicacionEntranteRepositoryTransactionTests.cs
  RegistroRadicadoTareaWorkflowRepositoryTests.cs
  RegistroRadicadoTareaWorkflowRepositoryIntegrationTests.cs
  TomarRadicadoPendienteWorkflowProvisionerTests.cs
  Radicacion/Terminar/WorkflowTerminationPolicyGatewayTests.cs

D:/imagenesda/React/DocuArchiCore.react/
  src/modules/radicacion/adapters/radicacionRegistroRequest.mapper.ts
```

Inspeccionar además las interfaces, modelos y registros DI efectivos de estas dependencias, el servicio de usuario actual, el catálogo de errores y la configuración de serialización del host público. El frontend se revisa como consumidor; este prompt no requiere rediseñarlo.

### Convenciones de arquitectura para los archivos afectados

El patrón general de frontera es `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`; aquí corresponde al archivo existente `DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionController.cs`. El patrón de servicio es `MiApp.Services/Service/<Dominio>/<Componente>/`; aquí corresponde a `MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs`. Son ubicaciones existentes, no instrucciones para generar componentes sustitutos.

Conservar `[ApiController]`, `[Authorize]` y `AppResponses<T>` en la frontera existente. El controller debe delegar a service/use case: no SQL ni acceso directo a repositorios en el controller. Verificar Swagger/OpenAPI del endpoint para request, response y códigos HTTP; actualizar únicamente las descripciones de los errores afectados cuando corresponda, sin alterar la ruta ni generar otro controller.

Para consultas nuevas estrictamente necesarias, reutilizar `DapperCrudEngine` y `QueryOptions` conforme a los repositorios actuales. Conservar el Dapper parametrizado y el contexto transaccional del INSERT existente; este requisito no ordena migrarlo ni incorporar otro ORM.

Para los errores afectados, identificar y reutilizar el patrón `ErrorCatalog`, `ErrorDescriptor` y `ErrorResponseFactory` del módulo, o documentar el mecanismo existente equivalente y probar su contrato. No crear otra infraestructura transversal o migrar todo el módulo para satisfacer nombres de clases.

Si se necesita ampliar DI, seguir el patrón modular `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`. Revisar los registros actuales y `RadicacionServiceCollectionExtensions.cs` / `WorkflowTerminarServiceCollectionExtensions.cs` antes de elegir la extensión responsable. En `Program.cs`, conservar solo la llamada de alto nivel correspondiente, cuyo patrón es `builder.Services.Add<Modulo>(builder.Configuration)`; no agregar allí registros individuales ni trasladar registros ajenos al cambio. Los marcadores `<Dominio>`, `<Componente>` y `<Modulo>` describen la convención y deben resolverse a nombres reales.

## DECISIONES CERRADAS

1. La autoridad del actor es la autenticación validada por el servidor. `usuarioid` representa al usuario de Gestión; no es directamente un ID Workflow ni un ID radicador.
2. El radicador se obtiene de su relación persistida, conservando las validaciones actuales.
3. El propietario inicial se resuelve desde la identidad Workflow del actor; no desde `Destinatario`, el responsable de respuesta o la plantilla de gestión.
4. Grupo y actividad inicial deben corresponder a esa identidad y ser coherentes con la ruta y el contexto de la nueva tarea.
5. El destinatario conserva su función y no se reemplaza por el actor en el request canónico ni en la solicitud de respuesta.
6. La resolución de identidad debe ser única y consistente. Compartir un ID radicador no autoriza escoger otra cuenta de Gestión o Workflow.
7. Si no existe una identidad o configuración válida del actor, rechazar antes de las escrituras; no usar al destinatario como fallback.
8. Módulo 2 conserva la creación o reutilización de tarea conforme al comportamiento vigente. Módulo 3 no debe incorporar creación ni nuevas exigencias Workflow por esta corrección.
9. La decisión por tipo de envío sigue siendo canónica del backend; no se sustituye por `tipoModuloRadicacion` enviado desde React.
10. Se mantienen los controles de propietario del gateway, preview y POST de terminación.
11. El cambio afecta las nuevas altas. Reutilizar una tarea existente no autoriza reasignarla ni crear otra para superar una inconsistencia.
12. No se cambia el límite transaccional del alta ni se promete atomicidad DA/Workflow que el código y la topología no demuestren.

## CAMBIOS REQUERIDOS

### 1. Inventariar el recorrido real antes de modificar

Trazar desde el controller hasta el INSERT de la tarea y registrar para cada dato su fuente, transformaciones y consumidor: actor Gestión, radicador, destinatario Gestión, propietario Workflow, grupo, actividad, ruta, flujo, actividad de flujo y usuario específico de flujo.

Identificar las escrituras que ocurren antes de crear Workflow y las validaciones que ya pueden ejecutarse previamente. No limitar la revisión a cambiar un argumento en la línea del INSERT.

Revisar el contrato serializado actual, los consumidores React y los catálogos de errores antes de diseñar cambios observables. No tratar como especificación funcional definitiva una prueba que replica la selección equivocada del destinatario.

### 2. Resolver una identidad Workflow única del actor

Reutilizar la estructura de Gestión que el servicio ya consulta con `idUsuarioGestion` y el mecanismo canónico de resolución por Gestión usado por la autorización Workflow, cuando sea apropiado. Evitar consultas duplicadas y no introducir otro resolvedor incompatible con los existentes.

La solución debe comprobar:

- ID de Gestión positivo y coherente con la autenticación validada por el controller.
- Relación del actor hacia Workflow positiva cuando el módulo requiera crear la tarea.
- Existencia de una única identidad Workflow relacionada con ese actor y coherencia entre `remit_dest_interno.Relacion_Workflow` y `usuario_workflow.Relacion_Gestion`.
- Coincidencia de la identidad resuelta con los identificadores usados por la autorización existente de Workflow.
- Estado habilitado de la cuenta conforme a los campos y reglas reales del sistema; no inventar columnas ni asumir que un ID positivo demuestra habilitación.
- Rechazo de relaciones inexistentes, cruzadas o ambiguas. Una lectura por clave con `Limit = 1` no demuestra unicidad por `Relacion_Gestion`.

Usar el alias Workflow validado del contexto del servidor. No aceptar usuario, alias, grupo o actividad autoritativos desde body, query o encabezados funcionales.

El resultado debe tener nombres que expresen su rol, por ejemplo usuario Workflow del actor. Cambiar nombres internos y firmas privadas solo en la medida necesaria para evitar volver a confundirlo con el destinatario. No crear DTOs públicos para transportar esta decisión.

### 3. Resolver grupo, actividad y ruta del actor antes de escribir

Obtener el grupo a partir de la identidad del actor y la actividad desde la configuración persistida de ese grupo. Validar existencia, habilitación y relaciones aplicables utilizando repositorios y reglas existentes.

La ruta configurada para el trámite y la ruta efectiva de la tarea deben seguir el mecanismo canónico actual. Verificar que admiten al usuario/grupo/actividad iniciales; no reemplazar silenciosamente la ruta configurada por la del actor para forzar compatibilidad.

Si hay conflicto de configuración, devolver un error controlado antes del repositorio de alta. No mezclar usuario del actor con actividad del destinatario ni conservar un grupo resuelto para otra identidad.

### 4. Distinguir propietario inicial y usuario específico de flujo

En el código revisado hay dos argumentos diferentes:

```text
idUsuarioWorkflow
  -> estados_tarea_workflow.Id_Usuario

actividadInicioFlujo.IdUsuarioWorkflowFlujoTrabajo
  -> estados_tarea_workflow.ID_USUARIO_WORKFLOW_FLUJO_TRABAJO
```

El segundo procede de la configuración inicial del flujo consultada por `SolicitaDatosActividadInicioFlujoRepository`; no es el origen del 139 en el caso 1071, donde vale cero.

Inspeccionar la semántica de los identificadores de actividad y actividad de flujo en lectura, registro y autorización. No asumir que IDs de tablas diferentes se pueden intercambiar o comparar solo porque ambos son positivos.

Definir y probar las combinaciones que permiten crear una tarea inicial coherente con el actor. Si el usuario específico de flujo es cero, conservar la semántica existente. Si está informado, comprobar que la configuración resultante es compatible con las reglas actuales de propietario efectivo.

No copiar el actor sobre ese campo ni borrar su valor para superar el gateway. Si la configuración prescribe un propietario diferente que contradice el origen de Radicación y no existe un mecanismo soportado para distinguir fases, rechazar la configuración antes de escribir y documentar la limitación; no inventar un cambio global del modelo de propietarios.

### 5. Integrar los parámetros correctos en la creación inicial

Entregar a `RegistrarTareaWorkflowAsync`:

| Parámetro | Fuente requerida |
|---|---|
| `idUsuarioWorkflow` | Identidad Workflow validada del actor autenticado. |
| `idActividadWorkflow` | Actividad inicial coherente obtenida del grupo de ese actor. |
| `idRuta`, `nombreRuta` | Resolución canónica backend del trámite y sus validaciones de compatibilidad. |
| `idFlujoTrabajo` | Configuración canónica backend existente. |
| Actividad y usuario específico de flujo | Configuración inicial validada conforme a su semántica real. |
| Gabinete, relaciones y demás argumentos | Fuentes actuales del servidor, conservadas salvo incompatibilidad demostrada dentro del alcance. |

El repositorio debe continuar guardando la identidad autorizada que recibe. Mantener parametrización y límites transaccionales existentes. Solo modificarlo si una validación o contrato interno necesario no puede resolverse en la orquestación; justificar cada cambio.

No alterar `FECHA_SELECCION`, duración inicial, marcador de Radicación, eventos ni estados como parte de una reparación indirecta del propietario. Conservar la preparación actual y verificarla en regresión.

### 6. Preservar destinatario, respuesta y radicador

Conservar `requestCanonico.Destinatario` y sus validaciones funcionales. Puede seguir consultándose al destinatario para comprobar o preparar su responsabilidad; esa consulta no debe decidir al propietario de la tarea inicial.

Verificar que `RegistroSolicitudRespuestaBuilder` continúa obteniendo `ID_REMIT_DEST_INT` del destinatario y que los registros de respuesta, auditoría y campos documentales conservan sus fuentes correctas.

El actor no debe sobrescribir al responsable de respuesta; el destinatario no debe sobrescribir al radicador ni a la identidad autenticada. Revisar que el cambio no altere otros campos de auditoría sin una necesidad demostrada y documentada.

### 7. Conservar los límites con pendientes y terminación

Revisar `TomarRadicadoPendienteWorkflowProvisioner` como referencia de resolución del actor y como consumidor del repositorio común. No cambiar la política de toma ni provocar reasignación de tareas ya existentes.

Conservar los controles de `WorkflowTerminationPolicyGateway`, `WorkflowPreviewAuthorizationService`, preview y preparación del POST. Probar que un tercero sigue siendo rechazado.

La corrección del alta debe eliminar la incompatibilidad de propietario para nuevas tareas coherentes. No garantiza por sí sola que todo envío posterior sea ejecutable: selección, respuesta, aprobaciones, conectores, tokens y topología mantienen sus validaciones propias.

## FLUJO FUNCIONAL RESULTANTE

```text
autenticación y claims validados
  -> resolver actor Gestión y radicador
  -> canonicalizar request sin sustituir destinatario
  -> resolver configuración del trámite y tipo de envío backend
  -> ejecutar validaciones vigentes de plantilla, campos y destinatario

     módulo con creación Workflow inicial
       -> resolver identidad única Workflow del actor
       -> validar grupo, actividad y ruta
       -> validar coherencia con el contexto inicial de flujo
       -> completar validaciones antes de las escrituras
       -> registrar Radicación por el recorrido existente
       -> reutilizar tarea cuando corresponda, sin reasignarla
       -> si no existe tarea, crearla con usuario y actividad del actor
       -> persistir vínculos por los mecanismos actuales

     módulo 3 / modalidad sin creación Workflow
       -> conservar su comportamiento de Radicación
       -> no agregar requisitos ni creación Workflow por este cambio

  -> responder mediante el contrato público actual
```

Revisar el orden real de consultas y escrituras: este esquema expresa responsabilidades, no autoriza reemplazar la orquestación completa.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente.

Alcance: `POST /api/radicacion/registrar-entrante`. La corrección incorpora o ajusta validaciones de identidad y configuración del propietario inicial, y su manejo de fallos hasta la respuesta HTTP. Aplica [ERR-01 a ERR-08](../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) sobre las ramas afectadas, preservando los contratos vigentes. Este prompt es documental; no declara implementados esos requisitos.

- **ERR-01/02:** publicar en la respuesta HTTP diagnóstico técnico sanitizado con etapa (`Stage`), operación (`Operation`), código técnico (`TechnicalCode`) y detalle (`TechnicalDetail`) disponibles, mediante el contrato equivalente existente o metadata aditiva compatible. Separar `errors[].Code` estable y `errors[].UserMessage` funcional; conservar el significado de `message` y `meta.RequestId`. No inventar información desconocida ni presentar un código genérico como causa técnica.
- **ERR-03:** preservar la causa y su cadena interna entre repositorio, servicio y frontera HTTP, incluidos resultados fallidos sin excepción (`Success=false` / `success=false`). Distinguir ausencia de relación, inconsistencia, ambigüedad y fallo de proveedor cuando exista evidencia. Conservar la causa principal y distinguir los fallos secundarios de compensación o rollback del recorrido afectado.
- **ERR-04:** exigir sanitización antes de truncar. No exponer `ex.Message` crudo, `ex.ToString()`, SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Utilizar códigos y descripciones controladas cuando no se pueda garantizar la limpieza de la información del proveedor.
- **ERR-05:** correlacionar respuesta y logs por `RequestId`; registrar `stage`, `operation`, `errorCode`, `metaStatus`, `durationMs` y `usuarioId` cuando esté resuelto y sea pertinente. No registrar JWT, tokens, passwords, connection strings, contenido documental ni SQL sensible. Minimizar datos de actor y destinatario; no registrar el request completo.
- **ERR-06:** mantener diagnóstico seguro disponible en Production y visible en Network sin depender de stdout, Development, dumps E2E, debugger ni páginas de excepción. No prometer mensajes de Console sin un comportamiento frontend implementado y probado.
- **ERR-07:** inspeccionar consumidores, serializadores y resolución del HTTP status del controller antes de editar. Conservar significado de `message`, códigos y estados HTTP existentes para condiciones que no cambian. Documentar los errores de las validaciones nuevas, su correspondencia HTTP y la compatibilidad. Si existe diagnóstico equivalente en otro campo, identificar su contrato y demostrar equivalencia; no duplicarlo ni migrarlo sin necesidad.
- **ERR-08:** ejecutar pruebas de contrato, sanitización, propagación de causa, compatibilidad y correlación observable sobre respuestas HTTP serializadas y logs del host público, incluyendo configuración Production. Cubrir causa conocida/desconocida, resultado fallido sin excepción y fallos secundarios cuando existan. Un PASS de `prompt-review`, una compilación o una lista de campos no certifican cumplimiento runtime ni resolución del incidente histórico.

Reutilizar infraestructura y catálogos de errores existentes. No ampliar este trabajo a una migración general de APIs ni al remapeo global de errores de la política de terminación.

Registrar la revisión de implementación en `architecture-review.json.apiErrorReview` con `scope = existing_api_errors`, una razón concreta y exactamente ocho entradas ERR-01..ERR-08. Para cada requisito incluir explicación del comportamiento observado, rutas/hash del código y pruebas revisados, comando realmente ejecutado, resultado y evidencia sanitizada con hash, conforme a la norma. No rellenar evidencia ficticia ni marcar `passed` con pruebas omitidas.

## PRUEBAS OBLIGATORIAS

### 1. Servicio de alta e identidad

Adaptar las pruebas existentes y agregar casos que distingan realmente actor y destinatario. Usar IDs y grupos diferentes; no reutilizar el mismo objeto para ambos roles.

| Escenario | Resultado exigido |
|---|---|
| Actor A distinto de destinatario B, ambos válidos | El repositorio recibe usuario y actividad de A; el destinatario y el responsable de respuesta continúan siendo B. |
| Actor igual al destinatario | Alta válida sin duplicación de tarea o resolución contradictoria. |
| Cambio exclusivo del destinatario B a C | Cambia el destino/responsabilidad de gestión; no cambia el propietario inicial A. |
| Mismo destinatario, cambio de actor autenticado A a D | El propietario inicial procede de D y su configuración válida. |
| Actor sin relación Workflow, pero destinatario válido | Rechazo previo a las escrituras del módulo Workflow; sin fallback al destinatario. |
| Relación cruzada o múltiples usuarios Workflow para la misma Gestión | Rechazo controlado por inconsistencia/ambigüedad, sin escoger la primera fila. |
| Usuario, grupo o actividad no habilitados/inexistentes | Rechazo conforme a las reglas reales, antes del alta. |
| Actividad/grupo del actor incompatibles con la ruta configurada | Rechazo previo a las escrituras; no sustituir la ruta ni usar el grupo del destinatario. |
| Flujo sin usuario específico o con usuario específico compatible | Propietario efectivo coherente; preservar la semántica de configuración. |
| Usuario específico de flujo incompatible | Rechazo previo a escrituras y diagnóstico de configuración; no limpiar ni sobrescribir el campo para permitir el alta. |
| Cliente envía hints de Workflow o identidad manipulados | No controlan el propietario, grupo, actividad ni alias. |
| Alias Workflow ausente en modalidad que lo requiere | Error controlado previo a las escrituras. |
| Módulo 3 sin identidad/alias Workflow | No incorporar creación ni rechazo Workflow; conservar las validaciones propias de Radicación. |
| Tarea ya existente y reutilizable | Conservar el recorrido vigente sin crear otra ni modificar propietario/actividad. |

La prueba actual `RegistrarRadicacionEntranteAsync_CuandoNoExisteTareaWorkflow_RegistrarTareaWorkflowAsyncSeEjecuta` prepara Workflow 901 para el destinatario 33, invoca con actor 10 y espera que se inserte 901. Revisar y corregir esa expectativa funcional. No eliminar la aserción de usuario/actividad ni sustituirla por `It.IsAny<int>()` para hacer pasar la suite.

### 2. Persistencia e integración del alta

En infraestructura de prueba aislada y con el proveedor real afectado:

1. Registrar un caso actor A / destinatario B y consultar el estado Workflow inicial, el vínculo de Radicación y la solicitud de respuesta.
2. Comprobar `Id_Usuario`, `Id_Actividad`, ruta, flujo y usuario específico de flujo; verificar que el propietario efectivo corresponde al actor según las reglas actuales.
3. Comprobar que `id_usuario_radicado` conserva al radicador del actor y que el responsable de respuesta conserva al destinatario.
4. Verificar que una identidad/configuración inválida no crea filas de Radicación, respuesta ni Workflow, porque su rechazo ocurre antes de las escrituras.
5. Conservar la preparación vigente de selección inicial, marcador y estado de la tarea, y las relaciones documentales.
6. Conservar el comportamiento de fallos de persistencia, transacción y rollback dentro de los límites reales de cada operación. Documentar los límites entre alias; no afirmar una transacción distribuida sin comprobarla.
7. Si un fallo posterior puede dejar un alta parcial con el diseño existente, identificarlo y registrar el riesgo sin introducir compensaciones o borrados ad hoc dentro de esta corrección.

No usar las tareas 968, 1070 o 1071 como fixtures mutables. No ejecutar una terminación ni un alta real sobre los registros de diagnóstico.

### 3. Contrato HTTP y consumidor

Probar desde el host público, con autenticación de prueba y respuestas serializadas:

- Misma ruta y parámetros públicos; `AppResponses<T>` y forma JSON compatibles con React.
- Actor resuelto desde claims, con IDs distintos de los enviados en el destinatario.
- Errores de identidad/configuración antes de los efectos y con el HTTP status documentado.
- Causa conocida/desconocida, resultado fallido sin excepción, sanitización antes del truncado y correlación respuesta/logs.
- Ausencia de secretos y datos documentales en cuerpo, metadata y logs, también en Production.
- Compatibilidad de `message`, `Code`, HTTP status y comportamiento del consumidor para los fallos preexistentes no modificados.

### 4. Autorización y regresión de consumidores Workflow

Cubrir al menos:

1. Una tarea nueva correctamente asignada al actor no falla por diferencia de propietario al resolver la autorización correspondiente, si las demás precondiciones del escenario están satisfechas.
2. El destinatario y un tercero no adquieren permiso de terminar la tarea inicial solo por figurar en la solicitud de respuesta.
3. Las reglas actuales de propietario efectivo siguen rechazando configuraciones inconsistentes.
4. Tomar/enviar pendiente conserva su comportamiento y no reasigna tareas existentes como consecuencia de cambios compartidos.
5. Gestión de Respuesta, preview y terminación manual/gestionada conservan su política de identidad y autorización.

No convertir estas regresiones en una reimplementación del motor. Un fallo posterior por respuesta incompleta, selección, conectores o token debe conservar su causa; no se debe atribuir automáticamente a esta corrección del propietario.

## VERIFICACIÓN TÉCNICA

Identificar el SDK, referencias y comandos vigentes del repositorio antes de ejecutar. Como base para la verificación focal del cambio:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RegistrarRadicacionEntranteServiceTests|FullyQualifiedName~RegistroRadicadoTareaWorkflowRepositoryTests|FullyQualifiedName~RegistrarRadicacionEntranteRepositoryTransactionTests"
```

Ejecutar también los casos nuevos de identidad y HTTP, las integraciones de persistencia aisladas y las regresiones de gateway/provisionador que correspondan a los archivos modificados. Revisar el código de los fixtures antes de activar integraciones; confirmar que sus conexiones son de prueba y que sus efectos están aislados.

Compilar los proyectos afectados en el orden que exijan las referencias reales. Registrar comandos exactos, configuración, commits, pruebas aprobadas/fallidas/omitidas y razones de omisión. Una integración omitida no demuestra el comportamiento SQL ni permite afirmar que se reprodujo el caso completo.

El revisor debe inspeccionar las aserciones y resultados, además de comprobar el exit code. No usar únicamente `--no-build` con binarios cuya procedencia no corresponda al código revisado.

Realizar un inventario local E2E en `Tools/e2e-agent/` y revisar los escenarios existentes de registro antes de agregar otro. Incorporar un caso focal actor distinto de destinatario que compruebe las filas persistidas con datos aislados, reutilizando el arnés disponible. Si el entorno impide ejecutarlo, registrar justificación, comando, precondición ausente y evidencia del bloqueo; mantener el escenario como pendiente, sin sustituirlo por un PASS unitario ni afirmar resolución integral. No ampliar este caso a ejecutar envíos o terminaciones productivas.

## DOCUMENTACIÓN TÉCNICA Y EVIDENCIAS DEL NUEVO SCRUM

Ubicar documentación existente del componente usando los antecedentes enlazados y actualizar documentación existente de navegación únicamente con referencias al nuevo SCRUM cuando sea necesario. Mantener el contenido histórico y sus evidencias en su ubicación; los cambios técnicos y pruebas nuevas pertenecen a la carpeta propia de esta corrección.

Crear una carpeta propia después de conocer el identificador real:

```text
Docs/Radicacion/Tramite/Core/SCRUM-<nuevo>-correccion-propietario-inicial-workflow/
```

Esta ruta concreta instancia el patrón general `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`. Sustituir `<nuevo>` por el SCRUM asignado; no crear una carpeta con un número ficticio.

Dentro de ella documentar, siguiendo la estructura técnica vigente:

- `01-Resumen.md`: problema, alcance y comparación antes/después.
- `02-Modelo-De-Requerimientos.md`: decisiones y trazabilidad de identidad, grupo, actividad, ruta y flujo.
- `03-Cambios-Tecnicos.md`: archivos modificados y justificación por repositorio.
- `04-Funciones.md`: funciones modificadas, parámetros, retorno, precondiciones, efectos y errores.
- `05-Contratos-Api.md`: contrato HTTP preservado, errores afectados y compatibilidad serializada.
- `06-Documento-Tecnico-Frontend.md`: consumidor real, compatibilidad y ausencia de nuevas decisiones de propietario en React.
- `07-Pruebas.md`: comandos ejecutados, aserciones, resultados sanitizados y limitaciones reproducibles.
- `08-Observabilidad.md`: diagnóstico, correlación y evidencia ERR-01 a ERR-08.
- `09-Riesgos-Y-Compatibilidad.md`: límites transaccionales, configuración de flujo y tratamiento separado de datos históricos.
- `Diagramas/01-Casos-De-Uso.md`: actor que radica y destinatario de gestión como roles separados.
- `Diagramas/02-Secuencia.md`: autenticación, resolución del actor y creación de tarea.
- `Diagramas/03-Estados.md`: estado inicial y efectos conservados; no representar un envío no implementado por este cambio.
- `Diagramas/04-Clases.md`: dependencias afectadas entre controller, servicio, identidad y persistencia.

Las referencias antiguas `02-Cambios-Tecnicos.md` y `05-Pruebas.md`, cuando aparezcan en antecedentes, corresponden a otra numeración documental. En esta carpeta usar `03-Cambios-Tecnicos.md` y `07-Pruebas.md` del formato completo anterior; enlazar los antecedentes con sus nombres reales y no crear duplicados vacíos para repetir numeraciones.

Ubicar las nuevas evidencias en esa carpeta y enlazarlas desde `architecture-review.json` del nuevo cambio. Mantener referencias accesibles y calcular hashes sobre los bytes finales revisados. No guardar evidencias de esta corrección dentro de SCRUM-92, 93, 95, 98, 329, 417, 418 o 421.

El caso 1071 puede registrarse como diagnóstico de origen con sus límites. La demostración de corrección debe provenir de casos nuevos aislados y commits verificables; no presentar el diagnóstico como una prueba de aceptación ejecutada.

## COORDINACIÓN ENTRE REPOSITORIOS

| Repositorio | Alcance esperado |
|---|---|
| `DocuArchiCore` | Prompt, documentación del nuevo SCRUM, pruebas y revisión arquitectónica. |
| `MiApp.Services` | Corrección principal de la resolución del actor y de la preparación de la tarea inicial. |
| `MiApp.Repository` | Solo ampliaciones mínimas demostradas para resolución única/consistente o validaciones faltantes. Conservar el repositorio de INSERT como persistencia parametrizada. |
| `DocuArchi.Api` | Conservar controller y contrato; tocar únicamente si el manejo HTTP afectado requiere una adaptación compatible. |
| `MiApp.DTOs` / `MiApp.Models` | Evitar cambios públicos; ampliar contratos internos solo con necesidad comprobada. |
| React | Revisión de consumo y compatibilidad; sin nueva selección de propietario ni rediseño funcional. |

En cada prompt de traspaso a un repo hermano incluir expresamente los enlaces al [AGENTS del coordinador](../../../../AGENTS.md), a [ERR-01 a ERR-08](../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), a este prompt y a la carpeta de evidencia del nuevo SCRUM. Estas obligaciones no se heredan automáticamente fuera del coordinador.

Precisar archivos/contratos autorizados, comportamiento esperado, pruebas exigidas, rutas reales de evidencia y commits revisados. La revisión final debe vincular los commits efectivamente probados de todos los repos afectados; no asumir que la documentación de otro checkout representa el código desplegado.

## RESTRICCIONES CRÍTICAS Y FUERA DE ALCANCE

- No elegir al propietario inicial a partir del destinatario ni de una bandera libre del cliente.
- No cambiar únicamente `Id_Usuario` dejando actividad/grupo de otra identidad.
- No modificar el destinatario o responsable de respuesta para hacerlos coincidir con el actor.
- No quitar ni suavizar la comprobación de propietario del gateway, preview o POST.
- No crear excepciones por `luz.aguilera`, `carolina.cruz`, tarea 1071, plantilla o IDs del diagnóstico.
- No modificar o reparar las tareas existentes 968, 1070, 1071 ni otras asignaciones durante esta implementación.
- No ejecutar reasignaciones masivas, migraciones de datos o scripts de normalización histórica.
- No cambiar la política funcional de enviar/tomar pendiente, clasificación de terminación, selección previa, envío gestionado o `CloseRadication`.
- No reescribir el motor Workflow ni introducir un segundo endpoint de alta.
- No añadir SQL concatenado, dependencias WebForms/ASMX o acceso a `Session`.
- No cambiar esquemas ni transacciones entre alias sin un cambio separado y justificado.
- No convertir los antecedentes históricos en evidencia de compatibilidad actual ni declarar resuelto todo el envío por corregir el alta.

Una reparación de registros existentes requiere un análisis individual de su historial, coherencia de actividad/grupo/ruta/flujo, estado actual y autorización específica. Este prompt no autoriza esas reparaciones.

## CRITERIOS DE ACEPTACIÓN

1. El propietario inicial de una tarea nueva procede de la identidad Workflow única y validada del actor autenticado.
2. Grupo y actividad inicial corresponden a ese actor y son coherentes con la ruta/configuración del trámite.
3. La configuración de flujo y su usuario específico no generan un propietario efectivo contradictorio ni se alteran para evadir validaciones.
4. Actor distinto de destinatario produce una tarea del actor y una responsabilidad de gestión/ respuesta del destinatario.
5. Actor igual al destinatario conserva un alta válida y sin duplicación de efectos.
6. Relaciones ausentes, cruzadas, ambiguas o configuraciones incompatibles se rechazan antes de las escrituras del alta.
7. Módulo 3 conserva su recorrido sin creación ni nuevos requisitos Workflow; se preserva la fuente canónica del tipo de envío.
8. Tareas existentes se reutilizan conforme al contrato vigente sin reasignarlas ni crear sustitutas.
9. Ruta, request, respuesta y consumidores existentes mantienen compatibilidad comprobada.
10. Los controles de propietario de Workflow/Gestión de Respuesta siguen siendo efectivos.
11. Las pruebas verifican los parámetros exactos y el estado persistido, con actor y destinatario distintos.
12. Los fallos afectados cumplen ERR-01 a ERR-08 con evidencia HTTP, logs correlacionados y configuración Production.
13. La evidencia está vinculada a los commits revisados y separada en la carpeta del nuevo SCRUM.
14. No se modificaron datos históricos ni se atribuyó resolución del incidente a una prueba textual o a una compilación.

## ENTREGABLE FINAL

Entregar:

1. Archivos y commits modificados por repositorio.
2. Trazabilidad de la identidad desde autenticación hasta `Id_Usuario`, con explicación de grupo, actividad, ruta y flujo.
3. Comparación antes/después que muestre actor A y destinatario B sin intercambiar sus responsabilidades.
4. Contrato preservado y matriz de errores afectados, con evidencia de compatibilidad del consumidor.
5. Resultados reales de las pruebas focales, persistencia, HTTP y regresión, distinguiendo aprobadas, fallidas y omitidas.
6. Revisión `apiErrorReview` completa por requisito con código, prueba, resultado y hashes verificables.
7. Documentación propia del nuevo SCRUM enlazada a los antecedentes.
8. Riesgos residuales, límites transaccionales y cualquier configuración de flujo no soportada, sin afirmar reparación de registros históricos.
