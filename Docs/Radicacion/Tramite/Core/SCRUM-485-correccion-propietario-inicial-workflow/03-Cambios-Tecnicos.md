# Cambios técnicos — SCRUM-485

Actualización vigente de expediente relacionado: el alta exige selección si obliga_exp_radicado=1, valida cualquier ID informado y persiste el código resuelto desde DA. Conserva ausencia opcional, cero dinámico, modos de envío y contrato HTTP. Resultado final: 304 focales y 24 SQL local aprobadas; API completa con login real valida cinco rechazos sin altas ni cambios del0113. LEG68 y DOC447 símbolos/cuatro diagramas/ocho casos. [Detalle, evidencia y límites](26-Expediente-Relacionado-Obligatorio-Y-Validado.md).

Las ejecuciones anteriores se conservan como antecedentes de sus respectivas fuentes y alcances.


Actualización vigente de soporte documental, 2026-11-03: modalidad backend 3 omite solicitud y auditoría de respuesta, confirma plantilla 7 atómicamente y emite advertencia no bloqueante si requiere_respuesta=1. Código probado con 234 focales y 22 MySQL local; cinco omisiones de entorno explícitas. E2E 2600456700112 comparada con 0110: alta, pendiente, toma, política, cierre y replay, estado final 2 sin tarea ni respuesta. La política se habilitó solo en el proceso temporal de prueba. Inventario: 380 símbolos/17 archivos, cuatro diagramas/siete casos; LEG: 63 miembros. [Detalle, comandos, evidencias y límites](24-Implementacion-Soporte-Sin-Solicitud-Respuesta.md).

Los resultados anteriores que siguen son antecedentes de sus respectivas ejecuciones; no sustituyen esta validación vigente.


Actualización vigente 2026-11-03: nodo inicial corregido en alta y pendientes; respuesta opcional validada desde backend; marcador 1 limitado a gestión de Radicación, modalidad 2. Resultado: 212 focales, 18 MySQL local y 21 comprobaciones E2E reales aprobadas; radicado nuevo 2600466700107, tarea 1098. Inventario: 371 símbolos; LEG: 60 miembros. [Detalle, evidencia y límites](20-Correcciones-Nodo-Respuesta-Y-Marcador.md). SCRUM-487 y la matriz restante conservan la aceptación integral pendiente. Las ejecuciones anteriores que siguen abajo son antecedentes, no la verificación de esta retoma.


| Repo | Archivo relativo | Cambio |
|---|---|---|
| MiApp.Services | Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs | Reutiliza actor Gestión; consulta canónica por Gestión con unicidad y relaciones coherentes; valida cuenta y contexto antes del alta; correlaciona fallos focales |
| MiApp.Services | Service/Radicacion/Tramite/Errors/PropietarioInicialRadicacionErrors.cs | Catálogo controlado y respuesta compatible de los errores nuevos; reutiliza WorkflowTerminationDiagnostics para cadenas de causa tipadas |
| MiApp.Repository | Repositorio/Workflow/Grupo/GruposWorkflowR.cs | Nueva lectura de grupo habilitado con actividad de la misma ruta y ruta habilitada; causa de proveedor en DatabaseOperationDiagnostics |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests/Radicacion/Tramite | Pruebas del servicio, HTTP Production y MySQL aislado |

No se cambian DTOs, esquemas productivos, controller, registros DI ni repositorio de INSERT de tareas. `IWorkflowPreviewIdentityRepository` e `IHttpContextAccessor` ya se registran en la composición existente. Se añaden al constructor como dependencias opcionales para conservar consumidores de construcción manual; si se requiere Workflow y falta la dependencia de identidad, la preparación falla explícitamente.

Consulta nueva: grupo por ID y ruta, `Estado_Grupo=1`, `Estado_Ruta=1`, y actividad relacionada cuya ruta coincide. No hay columna de habilitación de actividad en el modelo revisado; no se inventa. Se usa `Limit=2` y se rechaza cardinalidad ambigua. Las otras consultas del repositorio no cambian.

La consulta canónica de identidad existente usa `Relacion_Gestion` con límite 2. La cuenta se obtiene por su ID con el repositorio existente y diagnóstico en memoria. Se contrastan los IDs y las relaciones de cuenta/grupo/ruta; la vigencia mantiene la comparación por fecha local de la regla de acceso.

## Ampliación implementada — 2026-11-02

Los catorce archivos modificados y sus hashes finales figuran en Evidencias/verificacion-fuentes-finales-2026-11-02.json. La documentación estructural incluye también los dos archivos del propietario inicial intactos: 16 archivos y 370 símbolos. No se modificaron endpoints, DTOs públicos, modelos de tabla, esquemas, registros DI ni el INSERT Workflow existente.

| Área | Implementación actual |
|---|---|
| Exclusión de activo | Alta: bloqueo Q01 de consecutivo, después plantilla y consulta actual de activo; Q02 incrementa solo tras validar. Toma: plantilla/activo y UPDATE bajo ReadCommitted. Mismo límite DA del INSERT/activación. |
| Consecutivo dinámico | Relaciones canónicas Consecutivo_Rad y Fecha_Radicado reciben el consecutivo ya generado y el instante capturado antes de crear la tarea. |
| Solicitud de respuesta | DESTINATARIO procede de Remitente.Nombre; USUARIO_RESPONSABLE e ID_REMIT_DEST_INT conservan destinatario interno; TIPO_RESPUESTA_ELAB_USUARIO usa requiere_respuesta. |
| Auditoría | Q07 reconoce desc_op y CAMPOS; construye el texto de dominio con consecutivo, fecha y plantilla. Sin columnas compatibles falla y revierte DA. |
| Diagnóstico | Capacidades internas compatibles para alta y vínculo; la firma anterior conserva AppResponses fallido. Creación Workflow usa la sobrecarga diagnóstica ya existente. |
| Constructores | Se conservan los anteriores; la sobrecarga de alta recibe IDateHelper registrado y la de toma recibe la fábrica DA para escritura protegida. |

| Modalidad backend | Plantilla inicial | Registro general | Confirmación de vínculo |
|---|---|---|---|
| 1 | flow_tipo configurado | 0 | No se fuerza tarea ni marcador 7 |
| 2 | 2 | 0 | Cambia 2 a 7 solo al confirmar vínculo DA del alta nueva |
| 3 | 2 | 0 | No se fuerza Workflow ni se borra el vínculo nulo al tomar |

Q06/Q07/Q08/Q09 siguen sujetos a la política existente. Esta matriz no cambia estado DA a 2 ni elimina precondiciones de terminación. Los estados y marcadores Workflow mantienen sus significados independientes.

| Escritura afectada | Representación del mismo instante |
|---|---|
| Plantilla Fecha_Radicado | DateTime local capturado una vez mediante DateHelper.FormateaFechaAsync().FechaDateTIME |
| Estado DA fecha_registro | Local; candidato fecha_registro_utc convertido con ToUniversalTime |
| Respuesta fecha_registro | Local; candidato fecha_registro_utc convertido con ToUniversalTime |
| Auditoría DATE_TRANS/fecha_operacion | Local; candidato fecha_operacion_utc convertido con ToUniversalTime |
| Workflow InicioTareas.Fecha_Ini_Workflow, estado FECHA_INICIO/FECHA_SELECCION | Argumento fechaIni del repositorio existente recibe el instante capturado; selección moderna se conserva |
| Relación dinámica de Fecha_Radicado | Texto yyyy-MM-dd HH:mm:ss del instante capturado |

Fecha_Documento y FECHALIMITERESPUESTA recibidas no se sustituyen por este instante. Los respaldos históricos de entradas ausentes no se migran globalmente. Las columnas candidatas se seleccionan contra el esquema disponible; la E2E debe verificar cuáles se usan realmente en las tablas de negocio.

Vencimiento: ClassRadicador.vb, DateAgregarLaborales, líneas 16704 y siguientes, normaliza sábado/domingo antes de recorrer los días. El servicio moderno normalizaba únicamente al avanzar, produciendo lunes para domingo más un día. Ahora normaliza la base antes de contar. El consumidor backend localizado es TramiteController.SolicitaFechaLimiteRespuesta; React fechaLimiteRespuesta.service.ts envía idTipoTramite y fechaBase opcional. No hay cambio de ruta ni DTO y el POST no recalcula la fecha elegida.

| Base / días / feriados configurados | Resultado moderno probado | Contraste legacy |
|---|---|---|
| Domingo 2026-11-01 / 1 / ninguno | 2026-11-03 | Normalización dominical constatada en código y referencia 0100 |
| Domingo 2026-11-01 / 1 / 2026-11-02 | 2026-11-04 | No se afirma reproducción de este caso en UI legacy |
| Lunes 2026-11-02 / 1 / ninguno | 2026-11-03 | Conserva base laboral |
| 2026-12-31 / 1 / 2027-01-01 | 2027-01-04 | Legacy no ejecutado para este caso |
| Cualquier base / 0 | success true, Sin resultados, data nula | Se conserva el contrato moderno; no se imita un resultado legacy no verificado |


Retoma D-16/RQ-16: ConstruirAuditoriaInicialRespuesta conserva HORA_REGISTRO como texto compatible, pero ahora escribe yyyy-MM-dd HH:mm:ss del mismo instante operativo con cultura invariante. El método y su interfaz mantienen firmas. Detalle y pruebas en 15-Correccion-Fecha-Auditoria-Legacy.md; el marcador sigue en su dependencia separada 16-Dependencia-Marcador-Con-Terminacion.md.


Actualización RQ-26 implementada: [29 — traspaso automático modalidad1](29-Implementacion-Traspaso-Automatico-Workflow.md). Incluye contrato de fallo parcial con identidad DA, recuperación idempotente, E2E real2600456700115/tarea1102, regresión y limitaciones. Las conclusiones de la revisión previa se conservan como antecedente.
