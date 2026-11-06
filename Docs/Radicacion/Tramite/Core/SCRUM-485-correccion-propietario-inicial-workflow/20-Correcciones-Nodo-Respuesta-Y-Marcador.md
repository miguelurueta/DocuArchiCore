# SCRUM-485 — Nodo inicial, respuesta opcional y marcador por modalidad

Fecha: 2026-11-03. Correcciones implementadas en tres archivos productivos de MiApp.Services y MiApp.Repository. Continúa el alcance propio de SCRUM-485, con antecedentes en [comparación confirmada](18-Comparacion-Confirmada-Legacy-0106-Vs-E2E-0105.md) y [revisión previa de regresión](19-Revision-Regresion-Correcciones-Flujo-Y-Respuesta.md). Las capturas e intentos anteriores permanecen como evidencia histórica.

| Función | Archivo relativo y repositorio | Cambio y límites |
|---|---|---|
| RegistrarTareaWorkflowInternaAsync | MiApp.Services: Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs | Transmite IdRegistroActividadFlujoTrabajo como nodo inicial. Conserva actividad del grupo, propietario del actor y usuario específico de flujo. La creación está restringida por el servicio a util_tipo_modulo_envio=2 y recibe marcador 1, indicador de respuesta configurado y recuperación 0 mediante argumentos nombrados. |
| ObtieneOTomaTareaWorkflow | MiApp.Services: Service/Radicacion/Tramite/TomarRadicadoPendienteService.cs | Conserva el retorno inmediato de una tarea existente. Al crear, exige nodo y actividad positivos y transmite el nodo registrado. El marcador es 1 exclusivamente en modalidad 2; conserva 0 para modalidad Workflow. El nombre público se conserva por compatibilidad del contrato ITomarRadicadoPendienteWorkflowProvisioner, con XML y excepción LEG documentada por miembro. |
| ConfirmarVinculoWorkflowRadicacionAsync | MiApp.Repository: Repositorio/Radicador/PlantillaRadicado/RaRadEstadosModuloRadicacionR.cs | Conserva bloqueos, transacción DA, rechazo de duplicados/cruces, actualizaciones condicionales y reintento. Si no hay respuesta consulta la obligatoriedad backend; no accede a un elemento inexistente. Estado y Flag_Flow se confirman aunque no exista respuesta opcional. |
| PermiteVinculoSinRespuestaAsync | Mismo archivo de MiApp.Repository | Nueva consulta parametrizada por estado y relación de trámite/plantilla. Autoriza solo requiere_respuesta=0 explícito. Ausencia, nulo, valores desconocidos o consulta fallida no autorizan. No añade joins al bloqueo FOR UPDATE existente. |

## Política contrastada con el legado

La configuración relevante es tipo_doc_entrante.util_tipo_modulo_envio. El legado la consulta en Class_tipo_doc_entrante.Solicita_tipo_modulo_soporte_documental_envio y la rama de ClassRadicador.Registra_Radicacion_entrante crea la tarea inmediata solo con valor 2, entregando marcador 1. La creación desde pendientes en Class_ra_rad_estados_modulo_radicacion.Asignar_radicado también exige modalidad 2 y entrega 1.

El marcador identifica gestión en Radicación: no equivale a DAT.estado_modulo_radicado, estado DA, estado de recuperación ni Flag_Flow. La modalidad 1 de gestión Workflow conserva su recorrido separado; no se generaliza 1 a toda tarea originada documentalmente en Radicación. No se declara validado de extremo a extremo el recorrido legacy de modalidad 1.

La precisión del usuario queda incorporada a D-17/RQ-17. D-18/RQ-18 y D-19/RQ-19 identifican nodo y respuesta opcional. No se modificaron endpoints, DTOs públicos, modelos, esquemas, DI ni lógica de terminación. No se repararon las filas de 0105 ni otros documentos históricos.

## Pruebas ejecutadas

La compilación de tests y proyectos consumidores terminó con cero errores; conserva advertencias de dependencias/nullabilidad existentes, registradas en el log local. Las pruebas nuevas reproducían los fallos antes del parche: 13 fallos focales y una omisión Docker en esa ejecución, y 1 fallo de 17 pruebas MySQL. Dos expectativas históricas adicionales confundían actividad con nodo y se corrigieron explícitamente; el resultado intermedio no se presenta como aprobación.

Resultado final: **212 pruebas focales aprobadas**, sin fallos ni omisiones en la selección final; **18 pruebas MySQL local aprobadas**, sin Docker. Se verifica ausencia opcional y reintento, respuesta obligatoria/nula/desconocida, configuración ausente/de otra plantilla, duplicidad/cruce, respuesta válida sin consulta adicional y rollback con marcador incompatible. Un fallo SQL real al consultar obligatoriedad conserva MySqlException internamente, devuelve el fallo compatible sin exponer la columna y revierte el vínculo. Se conservan pruebas HTTP serializadas en Production de causa, sanitización, compatibilidad y correlación; las dependencias de persistencia de esas pruebas HTTP están dobladas explícitamente. La persistencia SQL se contrasta por separado con los fixtures MySQL reales y la E2E.

El control LEG -Verify revisa **60 miembros** con fuentes vigentes. La validación DOC local se registra en su evidencia final; acredita correspondencia estructural, no fidelidad completa de comportamiento ni cobertura de todos los trámites.

## E2E real comparada con legado

Comando ejecutado desde DocuArchiCore:

```powershell
node Tools/e2e-agent/run-scrum485-flow-corrected.cjs --live --current-test-db
```

Se usaron la API completa en Production, autenticación real y las bases DA/WF actuales del equipo. La primera ejecución no superó el arranque por acceso denegado del proveedor EventLog de Windows y no envió altas. La repetición fuera del aislamiento terminó correctamente; no fue necesario modificar la configuración productiva de logging.

| Dato | Resultado comprobado |
|---|---|
| Referencia confirmada por el usuario | Legacy 2600466700106, tarea 1097 |
| Alta moderna conservada | 2600466700107, id_Radicado 1000 |
| Estado DA / tarea Workflow | 281 / 1098 |
| HTTP de registro / consulta de conectores | 200 / 200 |
| Comprobaciones funcionales | 21 aprobadas, 0 fallidas |
| Trámite / flujo / nodo / actividad | 298 / 22 / 170 / 91 |
| Propietario Workflow / marcador / recuperación | 137 / 1 / 0 |
| Respuesta y auditoría de respuesta | Ausentes legítimamente: requiere_respuesta=0 |
| Vínculo y plantilla | Estado DA vinculado a 1098, estado 0 y Flag_Flow=7 |
| Referencia legacy | Hash de los ocho grupos idéntico antes y después |

La entrada se construyó desde la captura actual de 0106 para comparar fecha documental, vencimiento, folios, destinatario, área y demás campos equivalentes. Se declararon dos diferencias modernas de entrada: TipoRadicado obligatorio y PLACA exigida por la configuración dinámica actual, reutilizada del fixture previo e independiente de interna/externa. La selección inicial moderna se conserva; los nuevos identificadores y fechas del evento se distinguen de errores. Se contrastaron ocho grupos de tablas y 100 columnas presentes, sin diferencias pendientes de clasificación en este caso.

El alta 0107 queda activa, identificada y conservada para revisión del usuario. Repetir la creación no es necesario: el arnés rechaza otro activo del mismo contexto y no modifica filas ajenas. No se ejecutó el POST de terminación.

## Pendientes y entrega entre repositorios

SCRUM-487 contiene el Prompt 18 y sigue separado: debe habilitar el envío inicial autorizado con marcador 1. Un preview HTTP 200 no prueba la aceptación del POST de terminación. La matriz completa de configuraciones tipo_tramite=1, la aceptación coordinada y la revisión integral/publicación siguen pendientes. No hay commit, publicación ni merge de estas correcciones en esta entrega.

La revisión entre repositorios aplica explícitamente [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Contrato de errores existente conservado: el helper propaga su causa al diagnóstico de confirmación, el servicio conserva el código público del vínculo y sanitiza en la frontera existente; no se crea otro contrato. Las evidencias identifican hashes de archivos de trabajo y HEAD previos, sin presentarlos como commits que incluyan el parche.
