# Exploración consolidada: reasignación de trámites de correspondencia

Fecha de exploración: 2026-10-28.

Última consolidación: 2026-11-09. Se registran la aprobación explícita del recorrido administrativo, el correo obligatorio asíncrono sin espera de confirmación, la revisión de preparación de prompts y la ejecución supervisada de cambios SQL. Se conserva la consolidación del 2026-11-04 sobre administración desde otro módulo y distinción entre permiso del actor y disponibilidad del destinatario.

Estado: exploración de código con integración arquitectónica aprobada por el usuario el 2026-11-03 y recorrido administrativo aprobado el 2026-11-09. Permanecen propuestas y decisiones funcionales pendientes señaladas expresamente. No constituye implementación, contrato HTTP definitivo ni certificación de pruebas.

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
| Permisos del actor | Perfil `permisos_usuario_workflow` y claims existentes; reasignación usa `wf.respuesta.tramite.reasignar`. | No sustituir permiso específico por `wf.tarea.asignar`; no exigir al destinatario permisos para asignar a terceros. |
| Disponibilidad del destinatario | `usuario_workflow.ESTADO_USUARIO` y `usuario_workflow.UTIL_ASIGNA_TAREA`; el legado de envío directo filtra ambos. | Leer campos del candidato, filtrar antes de paginar y revalidar al confirmar; no usar claims del actor como sustituto. |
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

Regla consolidada de seguridad: separar siempre ACTOR y DESTINATARIO. `permisos_usuario_workflow.UTIL_ASIGNA_TAREA` alimenta el permiso del actor `wf.tarea.asignar`; `usuario_workflow.UTIL_ASIGNA_TAREA` se usa en el legado para filtrar al destinatario disponible. Son campos de tablas distintas. Para esta operación el actor requiere `wf.respuesta.tramite.reasignar`; el destinatario requiere cuenta activa y asignación habilitada en `usuario_workflow`, además de relaciones y política válidas. El destinatario no necesita permiso para reasignar a terceros. Evidencia y límites en 5.5.

- Comprobar permiso en búsqueda y POST, incluso si el cliente llama directamente a la API.
- Ocultar o deshabilitar la acción en cliente sin usarlo como frontera de seguridad.
- Validar propietario, acceso por empresa/área, estado y candidato en servidor.
- No asumir bypass por rol «administrador»; cualquier excepción requiere política explícita.
- Revalidar autorización al confirmar. Si el permiso está en JWT, definir cómo detectar revocaciones: releer el mismo JWT no resuelve ese problema.
- Resolver actor, aliases y contexto desde servidor. No aceptar actividad, grupo, ruta o flags de balanceo como decisiones confiables del navegador.
- No extender privilegios existentes ni confundir permisos de Radicación con el permiso Workflow de este caso.

**Actualización de alcance del 2026-11-04:** el usuario requiere una reasignación administrativa desde otro módulo, incluso sin política. Las restricciones anteriores de propietario actor y política obligatoria corresponden al recorrido ordinario; el recorrido administrativo usa autorización privilegiada explícita por objeto/ámbito, sin exigir que el administrador sea el propietario. El requisito y las garantías compartidas se consolidan en 5.8. No confundir la excepción funcional autorizada con un bypass implícito por nombre de rol.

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

### 5.5. Restricción confirmada: candidatos activos y habilitados para recibir asignaciones

Requisito explícito del usuario: los candidatos deben estar disponibles/activos para envío. La revisión consolidada distingue autorización del actor, estado de cuenta del candidato y habilitación de asignación del candidato. Identificar siempre tabla y sujeto al nombrar un flag:

| Sujeto | Fuente | Uso en reasignación |
|---|---|---|
| Actor | `REASIGNA_RESPUESTA_TRAMITE` del perfil / claim `wf.respuesta.tramite.reasignar` | Autorizar búsqueda y confirmación, con acceso al objeto. |
| Actor | `permisos_usuario_workflow.UTIL_ASIGNA_TAREA` / claim `wf.tarea.asignar` | Permiso genérico existente; no añadirlo automáticamente como requisito ni usarlo en lugar del específico. |
| Destinatario | `usuario_workflow.ESTADO_USUARIO` | Exigir valor 1 al buscar y confirmar. |
| Destinatario | `usuario_workflow.UTIL_ASIGNA_TAREA` | Exigir valor 1 como habilitación de asignación, según el uso comprobado en el legado de envío a usuario. |

```text
ACTOR
  permiso efectivo wf.respuesta.tramite.reasignar
  + autorización por objeto/empresa/área y propietario

DESTINATARIO
  usuario_workflow.ESTADO_USUARIO = 1
  usuario_workflow.UTIL_ASIGNA_TAREA = 1

Candidato elegible = ambas condiciones
                    + misma ruta persistida de la tarea
                    + relación Gestión/área válida
                    + alcance permitido por la política
                    + resto de controles de seguridad y consistencia
```

Evidencia del legado en `workflow/Class_usuario_workflow.vb`:

- `Solicita_listado_usuarios_workflow_ruta(...)`, líneas 629–654: listado y búsqueda por nombre/cargo/login filtran por ruta, `ESTADO_USUARIO=1` y `UTIL_ASIGNA_TAREA=1`.
- `Solicita_usuarios_activos_relacionado_actividad_grupo(...)`, líneas 1106–1131: filtra grupo y ambas condiciones.
- `Cambia_estado_asignacion_usuario_workflow(id_usuario_operacion, id_usuario_afectado, estado_asignacion)`, desde línea 37: modifica `usuario_workflow.UTIL_ASIGNA_TAREA` y audita «ACTIVA ASIGNACION» / «DESACTIVA ASIGNACION». Es disponibilidad del destinatario y no solo actividad de su cuenta.
- El buscador específico de correspondencia `GetLista_usuarios_workflow_tokenize(...)` revisado inicialmente solo filtra `ESTADO_USUARIO=1`. Ese recorrido legacy no acredita disponibilidad para asignación. El nuevo desarrollo debe aplicar el requisito confirmado aunque el buscador antiguo sea más permisivo.

Evidencia actual y reutilización:

| Pieza | Observación | Decisión |
|---|---|---|
| `MiApp.Models/Models/Workflow/Usuario/UsuarioWorkflow.cs` | Declara `ESTADO_USUARIO` y `UTIL_ASIGNA_TAREA`. | Usar el campo existente, sin crear otro flag equivalente. |
| `WorkflowSuccessorDestinationRepository.IsActiveUserAsync(...)` | Comprueba ID, ruta y usuario activo; no disponibilidad de asignación. | No basta para acreditar elegibilidad de reasignación. |
| `WorkflowManagedDestinationRepository.ResolveDestinationAsync(...)` | Resuelve relaciones y usuario activo; no comprueba `UTIL_ASIGNA_TAREA`. | Completar con consulta/regla focal de disponibilidad. |
| `UsuarioWorkflowMapping.Register(...)` | Proyecta `UsuarioWorkflow.UTIL_ASIGNA_TAREA` como etiqueta `ASIGNAR_TAREA`. | Evidencia de mezcla de significado en el mapeo actual; no reemplaza autorización por perfil ni disponibilidad del candidato. |
| `WorkflowClaimsBuilder.Build(...)` | Proyecta `PermisosUsuarioWorkflow.UTIL_ASIGNA_TAREA`, procedente de `permisos_usuario_workflow`, como `wf.tarea.asignar`. | Es otro campo, de la tabla de permisos del actor; no equivale al campo homónimo del candidato en `usuario_workflow`. |

No confundir disponibilidad para recibir asignaciones con `estado_envio_correo` (notificación), `estado_balanceo_grupo` (balanceo), permiso del actor `wf.respuesta.tramite.reasignar` ni `Estado_Usuario_Para_Gestion_Respuesta` de Gestión. No aplicar esas condiciones como equivalentes.

Los dos campos `UTIL_ASIGNA_TAREA` tampoco son intercambiables. Un candidato puede ser elegible aunque su perfil no le permita asignar a terceros. El permiso de asignación del actor no vuelve elegible a un candidato deshabilitado. No se presume sincronización entre las tablas.

La disponibilidad es obligatoria en todos los modos de política. Ninguna configuración de áreas puede permitir candidatos inactivos o con asignación deshabilitada.

```text
GET de candidatos
  → filtrar en BD, antes de paginar:
       ESTADO_USUARIO = 1
       UTIL_ASIGNA_TAREA = 1
       misma ruta + relaciones + alcance de política
  → devolver candidato opaco

POST de reasignación
  → releer disponibilidad del candidato desde servidor
  → coordinar bloqueo/revalidación dentro de la transacción
  → ¿sigue activo y habilitado para asignación?
       SÍ → continuar; cerrar estado anterior y crear otro
       NO → HTTP 409 propuesto, sin mutación de negocio;
            exigir nueva búsqueda
```

Coordinar con el escritor que activa/desactiva asignación: una lectura solo antes del BEGIN deja una carrera. No cambiar los lectores compartidos de TerminarTarea sin revisar consumidores y regresión; preferir una comprobación específica para reasignación o una extensión compatible.

Pruebas previstas: activo/habilitado incluido; activo/deshabilitado excluido; inactivo/habilitado excluido; ambos deshabilitados excluido; valores nulos/desconocidos nunca habilitan por defecto; cambio entre búsqueda/confirmación produce conflicto; carrera de desactivación durante el POST; independencia respecto al correo y balanceo. No se ejecutaron pruebas durante esta revisión.

#### 5.5.1. Revisión ampliada del legado: disponibilidad no aplicada uniformemente

Se siguió específicamente el recorrido de correspondencia y se contrastó con los listados generales de Workflow. Conclusión de código estático: el flag existe y se administra, pero el flujo de reasignación de correspondencia revisado no aplica explícitamente `UTIL_ASIGNA_TAREA=1` ni en su buscador ni como revalidación de confirmación. No atribuir a ese recorrido las garantías de otros listados.

```text
ADMINISTRAR DISPONIBILIDAD
WebFormGestionFlujoTrabajoCamaras.aspx: columna ASIGNACION
  → operateFormatter_asing(...): checkbox de estado_asigna_tarea
  → evento click .cheke_event_asing
  → Service_cambia_estado_asignacion_usuario_workflow(usuario, estado)
  → WebServiceWorkflow.Service_cambia_estado_asignacion_usuario_workflow(
       parameter, estado_asig)
  → Class_usuario_workflow.Cambia_estado_asignacion_usuario_workflow(
       actor de sesión, usuario afectado, estado)
  → transacción: UPDATE usuario_workflow.UTIL_ASIGNA_TAREA
       + INSERT wf_log_gestion_usuario con ACTIVA/DESACTIVA ASIGNACION

LISTADOS GENERALES WORKFLOW
GetLista_listado_usuarios_workflow_ruta(DName)
GetLista_listado_usuarios_workflow_ruta_asignacion(DName)
Solicita_listado_usuarios_workflow_ruta(...)
  → ruta de sesión/parámetro + ESTADO_USUARIO=1 + UTIL_ASIGNA_TAREA=1

REASIGNACIÓN DE CORRESPONDENCIA
inicia_token_usuario_wf('tokenize-callable-demo_respuesta')
  → GetLista_usuarios_workflow_tokenize(DName)
  → nombre/cargo + ESTADO_USUARIO=1; LIMIT 100
     SIN filtro de UTIL_ASIGNA_TAREA ni ruta en esta consulta
  → selección única → R-ASIG-LISTA → Service_reasignar_tramite(...)
  → Service_reasigna_tramite(id_tarea, usuario_tokenize)
     permiso REASIGNA_RESPUESTA_TRAMITE + exclusión del propio actor
  → Pre_reasigna_tarea_gestion_correspondencia(...)
     validaciones de respuesta/aprobación + resolución grupo/actividad
  → Reasigna_respuesta_envia_tarea_usuario_batch(...)
     relación Gestión + datos de área/usuario + propietario de respuesta
  → Terminar_Tarea_Workflow_Bacth(..., estado_actividad=0)
     SIN revalidación explícita de UTIL_ASIGNA_TAREA en este núcleo revisado
```

Evidencia puntual adicional (rutas relativas al repositorio antiguo):

| Archivo / línea observada | Hallazgo |
|---|---|
| `workflow/WebFormGestionFlujoTrabajoCamaras.aspx:746` | Columna visible «ASIGNACION». |
| `js/workflow/WebFormGestionFlujoTrabajoCamaras.js:1153`, `:1236`, `:3133` | Renderiza flag, captura checkbox y llama al servicio de cambio. |
| `webservice/WebServiceWorkflow.asmx.vb:685` | Servicio de cambio invoca método con actor de sesión, afectado y estado. |
| `webservice/WebServiceWorkflow.asmx.vb:2989`, `:3047` | Dos buscadores de ruta aplican ambos flags. |
| `js/gestion_correspondencia/WebForm_interface_gestion_tramite.js:2143` | Buscador conectado al modal llama a `GetLista_usuarios_workflow_tokenize`. |
| `webservice/WebServiceWorkflow.asmx.vb:3362` | Ese buscador filtra solo actividad de cuenta, nombre/cargo y límite. |
| `webservice/WebService_gestion_correspondencia.asmx.vb:448` | Confirmación sin consulta explícita de disponibilidad del destinatario. |
| `workflow/ClassWorkflowUsuario.vb:545` | `Solicita_id_grupo_usuario_workflow` consulta grupo por ID sin filtrar los flags. |
| `Gestion/ClassGestorDocumental.vb:81` | `SolicitaIdUsuarioGestionRelacionadoUsuarioWorkflow` consulta relación por ID sin esos flags. |
| `Gestion/Classgestionrespuesta.vb:9255` | Datos de asignación consultan Gestión/área por ID, sin validar disponibilidad Workflow. |

Consecuencia: un usuario activo con asignación deshabilitada puede aparecer en el selector de correspondencia; además, no hay una barrera explícita de ese flag en la cadena estática de confirmación inspeccionada. También puede haber desactivación entre listado y ejecución. Es un defecto de consistencia entre recorridos legacy, no una excepción funcional que deba preservarse.

La conclusión se limita al código inspeccionado: no se ejecutó reasignación ni se evaluaron scripts configurados dinámicamente, triggers o datos de entorno. No se afirma una reproducción runtime. Para el nuevo flujo prevalece el requisito confirmado de ambos flags en búsqueda y confirmación, sin relajar la ruta fija ni modificar globalmente TerminarTarea.

#### 5.5.2. Aclaración tras revisión: campo de usuario y permiso homónimo son distintos

El usuario recordó que `UTIL_ASIGNA_TAREA` es un permiso para quien asigna. La revisión identifica una colisión de nombres en el código actual: el campo existe tanto en `UsuarioWorkflow` (tabla `usuario_workflow`) como en `PermisosUsuarioWorkflow` (tabla `permisos_usuario_workflow`). No se deben equiparar por su nombre.

| Origen exacto | Sujeto y uso observado |
|---|---|
| `usuario_workflow.UTIL_ASIGNA_TAREA` | Campo del destinatario. El legado lo filtra sobre `usuario` al buscar y resolver destinos de envío; administración lo activa/desactiva como asignación. |
| `permisos_usuario_workflow.UTIL_ASIGNA_TAREA` | Campo de perfil en el modelo actual. `WorkflowClaimsBuilder.Build(PermisosUsuarioWorkflow p)` genera `wf.tarea.asignar` cuando vale 1; corresponde al actor. |
| `REASIGNA_RESPUESTA_TRAMITE` / `wf.respuesta.tramite.reasignar` | Autorización específica del actor para el caso de reasignación de correspondencia. No sustituirla por el permiso genérico de asignar. |

Evidencia adicional del repositorio antiguo, más allá de WebForms: `Infrastructure/Repositories/Workflow/MySqlEnvioUsuarioRepository.vb` implementa `BuscarDestinos(...)` y `ResolverDestino(...)`. Sus métodos `LeerDestinosPaginados(...)` y `LeerDestinos(...)`, alrededor de líneas 209 y 174, filtran explícitamente `usuario.ESTADO_USUARIO=1 AND usuario.UTIL_ASIGNA_TAREA=1` sobre el usuario DESTINO. El filtro de confirmación también recibe ID de destinatario y actividad; no es un permiso del actor.

En ese flujo de envío directo, `Services/Workflow/Terminar/ServicioEnvioUsuarioTarea.vb` comprueba por separado `TieneCambioUsuario(contexto)` y `_autorizacionRepository.TieneCambioUsuario(contexto)`. `WorkflowLegacyEnvioUsuarioAutorizacionAdapter` relee el perfil del actor mediante `Class_permisos_usuarios_workflow.SolicitaPermisosUsuarioWorkflow(...)` para revalidar `CAMBIO_USUARIO`. El recorrido WebForms también comprueba sesión `CAMBIO_USUARIO` en `Valida_lista_usuarios_workflow_para_envio_tarea`. Son flujos de envío directo distintos de la reasignación de correspondencia.

En el backend actual, `PermisosUsuarioWorkflowR.SolicitaPermisosPerfilUsuarioWorkflow(...)` lee `permisos_usuario_workflow` por `Usuario_Workflow_idU_suario`; `UsuarioWorkflowR` lee `usuario_workflow`. Por tanto, sí existe el permiso recordado por el usuario, pero no invalida la evidencia de que el campo homónimo de la tabla de usuarios se usa como elegibilidad del destino en el legado. El mapeo `UsuarioWorkflowMapping` también genera una etiqueta desde el campo del usuario; documentar esa mezcla sin cambiar autenticación global durante esta exploración.

Para el caso nuevo mantener dos verificaciones independientes: permiso efectivo de reasignación del ACTOR, y estado activo/disponibilidad del DESTINATARIO leídos de la tabla de usuarios. No exigir que el destinatario tenga permiso de asignar o reasignar a terceros. No añadir automáticamente `wf.tarea.asignar` como requisito adicional del actor ni cambiar sus claims sin una decisión funcional y pruebas de compatibilidad.

### 5.6. Coherencia con Radicación y cobertura del área inicial

Riesgo planteado por el usuario: si Radicación asigna inicialmente a un área no contemplada por la política efectiva, la tarea podría quedar sin reasignaciones válidas aunque el POST nuevo sea correcto. La integración aprobada con el núcleo de TerminarTarea no resuelve por sí sola esa coherencia de configuración.

Distinguir dos riesgos: (1) que la reasignación envíe a un destino prohibido, que debe impedir su evaluación transaccional; (2) que otro recorrido coloque la tarea en un origen que la política no contempla, que requiere cobertura de configuración e integración explícita con los puntos de entrada. Una política de reasignación no debe reinterpretarse silenciosamente como autorización para todas las transiciones de Workflow.

Evidencia de Radicación: `TipoDocEntrante` incluye ruta, grupo y flujo configurados; `RegistroSolicitudRespuestaBuilder.ConstruirSolicitudRespuesta(...)` prepara responsable y área iniciales. Esos builders no acreditan una validación de política de reasignación ni representan por sí solos todo el protocolo de asignación Workflow. No se localizó la política nueva implementada; la coherencia debe diseñarse, no asumirse.

Propuesta pendiente de decisión funcional: vincular la política al tipo de trámite y validar su coherencia con la asignación inicial de Radicación al administrarla/activarla. El área de entrada se resuelve por destinatario Workflow → Gestión → área y debe tener un tratamiento explícito en la política. Para `AreasPermitidas`, representar transiciones dirigidas origen → destino, incluyendo áreas iniciales que puedan recibir ese tipo. Un área inicial puede ser origen sin ser destino autorizado para todas las demás áreas; no reducir el modelo a una lista plana de áreas.

```text
Tipo de trámite
  ├─ configuración de asignación inicial de Radicación
  └─ asignación a política de reasignación
       │
       ▼
Validación de coherencia al activar configuración [NUEVA]
  destinatario/área inicial tiene tratamiento en la política
  destinos no terminales contemplan sus orígenes posteriores
  ruta fija, relaciones válidas, reglas sin ambigüedad
       │
       ▼
Radicación / creación de tarea
  validar asignación inicial según su contrato
  comprobar cobertura de política si se aprueba este gate de entrada
       │
       ▼
Reasignación
  origen real del estado bloqueado → destino autorizado
  revalidar política vigente; ningún candidato fuera de alcance
```

Si se decide exigir control en tiempo de Radicación, incorporar validación focal del contexto/política antes del punto de confirmación de asignación mediante el servicio de dominio, sin llamar al POST de reasignación ni imponer su permiso al radicador. La ubicación exacta depende del protocolo de alta/asignación del checkout y debe verificarse antes de editar. No introducir escrituras de política en los builders ni asumir que una validación de UI es suficiente.

Un origen sin salida de reasignación no es necesariamente error: puede ser un destino de atención final deliberado. La configuración debe distinguir «sin reasignación permitida» de «origen olvidado/no configurado». No garantizar disponibilidad perpetua: aunque la configuración sea coherente, todos los usuarios permitidos pueden estar temporalmente inactivos/no disponibles. En ese caso informar ausencia de candidatos sin ampliar permisos o áreas automáticamente.

Revalidar al cambiar destinatarios iniciales, áreas de usuarios, relaciones Workflow/Gestión, asignación/versión de política y configuraciones de flujo relevantes. Para tareas existentes, analizar impacto antes de activar una versión que deje sus áreas de origen sin cobertura; no migrarlas ni reasignarlas automáticamente. Definir si la activación se bloquea, si se conservan versiones aplicables o si se requiere corrección explícita. Estas alternativas no están aprobadas aún.

La recomendación conserva contratos de terminación y añade comprobaciones de coherencia específicas: dos tipos de la misma ruta pueden tener políticas diferentes y un conector Normal puede tener un destino legítimo que no sea candidato de reasignación. Si también se exige que toda transición mantenga cobertura para reasignaciones futuras, incorporar esa condición explícitamente con pruebas y política de activación, no modificar globalmente TerminarTarea por inferencia.

Pruebas pendientes: área inicial fuera de cobertura, origen válido no presente como destino, transición A→B y tratamiento posterior de B, origen terminal intencional, cambio de área entre búsqueda/POST, actualización de configuración inicial, impacto en tareas históricas y ausencia temporal de candidatos. Integración con Radicación y reglas de activación aún requieren acuerdo; no están implementadas por documentar este riesgo.

### 5.7. Análisis arquitectónico de origen libre y destinos controlados

Revisión: 2026-11-04. Alternativa solicitada por el usuario para análisis, aún pendiente de aprobación funcional. «Origen libre» significa que el área del responsable actual no condiciona el conjunto de áreas de destino. Mantiene identidad/propiedad de tarea, permiso, autorización empresarial y por objeto, relaciones válidas, ruta fija y auditoría. No significa actor libre ni acceso desde cualquier empresa.

Esta alternativa sustituiría, si se aprueba, la matriz origen → destino de 5.6 por una lista explícita de áreas destino por política efectiva del tipo de trámite. El análisis de cobertura de áreas iniciales se conserva como antecedente, pero no sería una condición necesaria para reasignar: una tarea inicialmente en un área fuera de la lista podría entrar a un destino permitido sin agregar su origen a la configuración.

```text
Tarea y responsable actuales válidos
  → autorizar actor y contexto empresarial/documental
  → resolver tipo de trámite y política efectiva
  → obtener área origen para auditoría, sin usarla como filtro de política
  → candidatos = intersección de:
       misma ruta persistida
       ámbito de empresa/objeto autorizado
       área destino permitida (o toda la ruta si está configurado)
       usuario_workflow.ESTADO_USUARIO = 1
       usuario_workflow.UTIL_ASIGNA_TAREA = 1
       relaciones Gestión/Workflow/grupo/actividad válidas
       compatibilidad del flujo conservado
       candidato distinto del actor
  → confirmar con revalidación transaccional
```

Los modos coherentes con esta alternativa son `AreasDestinoPermitidas` y `TodaLaRuta`, como nombres conceptuales nuevos. `MismaArea` depende del origen: no mantenerlo dentro de una supuesta regla de origen libre absoluto. Si se conserva como modo adicional, documentar que usa otra semántica. Una lista vacía no equivale a toda la ruta: distinguir configuración incompleta, política deshabilitada y ausencia temporal de usuarios elegibles. No conceder acceso por omisión.

Ventajas: no requiere enumerar orígenes iniciales de Radicación; reduce combinaciones administrativas; habilita corrección de asignaciones que están fuera del conjunto destino; búsqueda y confirmación evalúan el mismo predicado de destino. Si A no está permitida como destino pero B sí, A→B puede ser válida y B→A debe rechazarse. Que una tarea ya esté en B no habilita por sí solo cualquier otro usuario/área.

Límite funcional: origen libre permite que cualquier propietario autorizado del tipo de trámite, dentro del alcance permitido, solicite el traslado a cualquier destino admitido. Si se requieren pares de áreas, niveles de autorización entre áreas o vías de aprobación específicas, ese modelo no las expresa; no añadir excepciones implícitas por rol. No garantiza disponibilidad permanente de candidatos ni evita reasignaciones repetidas/cíclicas; preservar vencimiento y auditar el motivo y secuencia, sin introducir límites de negocio no acordados.

#### Hallazgo de compatibilidad operativa: nuevo responsable frente a propietario de respuesta

Inspección de `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaService.cs`, método `Preparar(...)`, líneas 56–57: exige `contexto.IdArea == identidad.IdArea` y autoriza al usuario obtenido con `(contexto.IdPropietario > 0 ? contexto.IdPropietario : contexto.IdResponsable)`. `PreparacionRespuestaRepository.Contexto(...)` obtiene `IdPropietario` desde `id_usuario_gestion_propietario` e `IdResponsable` desde `ID_REMIT_DEST_INT`.

Consecuencia condicionada a datos reales: si la reasignación actualiza responsable/área pero conserva un `id_usuario_gestion_propietario` positivo del usuario anterior, el nuevo responsable puede quedar denegado por ese endpoint aunque pertenezca al área destino correcta. Incluso una reasignación dentro de la misma área puede presentar el conflicto. Por tanto, la recomendación previa de conservar propietario por paridad con el legado no basta para acreditar continuidad operativa.

No resolver cambiando el propietario automáticamente ni debilitando la autorización del endpoint. Revisar su semántica y consumidores y acordar si se transfiere propiedad operativa o se distingue propietario histórico de autorización por responsable vigente. El control debe autorizar al nuevo responsable según el contrato acordado y evitar que el anterior conserve acceso operativo indebidamente. La resolución de este hallazgo es condición de habilitación y puede requerir modificación focal con pruebas ERR/LEG/DOC aplicables; no está implementada por esta exploración.

`PreparacionRespuestaRepository.Identidad(...)` además exige Gestión activa y `estado_usuario_para_gestion_respuesta=1`. No convertir ese campo en requisito global de todo candidato sin decisión funcional: distinguir tareas sin respuesta de capacidades necesarias para gestionar una respuesta existente. La selección debe acreditar que el nuevo responsable puede continuar el trabajo que la tarea requiere, sin confundir disponibilidad Workflow con autorización/documentación de Gestión.

También `WorkflowManagedDestinationRepository.ResolveDestinationAsync(...)` solo proyecta la relación Gestión/Workflow y actividad: no valida área destino, empresa, acceso documental o `UTIL_ASIGNA_TAREA`. Reutilizarlo no acredita el predicado completo de la política.

Radicación no necesita usar la lista de destinos de reasignación como filtro obligatorio de asignación inicial bajo esta alternativa. Sí necesita persistir relación confiable tarea/tipo/plantilla y permitir evaluar la política del trámite. Cambios de tipo, política, área del destinatario y configuración de flujo deben revalidarse; el origen libre no resuelve esas inconsistencias.

Pruebas antes de habilitar: origen fuera de lista hacia destino permitido; origen fuera de lista hacia destino prohibido; regreso a origen no permitido rechazado; política vacía sin apertura automática; aislamiento empresarial y por objeto; ausencia de respuesta; respuesta existente con propietario anterior positivo; continuidad real del nuevo responsable y acceso anterior según política; cambio de área del candidato entre GET/POST; lista válida con cero usuarios disponibles; nuevo estado/logs transaccionales; vencimiento conservado; terminación/regresión de destino gestionado. Sin ejecución de pruebas en esta revisión.

Dictamen: opción recomendable para un primer alcance si el negocio autoriza distribución por lista de destinos independiente del origen. Reduce el bloqueo por áreas de entrada no configuradas, pero su habilitación queda condicionada a política/alcance claros y continuidad operativa del receptor, especialmente autorización de respuesta y compatibilidad de flujo. No declarada aprobada por haber solicitado este análisis.

### 5.8. Requisito confirmado: reasignación administrativa desde otro módulo, incluso sin política

**Estado de la decisión: APROBADA por el usuario el 2026-11-09 («aprobada»).** El administrador puede reasignar sin política, sin restricción de áreas de política y sin ser el responsable actual, con autorización administrativa explícita sobre la tarea y su ámbito. Se mantienen la misma ruta, destinatario activo y habilitado con capacidad de continuar el trabajo, transferencia completa de asignación, cierre y creación de estado, transacción atómica y auditoría de administrador, motivo y responsables anterior/nuevo. La aprobación se refiere a este recorrido administrativo; no aprueba automáticamente los modos, asignación ni versionado propuestos para la política ordinaria, ni fija nombres de permisos o endpoints.

La aclaración funcional del usuario exige cambiar los datos de asignación necesarios para que el destinatario siga trabajando. Si existe respuesta, transferir sus datos de responsabilidad y resolver coherentemente la autorización operativa, incluido el uso actual de `id_usuario_gestion_propietario`; actualizar solo el estado Workflow o el nombre del responsable no cumple el requisito. La semántica y adaptación física de ese campo siguen pendientes de diseño y pruebas según 5.7 y 7.5. La ausencia comprobada de respuesta sigue admitida y no exige crear una artificial.

El usuario aclaró que la función se liberará para que un administrador desde otro módulo pueda reasignar inclusive sin políticas. Este requisito amplía el caso ordinario: la política configurable deja de ser dependencia universal del mecanismo de asignación. No exige que el administrador sea el responsable actual; debe tener autorización administrativa explícita sobre la tarea y su ámbito.

| Aspecto | Recorrido ordinario | Recorrido administrativo requerido |
|---|---|---|
| Actor | Responsable autorizado con permiso de reasignación. | Administrador autorizado para reasignar objetos de su ámbito; no requiere propiedad actual. |
| Política de áreas | Se evalúa configuración aplicable y sus reglas. | Puede ejecutar sin política; restricción de áreas de esa política no gobierna la excepción administrativa. |
| Candidatos | Elegibilidad base intersectada con política. | Elegibilidad base y alcance administrativo, sin exigir pertenencia a la lista de áreas de política. |
| Ruta | Misma ruta persistida. | Misma ruta persistida; no se ha autorizado cambio de ruta. |
| Disponibilidad y relaciones del destino | Activo, asignación habilitada y relaciones válidas. | Se mantienen; ausencia de política no autoriza destinos inactivos o inconsistentes. |
| Estado y persistencia | Nuevo estado, transacción, logs e idempotencia. | Mismas garantías y persistencia compartida. |
| Auditoría | Actor, origen/destino, motivo y política efectiva. | Actor administrador, alcance autorizado, origen/destino, motivo y ejecución administrativa sin aplicación de política. |

El contrato de autorización administrativa y su nombre de permiso quedan por definir; no se encontró ni se implementó aquí una nueva capacidad administrativa. Usar autorización explícita de reasignación administrativa con alcance de empresa/objeto; no interpretar cualquier claim/rol llamado administrador como acceso global. No confundir con el permiso genérico `wf.tarea.asignar` ni con el flag de disponibilidad del destinatario.

Propuesta de frontera: endpoints de búsqueda/confirmación administrativos diferenciados, o una frontera inequívoca con autorización administrativa equivalente, delegando al mismo servicio de dominio. Las rutas y nombres definitivos no están acordados. Un `ignorarPolitica=true` enviado por el navegador no concede el modo: el servidor lo autoriza explícitamente. No seleccionar el modo automáticamente por módulo origen ni convertir una operación ordinaria fallida en administrativa. Un usuario administrador podría usar ambos recorridos; debe quedar inequívoco cuál solicitó y fue autorizado.

```text
Módulo de correspondencia                  Otro módulo administrativo
  búsqueda / POST ordinarios                 búsqueda / POST administrativos
          |                                            |
  permiso y propiedad                         autorización administrativa
  + política requerida                        + ámbito sobre la tarea
          |                                            |
  filtro por áreas de política                sin exigir política ni propiedad
          |                                   del actor; motivo administrativo
          +-----------------------+--------------------+
                                  v
                 Elegibilidad base del destinatario
                 ruta fija, empresa/objeto autorizado,
                 activo y habilitado para asignación,
                 Gestión/área/grupo/actividad/flujo válidos
                                  |
                                  v
                 Plan confiable de nuevo estado
                 [integración aprobada con destino gestionado]
                                  |
                                  v
                 Ejecutor compartido en una transacción
                 bloqueo + cierre + nuevo estado de misma tarea
                 respuesta/log si existe + colaboraciones
                 auditoría del modo + idempotencia
                                  |
                                  v
                 COMMIT → notificación al destinatario
```

La consulta administrativa no debe depender de una política, de su asignación al tipo de trámite ni de tener respuesta. Debe acreditar el contexto persistido de tarea/ruta y ámbito administrativo necesario. Identificadores desconocidos o inconsistencias de relaciones siguen siendo errores; la ausencia admisible de política no equivale a ignorar fallos de lectura necesarios para autorizar o validar el destino.

Construcción del plan y ejecución deben recibir un contexto de autorización confiable emitido en servidor que distinga operación ordinaria/administrativa. Al bloquear la tarea, comprobar propietario/versión esperados como datos de concurrencia, pero no exigir que propietario sea igual al actor en modo administrativo. Esto impide reutilizar íntegramente `CompleteWorkflowTaskService`, cuyo recorrido actual verifica igualdad de actor/propietario; reutilizar sus componentes inferiores compatibles.

Auditoría e idempotencia deben distinguir el modo para impedir que una key de operación ordinaria se repita como administrativa con efectos distintos. Registrar política no aplicada/ausente de forma explícita; no fabricar ID ni versión de política. El responsable anterior y el administrador son identidades diferentes. El motivo es obligatorio en el recorrido administrativo aprobado; sus límites y formato quedan por concretar.

«Sin política» no autoriza por inferencia omitir bloqueos documentales, reasignar tareas cerradas, invalidar aprobaciones, permitir autoasignación, cambiar empresa/ruta o reparar datos automáticamente. Esas excepciones no han sido solicitadas. La autorización operativa posterior del nuevo responsable, incluido el conflicto de `id_usuario_gestion_propietario` descrito en 5.7, sigue siendo condición de habilitación.

Pruebas requeridas: administrador no propietario y sin política puede buscar/confirmar dentro de su ámbito; usuario ordinario no puede forzar modo administrativo; ausencia de política bloquea solo el modo ordinario; candidato fuera de lista de áreas de política pero válido dentro del ámbito administrativo; empresa/objeto no autorizados rechazados; candidato inactivo/no disponible rechazado; responsable cambia concurrentemente; modo incluido en key/hash y auditoría; error de log revierte todo; notificación funciona sin política/respuesta; regresión de terminación intacta. Son requisitos de implementación, sin ejecución de pruebas en esta consolidación.

### 5.9. Requisito obligatorio confirmado: atomicidad de todos los registros de reasignación

El usuario exige que todo el registro de tablas de reasignación sea atómico. Aplica por igual a la operación ordinaria y a la administrativa sin política. Un fallo de cualquier escritura requerida impide confirmar todas las demás. No se admite degradación a commits separados, actualización parcial ni compensación posterior como sustituto de la transacción.

| Participante de la operación | Obligación en la misma transacción |
|---|---|
| `estados_tarea_workflow` | Cerrar el estado anterior e insertar el nuevo para la misma tarea; exactamente un activo al confirmar. |
| `ra_respuesta_radicado`, si existe respuesta aplicable | Actualizar los cinco campos de responsabilidad mediante condición de identidad/estado esperados. |
| `ra_log_respuesta_radicado`, si existe respuesta aplicable | Insertar el log de reasignación junto con el cambio de responsabilidad; su fallo revierte toda la operación. |
| `ra_cd_documentos_compartidos`, si hay colaboraciones aplicables | Transferir registros correspondientes, con condiciones/cardinalidad verificadas. |
| Auditoría Workflow y registro de la operación | Registrar reasignación, modo, actor, origen/destino y estados anterior/nuevo mediante el mismo scope. Tabla/contrato definitivo pendientes; no etiquetar como terminación. |
| Intención/resultado de idempotencia de reasignación | Reserva y resultado canónico persistidos dentro del mismo límite; nunca confirmar una reserva aislada por fallo del resto. |
| Intención durable de notificación requerida | Registrar el evento pendiente dentro de la transacción de reasignación, con identidad estable y datos/referencia suficientes para recuperación. No depender solo de una llamada en memoria después del commit. |
| Cualquier otra escritura derivada que se incorpore al caso | Debe utilizar el mismo scope; inventariarla y cubrirla con inyección de fallos antes de habilitar. |

```text
Resolver autorización, contexto y topología
  → ¿todas las tablas participantes admiten transacción compartida?
       NO → rechazar sin modificar ninguna tabla
       SÍ → BEGIN [una conexión / una transacción]
              bloquear y revalidar estado, candidato y datos requeridos
              reservar idempotencia
              cerrar estado anterior
              insertar estado nuevo
              si existe respuesta: actualizarla e insertar su log
              transferir colaboraciones aplicables
              insertar auditoría de reasignación
              guardar intención durable de notificación
              completar resultado idempotente
            COMMIT único

Fallo antes de commit → ROLLBACK de todos los participantes
Commit confirmado → despacho externo de correo/cola recuperable e idempotente
```

Reutilizar `IWorkflowTransitionUnitOfWork.ExecuteAsync(...)` y `WorkflowTransitionScope`. Todos los escritores reciben `scope.Connection` y `scope.Transaction`; no deben abrir conexión propia, iniciar/confirmar transacción local ni invocar un caso de uso que confirme por separado. Comprobar topología, proveedor, tablas transaccionales y privilegios WF/DA de todos los participantes, incluyendo auditoría, idempotencia e intención de correo. Si están en dominios transaccionales incompatibles, no habilitar el caso hasta resolver la arquitectura; un alias distinto no demuestra ni descarta por sí solo atomicidad.

El UoW existente confirma cuando su delegado termina correctamente. Por tanto, devolver `Success=false` desde un escritor y dejar terminar el delegado no basta para asegurar rollback. El ejecutor debe convertir un fallo requerido en aborto explícito mediante el mecanismo admitido por el UoW, preservando la causa. Verificar cardinalidades y no continuar tras fallos de resultados sin excepción. La ausencia comprobada de respuesta/colaboraciones significa rama no aplicable, no escritura fallida.

La intención durable del correo pertenece al commit de reasignación; el envío al proveedor y la publicación externa de cola ocurren después. Las tablas operativas del servicio de correo que se alimenten posteriormente pertenecen a su procesamiento recuperable, no pueden presentarse como parte de una transacción WF/DA ya confirmada. Si se decide insertar su outbox directamente como participante de la reasignación, adaptar explícitamente el contrato a scope compartido y verificar todos sus registros dependientes; el actual `RegistrarDespachoAtomicoAsync` independiente no acredita esa integración. No mantener una transacción de base de datos mientras se llama a SMTP/proveedor/cola.

El despacho fallido después de commit conserva negocio y evento pendiente. Una caída entre commit y despacho debe recuperarse desde esa intención durable sin volver a cerrar/crear estados. El outbox genérico deshabilitado no cumple este requisito por existir su interfaz.

Pruebas de aceptación obligatorias: inyectar fallo en cada escritura y comprobar que todas las tablas de reasignación conservan su estado previo, incluyendo ausencia de nuevos logs/reservas/eventos; probar ambas ramas con/sin respuesta y ambos modos ordinario/administrativo; éxito con un único estado activo y logs/evento correspondientes; cancelación, conflicto concurrente y fallo de rollback conservando causa principal; repetición idempotente sin duplicados; topología no elegible sin escrituras. Ante pérdida de conexión durante COMMIT, el resultado puede ser indeterminado: verificar resultado durable por idempotencia antes de repetir y no afirmar rollback sin evidencia. No se han ejecutado estas pruebas durante la exploración.

#### 5.9.1. Límite transaccional de la integración aprobada con TerminarTarea

La atomicidad debe incluir la ejecución del cierre/creación de estado reutilizada de TerminarTarea. No son dos procesos que confirman consecutivamente: el ejecutor de reasignación utiliza los componentes compartidos dentro de una única unidad de trabajo que abarca Workflow y DA. La integración aprobada de 7.4 se conserva y esta sección fija su contrato transaccional.

Código real: `CompleteWorkflowTaskService.CompleteAsync(...)` invoca `_unitOfWork.ExecuteAsync(...)` y su método privado `ExecuteInTransactionAsync(...)` llama a `_taskRepository.CloseAsync(...)` y `_successorRepository.CreateStateAsync(...)` / `CreateAsync(...)` con el mismo `scope`. Los contratos existentes de cierre/creación ya permiten recibir ese scope. No invocar `CompleteAsync(...)` desde dentro de la transacción de reasignación: abriría su propia ejecución y aplica efectos/contratos de terminación.

```text
TerminarTarea actual                         Reasignación ordinaria/admin
  preparar Normal/Final                       autorizar modo y destino
  reglas de terminación                       política si corresponde
            |                                           |
            +------------ plan de estado compatible ----+
                                                        |
                                                        v
                           UNA UoW PARA TODA LA REASIGNACIÓN
                           BEGIN → WorkflowTransitionScope S
                             |
                             +→ bloqueo y revalidación
                             +→ núcleo Workflow reutilizado de TerminarTarea
                             |    CloseAsync(..., S, ct)
                             |    CreateStateAsync(taskId, plan, S, ct)
                             |    sin BEGIN/COMMIT propios
                             +→ respuesta y log de respuesta, si existe, con S
                             +→ colaboraciones aplicables, con S
                             +→ auditoría de reasignación, con S
                             +→ intención de notificación, con S
                             +→ idempotencia y resultado, con S
                           COMMIT único de la UoW
```

Si para compartir esa secuencia se extrae un componente desde el ejecutor actual, debe recibir un `WorkflowTransitionScope` ya abierto y devolver IDs/resultado de estado, sin ser dueño de la transacción ni disparar correo. TerminarTarea conserva su frontera pública y semántica, consumiendo el componente de forma compatible; reasignación añade sus escritores al mismo scope. La extracción es trabajo de implementación pendiente y exige regresión, no un componente ya disponible por nombrarlo aquí.

No compartir por invocación HTTP entre controllers ni por transacciones anidadas. Tampoco confirmar primero Workflow y después DA/logs: un fallo en `ra_log_respuesta_radicado`, colaboraciones o intención durable debe revertir también el cierre e inserción Workflow ejecutados por los componentes reutilizados.

Prueba decisiva de esta integración: provocar fallo de log DA después de crear el estado mediante el componente compartido y verificar que sigue activo el estado Workflow anterior, no persiste el nuevo y no quedan cambios de responsable/colaboraciones/auditoría/evento/idempotencia. Completar con éxito conjunto y regresión Normal/Final, destino gestionado, cancelación y concurrencia. No se han ejecutado estas pruebas en la exploración.

## 6. API contextual de búsqueda del destinatario

Contrato propuesto, todavía no implementado:

```text
GET /api/workflow/tareas/{idTarea}/reasignaciones/destinos
    ?search=nombre-o-cargo&page=1&pageSize=20
```

Debe devolver únicamente destinos elegibles para esa tarea: referencia opaca, nombre/cargo seguros y paginación. No es un buscador general de usuarios. La emisión del candidato no sustituye la revalidación al confirmar.

El GET autoriza al actor con el permiso específico de reasignación, pero filtra disponibilidad usando `usuario_workflow` del candidato: `ESTADO_USUARIO=1 AND UTIL_ASIGNA_TAREA=1`. No filtrar los candidatos exigiendo `permisos_usuario_workflow.UTIL_ASIGNA_TAREA=1` ni un claim `wf.tarea.asignar` del destinatario. El POST repite ambas comprobaciones por separado con datos vigentes. El recorrido administrativo de 5.8 aplica la misma elegibilidad base con autorización propia, sin exigir política y sin filtrar sus áreas como restricción del modo administrativo.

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

### 7.2. Integración aprobada

Decisión aprobada por el usuario el 2026-11-03: crear política y ejecutor de reasignación propios, integrados con la resolución del destino, construcción del plan de estado y núcleo transaccional utilizados por TerminarTarea, según el detalle de 7.4. No llamar al POST de terminación ni agregar una rama ordinaria que eluda permisos/reglas de reasignación. La clase/método definitivos de la nueva política y ejecutor no existen aún.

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

### 7.4. Integración con el destino gestionado de TerminarTarea (autogestión)

**Estado de la decisión: APROBADA por el usuario el 2026-11-03 («aprobada integracion»).** Alcance: política de reasignación aplicada antes de construir el estado, selección de candidato desde frontend validada en servidor, reutilización de resolución de destino y construcción del plan compatibles con destino gestionado, y uso del núcleo transaccional existente. La aprobación no transforma las propuestas pendientes de modos/asignación de políticas en decisiones definitivas ni acredita código implementado.

El usuario identificó la similitud entre reasignación y la política que denomina autogestión, diferenciada por el destinatario seleccionado desde frontend. En el código inspeccionado no se localizó un símbolo literal Autogestion; el recorrido compatible con esa descripción es `WorkflowManagedDestinationResolver` y la preparación `ManagedDestination`. Esta correspondencia identifica el análisis, no renombra contratos ni acredita otros flujos no inspeccionados.

Hallazgo que concreta la reutilización de actividad/campos de flujo:

`WorkflowManagedDestinationResolver.ResolveAsync(...)` llama a `repository.ResolveDestinationAsync(responseRow.InternalResponsibleId, request.RouteId, ...)` y construye `ManagedDestinationSuccessorPlan` con:

| Campo del plan actual | Valor real de destino gestionado |
|---|---|
| `RouteId` | Ruta de la tarea recibida en contexto confiable. |
| `ActivityId` | Actividad resuelta desde el grupo del destinatario. |
| `WorkflowUserId` / `WorkflowGroupId` | Usuario y grupo resueltos desde persistencia. |
| `FlowId` | Flujo actual o cero cuando no existe. |
| `FlowActivityId` | Actividad actual del flujo si existe flujo; cero si no. |
| `FlowWorkflowUserId` | Destinatario Workflow si existe flujo; cero si no. |

Por tanto, conservar la posición del flujo y derivar actividad de ruta desde grupo destino ya tiene una implementación de referencia. Reasignación puede compartir ese algoritmo después de validar candidato y compatibilidad de sus relaciones. La construcción de estos campos no demuestra por sí misma que cualquier usuario de la ruta pueda asumir cualquier actividad del flujo: completar la regla de compatibilidad y sus pruebas.

Diferencias que impiden reutilizar íntegramente el caso de uso cambiando solo usuario:

- El destino actual se obtiene del responsable de una respuesta existente; en reasignación se obtiene de un candidato opaco seleccionado en el cliente y revalidado por servidor.
- `WorkflowManagedDestinationResolution.IsReady` exige `ResponseId > 0` y los tokens también lo incluyen. Reasignación debe funcionar sin respuesta; no relajar esa condición en el contrato existente ni fabricar una respuesta.
- `WorkflowManagedResponseEvaluator` aplica requisitos de confirmación de respuesta cuando el actor es su responsable. Esas reglas de terminación no equivalen a las de reasignación.
- `WorkflowTerminationPreparationResolver.ResolveManagedAsync(...)` prepara transición de Radicación `expectedState: 0` a `targetState: 2` y posible vinculación de respuesta. Reasignar no autoriza ese cambio de estado por el hecho de reutilizar un plan Workflow.
- La preparación gestionada establece `EmailNotificationEnabled = false`; reasignación tiene integración de notificación propia por resolver.
- Disponibilidad `usuario_workflow.UTIL_ASIGNA_TAREA`, permiso específico del actor, política configurable de áreas, transferencia de responsabilidad y colaboraciones deben permanecer en el caso de reasignación.

Integración arquitectónica aprobada; implementación y adaptación focal del código compartido pendientes:

```text
TerminarTarea / destino gestionado                 Reasignar trámite
  responsable obtenido de respuesta                candidato opaco del frontend
  reglas de terminación vigentes                   reglas de reasignación
             |                                                |
             |                                  validar referencia, permiso,
             |                                  política, actividad y disponibilidad
             +-----------------------+------------------------+
                                     v
                     Resolución confiable del destino
                     Gestión ↔ Workflow → grupo → actividad
                     [lectores reales reutilizables]
                                     |
                                     v
                     Construcción del plan de estado
                     misma ruta; actividad del grupo destino;
                     conservar flujo/actividad del flujo si existen;
                     responsable del flujo = destinatario
                     [algoritmo a compartir de forma focal]
                                     |
                    +----------------+-----------------------+
                    v                                        v
          Ejecutor de terminación                  Ejecutor de reasignación
          efectos actuales conservados             responsabilidad/colaboraciones
                    |                              auditoría/correo propios
                    +----------------+-----------------------+
                                     v
                     UoW + bloqueo + cierre + CreateStateAsync
                     [núcleo existente, según compatibilidad]
```

Criterio aprobado de integración: reutilizar lectores y `IWorkflowStateRepository.CreateStateAsync(...)`, compartiendo la construcción compatible del plan mediante adaptación focal. Mantener adaptadores y contratos actuales de terminación y cubrir equivalencia antes/después. No agregar un ID de usuario opcional al comando de terminación para saltar sus validaciones ni introducir flags genéricos que mezclen efectos de ambos casos. El frontend propone un candidato; solo el backend construye instrucciones confiables de usuario, grupo, actividad y flujo.

Distribución prevista de responsabilidades: política y orquestación en `MiApp.Services/Service/Workflow/Reasignar/`; lectura de configuración/candidatos y escritores específicos en `MiApp.Repository/Repositorio/Workflow/Reasignar/`; contratos/modelos en DTOs/Models y controllers específicos en DocuArchi.Api. Son ubicaciones propuestas para piezas nuevas. La integración compartida se materializa después de evaluar política/candidato, sin trasladar los efectos de cierre de Radicación ni los requisitos de respuesta del ejecutor de terminación.

Pruebas focales pendientes: mismo destino/contexto genera mismos campos de plan que el recorrido gestionado actual; rama sin flujo con tres campos cero; rama con flujo conserva FlowId/FlowActivityId y cambia FlowWorkflowUserId; candidato sin compatibilidad de flujo rechazado; ausencia de respuesta válida para reasignación; no cierre implícito de Radicación; no cambios en reglas, tokens, idempotencia o respuesta HTTP de terminación. Se inspeccionaron `WorkflowManagedDestinationResolverTests`, sin ejecutar la suite ni certificar cobertura del caso nuevo.

### 7.5. Escritura de respuesta y log de dominio: alcance explícito

La integración del plan Workflow no sustituye la transferencia de responsabilidad ni su log en Radicación. Estas escrituras estaban identificadas de forma resumida; esta sección fija su inventario y distingue comportamiento histórico de propuesta para el nuevo ejecutor. Sigue sin existir implementación nueva ni pruebas ejecutadas.

#### Columnas que actualiza el legado en la reasignación a otro usuario

`Classgestionrespuesta.Reasigna_respuesta_envia_tarea_usuario_batch(...)`, líneas 10506–10508, actualiza exactamente:

| Columna de `ra_respuesta_radicado` | Valor que corresponde al destino |
|---|---|
| `ID_REMIT_DEST_INT` | ID del usuario de Gestión relacionado con el candidato Workflow; no el ID Workflow. |
| `ID_AREA` | ID del área del nuevo usuario de Gestión. |
| `AREA_RESPONSABLE` | Nombre del área obtenido del catálogo del servidor. |
| `USUARIO_RESPONSABLE` | Nombre del nuevo usuario de Gestión. |
| `CARGO_RESPONSABLE` | Cargo del nuevo usuario de Gestión. |

El legado filtra solo por `RADICADO`. El nuevo ejecutor debe identificar una respuesta única, comprobar su vinculación y usar UPDATE parametrizado/condicional por ID de respuesta y responsable/versión esperados. Si existe respuesta aplicable, exigir exactamente una actualización; si su ausencia fue comprobada, omitir ese UPDATE y continuar. Error de consulta, duplicidad o conflicto no equivale a ausencia.

El cambio de esos cinco campos es obligatorio cuando existe respuesta. Reutilizar `ManagedDestinationSuccessorPlan` o crear otro estado Workflow no los actualiza automáticamente.

#### Campos que no deben alterarse implícitamente

- `ID_TAREA_WF` e `ID_RUTA_WF`: se mantienen tarea/ruta. La nueva identidad es `id_Estado` de Workflow, no un nuevo ID de tarea. Una vinculación histórica ausente requiere política explícita; no usar reparación silenciosa como parte de la búsqueda.
- `id_usuario_gestion_propietario`: es distinto de `ID_REMIT_DEST_INT`; el UPDATE legacy de reasignación no lo modifica. No equiparar propietario histórico con responsable operativo ni transferir este campo sin requisito expreso y revisión de consumidores. La revisión posterior de 5.7 identifica que `PreparacionRespuestaService.Preparar(...)` prioriza ese campo para autorizar: conservarlo sin resolver esa semántica puede bloquear al destinatario nuevo. Es un pendiente de compatibilidad obligatorio, no una regla de preservación incondicional.
- `FECHA_RESPUETA`, `HORA_RESPUESTA`, `RADICADO_RESPUESTA`, documentos, firmas, estados de respuesta/envío y vencimiento: reasignar no confirma, revierte ni crea una respuesta y no reinicia plazos por sí mismo.
- `UPDATED_AT` u otro marcador de versión: comprobar soporte del esquema, triggers y consumidores de preparación/contexto histórico. Si se usa para concurrencia o actualización incremental, definir y probar cómo refleja el cambio; no asumir que actualizar responsable actualiza ese marcador automáticamente.

#### Log histórico de respuesta: inventario real

El mismo método inserta en `ra_log_respuesta_radicado`, líneas 10489–10512:

| Columna | Valor observado en reasignación ordinaria legacy |
|---|---|
| `desc_op` | `REASIGNACION`. |
| `USER_OPER` | Login Workflow del actor en sesión. |
| `ID_USER` | ID Gestión del actor. |
| `DATE_TRANS` | Fecha operativa formateada para almacenamiento. |
| `ID_RESPUESTA_RADICADO` | ID de la respuesta reasignada. |
| `IP_TRANS` | IP/origen registrado por el servidor. |
| `HORA_REGISTRO` | Instante/hora de la operación. |
| `MODULO_REGISTRO` | Literal histórico `GESTION CORRESPODENCIA`. |
| `CAMPOS` | Descripción de actor, respuesta, radicado y destinatario con ID/nombre/cargo. |
| `id_usuario_gestion_afectado` | ID Gestión del NUEVO destinatario en este recorrido. |

No confundir la última columna con el usuario relevado: en `Reasigna_respuesta_tarea_manual(...)` («Asumir»), el legado usa `REASIGNA RESPUESTA` y registra al anterior responsable afectado. El nuevo flujo ordinario debe mantener semántica compatible para los lectores del log; registrar también origen/destino inequívocos en la auditoría estructurada, sin reinterpretar silenciosamente una columna histórica.

La literalidad definitiva de módulo/descripción, formato de fecha/hora y campos permitidos del detalle debe verificarse con los lectores históricos. No copiar SQL concatenado. Texto auditado se parametriza, se obtiene del servidor y se distingue de logs técnicos; no trasladar datos personales/documentales del detalle a telemetría.

#### Auditoría Workflow y log de respuesta cumplen funciones distintas

`DapperCrudWorkflowTerminationAuditStore` escribe en `wf_log_workflow` con operación `Termina` y descripciones de terminación. No reutilizar esa operación para registrar una reasignación. Se necesita una entrada de reasignación que enlace tarea, estado anterior/nuevo, actor Workflow/Gestión, origen/destino, áreas, motivo, política/asignación/versión y correlación, según columnas/estructura que se acuerden.

`RegistroLogRespuestalBuilder` e `IRegistroLogRespuestalBuilder`, en `MiApp.Repository/Repositorio/Radicador/Tramite/`, construyen auditoría INICIAL de respuesta; su existencia no acredita un builder de reasignación. `RegistrarRadicacionEntranteRepository` ya inserta el log inicial parametrizado, pero ese caso de alta y su texto deben conservarse. Reutilizar el mecanismo compatible de inserción con scope, no el significado de la operación inicial.

```text
BEGIN: scope compartido Workflow + DA
  → bloquear/revalidar tarea, destino y contexto
  → cerrar estado anterior e insertar estado nuevo de LA MISMA tarea
  → ¿existe respuesta relacionada válida?
       SÍ → actualizar los cinco campos de responsabilidad
          → insertar ra_log_respuesta_radicado: REASIGNACION
       NO → omitir UPDATE e INSERT de respuesta/log de respuesta
          → no crear respuesta ni ID de respuesta artificial
  → transferir colaboraciones aplicables
  → registrar siempre auditoría Workflow de reasignación
  → guardar resultado idempotente
COMMIT
  → solicitar notificación posterior; fallo de correo no borra auditoría

Fallo de UPDATE, INSERT de log o cualquier otra escritura requerida
  → ROLLBACK completo; no confirmar únicamente el nuevo estado Workflow.
Replay idempotente → no duplicar estado, log de respuesta ni auditoría.
```

El `WorkflowRadicacionTransitionRepository` de terminación no cubre lo anterior: actualiza estado de Radicación y puede vincular `ID_RUTA_WF`/`ID_TAREA_WF`, pero no transfiere esos cinco campos ni inserta el log de reasignación de respuesta. Por tanto se requieren escritores focales dentro del scope compartido.

Pruebas requeridas: cinco valores corresponden a Gestión/área del destino, ID Workflow no se confunde con ID Gestión, propiedad operativa resuelta según 5.7 y 5.8 para permitir continuidad al destinatario conservando la historia en auditoría, tarea/ruta se conservan, fecha/estado/vencimiento de respuesta no cambian implícitamente, inserción de log compatible con sus lectores, fallo del log revierte todo, dos responsables sucesivos conservan historia, replay no duplica registros y rama sin respuesta conserva auditoría Workflow sin inventar log de respuesta. No fijar como aceptación que el campo de propietario permanezca intacto sin haber resuelto su semántica. Inspeccionar además consumidores de UPDATED_AT y contexto histórico para evitar información desactualizada o acceso con responsable previo.

## 8. Diagrama completo propuesto

Leyenda: los bloques nuevos no tienen todavía clases/métodos definitivos. Los códigos HTTP son propuesta de contrato, no comportamiento publicado. Los diagramas siguientes detallan el recorrido ordinario; la bifurcación administrativa sin política está en 5.8 y converge en el plan y ejecutor compartidos. Las verificaciones de política y de actor igual a propietario de estos diagramas no se trasladan al modo administrativo.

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
  destinatario en usuario_workflow: ESTADO_USUARIO=1 y UTIL_ASIGNA_TAREA=1
  relaciones y alcance autorizados; no exigir permisos del candidato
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
  revalidar candidato en usuario_workflow: ESTADO_USUARIO=1 y UTIL_ASIGNA_TAREA=1
  revalidar relaciones, vigencia y alcance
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
  |   5. intención durable de notificación requerida                  |
  |   6. resultado idempotente                                        |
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
│ Filtrar ESTADO_USUARIO=1 y UTIL_ASIGNA_TAREA=1.                        │
│ Fuente: usuario_workflow del DESTINATARIO, no su perfil de permisos.   │
│ Aplicar alcance permitido por la política.                            │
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
│                                  │  │ Guardar intención durable de correo.│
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

**Requisito confirmado por el usuario el 2026-11-09: enviar un correo de asignación al nuevo responsable.** Es obligatorio para la reasignación ordinaria y administrativa, incluso sin política o sin respuesta relacionada. Registrar la intención durable en la transacción de reasignación y efectuar el despacho después del commit. Un servicio deshabilitado, correo inválido o fallo de despacho deja una incidencia visible y notificación pendiente de recuperación; no convierte el correo en opcional ni acredita envío. La reasignación ya confirmada se conserva y recuperar el correo no debe repetirla. La fuente oficial del correo, configuración operativa y mecanismo de recuperación siguen pendientes de diseño y prueba.

**Aclaración del usuario del 2026-11-09: la confirmación del correo no es obligatoria para confirmar la reasignación.** Tras el commit de la asignación y su intención durable de notificación, la API confirma el negocio con correo pendiente; no espera publicación en cola, aceptación del proveedor, entrega, lectura ni confirmación del destinatario. El envío se procesa de forma asíncrona reutilizando los workers de correo existentes. Un fallo posterior pertenece al seguimiento/recuperación de la notificación y no bloquea al nuevo responsable ni exige repetir o aceptar la reasignación. Un fallo al guardar la intención dentro de la transacción sí impide su commit, conforme a 5.9.

Infraestructura real revalidada el 2026-11-09: `EmailDispatchWorkerHostedService` ejecuta el consumidor de correo; `ProcesadorMensajeCorreo` procesa el outbox e invoca al proveedor; `EmailOutboxRecoveryWorker` ejecuta la recuperación. Sus fuentes están en `MiApp.Services/Service/Email/Queue/`. `DocuArchi.Api/Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs` registra ambos workers cuando `EmailDispatch:Broker:UseAzureServiceBus` está habilitado; el modo local registra `NoOpConsumidorMensajes`. Antecedente: [SCRUM-245, despacho y workers de correo](../../../../Email/Despacho/Core/SCRUM-245-mensaje-cola/01-Resumen.md). La existencia de esos componentes no demuestra que estén activos en el entorno ni que consuman la nueva intención de reasignación: falta diseñar e implementar ese enlace durable sin ventana de pérdida y sin crear otro motor general de correo.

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

#### Diagrama del correo: confirmación de negocio y procesamiento asíncrono

```text
┌──────────────────────────────────────────────────────────────────────┐
│ COMMIT DE REASIGNACIÓN                                               │
│ Responsable, estado/asignación, colaboraciones, auditoría            │
│ e idempotencia de negocio ya confirmados.                            │
│ Intención durable de notificación confirmada en el mismo commit.     │
│ No mantener bloqueos/transacción mientras se solicita el correo.     │
└───────────────────────────────────┬──────────────────────────────────┘
                                    ├──► API: reasignación confirmada;
                                    │    notificación pendiente de envío.
                                    │    El usuario asignado puede continuar.
                                    │
                                    │ Procesamiento asíncrono independiente
                                    ▼
                    ┌──────────────────────────────────┐
                    │ ¿Servicio de correo configurado   │
                    │ y disponible para el despacho?    │
                    └─────────────────┬────────────────┘
                                      │
       NO ────────────────────────────┼──► Advertencia + intención pendiente
                                      │    de recuperación; no afirmar envío
                                      │ SÍ
                                      ▼
┌──────────────────────────────────────────────────────────────────────┐
│ PROCESAMIENTO ASÍNCRONO DE LA NOTIFICACIÓN [INTEGRACIÓN NUEVA]        │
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
│ RESULTADO DE NOTIFICACIÓN / SEGUIMIENTO                              │
│ WorkflowTaskNotificationResult: NotRequested / Accepted / Warning     │
│ Puede incluir IdEmailOutbox, MessageId, CorrelationId, estado y replay.│
│                                                                      │
│ HTTP de negocio ya confirmado tras el commit, sin esperar el correo.│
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

- DI de Workflow selecciona el dispatcher real cuando `EmailDispatch:EnableDispatchService` está activo. En otro caso registra `DisabledWorkflowTaskNotificationDispatcher`, que no hace I/O y devuelve `NotRequested`. Para reasignación, cuyo correo es obligatorio, ese resultado no satisface la notificación: conservar intención pendiente, advertencia visible y recuperación. Concretar y probar su tratamiento sin cambiar por ello la respuesta de terminación actual.
- En terminación, el flag funcional depende de `EmailNotificationEnabled` y de la preparación/conector. Reasignación requiere siempre correo de asignación en ambos modos, sin depender de ese flag ni inventar un conector para heredarlo.
- La fábrica actual usa `workflow-task-email:v1:{taskId}:state:{stateId}` como key y `workflow-task:{taskId}:state:{stateId}` como correlación. Si la reasignación mantiene StateId o comparte evento con una notificación existente, reutilizar esas claves puede colisionar o suprimir correos. Definir identidad estable del evento de reasignación y clave diferenciada, también en las referencias funcionales.
- El mensaje debe corresponder al destino y actor del evento confirmado. Una reasignación posterior no debe redirigir el reintento del correo de la anterior. Resolver snapshot o referencia durable suficiente, compatible con retención y privacidad.
- Respuesta opcional: obtener contexto del correo desde el trámite/Workflow cuando no exista. No condicionar el despacho a una fila de respuesta ni crearla para completar la plantilla. Probar esta rama explícitamente.
- El requisito de 5.9 exige guardar la intención durable de notificación en la transacción de reasignación y recuperarla después: la llamada post-commit por sí sola deja una ventana de pérdida. El outbox del servicio de correo protege solo después de su propio registro; no sustituye la intención atómica con el negocio. Implementar y probar recuperación/reconciliación; no declarar recuperación automática implementada por esta exploración.
- La respuesta de reasignación no debe aguardar al dispatcher, broker ni proveedor. El procesamiento posterior debe enlazar la intención durable con el motor de SCRUM-245 y conservar identidad del evento/destinatario e idempotencia. Reutilizar sus workers y definir el enlace; no asumir que `EmailOutboxRecoveryWorker` ya lee intenciones de otro dominio o que registrar una tarea en memoria garantiza recuperación.
- El outbox genérico de eventos Workflow está registrado con implementación deshabilitada en el DI inspeccionado; no basta señalar esa interfaz para afirmar que cierra la ventana anterior.
- `ApplyNotificationAfterCommitAsync` de terminación contempla repetición con aviso pendiente, pero la persistencia y recuperación del resultado de notificación de reasignación requieren diseño propio. Un reintento de correo no debe volver a ejecutar la transferencia de responsabilidad.
- El dispatcher actual pasa `workflowAlias` al servicio de correo. Verificar que catálogos/remitentes/outbox de correo estén disponibles en ese alias para esta integración; no asumir que alias Workflow y DA son intercambiables.
- La fábrica deja remitente/proveedor/tipo sin imponer para que el servicio los resuelva. No añadir credenciales ni configuración de proveedor al modal o al comando de reasignación.

#### Errores y pruebas específicas de notificación

El dispatcher actual contempla `EMAIL_NOTIFICATION_CONTEXT_UNAVAILABLE`, `EMAIL_NOTIFICATION_NO_RECIPIENT`, `EMAIL_PARTIAL_SUCCESS`, `EMAIL_DISPATCH_PERSISTED_WARNING` y `EMAIL_DISPATCH_REJECTED`, entre otros códigos devueltos por el servicio. La orquestación de terminación también contempla `EMAIL_NOTIFICATION_NOT_CONFIGURED` y `EMAIL_NOTIFICATION_ERROR`. Su reutilización no acredita que sean ya el contrato público de reasignación.

Probar al implementar: destinatario real y fuente de correo acordada; usuario sin correo/inactivo; contexto ambiguo; remitente de empresa ausente/ambiguo; HTML codificado y actor correcto; configuración deshabilitada; fallo antes de persistir correo; fallo de cola después de persistir; caída entre commit y despacho; reintento idempotente; dos reasignaciones sucesivas; ausencia de doble correo por terminación/reasignación; resultado de negocio exitoso con advertencia; trazabilidad requestId ↔ evento ↔ MessageId/CorrelationId. No registrar contenido documental ni correos personales en logs técnicos.

Verificar además las cuatro combinaciones ordinaria/administrativa con/sin respuesta: cada reasignación confirmada registra su intención de correo al destinatario del evento. Ausencia de política en el modo administrativo o `NotRequested` del dispatcher no deben suprimirla. Fallo al registrar la intención revierte toda la reasignación; fallo posterior al commit conserva negocio e intención recuperable. Son pruebas requeridas, no ejecutadas en esta exploración.

Probar un worker detenido, broker no disponible y proveedor lento: con asignación e intención ya confirmadas, la API devuelve éxito de negocio sin esperar esas dependencias y el nuevo responsable puede continuar. Al restablecer el procesamiento, recuperar la notificación sin repetir la reasignación. No exigir confirmación o lectura del destinatario. Son requisitos pendientes de implementación y prueba, no garantías del recorrido actual.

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

Hasta la consolidación del 2026-11-04 se inspeccionaron código y aserciones existentes sin ejecutar operaciones de base de datos. La revisión adicional del 2026-11-09 incluye consultas SELECT de metadatos y catálogo de permisos sobre los alias locales DA/WF; véase 14 y su evidencia. No se ejecutaron pruebas funcionales, build, E2E, reasignaciones ni cambios DDL/DML. La existencia de tests no demuestra que pasen en este checkout ni cubre el caso nuevo.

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

### 10.1. Regresión específica: separar permiso del actor y disponibilidad del destino

| Actor | Destinatario | Resultado esperado |
|---|---|---|
| Sin permiso de reasignación | Activo y disponible | Rechazar GET/POST con 403, aunque el actor tenga `wf.tarea.asignar`. |
| Con permiso de reasignación | Activo y disponible, sin permiso para asignar a terceros | No rechazar por el perfil del destino; aplicar el resto de reglas. |
| Con permiso de reasignación | Activo pero `usuario_workflow.UTIL_ASIGNA_TAREA=0` | Excluir del GET; si fue seleccionado antes, conflicto en POST sin mutación. |
| Con permiso de reasignación | Inactivo aunque tenga permiso genérico de asignar | Excluir/rechazar; el permiso de perfil no sustituye actividad de cuenta. |
| Con permiso de reasignación, sin permiso genérico de asignar | Activo y disponible | No añadir rechazo por el permiso genérico sin una regla funcional aprobada; mantener el permiso específico y demás controles. |

Cubrir discrepancia entre campos homónimos: modificar el permiso de perfil del actor no debe modificar la disponibilidad del candidato; modificar la disponibilidad del candidato no concede autorización al actor. Verificar búsqueda, confirmación y desactivación concurrente. Estas son pruebas requeridas para la implementación, no resultados ya ejecutados.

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
| Autorización administrativa concreta | El recorrido sin política ni restricción de áreas de política ya está aprobado en 5.8. Definir permiso y frontera explícitos, alcance por objeto/empresa y distinguir reasignar de asumir. |
| Transferencia de propiedad operativa | Transferir la asignación para que el destinatario continúe trabajando es obligatorio. Resolver la semántica de `id_usuario_gestion_propietario` y sus consumidores, conservando historia y autorización coherente. |
| Vigencia/revocación de permiso | Un claim emitido no garantiza autorización actual. |
| Candidato opaco y versión | Definir propósito, expiración, contexto y revalidación; Data Protection es mecanismo reutilizable, no contrato listo. |
| Idempotencia/auditoría específicas | Los contratos actuales están acoplados a terminación. |
| Balanceo | El resolvedor ordinario actual puede devolver BalancingDeferred; no declarar balanceo implementado. |
| Colaboraciones | Precisar propietarios/cardinalidad y protocolo transaccional. |
| Concurrencia con respuesta/aprobaciones | Necesita coordinación con esos escritores, no solo bloqueo Workflow. |
| Notificación y habilitación | Correo al nuevo responsable obligatorio, asíncrono y sin esperar confirmación para reasignar, según 8.6. Definir fuente oficial, enlace durable con workers de SCRUM-245, configuración, recuperación y seguimiento; no suponer entrega operativa. |

La recomendación es implementar un caso de uso focal de reasignación sobre el núcleo transaccional existente de Workflow, con búsqueda contextual propia y evidencia de regresión. No se ha autorizado ni realizado la implementación por guardar esta consolidación.

## 13. Restricción confirmada: cambios de base de datos mediante SQL supervisado

Instrucción expresa del usuario del 2026-11-09: las modificaciones de base de datos deben entregarse como archivos SQL para que el equipo las ejecute bajo su supervisión. Los futuros prompts backend/frontend y sus traspasos deben conservar esta obligación. No ejecutar automáticamente DDL, migraciones al iniciar la API, cargas de configuración/permisos, correcciones de datos ni reparaciones de fixtures sobre las bases existentes.

Antes de redactar SQL de modificación, contrastar esquema real, motor/versión, índices, restricciones, claves y consumidores. El entorno local consultado usa MySQL 5.1.37; no introducir sintaxis de versiones posteriores ni afirmar compatibilidad de otros proveedores sin verificarlos. Los esquemas, nombres de objetos nuevos y permisos de la nueva capacidad requieren diseño explícito, no se deducen de nombres conceptuales de esta exploración.

El paquete de implementación debe incluir archivos SQL separados para: preflight de solo lectura, cambios de esquema justificados, datos de configuración/permisos explícitamente acordados, verificación posterior y reversión/recuperación con precondiciones y límites documentados. Identificar alias/base objetivo, dependencias, orden de ejecución, impacto, respaldo y comportamiento ante objetos preexistentes incompatibles. La repetición no debe ocultar incompatibilidades ni borrar datos. No asignar políticas o privilegios a usuarios reales por defecto. Guardar scripts y evidencia en la carpeta propia del SCRUM cuando se asigne.

La ejecución supervisada de esos cambios de despliegue es distinta de las escrituras funcionales de una reasignación solicitada en la aplicación: estas últimas deben realizarse mediante el caso de uso autorizado y su transacción, sin ejecutar ni cambiar registros reales durante esta exploración.

## 14. Revisión de preparación para prompts backend/frontend — 2026-11-09

Dictamen: existe base suficiente para preparar el diseño y la distribución de trabajo, pero todavía no para declarar cerrados prompts de implementación sin decisiones pendientes. No convertir contratos propuestos en APIs existentes ni características del código en garantías operativas. La aprobación registrada en 5.8 corresponde al recorrido administrativo; no acredita aprobación automática del catálogo/versionado y modos de política ordinaria propuestos.

Evidencia local de esta revisión:

- [Reporte y hashes de 14 fuentes inspeccionadas](Evidencias/2026-11-09-readiness-review.json).
- [Consultas SELECT ejecutadas](Evidencias/2026-11-09-consultas-readonly.json).
- [Metadatos observados en DA/WF](Evidencias/2026-11-09-schema-readonly.json).

Alcance de base: conexiones resueltas desde archivos locales del checkout normal de DocuArchi.Api, sin publicar credenciales ni datos personales. No representa overrides del host en ejecución ni otros entornos. Se observaron MySQL 5.1.37 e InnoDB en tablas participantes inspeccionadas, incluyendo estado Workflow, respuesta, log y colaboraciones. Esto no demuestra privilegios cruzados, elegibilidad de todos los participantes ni rollback compartido. `ra_email_outbox` no apareció en los esquemas actuales consultados DA/WF; no se afirma ausencia en otros esquemas o despliegues. Tampoco se encontraron códigos con `reasign` en el catálogo `adm_permiso` consultado; esto no niega los claims Workflow construidos desde perfiles legacy.

| Área | Hecho contrastado | Cierre requerido antes de un prompt definitivo |
|---|---|---|
| Continuidad del responsable | `RegistroSolicitudRespuestaBuilder` prepara `ID_USER`/`id_usuario_gestion_propietario` desde el actor de alta y `ID_REMIT_DEST_INT` desde el destinatario. `PreparacionRespuestaService` prioriza el propietario para autorizar. | Definir transferencia/autorización operativa y revisar consumidores; probar que el destinatario puede continuar. No borrar la identidad histórica del actor de alta por equiparar columnas. |
| Nuevo estado | `IWorkflowStateRepository.CreateStateAsync` conserva TaskId; el cierre compartido calcula duración, completa selección ausente y cambia `ESTADO_ACTIVIDA_MODULO_RAD`. | Fijar mapeo de selección, prioridad, recuperación, flujo y marcador; justificar reutilización del cierre y probar regresión. |
| Atomicidad | El gate existente revisa un conjunto de tablas propio de terminación/contexto inicial; no cubre por sí solo respuesta, log, colaboraciones, nueva auditoría e intención de reasignación. | Diseñar el conjunto completo y su protocolo de bloqueo, incluida concurrencia con respuesta/aprobaciones; demostrar rollback por cada escritor. |
| Idempotencia y auditoría | La idempotencia existente serializa `CompleteWorkflowTaskResult`; la auditoría compartida escribe `operacion = Termina`. | Contratos específicos o adaptación compatible explícita; registrar reasignación y modos sin cambiar el significado histórico de terminación. |
| Política ordinaria | Hay propuestas de asignación por tipo/versionado y dos modos recomendados, pero no implementación acreditada. | Cerrar diseño efectivo y aprobación de reglas; definir esquema y administración sin inventar una configuración existente. |
| Administración | Recorrido sin política ni restricción de áreas aprobado; permiso y frontera concretos siguen sin definir. React tiene `/dashboard/workflow/asignacion`, cuya vista `WorkflowAsignacion` es un placeholder. | Identificar módulo/pantalla de entrada definitivos y autorización por objeto/empresa; no asumir que el placeholder ya cumple el requisito. |
| Contrato frontend/backend | `ReasignarRespuestaModal` usa sugerencias fijas y `onSubmit: () => void`; el padre solo cierra el modal. La bandeja ya publica `reasignar_tramite` con `id_tarea` y dispone de refetch. | Acordar rutas, DTOs, búsqueda/paginación, referencia de candidato, versión, idempotencia, errores y resultado con correo pendiente. Integrar éxito real y refresco de bandeja sin duplicar componentes existentes. |
| Correo | Workers de SCRUM-245 existentes; recuperación lee outbox de correo. `RegistrarDespachoAtomicoAsync` registra su propio despacho y no recibe `WorkflowTransitionScope`. | Resolver fuente oficial del correo y enlace durable desde la transacción de reasignación al worker. Verificar esquema y configuración efectivos mediante SQL supervisado y pruebas; respuesta de negocio sin esperar broker/proveedor. |
| Colaboraciones e índices | Existe `ra_cd_documentos_compartidos` con responsable, radicado y tipo; no se encontró escritor específico de transferencia en el código moderno inspeccionado. Los índices observados de respuesta no incluyen `ID_TAREA_WF`; los de colaboraciones no incluyen `RADICADO_RELACIONADO`. | Precisar filas/cardinalidad y exclusión concurrente; justificar índices con consulta y plan antes de preparar SQL. No copiar un UPDATE amplio por radicado ni crear índices sin análisis. |

La definición de nombres técnicos nuevos, DTOs y estrategia de persistencia corresponde al diseño backend; no requiere que el usuario invente detalles del código. Las decisiones funcionales abiertas deben quedar identificadas y acordadas, especialmente alcance de política y módulo administrativo. Redactar backend y frontend desde un contrato compartido, con pruebas de integración A→B que incluyan consulta/preparación y continuidad documental del destinatario, concurrencia con TerminarTarea, rollback, repetición y correo asíncrono. Aplicar ERR-01..08 a APIs nuevas y cambios afectados, LEG-01..08 al C# nuevo/modificado y la validación documental local aplicable. No declarar implementación, pruebas ejecutadas, despliegue ni cumplimiento runtime por esta revisión.

## 15. Tareas de exploración para retomar y cerrar los prompts

Registro solicitado por el usuario el 2026-11-09. Todas las tareas siguientes están pendientes. Son instrucciones de exploración y diseño para preparar prompts ejecutables; no autorizan implementación, despliegue, asignación de permisos ni cambios de datos. No marcar una tarea como completada por redactar una intención: incorporar su resultado verificable y enlazar evidencia. Al retomarla, empezar por EX-R01 y avanzar según las dependencias indicadas.

### 15.1. Reglas que debe conservar el siguiente análisis

- Trabajar sobre la aplicación, esquema y frontend existentes; contrastar cada punto de extensión con archivos y símbolos reales. Separar hechos observados, propuestas nuevas y decisiones aprobadas. Conservar antecedentes de esta exploración, sin reemplazar sus decisiones por las restricciones anteriores del Prompt 08.
- Mantener tarea y ruta; cerrar el estado actual y crear otro de la misma tarea. La respuesta puede no existir; cuando exista, transferir obligatoriamente los datos de responsabilidad y la autorización operativa necesaria para continuar el trabajo. No crear respuestas artificiales.
- Mantener el recorrido administrativo aprobado: sin política ni restricción de áreas de política y sin exigir que el administrador sea el propietario, con autorización explícita por tarea/ámbito y destinatario elegible de la misma ruta. No inferir acceso global por nombre de rol.
- Conservar una sola transacción para todas las escrituras requeridas, incluida intención durable de correo. Enviar al nuevo responsable de forma asíncrona, reutilizando los workers de correo, sin esperar broker, proveedor, entrega, lectura o aceptación del destinatario para confirmar la reasignación.
- Entregar archivos SQL para ejecución del equipo bajo su supervisión, según 13. Las consultas de exploración son de solo lectura; no ejecutar migraciones, seeds, reparaciones ni reasignaciones de registros reales.
- Revalidar hashes, commits, conexiones efectivas y documentación al retomar. La evidencia del 2026-11-09 no demuestra estado futuro ni operación desplegada. Conservar trabajo local ajeno y no mezclarlo en cambios propios.

### 15.2. Lista ejecutable de tareas pendientes

| Estado / ID | Trabajo que debe realizarse | Entregable y criterio de cierre | Dependencias |
|---|---|---|---|
| [ ] EX-R01 | Revalidar los checkouts normales de coordinador, API, Services, Repository, DTOs, Models, Abstractions y React: HEAD, modificaciones locales y fuentes de 14. Revisar antecedentes posteriores que afecten continuidad de respuesta, adjuntos o terminación. | Inventario fechado de fuentes/commits, diferencias frente a evidencia y exclusiones justificadas. No asumir que un prompt posterior ya está implementado. | Ninguna. |
| [ ] EX-R02 | Confirmar proveedor, versión y alias efectivos del entorno objetivo sin exponer secretos; consultar tablas, columnas, índices, motores y privilegios requeridos mediante lecturas autorizadas. Localizar esquema de correo y relación persistida tarea/tipo/plantilla. | Preflight reproducible, con resultados presentes/ausentes/incompatibles diferenciados y alcance de entorno explícito. No extrapolar los alias locales a producción ni exigir respuesta para resolver el tipo. | EX-R01. |
| [ ] EX-R03 | Cerrar las reglas de política ordinaria: evaluar las propuestas `AreasDestinoPermitidas` y `TodaLaRuta`, asignación por ID concreto de tipo de trámite, origen libre para la lista de destinos, activación y versionado. Contrastar ausencia de política y tareas históricas. | Decisión funcional explícita, con aprobación identificable, ejemplos permitido/bloqueado y esquema conceptual consistente. No convertir la aprobación administrativa en aprobación de estas propuestas. | EX-R01, EX-R02. |
| [ ] EX-R04 | Definir el permiso administrativo concreto, ámbito por empresa/objeto, separación respecto de la operación ordinaria y mecanismo de vigencia/revocación. Identificar el módulo/pantalla administrativa solicitado. | Matriz actor/objeto/modo y entrada frontend acordada. Revisar el placeholder WorkflowAsignacion sin atribuirle funcionalidad. No conceder privilegios ni crear menú automáticamente. | EX-R01; el comportamiento sin política de 5.8 ya está aprobado. |
| [ ] EX-R05 | Resolver la semántica de `ID_USER`, `id_usuario_gestion_propietario`, `ID_REMIT_DEST_INT`, área y nombres/cargo. Rastrear lectores/escritores de consulta, preparación, edición, adjuntos y terminación, además de contexto histórico. | Tabla por columna: significado, origen, valor tras reasignar, consumidor y tratamiento de auditoría. Definir autorización operativa del nuevo responsable y acceso del anterior por asignación, preservando permisos independientes e historia. No igualar columnas por semejanza de nombres. | EX-R01, EX-R02. |
| [ ] EX-R06 | Precisar el plan del nuevo estado y los efectos del cierre reutilizado: usuario/grupo/actividad, flujo, selección, prioridad, recuperación, duración y marcador de Radicación. Revisar todos los consumidores compartidos. | Mapeo campo a campo con fuente backend y justificación de conservación/recalculo; escenarios con/sin flujo y tarea no seleccionada. Identificar adaptación focal y regresión requerida de TerminarTarea. | EX-R01, EX-R02, EX-R05. |
| [ ] EX-R07 | Inventariar colaboraciones transferibles y logs: relación con tarea/radicado/respuesta, tipo, estado, propietario, cardinalidad y registros excluidos. Revisar consultas e índices con planes de ejecución cuando corresponda. | Predicados exactos de lectura/escritura y cardinalidades esperadas; distinguir ausencia válida de inconsistencia o fallo. Propuestas de índices justificadas, sin UPDATE masivo por radicado ni SQL de modificación ejecutado. | EX-R02, EX-R05. |
| [ ] EX-R08 | Diseñar el scope transaccional completo y su gate de elegibilidad: estados, respuesta/log si existen, colaboraciones, auditoría, idempotencia e intención de correo. Coordinar bloqueos con terminación, modificación/creación de respuesta y aprobaciones. | Matriz de participantes, conexión/transacción/orden de bloqueo y fallos que abortan. Identificar qué ampliar del gate actual. Un resultado fallido no debe permitir commit; no afirmar atomicidad por observar InnoDB. | EX-R02, EX-R05, EX-R06, EX-R07. |
| [ ] EX-R09 | Definir identidad de operación, resultado canónico, hash/key y replay específicos de reasignación ordinaria/administrativa; resolver auditoría sin usar semántica `Termina` ni alterar idempotencia existente. | Contrato de idempotencia/auditoría con eventos sucesivos, mismo key con payload diferente, resultado de commit indeterminado e interacción con TerminarTarea. Registrar actor, responsables, estados, motivo y política aplicada/ausente. | EX-R04, EX-R08. |
| [ ] EX-R10 | Resolver fuente oficial de correo Gestión/Workflow y contexto del mensaje. Diseñar el enlace durable entre el commit de reasignación y el motor/worker de SCRUM-245, con destinatario del evento, deduplicación, recuperación y seguimiento. | Diagrama y contrato de persistencia/procesamiento para ambos modos con/sin respuesta. No ventana de pérdida entre commit y registro del correo; API independiente de latencia/disponibilidad del broker/proveedor. Los resultados inciertos requieren conciliación y no reenvío ciego. | EX-R02, EX-R08, EX-R09. |
| [ ] EX-R11 | Cerrar el contrato compartido de búsqueda/confirmación y, si aplica, seguimiento: rutas de ambos modos, DTOs, paginación/orden, referencia protegida de candidato, expiración, versión, idempotencia, autorización, estados HTTP, errores y correo pendiente. | Contrato final con ejemplos coherentes y compatibilidad de APIs afectadas. Resolver el actor y contexto en servidor; no aceptar alias, grupo, actividad o un flag cliente como autorización. Aplicar ERR-01..08 y distinguir contratos nuevos de adaptaciones existentes. | EX-R03, EX-R04, EX-R05, EX-R06, EX-R09, EX-R10. |
| [ ] EX-R12 | Fijar la integración frontend sobre componentes existentes: reemplazar sugerencias fijas, selección de un candidato real, envío asíncrono, errores/conflictos, versión e idempotencia, doble clic, cierre/éxito y refresco de bandeja/contextos. Incorporar la entrada administrativa acordada. | Matriz de archivos y estados UI ligada al contrato. Mostrar éxito solo después de confirmar la reasignación, sin esperar correo; conservar borrador ante fallo recuperable y evitar ocultar una operación confirmada. No duplicar el modal ni inventar una pantalla administrativa existente. | EX-R04, EX-R11. |
| [ ] EX-R13 | Diseñar el paquete SQL a partir del esquema contrastado y de los objetos nuevos realmente necesarios: preflight, esquema, configuración/permisos acordados, verificación y recuperación/reversión condicionada. | Especificación de cada script, alias objetivo, orden, impacto, respaldo y compatibilidad MySQL 5.1 observada. La creación de SQL ejecutable corresponde al paquete de implementación del SCRUM; su ejecución queda al equipo bajo supervisión. No seeds de usuarios/políticas por defecto ni migración automática al arrancar. | EX-R02, EX-R03, EX-R04, EX-R07, EX-R08, EX-R09, EX-R10. |
| [ ] EX-R14 | Definir pruebas de aceptación y fixtures aislados, incluyendo continuidad A→B, campos históricos, misma tarea/ruta, ambos modos con/sin respuesta, permisos, flujo, concurrencia, replay, rollback por escritor, correo diferido y regresión Normal/Final/gestionada. Incluir HTTP serializado y Production según ERR. | Matriz requisito→prueba→estado persistido/HTTP/UI esperado, comandos reales por repo y precondiciones SQL. No ejecutar mutaciones E2E sobre registros reales ni marcar pruebas planificadas como aprobadas. | EX-R05, EX-R06, EX-R07, EX-R08, EX-R09, EX-R10, EX-R11, EX-R12, EX-R13. |
| [ ] EX-R15 | Identificar el SCRUM de implementación y preparar el cambio spec driven con proposal/design/specs/tasks, alcance multirrepo y documentación técnica propia; enlazar esta exploración y conservar su evidencia histórica. | Trazabilidad decisiones→requisitos→tareas y carpetas definitivas por SCRUM. No inventar ni crear un ticket Jira ni publicar mensajes a terceros sin instrucción. Los pendientes funcionales no pasan a aprobados por crear artefactos. | EX-R03, EX-R04, EX-R11, EX-R13, EX-R14. |
| [ ] EX-R16 | Redactar los prompts definitivos backend y frontend a partir de contratos y decisiones cerrados, separando ejecución backend, adaptación UI y aplicación supervisada de SQL. Revisar el paquete conjuntamente contra la aplicación existente. | Prompts con rutas reales, interfaces reutilizadas, modificaciones permitidas, dependencias, contratos, pruebas, SQL y límites explícitos. Incluir enlaces a AGENTS y normas ERR/LEG/DOC en traspasos a repos hermanos; prompt-review no certifica runtime. No dejar decisiones críticas bajo «según corresponda». | EX-R01..EX-R15 cerradas o exclusión explícita justificada y acordada. |

### 15.3. Condición de salida y punto de reanudación

La siguiente sesión debe comenzar revisando EX-R01 y la evidencia de 14; actualizar el estado de cada tarea con fecha, resultado y referencias. Las decisiones de negocio pendientes deben resolverse con el usuario; los detalles técnicos nuevos deben proponerse y justificarse desde código/esquema, sin pedir al usuario que invente nombres de tablas o clases. Conservar cualquier bloqueo o exclusión explícitamente, sin suplirlos con defaults permisivos.

El cierre de estas tareas significa que el paquete de prompts es concreto y revisable. No significa que la capacidad esté implementada ni probada. La fase de implementación posterior deberá producir sus propios scripts, código, documentación y resultados reales; los SQL de modificación se aplicarán por el equipo bajo su supervisión antes de las pruebas que los requieran.
