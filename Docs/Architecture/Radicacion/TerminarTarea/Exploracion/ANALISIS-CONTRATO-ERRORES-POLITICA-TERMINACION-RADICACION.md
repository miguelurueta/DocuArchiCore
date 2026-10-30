# Exploración del diagnóstico de errores de la política de terminación de Radicación

Fecha: 2026-10-29.  
Ampliación: 2026-10-30, prompt específico enlazado en la sección 13.  
Estado: análisis y propuesta documental. No es una implementación, un contrato desplegado ni una certificación de cumplimiento runtime.  
Alcance: GET de política de terminación de Radicación Entrante. No incluye implementar la propuesta, reparar datos ni cambiar las reglas de autorización o terminación.

## 1. Objetivo

Documentar las causas que actualmente se agrupan en errores genéricos y proponer cómo comunicarlas con un motivo legible entre paréntesis dentro de `TechnicalDetail`.

La propuesta distingue tres piezas:

| Pieza | Propósito |
|---|---|
| `errors[].Code` | Código público estable que conserva la compatibilidad del consumidor. |
| `meta.Metadata.TechnicalCode` | Identificador específico y procesable de la condición diagnosticada. |
| `meta.Metadata.TechnicalDetail` | Explicación técnica sanitizada, con el motivo comprobado entre paréntesis. |

`errors[].UserMessage` conserva el mensaje funcional para el usuario. `Stage`, `Operation` y `RequestId` mantienen sus responsabilidades de ubicación y correlación del fallo.

El nombre contractual propuesto es **`TechnicalDetail`**, no `TecnicalDetail`. Los paréntesis son una convención de lectura del texto; el frontend no debe extraer de ellos códigos, estados ni decisiones de negocio.

## 2. Antecedentes y fuentes

- [Exploración de Terminar Tarea](EXPLORACION-TERMINAR-TAREA-RADICACION-ENTRANTE.md): matriz funcional y diagnóstico previo de identidad/propietario.
- [Diagnóstico de política y envío](DIAGNOSTICO-POLITICA-Y-ENVIO-RADICACION-2026-10-28.md): selección, preparación de envío y causas independientes.
- [Controller de política](../../../../../../DocuArchi.Api/Controllers/Radicacion/Terminar/RadicationCompletionPolicyController.cs): frontera HTTP y log temporal de resultado.
- [Servicio de política](../../../../../../MiApp.Services/Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs): pertenencia, estado, clasificación, vínculo de tarea y remapeos.
- [Catálogo y fábrica de errores](../../../../../../MiApp.Services/Service/Radicacion/Terminar/Errors/RadicationCompletionPolicyErrors.cs): errores públicos, HTTP status y RequestId.
- [Repositorio de política](../../../../../../MiApp.Repository/Repositorio/Radicacion/Terminar/RadicationCompletionPolicyRepository.cs): lectura de Radicación y pérdida de distinción entre causas.
- [Gateway Workflow](../../../../../../MiApp.Services/Service/Radicacion/Terminar/WorkflowTerminationPolicyGateway.cs): identidad, tarea, propietario y vínculo con Radicación.
- [Autorización Workflow](../../../../../../MiApp.Services/Service/Workflow/Terminar/WorkflowPreviewAuthorizationService.cs): estados de identidad y diagnóstico técnico disponible.
- [Resolvedor gestionado](../../../../../../MiApp.Services/Service/Workflow/Terminar/WorkflowManagedDestinationResolver.cs) y [adaptador de política](../../../../../../MiApp.Services/Service/Radicacion/Terminar/WorkflowManagedDestinationPolicyResolver.cs): causas internas que hoy se reducen a destino no disponible.
- [Evaluador de respuesta](../../../../../../MiApp.Services/Service/Workflow/Terminar/WorkflowManagedResponseEvaluator.cs): completitud y aprobación según las condiciones aplicables.
- [Corrección frontend del contrato JSON](PromptFront/02-corregir-contrato-json-politica-terminacion-react.md): trabajo independiente para leer el contrato actual.

Las conclusiones proceden de inspección del código local y de los diagnósticos registrados en la conversación. No se ejecutó una nueva matriz HTTP de fallos para certificar esta propuesta.

## 3. Hallazgo del estado 271

Una consulta SELECT efectuada durante la revisión previa encontró el estado de Radicación 271 activo, radicador 27, módulo 2, sin respuesta obligatoria y con `id_tarea_workflow = 0`.

El servicio rechaza ese caso antes de consultar el gateway. El código público es `WORKFLOW_TASK_NOT_ACTIVE`, con HTTP 409. La condición concreta es la ausencia de un identificador positivo de tarea asociado al registro.

Esto demuestra ausencia del vínculo en el registro consultado. No demuestra que nunca se haya creado una tarea en Workflow ni identifica por sí solo la causa del alta incompleta. Los datos son una fotografía de la consulta y pueden cambiar; no se volvieron a consultar al redactar este documento.

En la respuesta fallida, la política es nula. Por eso los indicadores del log sobre tarea, versiones, destino y URI aparecen en falso: no son comprobaciones independientes de inexistencia de cada dato.

## 4. Formato propuesto de TechnicalDetail

Formato legible: **descripción del fallo (motivo: condición comprobada).**

Para el estado 271:

| Campo | Valor propuesto |
|---|---|
| Código público conservado | `WORKFLOW_TASK_NOT_ACTIVE` |
| HTTP conservado | 409 |
| `Stage` | `workflow.task_link` |
| `Operation` | `ResolveCompletionPolicy` |
| `TechnicalCode` | `RADICATION_TASK_LINK_MISSING` |
| `TechnicalDetail` | No fue posible preparar la terminación (motivo: el registro de Radicación no tiene una tarea Workflow asociada). |

Los valores de etapa, operación y código técnico anteriores son una propuesta, no campos implementados por este documento.

Reglas de redacción propuestas:

1. El motivo debe expresar la condición detectada. No atribuirle una causa histórica que no se haya investigado.
2. No repetir el mensaje genérico como supuesto motivo; explicar qué comprobación falló.
3. Diferenciar datos ausentes, configuración inconsistente, ambigüedad y fallo de lectura cuando la capa disponga de esa información.
4. No inferir inexistencia de una tarea a partir de una consulta filtrada sin coincidencias.
5. No exponer en el diagnóstico de errores ni en los logs propietario ajeno, nombres de usuarios, destinatarios, documentos, tokens, SQL, rutas, conexiones, excepciones crudas ni stack traces. Esta restricción no elimina los campos funcionales del contrato exitoso que necesita React para presentar y confirmar un envío autorizado.
6. Sanitizar antes de limitar longitud, reutilizando los mecanismos y límites existentes que resulten aplicables. Los paréntesis no deben convertirse en un canal para volcar excepciones.
7. Si la causa no está disponible, indicarlo de forma controlada. Ejemplo: «No fue posible consultar la política (motivo: no se dispone de una causa técnica verificable)». Conservar la etapa conocida y no inventar un código de proveedor.
8. Los consumidores deben usar los campos estructurados; el texto puede evolucionar sin convertirse en un protocolo para la lógica del frontend.

## 5. Matriz de errores públicos actuales

| Código actual | HTTP | Descripción | Motivos que actualmente puede agrupar |
|---|---:|---|---|
| `RADICACION_COMPLETION_POLICY_DISABLED` | 503 | Funcionalidad deshabilitada. | Bandera de política apagada. |
| `RADICACION_COMPLETION_POLICY_NOT_CONFIGURED` | 400 | Modalidad no determinada. | ID inválido, plantilla/tipo documental incompletos o módulo no soportado. |
| `RADICACION_COMPLETION_POLICY_CONFLICT` | 409 | Configuración contradictoria. | Plantilla del estado distinta de la plantilla del tipo documental. |
| `RADICACION_RECORD_NOT_FOUND_OR_NOT_AVAILABLE` | 404 | Registro no disponible. | No encontrado, estado distinto de cero, ambigüedad o fallo de persistencia remapeado. |
| `RADICACION_COMPLETION_ACCESS_DENIED` | 403 | Acceso no autorizado. | Claims inválidos, usuario/relación de radicador no resueltos o pertenencia inválida. Los rechazos del gateway pueden remapearse a otros códigos. |
| `WORKFLOW_TASK_NOT_ACTIVE` | 409 | Tarea no disponible. | Vínculo ausente, contexto inválido, consulta sin fila elegible única, propietario rechazado remapeado en modo manual, datos estructurales inválidos, vínculo Radicación–Workflow incompatible, excepción del gateway en modo manual o política manual incompleta. |
| `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE` | 503 | Envío gestionado no preparado. | Autorización remapeada, respuesta ausente/ambigua/incompleta, aprobación pendiente, configuración/destinatario inválidos, excepción técnica o política gestionada incompleta. |
| `WORKFLOW_COMPLETION_PREVIEW_TOKEN_INVALID` | 409 | Preview inválido o vencido. | Definido en catálogo y conservable por el servicio; no se identificó una emisión directa en el recorrido normal inspeccionado del GET. No demuestra validación de vigencia en esta consulta. |
| `RADICACION_COMPLETION_POLICY_UNEXPECTED` | 500 | Fallo inesperado. | Excepción no controlada en servicio/controller o resultado fallido sin código reconocible. |

La autenticación, el enrutamiento y otros componentes del host pueden producir respuestas antes de entrar al controller. Su contrato no queda inventariado por esta tabla de errores de aplicación.

## 6. Matriz propuesta de motivos técnicos

Todos los `TechnicalCode` de esta tabla son propuestas. Su incorporación requeriría diseño e implementación posteriores. Los textos ilustran cómo dejar el motivo entre paréntesis sin cambiar por sí mismos el código público.

| TechnicalCode propuesto | Condición comprobable | TechnicalDetail propuesto |
|---|---|---|
| `RADICATION_TASK_LINK_MISSING` | El registro devuelve tarea nula, cero o inválida. | No fue posible preparar la terminación (motivo: el registro de Radicación no tiene una tarea Workflow asociada). |
| `RADICATION_RECORD_NOT_FOUND` | Lectura exitosa con cero registros de Radicación. | No fue posible consultar la política (motivo: no se encontró el estado de Radicación solicitado). |
| `RADICATION_RECORD_NOT_ACTIVE` | Registro existente con estado distinto de cero. | No fue posible consultar la política (motivo: el registro de Radicación no está en el estado requerido). |
| `RADICATION_RECORD_AMBIGUOUS` | Más de una coincidencia en la lectura. | No fue posible determinar la política (motivo: la consulta de Radicación no produjo un registro único). |
| `RADICATION_RECORD_READ_FAILED` | Resultado fallido de persistencia o excepción capturada. | No fue posible consultar la política (motivo: falló la lectura del estado de Radicación). |
| `RADICATION_POLICY_CONFIGURATION_INVALID` | Configuración incompleta, no soportada o contradictoria. | No fue posible determinar la modalidad (motivo: la configuración de terminación es incompleta o incompatible). |
| `WORKFLOW_CONTEXT_INVALID` | El gateway rechaza la estructura del contexto. | No fue posible consultar Workflow (motivo: el contexto requerido para resolver la tarea está incompleto). |
| `WORKFLOW_IDENTITY_UNAVAILABLE` | No se resolvió una identidad autorizada del actor. | No fue posible validar la autorización Workflow (motivo: no se pudo resolver una identidad disponible para esta operación). |
| `WORKFLOW_IDENTITY_CONFIGURATION_INVALID` | Identidad ambigua o IDs internos requeridos inválidos. | No fue posible validar la identidad Workflow (motivo: la relación de identidad no es única o está incompleta). |
| `WORKFLOW_IDENTITY_READ_FAILED` | La resolución devuelve fallo técnico con diagnóstico disponible. | No fue posible validar la identidad Workflow (motivo: falló la consulta necesaria para resolver la identidad). |
| `WORKFLOW_TASK_LOOKUP_EMPTY` | La consulta filtrada devuelve cero filas. | No fue posible preparar la terminación (motivo: no se encontró un estado Workflow que cumpla los requisitos de esta operación). |
| `WORKFLOW_TASK_LOOKUP_AMBIGUOUS` | La consulta filtrada devuelve más de una fila. | No fue posible preparar la terminación (motivo: se encontró más de un estado Workflow elegible). |
| `WORKFLOW_TASK_OWNER_DENIED` | Propietario efectivo distinto del actor Workflow. | No fue posible autorizar la terminación (motivo: la tarea no está disponible para la identidad que realiza la operación). |
| `WORKFLOW_TASK_OWNER_INCONSISTENT` | Propietario ausente o conflicto entre las asignaciones normal y específica de flujo. | No fue posible validar la asignación de la tarea (motivo: no se pudo determinar un propietario efectivo consistente). |
| `WORKFLOW_TASK_STRUCTURE_INVALID` | IDs de tarea, estado, ruta o actividad inválidos/incompatibles. | No fue posible preparar la terminación (motivo: el estado Workflow presenta identificadores estructurales inválidos). |
| `RADICATION_WORKFLOW_LINK_INVALID` | Vínculo no único, ausente o incompatible con estado/tarea solicitados. | No fue posible preparar la terminación (motivo: no se pudo validar una relación única y compatible entre Radicación y Workflow). |
| `WORKFLOW_MANAGED_RESPONSE_REQUIRED` | No se encontró la solicitud de respuesta requerida. | No fue posible preparar el envío a gestión (motivo: no se encontró la solicitud de respuesta requerida). |
| `WORKFLOW_MANAGED_RESPONSE_AMBIGUOUS` | Varias respuestas candidatas. | No fue posible preparar el envío a gestión (motivo: no se pudo determinar una solicitud de respuesta única). |
| `WORKFLOW_MANAGED_RESPONSE_MISMATCH` | La respuesta presenta relaciones incompatibles o datos básicos inválidos. | No fue posible preparar el envío a gestión (motivo: la solicitud de respuesta no corresponde al contexto validado). |
| `WORKFLOW_MANAGED_RESPONSE_INCOMPLETE` | El evaluador detecta incumplimiento de completitud aplicable. | No fue posible preparar el envío a gestión (motivo: la respuesta no cumple los requisitos de completitud aplicables). |
| `WORKFLOW_MANAGED_APPROVAL_PENDING` | Se verifica una aprobación pendiente según las condiciones del recorrido. | No fue posible preparar el envío a gestión (motivo: existe una aprobación requerida que todavía está pendiente). |
| `WORKFLOW_MANAGED_DESTINATION_INVALID` | Destino sin relación/usuario/grupo/actividad válida o compatible. | No fue posible preparar el envío a gestión (motivo: la configuración necesaria para resolver el destinatario no está disponible o es incompatible). |
| `WORKFLOW_POLICY_RESULT_INCOMPLETE` | El gateway declara éxito, pero omite un campo requerido para su modo. | No fue posible publicar la política de terminación (motivo: la resolución no contiene todos los datos requeridos para esta modalidad). |
| `WORKFLOW_DEPENDENCY_FAILED` | Fallo técnico durante una operación dependiente. | No fue posible resolver la política de terminación (motivo: falló una operación técnica necesaria para completar la consulta). |

Cuando el sistema conozca una condición más específica, el motivo puede precisarla usando una descripción controlada. Por ejemplo, un conflicto comprobado de plantillas no debe quedar descrito únicamente como «configuración inválida». La tabla expresa familias de diagnóstico, no autoriza perder el detalle ya disponible.

## 7. Límites de lo que el código puede afirmar

La búsqueda Workflow combina filtros de estado abierto, estado de tarea y joins. En modo manual también exige selección previa. Cero filas puede significar una tarea inexistente, cerrada, no seleccionada o excluida por relaciones inconsistentes. La consulta actual no distingue automáticamente esas posibilidades.

Por tanto, un motivo específico como «la tarea no ha sido seleccionada» requiere evidencia que lo demuestre. Hasta entonces corresponde `WORKFLOW_TASK_LOOKUP_EMPTY`, con explicación de que no hay un estado elegible. Cualquier lectura adicional de diagnóstico tendría que respetar autorización, consistencia y coste; no debe introducirse como efecto de este documento.

La completitud de respuesta depende de la lógica existente: el evaluador puede retornar Ready cuando no exige confirmación del actor. No se propone exigir siempre los mismos campos ni cambiar cuándo se revisan aprobaciones. Describir la condición efectivamente evaluada no autoriza modificar la regla de negocio.

Para propietario incorrecto, los detalles públicos deben evitar revelar quién tiene asignada la tarea o sus identificadores. La trazabilidad interna tampoco autoriza registrar datos personales innecesarios.

## 8. Puntos actuales de pérdida de causa

| Punto | Comportamiento observado | Dirección propuesta para una corrección posterior |
|---|---|---|
| Lectura de usuario de Gestión | Ausencia, fallo y relación de radicador inválida convergen en acceso denegado. | Conservar la condición disponible sin publicar detalles sensibles. |
| Repositorio de política | Fallo de lectura, ausencia y ambigüedad se distinguen parcialmente. | Preservar el resultado tipado y su causa hasta la frontera. |
| Servicio de política | Los resultados fallidos del repositorio se reemplazan por registro no disponible. | Mantener código público compatible y agregar diagnóstico específico. |
| Autorización del gateway | Denied, ConfigurationIncomplete y UnexpectedFailure convergen en rechazo. | Conservar estado de identidad y diagnóstico técnico ya disponible. |
| Consulta Workflow | Cero y varias coincidencias reciben el mismo rechazo. | Distinguir ausencia de elegibilidad y ambigüedad, sin inferir causas no observadas. |
| Propietario efectivo | Propietario ajeno e inconsistencia de asignación comparten rechazo. | Separar motivos técnicos manteniendo la autorización. |
| Adaptador gestionado | Todos los estados no Ready se convierten en destino no disponible. | Propagar el estado concreto del resolvedor y su etapa. |
| Remapeo de errores del servicio | Puede convertir acceso denegado en tarea no activa o destino no disponible. | Conservar la causa y revisar compatibilidad antes de cambiar códigos/HTTP. |
| Validación final de resolución | Campos faltantes se reducen a errores genéricos por modo. | Identificar la condición requerida ausente con descripciones controladas. |
| Catch de servicio/controller | Devuelve error inesperado sin preservar siempre la causa. | Conservar causa interna y diagnóstico público sanitizado, incluido fallo sin excepción. |
| Normalización de RequestId | El patrón actual no acepta dos puntos y puede generar otro GUID. | Resolver un identificador válido una vez y compartirlo entre respuesta y todas las capas. |

## 9. Compatibilidad y relación con React

La primera evolución propuesta es aditiva: mantener `errors[].Code`, significado de `message`, `UserMessage` y HTTP status existentes, incorporando los campos de diagnóstico seguros. Una corrección semántica de códigos o estados HTTP requiere revisar consumidores y evidencia de compatibilidad; no se presupone aprobada aquí.

El JSON actual conserva PascalCase en AppMeta y DTOs internos. La propiedad propuesta debe respetar la serialización real de `meta.Metadata`, en lugar de cambiar la política global de nombres para incorporar el diagnóstico.

La corrección del parser React sigue siendo independiente: un GET exitoso puede fallar en el consumidor por casing aunque el manejo de errores backend mejore. El consumidor puede presentar el mensaje funcional y ofrecer el detalle sanitizado mediante su mecanismo existente; eso necesitaría una revisión específica de UX y seguridad. Los paréntesis del detalle no deciden visibilidad, permisos, reintentos ni envío.

El logger temporal actual no implementa este contrato ni garantiza diagnóstico de las respuestas que retornan antes de su punto de ejecución.

### 9.1. Decisión para consolidar el prompt: conservar la preparación actual

La corrección del diagnóstico debe conservar íntegramente la respuesta exitosa y la preparación que hoy entrega el GET. No requiere separar la consulta de modalidad de la preparación de ejecución ni introducir un endpoint nuevo.

La revisión de React comprobó que `RadicationCompletionAction` construye la intención gestionada con los datos de la política ya recibida. Al pulsar la acción monta `WorkflowManagedExecution`; este muestra el destino y permite abrir la confirmación sin realizar otra consulta de preparación. Solo la confirmación inicia el POST de terminación.

| Campo del contrato actual | Modalidad | Decisión y motivo |
|---|---|---|
| `Action.Label` | Todas las modalidades reconocidas. | Conservar el texto autoritativo de la acción que presenta React. |
| `Workflow.TaskId` y `Workflow.TokenVersion` | Modalidades Workflow. | Conservar identificación y versión necesarias para preparar y revalidar la operación. |
| `PolicyVersion` | Conservar según el contrato actual; necesaria en la intención gestionada. | Mantener compatibilidad y validación de la versión de política. |
| `Workflow.ManagedDestinationPreview.DestinationLabel` | Envío gestionado. | Conservar la etiqueta calculada por el servidor para mostrar a quién se enviará antes de confirmar. |
| `Workflow.ManagedDestinationPreview.PreviewToken` | Envío gestionado. | Conservar el token opaco que vincula la confirmación con la preparación del servidor. No escribirlo en logs o diagnósticos de error. |
| `Workflow.TransitionsPreviewUri` | Selección manual por ruta/flujo. | Conservar la dirección para consultar conectores autorizados. En modo gestionado puede estar ausente o ser nula. |
| `NextAction.CommandUri` | Envío gestionado y demás modos según su contrato vigente. | Conservar la dirección declarativa del comando. No cambiar por este trabajo las restricciones actuales de ejecución de `CloseRadication` en React. |
| `Action.RequiresConfirmation` y `Action.ConfirmationMessage` | Según modalidad; el envío gestionado exige confirmación. | Conservar la indicación y el mensaje necesarios para la confirmación explícita del usuario. |

La etiqueta de destinatario es informativa: React no recibe ni decide usuario, grupo o actividad destino como autoridad. En modo gestionado envía tarea en la ruta, versiones y preview token en el cuerpo y clave idempotente en el encabezado. El backend valida el token, vuelve a resolver el destino y comprueba sus relaciones antes de ejecutar la transición. Preparar el GET no equivale a asignar ni terminar la tarea.

La ausencia de `TransitionsPreviewUri` en modo gestionado no debe registrarse como un defecto. Tampoco debe confundirse esa URI manual con una futura URI para preparar el destino gestionado: hoy esa preparación está incorporada al GET de política.

### 9.2. Límite con la propuesta de separar modalidad y preparación

El [diagnóstico de política y envío](DIAGNOSTICO-POLITICA-Y-ENVIO-RADICACION-2026-10-28.md) explora separar la clasificación de la disponibilidad para ejecutar. Esa alternativa responde a otro objetivo: poder conocer o presentar la modalidad aunque la preparación esté bloqueada.

Para esta corrección de errores se conserva el recorrido actual y se comunica con precisión por qué no pudo prepararse. Una consulta de solo modalidad o una preparación diferida mediante otra URI exigirían diseño de contrato, compatibilidad y cambios coordinados en backend/React; quedan fuera de este alcance y no están aprobadas por conservar los campos anteriores.

La futura consolidación del prompt debe expresar estas decisiones como restricciones y criterios de aceptación, evitando ordenar quitar destinatario/token del GET o sustituirlos por datos incompletos que el parser actual rechazaría.

### 9.3. Decisión aprobada: etiqueta manual según ruta/flujo

El usuario aprobó el 2026-10-29 conservar `WorkflowConnectorSelection` y hacer que el GET de política devuelva `Action.Label = Enviar por ruta` o `Enviar a flujo`, según el origen persistido y validado de la tarea. Para el botón no se requiere un modo nuevo ni un campo público adicional; React ya presenta la etiqueta del servidor.

La decisión completa y sus límites están registrados en la [sección 13 del diagnóstico de política y envío](DIAGNOSTICO-POLITICA-Y-ENVIO-RADICACION-2026-10-28.md#13-decisión-aprobada-etiqueta-de-rutaflujo-con-un-modo-único). Los conectores y su origen siguen correspondiendo al segundo GET de transiciones; la preparación del estado sucesor corresponde al POST. No se modifica la preparación gestionada de destinatario/token.

Esta aprobación es documental y acotada a la etiqueta y responsabilidades indicadas. Al consolidar el prompt debe distinguirse de la mejora del diagnóstico y de alternativas de contrato que siguen sin aprobarse. No acredita cambios de código ni pruebas runtime.

## 10. Pruebas necesarias si se implementa

| Área | Evidencia requerida |
|---|---|
| Vínculo de tarea | NULL/cero/inválido produce la causa de vínculo ausente; módulo 3 conserva cierre sin exigir tarea. |
| Lecturas | Ausencia, ambigüedad y fallo técnico se distinguen solo cuando la información está disponible. |
| Identidad y propietario | Se mantiene el rechazo; no se divulgan asignaciones ajenas; causas conocidas no se reemplazan por una genérica. |
| Resolución gestionada | Cada estado no Ready conserva su motivo y las reglas de negocio actuales. |
| Resolución incompleta | Datos faltantes por modo producen diagnóstico de contrato incompleto; URI de transiciones nula no invalida modo gestionado. |
| Preparación exitosa conservada | El GET gestionado mantiene destino, token, versiones, tarea, confirmación y URI del comando; React puede abrir la revisión y confirmación sin una nueva consulta de preparación. |
| Confirmación y ejecución | Consultar la política y abrir la revisión no ejecuta el envío; confirmar conserva el POST y su revalidación autoritativa, sin enviar identificadores de destino como autoridad. |
| HTTP serializado | Campos y casing reales, código público, mensaje funcional, status y detalle observados desde el host público. |
| Correlación | El mismo RequestId aparece en respuesta y logs, incluyendo formatos del host con dos puntos y fallos tempranos. |
| Sanitización | Texto controlado, limpieza antes de truncado y ausencia de tokens, SQL, rutas, stack traces, secretos o datos personales/documentales en diagnósticos de error y logs; conservar los campos funcionales autorizados del resultado exitoso. |
| Causa desconocida | Se declara la limitación sin inventar diagnóstico del proveedor ni repetir el código genérico como causa. |
| Compensación | Si existe fallo secundario en una operación afectada, no sustituye la causa principal; no introducir compensaciones en un GET de consulta. |
| Production | Diagnóstico seguro disponible en Network y correlación verificable sin Development, stdout o debugger. |
| Consumidor | Compatibilidad de las respuestas existentes y presentación segura de error/reintento en React. |

No hay resultados de estas pruebas en este documento. Su enumeración no acredita ejecución ni ausencia de regresiones.

## 11. Aplicabilidad y trazabilidad de una implementación futura

Tipo de este artefacto: documentación de exploración. No modifica contratos HTTP ni manejo runtime de errores.

Una implementación posterior sí sería un cambio de errores de API existente y deberá aplicar [ERR-01 a ERR-08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), con alcance `existing_api_errors` y evidencia por requisito en `architecture-review.json.apiErrorReview`: código, pruebas, comandos ejecutados, resultados sanitizados y hashes de los archivos finales revisados. Prompt-review o build no sustituyen esa evidencia.

El nuevo SCRUM deberá tener su propia carpeta técnica bajo el área Radicación/Terminar de Docs, enlazando SCRUM-374, SCRUM-417 y los demás antecedentes que realmente afecte. Esta exploración puede enlazarse como origen; no deben acumularse cambios ni nuevas evidencias en carpetas históricas.

Los traspasos a repos hermanos incluirán la norma, las rutas de evidencia, los commits revisados y las obligaciones del [AGENTS del coordinador](../../../../../AGENTS.md), porque no se heredan automáticamente fuera de este repositorio.

## 12. Alcance cerrado de esta sesión

Se documenta la propuesta de incluir el motivo comprobado entre paréntesis dentro de `TechnicalDetail`, con código técnico estructurado separado, y se registra la decisión de conservar la preparación y los campos actuales de la política exitosa para la posterior consolidación del prompt. No se implementa ninguna de las propuestas de este documento, no se modifican datos y no se atribuye resolución del alta incompleta del estado 271 a una mejora de diagnóstico.

## 13. Prompt de implementación preparado

Se preparó [Prompt Backend 02 — Diagnóstico de errores de la política](PromptBackend/02-corregir-diagnostico-errores-politica-terminacion.md). Implementa en un futuro SCRUM la propagación de causas, TechnicalDetail con motivo entre paréntesis, correlación y ERR-01..08 del GET, conservando códigos/status/reglas y la respuesta exitosa. Exige E2E reales y evidencia Production; su revisión textual no acredita ejecución.

El parsing React, la etiqueta manual Ruta/Flujo de la sección 9.3, BE-13 de pendientes y el Prompt 18 de ejecución mantienen sus alcances separados. Este documento no ordena nuevas APIs, reparación de tareas ni escrituras desde la política.
