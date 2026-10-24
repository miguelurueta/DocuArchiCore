# Contraste de decisiones, código y prompts: formalización, despacho y cierre

Fecha de revisión: 2026-10-23. Fuente funcional: [exploración consolidada](Exploracion-Arquitectura-Formalizacion-Firma-Envio-Cierre.md). Este archivo complementa el inventario legacy; no reemplaza las decisiones aprobadas.

## Alcance y límites de la evidencia

Inspección de código local de API, Services, Repository, React y legado ASP.NET; lectura de prompts del coordinador y del frontend. No se ejecutaron envíos, firma, cierres ni pruebas de integración. No se modificaron código, Jira, configuración del servicio de correo ni prompts de implementación. La integración del correo permanece diferida por instrucción del usuario.

HEAD de referencia: coordinador `581cfb68`, API `914e076`, Services `b59a16a`, Repository `b345afd`. Se inspeccionaron los archivos del checkout, que pueden incluir cambios locales; estos HEAD no certifican que todos los archivos revisados estén publicados. Git rechazó consultar HEAD de React/legacy por ownership; su contenido sí fue legible y no se cambió configuración global para obtenerlo.

El primer corte se basó en código. La continuación solicitada por el usuario consultó en solo lectura la base `docuarchi` configurada mediante `MySqlConnection_DA` en el entorno Development/E2E, usando `Tools/e2e-agent/src/mysqlQuery.ps1`. Se consultaron columnas, restricciones, índices, catálogos y agregados; no se imprimieron credenciales ni datos personales de destinatarios. Los resultados se detallan abajo y no acreditan la configuración de producción.

## Diagnóstico

La base de terminación es reutilizable, pero no es suficiente llamar al endpoint existente desde un operador del centro o desde un batch. Hay que resolver autorización, validación de la respuesta independiente del actor y selección de la operación correcta. El legado tampoco se puede migrar literalmente: mezcla estado de respuesta, despacho y archivo, y su devolución borra fechas del despacho.

| Prioridad | Decisión/área | Evidencia de implementación | Brecha y tratamiento |
|---|---|---|---|
| Crítica | Cierre por centro o batch | `CompleteWorkflowTaskService.cs:610` compara usuario efectivo de la tarea con `command.WorkflowUserId`; el controller obtiene este último del claim `IdUsuarioWorkflow`. | Sin autorización adicional, un actor distinto será rechazado. Diseñar capacidad explícita y auditada; no suplantar al propietario ni eliminar el control global. Reutilizar el motor transaccional. |
| Crítica | Validar respuesta y despacho antes del cierre | `WorkflowManagedDestinationResolver.cs:60` calcula `actorOwnsResponse`; `RequiresConfirmation` toma ese valor. `WorkflowManagedResponseEvaluator.cs:32` retorna Ready cuando es falso, antes de comprobar documento, despacho y aprobación. | Esta semántica pertenece a enviar a gestión. No usarla como validación universal del cierre por centro/batch: podría omitir requisitos cuando el actor es distinto del responsable. Añadir política explícita para el caso aprobado sin alterar indiscriminadamente la rama existente. |
| Crítica | Terminar contestación vs enviar a gestión | El resolvedor construye `ManagedDestinationSuccessorPlan`. Prompt backend 14 exige transición Normal con sucesora, iniciada y confirmada por una persona. | No equiparar esta operación con cierre definitivo ni convertirla silenciosamente en batch. Determinar por política si corresponde Final, CloseRadication u otra operación soportada; mantener resolución backend y validaciones. |
| Alta | Formalizar documento definitivo | `ServiceFullSaveEditorDocument.cs` guarda documento HTML, contexto e imágenes en transacción. | Reutilizar guardado del editor, pero no presentarlo como formalización, PDF final, firma o cierre: esas etapas no aparecen en ese método. Se necesita la orquestación de formalización definida en la exploración. |
| Alta | Firma de PDF | `FirmaElectronicaDocumentoController` expone GET de consulta de firma; `ServiceSolicitaFirmasDocumentoRespuestaOrquestado` combina listas de firmas autorizadas/permitidas. | Son consultas, no prueba de ejecución de la API firmadora propia. Integrar su ejecución desde backend según la evidencia legacy y configuración ya exploradas; no duplicar catálogo ni confundir consulta con firma. |
| Alta | Despacho físico registrado | El repositorio moderno proyecta `MEDIO_ENVIO`, `EMPRESA_ENVIO`, `GUIA_ENVIO`, `FECHA_ENVIO` desde `ra_respuesta_radicado`; el evaluador comprueba presencia cuando corresponde. | Hay lectura y validación parcial, no evidencia de un circuito moderno de escritura, devolución e historial. `IsPhysical` reconoce solamente FISICO/FÍSICO: contrastar valores reales antes de extender modalidades. |
| Crítica | Devolución sin reapertura | Legacy `Devolucion_envio_respuesta` cambia ESTADO_RESPUESTA a 1, ESTADO_ENVIO a 0 y elimina FECHA_ENVIO/HORA_ENVIO. | Es incompatible con preservar cierre y fechas originales. Registrar devolución y nuevo despacho de forma independiente, conservando historia, documento y terminación. |
| Alta | Evidencia posterior al despacho | Legacy `Archiva_respuesta` cambia ESTADO_RESPUESTA a 3 y guarda FECHA_RECIBO_FISICO; el evaluador moderno exige exactamente 2 en su rama de confirmación. | Compatibilizar estados y consumidores; no copiar el cambio a 3 como paso automático de la nueva recepción de evidencia. Evitar que una constancia invalide una respuesta ya formalizada. |
| Alta | Historial de reenvíos físicos | Legacy `Actualiza_guia_envio` y `Asigna_guia_envio` actualizan empresa/guía de la fila de respuesta; también existe `ra_guia_interna` y log de respuesta. | Ese resumen mutable no basta para acreditar el historial aprobado. Verificar relaciones disponibles y preservar cada despacho con su dirección, guía, resultado y vínculo al anterior. No afirmar que el esquema carece de histórico sin inspeccionarlo. |
| Alta | Frontend operativo | `GestionDocumentoModal.tsx:70` contiene radicado fijo; el submit abre confirmación local. `ConfirmacionEnvioModal.tsx:22,121` crea Blob TXT para un certificado. | El modal no acredita envío ni confirmación real. Integrarlo con resultados backend; la UI no debe inventar certificados ni estados de entrega. |
| Alta | Tiempos de respuesta | Legacy `Archiva_respuesta` llama `Solicita_tiempo_respuesta_tramite` con fecha de guía y fecha recibida. | Es evidencia de cálculo logístico, no prueba de que el nuevo cierre detenga todos los indicadores del trámite. Inventariar consumidores de fechas/estados antes de afirmar que el cómputo quedó resuelto. |
| Diferida | Correo normal/certificado y seguimiento | Decisiones de entrega al solicitante, copias, alerta, corrección y reenvío ya consolidadas. | Configurar/integrar cuando EMAIL-SERVICE esté implementado. No actualizar ahora sus prompts ni tickets; no sustituir la dependencia por mocks de envío exitoso. |

El hallazgo de validación dependiente del actor no demuestra por sí solo un defecto en el flujo actual: puede servir para derivar la tarea al responsable. Sí demuestra que esa rama no satisface automáticamente la nueva responsabilidad de cierre del centro/batch.

## Recorrido físico legacy comprobado en este corte

Base legacy: `D:/imagenesda/DocuachiNet/DocuArchiNet/`.

| Fuente | Comportamiento observable | Uso en la migración |
|---|---|---|
| `radicador/WebFormCorespondenciaporenviar.aspx.vb:504` | Llama `Actualiza_guia_envio`. | Referencia de captura desde WebForms; no hay que inventar un ASMX para este paso. |
| `radicador/WebFormRaRegistrarguia.aspx.vb:230` | Llama `Registra_guia_envio`. | Separar registro de guía de confirmación de despacho. |
| `radicador/ClassRaEnvioCorrespondencia.vb:2996` | Registra guía con datos de destinatario, dirección, área, remitente y estado. | Fuente para inventariar validaciones y relaciones; no trasladar SQL concatenado ni dependencias de Page/Session. |
| Misma clase, `Asigna_guia_envio:3261` | Asigna guía y actualiza resumen de envío de respuesta. | Definir asociación confiable respuesta–despacho y compatibilidad del resumen. |
| Misma clase, `Envia_respuesta_radicado:3561` | Transacción sobre respuesta, log y guía; establece FECHA_ENVIO, estado respuesta 2 y confirmación de guía 2. | Reutilizar el significado de despacho, no interpretar el nombre de confirmación como prueba de entrega al destinatario. |
| Misma clase, `Devolucion_envio_respuesta:3656` | Vuelve a pendientes y borra fechas; registra log. | Descartar esa reversión para el nuevo flujo aprobado de devolución posterior al cierre. |
| Misma clase, `Asigna_centro_envio_respuesta:3740` | Comprueba radicado/guía y modifica estados para envío. | Contrastar asignación al centro con permisos modernos y evitar regresión del estado formalizado. |
| Misma clase, `Archiva_respuesta:3911` | Registra recepción física, cambia estado y calcula tiempo logístico. | Separar evidencia/recepción del estado de formalización y del cierre Workflow. |

No se declara exhaustivamente auditado el subsistema físico: quedan por contrastar sus permisos efectivos, consultas de bandejas, catálogos y relaciones de BD, anexado de constancias y todos los consumidores de estados.

## Prompts existentes: reutilización y límites

Base coordinador: `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/`.
Base frontend: `D:/imagenesda/React/DocuArchiCore.react/`.

| Prompt/ruta | Cobertura comprobada | Acción recomendada |
|---|---|---|
| Coordinador `Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/14-completar-enviar-a-gestion.md` | Rama gestionada manual, destino backend, transición Normal y respuesta. | Conservar su semántica. Crear un alcance específico de cierre por centro/batch; no renombrar una derivación como cierre final. Su sección CONTEXTO ACTUAL describe una limitación anterior; el resolvedor moderno ya existe, por lo que no ejecutar ese texto como si fuera diagnóstico vigente. |
| Coordinador `Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/05-finalizacion-idempotencia-y-auditoria.md` | Finalización, transacción, idempotencia, reglas y evidencia. | Reutilizar garantías del motor; complementar autorización y operación de centro/batch sin debilitar el caso manual existente. |
| Coordinador `Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/09-cierre-radicacion.md` | Política CloseRadication y autorización. | Referencia de la rama de cierre correspondiente; no sustituye el cierre de tareas con otras políticas. |
| Frontend `docs/Architecture/ImplementacionVisualGestionCorrespo/06-FE-Modal-Gestion-Documento-Solicitud-Aprobacion.md` | Modal visual; excluye API, validaciones de negocio y persistencia remota. | Conservar como antecedente visual; requiere un prompt funcional separado de integración. No considerarlo cobertura de formalización. |
| Frontend `docs/Architecture/ImplementacionVisualGestionCorrespo/07-FE-Integracion-AppCheckbox-Modal-Gestion-Documento.md` | Sustitución de controles por AppCheckbox; excluye submit real y backend. | No ampliar este cambio de componente para introducir un circuito completo de negocio. |

La búsqueda en `Docs/Architecture` del coordinador y `docs/Architecture` de React, junto con el inventario de archivos Core, no localizó un prompt específico que cubra el conjunto aprobado de centro, batch, devolución sin reapertura e historial de nuevos despachos. Esto describe el alcance de búsqueda; no afirma que no exista trabajo en una rama remota o ticket no consultado en este corte. Los prompts de AgentContext no sustituyen la formalización ni la logística física.

## Orden recomendado para completar el diseño y preparar implementación

| Orden | Área | Resultado necesario | Dependencia |
|---|---|---|---|
| 1 | Backend y datos | Matriz de estados y fechas, respuesta/tarea/radicado/despacho; permisos reales del centro y ejecución técnica; relación de guías en BD. | Resolver antes de introducir escritores o conceder cierre delegado. |
| 2 | Backend | Orquestación de formalización: versión inmutable, PDF definitivo, firma propia, almacenamiento e incorporación al expediente según decisiones. | Reutilizar editor, almacenamiento y creación de expediente; demostrar sus límites transaccionales y recuperación. |
| 3 | Backend | Operaciones del centro: asignación, captura de despacho, historial, devolución, corrección y nuevo despacho. | Modelo verificado del paso 1 y documento definitivo del paso 2. |
| 4 | Backend | Autorización explícita y validación común del cierre manual/batch, integradas con el motor existente y selección de política backend. | Nunca resolver autorización copiando el identificador del dueño en el comando. |
| 5 | Backend | Batch durable con candidatos, concurrencia, reintentos, pendientes con motivo y auditoría técnica. | Usa el mismo caso de uso autorizado del paso 4; no crea un segundo motor de terminación. |
| 6 | React | Integración de formalización y bandeja del centro/seguimiento: datos reales, validación, estados y acciones por permiso. | Contratos definidos; reutilizar componentes y núcleo de preview donde corresponda. |
| 7 | Verificación | Recorrido completo, actores distintos, edición concurrente, cierre manual/batch simultáneo, devolución y constancia tardía, conservación del historial. | Pruebas sobre contrato HTTP y persistencia real, sin confundir compilación con equivalencia funcional. |
| Diferido | Correo | Conectar el motor común y configurar seguimiento/alertas cuando esté implementado. | Mantener visibles los estados pendientes; no declarar entrega ni certificación por ausencia del servicio. |

Estos son cortes de trabajo propuestos, no nuevos tickets ni prompts ejecutables. El siguiente trabajo técnico concreto es cerrar modelo de estados y autorización con la persistencia real, y después redactar los prompts focales que falten. Las decisiones funcionales aprobadas no necesitan repetirse; las incertidumbres técnicas se resuelven por inspección.

## Continuación: permisos, estados y relaciones contrastados en BD

Consulta realizada el 2026-10-23. Los conteos corresponden al instante consultado; no constituyen invariantes del sistema.

| Tema | Evidencia real | Consecuencia arquitectónica |
|---|---|---|
| Permisos de guía | `perfilar_usuario_radicador` y `permisos_plantilla` contienen Permiso_Generar_Guia, Permiso_Imprimir_Guia, Permiso_Eliminar_Guia y Permiso_Editar_Guia. | No inventar otro catálogo para esas acciones. La prioridad/composición entre perfiles y permisos de plantilla requiere verificar el resolvedor efectivo antes de habilitar endpoints. |
| Permisos modernos | `RadicacionClaimsBuilder.cs:21` emite claims cuando el flag vale 1. `DocuArchiPermissionsRA.cs:15` declara `ra.guia.generar`, `ra.guia.imprimir`, `ra.guia.eliminar` y `ra.guia.editar`. | Reutilizar claims existentes. Su existencia no autoriza por sí sola terminar una tarea ajena ni acredita que haya endpoints modernos de logística protegidos por ellos. |
| Alcance de áreas | `ra_area_departamento_permitida_usuario_gestion_resp` relaciona usuario interno y área, con FK a `remit_dest_interno` y `areas_depart_radicacion`. Se observaron 5 relaciones, 1 usuario distinto y 5 áreas distintas. | El centro no es solamente un permiso de botón: debe limitarse al ámbito organizacional autorizado. No inferir la autorización de otros usuarios por tener permiso de generar guía. |
| Consumo legacy del alcance | `ClassRaEnvioCorrespondencia.vb:618` consulta esa tabla. `Lista_tramites_por_enviar` la usa para filtrar áreas en la opción Todas. | Reutilizar la fuente con validación backend tanto en lectura como en mutaciones. No copiar la confianza en el área elegida en la interfaz. La búsqueda exacta no encontró consumo de esta tabla en Services/Repository/API modernos inspeccionados. |
| Vínculo respuesta–guía | `ra_respuesta_radicado.Numero_Guia_Interna` es int unsigned nullable. Hay 12 referencias mayores de cero y 0 referencias sin guía al unir con `ra_guia_interna.Id_guia_envio`. No aparece FK declarada para este campo en KEY_COLUMN_USAGE. | Existe relación funcional comprobable, sin integridad referencial declarada en ese campo. Validar el vínculo al escribir; no confundir ausencia actual de huérfanos con garantía del esquema. |
| Detección de físico | Las 12 respuestas con guía tienen MEDIO_ENVIO NULL o vacío. En el total de 637 respuestas, 634 tienen NULL y 3 ELECTRONICO. | `IsPhysical(FISICO/FÍSICO)` no detecta esas 12 asociaciones históricas. Definir compatibilidad mediante vínculo de guía y política del trámite; no convertir todos los NULL en físico ni hacer UPDATE masivo sin clasificación. |
| Estados de guía | Catálogo `ra_estados_guia_interna`: 1 Registrado, 2 Enviada, 3 Entregada, 4 Devolucion Permanente. El JOIN legacy usa `REG.Estado_guia=RRR.ESTADO_CONFIRMACION_GUIA`. | El estado logístico corresponde a ESTADO_CONFIRMACION_GUIA, no a ESTADO_GUIA. |
| Activación/anulación | `ClassRaEnvioCorrespondencia.vb:1304` interpreta ESTADO_GUIA=0 como activa y 1 como anulada. | Separar estado logístico y vigencia. No presentar una guía anulada como pendiente operativo solo porque su estado logístico es 1. |
| Discrepancia del estado 3 | El catálogo lo denomina Entregada; el filtro legacy lo denomina Guías archivadas. | No certificar recepción por el nombre del catálogo. Identificar qué operación y evidencia respaldan ese estado; conservar fecha real y constancia. |
| Guías existentes | Se observaron 105 guías. Pares (confirmación, vigencia): (1,1)=74; (2,0)=16; (2,1)=2; (3,0)=9; (4,0)=4. | Hay datos de devolución y anulación reales para diseñar pruebas de compatibilidad, sin tratar cada código como estado único compartido con respuesta. |
| Integridad de guías | FK a transportadora, remitente interno y área. Índices observados: PK Id_guia_envio y tres índices no únicos para esas relaciones; no índice único de Concecutivo_Guia. | No basar idempotencia únicamente en el texto de la guía ni asumir unicidad global. Debe decidirse la identidad de operación y preservarse la historia de reenvíos. |
| Tabla aparentemente reutilizable | `ra_respuesta_envia_entidades` tiene FK a respuesta y campos de guía/destino. En `Gestion/Classgestionrespuesta.vb:6736` se inserta desde `Redirecciona_solicitud_entidad_externa`, que cambia la respuesta a estado 7. | Es evidencia de traslado a entidades externas, no de historial general de reenvíos físicos. No reutilizarla como tal por similitud de columnas. |
| Auditoría existente | `ra_log_respuesta_radicado` contiene operación, actor, fecha, respuesta, campos y módulo. | Reutilizar o integrar la auditoría existente; un log textual no sustituye por sí solo una relación estructurada entre despachos y sus eventos. |

### Límites de campos que deben preservarse

| Dato | Resumen de respuesta | Guía interna | Impacto |
|---|---|---|---|
| Guía | GUIA_ENVIO varchar(100) | Concecutivo_Guia varchar(45) | Validar 45 cuando se persiste en ambas estructuras; no truncar silenciosamente. |
| Dirección | DIRECCION_DESTINATARIO varchar(250) | DIRECCION varchar(120) | La captura que alimenta guía debe respetar 120 o requerir una ampliación explícita de contrato/esquema. |
| Destinatario | DESTINATARIO varchar(250) | NOMBRE_RAZON_SOCIAL varchar(120) | Misma prevención de pérdida de datos. |
| Fecha de despacho | FECHA_ENVIO date y HORA_ENVIO varchar(40) | FECHA_ENVIO_GUIA datetime | No perder precisión al derivar resúmenes ni usar una fecha sin hora como identidad de evento. |
| Correo de guía | CORREO_NOTIFICACION longtext en respuesta | CORREO_ELECTRONICO varchar(120) | No asumir contratos o cardinalidad idénticos; validar el destinatario concreto según el escritor utilizado. |

### Distribución observada de estados de respuesta

Pares (ESTADO_RESPUESTA, ESTADO_ENVIO): (0,0)=338; (1,0)=156; (2,0)=3; (2,1)=6; (2,2)=1; (3,2)=5; (4,0)=18; (5,0)=76; (6,0)=18; (7,0)=16. La coexistencia de (2,2) y (3,2) impide deducir equivalencia universal entre archivo/entrega y un solo estado de respuesta. Las etiquetas de 0..7 deben contrastarse con cada escritor y consumidor; el conteo no establece su semántica.

### Decisión técnica recomendada tras la consulta

Conservar `ra_respuesta_radicado` como resumen compatible y reutilizar `ra_guia_interna`, catálogos y permisos donde correspondan. Diseñar explícitamente la asociación de cada despacho y nuevo despacho con su respuesta y con el anterior, preservando destino y fechas por intento. No se encontró en las columnas inspeccionadas de esas dos tablas una relación al despacho anterior; antes de aprobar una tabla adicional debe completarse el inventario de posibles relaciones auxiliares y eventos. No sobrescribir la única referencia de respuesta como si fuera todo el historial.

La capacidad de cierre del centro/batch continúa siendo una ampliación explícita de autorización: los permisos de guía no sustituyen el control del motor Workflow. Debe preservar actor real, responsable de la tarea, ámbito autorizado y validación completa de la respuesta independientemente de quién ejecute.

Próximo corte técnico: mapear escritores/consumidores de estados 0..7 y tiempos, resolver la asociación histórica de despachos y concretar el contrato de autorización delegada; después redactar los prompts focales. No se necesita volver a preguntar las reglas funcionales ya aprobadas ni configurar todavía EMAIL-SERVICE.

## Segundo corte: estados, tiempos, historial y cierre delegado

Continuación de inspección de código y consulta de metadatos en la misma base Development/E2E. Sin escrituras de negocio, sin cambios de tickets y sin ejecutar cierres.

### Estados de respuesta: significado respaldado por escritores/consumidores

Base de archivos legacy: `D:/imagenesda/DocuachiNet/DocuArchiNet/`.

| Valor | Evidencia | Interpretación y límite |
|---|---|---|
| 0 | `Gestion/Classgestionrespuesta.vb:7252`, Reversa_respuesta_radicado, limpia FECHA_RESPUETA, TIEMPO_RESPUESTA y vínculos Workflow. | Existe como resultado de reversión; no etiquetar universalmente como anulado ni interpretar toda fila 0 como una reversión. |
| 1 | Responder_a_la_solicitud (sobrecarga alrededor de 2950) asigna 1; bandeja física filtra 1; devolución vuelve a 1. | Mezcla respuesta formalizada y pendiente de despacho. No equivale universalmente a respuesta sin elaborar. |
| 2 | `radicador/ClassRaEnvioCorrespondencia.vb:3586` establece 2 al despachar; evaluador moderno exige 2 cuando RequiresConfirmation. | Valor compatible con esa comprobación moderna, pero no evidencia por sí solo entrega al destinatario. |
| 3 | `ClassRaEnvioCorrespondencia.vb:3951`, Archiva_respuesta, establece 3 y FECHA_RECIBO_FISICO. | Archivo/recepción física en esa operación; debe separarse del cierre y del estado de formalización moderno. |
| 4 | `Gestion/Classgestionrespuesta.vb:9166` muestra «En tramite». En el tercer corte se localizó `radicador/ClassRadicador.vb:4021`, Registra_Radicado_plantilla_respuesta. | El escritor asigna 4 al registrar el radicado de respuesta y asociar ruta, tarea, tipo documental y destinatario. No acredita formalización ni despacho. |
| 5 | Confirma_recibido_de_la_solicitud, líneas 5560 y 5873, establece 5 y fecha/tiempo de respuesta. | Confirmación de solicitud como modalidad funcional legacy; no confundir con entrega certificada del correo. |
| 6 | ArchivaTramiteHistoricoRadicado y Archiva_tramite_de_la_solicitud, líneas 6217 y 6427. | Archivo del trámite; es distinto del archivo físico estado 3. |
| 7 | Redirecciona_solicitud_entidad_externa, línea 6746, registra traslado y fecha/tiempo. | Traslado externo; no utilizar su tabla como historial de reenvíos al solicitante. |

Estos significados son por recorrido inspeccionado; no conforman un nuevo enum aprobado para todos los módulos. La migración debe preservar consumidores o introducir un mapeo explícito de compatibilidad.

### Tres cálculos que no deben confundirse

1. **Tiempo de respuesta:** `Gestion/ClassGestionFechas.vb:185`, Solicita_tiempo_respuesta_tramite, calcula diferencia desde fecha inicial hasta fecha final opcional; si falta esta última, usa Date.Now. Descuenta días no hábiles mediante otra función y limita días negativos a cero. `Responder_a_la_solicitud` lo invoca desde FECHA_REGISTRO y persiste TIEMPO_RESPUESTA junto con FECHA_RESPUETA (alrededor de 2604 y 2652). El informe Genera_archivo_detalle_respuesta usa FECHA_RESPUETA como límite cuando existe (1416–1428); sin ella usa la fecha actual. Por tanto hay evidencia concreta de cómo deja de crecer ese indicador legacy al formalizar.
2. **Duración de actividad Workflow:** `MiApp.Repository/Repositorio/Workflow/Terminar/DapperCrudWorkflowTransitionStores.cs:171` escribe FECHA_FIN, Duracion_Seleccion_Fin y TOTAL_DURACION_ACTIVIDAD en estados_tarea_workflow. Calcula minutos desde selección/inicio hasta DateTime.Now. Esa operación no escribe FECHA_RESPUETA ni TIEMPO_RESPUESTA de ra_respuesta_radicado.
3. **Tiempo logístico:** Archiva_respuesta usa la fecha de envío de guía y la recepción física. Debe poder continuar tras formalización y terminación, sin sustituir sus fechas ni reiniciar sus indicadores.

Consecuencia: persistir la formalización y su fecha por el caso de uso de respuesta, cerrar Workflow mediante su núcleo y mantener el seguimiento logístico separado. Un batch que corre más tarde tendrá su propia fecha real de ejecución; no falsificarla para hacerla coincidir con el despacho. No se declara corregido el cómputo de todos los reportes: faltan otros consumidores, calendarios y reglas por tipo de trámite.

Impacto adicional comprobado: los repositorios modernos de contexto histórico Backfill e Incremental filtran `FECHA_RESPUETA IS NOT NULL` y usan fecha/estado de respuesta; no deben alterarse esas fechas por recibir una constancia o por devolver un despacho. `UPDATED_AT` y la política de reindexación requieren contraste al diseñar los escritores.

### Historial de despachos: resultado de búsqueda adicional

Se consultó information_schema.COLUMNS para tablas con nombres guia/despach/envio/hist-resp y columnas que contienen guia. Además de las estructuras ya descritas aparecen `radicado_guia`, `configuracion_guias`, `registro_plantilla_guia` y catálogos/transportadoras.

- `radicado_guia` tiene id_Radicado_Guia, id_Radicado, id_Plantilla, Fecha_Rad_Guia e identificadores de remitentes; no contiene una referencia explícita a despacho anterior o a respuesta en sus columnas observadas. Su nombre no prueba que sea historial de reenvíos.
- `configuracion_guias` contiene parámetros de formato y coordenadas; `registro_plantilla_guia` contiene plantilla y consecutivo. No son un registro de intentos logísticos.
- No se encontró una relación estructurada de despacho anterior en las tablas candidatas inspeccionadas. Esto sustenta diseñar una asociación/historial explícito reutilizando las guías, pero no certifica ausencia absoluta de otra relación en tablas con nombres ajenos al criterio de búsqueda, procedimientos o bases externas.
- El log de respuesta conserva texto de operaciones; no sustituye una asociación consultable entre cada envío, destinatario, documento, devolución y nuevo despacho.

### Autorización: puntos concretos que necesita la ampliación

`WorkflowPreviewAuthorizationService` parte del usuario de gestión actual y exige una identidad Workflow única con usuario/grupo/ruta válidos. `WorkflowTerminationPreparationResolver` compara esa identidad y el propietario efectivo con command.WorkflowUserId; `CompleteWorkflowTaskService` repite la comprobación bajo bloqueo. El controller liga el comando al claim. No se identificó un modo delegado centro/batch en estas rutas inspeccionadas.

La solución propuesta debe representar por separado actor real, responsable de tarea y autorización delegada, resolver el área/empresa desde persistencia y aplicar la misma política en preparación y ejecución bloqueada. Conservar el rechazo de usuarios ajenos para el flujo actual. No basta con añadir un permiso a React, generar un token del dueño o saltarse el preview. El batch necesita identidad técnica y alcance explícitos, no HttpContext de un usuario que no ejecutó la operación. La ampliación requiere revisión de idempotencia: actualmente la identidad del usuario forma parte de la clave, por lo que una clave distinta de otro actor no basta para deduplicar el efecto; debe conservarse también el control transaccional sobre el estado activo.

### Evidencias posteriores y anexos

`StorageAnexoRespuestaValidator.ValidateParent` rechaza padres inexistentes, estados de respuesta <=0 y aprobación <0. No establece por sí solo una congelación de anexos al formalizar. Esto permite identificar una base de validación reutilizable, pero no acredita el caso completo de incorporación posterior al expediente. Diseñar explícitamente qué es documento definitivo inmutable y qué es constancia posterior agregable; no abrir la edición de la respuesta formalizada para resolver la incorporación de evidencias.

Resultado de este corte: ya hay evidencia para preparar un diseño focal de separación de estados/fechas, historial estructurado y autorización delegada. Sigue pendiente contrastar el escritor del estado 4, los consumidores restantes de tiempos y la posible persistencia auxiliar fuera de las tablas candidatas. No presentar estos pendientes técnicos como decisiones funcionales nuevas ni como implementaciones ya existentes.

## Tercer corte: resolución del estado 4 y mapa de consumidores

### Pendiente resuelto: generación del radicado saliente

`radicador/ClassRadicador.vb:4021–4026`, función Registra_Radicado_plantilla_respuesta, actualiza RADICADO_RESPUESTA, ID_RUTA_WF, ID_TAREA_WF, ID_TIPO_DOC_RESPUESTA, DESTINATARIO y estado_respuesta=4 después de insertar el radicado y antes del commit. Esa escritura no fija FECHA_RESPUETA. Queda comprobada la separación legacy entre generar el número y formalizar. El orquestador nuevo debe conservar esa separación y evitar emitir otro consecutivo al reintentar una formalización fallida.

### Consumidores de fecha de respuesta localizados

| Consumidor | Uso observado | Protección necesaria |
|---|---|---|
| Legacy `Gestion/Classgestionrespuesta.vb:1416` | Calcula el tiempo del informe hasta FECHA_RESPUETA cuando existe, o hasta el momento actual cuando falta. | La formalización fija la fecha una sola vez; el seguimiento no debe limpiarla o moverla. |
| Legacy `Gestion_correspondencia/Class_gestion_correspondencia.vb:65` | Impide reasignar un trámite con fecha de respuesta. | El reenvío no debe borrar la fecha para habilitar una operación logística. |
| Legacy `radicador/ClassRaConsultaRadicados.vb:2599` | Impide cambiar peticionario cuando ya hay respuesta. | Corregir dirección/correo de un nuevo envío no significa cambiar la identidad del peticionario. |
| Legacy `Publico/Classdescargapublico.vb:21` | Rechaza descarga pública si no hay fecha de respuesta. | No convertir la recepción de un comprobante o el cierre batch en el evento que accidentalmente publica el documento. Verificar además la autorización del canal público al migrarlo. |
| Legacy `Gestion/FormGaHistorialRespuesta.aspx.vb:99` | Envía filtros de fecha de respuesta al historial. | Preservar fechas y semántica para no desplazar registros entre periodos por reenvíos. |
| Legacy `radicador/ClassCorreo.vb:602` y otros formateadores | Incluye la fecha de respuesta en contenido de notificación. | Usar la fecha formalizada, conservando aparte fecha de cada envío. |
| Moderno `WorkflowManagedDestinationRepository.cs:152` | Lee fecha/estado para evaluación de respuesta. | Mantener compatibilidad del resumen y no confundir devolución con pérdida de formalización. |
| Moderno ContextoHistorico Backfill/Incremental | Filtra FECHA_RESPUETA y lee estado/fecha como fuente. | Incorporar constancias sin reescribir el hecho histórico de respuesta; contrastar actualizaciones incrementales. |

La búsqueda adicional identifica también referencias en solicitudes de aprobación y documentos compartidos: sus campos TIEMPO_RESPUESTA_APROBACION/TIEMPO_RESPUESTA_SOLICITUD corresponden a otro proceso y no deben tratarse como el tiempo general de contestación. Este inventario cubre consumidores directos identificados por nombres físicos en los repos inspeccionados; no demuestra equivalencia de todos los reportes externos ni de SQL construido dinámicamente.

### Calendario: reutilización y diferencia que debe probarse

`ClassGestionFechas.vb:422` suma sábados/domingos y fechas activas de REA_001_FERIADOS consultadas con BETWEEN inclusivo. No se observa deduplicación de un feriado que coincida con fin de semana en esas dos funciones; ese caso puede descontarse dos veces. Es un riesgo inferido del algoritmo, no una prueba de que la base contenga esa configuración.

El backend moderno ya tiene `ListaDiasFeriadosTramiteRepository` y `FechaLimiteRespuestaService`: usa HashSet de fechas y excluye fines de semana antes de comprobar festivos. Calcula fecha límite sumando días hábiles; no es automáticamente una API de duración transcurrida. Reutilizar la fuente de calendario y definir una función de duración consistente, con pruebas de límites, festivos en fin de semana, horas y fechas iguales. No copiar el doble descuento legacy ni afirmar que ambas funciones son intercambiables.

### Relaciones auxiliares y lógica de base de datos

Se amplió la búsqueda a information_schema.TRIGGERS, ROUTINES y VIEWS en `docuarchi`, por las tablas ra_respuesta_radicado/ra_guia_interna y por radicado_guia en el caso de triggers. La consulta no devolvió coincidencias visibles para el usuario de conexión. No implica inexistencia en otros esquemas, ni visibilidad de definiciones sobre las que no tenga permisos.

El código `Class_digitalizacion_guia.vb` arma metadatos documentales de gabinete, expediente, serie/subserie y tipología para almacenar constancias. Esta ruta confirma que la evidencia documental de una guía es una preocupación distinta de la relación entre intentos de despacho. No se encontró en ese recorrido inspeccionado una cadena estructurada de despacho original y reenvíos.

### Diseño focal recomendado con la evidencia disponible

1. Mantener el número saliente y el documento formalizado como hechos distintos; guardar una operación durable con sus etapas para recuperar sin duplicar consecutivo, firma o incorporación.
2. Conservar fecha de formalización, cierre Workflow, despacho y recepción por separado. No afirmar que todos los tiempos se detienen por actualizar solo una de ellas.
3. Reutilizar guía y catálogos, y agregar una relación explícita de intentos de despacho con respuesta, guía, intento anterior, destino fijado para ese envío y eventos. Es una ampliación propuesta; los nombres físicos y migración no se declaran implementados. El resumen legacy puede apuntar al intento vigente sin borrar los anteriores.
4. Incorporar una política explícita de cierre delegado para centro/batch, con actor real, empresa/área, responsable y operación resueltos por servidor. Revalidar bajo bloqueo y mantener las restricciones originales para usuarios sin esa capacidad.
5. No usar la rama Enviar a gestión como atajo de cierre final. No exigir el token interactivo de un usuario ausente para el batch: diseñar preparación interna confiable usando las mismas reglas, sin eludir autorización ni concurrencia.
6. Mantener constancias posteriores como documentos adicionales asociados al envío, preservando la versión formalizada y la incorporación al expediente. Evitar abrir la edición del documento definitivo como solución a evidencias tardías.

El estado 4 deja de ser un bloqueo de exploración. Los hallazgos permiten preparar el diseño técnico y los prompts focales; las pruebas de contratos, compatibilidad de reportes, permisos efectivos e integridad del historial siguen siendo condiciones de implementación y aceptación. El correo permanece diferido y no se modifican sus prompts/tickets.

## Aplicación de ERR-01 a ERR-08

Aplicabilidad actual: documentación exploratoria, sin cambios de API. Los prompts de APIs nuevas o modificaciones explícitas de contrato/errores derivados deberán aplicar [ERR-01 a ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), con enlace en los traspasos a repos hermanos. Exigir compatibilidad de consumidores, respuesta HTTP serializada, preservación de causa, sanitización, correlación y pruebas en configuración Production; registrar evidencia en `architecture-review.json.apiErrorReview`. Este contraste ni un PASS textual de prompt-review acreditan cumplimiento runtime.
## Cierre final de Gestión contrastado con el legado — aprobación 2026-10-24

El recorrido de referencia es Service_finalizar_tramite -> Classgestionrespuesta.Finalizar_tramite -> Solicita_actividad_workflow_final -> validación de respuesta y aprobaciones -> Terminar_Tarea_Workflow_Bacth. No es Auto_terminar_flujo_documental (envío a Gestión).

| Evidencia en D:/imagenesda/DocuachiNet/DocuArchiNet | Comportamiento observado |
|---|---|
| webservice/WebService_gestion_correspondencia.asmx.vb:424 | Recibe id_tarea y llama a Finalizar_tramite. |
| Gestion/Classgestionrespuesta.vb:6033 | Resuelve destino final, valida respuesta y aprobaciones pendientes, invoca motor Workflow. |
| workflow/Class_Listado_Actividades_workflow.vb:161 | SELECT Id_Actividad FROM listado_actividades_workflow WHERE actividad_final=1; ausencia bloquea, toma primera fila sin filtro de ruta ni control de ambigüedad. |
| Gestion/Classgestionrespuesta.vb:8431 | Omite obligatoriedad si usuario de Gestión es cero o no encuentra respuesta asociada a ese usuario. Es comportamiento legacy, no autorización delegada segura. |
| Gestion/Classgestionrespuesta.vb:8557 | Si respuesta obligatoria: exige RADICADO_RESPUESTA y FECHA_RESPUETA; ramas física/electrónica validan ID_IMAGEN (plantilla). |
| Gestion/Classgestionrespuesta.vb:8625 | Bloqueo por estado_envio_correo comentado. Comprobación ID_IMAGEN_RESPUESTA=0 AND RADICADO_RESPUESTA vacío no acredita por sí sola existencia del definitivo: el radicado ya se exigió antes. |
| Gestion/Classgestionrespuesta.vb:8638 | Solo confirmación: exige FECHA_RESPUETA. No exige universalmente ESTADO_RESPUESTA=2 ni empresa/guía/fecha de despacho. |
| workflow/ClassWorkflow.vb:3234,3303,3344 | Cierra estado actual con FECHA_FIN y duraciones, inserta destino final; actualiza pendiente en la rama aplicable. |

### Regla vigente para los prompts

Formalizar y persistir respuesta -> solicitar terminación autorizada -> resolver actividad final en backend -> revalidar requisitos -> ejecutar núcleo Workflow existente. Formalizar no cierra automáticamente; seguimiento de correo/entrega continúa separado sin reabrir ni cambiar FECHA_RESPUETA o FECHA_FIN.

Distinguir dos circuitos: **cierre habitual de Gestión**, compatible con el recorrido anterior, sin requisito universal de despacho ni estado 2; y **cierre delegado centro/batch**, donde se conserva la política específica aprobada de despacho físico registrado antes del cierre. El canal físico por sí solo no debe convertir todo cierre habitual en cierre delegado. La política y autorización se resuelven en servidor, nunca mediante un selector libre en React.

Las exigencias aprobadas para la nueva formalización (documento definitivo, firma cuando corresponde, expediente e incorporación) siguen vigentes; no eliminar controles por debilidades del legado ni afirmar que ya estaban implementados allí. No copiar la omisión por actor como permiso para cerrar una respuesta incompleta.

Reutilizar la resolución confiable de actividad final del motor moderno en el ámbito real; no copiar SELECT primera fila ni inventar una relación de ruta inexistente. Si falta configuración o hay ambigüedad, devolver impedimento funcional seguro. React no elige ID de actividad ni Normal/Final.

Inspeccionar WorkflowTerminationPreparationResolver, WorkflowDocumentRequirementEvaluator, TransitionRuleValidator y CompleteWorkflowTaskService para integrar la satisfacción del requisito response en Final cuando el conector lo exige. No reutilizar indiscriminadamente WorkflowManagedResponseEvaluator (envío a Gestión), cuyo estado 2/despacho y RequiresConfirmation dependiente del actor no representan la regla universal de Final. Revalidar bajo bloqueo, conservar token/version, idempotencia y efectos. No escribir estados Workflow desde el caso de uso de formalización.

Pruebas de implementación: final ausente/ambiguo; respuesta obligatoria incompleta; solo confirmación; aprobación pendiente; cierre habitual con formalización válida sin despacho, sin estado 2 y sin confirmación electrónica; circuito delegado físico sin despacho bloqueado y completo habilitado; actor autorizado/no autorizado; concurrencia manual/batch y reintento sin doble transición. Preservar consumidores de ra_respuesta_radicado con matriz escritor/lector por campo y recorrido. Esta revisión es estática, no acredita ejecución ni configuración productiva.

