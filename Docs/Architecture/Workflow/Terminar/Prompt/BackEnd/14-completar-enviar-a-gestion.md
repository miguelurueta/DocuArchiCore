# Prompt 14 — Completar Enviar a gestión sin conector

## ROL ESPERADO

Actúa como arquitecto y desarrollador backend senior .NET 10 especializado en Workflow,
Radicación, Dapper, concurrencia, criptografía aplicada, idempotencia y transacciones
atómicas. Implementa la capacidad `WorkflowManagedDestination` con cambios focales,
preservando estrictamente la terminación manual por conectores que ya está probada.

Antes de modificar código:

1. Inspecciona completamente el servicio de preparación y terminación actual.
2. Confirma las rutas físicas y el estado de los repositorios satélite.
3. Revisa las pruebas vigentes de transición manual, idempotencia, concurrencia,
   atomicidad, auditoría, eventos y notificaciones.
4. Contrasta en sólo lectura las reglas funcionales del legado indicadas aquí.
5. Comprueba que la corrección del contrato canónico de `tokenVersion` esté aplicada o
   intégrala sin crear un segundo tipo de token de concurrencia.

No reescribas el motor completo ni conviertas la rama manual en una implementación
nueva.

## DECISIONES FUNCIONALES CERRADAS

Las siguientes decisiones son obligatorias y no deben reinterpretarse durante la
implementación:

1. `Enviar a gestión` es una terminación Workflow iniciada por una persona y confirmada
   explícitamente; no es una transición automática silenciosa.
2. No requiere ni utiliza conector Ruta o Flujo.
3. No se debe crear un conector ficticio, oculto, sintético o exclusivo para cada
   destinatario gestionado.
4. El backend calcula usuario Workflow, grupo y actividad destino desde persistencia
   confiable.
5. La respuesta es obligatoria. Debe existir una única respuesta relacionada con el
   radicado/tarea, estar completa y confirmada.
6. No puede haber solicitudes de aprobación pendientes para esa respuesta.
7. El frontend no envía usuario, grupo, actividad, ruta, plantilla, respuesta ni destino
   como datos autoritativos.
8. Preview y confirmación usan el mismo resolvedor funcional. Al confirmar, el backend
   vuelve a consultar y validar todo.
9. El token de preview es opaco, autenticado, temporal y no sustituye autorización,
   concurrencia ni revalidación.
10. La rama manual con `idConector` conserva exactamente su comportamiento.
11. La transición gestionada es `Normal`: cierra el estado activo, crea una sucesora
    dirigida al destino calculado y actualiza el estado de Radicación de `0` a `2` en la
    misma transacción atómica.
12. Para la rama gestionada, la fuente autoritativa es
    `ra_respuesta_radicado.ID_REMIT_DEST_INT`. En la plantilla base, el contrato físico
    histórico preservado por el escritor moderno guarda el responsable interno en
    `Destinatario_Externo_id_Dest_Ext` y el tercero externo en
    `Remit_Dest_Interno_id_Remit_Dest_Int`; no inferir la semántica por el nombre físico.
13. La relación autoritativa con Workflow es
    `remit_dest_interno.Relacion_Workflow -> usuario_workflow.idU_suario`. No utilizar
    `usuario_workflow.Relacion_Gestion` para elegir el destinatario de esta operación.

## CONTEXTO ACTUAL

El contrato HTTP ya permite dos formas mutuamente excluyentes:

```text
Manual
  -> tokenVersion + idConector

ManagedDestination
  -> tokenVersion + policyVersion + managedDestinationPreviewToken
```

El controller acepta superficialmente la segunda forma, pero la preparación actual la
rechaza porque sólo admite selección manual:

```csharp
if (!command.HasManualSelection || command.ConnectorId is not > 0)
    return Unavailable();
```

Además, el servicio central presupone actualmente que toda terminación dispone de un
conector: vuelve a resolver conectores, selecciona uno, valida sus reglas y exige
`ManagedConnectorId > 0`. Ese acoplamiento debe separarse exclusivamente para la nueva
rama gestionada.

La infraestructura común que sí debe conservarse incluye:

- Autorización por claims y propietario efectivo.
- Tarea seleccionada y activa.
- Token/version de concurrencia.
- Unidad de trabajo transaccional.
- Bloqueo condicional de la tarea.
- Cierre de estado y creación de sucesora.
- Actualización condicional de Radicación.
- Auditoría.
- Idempotencia y replay.
- Rollback completo.

## RELACIÓN CON EL GATEWAY DE POLÍTICA

Esta tarea complementa el Prompt 13:

```text
GET política de terminación
  -> gateway real
  -> resolvedor compartido de destino gestionado
  -> etiqueta segura + token de preview + tokenVersion
  -> usuario confirma
  -> POST canónico de terminación
  -> mismo resolvedor vuelve a consultar
  -> compara intención protegida contra estado actual
  -> transición atómica
```

El gateway no duplica consultas ni reglas. Debe consumir el resolvedor creado en este
corte. No debe devolver `WorkflowManagedDestination` hasta que esta ejecución funcione
de extremo a extremo.

## EVIDENCIA MODERNA OBLIGATORIA

Revisar como mínimo:

```text
D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Models/
  Models/Radicacion/Terminar/RadicationCompletionPolicyModels.cs
  Models/Workflow/Terminar/CompleteWorkflowTaskModels.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.DTOs/
  DTOs/Radicacion/Terminar/RadicationCompletionPolicyDtos.cs
  DTOs/Workflow/Terminar/CompleteWorkflowTaskDtos.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/
  Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs
  Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs
  Service/Workflow/Terminar/CompleteWorkflowTaskService.cs
  Service/Workflow/Terminar/Errors/WorkflowTerminationErrors.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Repository/
  Repositorio/Radicacion/Terminar/RadicationCompletionPolicyRepository.cs
  Repositorio/Workflow/Terminar/WorkflowTerminationPreparationTaskRepository.cs
  Repositorio/Workflow/Terminar/WorkflowRadicacionPreparationRepository.cs
  Repositorio/Workflow/Terminar/WorkflowVirtualDestinationRepository.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api/
  Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs
  Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs
  Infrastructure/DependencyInjection/RadicacionTerminarServiceCollectionExtensions.cs
  Program.cs
```

Confirmar expresamente:

- `CompleteWorkflowTaskCommand.HasManagedDestinationSelection` ya diferencia la entrada
  gestionada.
- `TrustedWorkflowTerminationPreparation` contiene campos anticipados para gestión,
  pero todavía exige indirectamente un conector.
- `CompleteWorkflowTaskService` vuelve a resolver y validar conectores de forma global.
- El catálogo de ejecución no contiene todavía un resultado tipado específico para
  token de preview inválido o vencido.
- La política de Radicación no entrega actualmente un `tokenVersion` ejecutable para
  el modo gestionado, salvo que una corrección previa ya lo haya incorporado.
- Data Protection está configurado en el host; comprobar persistencia y compartición
  de llaves en el ambiente real antes de usar tokens protegidos entre instancias.

## EVIDENCIA LEGACY OBLIGATORIA — SÓLO LECTURA

Consultar:

```text
D:/imagenesda/DocuachiNet/DocuArchiNet/workflow/ClassWorkflow.vb
  Auto_terminar_flujo_documental
  Terminar_Tarea_Workflow_Bacth

D:/imagenesda/DocuachiNet/DocuArchiNet/radicador/
  WebFormRadicacionEntrante.aspx.vb
  ClassRaSolicitudesAprobacion.vb
  Class_ra_rad_estados_modulo_radicacion.vb

D:/imagenesda/DocuachiNet/DocuArchiNet/Gestion/Classgestionrespuesta.vb

D:/imagenesda/DocuachiNet/DocuArchiNet/workflow/
  Class_usuario_workflow.vb
  Class_Listado_Actividades_workflow.vb
```

La evidencia debe interpretarse así:

- El primer clic resuelve el destino y muestra una confirmación.
- La confirmación vuelve a validar respuesta y aprobaciones.
- `Auto_terminar_flujo_documental` obtiene el responsable desde la fila concreta de la
  plantilla mediante `Destinatario_Externo_id_Dest_Ext`.
- Después resuelve el usuario Workflow relacionado, exige usuario activo, obtiene su
  grupo y la actividad del grupo.
- La llamada observada a `Terminar_Tarea_Workflow_Bacth` usa `id_conector = 0`.
- Al completar, el legado actualiza el registro de
  `ra_rad_estados_modulo_radicacion` a estado `2`.

La lectura legacy de `Destinatario_Externo_id_Dest_Ext` coincide con el contrato físico
que preservan `RegistroPlantillaBuilder` y `CamposRadicacionRequestMap`:

```text
request.Destinatario.id_Remit_Dest_Int
  -> Destinatario_Externo_id_Dest_Ext
  -> responsable interno del trámite

request.Remitente.id_Dest_Ext
  -> Remit_Dest_Interno_id_Remit_Dest_Int
  -> remitente/tercero externo
```

Por tanto, no se debe escoger una columna por su nombre nominal ni aplicar fallback por
coincidencia de IDs. La rama gestionada usa el responsable confirmado en la respuesta;
la rama manual `USUARIORESPONSABLE` usa la columna física histórica de la plantilla.

No portar SQL concatenado, `Session`, WebForms, clases VB, scripts dinámicos ni manejo
de conexión del legado.

## OBJETIVO

Implementar `Enviar a gestión` de extremo a extremo para que:

1. La consulta de política resuelva un destino gestionado válido.
2. Devuelva al frontend una etiqueta segura, `tokenVersion`, `policyVersion`, un token
   opaco y el URI del comando canónico.
3. El frontend sólo confirme y reenvíe esos tokens junto con `Idempotency-Key`.
4. El POST autentique al actor, valide el token, vuelva a resolver toda la política y
   detecte cualquier cambio.
5. La ejecución cree la sucesora directamente con usuario, grupo y actividad calculados
   por el servidor, sin consultar ni inventar un conector.
6. El cierre Workflow y el cambio Radicación `0 -> 2` sean atómicos.
7. La ejecución manual por conector no cambie.

## MODELO DE RESOLUCIÓN COMPARTIDO

Crear un contrato interno explícito, con nombres ajustados a las convenciones reales,
por ejemplo:

```text
IWorkflowManagedDestinationResolver
ManagedDestinationResolutionRequest
ManagedDestinationResolution
```

El resultado exitoso debe contener datos internos confiables suficientes para construir
el preview y el plan de ejecución, sin convertirlos en campos HTTP autoritativos:

```text
IdEstadoRadicado
IdTareaWorkflow
IdEstadoTarea / tokenVersion canónico
IdUsuarioGestionActor
IdUsuarioWorkflowActor
IdRuta
IdActividadOrigen
Contexto de flujo efectivo, si existe
IdRespuesta
IdPlantilla
IdResponsableInternoDestino
IdUsuarioWorkflowDestino
IdGrupoWorkflowDestino
IdActividadDestino
EtiquetaDestino segura
PolicyVersion
Fingerprint determinista de la resolución
```

No es obligatorio usar exactamente una clase plana. Sí es obligatorio que preview y
ejecución consuman la misma lógica y puedan comparar la misma intención.

## ALGORITMO AUTORITATIVO

El resolvedor debe ejecutar, en este orden lógico, validaciones equivalentes y fallar
cerrado ante cero o múltiples filas donde se espera una:

```text
validar contexto y alias confiables
  -> validar exactamente un estado de Radicación con estado = 0
  -> validar id_tarea_workflow positivo y correspondencia exacta con el request
  -> cargar exactamente un estado Workflow seleccionado y activo
  -> validar propietario Workflow efectivo contra el actor autenticado
  -> resolver radicado y fila concreta de plantilla mediante metadatos allowlist
  -> exigir exactamente una respuesta relacionada
  -> validar pertenencia y correspondencia respuesta-radicado-tarea
  -> validar respuesta completa y confirmada
  -> comprobar cero aprobaciones pendientes
  -> leer ID_REMIT_DEST_INT de la única respuesta concreta y confirmada
  -> cargar exactamente un remit_dest_interno por id_Remit_Dest_Int
  -> exigir Relacion_Workflow positiva
  -> cargar exactamente un usuario_workflow por idU_suario = Relacion_Workflow
  -> exigir usuario Workflow destino activo
  -> exigir grupo Workflow destino válido
  -> resolver exactamente una actividad destino válida para la ruta efectiva
  -> construir etiqueta segura y fingerprint
```

Ningún identificador dinámico de tabla o columna puede provenir del navegador. Para la
tabla de plantilla usar exclusivamente el nombre registrado por Radicación, validado
con allowlist estricta y dialecto/repositorio especializado.

## RESPUESTA OBLIGATORIA

La modalidad gestionada no puede continuar sin respuesta.

Implementar una evaluación tipada que distinga, como mínimo:

- Respuesta ausente.
- Respuesta duplicada o ambigua.
- Respuesta perteneciente a otro radicado/tarea.
- Respuesta no confirmada.
- Respuesta incompleta según el tipo efectivo.
- Aprobaciones pendientes.
- Configuración de respuesta inválida.

La evaluación debe considerar las reglas persistidas vigentes y los campos efectivos
del registro, incluyendo cuando corresponda:

- `FECHA_RESPUETA` presente.
- Radicado de respuesta requerido y presente.
- Documento/plantilla de respuesta requerido y presente.
- Requisitos del tipo de envío físico o electrónico.
- Estado de confirmación aplicable.

No conservar el bypass legacy que permitía continuar cuando no existía respuesta para
el usuario. La decisión vigente exige respuesta.

Para aprobaciones, exigir que no exista ninguna solicitud relacionada con la respuesta
cuya decisión/fecha de aprobación siga pendiente. La consulta debe estar parametrizada
y limitada por el identificador confiable de respuesta, no sólo por usuario.

## RESOLUCIÓN DEL DESTINO

La fuente funcional de `Enviar a gestión` es:

```text
registro de Radicación
  -> respuesta única, completa y confirmada del radicado/tarea
  -> ra_respuesta_radicado.ID_REMIT_DEST_INT
  -> remit_dest_interno.id_Remit_Dest_Int
  -> remit_dest_interno.Relacion_Workflow
  -> usuario_workflow.idU_suario
  -> usuario Workflow activo
  -> grupo Workflow
  -> actividad destino compatible con la ruta efectiva
```

`WorkflowVirtualDestinationRepository.ResponsibleUser` comparte la resolución
`remit_dest_interno -> usuario_workflow`, pero su fuente es la plantilla base. No debe
reutilizarse como fuente de la rama gestionada: ésta parte de
`ra_respuesta_radicado.ID_REMIT_DEST_INT` y añade respuesta obligatoria, aprobaciones,
compatibilidad con la ruta efectiva y revalidación durante la ejecución.

Consulta conceptual de la relación de destino:

```sql
SELECT uw.idU_suario,
       uw.Nombre_Usuario,
       uw.ESTADO_USUARIO,
       uw.Grupos_Workflow_Id_Grupo
FROM remit_dest_interno rdi
INNER JOIN usuario_workflow uw
        ON uw.idU_suario = rdi.Relacion_Workflow
WHERE rdi.id_Remit_Dest_Int = @IdResponsableInterno;
```

La consulta real debe implementarse mediante los repositorios y el motor de acceso a
datos existentes, con parámetros, aliases confiables y límite defensivo de dos filas;
este SQL es únicamente una descripción del vínculo. Cero filas, más de una fila,
`Relacion_Workflow` nula/no positiva, usuario inactivo o grupo ausente hacen que el
destino gestionado no esté disponible.

No utilizar como destino:

- `Remit_Dest_Interno_id_Remit_Dest_Int` de la plantilla base: bajo el contrato físico
  preservado representa al tercero externo y una colisión numérica con
  `remit_dest_interno` podría enrutar al usuario equivocado.
- `Destinatario_Externo_id_Dest_Ext` como sustituto de la respuesta en la rama
  gestionada; esa columna sí representa al responsable interno en la plantilla, pero
  `Enviar a gestión` exige el responsable confirmado en `ra_respuesta_radicado`.
- `usuario_workflow.Relacion_Gestion`, porque esa relación se usa actualmente para
  resolver identidad Gestión–Workflow del actor autenticado, no como fuente
  autoritativa del responsable interno seleccionado en el radicado.

La etiqueta enviada al frontend puede contener el nombre visible del usuario y la
actividad/área, siguiendo las reglas de privacidad existentes. No incluir IDs internos,
alias, nombres de tabla o información de conexión.

## TOKEN DE PREVIEW GESTIONADO

Definir un servicio dedicado, por ejemplo:

```text
IManagedDestinationPreviewTokenService
Issue(...)
Validate(...)
```

Usar el mecanismo criptográfico aprobado del host, preferiblemente ASP.NET Core Data
Protection con protector de tiempo limitado y un `purpose` exclusivo y versionado.
No implementar criptografía casera.

El token protegido debe quedar ligado, como mínimo, a:

```text
schema/version del token
policyVersion
idEstadoRadicado
idTarea
idEstadoTarea o tokenVersion canónico
usuario de gestión actor
usuario Workflow actor
ruta y actividad origen
usuario Workflow destino
grupo destino
actividad destino
idRespuesta
fingerprint de la resolución
fecha de emisión y expiración
```

Reglas obligatorias:

- Duración corta y configurable; no hardcodear una duración sin configuración y prueba.
- Validar propósito, versión, expiración e integridad.
- No registrar el token ni su contenido.
- No usar la información descifrada como autorización suficiente.
- Después de validar criptográficamente, volver a ejecutar el resolvedor y comparar los
  campos/fingerprint relevantes.
- Cualquier cambio de tarea, respuesta, aprobación, destino, grupo, actividad, actor,
  política o estado de Radicación invalida el preview.
- Llaves de Data Protection persistentes y compartidas entre instancias que puedan
  atender preview y confirmación. Si el despliegue no garantiza un key ring compartido,
  detener la activación y reportar el gate operativo; no degradar a token sin firma.

Agregar un resultado tipado y un error público estable:

```text
WORKFLOW_COMPLETION_PREVIEW_TOKEN_INVALID
```

Debe cubrir token alterado, vencido, con propósito/versión incorrectos o incompatible
con el contexto actual. No exponer la causa criptográfica detallada.

## CONTRATO HTTP

La política gestionada debe proporcionar lo necesario para ejecutar el POST sin una
consulta de conectores:

```json
{
  "policyVersion": "...",
  "mode": "WorkflowManagedDestination",
  "workflow": {
    "taskId": "123",
    "tokenVersion": "<tipo canónico aprobado>",
    "managedDestinationPreview": {
      "destinationLabel": "Usuario - Actividad",
      "previewToken": "opaque"
    }
  },
  "nextAction": {
    "operation": "CompleteWorkflowTask",
    "commandUri": "/api/workflow/tareas/123/terminaciones"
  }
}
```

Usar el tipo final aprobado para `tokenVersion` por la corrección contractual previa.
No mantener un `string` en preview y un `long` en ejecución.

El POST conserva una única ruta canónica:

```http
POST /api/workflow/tareas/{idTarea}/terminaciones
Idempotency-Key: <uuid>
```

Body gestionado:

```json
{
  "tokenVersion": "<tipo canónico aprobado>",
  "policyVersion": "...",
  "managedDestinationPreviewToken": "opaque"
}
```

No agregar `idConector`, `idUsuarioDestino`, `idGrupoDestino`, `idActividadDestino`,
`idRespuesta`, alias ni ruta al body gestionado.

## DESACOPLAR LA EJECUCIÓN DEL CONECTOR

Modelar explícitamente dos clases de preparación, mediante un discriminador tipado o
subtipos inmutables equivalentes:

```text
ManualConnector
  -> conserva ConnectorContext, ConnectorId, conector, reglas y comportamiento actual

ManagedDestination
  -> no contiene ConnectorId
  -> contiene plan de sucesora calculado por servidor
  -> contiene transición Radicación 0 -> 2
  -> contiene evidencia/fingerprint de preview validado
```

Requisitos:

- Eliminar la exigencia `ManagedConnectorId > 0` solamente para la rama gestionada.
- No relajar `ConnectorId > 0` para la rama manual.
- `CompleteWorkflowTaskService` sólo debe resolver conector y ejecutar
  `ITransitionRuleValidator` cuando la preparación sea `ManualConnector`.
- La rama gestionada utiliza las validaciones específicas de respuesta, aprobaciones y
  destino; no pasa por reglas de un conector inexistente.
- No crear un objeto `ResolvedTransitionConnector` sintético para satisfacer firmas.
- No duplicar el código transaccional completo. Extraer únicamente una abstracción
  común de plan/ejecución si es necesario para que ambas ramas compartan bloqueo,
  cierre, sucesora, Radicación, auditoría, idempotencia y rollback.
- Las pruebas de la rama manual deben ejecutarse sin cambios de resultado.

## EVENTOS Y NOTIFICACIONES

En este corte, la rama gestionada no debe inferir flags, reglas, eventos o correo desde
un conector inexistente.

- No ejecutar eventos configurados exclusivamente por conector.
- No crear outbox de conector ficticio.
- No activar correo por un flag inexistente.
- Registrar la notificación como `NotRequested` salvo que exista una política explícita
  y aprobada para destino gestionado.
- Mantener sin cambios eventos y notificaciones de la rama manual.

Si el modelo de auditoría o evento exige obligatoriamente `ConnectorId`, ampliarlo de
forma tipada para admitir `ManagedDestination` con `ConnectorId = null` y un origen de
operación explícito. No usar `0` como conector mágico.

## TRANSACCIÓN ATÓMICA

Antes de abrir la transacción deben estar resueltos:

- Autorización.
- Tarea activa y versión esperada.
- Respuesta completa.
- Ausencia de aprobaciones.
- Destino gestionado.
- Token de preview válido y coincidente.
- Topología atómica WF/Radicación.

Dentro de una única unidad de trabajo:

```text
reservar/verificar idempotencia
  -> bloquear estado activo por idTarea + tokenVersion
  -> revalidar propietario y contexto bloqueado
  -> cerrar exactamente una fila activa
  -> crear exactamente una sucesora con usuario/grupo/actividad gestionados
  -> actualizar Radicación condicionalmente estado 0 -> 2
  -> insertar auditoría tipada ManagedDestination
  -> completar idempotencia
  -> COMMIT
```

Cero o más de una fila afectada donde se espera una implica rollback y conflicto. No
permitir que Workflow confirme si Radicación no pudo cambiar de `0` a `2`, ni viceversa.

El replay con la misma `Idempotency-Key` y el mismo payload debe devolver el resultado
confirmado sin crear otra sucesora. Preservar el replay aunque la tarea ya esté cerrada;
no dejar que la expiración posterior del token oculte un resultado ya comprometido.

## AUTORIZACIÓN Y CONCURRENCIA

- Obtener el actor Workflow desde claims confiables.
- Comprobar coherencia con la relación Gestión–Workflow usada durante el preview.
- La tarea debe estar seleccionada, activa y pertenecer al actor efectivo.
- El `idEstadoRadicado` vinculado debe seguir siendo el mismo y continuar en estado `0`.
- El estado/version de tarea debe coincidir con `tokenVersion`.
- La tarea bloqueada debe mantener ruta, actividad origen y contexto de flujo.
- El destino debe seguir siendo idéntico después de recalcular.
- Ante cambio concurrente, devolver `409` sin escrituras parciales.

## ERRORES MÍNIMOS

Conservar los errores existentes y agregar/mantener resultados tipados para:

| Código | Condición |
|---|---|
| `WORKFLOW_COMPLETION_PREVIEW_TOKEN_INVALID` | Token alterado, vencido o incompatible. |
| `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE` | Destino ausente, ambiguo, inactivo o inconsistente. |
| `WORKFLOW_RESPONSE_REQUIRED` | No existe exactamente una respuesta aplicable. |
| `WORKFLOW_RESPONSE_INCOMPLETE` | La respuesta no está confirmada o incumple requisitos. |
| `WORKFLOW_RESPONSE_APPROVAL_PENDING` | Existe una aprobación pendiente. |
| `WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE` | La tarea no está disponible. |
| `WORKFLOW_TASK_ACCESS_DENIED` | El actor no es propietario efectivo. |
| `WORKFLOW_TASK_CONCURRENCY_CONFLICT` | Cambió tarea, radicado o plan durante la confirmación. |
| `WORKFLOW_ATOMICITY_UNAVAILABLE` | No es posible confirmar WF y Radicación juntos. |

Usar los nombres exactos existentes si ya hay equivalentes aprobados. No devolver SQL,
excepciones, rutas físicas, configuración, contenido del token ni detalles que permitan
enumerar tareas o destinos.

## RESTRICCIONES CRÍTICAS

- No modificar frontend.
- No exigir ni crear un conector para `Enviar a gestión`.
- No usar `ManagedConnectorId = 0` como valor mágico.
- No debilitar la validación de conectores manuales.
- No cambiar filtros, reglas o resultados de la rama manual.
- No reutilizar el resolvedor virtual con una semántica de destinatario diferente.
- No aceptar destino ni alias desde HTTP.
- No confiar sólo en el token: siempre recalcular.
- No omitir la respuesta obligatoria.
- No permitir aprobaciones pendientes.
- No ejecutar scripts dinámicos legacy.
- No usar WebForms, `Session`, `HttpContext.Current`, `DataSet`, SQL concatenado ni
  clases del repositorio antiguo.
- No separar la actualización Workflow y Radicación en commits independientes.
- No registrar tokens o datos personales innecesarios.
- Propagar `CancellationToken` hasta los repositorios y la unidad de trabajo.

## PRUEBAS OBLIGATORIAS

### Resolución gestionada

1. Tarea activa, autorizada y relacionada con un único estado de Radicación.
2. Rechazo por tarea ausente, cerrada, no seleccionada, ambigua o de otro propietario.
3. Rechazo por relación tarea–Radicación ausente, duplicada o contradictoria.
4. Rechazo cuando no existe respuesta.
5. Rechazo cuando existen varias respuestas aplicables.
6. Rechazo por respuesta sin confirmar o incompleta.
7. Rechazo por aprobación pendiente.
8. Rechazo por plantilla ausente o nombre dinámico no permitido.
9. Lectura exacta de `ra_respuesta_radicado.ID_REMIT_DEST_INT` desde la respuesta única.
10. Verificación de que ninguna columna nominal de la plantilla sustituye el responsable
    confirmado por la respuesta en la rama gestionada.
11. Rechazo por responsable interno inexistente o duplicado.
12. Rechazo por `remit_dest_interno.Relacion_Workflow` ausente, cero o inválida.
13. Rechazo por usuario Workflow destino inexistente, duplicado o inactivo.
14. Verificación de la relación exacta
    `remit_dest_interno.Relacion_Workflow -> usuario_workflow.idU_suario`.
15. Rechazo por grupo o actividad destino ausente/ambigua/incompatible con la ruta.
16. Éxito con etiqueta segura y sin IDs de destino en el DTO público.

### Token

1. Emisión con propósito y versión correctos.
2. Validación exitosa dentro de vigencia.
3. Token alterado, truncado, de otro propósito o versión: rechazado.
4. Token vencido: rechazado.
5. Token de otra tarea, usuario, radicado o ambiente: rechazado.
6. Cambio de respuesta, aprobación, destino, grupo, actividad, tarea o política después
   del preview: rechazado al recalcular.
7. El token nunca aparece en logs ni errores.

### Preparación y ejecución

1. Comando gestionado no consulta `ITransitionConnectorResolver`.
2. Comando gestionado no ejecuta `ITransitionRuleValidator` de conectores.
3. Comando gestionado crea una sucesora con usuario, grupo y actividad calculados.
4. Comando gestionado actualiza Radicación exactamente de `0` a `2`.
5. Fallo al cerrar tarea produce rollback total.
6. Fallo al crear sucesora produce rollback total.
7. Fallo al actualizar Radicación produce rollback de Workflow y auditoría.
8. Cambio concurrente devuelve conflicto sin segunda sucesora.
9. Reintento con misma idempotency key devuelve replay canónico.
10. Misma key con payload diferente devuelve conflicto.
11. No se genera correo, evento ni outbox dependiente de conector.
12. Auditoría identifica la operación gestionada sin conector ficticio.

### Regresión manual

Ejecutar toda la suite existente de terminación manual y demostrar:

1. Sigue exigiendo `idConector > 0`.
2. Sigue revalidando el conector contra tarea, ruta/flujo y permisos.
3. Sigue aplicando reglas del conector.
4. Conserva finalización, eventos y notificaciones actuales.
5. Conserva idempotencia, concurrencia y atomicidad.
6. Ninguna respuesta HTTP existente cambia para solicitudes manuales válidas.

### Contrato y DI

- JSON gestionado rechaza campos no permitidos.
- Selección manual y gestionada siguen siendo mutuamente excluyentes.
- La política devuelve `tokenVersion` con el tipo canónico.
- El POST acepta el token producido por la política.
- Todos los resolvedores, protectores y repositorios se resuelven desde DI.
- Preview no realiza escrituras.

## VERIFICACIÓN TÉCNICA

Ejecutar como mínimo, ajustando los filtros a los nombres reales:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~ManagedDestination"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RadicationCompletionPolicy"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~CompleteWorkflowTask"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~WorkflowTerminationPreparation"
```

Compilar todos los proyectos modificados en orden de dependencia. Si el multi-repo
impide un único comando, reportar cada build y prueba por separado.

Reportar:

- Comandos exactos.
- Proyectos compilados.
- Pruebas aprobadas, fallidas y omitidas.
- Evidencia de regresión manual.
- Limitaciones reproducibles.
- Estado del key ring de Data Protection en el ambiente objetivo.

## DOCUMENTACIÓN

Actualizar la documentación técnica existente de Workflow/Terminar y
Radicación/TerminarTarea. Registrar explícitamente:

- Que `Enviar a gestión` no utiliza conector.
- La cadena autoritativa de resolución del destino.
- La obligatoriedad de respuesta y ausencia de aprobaciones pendientes.
- El contrato de token, expiración y revalidación.
- La actualización atómica de Radicación `0 -> 2`.
- La separación entre preparación manual y gestionada.
- La ausencia de eventos/notificación derivados de conector en este corte.
- Estrategia de concurrencia, idempotencia y replay.
- Riesgos operativos del key ring compartido.

No crear documentación paralela cuando ya exista una sección canónica.

## CRITERIOS DE ACEPTACIÓN

- La política puede devolver un preview gestionado realmente ejecutable.
- El preview contiene etiqueta segura, token temporal, `policyVersion`,
  `tokenVersion` y URI canónica.
- No se solicita ni persiste un conector para esta modalidad.
- El backend exige una única respuesta válida, completa y confirmada.
- No existen aprobaciones pendientes al previsualizar ni al confirmar.
- Usuario, grupo y actividad destino se calculan exclusivamente en servidor.
- El POST vuelve a resolver toda la política y compara el preview.
- Token alterado, vencido o desactualizado se rechaza sin escrituras.
- La sucesora se crea con el destino gestionado correcto.
- Workflow y Radicación `0 -> 2` confirman o revierten juntos.
- Idempotencia y concurrencia conservan sus garantías.
- La rama manual mantiene todos sus resultados y pruebas existentes.
- No se crean conectores ni objetos sintéticos para satisfacer el motor.
- No se generan eventos o notificaciones de conector para la rama gestionada.
- Build, pruebas focales y regresión finalizan correctamente.

## FUERA DE ALCANCE

- Implementar o modificar `CloseRadication`.
- Modificar `TomarRadicadoPendiente`.
- Cambiar la matriz de módulos 2 y 3.
- Cambiar las reglas de conectores Ruta/Flujo.
- Corregir límites de conectores o filtros de preview manual en este mismo cambio.
- Crear conectores administrados en base de datos.
- Implementar notificación específica para destino gestionado sin una política aprobada.
- Modificar frontend.
- Ejecutar pruebas contra producción.

## ENTREGABLE FINAL

Entregar:

1. Lista de archivos modificados por repositorio.
2. Contratos del resolvedor y token gestionado.
3. Evidencia de resolución de respuesta, aprobaciones y destino.
4. Evidencia de que la ejecución gestionada no consulta conectores.
5. Evidencia de transición atómica y actualización Radicación `0 -> 2`.
6. Pruebas de token alterado, vencido y desactualizado.
7. Pruebas de rollback, concurrencia e idempotencia.
8. Resultado completo de regresión manual.
9. Documentación actualizada y riesgos residuales.
