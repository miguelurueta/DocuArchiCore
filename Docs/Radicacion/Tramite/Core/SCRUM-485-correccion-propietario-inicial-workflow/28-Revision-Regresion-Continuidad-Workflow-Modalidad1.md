# SCRUM-485 — Revisión de regresión de continuidad Workflow, modalidad 1

Fecha: 2026-11-03. Estado: revisión arquitectónica previa; no implementación ni certificación de ausencia de regresiones. Continúa la matriz de configuraciones de [07-Pruebas](07-Pruebas.md), con antecedentes en [marcador por modalidad](20-Correcciones-Nodo-Respuesta-Y-Marcador.md) y [carga manual con vínculo de expediente incompleto](27-E2E-Real-Expediente-Obligatorio-295.md).

## Requisito aclarado por el usuario

Radicar una sola vez y dejar disponible la tarea para continuar desde Workflow cuando TipoDocEntrante configura util_tipo_modulo_envio=1. El usuario delimitó expresamente la carga documental fuera de este SCRUM: no se implementan almacenamiento de archivos, inventario, imagen principal ni vínculo de expediente del documento en esta ampliación. React también queda fuera. La incorporación no debe exigir una nueva acción manual del usuario por una decisión de implementación del agente. El borrador de repositorio de preparación manual conservado en .tmp/scrum485-workflow no está aplicado ni aprobado como solución del recorrido.

## Alcance inspeccionado

- MiApp.Services: alta de Radicación, prevalidación de ruta, almacenamiento común y auditoría Workflow.
- MiApp.Repository: política/transacción DA, marcadores de plantilla, creación de tareas Workflow, confirmación de vínculo que exige estado DA y lectura de tarea seleccionada.
- MiApp.Models: nulabilidad de FECHA_SELECCION en EstadosTareaWorkflow.
- Legado D:/imagenesda/GestorDocumental: ClassRadicador, Class_tipo_doc_entrante, ClassListandoTareas, ClassWorkflowDigitalizacion, ClassAlmacenamiento y ClassEdtiScript.
- Bases actuales DA/WF: configuración de trámites tipo_tramite=1 y estado_tipo_documento=1, script_enlaces_workfow y valores predeterminados de estados_tarea_workflow. Consultas exclusivamente de lectura.
- Exclusiones de implementación/aceptación: carga documental y sus APIs, inventario, imagen principal, expediente del documento, ejecución del servidor externo de enlace, Windows/React E2E, envío/terminación real, despliegue, reparación de históricos y los demás trámites de la matriz pendientes. Las fuentes de almacenamiento inspeccionadas se conservan como contexto histórico; no agregan tareas a este alcance. Configurar Estado_Ejecucion=1 no demuestra que el proceso externo esté ejecutándose.

## Hallazgos contrastados

| Punto | Evidencia implementada o configurada | Implicación |
|---|---|---|
| Alta modalidad1 | RegistroRadicacionPolicyService omite Q08 para1; existe un test explícito que exige IdEstadoRadicado=0. ClassRadicador legacy también crea el estado DA solo para2/3. | No reutilizar la confirmación que exige id_estado_radicado ni crear un estado DA artificial para satisfacerla. |
| Creación inmediata | RegistrarRadicacionEntranteService.RequiereWorkflowPorTipoEnvio devuelve true solo para2. El legado separa la creación inmediata de2 del procesamiento de enlace. | Cambiar únicamente la condición a1/2 arrastraría precondiciones y efectos del recorrido2. |
| Marcador inicial | El servicio entrega estadoActividaModuloRad:1; RegistroRadicadoTareaWorkflowRepository asigna FECHA_SELECCION=fechaIni para sus consumidores actuales. El script de enlace no incluye FECHA_SELECCION ni ESTADO_ACTIVIDA_MODULO_RAD y la base define NULL y0, respectivamente. | La modalidad1 requiere una preparación propia: marcador0 y selección inicial nula, preservando la selección moderna de2. |
| Servidor legado | script_enlaces_workfow contiene7/ENLACE_COMPACTO habilitado1. Su código usa ruta9, filtra Flag_Flow=0, marca4 al reservar y1 después de crear Workflow; valida duplicidad y resuelve el radicador a Gestión/Workflow, con ramas PQR/flujo. | Conservar la intención del traspaso automático y sustituir reglas dinámicas por comportamiento backend explícito al diseñar la implementación. No copiar ruta9, propietario o SQL como constantes globales. |
| Diferencia de elegibilidad | Los38 trámites activos de modalidad1 leídos tienen flow_tipo=1; Class_tipo_doc_entrante legacy lo devuelve sin transformación y el alta lo copia a Flag_Flow. El helper nuevo también conserva ese valor. El enlace encontrado filtra0. | No está demostrado que esa configuración actual entre automáticamente al enlace. Definir y probar el estado de traspaso antes de cambiar marcadores; no poner0 a todos los registros ni migrar históricos. |

Los hallazgos de primera imagen y del documento10054/inventario23304 se conservan como antecedentes de otro cambio. El [documento27](27-E2E-Real-Expediente-Obligatorio-295.md) mantiene el registro del expediente incompleto; no se exige corregirlo ni probar una carga para completar D-26/RQ-26. No se ha creado ni asignado un nuevo ticket Jira para ese seguimiento.

## Estrategia recomendada y riesgos

Reutilizar validadores y repositorios de creación de tarea, con coordinación automática específica de modalidad1. El contrato de alta sigue registrando una sola radicación; la aceptación de esta ampliación termina al dejar disponible la tarea en Workflow con sus vínculos y configuración correctos. El diseño debe fijar cuándo y cómo se confirma ese traspaso y su recuperación antes de aplicar código. No se prescribe todavía un HostedService, una cola, una nueva tabla ni una nueva API manual: esas decisiones no se deducen únicamente del código del enlace.

| Riesgo | Severidad previa a mitigación | Control que debe probar la implementación |
|---|---|---|
| Arrastrar comportamiento de2 a1 | Alta | Sin Q08 ni idEstadoRadicado artificial; conservar íntegros2/3. |
| Crear dos tareas por concurrencia o coexistencia con el enlace legado | Alta | Unicidad por radicado/ruta, bloqueo efectivo y reintento que recupere la tarea; definir quién procesa los nuevos registros. |
| Commit WF con confirmación DA fallida | Alta | Recuperación demostrada sin otro radicado/tarea, conservar causa primaria/secundaria y no anunciar atomicidad distribuida inexistente. |
| Propietario/nodo incorrectos | Alta | Actor/radicador/destinatario separados, relación directa/inversa y habilitación; actividad/nodo de flujo reales; rama PQR e incompatibilidades explícitas. |
| Marcador o selección alterados para consumidores existentes | Alta |0/NULL en nueva tarea modalidad1; conservar1/fecha actual de2 y ausencia de tarea en3. |
| Cambio incompatible de errores | Media | ERR-01..08 sobre las fronteras afectadas, HTTP serializado Production y consumidor existente; sin migración general. |

## Verificación ejecutada y pendiente

Baseline focal ejecutada sobre los binarios existentes, sin build ni cambios productivos:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-build --no-restore --filter 'FullyQualifiedName~RegistrarRadicacionEntranteServiceTests|FullyQualifiedName~RegistrarRadicacionEntranteRepositoryTransactionTests|FullyQualifiedName~RegistroRadicacionPolicyServiceTests|FullyQualifiedName~RegistroRadicadoTareaWorkflowRepositoryTests' --logger 'trx;LogFileName=baseline-regresion-modalidad1.trx' --results-directory .tmp/scrum485-workflow/resultados
```

Resultado:175 aprobadas,0 fallidas,3 omitidas de SQL real por condiciones de entorno de esa ejecución. Los25 tests de almacenamiento/auditoría ejecutados durante la preparación anterior se conservan como antecedente fuera del alcance actual; no demuestran el traspaso nuevo ni obligan a modificar la carga en este SCRUM. No se ejecutó una nueva E2E ni se crearon/modificaron registros de negocio en esta revisión.

La implementación futura debe agregar casos modalidad1 con/sin flujo, política de respuesta y conservación de la validación de expediente del alta ya implementada; tarea existente, propietario incompatible, cuenta bloqueada, marcador0/selección inicial nula, duplicidad, carrera y fallos de DA/WF. Debe repetir la regresión de2/3 y contrastar una nueva alta real y su traspaso contra legado con entradas iguales. La E2E de este alcance termina verificando disponibilidad de la tarea, sin subir archivos, enviarla a pendiente ni cerrarla. Aplican LEG-01..08 y DOC-01..08 local, además de ERR-01..08 donde corresponda.

Conclusión: técnicamente viable, pero aún no se acredita ausencia de regresión. El cambio requiere una rama de dominio de modalidad1; no basta ampliar un if ni reutilizar el borrador manual anterior.

Evidencias: [baseline y hallazgos históricos sanitizados](Evidencias/revision-regresion-continuidad-workflow-modalidad1-2026-11-03.json), [delimitación vigente de alcance](Evidencias/delimitacion-alcance-traspaso-workflow-2026-11-03.json) y [validación documental local del código existente](Evidencias/validacion-documental-revision-modalidad1-2026-11-03.json). El reporte histórico conserva sus hallazgos; la delimitación posterior excluye la carga. La validación estructural no acredita la nueva implementación pendiente.


Actualización RQ-26 implementada: [29 — traspaso automático modalidad1](29-Implementacion-Traspaso-Automatico-Workflow.md). Incluye contrato de fallo parcial con identidad DA, recuperación idempotente, E2E real2600456700115/tarea1102, regresión y limitaciones. Las conclusiones de la revisión previa se conservan como antecedente.
