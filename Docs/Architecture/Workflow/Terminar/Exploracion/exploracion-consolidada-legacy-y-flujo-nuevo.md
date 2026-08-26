# Exploración consolidada: Workflow / Terminar

**Estado:** exploración consolidada; no autoriza implementación ni publicación.  
**Issue:** SCRUM-375 — CONTRATOS-PREVIEW-TERMINAR-TAREA.  
**Fecha:** 2026-08-25.  
**Legacy consultado:** D:\imagenesda\DocuachiNet\DocuArchiNet.  
**Repositorio objetivo:** D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore.

## 1. Conclusión

El legacy no tiene un único flujo de terminación. Varias entradas WebForms comparten parcialmente ClassWorkflow.Terminar_Tarea_Workflow, Session, parámetros posicionales y efectos mezclados en Workflow, Radicación, balanceo, logs, correo y scripts dinámicos.

La separación correcta para el nuevo diseño es:

    ConnectorSource = Ruta | Flujo
    TransitionKind  = Normal | Final | Automatico | Reasignacion

RUTA y FLUJO son procedencia técnica, no tipos funcionales. El legacy no prueba estas traducciones:

    RUTA/FLUJO        -> no determina TransitionKind
    actividad_final=1 -> no basta para Final ejecutable
    Auto legacy       -> no prueba Automatico ejecutable
    id_conector=0     -> no determina Reasignacion

El preview nuevo sólo debe devolver conectores con clasificación funcional aprobada y versionada. Un conector sin clasificación debe producir un bloqueo funcional seguro, no convertirse en Normal ni ocultarse como lista vacía.

## 2. Evidencia de tarea, Ruta y Flujo

La capa moderna parcial en Infrastructure/Repositories/Workflow/MySqlWorkflowPreviewRepositories.vb consulta estados_tarea_workflow con:

- identificador de tarea;
- usuario Workflow actual;
- FECHA_SELECCION IS NOT NULL;
- FECHA_FIN IS NULL;
- ESTADO_TAREA = 0.

Después lee FLUJO_TRABAJO_WF:

    FLUJO_TRABAJO_WF > 0 -> conector de Flujo
    FLUJO_TRABAJO_WF = 0 -> conector de Ruta

Para Ruta consulta actividades_disponibles_envio por grupo origen, actividad origen, ruta efectiva y actividad destino. Para Flujo consulta wf_registro_conectores_actividades_envio_flujo_trabajo por flujo, actividad de flujo origen y usuario fuente cuando aplica.

La capa moderna parcial etiqueta los resultados como RUTA o FLUJO. No existe un campo legacy equivalente a TransitionKind.

## 3. Configuración comprobada

Ruta, en workflow/Class_actividades_disponibles_envio.vb, contiene:

- Estado_evia_correo;
- Estado_soicita_autorizacion;
- Estado_soicita_autorizacion_firma_digital;
- Estado_copia_estructura;
- Estado_asigna_expediente;
- Estado_firma_digital;
- estado_valida_balanceo;
- Id_Actividad_Siguiente;
- id_Ruta;
- Prioridad_Actividad;
- id_actividades_disponibles_envio.

Flujo, en workflow/Class_wf_registro_conectores_actividades_envio_flujo_trabajo.vb, contiene además:

- Estado_copia_estructura_total;
- flujo;
- actividad de flujo fuente y destino;
- usuario Workflow fuente y destino.

No hay columna TransitionKind.

## 4. Flujo legacy general

    WebForms + Session
      +-- envío manual por conector
      |     +-- selección de tarea/destino
      |     +-- verificaciones de Radicación/aprobaciones
      |     +-- Terminar_Tarea_Workflow(...)
      |
      +-- Auto terminar
      |     +-- Auto_terminar_flujo_documental(...)
      |     +-- resolución de usuario/actividad
      |     +-- confirmación
      |     +-- Terminar_Tarea_Workflow(... id_Tarea=0 ...)
      |
      +-- Reasignar y enviar
      |     +-- autorización especial
      |     +-- Reasigna_respuesta_envia_tarea_usuario(...)
      |     +-- actualización de Radicación
      |     +-- Terminar_Tarea_Workflow(...)
      |
      +-- Archivar trámite
            +-- ArchivaTramiteHistoricoRadicado(...)
            +-- commit de Radicación
            +-- EnviaTareaFInalWorflowArchivaRespuesta(...)

## 5. Envío ordinario: Terminar_Tarea_Workflow

La función recibe usuario destino, actividad destino, tarea, Page, flags, flujo, conector y flags opcionales de reasignación.

Su flujo principal es:

1. Si id_Tarea = 0, retorna YES inmediatamente.
2. Si falta actividad destino, la busca usando el nombre.
3. Lee estado, radicado, ruta, usuario, prioridad y datos de flujo.
4. Si id_conector <> 0, carga configuración de Flujo o Ruta.
5. Valida autorización, firma, copias, expediente, firma documental y balanceo.
6. Puede ejecutar scripts dinámicos legacy.
7. Verifica que la tarea no esté tomada por otro usuario, salvo reasignación.
8. Cierra el estado actual de ESTADOS_TAREA_WORKFLOW.
9. Inserta un estado sucesor para la actividad destino.
10. Copia ESTADO_PRIORIDAD de la tarea anterior al sucesor.
11. Registra balanceo, reasignación y logs.
12. Actualiza Session, contadores, cachés y controles WebForms.

No existe un marcador persistido que pruebe que esta ejecución era Normal.

## 6. Final legacy / archivado

Class_Listado_Actividades_workflow.Solicita_actividad_workflow_final ejecuta:

    SELECT Id_Actividad
    FROM listado_actividades_workflow
    WHERE actividad_final = 1

La consulta no filtra ruta ni conector.

Classgestionrespuesta.ArchivaTramiteHistoricoRadicado:

1. valida que el trámite pueda archivarse;
2. obtiene la actividad global con actividad_final=1;
3. actualiza ra_respuesta_radicado;
4. inserta log de respuesta archivada;
5. actualiza estado documental;
6. hace COMMIT de Radicación;
7. llama EnviaTareaFInalWorflowArchivaRespuesta.

EnviaTareaFInalWorflowArchivaRespuesta:

1. lee el estado activo;
2. fija FECHA_FIN y duración;
3. inserta un nuevo estado en la actividad destino.

Por tanto, el final legacy significa enviar a una actividad marcada final, no cerrar la instancia sin sucesora. Además, Radicación se confirma antes de Workflow, por lo que puede quedar un estado parcial.

El nuevo Final debe ser una propiedad explícita del conector, aprobada por D-03, con cierre sin sucesora activa.

## 7. Auto terminar legacy

Webworkflow.aspx.vb/ImageButtonautoterminar_Click:

1. comprueba ID_TAREA_SELECCIONDA;
2. verifica existencia/estado de flujo;
3. llama Auto_terminar_flujo_documental;
4. recibe por referencia usuario y actividad destino;
5. guarda ambos en HiddenFields;
6. muestra un modal.

Auto_terminar_flujo_documental:

1. obtiene el radicado;
2. verifica respuesta y aprobaciones;
3. obtiene plantilla y datos generales;
4. resuelve usuario Gestión;
5. convierte usuario Gestión a usuario Workflow, grupo y actividad;
6. devuelve un mensaje al usuario.

Al confirmar, btnOkay_autoterminar_Click vuelve a validar y llama Terminar_Tarea_Workflow. La llamada observada pasa 0 como tercer argumento, que es id_Tarea. La primera guarda de Terminar_Tarea_Workflow devuelve YES para ese valor.

Conclusión: esta versión demuestra resolución de destino y confirmación humana, pero no demuestra terminación efectiva. No debe copiarse como Automatico. El diseño nuevo puede tratar el destino administrado como Normal confirmado, siempre que materialice un candidato válido y lo resuelva otra vez en servidor.

## 8. Reasignación legacy

La UI valida:

- REASIGNA_RESPUESTA_TRAMITE;
- REASIGNA_TAREA_WORKFLOW;
- o autorización administrativa reasigna_documento.

Reasigna_respuesta_envia_tarea_usuario:

1. valida relación usuario Workflow/usuario Gestión;
2. comprueba propietario de la respuesta;
3. bloquea respuesta permanente;
4. obtiene radicado y estructura;
5. actualiza responsable en ra_respuesta_radicado;
6. inserta log REASIGNACION;
7. actualiza documentos de colaboración;
8. llama Terminar_Tarea_Workflow con usuario/actividad destino.

Terminar_Tarea_Workflow tiene:

- activa_reasigna_sii;
- activa_reasigna_tarea_workflow.

Cuando están activos y id_conector=0:

- omite validación ordinaria de propietario;
- hace balanceo del usuario nuevo/anterior;
- registra RASIGNA WORKFLOW o RASIGNA INTEGRACION SII;
- registra log específico de reasignación.

Reasignación no nace de un conector Ruta/Flujo. Es un caso privilegiado que mezcla Radicación, Workflow, balanceo y auditoría.

## 9. Reglas que sí existen

Autorización:
- Estado_soicita_autorizacion=1 consulta autorización previa de tarea, actividad y usuario.
- Estado_soicita_autorizacion_firma_digital=1 exige firma de autorización.

Copias:
- Estado_copia_estructura comprueba documentos relacionados.
- Ruta puede comparar contra todos los documentos esperados.
- Flujo puede usar Estado_copia_estructura_total para exigir copia total.
- Otra ruta de Flujo exige al menos una copia.

Firma y expediente:
- Estado_firma_digital=1 cuenta imágenes sin firma.
- Estado_asigna_expediente=1 cuenta imágenes sin expediente.
- Ambos consultan estructura de tarea, gabinete y documentos.

Correo:
- Estado_evia_correo existe en Ruta y Flujo.
- Batch lo usa explícitamente para notificación.
- No se encontró semántica uniforme de éxito en el terminador ordinario.

Balanceo:
- estado_valida_balanceo selecciona usuario si no hay destino.
- Reasignación balancea también usuario anterior y nuevo.

## 10. Respuesta, anexos y prioridad

Respuesta:
Verifica_respuesta_radicado_sin_respuesta obtiene el radicado, la respuesta, el tipo documental y consulta:

    tipo_doc_entrante.obliga_respuesta_radicado_tramite

Con valor 1 exige radicado/documento de respuesta. Con valor 0 exige confirmación. Es una política de Radicación, no una propiedad nativa del conector.

Anexo:
No se encontró una bandera genérica de anexo obligatorio en las tablas de conectores. Copia, firma y expediente no prueban esa regla.

Prioridad:
- actividades_disponibles_envio.Prioridad_Actividad existe en Ruta, pero no se encontró consumo directo en la terminación.
- estados_tarea_workflow.ESTADO_PRIORIDAD pertenece a la tarea, se puede cambiar y se copia al sucesor.
- No se encontró equivalente claro de Prioridad_Actividad para Flujo.

El nuevo contrato debe decidir cuál prioridad, si alguna, expone. No debe mezclar ambos campos.

## 11. Deuda y defectos legacy

- Session como fuente de contexto;
- parámetros posicionales y opcionales ambiguos;
- Auto terminar con id_Tarea=0 y éxito prematuro;
- final global por actividad;
- commit de Radicación antes de Workflow;
- reasignación mezclada con terminación;
- reglas dispersas entre WebForms, Workflow y Radicación;
- scripts VB dinámicos;
- SQL concatenado y DataSet;
- ausencia de token/idempotencia;
- ausencia de clasificación funcional de conectores.

## 12. Flujo nuevo propuesto

Preview:

    GET /api/workflow/tareas/{idTarea}/transiciones
      -> claims confiables
      -> tarea activa
      -> ruta/actividad efectivas
      -> ConnectorSource Ruta|Flujo
      -> conectores autorizados
      -> matriz versionada TransitionKind
      -> reglas con fuente
      -> tokenVersion opaco + preview

Errores:

    400 id inválido
    403 sin autorización
    404 tarea ausente/inactiva
    409 clasificación incompleta
    500 error sanitizado

Normal futuro:

    POST .../terminaciones
      -> idConector + tokenVersion + Idempotency-Key
      -> recalcular preview
      -> exigir Normal
      -> validar reglas
      -> cerrar tarea actual
      -> crear sucesora
      -> actualizar DA si aplica
      -> auditoría/idempotencia/outbox
      -> commit o rollback

Final futuro:

    TransitionKind.Final
      -> cerrar tarea
      -> marcar estado terminal de instancia/ruta según D-03
      -> DA terminal si aplica
      -> no crear sucesora
      -> auditoría/idempotencia/outbox

Reasignación futura:

    idTarea + idUsuarioDestino + motivo + tokenVersion + Idempotency-Key
      -> validar permiso
      -> leer ra_respuesta_radicado
      -> validar propietario/estado/relación de usuario
      -> resolver ruta/actividad en servidor
      -> actualizar responsable RA y Workflow en unidad elegible
      -> balanceo, logs, auditoría e idempotencia

Automatico / AutoTerminar:
    -> política nueva habilita la operación
    -> backend resuelve usuario/grupo/actividad destino
    -> frontend muestra el destino y solicita confirmación
    -> POST con idTarea real, idConector y tokenVersion
    -> backend revalida y ejecuta terminación Normal con destino gestionado

No es un proceso silencioso ni la confirmación legacy por sí sola. La llamada legacy
observada pasa `id_Tarea = 0` al tercer parámetro de `Terminar_Tarea_Workflow` y retorna
anticipadamente; no se debe copiar ese comportamiento.

## 13. Pendientes bloqueantes

1. Fuente autoritativa de TransitionKind.
2. Matriz por ruta, actividad origen y conector.
3. D-03 para finales.
4. Representación del destino gestionado.
5. API/política de reasignación sobre ra_respuesta_radicado.
6. Decisión de prioridad: Prioridad_Actividad, ESTADO_PRIORIDAD o ninguna.
7. Procedencia de cada regla.
8. Atomicidad Workflow + Radicación, auditoría, idempotencia y outbox.

## 14. Alcance de SCRUM-375

Puede implementar, después del inventario:

- preview autenticado;
- tarea activa y ruta efectiva;
- conectores Ruta/Flujo;
- autorización backend;
- ConnectorSource y TransitionKind respaldado;
- reglas declarativas con procedencia;
- tokenVersion;
- errores sanitizados, incluido 409;
- DTOs, modelos, servicios, repositorios, DI, OpenAPI y pruebas de lectura.

No implementa todavía cierre de tareas, sucesoras, finalización real, automático real,
reasignación, scripts dinámicos, eventos, correo, outbox ni escrituras.

## 15. Archivos legacy consultados

- workflow/ClassWorkflow.vb
- workflow/Webworkflow.aspx.vb
- workflow/Class_actividades_disponibles_envio.vb
- workflow/Class_wf_registro_conectores_actividades_envio_flujo_trabajo.vb
- workflow/Class_Listado_Actividades_workflow.vb
- Infrastructure/Repositories/Workflow/MySqlWorkflowPreviewRepositories.vb
- Infrastructure/Repositories/Workflow/MySqlTransicionEjecucionRepository.vb
- Services/Workflow/Terminar/ServicioTransicionTarea.vb
- Gestion/Classgestionrespuesta.vb
- radicador/Class_tipo_doc_entrante.vb

La consulta fue de sólo lectura. No se portan Page, Session, DataSet, SQL
concatenado, WebForms, VBCodeProvider, scripts ni cadenas de conexión.

## 16. Inventario de nuevas APIs y contratos

Sólo la primera API pertenece directamente a SCRUM-375. Las demás corresponden a
cortes posteriores o a políticas todavía pendientes.

| API / contrato | Entrada | Salida | Función nueva | Reemplaza en legacy | Estado |
|---|---|---|---|---|---|
| `GET /api/workflow/tareas/{idTarea}/transiciones` | `idTarea` positivo en ruta. Usuario, alias y permisos desde claims. No recibe ruta, actividad ni destino. | `AppResponses<WorkflowTransitionPreview>` con tarea, estado, `tokenVersion`, ruta/actividad efectivas y `transiciones[]`. Cada transición contiene `idConector`, `ConnectorSource` (`Ruta`/`Flujo`), `TransitionKind`, destino seguro, permiso, reglas y versión. | Resolver tarea activa, ruta efectiva, conectores autorizados y clasificación funcional. Sólo lectura. Con conector sin clasificación: `409 WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE`. | Grids de `Webworkflow.aspx.vb`, `MySqlWorkflowPreviewRepositories`, `Class_actividades_disponibles_envio` y `Class_wf_registro_conectores_actividades_envio_flujo_trabajo`. | **SCRUM-375.** Bloqueado hasta cerrar matriz y procedencia de reglas. |
| `GET /api/workflow/tareas/{idTarea}/reasignaciones/destinos` | `idTarea` y usuario autenticado. No recibe actividad ni ruta. | `AppResponses<ReassignmentCandidate[]>` con candidato opaco, nombre seguro, relación Gestión/Workflow y autorización requerida. | Entregar destinatarios de reasignación permitidos. El servidor vuelve a validar el candidato al ejecutar. | `SESIONITERCAMBIO`, `TreeView`, `hdnEmailID` y modales de `Webworkflow.aspx.vb`. | **Futuro.** Falta aprobar política de permisos y candidatos. |
| `POST /api/workflow/tareas/{idTarea}/terminaciones` — `Normal` | Header `Idempotency-Key`; `idConector`, `tokenVersion` y sólo datos funcionales declarados. No usuario destino, actividad, ruta ni flags. | `AppResponses<WorkflowTransitionResult>` con `tipo=Normal`, tarea cerrada, sucesora, estado DA seguro, auditoría e idempotencia. | Recalcular preview, validar reglas y concurrencia, cerrar actual y crear una sucesora en unidad transaccional aprobada. | `ClassWorkflow.Terminar_Tarea_Workflow` y `Terminar_Tarea_Workflow_Bacth`. | **BE-03 futuro.** No pertenece aún a SCRUM-375. |
| `POST /api/workflow/tareas/{idTarea}/terminaciones` — `Final` | Igual que Normal; el conector debe estar marcado explícitamente `Final`. | Resultado con `tipo=Final`, tarea cerrada, `tareaSucesora=null`, estado terminal de instancia/ruta, DA terminal si aplica, auditoría e idempotencia. | Ejecutar finalización explícita sin sucesora activa, conforme a D-03. | `Solicita_actividad_workflow_final`, `ArchivaTramiteHistoricoRadicado` y `EnviaTareaFInalWorflowArchivaRespuesta`. | **BE-05 futuro.** Bloqueado por D-03. |
| Destino gestionado dentro de `POST .../terminaciones` | `tokenVersion`, `Idempotency-Key` y candidato del preview. No usuario/actividad arbitrarios. | Resultado `tipo=Normal`, destino resuelto por servidor, sucesora y auditoría. | Resolver destinatario desde política de Radicación, confirmar intención humana y ejecutar transición normal válida. | `Auto_terminar_flujo_documental`, `ImageButtonautoterminar_Click` y `btnOkay_autoterminar_Click`. | **Pendiente.** La llamada legacy observada pasa `id_Tarea=0` y retorna `YES` prematuramente. |
| `POST /api/workflow/tareas/{idTarea}/reasignaciones` | Header `Idempotency-Key`; candidato autorizado, motivo y `tokenVersion`. No actividad, ruta ni flags de balanceo. | `AppResponses<WorkflowReassignmentResult>` con responsable anterior/nuevo seguro, estados Workflow/DA, auditoría, balanceo e idempotencia. | Validar permiso, propietario, respuesta no permanente y relación Gestión/Workflow; actualizar `ra_respuesta_radicado` y Workflow coordinadamente. | `Reasigna_respuesta_envia_tarea_usuario`, variante Batch, `Reasigna_respuesta_tarea_manual` y flags `activa_reasigna_*`. | **Caso separado futuro.** No es un conector Ruta/Flujo. |
| Proceso interno de automático real | Evento/proceso servidor, identidad técnica, condición e idempotencia. No endpoint público de usuario. | Resultado interno idempotente, auditoría y eventual outbox. | Ejecutar transición sin confirmación humana sólo si se aprueban disparador, permisos, condición y reintentos. | No existe equivalente confiable: el Auto legacy resuelve destino y llama con `id_Tarea=0`. | **No definido.** Fuera de esta serie. |

### 16.1 Contrato común de errores

Todos los endpoints deben utilizar `AppResponses<T>` con mensaje sanitizado y
`requestId`:

| Código | HTTP | Significado |
|---|---:|---|
| `WORKFLOW_TASK_ID_INVALID` | 400 | Identificador inválido. |
| `WORKFLOW_TASK_ACCESS_DENIED` | 403 | Tarea existente sin permiso. |
| `WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE` | 404 | Tarea inexistente, cerrada o no seleccionable. |
| `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE` | 409 | Conector sin clasificación o regla aprobada. |
| `WORKFLOW_TRANSITION_CONFLICT` | 409 | Token obsoleto o cambio concurrente. |
| `WORKFLOW_TRANSITION_RULE_NOT_SATISFIED` | 422 | Regla funcional incumplida. |
| `WORKFLOW_PREVIEW_UNEXPECTED_ERROR` | 500 | Error inesperado sanitizado. |
| `WORKFLOW_ATOMICITY_UNAVAILABLE` | 503 | No se puede garantizar la unidad transaccional requerida. |

El cliente sólo propone identificadores opacos. El backend vuelve a resolver tarea,
ruta, actividad, permisos, destino, reglas, clasificación, idempotencia y efectos en
`ra_respuesta_radicado`.

## 17. Decisión aprobada: persistencia de `TransitionKind`

La clasificación funcional de cada transición se persistirá en la base de datos de
Workflow mediante la tabla `wf_transicion_clasificacion`. Esta tabla será la fuente
autoritativa, versionada y auditable de `TransitionKind`; no se inferirá desde botones,
checkboxes, nombres de funciones legacy ni desde `TipoDecision = RUTA/FLUJO`.

La clave de resolución deberá identificar como mínimo:

- `RutaId`.
- `ActividadOrigenId`.
- `ConnectorSource` (`Ruta` o `Flujo`).
- `ConectorId`.
- `Version`.

La clasificación almacenará además `TransitionKind` (`Normal`, `Final`, `Automatico`
o `Reasignacion`), destino cuando aplique, dueño funcional, estado de habilitación,
evidencia/regla de aprobación y marcas de auditoría.

Las tablas legacy de conectores seguirán aportando la configuración técnica y los
requisitos declarativos; `wf_transicion_clasificacion` aportará el significado
funcional. Si no existe una fila vigente y aprobada, el backend no debe adivinar el
tipo de transición y devolverá `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE` (409).

## 18. Decisión: `Final` queda como implementación futura

`Final` se mantiene como una clasificación futura, fuera de la implementación actual
de SCRUM-375. No se insertarán clasificaciones `Final` ejecutables ni se tratará
`actividad_final = 1` como evidencia suficiente.

Su implementación deberá abordarse posteriormente como un caso de uso independiente,
con contrato propio para archivado de respuesta/radicado, actualización de DA, cierre
de la tarea, actividad o estado terminal, atomicidad y auditoría. En el preview actual,
un conector sin clasificación aprobada seguirá bloqueado con
`WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE` (409).

## 19. Definición aprobada de `Automatico` como destino gestionado

`Automatico` corresponde al caso de `AutoTerminar` del legacy. No se determina sólo
por los checkboxes del conector ni por su origen `Ruta`/`Flujo`. La opción se ofrece
únicamente cuando la política vigente de Radicación permite auto-terminar y existe un
destino gestionado resoluble.

El destino gestionado es calculado por el backend a partir de la tarea y su contexto
confiable, incluyendo cuando aplique usuario, grupo, actividad destino y reglas de
balanceo. El frontend no puede enviar un usuario o actividad arbitrarios para imponer
el destino.

El flujo aprobado es:

```text
política de Radicación habilita AutoTerminar
  -> backend resuelve conector Automatico y destino gestionado
  -> frontend muestra el destino y solicita confirmación
  -> POST con idTarea real, idConector, tokenVersion y confirmación
  -> backend revalida tarea, permisos, política, conector y concurrencia
  -> ejecuta terminación normal con el destino gestionado
```

La confirmación no equivale a terminación. El backend debe usar el identificador real
de la tarea; no debe repetir la llamada legacy con `id_Tarea = 0`, que retornaba
anticipadamente. `Automatico` tampoco es `Reasignacion` ni una terminación silenciosa.
## 20. Consolidado arquitectónico del flujo nuevo

La decisión se organiza en cuatro niveles:

1. **Política de Radicación**: determina qué operación puede ofrecerse al usuario,
   incluyendo si está habilitado `AutoTerminar`.
2. **Preview de Workflow**: resuelve la tarea activa, ruta efectiva, conectores de
   Ruta/Flujo, permisos y requisitos. `wf_transicion_clasificacion` aporta el
   significado funcional del conector.
3. **Terminación**: ejecuta `Normal` o `Automatico` mediante un comando de terminación.
   `Automatico` usa destino gestionado calculado por backend y confirmado por el
   usuario; después se ejecuta como terminación normal con el `idTarea` real.
4. **Operaciones independientes**: `Reasignacion` usa su propio comando, permisos,
   contrato y auditoría; `Final` queda reservado para una implementación futura.

El flujo canónico es:

```text
Política Radicación
  -> Preview autenticado de Workflow
  -> clasificación en wf_transicion_clasificacion
  -> Normal / Automatico / Reasignacion (comandos separados)
  -> Final (fuera de SCRUM-375, implementación futura)
```

Por tanto, `ConnectorSource` indica el origen técnico (`Ruta` o `Flujo`),
`TransitionKind` indica la intención funcional, la política decide la operación
visible y cada operación se ejecuta con su propio contrato. Ningún checkbox, botón
legacy ni nombre de función sustituye estas decisiones.

## 22. Corrección confirmada desde el código legacy: visibilidad de AutoTerminar

La revisión quirúrgica de `workflow/Classselecciotarea.vb` muestra que el legacy no
resuelve la visibilidad de `AutoTerminar` mediante una política persistida de
Radicación identificable. La secuencia observada es:

1. Si no hay tarea seleccionada (`id_tarea = 0` o `-1`), oculta todos los comandos.
2. Si existe tarea, inicialmente muestra `Panel_autoterminar`.
3. Luego lo mantiene visible sólo cuando
   `Session("TIPOACTIVIDADWF") = "ENLASE"`; para cualquier otro tipo lo oculta.
4. Si la instancia de Flujo o Ruta está cerrada, oculta `Panel_autoterminar` y también
   las opciones de envío.
5. `CAMBIO_USUARIO = 0` oculta el envío a usuario y `Cambio_Ruta = 0` oculta el
   envío por actividad/ruta.

En Radicación existe `ImageButton_responder` con el texto “El sistema decide el envío
por usted”, pero no se encontró en ese WebForm un handler que por sí solo establezca la
política funcional. El comportamiento efectivo comprobado de AutoTerminar está en
`Webworkflow.aspx.vb`: llama `Auto_terminar_flujo_documental`, muestra confirmación y
luego invoca `Terminar_Tarea_Workflow` con el tercer parámetro `id_Tarea = 0` y el ID
real colocado como cuarto parámetro (`Nombre_Activ`). Por la firma de la función, la
guarda inicial evalúa el tercer parámetro y retorna `YES` anticipadamente.

Decisión para el diseño nuevo: no afirmar que una política de Radicación legacy ya
existente habilita AutoTerminar sin identificar su fuente. La habilitación debe quedar
como una regla explícita del backend, respaldada por configuración aprobada; la
evidencia legacy sólo confirma el criterio de tipo de actividad, estado abierto y
permisos de envío descrito arriba.

## 21. Decisión aprobada: procedencia y configuración incompleta

Los flags técnicos comprobados se leerán de las tablas legacy de conectores:
`actividades_disponibles_envio` para Ruta y
`wf_registro_conectores_actividades_envio_flujo_trabajo` para Flujo. Se expondrán
como requisitos declarativos únicamente cuando su significado esté verificado.

`wf_transicion_clasificacion` complementará esas tablas con el significado funcional
de la transición y no duplicará los flags técnicos. Las reglas sin fuente comprobada
—incluidos anexos obligatorios, clasificación `Final` o cualquier equivalencia no
demostrada— no se inventarán ni se convertirán silenciosamente en `false`.

Si una regla necesaria para resolver o ejecutar la transición carece de procedencia
aprobada, el conector quedará bloqueado y el backend devolverá
`WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE` (409).
## 24. Decisión aprobada: operación explícita y resolvers especializados

El backend no intentará autodeterminar en una única función si una solicitud es
`Normal`, `Automatico`, `Reasignacion` o `Final`. El cliente seleccionará una operación
permitida a partir del preview y enviará la intención junto con un identificador opaco
de la opción/conector; nunca enviará libremente ruta, actividad, usuario, grupo o
destino.

El backend actuará como orquestador y delegará en resolvers especializados:

- `Normal`: determina si el conector pertenece a Ruta o Flujo y consulta su configuración específica.
- `Automatico`: valida política, radicado, respuesta, aprobaciones y calcula el destino gestionado.
- `Reasignacion`: valida permisos, candidato, responsable y estado en su caso de uso separado.
- `Final`: queda reservado para una implementación futura.

`wf_transicion_clasificacion` valida que la operación/opción esté aprobada, pero no
ejecuta la lógica de negocio. Para SCRUM-375 se implementan el preview y la resolución
de opciones; las escrituras y comandos posteriores quedan fuera de alcance.
## 25. Decisión final: conservar la política funcional existente

Las tablas `actividades_disponibles_envio` (Ruta) y
`wf_registro_conectores_actividades_envio_flujo_trabajo` (Flujo) no determinan por sí
solas `Normal`, `Automatico`, `Final` o `Reasignacion`; registran conectores,
actividades, destinos y requisitos técnicos.

La política funcional que decide la capacidad disponible ya existe en el software
legacy de Radicación/Workflow y debe ser reproducida mediante un caso de uso backend
equivalente, con lectura segura de sus fuentes reales. No se debe crear una segunda
clasificación paralela ni inferir el tipo desde un flag del conector.

Para SCRUM-375:

- El cliente solicita o selecciona explícitamente la capacidad.
- El backend valida esa capacidad contra la tarea activa, la política y el conector.
- El resolver especializado ejecuta las consultas y reglas propias de la operación.
- `wf_transicion_clasificacion` y su script SQL quedan fuera del alcance actual; no
  son necesarios para descubrir conectores ni para implementar el preview.
- `Final` permanece como implementación futura.
