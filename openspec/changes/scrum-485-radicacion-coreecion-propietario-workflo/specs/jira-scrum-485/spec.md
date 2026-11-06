## ADDED Requirements

Restricción vigente2026-11-05: el usuario no autoriza editar React. Esta retoma implementa y acepta el segmento backend mediante API real y DA/WF; las condiciones de interfaz se conservan pendientes de traspaso y no se declaran cumplidas por estas E2E. El contraste de configuración confirma un dominio separado: módulo funcional1/2/3/4 para `Tipo_radicacion_plantilla`, modalidad documental1/2/3/3 para los vínculos validados.

### Requirement: RQ-28 Modalidad documental canónica independiente de Interna y Externa
El sistema MUST determinar Nuevo1 sin vínculos, Anexo2 con expediente validado y sin radicados relacionados, y Relacionado3 cuando existen radicados relacionados validados, con o sin expediente. MUST conservar ambos vínculos en el caso combinado y no crear modo4. MUST mantener TipoRadicado Interna/Externa, ID de plantilla y modalidades de módulo/envío separados. MUST validar identidades y obligatoriedad antes de resolver modalidad; no degradar selecciones inválidas a Nuevo. MUST conservar el rechazo compatible de relacionado3 explícito sin referencias. La resolución canónica MUST preceder al uso de la modalidad en una configuración cuya semántica haya sido contrastada con consumidores/datos; MUST preservar transacción DA, Q04, rollback y el contrato HTTP existente.

#### Scenario: Nuevo sin relaciones
- **WHEN** el trámite permite omitir expediente y no existen expediente ni radicados relacionados
- **THEN** el formulario calcula y envía Nuevo1 y backend conserva esa modalidad sin copiar Interna/Externa

#### Scenario: Anexo con expediente
- **WHEN** existe expediente validado y no hay radicados relacionados
- **THEN** backend determina Anexo2 y conserva identidad/código canónicos; expediente obligatorio ausente, cerrado, inexistente o inválido produce rechazo sin escrituras

#### Scenario: Relacionado sin expediente
- **WHEN** hay uno o varios radicados relacionados validados y el expediente es opcional y está ausente
- **THEN** determina Relacionado3 y guarda una relación por hijo único sin alterar TipoRadicado

#### Scenario: Expediente y relacionados simultáneos
- **WHEN** se seleccionan expediente abierto y uno o varios radicados existentes y se validan todas las identidades
- **THEN** determina Relacionado3 y persiste expediente y relaciones juntos, sin descartar ninguno ni rechazar su coexistencia; falla Q04, revierte la transacción DA y no inicia Workflow posterior

#### Scenario: Interfaz derivada sin casillas
- **WHEN** se agrega, reemplaza o elimina cualquiera de las relaciones o se limpia el formulario
- **THEN** React muestra Nuevo, Anexo a expediente, Relacionado o Relacionado con expediente según la matriz, sin casillas ni selector manual de modalidad y sin modificar Interna/Externa; no restaura referencias obsoletas

#### Scenario: Aceptación verificable de la corrección
- **WHEN** se solicita aprobar RQ-28
- **THEN** exige matriz automatizada, contrato HTTP serializado/errores Production, rollback combinado, regresión de invariantes y E2E reales de las cuatro combinaciones una a una autorizadas; evidencia histórica, mapper aislado o prompt-review no acreditan estos resultados

### Requirement: RQ-01 Identidad única del actor
El alta MUST resolver al propietario inicial desde el actor Gestión autenticado, mediante la consulta canónica de identidad Workflow, contrastando la relación inversa y sin fallback al destinatario.

#### Scenario: Actor distinto del destinatario
- **WHEN** A radica para B y se necesita crear una tarea nueva
- **THEN** el propietario y la actividad proceden de A y el destinatario y responsable de respuesta permanecen B

#### Scenario: Relación ausente cruzada o ambigua
- **WHEN** falta relación, hay más de una identidad o la relación inversa no coincide
- **THEN** se rechaza antes de cualquier escritura y no se elige la primera fila

### Requirement: RQ-02 Contexto habilitado coherente
El sistema MUST comprobar cuenta habilitada y vigente, grupo habilitado, actividad existente y ruta canónica compatible antes del alta, sin inventar campos de actividad.

#### Scenario: Configuración incompatible
- **WHEN** cuenta, grupo, actividad o ruta no son utilizables o sus relaciones no coinciden
- **THEN** el alta falla de forma controlada antes de escribir y no sustituye la ruta backend

### Requirement: RQ-03 Propietario específico de flujo
El sistema MUST conservar el usuario específico cero o compatible y rechazar una configuración de otro propietario efectivo sin borrar ni sobrescribirla.

#### Scenario: Flujo prescribe otro usuario
- **WHEN** el usuario específico positivo difiere del actor Workflow
- **THEN** el alta se rechaza antes de escribir manteniendo la configuración intacta

### Requirement: RQ-04 Compatibilidad funcional
El cambio MUST preservar módulo 3 sin exigencias Workflow nuevas, tareas reutilizadas sin reasignación, contrato público, destinatario interno responsable, radicador y selección moderna inicial. MUST conservar límites DA/WF sin prometer atomicidad distribuida. La ampliación D-11/D-12 autoriza únicamente los ajustes explícitos de marcadores de alta y fechas operativas definidos en RQ-11/RQ-12; no conservar por accidente las constantes identificadas como erróneas.

#### Scenario: Modalidad sin Workflow
- **WHEN** la modalidad backend no crea tarea
- **THEN** no se consultan ni exigen identidad, cuenta ni grupo nuevos de Workflow

#### Scenario: Tarea reutilizable
- **WHEN** existe una tarea reutilizable según el recorrido actual
- **THEN** no se crea otra ni se modifica su propietario o actividad

### Requirement: RQ-05 Diagnóstico seguro compatible
Los fallos afectados MUST cumplir ERR-01..08: causa preservada, proyección controlada, correlación HTTP/logs y diagnóstico Production, conservando mensajes, códigos y HTTP de ramas ajenas.

#### Scenario: Fallo de proveedor o resultado fallido sin excepción
- **WHEN** la resolución falla con causa conocida, desconocida o resultado fallido
- **THEN** la respuesta distingue validación de dependencia, conserva causa disponible y no publica SQL, rutas, secretos ni datos personales

### Requirement: RQ-06 Evidencia de aceptación
El cambio MUST aportar pruebas con parámetros exactos A/B, autorización, HTTP Production, persistencia aislada y escenario E2E; registrar como pendientes las verificaciones bloqueadas.

#### Scenario: Entorno E2E no disponible
- **WHEN** falta una precondición del entorno real aislado
- **THEN** se registra comando y bloqueo sin declarar PASS ni resolución integral

### Requirement: RQ-07 Documentación y revisión
El cambio MUST conservar evidencia propia en Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow y ejecutar DOC/LEG localmente, sin ampliar CI ni reescribir evidencia histórica.

#### Scenario: Cierre con documentación desactualizada
- **WHEN** fuentes, diagramas, firmas o evidencia no coinciden
- **THEN** no se aprueba la publicación hasta corregirlos y verificar hashes vigentes

### Requirement: RQ-08 Activo único coordinado
El alta que crea estado DA 0 y la toma de pendientes MUST impedir otro activo para el mismo alias, radicador relacionado y plantilla mediante protección atómica en base de datos. MUST validar el estado dentro de esa protección antes de consumir consecutivos o insertar otro radicado. La consulta de React no sustituye esta garantía.

#### Scenario: Dos operaciones simultáneas
- **WHEN** concurren alta/alta, alta/toma o toma/toma para el mismo radicador y plantilla sin activo previo
- **THEN** como máximo una operación deja un activo y la otra falla de forma controlada sin crear un radicado adicional ni dejar cambios parciales

#### Scenario: Activo existente o multiplicidad histórica
- **WHEN** ya existe uno o varios registros estado 0 del mismo radicador y plantilla
- **THEN** el alta se rechaza sin nuevo consecutivo persistido, sin elegir silenciosamente un activo y sin modificar filas históricas

#### Scenario: Activo de otro contexto
- **WHEN** el activo pertenece a otro radicador o plantilla
- **THEN** su existencia no es motivo funcional para rechazar el alta de este contexto

### Requirement: RQ-09 Consecutivo definitivo en datos Workflow
La tarea nueva MUST persistir en el campo dinámico RADICADO el consecutivo generado por backend para el alta, completando el mapeo después de disponer del resultado de registro. MUST conservar la validación previa y no aceptar un consecutivo autoritativo enviado por el cliente.

#### Scenario: Alta con relaciones de plantilla a ruta
- **WHEN** el mapeo configurado relaciona Consecutivo_Rad con RADICADO y se crea una tarea
- **THEN** la fila dinámica contiene el consecutivo generado y la consulta por ese consecutivo recupera la tarea vinculada

### Requirement: RQ-10 Fuentes de la solicitud de respuesta
La solicitud de respuesta MUST guardar en DESTINATARIO el remitente externo correspondiente, conservar al destinatario interno en USUARIO_RESPONSABLE/ID_REMIT_DEST_INT y resolver TIPO_RESPUESTA_ELAB_USUARIO desde requiere_respuesta. MUST mantener al actor como propietario inicial independiente.

#### Scenario: Tres participantes distintos
- **WHEN** el actor, el remitente externo y el destinatario interno son diferentes
- **THEN** cada campo procede de su participante y el indicador de respuesta coincide con requiere_respuesta, incluidos valores 0 y 1

### Requirement: RQ-11 Marcadores de alta según etapa y modalidad
Los builders y la confirmación de vínculo MUST aplicar una matriz verificada de Flag_Flow por modalidad y consumidor. Para el caso módulo de envío 2 contrastado, MUST registrar plantilla 2 antes del vínculo, plantilla 7 después de confirmarlo y registro general inicial 0. MUST NOT extender esos valores sin comprobación a módulos 1/3 ni equipararlos con estado DA.

#### Scenario: Vínculo no confirmado
- **WHEN** la asignación o confirmación de vínculo Workflow falla
- **THEN** no se persiste el marcador de vínculo exitoso y el resultado informa el límite transaccional realmente alcanzado

### Requirement: RQ-12 Fecha operativa coherente
El alta MUST reutilizar IDateHelper existente para obtener una fecha operativa local tipada y transmitirla a sus escrituras del mismo evento, en lugar de mezclar UtcNow/Now por builder. MUST conservar los significados independientes de fecha documental, vencimiento y tiempos técnicos UTC.

#### Scenario: Operación próxima al cambio de día
- **WHEN** una alta abarca varias escrituras cerca de medianoche
- **THEN** sus fechas operativas representan el mismo instante local capturado y no sustituyen la fecha documental o el vencimiento recibidos

### Requirement: RQ-13 Vencimiento compatible de Radicación
El cálculo de vencimiento de Radicación MUST reproducir la regla de días laborales contrastada con el legado para las entradas equivalentes y feriados configurados, verificando los consumidores existentes antes del cambio compartido. MUST NOT introducir constantes de fecha ni recalcular silenciosamente el vencimiento recibido en registrar-entrante.

#### Scenario: Base dominical con un día configurado
- **WHEN** la fecha base es 2026-11-01, el trámite tiene un día y no hay feriados configurados en el intervalo
- **THEN** el endpoint existente devuelve 2026-11-03 por aplicación de la regla y la prueba distingue el resultado moderno previo 2026-11-02

### Requirement: RQ-14 Auditoría persistida completa
La auditoría de dominio del alta MUST persistir desc_op y CAMPOS conforme al esquema y formato contrastados, con su identidad y módulo correctos. MUST conservar el rollback DA aplicable y excluir el contenido de CAMPOS de logs técnicos, respuestas HTTP y evidencia publicada.

#### Scenario: Alta con solicitud de respuesta
- **WHEN** se registra correctamente la auditoría inicial
- **THEN** operación y campos quedan presentes en la fila de auditoría y las pruebas comprueban su estructura sin publicar datos documentales

### Requirement: RQ-15 Aceptación E2E ampliada posterior
La ampliación MUST ejecutar un nuevo E2E comparativo después de terminar las correcciones y sus pruebas focales, usando las bases actuales del equipo sin Docker y sin reparar filas previas. MUST declarar TipoRadicado moderno válido y diferencias intencionales de entrada. MUST mantener evidencia original como antecedente y reabrir la revisión global hasta verificar todos los cambios.

#### Scenario: Reproducción equivalente y matriz por configuración
- **WHEN** se ejecuta el nuevo caso con entradas comparables al legado
- **THEN** se contrastan registro de plantilla, general, estado DA, respuesta, auditoría, tarea, estado Workflow y datos dinámicos; se registran procedencia del binario y resultados, y las configuraciones no ejecutadas permanecen pendientes

#### Scenario: Falta un dato de negocio necesario
- **WHEN** no está elegido un TipoRadicado válido o falta resolver la aplicabilidad de un campo obligatorio
- **THEN** el caso positivo queda pendiente con motivo y no se inventan valores para declararlo aprobado

### Requirement: RQ-16 Fecha completa de auditoría compatible con consumidores
La auditoría inicial MUST guardar en HORA_REGISTRO fecha y hora completas del mismo instante operativo ya capturado, en formato yyyy-MM-dd HH:mm:ss con cultura invariante. MUST conservar DATE_TRANS y MUST NOT modificar filas históricas. Las pruebas MUST verificar la proyección directa HORA_REGISTRO AS FECHA_REGISTRO que utilizan los consumidores legacy, no solamente reconstruir una fecha desde otras columnas.

#### Scenario: Alta próxima a medianoche
- **WHEN** se registra la auditoría con el instante operativo 2026-11-01 23:59:59
- **THEN** la columna HORA_REGISTRO contiene 2026-11-01 23:59:59 y su interpretación directa conserva fecha y hora

#### Scenario: Evidencia real después de la corrección
- **WHEN** se crea una nueva alta de prueba en las bases actuales
- **THEN** el listado que proyecta directamente HORA_REGISTRO devuelve fecha y hora completas y la comparación mantiene separadas las otras diferencias y el hallazgo abierto del marcador

### Requirement: RQ-17 Marcador inicial obligatorio de Radicación
Toda tarea Workflow nueva creada como estado inicial bajo gestión de Radicación, util_tipo_modulo_envio=2 obtenido del backend, MUST persistir ESTADO_ACTIVIDA_MODULO_RAD=1, tanto con ruta como con flujo y cuando se crea al recuperar un pendiente. Mientras ese estado permanezca activo o pendiente en Radicación MUST conservar 1. La modalidad 1 gestionada por Workflow MUST conservar su tratamiento separado y marcador 0; las modalidades que no crean tareas MUST NOT adquirir creación por este cambio. La limitación actual del consumidor de terminación MUST NOT justificar un fallback a 0 en modalidad 2. MUST conservar la selección moderna y distinguir este campo de estado DA, ESTADO_TAREA, estado de recuperación y DAT.estado_modulo_radicado. El cierre y estado siguiente conservan su tratamiento separado por terminación; la aceptación de integración MUST demostrar el envío autorizado con marcador inicial 1.

#### Scenario: Alta inicial con o sin respuesta
- **WHEN** Radicación crea una tarea Workflow inicial en modalidad 2 con configuración válida, requiera respuesta o no
- **THEN** el marcador inicial es 1 y no depende de requiere_respuesta ni activo_modulo_respuesta

#### Scenario: Pendiente y compatibilidad de terminación
- **WHEN** el documento permanece pendiente en Radicación o posteriormente se prepara su envío inicial autorizado
- **THEN** el estado inicial conserva 1 mientras está en Radicación y terminación debe aceptar ese contexto validado, sin cambiar el alta a cero para evitar el rechazo actual

### Requirement: RQ-18 Nodo inicial del flujo correctamente identificado
El alta y la creación de tarea desde un pendiente MUST transmitir IdRegistroActividadFlujoTrabajo como ID_ACTIVIDAD_FLUJO_TRABAJO. MUST conservar la actividad del grupo del actor como Id_Actividad y el usuario específico configurado de flujo. MUST rechazar un nodo inicial inválido antes de crear la tarea, conservar el cero de la ruta sin flujo y reutilizar tareas existentes sin repararlas.

#### Scenario: Nodo y actividad diferentes
- **WHEN** el flujo tiene nodo inicial 170 y actividad de grupo 91
- **THEN** el estado nuevo conserva nodo 170, actividad 91, propietario del actor y recuperación 0

### Requirement: RQ-19 Vinculación sin respuesta opcional
La confirmación DA MUST admitir cero respuestas únicamente si la configuración backend relacionada con el estado y su plantilla declara requiere_respuesta=0. MUST rechazar obligatoriedad ausente, nula o desconocida, respuestas duplicadas y vínculos cruzados. Una respuesta existente válida MUST conservar su recorrido sin consultar adicionalmente la obligatoriedad. La ausencia legítima MUST NOT omitir el vínculo de estado, la confirmación de Flag_Flow, el rollback ni la idempotencia existentes; MUST NOT crear una respuesta o auditoría artificial.

#### Scenario: Respuesta opcional ausente
- **WHEN** el trámite configurado no requiere respuesta y no existe registro de respuesta
- **THEN** se confirma el vínculo Workflow y el marcador de plantilla en la transacción DA y un reintento válido no duplica registros

#### Scenario: Respuesta obligatoria o configuración desconocida
- **WHEN** falta la respuesta y no se demuestra requiere_respuesta=0 en la configuración backend relacionada
- **THEN** se rechaza el vínculo sin persistir cambios parciales en esa transacción DA

### Requirement: RQ-20 Prioridad canónica del soporte documental
El alta MUST omitir conjuntamente la solicitud de ra_respuesta_radicado y su auditoría cuando el tipo backend tenga util_tipo_modulo_envio=3, incluso con requiere_respuesta=1. MUST conservar Q08/Q09 y el comportamiento de otras modalidades, no condicionar por ausencia temporal de tarea ni por el fallback del request, y no borrar respuestas históricas.

#### Scenario: Indicador residual en soporte
- **WHEN** el backend declara modalidad 3 y requiere_respuesta=1
- **THEN** el alta registra documento/general/estado DA sin solicitud, auditoría de solicitud ni tarea Workflow

#### Scenario: Cliente no impone soporte
- **WHEN** el backend no declara modalidad 3 y el request contiene modalidad 3
- **THEN** la excepción nueva no suprime la respuesta y se conserva el comportamiento previo del caso

### Requirement: RQ-21 Marcador documental de soporte confirmado atómicamente
La modalidad backend 3 MUST confirmar Flag_Flow=7 de la plantilla dentro de la misma transacción DA del alta. MUST conservar estado DA 0, registro general 0, modalidad 2 con plantilla 2 antes del vínculo y otras modalidades intactas. Un fallo posterior MUST revertir la preparación y el consecutivo, sin crear tarea para confirmar el marcador.

#### Scenario: Fallo después de insertar plantilla
- **WHEN** falla Q08 en un alta nueva de soporte
- **THEN** se revierten documento/general/marcador/consecutivo y no quedan solicitud ni auditoría de respuesta

### Requirement: RQ-22 Advertencia de configuración sin bloqueo funcional
La combinación backend 3 y requiere_respuesta=1 MUST emitir una advertencia técnica estructurada con correlación y contexto seguro mediante infraestructura existente. MUST conservar el éxito HTTP y sus campos, no publicar datos sensibles y no impedir el alta por una excepción exclusiva del logger. MUST preservar esa causa únicamente en contexto interno cuando esté disponible.

#### Scenario: Proveedor de logging no disponible
- **WHEN** el logger lanza una excepción al registrar la advertencia auxiliar
- **THEN** el alta sigue su validación/persistencia normal sin exponer esa excepción al cliente

### Requirement: RQ-23 Evidencia actual de soporte sin respuesta
La actualización MUST ejecutar pruebas de la implementación real, compatibilidad HTTP Production y E2E real con la base de prueba actual, conservando evidencias previas. MUST distinguir los registros de respuesta indebidos del legado de la regla de negocio y mantener explícitos infraestructura bloqueada, perfiles no ejecutados y dependencia de terminación Workflow en SCRUM-487.

#### Scenario: Comparación con referencia 0110
- **WHEN** se crea el nuevo soporte con entrada equivalente al legacy 2600456700110
- **THEN** se verifica plantilla 7, estado DA, cero respuesta/auditoría/tareas y datos documentales equivalentes; no se repara la referencia para igualar los conteos

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-485.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-485

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Legibilidad de metodos afectados
Los metodos C# nuevos o modificados MUST cumplir LEG-01..08 de Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md: nombres descriptivos en espanol, XML util y revision semantica con evidencia vigente; incluir la norma en traspasos a repos hermanos.

#### Scenario: Validacion previa a publicacion
- **WHEN** se revisa la implementacion para publicar
- **THEN** se valida codigo afectado y codeReadabilityReview por miembro/hash, sin aprobar significado solo por etiquetas XML ni renombrar codigo historico intacto

### Requirement: Validacion documental local al cierre
El cierre MUST aplicar DOC-01..08 de Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md contra codigo, diagramas requeridos, inventario y casos de uso existentes, conservando CI sin tareas nuevas.

#### Scenario: Documentacion incompleta antes de publicar
- **WHEN** falta un diagrama, simbolo, firma, inventario o evidencia local vigente
- **THEN** corregir la documentacion y ejecutar el control local antes de publicar; no declarar fidelidad completa solo por correspondencia estructural


### Requirement: RQ-24 Fixture disponible para revisión documental conjunta
La prueba conjunta de soporte MUST conservar el nuevo registro asignado en estado 0 y MUST NOT enviar a pendiente ni ejecutar cierre por defecto. Pendiente 1 solo corresponde a un ejercicio explícitamente solicitado. El cierre MUST requerir una solicitud posterior explícita; el arnés de cierre MUST rechazar sin llamadas API si falta su habilitación. MUST conservar evidencia histórica y no afirmar recuperación del 0112 sin ejecutarla.

#### Scenario: Registro preparado para agregar documentos
- **WHEN** termina la comparación de alta sin solicitud explícita de cierre
- **THEN** conserva estado 0, no llama a pendiente ni cierre y deja el fixture asignado para agregar documentos

#### Scenario: Arnés de cierre sin habilitación
- **WHEN** se invoca la continuación sin ambas banderas de cierre
- **THEN** rechaza antes de consultar o modificar registros


### Requirement: RQ-25 Expediente relacionado obligatorio y confiable
El POST de alta MUST exigir ID positivo si el trámite backend tiene obliga_exp_radicado=1. MUST conservar ausencia opcional en otros casos. Una selección informada MUST existir en el alias DA autenticado y tener EstadoExpediente=1; su ID/código devueltos MUST ser coherentes. MUST persistir el código resuelto en servidor y rechazar antes de escrituras los fallos de validación/lectura, conservando causa segura y contrato HTTP existente.

#### Scenario: Trámite exige expediente y la selección falta
- **WHEN** obliga_exp_radicado=1 y no se informa una identidad válida
- **THEN** retorna error específico correlacionado sin alta, Workflow ni incremento de consecutivo

#### Scenario: Expediente opcional informado
- **WHEN** se proporciona ID positivo, aunque el expediente sea opcional
- **THEN** consulta existencia/estado y usa código canónico; rechaza inexistente o inactivo sin persistir

#### Scenario: Expediente opcional ausente
- **WHEN** el trámite no exige expediente y no hay selección informada
- **THEN** conserva el recorrido anterior sin consultar un expediente ni cambiar la obligatoriedad de otros campos

#### Scenario: Falla la consulta
- **WHEN** la dependencia lanza o retorna fallo con o sin causa
- **THEN** retorna fallo controlado en Production con contexto seguro y RequestId igual al log, sin SQL ni secretos y sin escrituras

### Requirement: RQ-26 Continuidad backend de modalidad Workflow
El sistema MUST permitir radicar una sola vez con util_tipo_modulo_envio=1 y dejar disponible la tarea para continuar desde Workflow, conservando el traspaso automático como responsabilidad backend y sin imponer una incorporación manual nueva al usuario. MUST conservar los recorridos2/3 y resolver tarea, ruta, propietario, gabinete asociado, selección y políticas desde datos backend. MUST definir la elegibilidad y recuperación del traspaso antes de implementar escrituras; no tratar una etiqueta o Flag_Flow ambiguo como prueba de vínculo completo. La carga documental, sus APIs, inventario y actualización de primera imagen quedan explícitamente fuera de RQ-26 y de esta ampliación de SCRUM-485.

#### Scenario: Modalidad1 sin estado de gestión en Radicación
- **WHEN** el trámite backend corresponde a modalidad1
- **THEN** no inventa idEstadoRadicado ni usa la confirmación de modalidad2 para satisfacer una precondición inexistente

#### Scenario: Preparación de la tarea para operar desde Workflow
- **WHEN** se confirma el traspaso automático de un radicado elegible
- **THEN** la tarea es única, usa propietario/actividad/ruta y nodo validados y conserva marcador de Radicación0 y selección inicial nula; la selección moderna de modalidad2 permanece igual

#### Scenario: Límite de la aceptación
- **WHEN** la tarea queda disponible en Workflow después del traspaso
- **THEN** termina la aceptación de esta ampliación sin cargar archivos, escribir inventario documental ni actualizar una imagen por carga; esas operaciones pertenecen a otro cambio

#### Scenario: Fallo o ejecución concurrente del traspaso
- **WHEN** falla una confirmación DA/WF o se repite la operación concurrentemente
- **THEN** recupera o rechaza de forma diagnosticada sin otro radicado, tarea duplicada ni propietario cruzado, y no declara atomicidad distribuida no implementada

### Requirement: RQ-27 Radicación relacionada con referencias canónicas y aceptación real
El sistema MUST completar la radicación relacionada mediante el POST existente y su etapa transaccional Q04. MUST generar un nuevo radicado padre con consecutivo completo, resolver uno o varios radicados hijos existentes en el alias DA autenticado y guardar una relación por hijo único con las seis columnas coherentes de ra_entr_relacion_radicados. MUST conservar compatibilidad con selección por consecutivo sin nuevos IDs obligatorios, rechazar identidades positivas cruzadas y diferenciar relacionado3 de interna/externa y de las modalidades backend1/2/3. La regla compatible de normalización y consulta de configuración MUST quedar resuelta en29.1 antes de implementar. Esta incorporación registra trabajo pendiente y MUST NOT presentarse como código ya implementado.

#### Scenario: Selección válida por consecutivo
- **WHEN** se registra relacionado con referencias existentes y los IDs hijos no vienen informados
- **THEN** el backend consulta y completa identidades reales antes de consumir consecutivos, conserva los documentos de referencia y persiste el consecutivo completo del nuevo padre en la misma transacción DA

#### Scenario: Referencia inexistente, ambigua o cruzada
- **WHEN** una selección no existe, no es única o sus IDs positivos corresponden a otro documento
- **THEN** rechaza con error controlado y diagnóstico seguro correlacionado en Production, sin escrituras ni consumo de consecutivo y sin corregir silenciosamente la identidad informada

#### Scenario: Modalidad y referencias repetidas
- **WHEN** se recibe relacionado3 sin referencias válidas o varias selecciones del mismo hijo
- **THEN** rechaza la ausencia de selección y normaliza repetidos a un vínculo; conserva alta normal, expediente/anexo, TipoRadicado y util_tipo_modulo_envio conforme al contrato compatible resuelto en29.1

#### Scenario: Falla la escritura del vínculo
- **WHEN** falla Q04 después de preparar la fila documental
- **THEN** revierte relaciones, documento y consecutivos de esa transacción DA y no inicia la creación Workflow posterior; conserva causa principal y fallos secundarios separados sin declarar atomicidad distribuida

#### Scenario: E2E real y comparación con el legado
- **WHEN** se solicita aprobar la implementación de RQ-27
- **THEN** exige caso negativo por API real sin escrituras y alta positiva con autenticación/persistencia reales, contraste tabla por tabla con un caso relacionado realmente creado en el legado, referencias intactas y nuevo radicado conservado para revisión; faltan resultado real, referencia o confirmación manual, la aceptación correspondiente permanece pendiente

#### Scenario: Conservación de recorridos aceptados
- **WHEN** se ejecuta la regresión después del cambio
- **THEN** nuevo, expediente obligatorio/opcional y modalidades Workflow/Radicación/soporte conservan propietario, fechas, respuesta, exclusión de activo y marcadores/selección; no se modifican0114/documento10054 ni0115/tarea1102 para fabricar la prueba
