# Preparación server-side: mapa de fuentes y límites

## Actualización SCRUM-421 — selección manual compartida

La preparación manual relee identidad Gestión–Workflow y tarea seleccionada; compara el usuario del comando y `tokenVersion` numérico con el propietario y `StateId` vigentes. Invoca `ITransitionConnectorResolver.ResolveSelectionAsync`, igual que el preview, y exige que el ID elegido permanezca en el conjunto autorizado. El resolvedor valida el estado frente a `DAT_ADIC_TAR{NombreRuta}` y la pertenencia de la actividad al flujo. No se modifican tablas ni se introduce otro token manual.

Un ID eliminado no se sustituye por otro: devuelve 409 `WORKFLOW_CONNECTOR_NOT_AVAILABLE`. Un estado cambiado devuelve 409 `WORKFLOW_TASK_CONCURRENCY_CONFLICT`; configuración incoherente, 409 `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE`; acceso ajeno, 403; tarea ausente/inactiva, 404. Cambiar nombre o grupo manteniendo autorización permite continuar; los requisitos se evalúan nuevamente. El cambio administrativo de destino/grupo exige eliminar primero el conector y crear otro ID, según el procedimiento acordado. SQL directo que omita ese procedimiento queda fuera de esa garantía.

Las secciones siguientes conservan el diagnóstico histórico de SCRUM-377. En el estado actual ya existen recorridos Normal/Final, virtual y gestionado. SCRUM-421 conserva el motor, transacción, idempotencia/replay, auditoría, eventos/outbox y notificaciones de los Prompts 12/15; modifica la selección manual compartida con el preview del Prompt 13. La modalidad gestionada conserva su token y recorrido específicos.

## Resultado de la inspección quirúrgica

Se revisó en sólo lectura el legado autorizado
`D:\imagenesda\DocuachiNet\DocuArchiNet`. Sus clases son evidencia de datos y reglas,
no una dependencia reutilizable: usan `HttpContext`, sesión, SQL concatenado y el
ejecutor `ClassWorkflow.Terminar_Tarea_Workflow`, incompatible con la UoW atómica nueva.

`WorkflowTerminationPreparationResolver` habilita únicamente la variante Normal ordinaria
manual cuando todos los hechos persistidos están completos. Las políticas virtuales y el
plan DA permanecen fail-closed hasta que sus lectores específicos estén completos.

| Hecho que debe preparar el servidor | Fuente observada | Consulta/regla verificable | Estado para el nuevo resolver |
|---|---|---|---|
| Pertenencia y tarea activa | `estados_tarea_workflow` | Misma tarea y usuario, `FECHA_SELECCION IS NOT NULL`, `FECHA_FIN IS NULL`, `ESTADO_TAREA=0`; entrega estado, ruta, actividad y datos de flujo. | Recuperable con lectura parametrizada. El CAS también vuelve a comprobarlo dentro de UoW. |
| Ruta efectiva y datos dinámicos | `rutas_workflow`, `configuracion_listado_ruta`, `dat_adic_tar<NombreRuta>` | Nombre de ruta/campos sólo después de allowlist; la tabla dinámica se busca por `INICIO_TAREAS_WORKFLOW_ID_TAREA`. | Recuperable, pero se requiere dialecto que quotee identificadores y allowlist estable. |
| Conector Ruta | `grupos_workflow`, `actividades_disponibles_envio`, `listado_actividades_workflow` | Filtra grupo, actividad origen, ruta efectiva y conector; determina actividad/grupo destino. | Actividad recuperable. Grupo no equivale a usuario sucesor. |
| Conector Flujo | `wf_registro_conectores_actividades_envio_flujo_trabajo`, `wf_registro_actividaes_flujos_trabajo` | Filtra flujo, actividad de flujo fuente, usuario fuente permitido y conector. | Recuperable; puede entregar actividad de flujo y usuario destino. |
| Destino de sucesora | Actividades, `grupos_workflow`, `usuario_workflow` y relaciones de Radicación observadas en `ClassWorkflow.Terminar_Tarea_Workflow` | Para actividades ordinarias el legado permite grupo o usuario; para `USUARIORESPONSABLE` y `USUARIORESPONSABLERADICADOR` resuelve un usuario concreto desde plantilla, radicado y relaciones vigentes. | **Regla aprobada**: el plan tipado admite destino individual o grupal. El contrato actual debe dejar de exigir siempre `WorkflowUserId > 0`. |
| Requisitos satisfechos | Autorizaciones, firmas, copias, expediente, balance y fuentes de Radicación invocados por el legado | El legado evalúa muchas tablas/servicios dentro del ejecutor de escritura. | **No reutilizable**: cada requisito debe tener un puerto de lectura moderno o la transición debe responder configuración incompleta. |
| Plan DA | `ra_rad_estados_modulo_radicacion` y política de proceso | La tabla relaciona `id_tarea_workflow` y `estado`; el plan aporta estado esperado/destino desde política confiable. | **Regla aprobada**: cuando DA aplica debe existir exactamente una fila coherente; cero o más de una rechazan sin cerrar Workflow. |

## Consecuencias de diseño

1. Crear `IWorkflowTerminationPreparationReader` en Repository y un adaptador de Services;
   devuelve hechos tipados, nunca `AppResponses` ni DTO HTTP.
2. Implementar primero la lectura de tarea seleccionada y el conector; ambas toman el
   alias confiable, tarea y usuario resueltos por servidor.
3. Separar una política explícita de asignación de sucesora: usuario fijo de Flujo,
   asignación a grupo o resolución de actividad virtual. La asignación grupal es un
   resultado válido y no se convierte arbitrariamente en asignación individual.
4. Declarar por configuración/política si hay plan DA; exigir `idEstado`, estado esperado
   y estado destino antes de que la UoW permita `UPDATE`.
5. Mantener 503 mientras alguna fuente obligatoria no esté disponible. No invocar
   `TERMINARACTIVIDAD`, `PRETERMINARACTIVIDAD`, scripts, correos ni el ejecutor VB.

## Política Normal por defecto

La relación física confirmada es:

`wf.listado_actividades_workflow.Actividades_Generales_Workflow_Id_Actividad_General`
→ `wf.actividades_generales_workflow.Id_Actividad_General`.

La tabla general expone `Tipo_Actividad`, `Nombre_tipo_actividad` y
`Agrupacion_actividad`. El legado compara `Nombre_tipo_actividad` con
`USUARIORESPONSABLE` y `USUARIORESPONSABLERADICADOR`; únicamente estos valores activan
políticas virtuales de destino dentro de Normal. No se usarán IDs numéricos como códigos
funcionales.

`TerminarTarea` aplica Normal por defecto para cualquier otra actividad. Automática,
Final y Reasignación son políticas futuras con contratos de activación propios: no se
deducen ni se bloquean a partir del tipo/nombre de actividad o de `actividad_final`. Por
ello no se crea una tabla adicional de mapeo actividad→política.

| Valor probado | Clasificación SCRUM-377 | Acción |
|---|---|---|
| `USUARIORESPONSABLE` | Normal con política virtual | Resolver destino completo o rechazar |
| `USUARIORESPONSABLERADICADOR` | Normal con política virtual | Resolver destino completo o rechazar |
| Cualquier otro nombre | Normal ordinaria | Continuar |
| `actividad_final` con cualquier valor | No clasifica esta operación | Continuar según las demás reglas de Normal |

## Política temporal de requisitos documentales

Aplica a `Estado_soicita_autorizacion`,
`Estado_soicita_autorizacion_firma_digital`, `Estado_copia_estructura`,
`Estado_asigna_expediente`, `estado_firma_digital` y
`Estado_copia_estructura_total` cuando la fuente Flujo la exponga:

- valor cero: la validación no se exige;
- valor activo con lector moderno: consultar y continuar sólo con resultado satisfecho
  y vigente;
- valor activo sin lector, con dato indeterminado o incumplido: rechazar antes de abrir
  la UoW.

Está prohibido asumir cumplimiento por ausencia de lector o delegar la comprobación al
ejecutor legacy.

## Regla DA formalizada

Cuando el plan indica actualización DA, la preparación debe resolver exactamente una
fila por tarea/radicado/estado esperado. Cero filas y más de una fila se rechazan. Dentro
de la UoW, el `UPDATE` condicional repite esa garantía mediante conteo afectado igual a
uno; cualquier otro conteo causa rollback de Workflow, DA, auditoría e idempotencia.

## Referencias de evidencia

- `Infrastructure/Repositories/Workflow/MySqlWorkflowPreviewRepositories.vb`:
  selección de tarea, ruta y conectores de sólo lectura.
- `Infrastructure/Repositories/Workflow/MySqlTransicionEjecucionRepository.vb`:
  hechos del conector Ruta/Flujo, incluido usuario destino de Flujo.
- `workflow/ClassWorkflow.vb`, `Terminar_Tarea_Workflow`:
  actividades virtuales y efectos legacy que no deben copiarse.
- `Modelo/Workflow/Terminar/WorkflowModernModels.vb`:
  diferencia entre destino de grupo y usuario de ejecución.

## Exploración de metadatos (2026-09-03)

La inspección de solo lectura confirmó en SQL Server la topología migrada:

- WF: `inicio_tareas_workflow`, `estados_tarea_workflow`, `rutas_workflow`,
  `listado_actividades_workflow` y `wf_registro_conectores_actividades_envio_flujo_trabajo`.
- Sucesora/pendientes: `tarea_pendiente`.
- DA: `ra_rad_estados_modulo_radicacion`, relacionada mediante
  `id_tarea_workflow`, `id_radicado`, `estado` y plantilla.
- Concurrencia: `Fecha_Seleccion`, `Fecha_Fin`, `Estado_Tarea` e `Id_Actividad`.

La misma relación debe resolverse mediante el dialecto MySQL en el origen; los nombres
de tabla y la sintaxis de bloqueo no deben salir del controller ni del request.

## Evidencia del legado revisado

`D:/imagenesda/DocuachiNet/DocuArchiNet/workflow/ClassWorkflow.vb`, función
`Terminar_Tarea_Workflow` (línea 1291), confirma que el flujo legado resuelve antes
de terminar: actividad destino, tipo/estructura de actividad, radicado asociado a la
tarea, plantilla, usuario/grupo destino y conectores Ruta/Flujo. También confirma que
usa `HttpContext.Current.Session` y ejecuta efectos adicionales; esos efectos quedan
prohibidos para el resolver moderno. La extracción sirve como mapa de fuentes, no como
implementación reutilizable.

## Decisión aprobada: propietario en NormalConnector

Para SCRUM-377, `NormalConnector` exige que el usuario autenticado sea el propietario
persistido (`Id_Usuario`) de la tarea. La preparación y el lock/CAS validan conjuntamente
`ActorUserId == TaskOwnerUserId`, `ESTADO_TAREA = 0`, `FECHA_SELECCION IS NOT NULL`,
`FECHA_FIN IS NULL` y el token `id_Estado`. Esta regla no aplica a una futura
reasignación, que tendrá estrategia, autorización y auditoría propias.

## Alcance de `Flag_sistema`

`wf.inicio_tareas_workflow.Flag_sistema` únicamente describe el origen o forma de
arranque del flujo. Es un dato informativo del contexto y **no participa** como
precondición para terminar una tarea `NormalConnector`. La terminación se valida con
propietario, estado activo, selección, ausencia de fecha de fin, token, ruta y
actividad coherentes.

## Actividades virtuales `USUARIORESPONSABLE` y `USUARIORESPONSABLERADICADOR`

La inspección quirúrgica de `workflow/ClassWorkflow.vb`, función
`Terminar_Tarea_Workflow` (aprox. líneas 1401–1518), confirma que estos valores no son
meros tipos descriptivos. Activan una resolución server-side del destino y el legado los
marca como incompatibles con flujos externos.

`USUARIORESPONSABLE` resuelve, en orden: plantilla del radicado; usuario de gestión
responsable/destinatario; usuario Workflow relacionado; grupo Workflow; y actividad
asignada al grupo. Después sobrescribe `Id_Actividad_Destino` e `Id_Usuario_Destino` con
los valores calculados. `USUARIORESPONSABLERADICADOR` sigue la misma cadena, pero parte del
usuario que radicó el documento y exige además que exista la relación radicador → usuario
de gestión; si falta, la terminación se rechaza.

Contrato moderno obligatorio:

- el cliente no puede enviar ni elegir el usuario o actividad destino;
- el resolver debe recalcularlos desde el radicado y las relaciones vigentes;
- grupo y usuario son resultados distintos y no se puede convertir un grupo en usuario;
- la resolución fallida o incompleta debe abortar antes de abrir la UoW;
- la estrategia no puede ejecutarse para un flujo externo;
- la resolución y la transición deben usar el mismo contexto transaccional elegible.

Estas actividades se modelan como una política explícita de `DestinationResolutionPolicy`
(variante de Normal), separada de autorización, sucesora y compatibilidad externa. No se
copian las clases VB, `Session` ni sus efectos secundarios.

## Regla aprobada: conectores Ruta/Flujo

Queda aprobada para SCRUM-377 la resolución server-side de
`wf.wf_registro_conectores_actividades_envio_flujo_trabajo`. El resolver debe determinar,
con hechos persistidos y parámetros confiables, el tipo de conector Ruta/Flujo, la
actividad origen y destino, las reglas vigentes y el usuario o grupo sucesor. Debe
rechazar conectores inexistentes, ambiguos, deshabilitados, incompatibles o sin sucesora
resoluble antes de abrir la UoW. Grupo y usuario son resultados diferentes; las actividades
virtuales aplican sus políticas específicas y no aceptan destino estático del cliente.

## Decisión aprobada: sucesora individual o grupal

La transición Normal puede crear una sucesora asignada a un usuario concreto o al grupo
asociado con la actividad destino. La evidencia del legado confirma dos formas de
persistencia en `wf.estados_tarea_workflow`:

- destino individual: inserta `Id_Actividad` e `Id_Usuario`;
- destino grupal: inserta `Id_Actividad` y deja `Id_Usuario` en `NULL`; el grupo efectivo
  se deriva de `wf.grupos_workflow` mediante `id_Actividad` y la ruta.

El plan server-side debe representar modalidades mutuamente excluyentes:

- `Individual`: `WorkflowUserId > 0`; el usuario existe, está activo y es compatible con
  la actividad/ruta;
- `Group`: `WorkflowUserId = null` y `WorkflowGroupId > 0`; el grupo existe, está activo,
  pertenece a la ruta efectiva y está relacionado con la actividad destino.

El cliente no proporciona usuario, grupo ni modalidad. La preparación los deriva de la
configuración persistida y rechaza cero o múltiples grupos efectivos. Para destino
grupal no selecciona arbitrariamente un integrante; la tarea queda disponible para el
mecanismo posterior de selección del grupo. `USUARIORESPONSABLE` y
`USUARIORESPONSABLERADICADOR` continúan produciendo destino individual concreto.

Esta decisión invalida y reemplaza cualquier recomendación anterior de rechazar un
conector de Ruta sólo porque no resuelva un usuario específico. Lo inválido es carecer
de ambos destinos o presentar una relación ambigua; una asignación grupal única y
coherente es válida.

## Decisión aprobada: `BalancedUser` diferido

SCRUM-377 no implementa balanceo de carga. Las únicas modalidades habilitadas son:

- `DirectUser`: usuario concreto resuelto por una política server-side aprobada;
- `Group`: grupo único y activo, con `Id_Usuario = NULL` en la sucesora.

Cuando el conector efectivo declare `estado_valida_balanceo = 1` y no exista un destino
individual ya resuelto, la preparación debe devolver un rechazo funcional antes de
abrir la UoW. No puede ejecutar las funciones legacy de balanceo, elegir el usuario con
menor contador ni degradar silenciosamente la operación a `Group`.

`BalancedUser` queda reservado para un cambio específico que defina selección
determinista, concurrencia, contadores, auditoría, idempotencia y rollback dentro de una
transacción moderna. Las funciones legacy y sus tablas de contador sirven únicamente
como evidencia funcional; no son una dependencia de SCRUM-377.

## Decisión aprobada: origen del conector derivado por el servidor

El request mantiene únicamente `ConnectorId`; no incorpora `connectorSource`. El origen
Ruta/Flujo se deriva exclusivamente de la fila activa y seleccionada de
`wf.estados_tarea_workflow`, nunca de un valor aportado por el cliente:

- `ID_FLUJO_TRABAJO = 0`: la tarea pertenece a Ruta y el resolver consulta únicamente
  `wf.actividades_disponibles_envio`, filtrando por ruta, actividad origen y
  `ConnectorId`.
- `ID_FLUJO_TRABAJO > 0`: la tarea pertenece a Flujo y el resolver consulta únicamente
  `wf.wf_registro_conectores_actividades_envio_flujo_trabajo`, filtrando por flujo,
  actividad de flujo origen, usuario fuente efectivo y `ConnectorId`.

Para una tarea de Flujo son obligatorios `ID_ACTIVIDAD_FLUJO_TRABAJO > 0` y la
coherencia entre tarea, flujo, actividad fuente y usuario. Una combinación incompleta o
inconsistente se rechaza antes de abrir la UoW. La clasificación y los mismos
identificadores se vuelven a comprobar bajo lock/CAS dentro de la transacción.

Esta selección mutuamente excluyente evita colisiones numéricas entre
`actividades_disponibles_envio.id_actividades_disponibles_envio` e
`wf_registro_conectores_actividades_envio_flujo_trabajo.ID_REGISTRO_ACTIVIDAD_ENVIO`:
aunque ambas tablas contengan el mismo número, sólo la tabla determinada por el estado
persistido de la tarea participa en la resolución. Cero resultados, más de un resultado
efectivo o una discordancia con la tarea producen rechazo fail-closed; el servidor no
elige arbitrariamente un conector.
## Políticas virtuales implementadas

`USUARIORESPONSABLE` y `USUARIORESPONSABLERADICADOR` continúan siendo terminaciones
Normal. Sólo sustituyen el destino virtual por el usuario y la actividad persistidos que
resuelve el servidor. Los flujos externos se rechazan antes de abrir la UoW.

La resolución multiplexa los aliases confiables sin usar una conexión ad hoc:

| Alias efectivo | Fuentes |
|---|---|
| claim `defaulaliaswf` | `rutas_workflow`, `configuracion_listado_ruta`, `DAT_ADIC_TAR{NombreRuta}`, `usuario_workflow`, `grupos_workflow` |
| claim `defaulalias` | `ra_registro_general_radicacion`, tabla dinámica de plantilla, `usuario_radicador`, `remit_dest_interno` |

Cada salto exige cardinalidad exacta. Los nombres de ruta, campo radicado y plantilla se
obtienen de persistencia y deben cumplir el formato de identificador estable antes de
construir `QueryOptions`. En todos los motores, las lecturas realizadas mediante
`defaulalias` usan el nombre local de tabla y dejan que DapperCrud resuelva la conexión
configurada. La calificación entre namespaces se reserva para una mutación atómica desde
la conexión transaccional WF y proviene de la topología efectiva, no de un literal del
repositorio.

## Modalidad `ManagedDestination` de SCRUM-418

`Enviar a gestión` es una transición Normal confirmada por una persona y no utiliza conector. La
preparación comparte un único resolvedor entre preview y confirmación. Exige exactamente una
respuesta relacionada con el radicado/tarea, completa y confirmada, sin aprobaciones pendientes.

La cadena autoritativa es
`ra_respuesta_radicado.ID_REMIT_DEST_INT` de la respuesta única validada por tarea y radicado
→ `remit_dest_interno.Relacion_Workflow`
→ `usuario_workflow.idU_suario`
→ grupo y actividad compatibles con la ruta. Las dos columnas de la plantilla tienen nombres
históricos cruzados y no se usan para inferir el destino; `usuario_workflow.Relacion_Gestion`
tampoco participa. Cada salto exige cardinalidad exacta, vigencia y estado activo.

El token contiene versión, expiración absoluta y contexto/fingerprint autenticado. La confirmación
recalcula respuesta, aprobaciones, usuario, grupo, actividad, ruta y política. Un cambio rechaza
antes de la UoW. Un replay comprometido se consulta antes de exigir vigencia actual del token.

En una UoW se reserva idempotencia, se bloquea por tarea y `tokenVersion`, se revalidan propietario
y contexto, se cierra una fila, se crea la sucesora, se actualiza Radicación `0 -> 2`, se audita
`ManagedDestination` con `ConnectorId=null` y se completa idempotencia. Cualquier cardinalidad
distinta de uno revierte el conjunto.
