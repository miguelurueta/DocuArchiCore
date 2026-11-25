# Preparación del caso real Workflow — Contabil / 19263

Estado: **precondiciones pendientes; ningún PATCH Workflow enviado**. El usuario seleccionó el radicado 2600496700167 para pasar de Cuenta De Cobro a Factura mediante el contexto WORKFLOW. La operación anterior en Radicación se conserva en [16-Caso-Real-RA-19263-Con-Expediente.md](16-Caso-Real-RA-19263-Con-Expediente.md); no acredita esta prueba Workflow.

## Selección y destino comprobados

| Dato | Valor observado |
|---|---|
| Documento / inventario | CONTABIL / 19263 / 26393 |
| Radicado | 2600496700167 |
| Tipología actual | 45 / Cuenta De Cobro |
| Usuario Gestión / Workflow | 141 / 137 |
| Ruta / tarea / actividad | 9 CONTABILIDADCCV / 1149 / 91 |
| Trámite / dirección | 307 FACTURA FLUJO / 1 entrante |
| Regla destino | 369, tipología pública 44 / Factura |
| Clasificación de la regla destino | Área 49 ADMINISTRACION, serie 5 COMPROBANTES, sin subserie |
| Expediente / índice | 575 / 7986 |
| XML | 700 documentos existentes; nodo de inventario 26393 único |

La selección se resolvió desde el campo de trámite configurado de la ruta y las reglas de ese trámite/dirección. No se sustituyó por la regla 371 de Cuenta De Cobro ni se utilizó el permiso de Radicación para autorizar Workflow. Una selección positiva debe aplicar la clasificación completa de la regla 369 y conservar los demás datos.

## Condiciones que impiden el caso positivo

1. La lectura inicial encontró UTIL_WF_UPDATE_TIPOLOGIA=0 para el usuario 137. Se preparó [06-permiso-wf-137-prueba-supervisada.sql](Sql/06-permiso-wf-137-prueba-supervisada.sql) para ejecución **manual por el usuario**, según su instrucción. Se limita al perfil WF de ese usuario y verifica relación Gestión, ruta y radicado/tarea. El agente no ejecutó el UPDATE. Tras activarlo se requiere login real nuevo y comprobar la capacidad `wf.documentos.cambiar-tipologia` en el JWT emitido por la aplicación.
2. El estado activo 2852 pertenece al usuario 137, ruta 9 y actividad 91, sin fecha de fin y ESTADO_TAREA=0. Sin embargo, tiene **ESTADO_ACTIVIDA_MODULO_RAD=1**. Esto identifica gestión de Radicación; no basta con tener propietario correcto para acreditar el estado operativo Workflow requerido. FECHA_SELECCION no nula no es por sí misma un impedimento: el nuevo recorrido admite tareas seleccionadas y no seleccionadas.
3. **configuracion_gabinete y actividades_generales_workflow usan MyISAM**, mientras que el lector nuevo exige InnoDB a todas sus fuentes de contexto para mantener los bloqueos hasta terminar la transacción. DAT_ADIC_TARCONTABILIDADCCV y las demás tablas de autoridad inspeccionadas sí usan InnoDB. Es una incompatibilidad pendiente de resolver en el diseño/implementación propios; no se eliminó la validación ni se convirtió un catálogo compartido para hacer pasar la prueba. El permiso no resuelve esta incompatibilidad.

No se modificó el propietario, el marcador operativo, los motores de tablas ni ningún componente de almacenamiento. La tarea debe llegar a un contexto Workflow operativo mediante el proceso funcional correspondiente, y su estado se debe volver a leer antes de enviar una solicitud. No se propone un UPDATE directo del marcador como preparación de E2E.

## Fuentes contrastadas

- `MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/Actualizacion/ContextoActualizacionTipologiaRepository.cs`: exigencia de motores InnoDB, estado activo, marcador 0 y propietario efectivo coherente. La incompatibilidad con los catálogos reales está pendiente, no corregida.
- `MiApp.Services/Service/Workflow/BandejaCorrespondencia/WorkflowInboxQueryBuilder.cs`: filtro operativo ESTADO_ACTIVIDA_MODULO_RAD=0.
- `MiApp.Repository/Repositorio/GestorDocumental/ContextoDocumental/IContextoDocumentalRepository.cs`: el contexto de lectura actual también filtra marcador 0, aunque su filtro de selección no se importa como autorización universal de esta actualización.
- `workflow/WebFormRecuperarTarea.aspx.vb`, líneas 126..135 del legado: el valor 1 se identifica expresamente como estado de gestión de radicado. Es contexto histórico; no se modificó.
- Diseño propio y [02-Acceso-Restricciones-Y-Relaciones.md](02-Acceso-Restricciones-Y-Relaciones.md): autorización independiente del módulo y sin importar requisitos de terminación.

## Evidencia y siguiente verificación

[172](Evidencias/172-discovery-real-workflow-radicado-167.json) conserva la exploración de alias. WF contiene la identidad y tarea; la exploración de WFR falló en su lectura de actor/perfil. No se asume que sean el mismo destino físico. El login real deberá acreditar el alias Workflow correcto antes de cualquier PATCH.

[173](Evidencias/173-preflight-real-workflow-tarea-1149.json) conserva el primer preflight SQL/XML. El lector `Tools/e2e-agent/preflight-scrum500-real-workflow.cjs` se ajustó después para **releer el permiso** en cada ejecución, en vez de reutilizar el valor histórico de 172, y admitir un nombre nuevo de evidencia sin sobrescribir resultados anteriores. El preflight realiza exclusivamente SELECT y lectura XML; no emite HTTP de mutación.

La [revalidación 174](Evidencias/174-revalidacion-real-workflow-tarea-1149.json), ejecutada con ese ajuste, vuelve a observar permiso 0, marcador 1 y los dos catálogos MyISAM. Confirma que el documento, inventario, índice y XML siguen en Cuenta De Cobro y que las precondiciones continúan pendientes. `node --check Tools/e2e-agent/preflight-scrum500-real-workflow.cjs` finalizó correctamente. No se modificó C# de producción ni se repitieron pruebas de producto por cambios de tooling/documentación.

Al resolver las precondiciones, ejecutar un solo PATCH WORKFLOW supervisado. Registrar respuesta HTTP, RequestId, auditorías con tarea/ruta Workflow, clasificación en gabinete/inventario, tipología del índice y del nodo XML existente. Comparar los campos ajenos a la clasificación, todos los metadatos del expediente y todo el DOM XML excepto el texto de Tipologia_Documental del nodo 26393, incluidos los otros 699 documentos. No insertar documentos ni revertir automáticamente el resultado.

La tarea **6.14 permanece pendiente**. Este documento registra preparación y bloqueo observado; no presenta una prueba E2E ejecutada ni un PASS Workflow.

## Actualización tras el movimiento a Auxiliar Contable

El usuario informó el traslado a Workflow. La lectura independiente [176](Evidencias/176-estado-workflow-auxiliar-contable-y-motores.json) confirma ahora un único estado activo **2853**, actividad **92 AUXILIARCONTABLE**, tipo USUARIO, marcador de Radicación **0**, sin selección ni fecha de fin. Esto sustituye, para el estado actual de la tarea, la observación del estado 2852 con marcador 1 de los preflight 173/174; las evidencias históricas se conservan.

El propietario directo actual es **NULL** y el usuario de flujo **0**. La cuenta usada en las pruebas anteriores (Gestión 141 / Workflow 137) sigue relacionada con la **actividad 91**, y su permiso de actualización Workflow sigue en **0**. El traslado solucionó el marcador operativo, pero todavía no acredita un actor autorizado para modificar esta tarea desde Auxiliar Contable. No se asignó la tarea ni se alteraron grupos/perfiles por SQL para completar la prueba.

La misma consulta confirma MyISAM en **configuracion_gabinete**, **actividades_generales_workflow** y **permisos_usuario_workflow**. Las dos primeras son catálogos que el recorrido propio únicamente consulta; se incluyen actualmente en su exigencia de InnoDB antes de leer el contexto. El perfil de permisos se lee mediante el login/claims existente y no forma parte de esa lista transaccional del lector propio. Se distinguen estos usos: el hallazgo no atribuye escrituras de tipología a esas tres tablas ni demuestra que todas las tablas Workflow tengan el mismo motor. **inicio_tareas_workflow**, **estados_tarea_workflow** y **DAT_ADIC_TARCONTABILIDADCCV** se observaron en InnoDB.

No se ejecutó conversión de motores ni un PATCH. La compatibilidad de los dos catálogos MyISAM con el protocolo del lector nuevo sigue pendiente de diseño/implementación y pruebas; no se omite el control de concurrencia ni se solicita una conversión general. Esta actualización documental es posterior al checkpoint histórico 175 y no modifica sus archivos de evidencia.

## Asignación individual confirmada a Workflow 63

El usuario informó la asignación a Melbaa, ID Workflow 63. La lectura independiente [177](Evidencias/177-verificacion-asignacion-workflow-usuario-63.json) acredita:

- Estado activo único 2853 de tarea 1149, ruta 9, actividad 92 AUXILIARCONTABLE, tipo USUARIO y marcador de Radicación 0.
- Propietario directo 63 y usuario de flujo 0, sin contradicción. La tarea está seleccionada y no tiene fecha de fin.
- Identidad Workflow 63 relacionada con **Gestión 32**, con ruta 9/actividad 92 y grupo/ruta activos. La relación inversa documental Gestión 32 a Workflow 63 coincide.
- Un perfil Workflow 63 con **UTIL_WF_UPDATE_TIPOLOGIA=0**. Se preparó [07-permiso-wf-63-prueba-supervisada.sql](Sql/07-permiso-wf-63-prueba-supervisada.sql) para ejecución manual del usuario. El script 06 para Workflow 137 no habilita a esta nueva cuenta y no corresponde a la selección actual.

El bloqueo anterior por falta de propietario queda superado. La E2E deberá autenticarse mediante login real de **melbaa**, comprobar Gestión 32 / Workflow 63, el alias físico Workflow y la capacidad emitida, y contrastar nuevamente la tarea antes de escribir. No se reutilizará el JWT de Gestión 141 ni se modificará su identidad. La revisión de perfiles locales en los dos archivos de configuración E2E no encontró un perfil de autenticación correspondiente a melbaa. Se añadió el helper de tooling `authWorkflow63Config`, que exige **E2E_SCRUM500_WF63_PASSWORD** configurada localmente en el entorno/.env existente, sin persistir la contraseña en evidencias ni intentar login con contraseñas supuestas. En la comprobación realizada esa variable no estaba configurada; se pidió al usuario configurarla en su archivo privado. El helper anterior `authConfig` conserva su comportamiento.

La inspección adicional de esquema [178](Evidencias/178-metadatos-catalogos-workflow-solo-lectura.json) observa MySQL **5.1.37-community**, 6 filas estimadas en actividades_generales_workflow y 7 en configuracion_gabinete. Ambas tienen una clave primaria de una sola columna autoincremental y un índice único BTREE sobre su nombre. No se observaron índices FULLTEXT en esos dos catálogos. Estos metadatos describen su estructura; no certifican una conversión de motor ni resuelven por sí solos la garantía de concurrencia pendiente del lector nuevo.

Solo se ejecutaron SELECT, inspección local de disponibilidad de credenciales y comprobaciones sintácticas Node de los helpers afectados. No se emitió login ni PATCH, no se ejecutó el SQL de permiso y no se alteraron motores, grupos o propietarios. La tarea 6.14 permanece pendiente.

## Permiso aplicado y preparación del runner Workflow

El usuario informó la aplicación del permiso. La lectura independiente [179](Evidencias/179-revalidacion-permiso-workflow-63-tras-aplicacion.json) confirma **UTIL_WF_UPDATE_TIPOLOGIA=1** para Workflow 63, conservando estado 2853, propietario 63, actividad 92/ruta 9 y la relación con Gestión 32. No se requiere repetir el SQL 07.

La lectura [180](Evidencias/180-soporte-innodb-y-catalogos-workflow.json) confirma InnoDB soportado como motor predeterminado del servidor, y que los dos catálogos siguen en MyISAM. El agente no ejecutó ALTER ni propuso que la confirmación del permiso autorizara una conversión de motores.

Se prepararon componentes propios de tooling para la selección actual:

- `src/scrum500RealWorkflowCase.cjs`: relee la identidad **63/32**, estado/propietario, permiso, campo de trámite de la ruta, DAT, gabinete, motores y regla 369 para Factura 44. No reutiliza la identidad histórica 137/141. Comparte con el caso anterior únicamente el lector de representaciones documentales; elimina sus contextos y reglas RA de los resultados usados por Workflow y los sustituye por los resueltos desde Workflow.
- `preflight-scrum500-real-workflow-63.cjs`: obtiene esas precondiciones mediante SELECT, comprueba disponibilidad local de la credencial y fija una evidencia por hash **solo cuando esté lista**. No realiza login ni HTTP de mutación. Las ejecuciones nuevas deben usar otro nombre de evidencia para conservar los resultados históricos.
- `run-scrum500-real-workflow-expediente.cjs`: modo predeterminado `check`, login real de melbaa sin reintentos de transporte, validación de Gestión 32 / Workflow 63, capacidad independiente y coincidencia de destinos físicos de ambos aliases. Revalida el caso y la regla antes de enviar. `execute --supervised` requiere preflight/login listos y marcador exclusivo de intento; nunca reintenta un PATCH. Su petición omite Tipo y envía Contexto WORKFLOW, IdTareaWf 1149 e IdRutaWf 9.
- `verify-scrum500-real-workflow-expediente.cjs`: lector posterior independiente de clasificación completa, otros campos, índice/XML existentes, auditorías de contexto WORKFLOW/actor 32, columnas ID_TAREA_WF=1149 e ID_RUTA_WF=9 y correlación del RequestId. Conserva la comparación de todo el DOM excepto la tipología seleccionada y de los 699 documentos restantes. Todavía no se ejecutó contra un cambio Workflow.

El preflight real [181](Evidencias/181-preflight-real-workflow-63-cuenta-a-factura.json) acredita permiso/actor/tarea/regla correctos y devuelve exactamente dos bloqueos: **WORKFLOW_CONTEXT_TABLE_NOT_TRANSACTIONAL** y **WORKFLOW_63_LOCAL_CREDENTIAL_REQUIRED**. La variable privada requerida sigue ausente en la comprobación local. No hay baseline SQL/XML listo ni pin de preflight listo creado por esa ejecución; `before` es null. No se interpreta ese resultado como prueba de persistencia de tipología actual.

La ejecución local del modo `check` sin precondiciones listas devuelve **WORKFLOW_PREFLIGHT_NOT_READY**, `realPatchSent=false` y ningún resultado incierto. Es una comprobación del guard de preparación, **no un login ni una E2E real**. Se revisó el código generado y se comprobaron sintácticamente los scripts. No hubo cambios C# de producción ni reconstrucción de DLL.

Los nombres de evidencia 182..186 se reservan para el futuro host, login, resultado, verificación y cierre Workflow, respectivamente; su reserva no significa que esos pasos hayan ocurrido. Permanece pendiente resolver el tratamiento de los catálogos en el recorrido nuevo sin alterar almacenamiento, configurar la credencial y ejecutar la prueba supervisada. 6.14 sigue abierta.

## SQL de conversión solicitado por el usuario

El usuario solicitó expresamente los scripts para convertir los dos catálogos a InnoDB. Se entregó [08-convertir-catalogos-workflow-innodb.sql](Sql/08-convertir-catalogos-workflow-innodb.sql) para su ejecución manual en la base del alias WF. Contiene únicamente los dos ALTER de motor, SHOW WARNINGS y consultas de base/motores; no modifica columnas ni asignaciones de permisos, ni convierte permisos_usuario_workflow. Esta petición concreta autoriza preparar esa conversión de esquema; no amplía el alcance de cambios de código, configuración ni comportamiento de almacenamiento.

El esquema observado en 178/180 ya tiene claves primarias individuales y los índices únicos BTREE, sin índices FULLTEXT en estos dos catálogos, e InnoDB está disponible. El script usa sintaxis compatible con MySQL 5.1 y advierte que los ALTER pueden bloquear las tablas y hacen commit implícito. No se presenta como una migración aplicada o comprobada: el agente no ejecutó los ALTER. La verificación posterior y la E2E permanecen pendientes hasta que el usuario informe su ejecución y se relean los motores.

## Conversión aplicada por el usuario y verificada

El usuario aportó el resultado de la conversión con ambas tablas en InnoDB. El preflight independiente [188](Evidencias/188-preflight-workflow-tras-conversion-innodb.json), ejecutado después mediante SELECT, confirma **configuracion_gabinete** y **actividades_generales_workflow** en InnoDB; la lista de tablas incompatibles queda **vacía**. También confirma permiso WF 63 en 1, propietario 63 en actividad 92/ruta 9, relación con Gestión 32 y regla 369 de Factura 44 para el trámite 307 entrante. El agente no ejecutó los ALTER.

Queda un solo bloqueo del preflight: **WORKFLOW_63_LOCAL_CREDENTIAL_REQUIRED**. La contraseña local de melbaa todavía no está configurada en **E2E_SCRUM500_WF63_PASSWORD** del entorno/archivo privado Tools/e2e-agent/.env. No se intentó login, no se obtuvo un baseline documental listo ni se envió PATCH. La persistencia final SQL/XML se verificará después de ejecutar el caso; el preflight incompleto no la certifica.

Se preparó el launcher propio `.tmp/scrum500-iniciar-host-real-workflow.cjs` a partir del utilizado para el caso RA real: conserva Production, conexiones privadas solo en el proceso, fuentes/binarios comprobados, protección de arranque frente a tareas ajenas y ausencia de cambios de configuración de almacenamiento. Antes de iniciar exige pin de preflight listo y credencial disponible. Se comprobaron su sintaxis y la del helper PowerShell. Se añadieron al helper acotado las acciones Start/Check/Execute/Verify/Stop de Workflow 63. El cierre conserva el control de PID/DLL y exige verificación del resultado si hay intención de PATCH. **No se inició el host Workflow**; esta preparación no equivale a una E2E ejecutada.

## Caso positivo ejecutado después de completar la credencial

El usuario informó que configuró la contraseña local. El preflight [189](Evidencias/189-preflight-workflow-63-listo-con-credencial.json) pasa sin bloqueos y fija el estado anterior SQL/XML. El login real [183](Evidencias/183-login-real-workflow-19263-expediente.json) acredita Gestión 32 / Workflow 63, alias DA/WF y capacidad activa. Se envió **un único PATCH**: [184](Evidencias/184-e2e-real-workflow-19263-expediente-resultado.json) registra HTTP 200 en 700 ms y Factura 44 en documento, inventario, índice y XML existentes.

La verificación independiente [185](Evidencias/185-e2e-real-workflow-19263-expediente-verificacion.json) pasa: auditorías 12711/57383 de una operación única, tarea/ruta 1149/9, actor 32 y RequestId correlacionado. Se corrigió un fallo del verificador ante auditorías ajenas con payload NULL; se conservaron la incidencia 190 y el diagnóstico 191, sin cambiar datos ni repetir el PATCH. El host temporal PID 30036 se detuvo después de verificar, según [186](Evidencias/186-host-real-workflow-detenido-tras-verificacion.json), dejando Factura aplicada.

El informe final de este caso está en [18-Caso-Real-Workflow-19263-Con-Expediente.md](18-Caso-Real-Workflow-19263-Con-Expediente.md). Quedan superados los bloqueos históricos de preparación documentados arriba. El PASS corresponde al caso positivo elegido por el usuario; los restantes escenarios y la revisión de resultados mantienen abierta 6.14.
