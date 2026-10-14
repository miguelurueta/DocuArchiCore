## Context

- Jira issue key: SCRUM-418
- Jira summary: TERMINAR-TAREA-COMPLETAR-GESTION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-418

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Corrección forense autoritativa — 2026-10-14

Esta decisión reemplaza cualquier afirmación posterior del prompt original que trate
`Remit_Dest_Interno_id_Remit_Dest_Int` como responsable interno moderno o que prohíba la
semántica física legacy.

- Producción conserva el contrato histórico: `Destinatario_Externo_id_Dest_Ext` contiene el
  responsable interno y `Remit_Dest_Interno_id_Remit_Dest_Int` contiene el remitente externo.
- El DTO HTTP no cambia: `request.Destinatario` sigue siendo interno y `request.Remitente` externo;
  el backend adapta esos valores al esquema físico existente.
- No se migrará el histórico y las dos columnas de plantilla no se usarán como discriminador.
- Para SCRUM-418, la fuente autoritativa es `ra_respuesta_radicado.ID_REMIT_DEST_INT` de la
  respuesta única ya validada por `ID_TAREA_WF + RADICADO`.
- La cadena termina en `remit_dest_interno.Relacion_Workflow -> usuario_workflow.idU_suario`,
  usuario activo, grupo y actividad compatibles con la ruta.
- `usuario_workflow.Relacion_Gestion` no determina el destino.

La decisión está respaldada por el escritor y reasignador legacy y por la inspección de 630 filas:
629 responsables existentes, 628 coincidencias de área y una anomalía técnica sin radicado. El caso
real `2600466700069` resuelve `ID_REMIT_DEST_INT=136`, `carolina.cruz`, Workflow `139`, grupo `63` y
actividad `116`, aun cuando las columnas ambiguas de `RAD_GESTION` contienen el identificador `258`
que colisiona con un usuario interno distinto.

### Corrección forense del cierre Workflow — 2026-10-14

La comparación posterior a la E2E detectó que las transiciones nuevas cerraban correctamente la
tarea, pero conservaban `ESTADO_ACTIVIDA_MODULO_RAD = 1` en el estado origen. En 49 transiciones
históricas equivalentes el estado cerrado tiene el valor `0`; los únicos dos casos con valor `1`
eran las pruebas nuevas de SCRUM-418. El cierre condicional debe normalizar ese marcador a `0`
dentro de la misma actualización transaccional que establece `FECHA_FIN` y las duraciones. La
sucesora continúa naciendo activa con marcador `0`. La prueba transaccional parte deliberadamente
de un origen con valor `1` y valida tanto commit a `0` como conservación del valor ante rollback.

### Corrección forense de paridad integral — 2026-10-14

La comparación campo a campo entre el E2E `2600466700071` y el radicado legacy funcional
`2600466700072` invalida la evidencia viva anterior y precisa la regla de respuesta:

- `Auto_terminar_flujo_documental` exige confirmación y aprobaciones solamente cuando el actor
  autenticado es propietario de la respuesta. El radicador que envía el trámite a su responsable
  no convierte la solicitud de respuesta en una respuesta elaborada.
- Radicación debe enlazar naturalmente la fila única de `ra_respuesta_radicado` con
  `ID_RUTA_WF` e `ID_TAREA_WF` después de crear la tarea. Los demás campos de respuesta conservan
  sus valores iniciales.
- La tarea inicial asignada directamente debe persistir `FECHA_SELECCION` y
  `Duracion_Inicio_Seleccion = 0`, como el escritor legacy.
- La persistencia Workflow usa hora local compatible con las tablas históricas. Guardar UTC en
  columnas legacy sin zona produjo un desfase de 300 minutos.
- Cuando `ID_FLUJO_TRABAJO = 0`, la sucesora mantiene también en cero actividad y usuario de flujo.
- Una E2E viva no puede ejecutar `UPDATE` sobre estado Workflow ni sobre la respuesta para fabricar
  precondiciones. Debe fallar si el radicado no llegó listo por las APIs de Radicación/Workflow.

Por ello `2600466700071` queda catalogado como evidencia contaminada y no puede habilitar publish.
La próxima evidencia debe usar un radicado nuevo e intacto y demostrar invariancia completa de
los campos de respuesta antes/después de la terminación.

### Compatibilidad sin migración de históricos abiertos — 2026-10-14

El radicado intacto `2600466700073` demostró que existen tareas productivas abiertas creadas antes
de la corrección de Radicación: pueden no tener `FECHA_SELECCION` y su respuesta única puede tener
`ID_RUTA_WF`/`ID_TAREA_WF` nulos, aunque la asignación y el responsable sean válidos. No se hará una
migración masiva. Para `ManagedDestination`, el backend acepta exclusivamente esos valores legacy
nulos/cero, rechaza contradicciones y, bajo el mismo bloqueo y transacción del cierre, completa los
enlaces técnicos y normaliza la selección desde `FECHA_INICIO`. La rama manual conserva su requisito
de selección. Los campos funcionales de respuesta nunca se completan ni modifican por esta adaptación.

La E2E real sobre `2600466700073` cerró el estado `2641`, creó el sucesor `2642` para Workflow `139`
(Carolina Cruz), actividad `116`, grupo `63` y ruta `9`; dejó Radicación en estado `2`, normalizó el
marcador del origen a `0`, enlazó la respuesta `729` con ruta `9`/tarea `1011` y probó replay sin
duplicados. Esta corrida reemplaza como evidencia vigente a `2600466700071`.

Una auditoría independiente posterior encontró la respuesta `729` nuevamente con ambos vínculos
técnicos nulos. Se corrigió exclusivamente esa fila mediante un `UPDATE` condicionado por las
identidades y estados comprometidos de Radicación, Workflow, auditoría e idempotencia. La reparación
afectó una fila, no tocó campos funcionales y fue seguida por 15/15 invariantes SQL y una nueva
reverificación del runner real. El artefacto de recuperación reemplaza, en lugar de acumular, su
escenario homónimo para mantener evidencia determinista.

La segunda E2E real autorizada sobre `2600466700075` reutilizó el mismo runner sin DML preparatorio:
4 pruebas aprobaron, 0 fallaron y 1 se omitió por no disponer de la credencial de Carolina. Cerró
`2643`, creó la sucesora única `2644` para Workflow `139`, grupo `63`, actividad `116` y ruta `9`,
dejó Radicación en `2`, enlazó la respuesta `730` con ruta `9`/tarea `1012` y confirmó replay sin
duplicados. La auditoría SQL independiente confirmó una sola fila en cada relación esperada y forma
final idéntica a `2600466700072` y `2600466700073`.

La precondición de `2600466700075` seguía teniendo la forma histórica (sin selección ni enlaces de
respuesta). Esto no implica código pendiente en la rama: el escritor corregido está contenido en el
commit Repository `c52e8b4`, ancestro de `2bbc6c1`; prueba que la instancia que creó el radicado aún
no tenía desplegada esa versión. Hasta desplegar la secuencia multi-repo, el adaptador transaccional
de ManagedDestination conserva compatibilidad sin migración masiva.

## Problem Statement

Prompt 14 — Completar Enviar a gestión sin conector ROL ESPERADO Actúa como arquitecto y desarrollador backend senior .NET 10 especializado en Workflow, Radicación, Dapper, concurrencia, criptografía aplicada, idempotencia y transacciones atómicas. Implementa la capacidad WorkflowManagedDestination con cambios focales, preservando estrictamente la terminación manual por conectores que ya está probada. Antes de modificar código: Inspecciona completamente el servicio de preparación y terminación actual. Confirma las rutas físicas y el estado de los repositorios satélite. Revisa las pruebas vigentes de transición manual, idempotencia, concurrencia, atomicidad, auditoría, eventos y notificaciones. Contrasta en sólo lectura las reglas funcionales del legado indicadas aquí. Comprueba que la corrección del contrato canónico de tokenVersion esté aplicada o intégrala sin crear un segundo tipo de token de concurrencia. No reescribas el motor completo ni conviertas la rama manual en una implementación nueva. DECISIONES FUNCIONALES CERRADAS Las siguientes decisiones son obligatorias y no deben reinterpretarse durante la implementación: Enviar a gestión es una terminación Workflow iniciada por una persona y confirmada explícitamente; no es una transición automática silenciosa. No requiere ni utiliza conector Ruta o Flujo. No se debe crear un conector ficticio, oculto, sintético o exclusivo para cada destinatario gestionado. El backend calcula usuario Workflow, grupo y actividad destino desde persistencia confiable. La respuesta es obligatoria. Debe existir una única respuesta relacionada con el radicado/tarea, estar completa y confirmada. No puede haber solicitudes de aprobación pendientes para esa respuesta. El frontend no envía usuario, grupo, actividad, ruta, plantilla, respuesta ni destino como datos autoritativos. Preview y confirmación usan el mismo resolvedor funcional. Al confirmar, el backend vuelve a consultar y validar todo. El token de preview es opaco, autenticado, temporal y no sustituye autorización, concurrencia ni revalidación. La rama manual con idConector conserva exactamente su comportamiento. La transición gestionada es Normal : cierra el estado activo, crea una sucesora dirigida al destino calculado y actualiza el estado de Radicación de 0 a 2 en la misma transacción atómica. La fuente autoritativa del responsable interno en el modelo moderno es Remit_Dest_Interno_id_Remit_Dest_Int ; no se debe interpretar Destinatario_Externo_id_Dest_Ext como usuario de Gestión porque el registro moderno guarda allí el remitente/tercero externo. La relación autoritativa con Workflow es remit_dest_interno.Relacion_Workflow -> usuario_workflow.idU_suario . No utilizar usuario_workflow.Relacion_Gestion para elegir el destinatario de esta operación. CONTEXTO ACTUAL El contrato HTTP ya permite dos formas mutuamente excluyentes: Manual
  -> tokenVersion + idConector

ManagedDestination
  -> tokenVersion + policyVersion + managedDestinationPreviewToken El controller acepta superficialmente la segunda forma, pero la preparación actual la rechaza porque sólo admite selección manual: if (!command.HasManualSelection || command.ConnectorId is not > 0)
    return Unavailable(); Además, el servicio central presupone actualmente que toda terminación dispone de un conector: vuelve a resolver conectores, selecciona uno, valida sus reglas y exige ManagedConnectorId > 0 . Ese acoplamiento debe separarse exclusivamente para la nueva rama gestionada. La infraestructura común que sí debe conservarse incluye: Autorización por claims y propietario efectivo. Tarea seleccionada y activa. Token/version de concurrencia. Unidad de trabajo transaccional. Bloqueo condicional de la tarea. Cierre de estado y creación de sucesora. Actualización condicional de Radicación. Auditoría. Idempotencia y replay. Rollback completo. RELACIÓN CON EL GATEWAY DE POLÍTICA Esta tarea complementa el Prompt 13: GET política de terminación
  -> gateway real
  -> resolvedor compartido de destino gestionado
  -> etiqueta segura + token de preview + tokenVersion
  -> usuario confirma
  -> POST canónico de terminación
  -> mismo resolvedor vuelve a consultar
  -> compara intención protegida contra estado actual
  -> transición atómica El gateway no duplica consultas ni reglas. Debe consumir el resolvedor creado en este corte. No debe devolver WorkflowManagedDestination hasta que esta ejecución funcione de extremo a extremo. EVIDENCIA MODERNA OBLIGATORIA Revisar como mínimo: D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Models/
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
  Program.cs Confirmar expresamente: CompleteWorkflowTaskCommand.HasManagedDestinationSelection ya diferencia la entrada gestionada. TrustedWorkflowTerminationPreparation contiene campos anticipados para gestión, pero todavía exige indirectamente un conector. CompleteWorkflowTaskService vuelve a resolver y validar conectores de forma global. El catálogo de ejecución no contiene todavía un resultado tipado específico para token de preview inválido o vencido. La política de Radicación no entrega actualmente un tokenVersion ejecutable para el modo gestionado, salvo que una corrección previa ya lo haya incorporado. Data Protection está configurado en el host; comprobar persistencia y compartición de llaves en el ambiente real antes de usar tokens protegidos entre instancias. EVIDENCIA LEGACY OBLIGATORIA — SÓLO LECTURA Consultar: D:/imagenesda/DocuachiNet/DocuArchiNet/workflow/ClassWorkflow.vb
  Auto_terminar_flujo_documental
  Terminar_Tarea_Workflow_Bacth

D:/imagenesda/DocuachiNet/DocuArchiNet/radicador/
  WebFormRadicacionEntrante.aspx.vb
  ClassRaSolicitudesAprobacion.vb
  Class_ra_rad_estados_modulo_radicacion.vb

D:/imagenesda/DocuachiNet/DocuArchiNet/Gestion/Classgestionrespuesta.vb

D:/imagenesda/DocuachiNet/DocuArchiNet/workflow/
  Class_usuario_workflow.vb
  Class_Listado_Actividades_workflow.vb La evidencia debe interpretarse así: El primer clic resuelve el destino y muestra una confirmación. La confirmación vuelve a validar respuesta y aprobaciones. Auto_terminar_flujo_documental obtiene el responsable desde la fila concreta de la plantilla mediante Destinatario_Externo_id_Dest_Ext . Después resuelve el usuario Workflow relacionado, exige usuario activo, obtiene su grupo y la actividad del grupo. La llamada observada a Terminar_Tarea_Workflow_Bacth usa id_conector = 0 . Al completar, el legado actualiza el registro de ra_rad_estados_modulo_radicacion a estado 2 . La lectura legacy de Destinatario_Externo_id_Dest_Ext es evidencia histórica, no el contrato que debe copiarse al modelo moderno. En la radicación entrante moderna: request.Remitente.id_Dest_Ext
  -> Destinatario_Externo_id_Dest_Ext
  -> remitente/tercero externo

request.Destinatario.id_Remit_Dest_Int
  -> Remit_Dest_Interno_id_Remit_Dest_Int
  -> responsable interno del trámite Por tanto, la implementación nueva debe preservar la intención funcional del legado —enviar al responsable interno configurado en el radicado—, pero debe resolverla con la semántica persistida actualmente y no copiando literalmente el nombre de columna utilizado por la función VB. No portar SQL concatenado, Session , WebForms, clases VB, scripts dinámicos ni manejo de conexión del legado. OBJETIVO Implementar Enviar a gestión de extremo a extremo para que: La consulta de política resuelva un destino gestionado válido. Devuelva al frontend una etiqueta segura, tokenVersion , policyVersion , un token opaco y el URI del comando canónico. El frontend sólo confirme y reenvíe esos tokens junto con Idempotency-Key . El POST autentique al actor, valide el token, vuelva a resolver toda la política y detecte cualquier cambio. La ejecución cree la sucesora directamente con usuario, grupo y actividad calculados por el servidor, sin consultar ni inventar un conector. El cierre Workflow y el cambio Radicación 0 -> 2 sean atómicos. La ejecución manual por conector no cambie. MODELO DE RESOLUCIÓN COMPARTIDO Crear un contrato interno explícito, con nombres ajustados a las convenciones reales, por ejemplo: IWorkflowManagedDestinationResolver
ManagedDestinationResolutionRequest
ManagedDestinationResolution El resultado exitoso debe contener datos internos confiables suficientes para construir el preview y el plan de ejecución, sin convertirlos en campos HTTP autoritativos: IdEstadoRadicado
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
Fingerprint determinista de la resolución No es obligatorio usar exactamente una clase plana. Sí es obligatorio que preview y ejecución consuman la misma lógica y puedan comparar la misma intención. ALGORITMO AUTORITATIVO El resolvedor debe ejecutar, en este orden lógico, validaciones equivalentes y fallar cerrado ante cero o múltiples filas donde se espera una: validar contexto y alias confiables
  -> validar exactamente un estado de Radicación con estado = 0
  -> validar id_tarea_workflow positivo y correspondencia exacta con el request
  -> cargar exactamente un estado Workflow seleccionado y activo
  -> validar propietario Workflow efectivo contra el actor autenticado
  -> resolver radicado y fila concreta de plantilla mediante metadatos allowlist
  -> exigir exactamente una respuesta relacionada
  -> validar pertenencia y correspondencia respuesta-radicado-tarea
  -> validar respuesta completa y confirmada
  -> comprobar cero aprobaciones pendientes
  -> leer Remit_Dest_Interno_id_Remit_Dest_Int de la fila concreta de plantilla
  -> cargar exactamente un remit_dest_interno por id_Remit_Dest_Int
  -> exigir Relacion_Workflow positiva
  -> cargar exactamente un usuario_workflow por idU_suario = Relacion_Workflow
  -> exigir usuario Workflow destino activo
  -> exigir grupo Workflow destino válido
  -> resolver exactamente una actividad destino válida para la ruta efectiva
  -> construir etiqueta segura y fingerprint Ningún identificador dinámico de tabla o columna puede provenir del navegador. Para la tabla de plantilla usar exclusivamente el nombre registrado por Radicación, validado con allowlist estricta y dialecto/repositorio especializado. RESPUESTA OBLIGATORIA La modalidad gestionada no puede continuar sin respuesta. Implementar una evaluación tipada que distinga, como mínimo: Respuesta ausente. Respuesta duplicada o ambigua. Respuesta perteneciente a otro radicado/tarea. Respuesta no confirmada. Respuesta incompleta según el tipo efectivo. Aprobaciones pendientes. Configuración de respuesta inválida. La evaluación debe considerar las reglas persistidas vigentes y los campos efectivos del registro, incluyendo cuando corresponda: FECHA_RESPUETA presente. Radicado de respuesta requerido y presente. Documento/plantilla de respuesta requerido y presente. Requisitos del tipo de envío físico o electrónico. Estado de confirmación aplicable. No conservar el bypass legacy que permitía continuar cuando no existía respuesta para el usuario. La decisión vigente exige respuesta. Para aprobaciones, exigir que no exista ninguna solicitud relacionada con la respuesta cuya decisión/fecha de aprobación siga pendiente. La consulta debe estar parametrizada y limitada por el identificador confiable de respuesta, no sólo por usuario. RESOLUCIÓN DEL DESTINO La fuente funcional de Enviar a gestión es: registro de Radicación
  -> nombre/id de plantilla autorizada
  -> fila concreta del radicado en la plantilla
  -> Remit_Dest_Interno_id_Remit_Dest_Int
  -> remit_dest_interno.id_Remit_Dest_Int
  -> remit_dest_interno.Relacion_Workflow
  -> usuario_workflow.idU_suario
  -> usuario Workflow activo
  -> grupo Workflow
  -> actividad destino compatible con la ruta efectiva WorkflowVirtualDestinationRepository.ResponsibleUser ya contiene esta cadena base y puede servir como evidencia o infraestructura reutilizable. No debe consumirse ciegamente: el resolvedor gestionado debe añadir las garantías que exige esta política, incluidas unicidad en cada salto, usuario Workflow activo, respuesta obligatoria, aprobaciones, compatibilidad con la ruta efectiva y revalidación durante la ejecución. Consulta conceptual de la relación de destino: SELECT uw.idU_suario,
       uw.Nombre_Usuario,
       uw.ESTADO_USUARIO,
       uw.Grupos_Workflow_Id_Grupo
FROM remit_dest_interno rdi
INNER JOIN usuario_workflow uw
        ON uw.idU_suario = rdi.Relacion_Workflow
WHERE rdi.id_Remit_Dest_Int = @IdResponsableInterno; La consulta real debe implementarse mediante los repositorios y el motor de acceso a datos existentes, con parámetros, aliases confiables y límite defensivo de dos filas; este SQL es únicamente una descripción del vínculo. Cero filas, más de una fila, Relacion_Workflow nula/no positiva, usuario inactivo o grupo ausente hacen que el destino gestionado no esté disponible. No utilizar como destino: Destinatario_Externo_id_Dest_Ext , porque representa al remitente/tercero externo en el registro moderno. usuario_workflow.Relacion_Gestion , porque esa relación se usa actualmente para resolver identidad Gestión–Workflow del actor autenticado, no como fuente autoritativa del responsable interno seleccionado en el radicado. La etiqueta enviada al frontend puede contener el nombre visible del usuario y la actividad/área, siguiendo las reglas de privacidad existentes. No incluir IDs internos, alias, nombres de tabla o información de conexión. TOKEN DE PREVIEW GESTIONADO Definir un servicio dedicado, por ejemplo: IManagedDestinationPreviewTokenService
Issue(...)
Validate(...) Usar el mecanismo criptográfico aprobado del host, preferiblemente Core Data Protection con protector de tiempo limitado y un purpose exclusivo y versionado. No implementar criptografía casera. El token protegido debe quedar ligado, como mínimo, a: schema/version del token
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
fecha de emisión y expiración Reglas obligatorias: Duración corta y configurable; no hardcodear una duración sin configuración y prueba. Validar propósito, versión, expiración e integridad. No registrar el token ni su contenido. No usar la información descifrada como autorización suficiente. Después de validar criptográficamente, volver a ejecutar el resolvedor y comparar los campos/fingerprint relevantes. Cualquier cambio de tarea, respuesta, aprobación, destino, grupo, actividad, actor, política o estado de Radicación invalida el preview. Llaves de Data Protection persistentes y compartidas entre instancias que puedan atender preview y confirmación. Si el despliegue no garantiza un key ring compartido, detener la activación y reportar el gate operativo; no degradar a token sin firma. Agregar un resultado tipado y un error público estable: WORKFLOW_COMPLETION_PREVIEW_TOKEN_INVALID Debe cubrir token alterado, vencido, con propósito/versión incorrectos o incompatible con el contexto actual. No exponer la causa criptográfica detallada. CONTRATO HTTP La política gestionada debe proporcionar lo necesario para ejecutar el POST sin una consulta de conectores: {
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
} Usar el tipo final aprobado para tokenVersion por la corrección contractual previa. No mantener un string en preview y un long en ejecución. El POST conserva una única ruta canónica: POST /api/workflow/tareas/{idTarea}/terminaciones
Idempotency-Key: <uuid> Body gestionado: {
  "tokenVersion": "<tipo canónico aprobado>",
  "policyVersion": "...",
  "managedDestinationPreviewToken": "opaque"
} No agregar idConector , idUsuarioDestino , idGrupoDestino , idActividadDestino , idRespuesta , alias ni ruta al body gestionado. DESACOPLAR LA EJECUCIÓN DEL CONECTOR Modelar explícitamente dos clases de preparación, mediante un discriminador tipado o subtipos inmutables equivalentes: ManualConnector
  -> conserva ConnectorContext, ConnectorId, conector, reglas y comportamiento actual

ManagedDestination
  -> no contiene ConnectorId
  -> contiene plan de sucesora calculado por servidor
  -> contiene transición Radicación 0 -> 2
  -> contiene evidencia/fingerprint de preview validado Requisitos: Eliminar la exigencia ManagedConnectorId > 0 solamente para la rama gestionada. No relajar ConnectorId > 0 para la rama manual. CompleteWorkflowTaskService sólo debe resolver conector y ejecutar ITransitionRuleValidator cuando la preparación sea ManualConnector . La rama gestionada utiliza las validaciones específicas de respuesta, aprobaciones y destino; no pasa por reglas de un conector inexistente. No crear un objeto ResolvedTransitionConnector sintético para satisfacer firmas. No duplicar el código transaccional completo. Extraer únicamente una abstracción común de plan/ejecución si es necesario para que ambas ramas compartan bloqueo, cierre, sucesora, Radicación, auditoría, idempotencia y rollback. Las pruebas de la rama manual deben ejecutarse sin cambios de resultado. EVENTOS Y NOTIFICACIONES En este corte, la rama gestionada no debe inferir flags, reglas, eventos o correo desde un conector inexistente. No ejecutar eventos configurados exclusivamente por conector. No crear outbox de conector ficticio. No activar correo por un flag inexistente. Registrar la notificación como NotRequested salvo que exista una política explícita y aprobada para destino gestionado. Mantener sin cambios eventos y notificaciones de la rama manual. Si el modelo de auditoría o evento exige obligatoriamente ConnectorId , ampliarlo de forma tipada para admitir ManagedDestination con ConnectorId = null y un origen de operación explícito. No usar 0 como conector mágico. TRANSACCIÓN ATÓMICA Antes de abrir la transacción deben estar resueltos: Autorización. Tarea activa y versión esperada. Respuesta completa. Ausencia de aprobaciones. Destino gestionado. Token de preview válido y coincidente. Topología atómica WF/Radicación. Dentro de una única unidad de trabajo: reservar/verificar idempotencia
  -> bloquear estado activo por idTarea + tokenVersion
  -> revalidar propietario y contexto bloqueado
  -> cerrar exactamente una fila activa
  -> crear exactamente una sucesora con usuario/grupo/actividad gestionados
  -> actualizar Radicación condicionalmente estado 0 -> 2
  -> insertar auditoría tipada ManagedDestination
  -> completar idempotencia
  -> COMMIT Cero o más de una fila afectada donde se espera una implica rollback y conflicto. No permitir que Workflow confirme si Radicación no pudo cambiar de 0 a 2 , ni viceversa. El replay con la misma Idempotency-Key y el mismo payload debe devolver el resultado confirmado sin crear otra sucesora. Preservar el replay aunque la tarea ya esté cerrada; no dejar que la expiración posterior del token oculte un resultado ya comprometido. AUTORIZACIÓN Y CONCURRENCIA Obtener el actor Workflow desde claims confiables. Comprobar coherencia con la relación Gestión–Workflow usada durante el preview. La tarea debe estar seleccionada, activa y pertenecer al actor efectivo. El idEstadoRadicado vinculado debe seguir siendo el mismo y continuar en estado 0 . El estado/version de tarea debe coincidir con tokenVersion . La tarea bloqueada debe mantener ruta, actividad origen y contexto de flujo. El destino debe seguir siendo idéntico después de recalcular. Ante cambio concurrente, devolver 409 sin escrituras parciales. ERRORES MÍNIMOS Conservar los errores existentes y agregar/mantener resultados tipados para: Código Condición WORKFLOW_COMPLETION_PREVIEW_TOKEN_INVALID Token alterado, vencido o incompatible. WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE Destino ausente, ambiguo, inactivo o inconsistente. WORKFLOW_RESPONSE_REQUIRED No existe exactamente una respuesta aplicable. WORKFLOW_RESPONSE_INCOMPLETE La respuesta no está confirmada o incumple requisitos. WORKFLOW_RESPONSE_APPROVAL_PENDING Existe una aprobación pendiente. WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE La tarea no está disponible. WORKFLOW_TASK_ACCESS_DENIED El actor no es propietario efectivo. WORKFLOW_TASK_CONCURRENCY_CONFLICT Cambió tarea, radicado o plan durante la confirmación. WORKFLOW_ATOMICITY_UNAVAILABLE No es posible confirmar WF y Radicación juntos. Usar los nombres exactos existentes si ya hay equivalentes aprobados. No devolver SQL, excepciones, rutas físicas, configuración, contenido del token ni detalles que permitan enumerar tareas o destinos. RESTRICCIONES CRÍTICAS No modificar frontend. No exigir ni crear un conector para Enviar a gestión . No usar ManagedConnectorId = 0 como valor mágico. No debilitar la validación de conectores manuales. No cambiar filtros, reglas o resultados de la rama manual. No reutilizar el resolvedor virtual con una semántica de destinatario diferente. No aceptar destino ni alias desde HTTP. No confiar sólo en el token: siempre recalcular. No omitir la respuesta obligatoria. No permitir aprobaciones pendientes. No ejecutar scripts dinámicos legacy. No usar WebForms, Session , HttpContext.Current , DataSet , SQL concatenado ni clases del repositorio antiguo. No separar la actualización Workflow y Radicación en commits independientes. No registrar tokens o datos personales innecesarios. Propagar CancellationToken hasta los repositorios y la unidad de trabajo. PRUEBAS OBLIGATORIAS Resolución gestionada Tarea activa, autorizada y relacionada con un único estado de Radicación. Rechazo por tarea ausente, cerrada, no seleccionada, ambigua o de otro propietario. Rechazo por relación tarea–Radicación ausente, duplicada o contradictoria. Rechazo cuando no existe respuesta. Rechazo cuando existen varias respuestas aplicables. Rechazo por respuesta sin confirmar o incompleta. Rechazo por aprobación pendiente. Rechazo por plantilla ausente o nombre dinámico no permitido. Lectura exacta de Remit_Dest_Interno_id_Remit_Dest_Int desde la fila del radicado. Verificación de que Destinatario_Externo_id_Dest_Ext no se usa para determinar el usuario Workflow destino. Rechazo por responsable interno inexistente o duplicado. Rechazo por remit_dest_interno.Relacion_Workflow ausente, cero o inválida. Rechazo por usuario Workflow destino inexistente, duplicado o inactivo. Verificación de la relación exacta remit_dest_interno.Relacion_Workflow -> usuario_workflow.idU_suario . Rechazo por grupo o actividad destino ausente/ambigua/incompatible con la ruta. Éxito con etiqueta segura y sin IDs de destino en el DTO público. Token Emisión con propósito y versión correctos. Validación exitosa dentro de vigencia. Token alterado, truncado, de otro propósito o versión: rechazado. Token vencido: rechazado. Token de otra tarea, usuario, radicado o ambiente: rechazado. Cambio de respuesta, aprobación, destino, grupo, actividad, tarea o política después del preview: rechazado al recalcular. El token nunca aparece en logs ni errores. Preparación y ejecución Comando gestionado no consulta ITransitionConnectorResolver . Comando gestionado no ejecuta ITransitionRuleValidator de conectores. Comando gestionado crea una sucesora con usuario, grupo y actividad calculados. Comando gestionado actualiza Radicación exactamente de 0 a 2 . Fallo al cerrar tarea produce rollback total. Fallo al crear sucesora produce rollback total. Fallo al actualizar Radicación produce rollback de Workflow y auditoría. Cambio concurrente devuelve conflicto sin segunda sucesora. Reintento con misma idempotency key devuelve replay canónico. Misma key con payload diferente devuelve conflicto. No se genera correo, evento ni outbox dependiente de conector. Auditoría identifica la operación gestionada sin conector ficticio. Regresión manual Ejecutar toda la suite existente de terminación manual y demostrar: Sigue exigiendo idConector > 0 . Sigue revalidando el conector contra tarea, ruta/flujo y permisos. Sigue aplicando reglas del conector. Conserva finalización, eventos y notificaciones actuales. Conserva idempotencia, concurrencia y atomicidad. Ninguna respuesta HTTP existente cambia para solicitudes manuales válidas. Contrato y DI JSON gestionado rechaza campos no permitidos. Selección manual y gestionada siguen siendo mutuamente excluyentes. La política devuelve tokenVersion con el tipo canónico. El POST acepta el token producido por la política. Todos los resolvedores, protectores y repositorios se resuelven desde DI. Preview no realiza escrituras. VERIFICACIÓN TÉCNICA Ejecutar como mínimo, ajustando los filtros a los nombres reales: dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~ManagedDestination"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RadicationCompletionPolicy"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~CompleteWorkflowTask"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~WorkflowTerminationPreparation" Compilar todos los proyectos modificados en orden de dependencia. Si el multi-repo impide un único comando, reportar cada build y prueba por separado. Reportar: Comandos exactos. Proyectos compilados. Pruebas aprobadas, fallidas y omitidas. Evidencia de regresión manual. Limitaciones reproducibles. Estado del key ring de Data Protection en el ambiente objetivo. DOCUMENTACIÓN Actualizar la documentación técnica existente de Workflow/Terminar y Radicación/TerminarTarea. Registrar explícitamente: Que Enviar a gestión no utiliza conector. La cadena autoritativa de resolución del destino. La obligatoriedad de respuesta y ausencia de aprobaciones pendientes. El contrato de token, expiración y revalidación. La actualización atómica de Radicación 0 -> 2 . La separación entre preparación manual y gestionada. La ausencia de eventos/notificación derivados de conector en este corte. Estrategia de concurrencia, idempotencia y replay. Riesgos operativos del key ring compartido. No crear documentación paralela cuando ya exista una sección canónica. CRITERIOS DE ACEPTACIÓN La política puede devolver un preview gestionado realmente ejecutable. El preview contiene etiqueta segura, token temporal, policyVersion , tokenVersion y URI canónica. No se solicita ni persiste un conector para esta modalidad. El backend exige una única respuesta válida, completa y confirmada. No existen aprobaciones pendientes al previsualizar ni al confirmar. Usuario, grupo y actividad destino se calculan exclusivamente en servidor. El POST vuelve a resolver toda la política y compara el preview. Token alterado, vencido o desactualizado se rechaza sin escrituras. La sucesora se crea con el destino gestionado correcto. Workflow y Radicación 0 -> 2 confirman o revierten juntos. Idempotencia y concurrencia conservan sus garantías. La rama manual mantiene todos sus resultados y pruebas existentes. No se crean conectores ni objetos sintéticos para satisfacer el motor. No se generan eventos o notificaciones de conector para la rama gestionada. Build, pruebas focales y regresión finalizan correctamente. FUERA DE ALCANCE Implementar o modificar CloseRadication . Modificar TomarRadicadoPendiente . Cambiar la matriz de módulos 2 y 3. Cambiar las reglas de conectores Ruta/Flujo. Corregir límites de conectores o filtros de preview manual en este mismo cambio. Crear conectores administrados en base de datos. Implementar notificación específica para destino gestionado sin una política aprobada. Modificar frontend. Ejecutar pruebas contra producción. ENTREGABLE FINAL Entregar: Lista de archivos modificados por repositorio. Contratos del resolvedor y token gestionado. Evidencia de resolución de respuesta, aprobaciones y destino. Evidencia de que la ejecución gestionada no consulta conectores. Evidencia de transición atómica y actualización Radicación 0 -> 2 . Pruebas de token alterado, vencido y desactualizado. Pruebas de rollback, concurrencia e idempotencia. Resultado completo de regresión manual. Documentación actualizada y riesgos residuales.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-418-terminar-tarea-completar-gestion.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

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

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | Contrato público gestionado compila y pruebas JSON confirman tokenVersion canónico sin IDs internos |
| 2 | MiApp.Models | implementation | repo_build | MiApp.DTOs | Contratos internos de resolución, token y preparación compilan contra DTOs compatibles |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.DTOs, MiApp.Models | Consultas DapperCrudEngine/QueryOptions y pruebas de cardinalidad, respuesta, aprobaciones y destino pasan |
| 4 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository | Resolvedor, token, gateway y ejecución gestionada pasan pruebas focales y regresión manual |
| 5 | DocuArchi.Api | implementation | architecture_guard | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services | DI, hosting Data Protection, controller y contrato OpenAPI pasan sin registros directos nuevos en Program.cs |
| 6 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | OpenSpec estricto, revisión arquitectónica, build, pruebas focales, E2E y reconstrucción completa aprobados |
