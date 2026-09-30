## Context

- Jira issue key: SCRUM-379
- Jira summary: CONECTORES-FINALES
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-379

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 05 — Conectores finales, idempotencia y auditoría CONTEXTO Los dos motores del legado no establecen con claridad qué marca el final: el evento FINALIZAR se configura y puede compilarse, pero no es invocado directamente por los métodos de terminación analizados. El diseño nuevo elimina esa ambigüedad: la finalización es una propiedad declarativa del conector y se ejecuta sobre el motor atómico, no por ausencia de destino ni por una convención de script. Los reintentos de red, doble clic y solicitudes concurrentes deben producir una sola transición lógica. La evidencia persistida —idempotencia y auditoría— es parte de la misma unidad de consistencia, no telemetría opcional posterior. ROL ESPERADO Actúa como desarrollador senior de dominio, persistencia y concurrencia .NET 10. Implementa finalización explícita, idempotencia y auditoría sobre el motor atómico del Prompt 03 y el outbox seguro del Prompt 04, únicamente con las decisiones D-03 (semántica de finalización) y D-05 (idempotencia/auditoría) aprobadas. Inspecciona las convenciones del repositorio y no copies lógica, SQL, scripts o estados implícitos del legado. OBJETIVO Hacer que el resultado de cada terminación sea único, trazable y seguro ante reintento y concurrencia. Para un conector Final , cerrar exactamente una tarea activa, no crear tarea sucesora activa, aplicar la actualización terminal de DA si la configuración lo exige, registrar una auditoría inmutable y producir como máximo un evento final lógico a través de outbox. La reapertura no es una transición inversa ni un reintento de finalización: queda fuera de este caso de uso y debe tratarse como operación administrativa independiente, explícita y auditada. ALCANCE FUNCIONAL Extender el comando y el modelo de transición existentes con: En este corte sólo Normal y Final son resultados ejecutables. Automatico y Reasignacion son capacidades reservadas con contratos separados; no se serializan como conectores ejecutables ni se infieren desde flags técnicos. Regla de ejecución: Final cierra la tarea activa y termina la instancia/ruta conforme a D-03; no crea una sucesora activa. Normal conserva el comportamiento del Prompt 03. La variante de destino gestionado continúa siendo Normal y no habilita Automatico . BeforeFinalization puro y determinista, capaz de vetar antes de mutar. No ejecuta scripts legacy ni efectos externos. Registro de auditoría append-only de la transición con estado inicial/final, ruta efectiva, actividad, conector, usuario lógico, aliases lógicos, modo de consistencia, correlación, fecha, resultado y referencias de outbox. Registro de idempotencia persistente con alcance, hash canónico del comando, resultado y vínculo a auditoría/transición. Inserción del intent AfterFinalization en outbox dentro de la misma transacción. El dispatcher del Prompt 04 lo entrega tras commit y no revierte Workflow/DA si falla. Fuera de alcance: reabrir ordinariamente, borrar o editar auditoría, ejecutar FINALIZAR legacy, publicar eventos de forma síncrona, enviar correo, compensar manualmente una transacción fallida, permitir que el cliente escoja estado/destino/alias, o habilitar tipos automático/reasignación sin decisión posterior. RUTAS CANONICAS DEL MULTI-REPO Conservar el corte vertical existente y ubicar extensiones en: DTOs: MiApp.DTOs/DTOs/Workflow/Terminar/ . Modelos de transición, auditoría e idempotencia: MiApp.Models/Models/Workflow/Terminar/ . Servicios de dominio: MiApp.Services/Service/Workflow/Terminar/ . Repositorios y migraciones permitidas: MiApp.Repository/Repositorio/Workflow/Terminar/ . Pruebas focales: proyecto de pruebas existente, por ejemplo tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/ . La estructura multi-repo sigue las plantillas MiApp.DTOs/DTOs/<Dominio>/<Componente>/ , MiApp.Models/Models/<Dominio>/<Componente>/ , MiApp.Services/Service/<Dominio>/<Componente>/ y MiApp.Repository/Repositorio/<Dominio>/<Componente>/ ; aquí se materializan como Workflow/Terminar . No crear proyectos, tablas genéricas o una segunda ruta de terminación paralela. RESTRICCIONES CRITICAS Usar .NET 10, C#, async/await y propagar CancellationToken hasta operaciones de persistencia. Reutilizar la unidad de trabajo elegible del Prompt 03: una única conexión y transacción para cierre de tarea, DA terminal cuando aplique, auditoría, idempotencia e intent de outbox. Si AtomicRequired no es elegible, rechazar antes de escribir conforme a WORKFLOW_ATOMICITY_UNAVAILABLE . Cada mutación debe validar estado/token esperado y filas afectadas. Cero o más filas de las esperadas implica rollback y conflicto controlado. La idempotency key se asocia como mínimo a tenant/alias lógico, usuario efectivo, operación, tarea e identificador de key; guarda además un hash canónico del comando autorizado. No registrar tokens ni datos sensibles en el hash o auditoría. Misma key y mismo comando confirmado: devolver el resultado persistido; misma key con hash distinto: conflicto; key distinta sobre tarea ya finalizada/modificada: conflicto. No crear una segunda auditoría, sucesora, actualización DA u outbox. Si dos solicitudes compiten, la restricción única de idempotencia y el control condicional de tarea determinan una sola ganadora. La perdedora recupera el resultado idempotente o recibe conflicto controlado. BeforeFinalization sólo puede validar/vetar y no genera outbox, correo, integración o escritura. AfterFinalization se registra como intent antes de commit y se ejecuta únicamente por el worker posterior. No usar WebForms, Session , HttpContext.Current , DataTable , dynamic , VBCodeProvider , scripts legacy, SQL concatenado, datos no confiables del cliente ni reglas codificadas por ruta. Todas las consultas usan parámetros y metadatos de servidor confiables. No construir sentencias con valores externos. Auditoría e idempotencia son inmutables tras confirmación, excepto estados técnicos de ejecución establecidos por flujos explícitos y auditables; no hay update destructivo de la evidencia de negocio. CONTRATO HTTP Y OPENAPI No crear una ruta paralela de finalización. Este prompt extiende el mismo comando del Prompt 03: POST /api/workflow/tareas/{idTarea}/terminaciones El request conserva exactamente el contrato de escritura existente: body con idConector , tokenVersion opaco y sólo datos funcionales permitidos por ConnectorRuleSet ; header obligatorio Idempotency-Key . Para un conector Final , el servidor vuelve a resolver tarea, autorización, conector, reglas y token antes de mutar. El cliente no envía ni decide estado final, destino, ruta, alias, actividad, modo de consistencia, flags ni configuración de outbox. El response exitoso usa AppResponses<WorkflowTransitionResult> y distingue el final de forma explícita. Como mínimo contiene el identificador de tarea cerrada, tipo: "Final" , tareaSucesora: null , el estado terminal seguro de instancia/ruta, el estado de sincronización DA que sea seguro exponer y la referencia de auditoría/correlación disponible. No expone payload de eventos, secretos, configuraciones internas ni estado de entrega de correo. Documentar en Swagger/OpenAPI y mediante ProducesResponseType los estados 200 / 201 , 400 , 401 , 403 , 404 , 409 , 422 , 500 y 503 cuando apliquen. Los conflictos de token, idempotencia o tarea ya modificada usan el catálogo de errores del Prompt 03; un veto o regla incumplida devuelve Code , UserMessage y requestId sanitizados. DISEÑO DE PERSISTENCIA Y CONTRATOS Definir contratos pequeños, por ejemplo: IWorkflowTransitionAuditRepository para registrar y consultar auditoría por transición. IWorkflowIdempotencyRepository para reclamar/leer la key y recuperar el resultado original. IWorkflowFinalizationService o extensión explícita de ICompleteWorkflowTaskService que aplica las invariantes por TransitionKind . IWorkflowFinalizationPolicy para interpretar D-03 sin repartir condiciones por rutas. Para operaciones CRUD convencionales usar DapperCrudEngine y QueryOptions de acuerdo con los patrones del repositorio. Las operaciones de compare-and-swap, restricción única, lock, auditoría append-only e idempotencia pueden usar Dapper parametrizado en repositorios especializados; documentar por qué no son CRUD genérico. No interpolar datos de usuario en consultas. La secuencia transaccional de un Final es: validar autorización, tarea activa, conector Final, reglas y BeforeFinalization
  -> BEGIN en unidad de trabajo elegible
       reclamar/comprobar idempotency key
       verificar token/estado y cerrar tarea activa condicionalmente
       marcar finalización de instancia/ruta según D-03
       actualizar DA terminal si configuración lo exige
       insertar auditoría append-only
       insertar resultado de idempotencia
       insertar intent AfterFinalization en outbox si está configurado
     COMMIT
  -> dispatcher posterior entrega el evento una única vez lógica Todo error, cancelación, conteo inesperado o veto previo debe dejar la tarea, DA, auditoría, idempotencia y outbox sin cambios. El resultado de un Final nunca contiene una tarea sucesora activa. SEGURIDAD Y OBSERVABILIDAD Aplicar el mismo catálogo de errores y sanitización ya introducido por los Prompts 03 y 04. Los mensajes funcionales deben identificar de forma estable finalización no permitida, concurrencia, idempotencia incompatible o reapertura no soportada, sin exponer SQL, secretos, datos documentales o detalles de infraestructura. Registrar telemetría estructurada por fase/stage ( ValidateFinal , IdempotencyClaim , CloseTask , FinalizeInstance , UpdateRadicacion , Audit , Outbox , Commit , Rollback ) con requestId , usuarioId , ids no sensibles, durationMs , errorCode y metaStatus . No registrar tokens, passwords, connection strings, contenido documental, SQL sensible, cuerpo completo ni datos personales innecesarios. DOCUMENTACION TECNICA Antes de documentar, ubicar documentación existente de Workflow/Terminar y actualizar documentación existente sobre finalización, auditoría o idempotencia; si no se encuentra, solicitar ruta al usuario antes de crear documentación paralela. Mantener el cambio en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ ; para este módulo, Docs/Workflow/Terminar/Core/SCRUM-000-terminar-tarea-workflow/ . Incluir o actualizar 01-Resumen.md , 02-Cambios-Tecnicos.md , 03-Funciones.md , 04-Contratos.md , 05-Pruebas.md , 06-Observabilidad.md y 09-Riesgos-Y-Compatibilidad.md . En 03-Funciones.md , documentar cada función pública con parámetros, retorno, errores, autorización, transacción, auditoría e idempotencia. Documentar la matriz TransitionKind y, en particular, qué dato persistido marca el final según D-03; el esquema/índices únicos de idempotencia; la retención y consulta de auditoría; y la regla administrativa separada para reapertura. PRUEBAS OBLIGATORIAS Agregar pruebas unitarias y focales de repositorio/servicio/transacción con las convenciones existentes. Cubrir como mínimo: Final exitoso: una tarea cerrada, ninguna sucesora activa, final de instancia/ruta según D-03, DA terminal si aplica, una auditoría, una idempotencia y un intent de outbox. Final con regla previa o BeforeFinalization vetado: cero mutaciones y ningún evento posterior. Dos solicitudes Final concurrentes: una sola transición/auditoría/outbox; la segunda devuelve resultado idempotente o conflicto. Misma idempotency key y mismo comando: devuelve resultado original; misma key con comando distinto: conflicto; key distinta sobre tarea cerrada: conflicto. Fallo inducido después de cerrar WF y antes de auditoría/DA/outbox: rollback completo. Normal conserva sucesora única; Automatico y Reasignacion se rechazan sin mutación hasta política posterior. Reapertura por el comando ordinario: rechazo controlado y sin alterar auditoría. Restricción de base de datos/compare-and-swap e inserciones parametrizadas impiden doble resultado bajo concurrencia. Cancelación y excepción inesperada: rollback, telemetría sanitizada y cero despacho síncrono. Ejecutar dotnet build sobre los proyectos impactados y dotnet test para pruebas unit y focales/afectadas. Reportar los comandos realmente ejecutados, número de pruebas, resultados y limitaciones reproducibles. CRITERIOS DE ACEPTACION TransitionKind.Final es explícito y no depende de ausencia de destino ni de scripts legacy. Un final confirmado cierra una sola tarea activa, no crea sucesora activa y actualiza DA terminal únicamente si la configuración lo exige. Auditoría, idempotencia y outbox final se confirman o revierten con la misma transacción elegible del motor. Reintentos y concurrencia no duplican cierre, sucesora, DA, auditoría, idempotencia ni evento final lógico. Veto previo, conflicto, fallo o cancelación dejan todos los estados persistidos intactos mediante rollback. Reapertura está fuera del comando ordinario y se rechaza de forma controlada. Repositorios usan DapperCrudEngine y QueryOptions donde aplican, con consultas parametrizadas y restricciones persistidas. Documentación técnica, dotnet build y pruebas unit/focales describen y verifican el comportamiento. ENTREGABLE FINAL Entregar: Archivos creados/modificados y su responsabilidad. Contratos de finalización, auditoría e idempotencia, incluyendo claves y estados. Secuencia transaccional, índices/restricciones y política de concurrencia. Decisión D-03 materializada y riesgos abiertos de reapertura/retención. Evidencia de dotnet build y dotnet test , con cobertura ejecutada y limitaciones. Enlaces a la documentación técnica actualizada.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-379-conectores-finales.

## Approved Decisions

### D-01 — Final es un resultado explicito de la transicion

`WorkflowTransitionOperation.Final` es un resultado ejecutable distinto de
`Normal`. No se infiere por ausencia de destino, por nombre de actividad, por
un script `FINALIZAR` ni por falta de conectores salientes.

### D-02 — La marca final pertenece a la actividad de la ruta

La fuente canonica es `listado_actividades_workflow.actividad_final = 1`,
restringida por la ruta persistida de la tarea. Debe existir exactamente una
actividad final para esa ruta. Cero coincidencias o mas de una coincidencia son
errores de configuracion controlados y no producen mutaciones.

El campo `wf_registro_actividaes_flujos_trabajo.ACTIVIDAD_FINAL` observado en
el legado no participa en la resolucion operativa: el codigo viejo lo carga y
lo copia, pero no consulta `ACTIVIDAD_FINAL = 1`. No se adopta como segunda
fuente implicita en este cambio.

### D-03 — Final conserva la identidad de la tarea

Una transicion Final cierra exactamente el estado activo actual de
`ESTADOS_TAREA_WORKFLOW` e inserta el estado final usando el mismo
`INICIO_TAREAS_WORKFLOW_ID_TAREA`. No inserta una nueva fila de tarea y no
existe una "tarea sucesora".

El identificador generado por la insercion es un identificador de estado. En
el dominio se denominara `CreatedStateId` o `FinalStateId`, segun el contexto;
no se modelara internamente como `SuccessorTaskId`. La politica de
compatibilidad del nombre JSON historico se resolvera explicitamente antes de
modificar el contrato publico.

### D-04 — El conector final debe apuntar a la actividad final resuelta

El servidor vuelve a resolver la ruta, la actividad final y el conector desde
datos persistidos. Un conector se ejecuta como Final solamente cuando su
actividad destino coincide con la unica actividad final de la ruta. El cliente
no declara el tipo Final ni envia la actividad terminal.

### D-05 — Consistencia, idempotencia y evidencia forman una unidad

El cierre del estado actual, la insercion del estado final de la misma tarea,
la actualizacion DA configurada, la auditoria append-only, el resultado
idempotente y el intent de outbox se confirman o revierten en la misma unidad
de trabajo elegible. Un reintento confirmado recupera el mismo resultado y la
concurrencia no puede crear un segundo estado final logico.

### D-06 — Reapertura y marcadores alternativos quedan fuera de alcance

La reapertura es una operacion administrativa independiente. Este cambio no
interpreta `ACTIVIDAD_FINAL` del registro interno de flujo, nombres de
actividad, scripts legacy ni ausencia de conectores como marcadores
alternativos de finalizacion.

### D-07 — Compatibilidad aditiva sin regresion contractual

El request y la ruta HTTP existentes no cambian. El response agrega
`idEstadoCreado` como nombre canonico y conserva `idTareaSucesora` como alias
de compatibilidad: para `Normal` mantiene el valor historico y para `Final` es
`null`. Los modelos internos usan `CreatedStateId`; no se elimina de forma
abrupta ningun miembro publico consumido entre assemblies.

Las columnas fisicas heredadas como `id_tarea_sucesora` se conservan en este
cambio para no exigir una migracion destructiva; el adaptador de persistencia
documenta que almacenan un identificador de estado. Los payloads de eventos
mantienen `successorTaskId` para consumidores existentes y pueden agregar
`createdStateId` de forma aditiva. Contract tests deben fijar ambas reglas.

## Legacy Evidence

- `Class_Listado_Actividades_workflow.Solicita_actividad_workflow_final`
  consulta `listado_actividades_workflow.actividad_final = 1`, aunque el legado
  omite el filtro de ruta y toma la primera fila.
- `ClassWorkflow.Terminar_Tarea_Workflow_Bacth` cierra el estado vigente e
  inserta otro `ESTADOS_TAREA_WORKFLOW` con el mismo id de tarea.
- `ClassWorkflow.EnviaTareaFInalWorflowArchivaRespuesta` conserva la misma
  identidad de tarea al ubicarla en la actividad final.
- La implementacion nueva conserva esa identidad, corrige la ambiguedad por
  ruta y hace atomica la evidencia que el legado confirmaba por separado.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: dto-service-api-core

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore, despues de que los PR de Models, DTOs,
Repository, Services y API esten disponibles y validados.

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | Contratos de operacion y estado creado compilan |
| 2 | MiApp.DTOs | implementation | repo_build | none | Contrato JSON y compatibilidad aprobada compilan |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.Models | Resolucion por ruta y persistencia parametrizada pasan pruebas focales |
| 4 | MiApp.Services | implementation | repo_build | MiApp.Models + MiApp.Repository | Invariantes Normal/Final, idempotencia y eventos pasan pruebas focales |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs + MiApp.Models + MiApp.Repository + MiApp.Services | Endpoint, errores y DI pasan pruebas contractuales |
| 6 | DocuArchiCore | final_integration | full_reconstruct | all previous | OpenSpec estricto, documentacion, pruebas focales, reconstruccion completa y revision arquitectonica aprobadas |

`DocuArchiCore.Abstractions` y `DocuArchiCore.Web` permanecen como
`no_code_change`. La secuencia es compatible: cada contrato se publica antes
de sus consumidores y `DocuArchiCore` conserva la reconstruccion integral como
gate final.
