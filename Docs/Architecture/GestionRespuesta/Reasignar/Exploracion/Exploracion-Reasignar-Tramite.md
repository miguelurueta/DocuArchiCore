# Exploración consolidada: reasignación de trámites de correspondencia

Fecha de exploración: 2026-10-28.

Estado: exploración de código y propuesta arquitectónica; no constituye implementación, contrato aprobado ni certificación de pruebas.

## 1. Objetivo y alcance

Reconstruir la reasignación del repositorio antiguo, contrastarla con los repositorios actuales y definir puntos de reutilización e integración con TerminarTarea, preservando el comportamiento existente.

Esta consolidación incluye búsqueda de destinatarios, permiso de reasignación, validaciones de negocio, persistencia, concurrencia, auditoría, notificación y diagramas exclusivamente en texto. No modifica código, bases de datos, permisos, Jira ni despliegues.

No hay SCRUM asignado a esta exploración. La futura implementación debe documentarse en su propia carpeta identificada por SCRUM y enlazar este análisis y los antecedentes; no acumular sus evidencias en documentación de otra implementación.

## 2. Fuentes y trazabilidad

Repositorio antiguo: `D:\imagenesda\DocuachiNet\DocuArchiNet`.

Archivos principales del legado:

- `Gestion_correspondencia/Class_gestion_correspondencia.vb`.
- `Gestion_correspondencia/Class_Lista_tramites_por_responder.vb`.
- `Gestion_correspondencia/WebForm_interface_gestion_tramite.aspx` y `.aspx.vb`.
- `js/gestion_correspondencia/WebForm_interface_gestion_tramite.js`.
- `webservice/WebService_gestion_correspondencia.asmx.vb`.
- `webservice/WebServiceWorkflow.asmx.vb`.
- `Gestion/Classgestionrespuesta.vb`.
- `workflow/ClassWorkflow.vb`.
- `radicador/ClassRaSolicitudesAprobacion.vb`.

Checkouts actuales inspeccionados, con HEAD observado durante la exploración:

| Repositorio | HEAD |
|---|---|
| DocuArchiCore | `cb1e5af9` |
| DocuArchi.Api | `9064503` |
| MiApp.Services | `2af1435` |
| MiApp.Repository | `2b3a68b` |
| MiApp.DTOs | `373868c` |
| MiApp.Models | `4ad97d6` |
| DocuArchiCore.Abstractions | `d320815` |
| DocuArchiCore.react | `e151f131` |

Son referencias de los checkouts locales inspeccionados, no afirmaciones de código desplegado. Había cambios locales ajenos en el coordinador y en `DocuArchi.Api.csproj.user`; no se modificaron. El frontend inspeccionado está en `D:\imagenesda\GestorDocumental\DocuArchiCore.react`.

Antecedentes que deben conservarse:

- [Prompt 08: reasignación coordinada Workflow/Radicación](../../../Workflow/Terminar/Prompt/BackEnd/08-reasignacion-workflow-radicacion.md).
- [Paquete backend de Terminar](../../../Workflow/Terminar/Prompt/BackEnd/README.md).
- [Regla de diagnóstico de errores API: ERR-01 a ERR-08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md).

## 3. Comportamiento del repositorio antiguo

### 3.1. Reasignar a otro usuario

```text
Botón por fila / menú Reasignar
  -> selector de un usuario Workflow, buscado por nombre o cargo
  -> JavaScript Service_reasignar_tramite(id_tarea_, usuario_tokenize_)
  -> WebService_gestion_correspondencia.Service_reasigna_tramite(
       id_tarea, usuario_tokenize)
  -> Class_gestion_correspondencia.Pre_reasigna_tarea_gestion_correspondencia(
       id_tarea, id_usuario_workflow, id_flujo_trabajo,
       id_actividad_flujo_trabajo, id_usuario_workflow_flujo_trabajo,
       usuario_autoriza, resultado_correo)
  -> Classgestionrespuesta.Reasigna_respuesta_envia_tarea_usuario_batch(...)
  -> ClassWorkflow.Terminar_Tarea_Workflow_Bacth(..., estado_actividad = 0)
  -> guardar / notificar / retirar fila de bandeja
```

Validaciones observadas:

1. `REASIGNA_RESPUESTA_TRAMITE` en sesión; rechazo si vale cero.
2. El destinatario Workflow no puede ser el mismo usuario conectado.
3. Destinatario informado; comprobación explícita del centinela `-1`.
4. Sin solicitudes de aprobación pendientes de decisión.
5. Tarea con radicado y respuesta relacionada.
6. Respuesta sin `FECHA_RESPUETA` informada.
7. Destinatario con grupo y actividad Workflow relacionados.
8. Destinatario con usuario de gestión relacionado.
9. El actor de gestión debe ser el responsable actual de la respuesta.

La búsqueda antigua `GetLista_usuarios_workflow_tokenize(DName)` filtra nombre/cargo y `ESTADO_USUARIO=1`, con límite 100. La selección es de un usuario. El buscador por sí mismo no garantiza elegibilidad de negocio.

Escrituras observadas:

| Tabla | Efecto |
|---|---|
| `ra_respuesta_radicado` | Cambia `ID_REMIT_DEST_INT`, área, nombre y cargo responsables; el UPDATE antiguo filtra solo por `RADICADO`. |
| `ra_log_respuesta_radicado` | Inserta trazabilidad de reasignación, actor, fecha, IP y afectado. |
| `estados_tarea_workflow` | Cierra el estado previo e inserta otro para la misma tarea, con actividad/usuario destino. |
| `ra_cd_documentos_compartidos` | Cambia responsable de colaboraciones del radicado con `TIPO_REGISTRO_COMPARTIDO=3`. |

Este recorrido conserva radicado e identificador de tarea. No se observó copia ni movimiento del archivo físico como parte de la reasignación.

**Diferencia funcional confirmada para el desarrollo nuevo:** el usuario indicó que no es necesario que exista una respuesta relacionada. El requisito histórico del punto 5 no se traslada al nuevo flujo. La tarea Workflow activa y autorizada es la base de la operación; la respuesta es opcional. Véase sección 5.1.

El correo se intenta después del commit de la respuesta. Un fallo de notificación puede devolver éxito de negocio y advertencia separada.

### 3.2. Asumir el trámite: operación distinta

La opción `R-T-D`, rotulada «Asumir el trámite», utiliza `Reasigna_respuesta_tarea_manual(...)`. Asigna la responsabilidad de la respuesta al usuario de gestión conectado y notifica al responsable relevado. Su función no realiza el traslado Workflow de la reasignación ordinaria.

Exige `REASIGNA_RESPUESTA_TRAMITE` al abrir la opción. Si falta `REASIGNA_TAREA_WORKFLOW`, pide credenciales y valida autorización con `Valida_usuario_administrador_general(..., "reasigna_documento")`; disponer de ese permiso evita esa solicitud adicional. No trasladar automáticamente esta regla a reasignar a otro usuario ni introducir contraseñas de terceros en la nueva API sin diseño explícito.

### 3.3. Riesgos del legado que no deben reproducirse

- Respuesta/colaboraciones y Workflow confirman transacciones independientes; existe riesgo de consistencia parcial.
- `Terminar_Tarea_Workflow_Bacth` tiene salidas anticipadas `YES` antes de modificar Workflow ante ciertos fallos de consultas auxiliares.
- UPDATE por radicado sin propietario/versión esperados en la condición de escritura.
- SQL concatenado y exposición de SQL o `ex.Message` en algunos errores.
- El texto del correo de reasignación usa datos del destinatario al identificar quién reasignó.

## 4. Comparativo y reutilización

| Capacidad | Estado actual inspeccionado | Decisión de reutilización |
|---|---|---|
| Acción en bandeja | `WorkflowInboxService.BuildMenuActions()` publica `reasignar_tramite` y `id_tarea`. | Conservar integración contextual. La acción no acredita mutación. |
| Apertura del modal | `GestionCorrespondencia.handleTableAction({ actionId, row })` guarda contexto y abre modal. | Reutilizar. |
| Selector | `ReasignarRespuestaModal` usa `RESPONSABLE_SUGGESTIONS`, lista fija de correos. | Reutilizar presentación; sustituir fuente y valores por candidatos reales. |
| Enviar | `onSubmit={() => setIsReasignarOpen(false)}`; el modal muestra confirmación local. | Conectar POST y mostrar éxito solo tras respuesta confirmada. |
| API de reasignación | No se localizó controller, DTO ni ejecutor específico en los checkouts revisados. | Implementar contrato separado. |
| Permisos | Existen modelos, claims y metadatos de permisos Workflow. | Reutilizar nombres e infraestructura; aplicar autorización por objeto. |
| Actor Gestión/Workflow | `WorkflowPreviewAuthorizationService.ResolveAsync(ct)`. | Reutilizar con controles de vigencia y acceso necesarios. |
| Tarea activa | `WorkflowTaskPreviewRepository.FindActiveAsync(...)`. | Reutilizar lectura; no asumir que autoriza propietario/empresa/área. |
| Respuesta y aprobaciones | `WorkflowManagedDestinationRepository.ResolveResponseAsync(...)`, `HasPendingApprovalAsync(...)`. | Respuesta opcional: ausencia comprobada permite continuar; validaciones y escritura de respuesta solo si existe. Distinguir ausencia de error/ambigüedad. |
| Relaciones de destino | `ResolveDestinationAsync(...)`; usuario activo, grupo y actividad de ruta. | Reutilizar comprobaciones; falta búsqueda contextual autorizada. |
| Evaluación de respuesta | `WorkflowManagedResponseEvaluator` pertenece a requisitos de terminación. | Reutilizar datos, no aplicar íntegramente sus reglas a reasignación. |
| Atomicidad | `IWorkflowTransitionUnitOfWork` y `WorkflowTransitionScope`, MySQL/SQL Server. | Reutilizar conexión/transacción; ampliar elegibilidad a tablas participantes. |
| Concurrencia | `IWorkflowTaskTransitionRepository.LockActiveAsync(...)`. | Reutilizar bloqueo y versión; coordinar además respuesta y aprobaciones. |
| Persistencia de estado | `IWorkflowStateRepository.CreateStateAsync(...)`. | Reutilizar para crear otro estado de la misma tarea; decisión confirmada por el usuario. Verificar cierre y campos específicos. |
| Idempotencia | `WorkflowIdempotencyRepository`, acoplado a `CompleteWorkflowTaskResult` y cierre. | Adaptar contrato o implementar variante específica con intención diferenciada. |
| Auditoría | `TrustedWorkflowTerminationAudit` describe terminación. | Reutilizar patrón, no forzar reasignación dentro de ese significado. |
| Colaboraciones | No se localizó comando equivalente de transferencia. | Añadir escritura focal dentro del scope compartido. |
| Notificación | `WorkflowTaskNotificationDispatcher.DispatchAsync(...)`. | Adaptar contexto/mensaje; despacho condicionado por configuración. |
| Errores | Catálogo, factoría y diagnóstico de terminación existentes. | Reutilizar estructura; códigos/mensajes de reasignación propios. |

Advertencia de reutilización: `ServiceSolicitaEstructuraRespuesta.SolicitaEstructuraRespuestaIdTareaAsync(...)` puede reparar `ID_TAREA_WF` por radicado cuando no encuentra respuesta por tarea. No usar el servicio completo como lectura de candidatos sin eliminar ese efecto del nuevo recorrido. Preferir lectores focales sin escrituras.

## 5. Permisos y seguridad

Permiso de reasignación ordinaria: `REASIGNA_RESPUESTA_TRAMITE`, equivalente actual `wf.respuesta.tramite.reasignar`.

`WorkflowClaimsBuilder.Build(PermisosUsuarioWorkflow p)` emite el claim cuando el flag vale 1. Esto no equivale a autorización por objeto ni garantiza revocación inmediata.

- Comprobar permiso en búsqueda y POST, incluso si el cliente llama directamente a la API.
- Ocultar o deshabilitar la acción en cliente sin usarlo como frontera de seguridad.
- Validar propietario, acceso por empresa/área, estado y candidato en servidor.
- No asumir bypass por rol «administrador»; cualquier excepción requiere política explícita.
- Revalidar autorización al confirmar. Si el permiso está en JWT, definir cómo detectar revocaciones: releer el mismo JWT no resuelve ese problema.
- Resolver actor, aliases y contexto desde servidor. No aceptar actividad, grupo, ruta o flags de balanceo como decisiones confiables del navegador.
- No extender privilegios existentes ni confundir permisos de Radicación con el permiso Workflow de este caso.

### 5.1. Decisión confirmada: respuesta relacionada opcional

La reasignación no exige una fila en `ra_respuesta_radicado`. Debe poder reasignarse una tarea autorizada sin respuesta relacionada, cerrar su estado actual e insertar otro para la misma tarea, con auditoría e idempotencia propias.

| Condición | Comportamiento requerido |
|---|---|
| Consulta correcta, sin respuesta relacionada | Continuar búsqueda y confirmación. No exigir `responseId`, no crear una respuesta artificial y no ejecutar UPDATE de respuesta. |
| Respuesta existente y consistente | Aplicar sus validaciones de estado, propietario y aprobaciones; transferir responsabilidad y datos asociados dentro del scope compartido. |
| Fallo de consulta, contexto ambiguo o relaciones inconsistentes | No convertirlo en «sin respuesta». Propagar error/conflicto y rechazar sin cambios parciales. |

La autorización y propiedad de la tarea se resuelven desde Workflow; no dependen de un responsable de respuesta inexistente. Las reglas adicionales de propietario de respuesta solo aplican si existe. Mantener permiso efectivo y aislamiento por objeto/empresa/área en ambas ramas.

Comprobar colaboraciones por su relación válida con el trámite/radicado y transferir las aplicables si existen; no hacerlas depender artificialmente de `responseId`. Cero respuestas o cero colaboraciones es válido cuando se ha comprobado su ausencia, no un error de cardinalidad.

Auditoría, idempotencia y correo deben identificar el evento por tarea/estados y actor/destino sin exigir ID de respuesta. Obtener los datos funcionales de notificación desde el trámite/Workflow cuando no haya respuesta; si faltan, informar/recuperar la notificación según su política, sin crear una respuesta para completar la plantilla.

### 5.2. Decisión confirmada: conservar siempre la ruta

El usuario confirmó que la ruta siempre es la misma. La reasignación conserva la ruta persistida de la tarea; no se admite destino de otra ruta ni cambio de ruta por configuración, privilegio o valor enviado desde el cliente. Las relaciones del candidato, su grupo y actividad deben validarse contra esa ruta. El alcance entre áreas de la misma ruta será controlado por una política configurable.

### 5.3. Esquema configurable de políticas: propuesta arquitectónica

Requisito confirmado: el sistema debe contemplar políticas de reasignación configurables. El siguiente esquema es una propuesta de diseño; sus modos, persistencia, precedencia y administración todavía deben acordarse antes de implementar.

Separar invariantes de reglas configurables. Una política no puede autorizar cambiar ruta, omitir el permiso específico, crear una tarea distinta, exigir siempre una respuesta, omitir el nuevo estado, romper atomicidad o eliminar auditoría. La configuración restringe las operaciones dentro de esas garantías.

Propuesta inicial de alcance de destinatarios:

| Modo propuesto | Destinatarios elegibles |
|---|---|
| `MismaArea` | Usuarios activos de la misma ruta cuyo usuario de Gestión pertenece al área del usuario de Gestión relacionado con el responsable Workflow actual de la tarea. No depende de una respuesta. |
| `AreasPermitidas` | Usuarios activos de áreas explícitamente autorizadas para el origen, siempre dentro de la misma ruta. Relaciones origen/destino referenciadas por ID. |
| `TodaLaRuta` | Usuarios activos de cualquier área autorizada del contexto empresarial dentro de la ruta actual. No habilita acceso entre empresas. |

No elegir un modo predeterminado silencioso: activar una configuración explícita. La lista efectiva de candidatos resulta de intersectar alcance empresarial/objeto, ruta actual, modo de áreas, usuario activo y relaciones Gestión/Workflow válidas, excluyendo al actor. La búsqueda y el POST consumen el mismo evaluador de política.

#### Fuente de área confirmada por el usuario

La relación autoritativa para resolver el área es usuario Workflow → usuario de Gestión → área. Los modelos inspeccionados la representan mediante `UsuarioWorkflow.Relacion_Gestion`, `RemitDestInterno.Id_Remit_Dest_Int` y `RemitDestInterno.Areas_Dep_Radicacion_Id_Areas_Dep`.

```text
ORIGEN
Tarea Workflow → responsable Workflow efectivo del estado actual
  → usuario_workflow.Relacion_Gestion
  → remit_dest_interno.Id_Remit_Dest_Int
  → remit_dest_interno.Areas_Dep_Radicacion_Id_Areas_Dep
  → área de origen para la política

DESTINO
Candidato Workflow activo de la MISMA ruta
  → usuario_workflow.Relacion_Gestion
  → remit_dest_interno.Id_Remit_Dest_Int
  → remit_dest_interno.Areas_Dep_Radicacion_Id_Areas_Dep
  → área de destino para la política

MismaArea      → área destino = área origen
AreasPermitidas → relación origen/destino autorizada por la política
TodaLaRuta     → sin restricción adicional por área,
                 conservando ruta, empresa y acceso permitido
```

Usar identificadores de área, no nombres ni el texto `UsuarioWorkflow.Area_Usuario`. No tomar como origen automáticamente el área del actor: si más adelante se autoriza a un supervisor, el origen sigue siendo el responsable efectivo de la tarea. Para tareas con flujo, reutilizar la resolución existente de responsable efectivo y rechazar asignaciones inconsistentes; si no existe responsable individual resoluble, no inventar un área y tratar ese caso mediante política explícita.

Validar relación y área existentes y consistentes. Un candidato sin relación/área válida no es elegible; un origen inconsistente bloquea la operación. No resolver la ausencia usando una respuesta ni un campo de nombre de área. La relación inversa `RemitDestInterno.Relacion_Workflow` también existe: comprobar consistencia cuando participe en el recorrido, sin elegir silenciosamente un sentido si ambos discrepan.

La búsqueda usa estas relaciones para filtrar antes de paginar. El POST las revalida con el estado y política vigentes. Probar cambio de área o relación entre búsqueda y confirmación y su coordinación transaccional. Registrar IDs de área origen/destino y versión de política en la evidencia del evento para conservar el contexto histórico frente a cambios posteriores del usuario de Gestión.

Propuesta de configuración versionada en BD: cabecera de política (identidad, empresa/contexto tenant, ruta, código, versión, estado y modo de destinos), asignaciones de alcance (actividad o área de origen opcionales) y detalle de áreas origen/destino permitidas. Son entidades conceptuales nuevas, no tablas ya existentes ni nombres definitivos. Usar claves foráneas/validaciones y activación atómica; no almacenar SQL, scripts ni expresiones arbitrarias como reglas.

Para un primer corte se recomienda una política activa por empresa/contexto y ruta. Si se requieren excepciones por actividad o área, definir precedencia explícita antes de incorporarlas: no seleccionar por orden de filas ni mezclar políticas con unión permisiva. Configuración ausente, inválida o ambigua bloquea búsqueda/confirmación con error controlado. La política no concede permisos a actores ni candidatos por sí sola.

El evaluador debe producir una decisión verificable: política/versión, alcance efectivo, permitido/bloqueado y motivos seguros. La referencia opaca del candidato vincula tarea, estado, actor, candidato y versión de política. Al confirmar se relee configuración vigente; si cambió una regla relevante, devolver conflicto y exigir búsqueda nueva. Coordinar la revisión de versión/activación con la transacción; comprobar solo antes del BEGIN deja una carrera.

Reutilización real: `RadicationCompletionPolicyService` ya separa lectura de datos y resolución de una política funcional, y `PoliticaPreparacionRespuesta.Resolver(...)` genera bloqueos ante configuración desconocida. Son patrones útiles, pero no un catálogo genérico de reasignación. `WorkflowActivityDestinationPolicyResolver` sigue reservado a los destinos Normal de terminación. No atribuir significado al campo existente `estado_reasignacion_correspondencia` sin acreditar su contrato y consumidores.

Pruebas previstas para la política: misma ruta obligatoria en todos los modos, ausencia de respuesta, fuente de área de tarea, aislamiento empresarial, permiso ausente, configuración ausente/ambigua, áreas excluidas, candidato alterado y cambio de versión entre búsqueda/confirmación. Pendientes de definir en pasos posteriores: reglas sobre actores excepcionales, respuesta existente, balanceo y notificación; no habilitarlas implícitamente mediante el modo de destinatarios.

### 5.4. Revisión arquitectónica: asignación de política por TipoDocEntrante

Análisis solicitado por el usuario; propuesta pendiente de aprobación. Tras inspeccionar el modelo y lectores de tipo de trámite, se recomienda asignar una política de reasignación al tipo concreto de trámite en vez de limitar la configuración a una política por ruta. Esto revisa la recomendación inicial de la sección 5.3, no cambia la decisión confirmada de ruta fija.

Evidencia en los checkouts:

- `MiApp.Models/Models/Radicacion/TipoTramite/TipoDocEntrante.cs` mapea `tipo_doc_entrante`, con PK `id_Tipo_Doc_Entrante`, plantilla, `id_ruta`, flujo/grupo configurados y opciones de respuesta, envío y firma. No contiene una política de reasignación implementada.
- `RaRadEstadosModuloRadicacion` incluye `id_tarea_workflow`, `tipo_doc_entrante_id_Tipo_Doc_Entrante` nullable y plantilla. `RegistroEstadoIniciallBuilder.Build(...)` prepara el ID de tipo para la inserción inicial; la asociación con tarea debe leerse del registro persistido ya vinculado, no del valor inicial cero del builder.
- `RadicationCompletionPolicyRepository.GetAsync(...)` ya relaciona estado de Radicación con `tipo_doc_entrante`; `RadicationCompletionPolicyRules.Evaluate(...)` deriva el modo de terminación de campos del tipo y comprueba consistencia de plantilla.
- `PreparacionRespuestaRepository.Politica(...)` obtiene configuración de firma/canal desde el tipo del radicado. Ese recorrido comienza por respuesta y no sirve como dependencia obligatoria para esta capacidad, cuya respuesta es opcional.
- `TomarRadicadoPendienteRepository` proyecta ID de tipo, ruta, flujo y grupo desde la relación persistida de Radicación.

No confundir `id_Tipo_Doc_Entrante` (identidad de la configuración concreta) con `tipo_tramite` (otro campo de clasificación) ni con `nombre_tramite`/`Descripcion_Doc`. La asociación de política debe referenciar el ID concreto, dentro del tenant/empresa y plantilla correctos.

Modelo conceptual recomendado: catálogo versionado de políticas + asignación explícita tipo de trámite → política, con historial de vigencia/activación. Varios tipos pueden reutilizar una política; cada tipo debe resolver una única asignación efectiva. No duplicar todos los flags en `tipo_doc_entrante` ni transformar sus opciones existentes de respuesta/terminación en permisos de reasignación. Los nombres físicos y las migraciones siguen pendientes.

```text
Tarea activa y autorizada
  → relación persistida con Radicación (id_tarea_workflow)
  → tipo_doc_entrante_id_Tipo_Doc_Entrante + plantilla
  → tipo_doc_entrante.id_Tipo_Doc_Entrante
  → asignación explícita a política de reasignación [NUEVA]
  → versión activa y alcance de áreas
  → candidatos: misma ruta persistida de tarea + área origen/destino
     por Workflow → Gestión → área + permisos y relaciones válidas
```

El lector de tipo por tarea aún debe implementarse/ajustarse: los lectores actuales de preparación Workflow no proyectan necesariamente ese ID ni cubren todas las tareas históricas. No asumir que toda tarea tiene estado de Radicación único. Si la relación falta, está duplicada o el tipo/plantilla es inconsistente, devolver diagnóstico controlado; no inferir tipo desde nombre de trámite ni usar la respuesta como requisito. Un fallback a política por ruta solo sería válido si se aprueba y configura expresamente; no habilitarlo silenciosamente.

La ruta efectiva continúa siendo la del estado Workflow actual. Una modificación posterior de `TipoDocEntrante.id_ruta` no autoriza migrar tareas existentes: distinguir configuración de nuevas radicaciones de ruta ya persistida y definir compatibilidad para tareas históricas.

Administración propuesta: gestionar el catálogo/versión de política y, desde la configuración del tipo de trámite o una pantalla de asignaciones, seleccionar su política. Una vista por ruta puede facilitar la administración, pero no sustituye la asignación funcional por tipo. Si dos tipos en la misma ruta requieren destinatarios diferentes, sus asignaciones permiten expresarlo sin afectar TerminarTarea.

Búsqueda y POST resuelven la misma asignación en servidor; incluir ID de tipo, asignación y versión efectiva en el contexto protegido y auditoría. Revalidar cambios de asignación además de cambios de contenido de política. No cambiar `requiere_respuesta`, `util_tipo_modulo_envio`, `id_ruta` o campos de flujo para activar esta capacidad.

Pruebas específicas pendientes: dos tipos de la misma ruta con políticas diferentes, política compartida por tipos, respuesta ausente, tipo faltante/ambiguo, plantilla inconsistente, cambio de asignación entre GET/POST y cambio de ruta del catálogo sin migrar la tarea histórica.

## 6. API contextual de búsqueda del destinatario

Contrato propuesto, todavía no implementado:

```text
GET /api/workflow/tareas/{idTarea}/reasignaciones/destinos
    ?search=nombre-o-cargo&page=1&pageSize=20
```

Debe devolver únicamente destinos elegibles para esa tarea: referencia opaca, nombre/cargo seguros y paginación. No es un buscador general de usuarios. La emisión del candidato no sustituye la revalidación al confirmar.

Pendientes: límites de búsqueda/página, orden estable, configuración del alcance entre áreas de la misma ruta, expiración/vinculación de candidatos, definición de contexto/versionado y tratamiento de autorización adicional. La ruta se conserva siempre. Evitar una consulta de relaciones por cada fila si puede resolverse mediante búsqueda conjunta o validación en lote.

Lectores reales y límites:

| Método | Parámetros principales | Filtros / límites observados |
|---|---|---|
| `WorkflowPreviewIdentityRepository.FindByManagementUserAsync` | `managementUserId, workflowAlias, cancellationToken` | `Relacion_Gestion = managementUserId`, límite 2; esta consulta no filtra usuario activo. |
| `WorkflowTaskPreviewRepository.FindActiveAsync` | `taskId, workflowAlias, cancellationToken` | ID tarea, `FECHA_FIN IS NULL`, `ESTADO_TAREA=0`, joins ruta/actividad, límite 2. |
| `FindSelectedActiveAsync` | `taskId, workflowAlias, cancellationToken` | Añade `FECHA_SELECCION IS NOT NULL`; no imponer esa precondición a reasignación sin decisión funcional. |
| `WorkflowManagedDestinationRepository.ResolveResponseAsync` | `workflowTaskId, radicado, radicacionAlias, cancellationToken` | Filtra por `RADICADO`, límite 2. El parámetro taskId no se usa como filtro SQL; contrastar tarea/ruta devueltas. |
| `HasPendingApprovalAsync` | `responseId, radicacionAlias, cancellationToken` | FK respuesta y `FECHA_REGISTRO_APROBACION IS NULL`, límite 1. |
| `ResolveDestinationAsync` | `internalResponsibleId, routeId, radicacionAlias, workflowAlias, cancellationToken` | Responsable por ID, relación Workflow, usuario activo y actividad del grupo perteneciente a routeId. |
| `WorkflowSuccessorDestinationRepository.IsActiveUserAsync` | `workflowUserId, routeId, workflowAlias, cancellationToken` | ID usuario, ruta del grupo y `ESTADO_USUARIO=1`; resultado único. |

## 7. Integración quirúrgica con TerminarTarea

### 7.1. Recorrido real actual

```text
WorkflowTaskTerminationsController.CompleteAsync(...)
  -> CompleteWorkflowTaskService.CompleteAsync(command, ct)
     -> WorkflowTerminationPreparationResolver.ResolveAsync(command, ct)
        -> identidad, tarea, propietario, tokenVersion
        -> selección manual o destino gestionado
        -> conector hacia actividad final: Operation = Final
        -> otro destino: Operation = Normal
           -> WorkflowActivityDestinationPolicyResolver.ResolveAsync(...)
              Ordinary / ResponsibleUser / FilingResponsibleUser
     -> WorkflowAtomicTopologyGate.ResolveAsync(...)
     -> IWorkflowTransitionUnitOfWork.ExecuteAsync(...)
        -> ExecuteInTransactionAsync(...) [privado]
           -> reservar idempotencia
           -> LockActiveAsync(taskId, tokenVersion, scope, ct)
           -> revalidar propietario y contexto bloqueados
           -> CloseAsync(locked, scope, ct)
           -> Final: CreateStateAsync(command.TaskId, ...)
           -> Normal: CreateAsync(command.TaskId, ...)
           -> actualización de Radicación cuando corresponde
           -> auditoría y resultado idempotente
     -> COMMIT
     -> ApplyNotificationAfterCommitAsync(...)
     -> respuesta HTTP
```

`WorkflowTransitionOperation` contiene solo `Normal=1` y `Final=2`. `HasValidServerBoundCommand(...)` exige intención inicial Normal; el servidor resuelve después la operación efectiva. `WorkflowTerminationPreparationKind` contempla `ManualConnector` y `ManagedDestination`.

La política de destino es una variante de terminación, no un punto de extensión suficiente para transferir responsabilidad. El texto de actividad `REASIGNACION` cae actualmente en `Ordinary`; no habilita la nueva operación.

También se revisaron `WorkflowTerminationPolicyGateway.ResolveAsync(...)` y `WorkflowManagedDestinationPolicyResolver.ResolveAsync(...)` de Radicación. Resuelven modos de terminación y publican preview o URI de terminaciones; no implementan una política de reasignación.

### 7.2. Integración recomendada

Crear política y ejecutor de reasignación separados, consumiendo el núcleo existente. No llamar al POST de terminación ni agregar una rama ordinaria que eluda permisos/reglas de reasignación. La clase/método definitivos de la nueva política y ejecutor no existen aún.

```text
TERMINAR TAREA [REAL]                     REASIGNAR [NUEVO]
Controller actual                        Controller específico
       |                                         |
Preparación Normal/Final                 Política de reasignación
       |                                 permiso, propietario, candidato,
       |                                 respuesta/aprobaciones si existe
       |                                         |
CompleteWorkflowTaskService               Ejecutor específico
       |                                         |
       +---------------------+-------------------+
                             v
              NÚCLEO COMPARTIDO [REUTILIZAR]
              IWorkflowAtomicTopologyGate
              IWorkflowTransitionUnitOfWork
              WorkflowTransitionScope
              IWorkflowTaskTransitionRepository.LockActiveAsync
                             |
              +--------------+-------------------+
              v                                  v
   Escrituras de terminación          Escrituras de reasignación
   ya implementadas                   responsabilidad + asignación WF
                                      + colaboraciones + auditoría
                                      + idempotencia específica
```

### 7.3. Decisión confirmada: cerrar el estado actual y crear otro

`IWorkflowStateRepository.CreateStateAsync(workflowTaskId, instruction, scope, ct)` ya crea otro estado de la misma tarea. `WorkflowSuccessorTaskRepository` implementa esa interfaz; `DapperCrudWorkflowSuccessorTaskStore` inserta en `estados_tarea_workflow`. El nombre Successor no implica creación de otra tarea.

Decisión explícita del usuario: «se debe crear otro estado en la tabla estados_tareas_workflow». En el código inspeccionado el nombre físico utilizado es `estados_tarea_workflow` (singular `tarea`); verificar el esquema del entorno sin crear ni renombrar tablas por la diferencia de escritura.

La reasignación debe cerrar el estado activo anterior e insertar otro estado para la misma tarea, con la asignación de destino resuelta en servidor. No basta actualizar el usuario del estado existente. Conservar el registro anterior como historia, el identificador de tarea y el radicado. Después del commit debe existir exactamente un estado activo para esa tarea; si el cierre o la inserción fallan, revertir toda la reasignación.

```text
Bloquear estado activo actual y validar tokenVersion
  -> cerrar estado anterior, conservando historia
  -> CreateStateAsync para LA MISMA tarea y nuevo responsable
  -> registrar vínculo de estado anterior/nuevo en auditoría
  -> confirmar responsabilidad, colaboraciones e idempotencia
  -> COMMIT

Resultado: nuevo StateId; tokens del estado anterior quedan obsoletos.
Fallo: ROLLBACK de todo el conjunto, sin dos estados activos ni tarea sin activo.
```

La alternativa de modificar únicamente la asignación del estado activo queda descartada por esta decisión. Falta concretar el mapeo de actividad, campos de flujo, selección, prioridad y marcadores de Radicación, sin inferirlos del navegador ni alterar políticas de terminación.

Antes de reutilizar `CloseAsync`, verificar sus efectos: calcula duraciones y pone `ESTADO_ACTIVIDA_MODULO_RAD=0`; si falta selección, completa datos de selección. No declarar reutilización directa sin validar esas consecuencias.

El Prompt 08 conserva la expresión histórica «no crear sucesora». Para esta capacidad prevalece la decisión posterior del usuario: crear otro estado de la misma tarea, sin crear otra tarea ni ejecutar un conector de terminación. Al preparar el cambio de implementación, alinear sus contratos y prompts con esta decisión y enlazar el antecedente, sin perder trazabilidad.

## 8. Diagrama completo propuesto

Leyenda: los bloques nuevos no tienen todavía clases/métodos definitivos. Los códigos HTTP son propuesta de contrato, no comportamiento publicado.

El diagrama con cajas de la última revisión está en las secciones 8.2 a 8.5. La sección 8.1 conserva el recorrido compacto como referencia complementaria.

### 8.1. Recorrido compacto

```text
CLIENTE: GestionCorrespondencia.handleTableAction(...) [REAL]
  -> abrir ReasignarRespuestaModal [REAL]
  -> escribir nombre/cargo
  -> GET .../{idTarea}/reasignaciones/destinos [NUEVO]
       |
       v
CONTROLLER BÚSQUEDA [NUEVO]
  autenticar / requestId / idTarea y paginación válidos
  permiso efectivo wf.respuesta.tramite.reasignar
       |-- sin autenticación ------------------------------> 401
       |-- parámetros inválidos ---------------------------> 400
       |-- sin permiso ------------------------------------> 403
       v
SERVICE BÚSQUEDA + POLÍTICA [NUEVO]
  -> WorkflowPreviewAuthorizationService.ResolveAsync(ct)
  -> WorkflowTaskPreviewRepository.FindActiveAsync(...)
  -> WorkflowManagedDestinationRepository.ResolveResponseAsync(...)
  -> HasPendingApprovalAsync(...)
  -> comprobar propietario Workflow, alcance y consistencia
  -> ¿respuesta relacionada?
       NO, ausencia comprobada -> continuar sin exigir ni crear respuesta
       SÍ -> validar propietario/estado/aprobaciones de esa respuesta
       ERROR/AMBIGÜEDAD -> rechazar; no tratar como ausencia
       |-- sin acceso -------------------------------------> 403
       |-- tarea no disponible ----------------------------> 404
       |-- contexto/estado incompatible -------------------> 409
       v
REPOSITORY CANDIDATOS [NUEVO + LECTORES REUTILIZABLES]
  búsqueda parametrizada por nombre/cargo
  usuario activo, relaciones válidas y alcance autorizado
  excluir actor; paginar y ordenar establemente
       v
RESPUESTA GET: 200, candidatos opacos/contexto/paginación
  lista vacía si no hay coincidencias elegibles; sin escrituras
       |
       v
CLIENTE: seleccionar un único candidato y confirmar
  POST .../{idTarea}/reasignaciones [NUEVO]
  Body: candidato opaco, motivo, tokenVersion
  Header: Idempotency-Key
       |
       v
CONTROLLER POST [NUEVO]
  validar contrato; resolver actor/empresa/aliases en servidor
  autenticar y comprobar permiso efectivo nuevamente
       |-- inválido / no autenticado / sin permiso ---------> 400/401/403
       v
SERVICE POST / POLÍTICA DE REASIGNACIÓN [NUEVO]
  revalidar objeto y propietario Workflow
  si existe respuesta: validar propietario, estado y aprobaciones
  ausencia comprobada: continuar sin exigir ni crear respuesta
  revalidar candidato, relaciones, vigencia y alcance
  no confiar en IDs técnicos enviados por el navegador
       |-- no disponible ----------------------------------> 404
       |-- conflicto de estado ----------------------------> 409
       |-- destino/regla funcional inválida ----------------> 422
       v
INTEGRACIÓN CON NÚCLEO DE TERMINAR [REUTILIZAR]
  IWorkflowAtomicTopologyGate.ResolveAsync(request, ct)
       |-- topología no elegible --------------------------> 503, sin escribir
       v
  IWorkflowTransitionUnitOfWork.ExecuteAsync(topology, operation, ct)
       |
       v
  +------------------------ BEGIN ------------------------------------+
  | Idempotencia específica [ADAPTAR / NUEVA]                          |
  |   misma key + resultado previo compatible -> devolver resultado   |
  |   misma key + otro payload -> conflicto, sin mutación de negocio   |
  |                                                                  |
  | LockActiveAsync(taskId, tokenVersion, scope, ct) [REUTILIZAR]       |
  |   estado no disponible -> rechazo                                |
  |   StateId distinto -> conflicto                                  |
  |                                                                  |
  | Revalidación transaccional [NUEVA]                                |
  |   tarea/propietario; respuesta/aprobaciones solo si existe          |
  |   distinguir ausencia comprobada de error o ambigüedad             |
  |   coordinar con otros escritores concurrentes                    |
  |                                                                  |
  | Escrituras [NUEVAS + PERSISTENCIA WF REUTILIZABLE]                 |
  |   1. si existe respuesta: responsable/área/nombre/cargo             |
  |      por ID y valores/versión esperados; una respuesta afectada    |
  |      si no existe: omitir UPDATE, no crear respuesta artificial    |
  |   2. cerrar estado WF e insertar otro para la misma tarea (7.3)    |
  |   3. colaboraciones aplicables del radicado, tipo 3                |
  |   4. auditoría específica: origen/destino/actor/motivo/requestId    |
  |   5. resultado idempotente                                        |
  |                                                                  |
  | Todas las escrituras usan scope.Connection / scope.Transaction    |
  | Conflicto -> ROLLBACK -> 409                                      |
  | Fallo técnico -> ROLLBACK -> 500/503 según causa                    |
  +------------------------ COMMIT -----------------------------------+
       |
       v
NOTIFICACIÓN [ADAPTAR, FUERA DE LA TRANSACCIÓN]
  WorkflowTaskNotificationDispatcher.DispatchAsync(
    reference, workflowAlias, companyId, ct)
  si está habilitada; contexto y mensaje propios de reasignación
       |-- fallo -> advertencia; no revertir negocio confirmado
       v
RESPUESTA POST: 200, resultado confirmado o repetición idempotente
  AppResponses + requestId; advertencia de correo cuando corresponda
       |
       v
CLIENTE
  éxito -> cerrar modal, mostrar confirmación y refrescar bandeja
  advertencia -> informar sin repetir reasignación
  error -> conservar contexto; conflicto -> recargar antes de reintentar

Fallo técnico de lectura: 500/503 según causa, diagnóstico sanitizado.
No afirmar entrega del correo por aceptar una solicitud de envío.
```

### 8.2. Diagrama con cajas: entrada, permisos y búsqueda del destinatario

```text
┌──────────────────────────────────────────────────────────────────────┐
│ BANDEJA [REAL]                                                       │
│ WorkflowInboxService.BuildMenuActions()                              │
│   ActionId: reasignar_tramite                                        │
│   Payload: id_tarea                                                 │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│ CLIENTE [REAL + INTEGRACIÓN NUEVA]                                   │
│ GestionCorrespondencia.tsx → handleTableAction({ actionId, row })      │
│   Abre ReasignarRespuestaModal con el contexto de la tarea.           │
│                                                                      │
│ Cambios necesarios:                                                  │
│   Sustituir RESPONSABLE_SUGGESTIONS por búsqueda real.                │
│   Mantener una única selección.                                      │
│   Mostrar éxito después de confirmar el servidor.                    │
└───────────────────────────────────┬──────────────────────────────────┘
                                    │ Escribir nombre/cargo
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│ API DE BÚSQUEDA [NUEVA]                                              │
│ GET /api/workflow/tareas/{idTarea}/reasignaciones/destinos             │
│     ?search=nombre-o-cargo&page=1&pageSize=20                          │
│                                                                      │
│ Controller específico: clase/método pendientes.                       │
│   Autenticación, requestId y validación de parámetros.                │
│   Actor, empresa y aliases obtenidos del servidor.                    │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
                      ┌─────────────────────────────┐
                      │ ¿Autenticado y autorizado? │
                      └──────────────┬──────────────┘
                                     │
    Sin autenticación ───────────────┼────────────────────► HTTP 401
    Parámetros inválidos ────────────┼────────────────────► HTTP 400
    Sin permiso efectivo ────────────┼────────────────────► HTTP 403
                                     │
                                     │ Permiso:
                                     │ wf.respuesta.tramite.reasignar
                                     ▼
┌──────────────────────────────────────────────────────────────────────┐
│ SERVICE DE BÚSQUEDA / POLÍTICA DE REASIGNACIÓN [NUEVO]                │
│                                                                      │
│ Resolver identidad mediante piezas existentes:                       │
│   WorkflowPreviewAuthorizationService.ResolveAsync(ct)               │
│     → WorkflowPreviewIdentityRepository                              │
│         .FindByManagementUserAsync(managementUserId, aliasWF, ct)     │
│                                                                      │
│ Filtro real: Relacion_Gestion = managementUserId; límite 2.            │
│ Exigir identidad única y relaciones válidas.                          │
│ Completar validación de vigencia del usuario y permiso.               │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│ RESOLVER TAREA Y RESPUESTA [REUTILIZAR]                               │
│                                                                      │
│ WorkflowTaskPreviewRepository.FindActiveAsync(taskId, aliasWF, ct)    │
│   ID tarea = taskId                                                  │
│   FECHA_FIN IS NULL                                                  │
│   ESTADO_TAREA = 0                                                   │
│   Joins de ruta/actividad; límite 2.                                 │
│                                                                      │
│ WorkflowManagedDestinationRepository                                │
│   .ResolveResponseAsync(taskId, radicado, aliasDA, ct)                 │
│   Filtro real: RADICADO; límite 2.                                   │
│   Contrastar en servicio tarea/ruta/responsable devueltos.            │
│                                                                      │
│   Solo si existe respuesta:                                         │
│   .HasPendingApprovalAsync(responseId, aliasDA, ct)                   │
│   FK respuesta + FECHA_REGISTRO_APROBACION IS NULL.                    │
│                                                                      │
│ El servicio comprueba propietario Workflow y acceso por empresa/área.│
│ Estas consultas no conceden autorización por sí mismas.              │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
                      ┌───────────────────────────────┐
                      │ ¿Existe respuesta relacionada?│
                      └──────────────┬────────────────┘
                                     │
    NO, ausencia comprobada ─────────┼──► Continuar desde tarea Workflow
                                     │    sin exigir ni crear respuesta
    SÍ ──────────────────────────────┼──► Validar estado, propietario
                                     │    y aprobaciones de respuesta
    Error/ambigüedad ────────────────┼──► Rechazar, no asumir ausencia
                                     ▼
                      ┌─────────────────────────────┐
                      │ ¿Contexto y estado válidos? │
                      └──────────────┬──────────────┘
                                     │
    Sin acceso/propiedad ────────────┼────────────────────► HTTP 403
    Tarea no disponible ─────────────┼────────────────────► HTTP 404
    Ambigüedad/inconsistencia ────────┼────────────────────► HTTP 409
    Respuesta existente definitiva ──┼────────────────────► HTTP 409
    Aprobación pendiente si aplica ──┼────────────────────► HTTP 409
                                     │ SÍ
                                     ▼
┌──────────────────────────────────────────────────────────────────────┐
│ REPOSITORY DE CANDIDATOS [NUEVO]                                     │
│                                                                      │
│ Consulta parametrizada por nombre/cargo, paginada y orden estable.    │
│ Filtrar usuarios activos y alcance permitido por la política.        │
│ Excluir al actor y relaciones ausentes/ambiguas.                      │
│                                                                      │
│ Apoyarse en lectores existentes, evitando consultas por cada fila:   │
│   WorkflowManagedDestinationRepository.ResolveDestinationAsync(      │
│     internalResponsibleId, routeId, aliasDA, aliasWF, ct)             │
│                                                                      │
│ Relación comprobada por ese lector:                                  │
│   Responsable Gestión → usuario Workflow activo → grupo → actividad │
│   de la ruta indicada.                                              │
│                                                                      │
│ Ruta siempre igual; alcance entre áreas por política configurable.    │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│ RESPUESTA DE BÚSQUEDA [NUEVA]                                        │
│ HTTP 200                                                            │
│   Candidatos opacos, nombre/cargo y paginación.                       │
│   Referencia de versión/contexto definida por el contrato.           │
│   Lista vacía cuando no hay candidatos elegibles.                    │
│   AppResponses + meta.RequestId.                                    │
│                                                                      │
│ Cero escrituras de negocio.                                         │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
                        Usuario selecciona un destino
                                    │
                                    ▼
                         Confirmación de reasignación
```

### 8.3. Diagrama con cajas: integración con TerminarTarea y transacción

```text
        TERMINAR TAREA EXISTENTE                    REASIGNACIÓN NUEVA
┌──────────────────────────────────┐       ┌─────────────────────────────────┐
│ WorkflowTaskTerminationsController│       │ Controller específico [NUEVO]  │
│ .CompleteAsync(...) [REAL]        │       │ POST /api/workflow/tareas/     │
│                                  │       │ {idTarea}/reasignaciones       │
│ Contrato actual de terminación.  │       │                                 │
│                                  │       │ Body: candidato opaco, motivo, │
│                                  │       │ tokenVersion.                   │
│                                  │       │ Header: Idempotency-Key.        │
└────────────────┬─────────────────┘       └────────────────┬────────────────┘
                 ▼                                         ▼
┌──────────────────────────────────┐       ┌─────────────────────────────────┐
│ CompleteWorkflowTaskService      │       │ Service de reasignación [NUEVO]│
│ .CompleteAsync(command, ct)      │       │                                 │
│                                  │       │ Revalidar autenticación, permiso│
│ WorkflowTerminationPreparation  │       │ vigente y acceso al objeto.     │
│ Resolver.ResolveAsync(...)      │       │                                 │
│                                  │       │ Política de reasignación:       │
│ Clasifica Normal / Final.       │       │ - Propietario Workflow actual. │
│                                  │       │ - Respuesta opcional.           │
│ Política de destino actual:     │       │ - Si existe: estado/aprobaciones.│
│ - Ordinary                      │       │ - Candidato permitido y activo. │
│ - ResponsibleUser               │       │ - Relaciones Gestión/Workflow.  │
│ - FilingResponsibleUser         │       │ - Destino distinto del actor.   │
│                                  │       │ - Alcance empresa/área/ruta.     │
│ Se conserva su comportamiento.  │       │ - Motivo y versión válidos.     │
└────────────────┬─────────────────┘       └────────────────┬────────────────┘
                 │                                         │
                 │                          Rechazos antes de escribir:
                 │                            400 / 401 / 403 / 404
                 │                            409 / 422 según condición
                 │                                         │
                 └────────────────────┬────────────────────┘
                                      ▼
┌──────────────────────────────────────────────────────────────────────┐
│ NÚCLEO TRANSACCIONAL COMPARTIDO [REAL / REUTILIZAR]                    │
│                                                                      │
│ IWorkflowAtomicTopologyGate.ResolveAsync(request, ct)                 │
│   Verifica elegibilidad de una transacción WF + DA.                   │
│   Ampliar comprobaciones a las tablas participantes de reasignación. │
│                                                                      │
│ ¿Elegible?                                                          │
│   NO → HTTP 503, sin escrituras.                                     │
│   SÍ → IWorkflowTransitionUnitOfWork.ExecuteAsync(                    │
│          topology, operation, ct)                                   │
│                                                                      │
│ WorkflowTransitionScope                                             │
│   Una conexión + una transacción compartidas.                        │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
                              ┌───────────┐
                              │   BEGIN   │
                              └─────┬─────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│ IDEMPOTENCIA                                                        │
│                                                                      │
│ Terminación: WorkflowIdempotencyRepository [REAL].                    │
│ Reasignación: adaptar contrato/persistencia o añadir implementación   │
│ específica; no reutilizar la intención Normal como si fuera igual.   │
│                                                                      │
│ Misma key + mismo payload confirmado → resultado previo, sin mutar.  │
│ Misma key + payload distinto         → conflicto HTTP 409.            │
│ Nueva solicitud                     → continuar.                     │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│ BLOQUEO COMPARTIDO [REAL / REUTILIZAR]                                │
│ IWorkflowTaskTransitionRepository.LockActiveAsync(                    │
│   taskId, expectedTokenVersion, scope, ct)                            │
│                                                                      │
│ Exige un único estado activo y StateId = expectedTokenVersion.        │
│ Revalidar propietario/contexto usando el estado bloqueado.            │
│                                                                      │
│ No disponible → rollback y HTTP 404.                                 │
│ Versión diferente → rollback y HTTP 409.                             │
└───────────────────────────────────┬──────────────────────────────────┘
                                    │
                 ┌──────────────────┴──────────────────┐
                 ▼                                     ▼
┌──────────────────────────────────┐  ┌────────────────────────────────────┐
│ TERMINACIÓN [REAL]               │  │ REASIGNACIÓN [NUEVA]                │
│                                  │  │                                    │
│ ExecuteInTransactionAsync(...)  │  │ Revalidar tarea y datos relevantes. │
│ Método privado del service.     │  │ Si existe respuesta: releer/bloquear│
│                                  │  │ y validar propietario/aprobaciones. │
│ - CloseAsync(...)               │  │ Sin respuesta: seguir sin crearla.  │
│ - Crear estado Normal/Final.    │  │                                    │
│ - Actualizar Radicación         │  │ Si hay respuesta, cambiar en DA:    │
│   cuando corresponde.          │  │ - ID_REMIT_DEST_INT                 │
│ - Auditoría de terminación.     │  │ - Área, nombre y cargo.             │
│ - Resultado idempotente.        │  │ Condición por identidad y valores/  │
│                                  │  │ versión esperados si hay respuesta. │
│                                  │  │                                    │
│                                  │  │ Cerrar estado Workflow anterior.   │
│                                  │  │ Crear otro para LA MISMA tarea.    │
│                                  │  │                                    │
│                                  │  │ Transferir colaboraciones aplicables│
│                                  │  │ de tipo 3 del radicado validado.    │
│                                  │  │                                    │
│                                  │  │ Auditoría específica: origen,       │
│                                  │  │ destino, actor, motivo y requestId.│
│                                  │  │ Guardar resultado idempotente.      │
└────────────────┬─────────────────┘  └──────────────────┬─────────────────┘
                 │                                      │
                 └──────────────────┬───────────────────┘
                                    ▼
                     ┌──────────────────────────────┐
                     │ ¿Todas las escrituras válidas│
                     │ y cardinalidades esperadas?  │
                     └──────────────┬───────────────┘
                                    │
       Conflicto concurrente ───────┼─────► ROLLBACK → HTTP 409
       Fallo técnico ───────────────┼─────► ROLLBACK → HTTP 500/503
                                    │ SÍ
                                    ▼
                              ┌───────────┐
                              │  COMMIT   │
                              └─────┬─────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│ NOTIFICACIÓN POSTERIOR AL COMMIT                                     │
│                                                                      │
│ WorkflowTaskNotificationDispatcher.DispatchAsync(                    │
│   reference, workflowAlias, companyId, ct) [ADAPTAR]                  │
│                                                                      │
│ Reasignación necesita contexto/mensaje y destinatario propios.        │
│ Fallo del correo → advertencia; conservar la reasignación confirmada. │
│ Aceptación del envío no acredita entrega.                            │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│ CONTROLLER → RESPUESTA → CLIENTE                                    │
│                                                                      │
│ HTTP 200: operación confirmada o resultado idempotente previo.        │
│ Advertencia de notificación cuando corresponda.                      │
│                                                                      │
│ AppResponses: success, data y meta.RequestId.                         │
│ Errores: Code, UserMessage y diagnóstico sanitizado ERR-01…ERR-08.     │
│                                                                      │
│ Cliente: cerrar modal y refrescar bandeja únicamente tras éxito.     │
│ Error: conservar contexto. Conflicto: recargar antes de reintentar.   │
└──────────────────────────────────────────────────────────────────────┘
```

### 8.4. Diagrama con cajas: nuevo estado Workflow obligatorio

```text
┌──────────────────────────────────────────────────────────────────────┐
│ DECISIÓN CONFIRMADA: crear otro estado para la misma tarea           │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│ Dentro de la transacción compartida:                                 │
│   LockActiveAsync(taskId, tokenVersion, scope, ct)                    │
│     -> cerrar estado activo anterior y conservarlo como historia     │
│     -> IWorkflowStateRepository.CreateStateAsync(                     │
│          taskId, instruction, scope, ct)                             │
│     -> auditar estado anterior y nuevo, actor y destinatario         │
│                                                                      │
│ Nuevo StateId; mismo ID de tarea y radicado.                          │
│ Exactamente un estado activo después del commit.                     │
│ Cierre o inserción fallidos -> rollback de toda la reasignación.      │
│ No sustituir este recorrido por UPDATE del usuario del estado actual.│
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│ VERIFICACIONES DE IMPLEMENTACIÓN                                    │
│                                                                      │
│ CloseAsync también calcula duraciones y pone                        │
│ ESTADO_ACTIVIDA_MODULO_RAD = 0. Confirmar que corresponde.            │
│                                                                      │
│ CreateStateAsync ya inserta estados para la misma tarea.             │
│ No crea otra tarea ni exige avanzar por un conector.                 │
│                                                                      │
│ La decisión posterior exige otro estado; alinear los prompts         │
│ históricos sin crear otra tarea ni ejecutar terminación Normal/Final.│
└──────────────────────────────────────────────────────────────────────┘
```

### 8.5. Diagrama de concurrencia: integración que protege contra regresiones

```text
TerminarTarea con tokenVersion = V ──────┐
                                        ├──► Mismo bloqueo de tarea
Reasignar con tokenVersion = V ──────────┘               │
                                                        ▼
                                         Una operación confirma primero
                                                        │
                                                        ▼
                                       Cambia el estado/versión persistida
                                                        │
                                                        ▼
                                       La otra detecta versión obsoleta
                                                        │
                                                        ▼
                                         HTTP 409, sin cambios parciales
```

Esta garantía debe probarse junto con respuesta y aprobaciones concurrentes. Compartir el bloqueo de tarea no sustituye coordinar esas otras escrituras. La reasignación crea un nuevo StateId por decisión del usuario; ambos comandos deben rechazar la versión anterior después del commit ganador.

### 8.6. Notificación por correo: comparación, integración y diagrama detallado

La notificación por correo forma parte del recorrido funcional de la reasignación antigua. En la propuesta nueva debe conservarse como responsabilidad explícita posterior al commit, reutilizando el servicio de correo existente. No se debe considerar terminada la integración por mostrar una advertencia genérica o por declarar un dispatcher en DI.

#### Comportamiento antiguo y diferencias que deben resolverse

`Classgestionrespuesta.Reasigna_respuesta_envia_tarea_usuario_batch(...)` obtiene el correo del nuevo usuario de gestión mediante `Class_remit_dest_interno.Solicita_correo_usuario_gestion(...)`, consulta el detalle con `Retorna_detalle_respuesta_radicado(...)` y llama a `ClassCorreo.Envio_Correo_notificacion_asignacion(...)` después del commit.

El mensaje antiguo incluye radicado, tipo de trámite, fecha de radicación, fecha límite de respuesta, remitente, asunto e instrucción para entrar a Gestión de correspondencia. El texto que identifica al actor contiene el defecto registrado en la sección 3.3: usa datos del destinatario. La nueva composición debe identificar al actor real con datos confiables.

«Asumir el trámite» notifica al responsable relevado; no confundir ese destinatario con el nuevo responsable de la reasignación ordinaria. Copias al actor o al responsable anterior no están aprobadas por esta exploración.

El lector moderno `WorkflowTaskNotificationRecipientRepository.ResolveIndividualAsync(...)` utiliza `usuario_workflow.Correo_Usuario`, mientras que el legado consulta correo del usuario de gestión. Decidir y probar la fuente oficial para esta capacidad; no asumir equivalencia entre ambos campos ni recurrir a un fallback silencioso.

#### Clases y métodos reales revisados

| Pieza | Comportamiento real | Adaptación para reasignación |
|---|---|---|
| `CompleteWorkflowTaskService.ApplyNotificationAfterCommitAsync(...)` | Solicita notificación tras confirmar terminación; contempla repetición con aviso pendiente. | Referencia de orquestación, no invocar el caso de terminación para enviar el correo de reasignación. |
| `WorkflowTaskNotificationDispatcher.DispatchAsync(reference, workflowAlias, companyId, ct)` | Resuelve contexto, destinatarios, composición y solicitud al servicio de correo. | Contexto y evento específicos de reasignación. |
| `WorkflowTaskNotificationContextRepository.ResolveAsync(reference, workflowAlias, ct)` | Lee estado confirmado por TaskId y CreatedStateId, ruta y datos funcionales mediante metadatos con identificadores validados. | Revisar compatibilidad con la decisión de estados. No tiene todos los datos del mensaje antiguo ni el motivo/actor de reasignación. |
| `WorkflowTaskNotificationRecipientRepository.ResolveIndividualAsync(workflowUserId, workflowAlias, ct)` | Filtra ID usuario y `ESTADO_USUARIO=1`, límite 2; exige fila única y correo válido mediante `MailAddress.TryCreate`. | Confirmar fuente oficial de correo y destinatario asociado al evento confirmado. |
| `ResolveGroupAsync(workflowGroupId, workflowAlias, ct)` | Grupo y miembros activos; normaliza y deduplica correos. | No usar envío grupal automáticamente: el flujo explorado selecciona un único destinatario. |
| `WorkflowTaskNotificationMessageComposer.Compose(projection)` | Genera asunto/cuerpo de asignación de tarea; codifica HTML con `WebUtility.HtmlEncode`. | Texto específico de reasignación y enlace/instrucción correctos; preservar datos funcionales aprobados. |
| `WorkflowTaskEmailDispatchRequestFactory.Create(projection, recipients, message)` | Crea `SolicitudEnvioCorreoDto`, proceso `NOTIFICACION_TAREA_WORKFLOW`, entidad `workflow_tarea`, sin From/proveedor/tipo impuestos por Workflow. | Definir reutilización del proceso o proceso específico sin modificar el significado del flujo existente. |
| `ServicioDespachoCorreo.SolicitarEnvioAsync(solicitud, defaultDbAlias, idEmpresa, ct)` | Valida, resuelve catálogos/remitente, registra despacho durable y publica referencia en cola. No envía directamente al proveedor. | Reutilizar puerto `IServiceDespachoCorreo`; confirmar alias de persistencia correcto. |
| `IRepositorioCorreo.RegistrarDespachoAtomicoAsync(...)` | Registra outbox, reserva de idempotencia y estado inicial del despacho. | Transacción del despacho posterior al commit de negocio; no equivale a atomicidad con la reasignación. |
| `IServicioColaCorreo.PublicarAsync(...)` | Publica `EmailQueueMessageV1` con referencia al despacho. | Reutilizar integración; no confundir publicación con envío/entrega. |
| `ServicioDespachoCorreo.ConsultarEstadosAsync(messageId, defaultDbAlias, ct)` | Consulta estados registrados del mensaje. | Definir exposición/consumo del seguimiento con autorización; no prometer seguimiento conectado al modal actual. |

Fuentes adicionales inspeccionadas en `MiApp.Services/Service/Workflow/Terminar/`, `MiApp.Repository/Repositorio/Workflow/Terminar/`, `MiApp.Services/Service/Email/ServicioDespachoCorreo.cs` y `MiApp.Repository/Repositorio/Email/IRepositorioCorreo.cs`.

#### Diagrama del correo, desde el commit hasta la respuesta

```text
┌──────────────────────────────────────────────────────────────────────┐
│ COMMIT DE REASIGNACIÓN                                               │
│ Responsable, estado/asignación, colaboraciones, auditoría            │
│ e idempotencia de negocio ya confirmados.                            │
│ No mantener bloqueos/transacción mientras se solicita el correo.     │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
                    ┌──────────────────────────────────┐
                    │ ¿Notificación requerida/habilitada│
                    │ y servicio operativo configurado?│
                    └─────────────────┬────────────────┘
                                      │
       No requerida ──────────────────┼──► NotRequested; no afirmar envío
       Requerida, no disponible ──────┼──► Advertencia + recuperación definida
                                      │ SÍ
                                      ▼
┌──────────────────────────────────────────────────────────────────────┐
│ ORQUESTACIÓN DE REASIGNACIÓN [NUEVA]                                 │
│ Solicitar correo para el evento confirmado, no para una selección    │
│ de navegador ni para el responsable actual leído sin contexto.       │
│                                                                      │
│ WorkflowTaskNotificationDispatcher.DispatchAsync(                    │
│   reference, workflowAlias, companyId, ct) [ADAPTAR]                  │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│ CONTEXTO Y DESTINATARIO [REUTILIZAR / ADAPTAR]                        │
│ contextRepository.ResolveAsync(reference, aliasWF, ct)                │
│ recipientRepository.ResolveIndividualAsync(destinoWF, aliasWF, ct)    │
│                                                                      │
│ Destinatario: nuevo responsable de la reasignación confirmada.        │
│ Fuente del correo Gestión vs Workflow: decisión pendiente.           │
│ Ausente, inválido o contexto no resoluble → advertencia.              │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│ COMPOSICIÓN Y SOLICITUD [ADAPTAR]                                    │
│ messageComposer.Compose(projection)                                 │
│ requestFactory.Create(projection, recipients, message)                │
│                                                                      │
│ Asunto/cuerpo específicos: trámite reasignado, radicado, fechas,      │
│ contexto permitido y actor real; motivo solo si está autorizado.     │
│ HTML codificado; no incluir secretos ni diagnóstico técnico.         │
│ Clave idempotente de correo por evento de reasignación.              │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│ SERVICIO DE CORREO [REAL / REUTILIZAR]                               │
│ IServiceDespachoCorreo → ServicioDespachoCorreo                       │
│ .SolicitarEnvioAsync(solicitud, alias, companyId, ct)                  │
│                                                                      │
│ Valida opciones, empresa, contenido y destinatarios.                  │
│ Resuelve proceso activo, remitente único de empresa, proveedor       │
│ y tipo de envío permitidos.                                         │
│ Consulta idempotencia: compatible → resultado previo; conflicto      │
│ → resultado fallido del despacho, sin repetir negocio.               │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│ REPOSITORY DE CORREO [REAL]                                         │
│ RegistrarDespachoAtomicoAsync(outbox, reserva, estadoInicial, alias,ct)│
│ Guarda RaEmailOutbox y estado inicial EN_COLA.                        │
│ Esta atomicidad pertenece al despacho, no al commit WF/DA anterior.  │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│ COLA [REAL]                                                         │
│ IServicioColaCorreo.PublicarAsync(EmailQueueMessageV1, ct)             │
│ Publica referencia: IdEmailOutbox, MessageId, CorrelationId y contexto.│
│                                                                      │
│ Fallo de publicación observado en el servicio:                       │
│   EMAIL_QUEUE_PUBLISH_ERROR                                         │
│   persisted=true, recoveryRequired=true, publicationOutcome=unknown  │
│ Conservar despacho; definir recuperación, no duplicar a ciegas.      │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│ RESULTADO A REASIGNACIÓN / CLIENTE                                  │
│ WorkflowTaskNotificationResult: NotRequested / Accepted / Warning     │
│ Puede incluir IdEmailOutbox, MessageId, CorrelationId, estado y replay.│
│                                                                      │
│ Reasignación confirmada → HTTP 200 de negocio.                        │
│ Correo fallido/pendiente → advertencia funcional y seguimiento.       │
│ No ejecutar rollback de negocio ni devolver “reasignación fallida”.  │
│ Accepted / EN_COLA no significan enviado ni entregado.                │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ▼
              Procesamiento externo posterior y estados de entrega
              fuera de la revisión detallada de esta exploración.
              Verificar consumidor/proveedor antes de afirmar operación.
```

#### Configuración, idempotencia y recuperación pendientes

- DI de Workflow selecciona el dispatcher real cuando `EmailDispatch:EnableDispatchService` está activo. En otro caso registra `DisabledWorkflowTaskNotificationDispatcher`, que no hace I/O y devuelve `NotRequested`. Definir expresamente cómo informar ese estado si el correo de reasignación es obligatorio; no confundir deshabilitado con envío exitoso ni cambiar por ello la respuesta de terminación actual.
- En terminación, el flag funcional depende de `EmailNotificationEnabled` y de la preparación/conector. Reasignación necesita su propia regla de notificación; no inventar un conector para heredar ese flag.
- La fábrica actual usa `workflow-task-email:v1:{taskId}:state:{stateId}` como key y `workflow-task:{taskId}:state:{stateId}` como correlación. Si la reasignación mantiene StateId o comparte evento con una notificación existente, reutilizar esas claves puede colisionar o suprimir correos. Definir identidad estable del evento de reasignación y clave diferenciada, también en las referencias funcionales.
- El mensaje debe corresponder al destino y actor del evento confirmado. Una reasignación posterior no debe redirigir el reintento del correo de la anterior. Resolver snapshot o referencia durable suficiente, compatible con retención y privacidad.
- Respuesta opcional: obtener contexto del correo desde el trámite/Workflow cuando no exista. No condicionar el despacho a una fila de respuesta ni crearla para completar la plantilla. Probar esta rama explícitamente.
- Existe una ventana entre commit de negocio y registro durable del correo: una caída del proceso puede dejar reasignación confirmada sin despacho. El outbox del servicio de correo solo protege después de registrar el despacho. Definir intención durable de notificación en la transacción de negocio y un mecanismo de recuperación/reconciliación, o justificar otra garantía aprobada. No declarar recuperación automática implementada.
- El outbox genérico de eventos Workflow está registrado con implementación deshabilitada en el DI inspeccionado; no basta señalar esa interfaz para afirmar que cierra la ventana anterior.
- `ApplyNotificationAfterCommitAsync` de terminación contempla repetición con aviso pendiente, pero la persistencia y recuperación del resultado de notificación de reasignación requieren diseño propio. Un reintento de correo no debe volver a ejecutar la transferencia de responsabilidad.
- El dispatcher actual pasa `workflowAlias` al servicio de correo. Verificar que catálogos/remitentes/outbox de correo estén disponibles en ese alias para esta integración; no asumir que alias Workflow y DA son intercambiables.
- La fábrica deja remitente/proveedor/tipo sin imponer para que el servicio los resuelva. No añadir credenciales ni configuración de proveedor al modal o al comando de reasignación.

#### Errores y pruebas específicas de notificación

El dispatcher actual contempla `EMAIL_NOTIFICATION_CONTEXT_UNAVAILABLE`, `EMAIL_NOTIFICATION_NO_RECIPIENT`, `EMAIL_PARTIAL_SUCCESS`, `EMAIL_DISPATCH_PERSISTED_WARNING` y `EMAIL_DISPATCH_REJECTED`, entre otros códigos devueltos por el servicio. La orquestación de terminación también contempla `EMAIL_NOTIFICATION_NOT_CONFIGURED` y `EMAIL_NOTIFICATION_ERROR`. Su reutilización no acredita que sean ya el contrato público de reasignación.

Probar al implementar: destinatario real y fuente de correo acordada; usuario sin correo/inactivo; contexto ambiguo; remitente de empresa ausente/ambiguo; HTML codificado y actor correcto; configuración deshabilitada; fallo antes de persistir correo; fallo de cola después de persistir; caída entre commit y despacho; reintento idempotente; dos reasignaciones sucesivas; ausencia de doble correo por terminación/reasignación; resultado de negocio exitoso con advertencia; trazabilidad requestId ↔ evento ↔ MessageId/CorrelationId. No registrar contenido documental ni correos personales en logs técnicos.

Pruebas existentes que deben revisarse y reutilizarse donde corresponda: `WorkflowTaskNotificationRecipientRepositoryTests`, `WorkflowTaskNotificationContextRepositoryTests`, `WorkflowTaskNotificationMessageComposerTests`, `WorkflowTaskEmailDispatchRequestFactoryTests` y `WorkflowTaskNotificationDispatcherTests`, en `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/`. No se ejecutaron en esta exploración.

## 9. Condiciones para prevenir regresiones

1. Mantener rutas, contratos y significado de las políticas Normal/Final existentes.
2. Consumir interfaces actuales; cambios compartidos deben ser aditivos y revisar todos sus consumidores.
3. Habilitación controlada en servidor, inicialmente desactivada; mecanismo concreto pendiente. Desactivar bloquea nuevas operaciones, no revierte las confirmadas.
4. No reproducir transacciones independientes del legado ni reparaciones automáticas durante búsqueda.
5. No tratar reasignación como un conector Normal ni como finalización.
6. Idempotencia y auditoría deben distinguir reasignación de terminación; revisar contratos y restricciones de persistencia antes de ampliar enums.
7. La elegibilidad atómica debe cubrir todas las tablas y privilegios requeridos, también colaboraciones y auditoría.

Prueba de integración esencial:

```text
TerminarTarea con tokenVersion V ----+
                                    +--> mismo bloqueo / dominio transaccional
Reasignar con tokenVersion V --------+                  |
                                                       v
                                          una operación confirma primero
                                                       |
                                                       v
                                          cambia estado/versión efectiva
                                                       |
                                                       v
                                          la otra recibe conflicto 409
                                          sin modificaciones parciales
```

Además, coordinar respuesta y aprobaciones: compartir el bloqueo WF no basta si esos otros flujos no participan en el mismo protocolo de exclusión/revalidación.

## 10. Verificación requerida y evidencia disponible

Se inspeccionaron código y aserciones existentes. No se ejecutaron pruebas, build, E2E ni operaciones de base de datos durante esta exploración. La existencia de tests no demuestra que pasen en este checkout ni cubre el caso nuevo.

Referencias de pruebas existentes en el coordinador:

- `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowTransitionUnitOfWorkTests.cs`: conexión/transacción única, commit, rollback y causa principal frente a fallo secundario.
- `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowTaskTransitionRepositoryTests.cs`.
- `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowIdempotencyRepositoryTests.cs`.
- `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowManagedDestinationRepositoryTests.cs`.
- `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowTerminationErrorHostingTests.cs`: aserciones de HTTP, Production, sanitización y correlación de terminación.
- Frontend: `src/modules/gestionCorrespondencia/components/modalReasignarRespuesta/ReasignarRespuestaModal.test.tsx` y `tests/GestionCorrespondencia.test.tsx` dentro del módulo: pruebas de interacción visual, no persistencia de reasignación.

Antes de habilitar la implementación:

- Establecer línea base y repetir regresión de terminar/finalizar, preparación/consulta/gestión de respuesta, bandeja y permisos.
- Probar búsqueda real, lista vacía, aislamiento, relaciones ambiguas, candidatos alterados/inactivos/revocados y exclusión del actor.
- Probar ausencia de permiso en GET y POST, llamada directa y revocación entre consulta/confirmación según mecanismo aprobado.
- Probar ausencia real de respuesta en GET y POST: búsqueda permitida, nuevo estado Workflow, auditoría e idempotencia sin UPDATE/INSERT artificial de respuesta y notificación sin depender de responseId.
- Si existe respuesta, probar estado definitivo, aprobación pendiente, transferencia del responsable y cambios concurrentes. Error de consulta/ambigüedad no debe habilitar la rama «sin respuesta».
- Probar aparición de respuesta entre búsqueda y confirmación o durante la operación; revalidar la rama efectiva bajo el protocolo de concurrencia acordado.
- Probar reasignar/terminar simultáneos, doble reasignación, mismo key/payload y key incompatible.
- Inyectar fallos en cada escritura; verificar rollback WF/DA/colaboraciones/auditoría y ausencia de éxito parcial.
- Verificar efectos de duración, selección y estado Radicación si se reutiliza CloseAsync.
- Verificar notificación ausente/fallida, sin revertir negocio ni mostrar entrega ficticia.
- Ejecutar contratos HTTP serializados, DI y persistencia/transacción en los proveedores aplicables; E2E solo en entorno autorizado.

## 11. Aplicabilidad de ERR-01 a ERR-08

Este archivo es documentación de exploración y no cambia contratos runtime. Las APIs propuestas son nuevas; al implementarlas aplican ERR-01 a ERR-08. Si se modifica manejo de errores/contrato de una API existente, demostrar además compatibilidad de sus consumidores.

Reutilizar catálogos, descriptores, factorías y mecanismos de correlación existentes donde sean compatibles. No reutilizar mensajes de «terminación» para describir una reasignación.

Exigir código estable y mensaje funcional separados, diagnóstico seguro disponible en Production, preservación de causa entre Repository/Service/HTTP, sanitización antes del truncado y correlación con logs. No exponer SQL, secretos, rutas, stack traces ni ex.Message crudo.

Durante implementación registrar evidencia por requisito en `architecture-review.json.apiErrorReview`: alcance/razón, código, pruebas/resultados, hashes, comandos reales, configuración Production y commits revisados. Esta exploración no declara cumplimiento runtime ni reemplaza esa revisión. Los traspasos a repos hermanos deben enlazar la norma y las obligaciones; el AGENTS del coordinador no se hereda allí.

## 12. Decisiones pendientes antes de implementar

| Decisión | Motivo |
|---|---|
| Mapeo y cierre del nuevo estado obligatorio | La creación de otro estado ya está decidida; precisar actividad, flujo, prioridad, selección y marcadores, y verificar efectos de CloseAsync sin regresión. |
| Configuración del alcance entre áreas | Ruta fija y fuente de área por Workflow → Gestión → área confirmadas. Acordar modos y activación/versionado de políticas de reasignación. |
| Propiedad y excepciones administrativas | Evitar bypass por nombre de rol y distinguir reasignar de asumir. |
| Vigencia/revocación de permiso | Un claim emitido no garantiza autorización actual. |
| Candidato opaco y versión | Definir propósito, expiración, contexto y revalidación; Data Protection es mecanismo reutilizable, no contrato listo. |
| Idempotencia/auditoría específicas | Los contratos actuales están acoplados a terminación. |
| Balanceo | El resolvedor ordinario actual puede devolver BalancingDeferred; no declarar balanceo implementado. |
| Colaboraciones | Precisar propietarios/cardinalidad y protocolo transaccional. |
| Concurrencia con respuesta/aprobaciones | Necesita coordinación con esos escritores, no solo bloqueo Workflow. |
| Notificación y habilitación | Reusar infraestructura sin suponer configuración ni entrega operativa. |

La recomendación es implementar un caso de uso focal de reasignación sobre el núcleo transaccional existente de Workflow, con búsqueda contextual propia y evidencia de regresión. No se ha autorizado ni realizado la implementación por guardar esta consolidación.
