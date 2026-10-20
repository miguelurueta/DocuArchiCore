## Context

- Jira issue key: SCRUM-421
- Jira summary: TERMINAR-TAREA-UNIFICAR-RESOLUCION-RUTA-FLUJO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-421

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 16 — Unificar la resolución Ruta/Flujo entre preview y ejecución ROL ESPERADO Actúa como arquitecto y desarrollador backend senior .NET 10 especializado en Workflow, autorización, Dapper, concurrencia y pruebas de regresión. Realiza una corrección diferencial y de bajo riesgo sobre la terminación manual por conector ya implementada. Antes de modificar código: Inspecciona completamente el preview y la preparación de la terminación. Confirma las rutas físicas y el estado de los repositorios satélite. Ejecuta las pruebas focales existentes para establecer una línea base. Verifica cuáles cambios de los Prompts 12 y 15 ya están aplicados; no los repitas ni los reviertas. No reimplementes el motor transaccional de terminación. CONTEXTO El backend ya implementa gran parte de Enviar por ruta/flujo : GET preview
  -> autentica al usuario
  -> obtiene la tarea activa seleccionada
  -> determina Ruta o Flujo
  -> devuelve conectores

POST terminaciones
  -> vuelve a obtener la tarea activa
  -> vuelve a resolver conectores
  -> valida el idConector seleccionado
  -> ejecuta la terminación existente La revalidación del POST es correcta y debe preservarse. El problema es que preview y ejecución no emplean actualmente la misma fuente ni los mismos filtros para decidir qué conectores están autorizados. Diferencia al determinar Ruta o Flujo El preview consulta FLUJO_TRABAJO_WF en la tabla dinámica DAT_ADIC_TAR{NOMBRE_RUTA} mediante ResolveConnectorSourceAsync . La ejecución decide mediante estados_tarea_workflow.ID_FLUJO_TRABAJO , cargado como task.FlowId . Por tanto, dos fuentes persistidas pueden hacer que el preview consulte conectores de Flujo mientras la ejecución consulte conectores de Ruta, o viceversa. Diferencia en conectores de Ruta El preview filtra por: ruta efectiva; actividad origen; grupo Workflow del usuario; pertenencia de la actividad destino a la misma ruta. La ejecución filtra solamente por ruta y actividad origen. No recibe el grupo Workflow y no valida mediante el mismo join la pertenencia del destino a la ruta. Diferencia en conectores de Flujo El preview autoriza un conector cuyo usuario fuente sea: NULL, 0 o el usuario Workflow efectivo La ejecución autoriza: NULL o el usuario Workflow efectivo Un conector configurado con 0 puede aparecer en el preview y ser rechazado durante la confirmación. Estas diferencias rompen una propiedad esencial: Todo conector mostrado por un preview vigente debe poder ser revalidado por el POST
si la tarea, identidad y configuración no cambiaron. RELACIÓN CON OTROS PROMPTS Este cambio es complementario y no sustituye: Prompt 12 : elimina el límite artificial de dos conectores en ejecución. Prompt 13 : activa el gateway real de política Workflow para Radicación. Prompt 14 : implementa Enviar a gestión sin conector. Prompt 15 : unifica el contrato numérico de tokenVersion . Orden recomendado para esta capacidad: Prompt 12: colección completa de conectores
Prompt 15: tokenVersion compatible
Prompt 16: misma resolución Ruta/Flujo y mismos filtros
Prompt 13: exposición mediante la política de Radicación El Prompt 16 debe tolerar que 12 o 15 todavía no estén aplicados, pero no debe copiar sus cambios dentro de este ticket. Si una prueba integral depende de ellos, dejar la dependencia documentada y mantener las pruebas focales de este alcance. OBJETIVO Consolidar una única política backend para la selección manual por conector, de modo que preview y ejecución: Determinen Ruta o Flujo con las mismas reglas. Usen el mismo contexto confiable de tarea e identidad. Obtengan el mismo conjunto de conectores autorizados. Apliquen exactamente los mismos filtros funcionales y de seguridad. Conserven la revalidación autoritativa durante el POST. Fallen cerrado ante datos ausentes, ambiguos o contradictorios. No modifiquen el motor transaccional posterior a la preparación. El frontend seguirá enviando únicamente el identificador del conector y los tokens del contrato aprobado. No enviará como autoridad el tipo de fuente, ruta, actividad, grupo, usuario ni alias. EVIDENCIA ACTUAL OBLIGATORIA Revisar como mínimo: D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/
  Service/Workflow/Terminar/
    ConsultarTransicionesDisponiblesService.cs
    WorkflowPreviewAuthorizationService.cs
    TransitionConnectorResolver.cs
    WorkflowTerminationPreparationResolver.cs
    CompleteWorkflowTaskService.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Repository/
  Repositorio/Workflow/Terminar/
    WorkflowPreviewRepositories.cs
    TransitionConnectorRepository.cs
    WorkflowTerminationPreparationTaskRepository.cs
    WorkflowTaskTransitionRepository.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Models/
  Models/Workflow/Terminar/

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.DTOs/
  DTOs/Workflow/Terminar/

D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/
  tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/ Confirmar expresamente antes de implementar: Qué servicio obtiene la identidad Gestión–Workflow y el grupo efectivo. Qué fila representa la tarea activa seleccionada. Cómo se cargan FlowId , FlowActivityId y FlowWorkflowUserId . Si el Prompt 12 ya retiró Limit = 2 de las colecciones de conectores. Si el Prompt 15 ya convirtió tokenVersion al StateId numérico. Que el POST vuelve a leer y bloquear la tarea antes de escribir. Que ninguna ruta HTTP recibe alias, grupo, ruta o actividad como autoridad. DECISIÓN ARQUITECTÓNICA 1. Un resolvedor canónico de selección manual Crear o consolidar una capacidad interna compartida, por ejemplo: IWorkflowManualConnectorSelectionResolver El nombre concreto puede adaptarse a las convenciones existentes, pero debe existir una sola implementación funcional responsable de: tarea activa + identidad efectiva
  -> validar propietario
  -> validar contexto Ruta/Flujo
  -> determinar ConnectorSource
  -> recuperar conectores autorizados
  -> validar configuración
  -> normalizar, deduplicar y ordenar Tanto ConsultarTransicionesDisponiblesService como WorkflowTerminationPreparationResolver deben consumir esa capacidad o compartir una especificación/repositorio que haga imposible divergir en filtros. No es suficiente conservar dos consultas similares acompañadas únicamente de un comentario. La paridad debe quedar protegida estructuralmente y mediante pruebas. 2. Fuente confiable de Ruta/Flujo La fila activa de estados_tarea_workflow es la fuente operacional utilizada para preparar y bloquear la transición. Su contexto debe ser el que gobierne la rama: FlowId > 0  -> Flujo
FlowId = 0  -> Ruta
FlowId < 0  -> configuración inválida La información correspondiente en DAT_ADIC_TAR{ruta} no debe seguir funcionando como una segunda autoridad independiente. Antes de retirarla de esta decisión, determinar si constituye una invariante de dominio necesaria: Si debe coincidir con el estado activo, úsala como comprobación de consistencia. Si ambas indican Ruta ( 0 ), continuar por Ruta. Si ambas indican el mismo Flujo positivo, continuar por Flujo. Si faltan, son ambiguas o se contradicen, fallar cerrado con error tipado de configuración; nunca escoger silenciosamente una de las dos. Si evidencia y pruebas demuestran que la tabla dinámica no es una invariante del estado activo, documentar esa conclusión y eliminarla de la resolución del preview. No cambiar automáticamente de Flujo a Ruta cuando la configuración de Flujo esté incompleta. 3. Contexto de identidad confiable El contexto compartido debe obtener desde claims y persistencia: usuario de gestión autenticado; alias Workflow permitido; usuario Workflow efectivo; grupo Workflow efectivo; propietario efectivo de la tarea. La ejecución no debe utilizar command.WorkflowUserId como única prueba de identidad. Debe contrastarlo con la relación autenticada vigente o eliminar la duplicación si el contrato interno permite derivarlo completamente del servidor. No agregar workflowGroupId , connectorSource , flowId , routeId , activityId ni alias al body HTTP. REGLAS CANÓNICAS DE CONECTORES Ruta La consulta canónica debe devolver conectores que cumplan simultáneamente: conector.id_Ruta = tarea.RouteId
conector.Listado_Actividades_Workflow_Id_Actividad = tarea.ActivityId
grupo origen.ID_GRUPO = identidad.WorkflowGroupId
grupo origen.ID_ACTIVIDAD = tarea.ActivityId
destino.ID_ACTIVIDAD = conector.Id_Actividad_Siguiente
destino.RUTAS_WORKFLOW_ID_RUTA = tarea.RouteId Preservar las reglas existentes de validez de identificadores, flags, destino, deduplicación y orden determinista. El grupo se resuelve en servidor; nunca se acepta desde el request. Flujo La consulta canónica debe devolver conectores que cumplan simultáneamente: conector.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO = tarea.FlowId
conector.IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE = tarea.FlowActivityId
conector.ID_USUARIO_WORKFLOW_FUENTE IS NULL
  OR conector.ID_USUARIO_WORKFLOW_FUENTE = 0
  OR conector.ID_USUARIO_WORKFLOW_FUENTE = usuarioWorkflowEfectivo Además debe preservar los joins que demuestran que la actividad de flujo destino y la actividad Workflow destino existen y pertenecen al flujo correspondiente. El valor 0 tiene la misma semántica global que NULL para el usuario fuente en preview y ejecución. No corregirlo eliminándolo del preview si el dato existente lo usa como configuración global. Normalización común La misma colección canónica debe alimentar ambos recorridos y mantener: ConnectorSource.Ruta o ConnectorSource.Flujo calculado por backend; identificador positivo del conector; actividad origen y destino válidas; metadatos de flujo cuando correspondan; reglas configuradas; deduplicación por (ConnectorSource, IdConector) ; orden determinista; ausencia de un máximo funcional de conectores después del Prompt 12. Si aparecen dos filas incompatibles para el mismo (ConnectorSource, IdConector) , no seleccionar arbitrariamente una. Devolver configuración incompleta y no habilitar la transición. COMPORTAMIENTO DEL PREVIEW El preview debe: Resolver la identidad autenticada. Obtener exactamente una tarea activa seleccionada. Invocar el resolvedor canónico. Devolver solamente los conectores autorizados por ese resultado. Proyectar nombres y requisitos sin volver a decidir Ruta/Flujo. Devolver ConnectorSource calculado por el servidor. No realizar escrituras. No mantener una consulta paralela con filtros menos o más restrictivos que los del resolvedor utilizado por ejecución. COMPORTAMIENTO DE LA EJECUCIÓN La preparación del POST debe: Volver a obtener la tarea activa desde persistencia. Volver a resolver identidad, propietario y grupo efectivos. Validar tokenVersion según el contrato aprobado. Invocar el mismo resolvedor canónico con el estado actual. Buscar el idConector seleccionado dentro del conjunto autorizado actual. Exigir una única coincidencia válida. Continuar por el motor existente únicamente después de esa revalidación. El preview no es una autorización durable. Un cambio de tarea, identidad, grupo, Flujo o configuración entre GET y POST debe invalidar la selección de manera controlada. No mover la autorización al frontend ni aceptar la colección de conectores devuelta previamente como prueba de permiso. ERRORES Y FALLO CERRADO Reutilizar los códigos tipados existentes cuando expresen correctamente el problema. Si falta un código equivalente, introducir uno coherente con la taxonomía actual, sin exponer SQL, tablas, alias ni detalles internos. Como mínimo distinguir: Situación Resultado esperado Tarea inexistente, cerrada o no seleccionada 404 o resultado tipado vigente. Tarea de otro usuario 403 sin filtrar existencia sensible. Fuente Ruta/Flujo ausente, ambigua o contradictoria 409 WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE . Flujo sin actividad de flujo válida 409 WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE . Conector no perteneciente al conjunto actual rechazo tipado vigente ( 409 / 422 según contrato aprobado). Estado cambiado después del preview conflicto de concurrencia; no escribir. No degradar una falla de Flujo a Ruta, ni devolver todos los conectores cuando no se pueda resolver el grupo o usuario efectivo. ALCANCE DE IMPLEMENTACIÓN Introducir o consolidar el contexto compartido de tarea e identidad. Introducir o consolidar el resolvedor canónico de Ruta/Flujo. Hacer que preview consuma la resolución común. Hacer que la preparación de ejecución consuma la misma resolución. Igualar los filtros de Ruta. Igualar la semántica NULL/0/usuario de Flujo. Resolver la discrepancia entre DAT_ADIC_TAR y el estado activo según la decisión anterior. Mantener mapeo, reglas y datos requeridos por el motor posterior. Agregar pruebas de contrato, repositorio, servicio y regresión. Actualizar la documentación técnica vigente sin crear una arquitectura paralela. Se permite ajustar modelos internos, interfaces de repositorio y registros DI cuando sea imprescindible para compartir la resolución. Evitar cambios en DTOs HTTP salvo que una incompatibilidad demostrada impida exponer la misma información vigente. RESTRICCIONES CRÍTICAS No reimplementar cierre de tarea, creación de sucesora ni actualización de Radicación. No modificar transacción, idempotencia, auditoría, outbox o notificaciones. No implementar Enviar a gestión ni CloseRadication . No crear conectores sintéticos. No confiar en Ruta/Flujo declarado por el frontend. No aceptar alias, usuario, grupo, ruta o actividad desde HTTP como autoridad. No eliminar la revalidación del conector en el POST. No conservar dos resolvedores con reglas diferentes. No introducir SQL concatenado ni nombres de tabla provenientes del request. No cambiar el significado funcional de las reglas del conector. No agregar paginación o límites arbitrarios a la colección. No copiar clases ni SQL del sistema legacy. No ampliar el cambio a una refactorización general del módulo Workflow. PRUEBAS OBLIGATORIAS Determinación de fuente Probar como mínimo: Estado activo con FlowId = 0 y evidencia consistente selecciona Ruta. Estado activo con FlowId > 0 , actividad de flujo válida y evidencia consistente selecciona Flujo. FlowId > 0 sin actividad de flujo falla cerrado. Estado y tabla dinámica contradictorios fallan cerrado cuando esa tabla sea una invariante requerida. Fuente ausente o múltiple falla cerrado. Nunca se consulta Ruta como fallback de un Flujo inválido. Ruta Probar que preview y ejecución obtienen el mismo conjunto cuando no cambia el estado: Sólo conectores de la ruta efectiva. Sólo conectores de la actividad origen efectiva. Sólo conectores habilitados para el grupo Workflow efectivo. Sólo destinos pertenecientes a la misma ruta. Un conector de otro grupo se excluye y el POST lo rechaza. Un conector cuyo destino pertenece a otra ruta se excluye y el POST lo rechaza. Tres o más conectores permanecen disponibles después del Prompt 12. Flujo Probar que preview y ejecución obtienen el mismo conjunto para: Usuario fuente NULL . Usuario fuente 0 . Usuario fuente igual al usuario Workflow efectivo. Usuario fuente perteneciente a otro usuario: excluido en ambos recorridos. Flujo diferente: excluido. Actividad de flujo origen diferente: excluida. Actividad destino inexistente o ajena al flujo: configuración inválida o excluida conforme a la semántica canónica aprobada, igual en GET y POST. Paridad preview → ejecución Agregar pruebas de caracterización que demuestren: Dada la misma tarea, identidad y configuración
cuando el preview devuelve un conector
y el POST recibe ese idConector con tokenVersion vigente
entonces la preparación vuelve a encontrar exactamente ese conector
y continúa por el motor existente. Cubrir Ruta y Flujo. Comparar al menos: ConnectorSource ; IdConector ; actividad destino; contexto de flujo cuando aplique; requisitos/reglas relevantes. Agregar pruebas negativas donde la configuración o el grupo cambia después del preview y el POST rechaza sin escribir. Regresión del motor Conservar las pruebas existentes de: autorización y pertenencia; conector final y normal; destino ordinario y virtual; requisitos documentales; concurrencia y token de estado; idempotencia y replay; rollback transaccional; auditoría, outbox y notificaciones. Una falla en estas áreas debe tratarse como regresión; no adaptar expectativas para ocultarla. VERIFICACIÓN TÉCNICA Ejecutar como mínimo, ajustando solamente los filtros a los nombres reales: dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~WorkflowPreview"

dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~TransitionConnector"

dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~WorkflowTerminationPreparation" Ejecutar también el build focal de todos los proyectos modificados. Si el esquema multi-repo exige compilar dependencias satélite en orden, documentar el orden y los comandos exactos. Reportar: línea base previa; comandos ejecutados; pruebas aprobadas, fallidas y omitidas; proyectos compilados; pruebas que requieran infraestructura externa; diferencias residuales entre preview y ejecución, si existieran. DOCUMENTACIÓN Actualizar la documentación técnica de Workflow/Terminar para registrar: quién determina Ruta o Flujo; fuente operacional y comprobaciones de consistencia; filtros canónicos de Ruta y Flujo; identidad y grupo resueltos exclusivamente en backend; que preview y ejecución comparten resolución pero el POST siempre revalida; que no existe fallback automático de Flujo a Ruta; dependencia con los Prompts 12, 13 y 15. No declarar el ítem completo si subsiste una consulta paralela con filtros distintos. CRITERIOS DE ACEPTACIÓN Preview y ejecución utilizan una única política funcional para decidir Ruta/Flujo. La misma tarea estable produce el mismo ConnectorSource en ambos recorridos. Ruta aplica en ambos recorridos ruta, actividad origen, grupo y pertenencia del destino a la ruta. Flujo aplica en ambos recorridos flujo, actividad origen y usuario fuente NULL/0/usuario efectivo . Un conector mostrado por un preview vigente puede ser revalidado por el POST. Un conector no mostrado por falta de autorización tampoco puede ejecutarse enviando directamente su identificador. Las contradicciones entre fuentes persistidas fallan cerrado y quedan observables mediante un error tipado y sanitizado. El frontend no aporta tipo de fuente ni contexto autoritativo. No se reintroduce un límite funcional de conectores. El motor transaccional, idempotencia, auditoría y efectos posteriores conservan su comportamiento. Build y pruebas focales terminan correctamente. FUERA DE ALCANCE Eliminar el límite de conectores cubierto por el Prompt 12. Corregir tokenVersion cubierto por el Prompt 15. Activar el gateway de política cubierto por el Prompt 13. Implementar destino gestionado cubierto por el Prompt 14. Modificar frontend. Implementar el comando CloseRadication . Cambiar contratos de idempotencia. Rediseñar reglas funcionales de conectores. Ejecutar transiciones contra una base productiva. ENTREGABLE FINAL Entregar: Lista de archivos modificados por repositorio. Diagrama breve del resolvedor compartido y sus consumidores. Evidencia de la fuente canónica Ruta/Flujo y del tratamiento de contradicciones. Comparación antes/después de los filtros de Ruta y Flujo. Pruebas de paridad preview → ejecución para ambas modalidades. Pruebas negativas de grupo, usuario, ruta, flujo y cambio concurrente. Evidencia de que el motor transaccional no fue reimplementado ni debilitado. Resultado completo de build y pruebas focales. Riesgos residuales y dependencias pendientes de los Prompts 12, 13 o 15.

## Acuerdos formalizados — 2026-10-19

Estas decisiones concretan el Prompt 16 y sustituyen sus alternativas abiertas sobre la evidencia dinámica y la creación de contratos paralelos. Son diseño pendiente de implementación; no describen cambios ya realizados en producto.

### D-02 — Coincidencia obligatoria del flujo, sin cambios de tablas

Confirmación del usuario: `DAT_ADIC_TAR` es el prefijo fijo de la tabla de datos adicionales; no es una columna ni una fuente de identificación por sí mismo. Se conserva la construcción existente `DAT_ADIC_TAR{NombreRuta}` desde metadata persistida y validada, sin agregar separadores ni alterar nombres físicos.

`DAT_ADIC_TAR{NombreRuta}.FLUJO_TRABAJO_WF` debe coincidir con `estados_tarea_workflow.ID_FLUJO_TRABAJO`. El estado activo gobierna la selección; el dato adicional es una comprobación obligatoria de consistencia, no una segunda autoridad. No se retira esta lectura.

- Ambos valores iguales a cero: Ruta.
- Ambos valores iguales y positivos: Flujo, previa validación de la actividad de flujo del estado.
- Valores negativos, evidencia ausente, nula, múltiple o contradictoria: configuración incompleta; no habilitar la transición ni usar Ruta como fallback.
- Un NULL de persistencia no puede convertirse implícitamente en cero al materializar los modelos de lectura. Ajustar la nulabilidad interna necesaria sin cambiar columnas.

Para Flujo, `ID_ACTIVIDAD_FLUJO_TRABAJO` del estado identifica `wf_registro_actividaes_flujos_trabajo.ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO`. La fila debe pertenecer al mismo flujo mediante `wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO` y a la actividad Workflow actual mediante `listado_actividades_workflow_Id_Actividad`. El identificador de actividad de flujo no se confunde con el identificador del flujo.

No modificar tablas, columnas, claves, datos ni ejecutar migraciones o reparaciones automáticas. Los nombres físicos históricos se conservan; el código puede mapearlos a los modelos internos existentes. La detección de inconsistencias existentes puede bloquear operaciones antes aceptadas: es el fallo cerrado requerido y debe probarse y documentarse.

### D-01 / D-03 — Reutilización de contratos existentes

La capacidad compartida se consolida en `ITransitionConnectorResolver` / `TransitionConnectorResolver`, en `MiApp.Services/Service/Workflow/Terminar/TransitionConnectorResolver.cs`. No crear otro resolvedor con consultas o políticas independientes.

| Contrato existente | Decisión |
|---|---|
| `TransitionResolutionContext` | Conservar sus campos y constructor actuales; utilizar `EffectiveGroupId`, hoy desaprovechado, como parte obligatoria del contexto validado. Agregar propiedades init `long StateId` y `string? RouteName` para identificar el estado y consultar la evidencia dinámica desde metadata de servidor. |
| `ResolvedTransitionConnector` | Conservar la representación de conector, destino, source, prioridad, reglas y usuario destino; agregar `string? DestinationActivityName` para preview e `int? SourceWorkflowUserId` para comparar el alcance global NULL/0 frente a usuario específico en duplicados. Ambas son propiedades init internas. No asignar a `Name` un significado nuevo de manera implícita. |
| `WorkflowPreviewIdentity` | Reutilizar como identidad interna Gestión–Workflow, grupo, ruta y alias. Su nombre histórico no limita su uso a GET. |
| `IWorkflowPreviewAuthorizationService` | Reutilizar para resolver desde claims y persistencia la identidad vigente en ambos recorridos; comparar usuario, grupo y alias efectivos con el contexto de la selección. |
| `WorkflowPreviewTaskRow` / `WorkflowTerminationPreparationTask` | Conservar las proyecciones adecuadas a cada consumidor y mapearlas al contexto común; no crear un tercer modelo equivalente de tarea. Completar solo la metadata de lectura necesaria, incluido RouteName para preparación. |
| `WorkflowPreviewConnector` / DTOs de preview | Mantener como proyección pública del resultado común, sin volver a decidir fuente, autorización o filtros. |

Los datos del contexto proceden del estado activo y de la identidad resuelta por el servidor; no se agregan al body HTTP. La resolución canónica contrasta identidad y propietario, comprueba D-02 y aplica filtros/normalización comunes. GET y preparación manual consumen la misma operación detallada.

### Contrato del resultado y compatibilidad del consumidor actual

Agregar a la interfaz existente una operación detallada, conservando la firma que ya usa el motor:

```csharp
Task<TransitionConnectorSelectionResult> ResolveSelectionAsync(
    TransitionResolutionContext context, CancellationToken cancellationToken);

Task<IReadOnlyList<ResolvedTransitionConnector>> ResolveAsync(
    TransitionResolutionContext context, CancellationToken cancellationToken);
```

Definir únicamente el envoltorio de resultado que actualmente falta, junto a los modelos de conectores en `MiApp.Models/Models/Workflow/Terminar/TransitionConnectorModels.cs`:

```csharp
public enum TransitionConnectorSelectionStatus
{
    Success,
    AccessDenied,
    ConfigurationIncomplete,
    UnexpectedFailure,
    TaskNotFoundOrInactive,
    ConcurrencyConflict
}

public sealed record TransitionConnectorSelectionResult(
    TransitionConnectorSelectionStatus Status,
    ConnectorSource? Source,
    IReadOnlyList<ResolvedTransitionConnector> Connectors);
```

- `Success`: source determinado; la colección puede estar vacía si no existen conectores autorizados. No equivale a configuración inválida.
- Los otros estados no exponen conectores habilitados; `Source` es null. No incluir excepciones crudas, SQL, alias o detalles de persistencia en este resultado.
- La cardinalidad de tarea y el token siguen siendo precondiciones comprobadas por los consumidores; el resolvedor vuelve a leerlos y distingue `TaskNotFoundOrInactive` y `ConcurrencyConflict` si cambian entre lecturas. No se mezclan con una lista vacía de conectores. `FlowId` en las proyecciones de tarea/evidencia admite NULL para rechazarlo sin convertirlo en cero.
- Preservar cancelación como `OperationCanceledException`.
- `ResolveSelectionAsync` contiene la única política funcional. `ResolveAsync` es un adaptador a esa misma operación: entrega conectores únicamente en éxito; en rechazo devuelve una colección vacía, manteniendo la denegación del consumidor existente. No contiene consultas o filtros alternativos.
- `CompleteWorkflowTaskService` conserva su llamada actual a `ResolveAsync` para revalidar después de la preparación. No retirar esa llamada ni cambiar su motor transaccional. Preview y preparación usan el resultado detallado para distinguir rechazos antes de llegar al motor.

Las firmas anteriores son internas. La ampliación se registra en la composición modular existente y se cubre con pruebas de ambos consumidores y del adaptador. El mapeo HTTP preciso de todos los errores se revisa en el punto de taxonomía; este acuerdo no declara resuelta esa revisión ni la comparación exacta de duplicados. El orden se concreta a continuación.

### D-04 — Precedencia de fuente y orden del listado

La afirmación del usuario «el flujo tiene prioridad, cuando no hay flujo es ruta» expresa precedencia de selección de fuente, no una prioridad numérica de los conectores:

1. Validar la coincidencia de campos y la actividad según D-02.
2. Flujo positivo válido: consultar exclusivamente conectores de Flujo.
3. Flujo igual a cero: consultar exclusivamente conectores de Ruta.
4. Datos inconsistentes o Flujo incompleto: rechazar. Un Flujo válido sin conectores autorizados conserva source Flujo y devuelve la colección vacía; no consulta Ruta como alternativa.

No mezclar colecciones de Ruta y Flujo ni usar `Prioridad_Actividad`/`ResolvedTransitionConnector.Priority` para decidir esta precedencia.

La colección compartida se presenta por **nombre de actividad destino ascendente y luego identificador de conector ascendente**. Preview y preparación consumen el mismo orden. No ordenar primero por prioridad numérica ni por ConnectorSource, ya que la fuente ya ha sido seleccionada. Conservar los metadatos existentes de prioridad sin asignarles una función nueva. Ordenar no elige automáticamente un conector.

Evidencia consultada de solo lectura en `D:/imagenesda/DocuachiNet/DocuArchiNet/`:

- `workflow/ClassWorkflow.vb:5561`: rama histórica Flujo cuando Id_flujo_trabajo es distinto de cero; el recorrido llega a Ruta en `:5619`.
- `Services/Workflow/Terminar/ServicioTransicionTarea.vb:100`: proveedores excluyentes según TipoDecision.
- `Infrastructure/Repositories/Workflow/MySqlWorkflowPreviewRepositories.vb:229` y `:332`: preview más reciente ordena Flujo y Ruta por nombre de actividad y luego ID del conector. La consulta histórica de Flujo en `workflow/Class_flujo_trabajo_workflow.vb:935` usa UNION sin ORDER BY explícito; no se le atribuye el orden del preview más reciente.

### D-04 — Duplicados: regla y pendiente explícito

La identidad de un conector es `(ConnectorSource, Id)`. Dos IDs distintos son opciones distintas aunque tengan el mismo destino o nombre. La deduplicación es independiente de la precedencia y del orden.

Consolidar únicamente filas equivalentes de la misma identidad. Si son incompatibles, devolver ConfigurationIncomplete sin elegir la primera fila ni la de menor prioridad. El UNION histórico solo elimina filas iguales en la proyección SQL; el recorrido más reciente toma primera coincidencia en Ruta y LIMIT 1 en ejecución de Flujo. Ninguno sustituye una comprobación de equivalencia funcional.

Definición técnica de 3.4: comparar valores, no referencias de objetos o colecciones. Primero validar cada fila y aplicar el mapeo canónico; después agrupar por `(Source, Id)`.

| Campos | Equivalencia exigida dentro de la misma identidad |
|---|---|
| Ruta/flujo, actividad origen y destino, actividades de flujo origen/destino | Igualdad exacta de identificadores. Los campos obligatorios no admiten NULL ni cero. En Ruta, metadatos exclusivos de Flujo ausentes. |
| Usuario fuente del conector de Flujo | NULL y 0 expresan alcance global y se normalizan a NULL; un usuario positivo conserva su ID y no equivale a global aunque ambas filas autoricen al usuario actual. |
| Usuario destino | Igualdad exacta del valor nullable; no equiparar NULL y 0 sin una regla de destino existente que lo autorice. |
| Name, Type, DestinationActivityName | Igualdad ordinal de los valores ya mapeados, incluido NULL; no eliminar diferencias de mayúsculas o acentos. Nombre destino obligatorio y no vacío. |
| Priority, PermissionEffective | Igualdad exacta. Priority se conserva, pero no determina el orden. |
| Todos los flags de ConnectorRuleSet, incluido EmailNotificationEnabled | Igualdad de valores, conservando NULL como desconocido cuando el mapeo existente lo permite. Un flag binario persistido distinto de 0/1 es configuración inválida. |
| IndeterminateRules | Igualdad de conjuntos por contenido ordinal, independiente del orden de enumeración. |
| Traceability | Igualdad de claves y valores por contenido ordinal, independiente del orden de enumeración; no usar igualdad de referencia del diccionario. |

El contexto físico de origen (ruta/flujo y usuario fuente normalizado) se comprueba antes de perder esos campos en la proyección. Diferencias en cualquier campo de la tabla hacen incompatible el duplicado: rechazar toda la selección, sin publicar resultados parciales. Dos filas idénticas se consolidan en una. No confundir esta comparación entre filas simultáneas con cambios entre dos solicitudes: un cambio de nombre entre GET y POST sigue permitido según D-05.

Orden final: `OrderBy(DestinationActivityName, StringComparer.Ordinal).ThenBy(Id)`. Es independiente de cultura, conserva distinciones de mayúsculas y acentos y mantiene el comparador del servicio C# de preview actual. No delegar el orden contractual a la collation SQL. Esta definición cierra 3.4; implementación y pruebas 4.8/6.5 permanecen pendientes.

### D-05 — Conector no disponible y token desactualizado

Acuerdo registrado el 2026-10-19: reutilizar los códigos del catálogo actual, sin importar los nombres históricos del repositorio VB ni crear códigos nuevos para estos dos casos.

| Situación | Código funcional | HTTP | Tratamiento |
|---|---|---|---|
| Conector solicitado fuera del conjunto autorizado actual | WORKFLOW_CONNECTOR_NOT_AVAILABLE | 409 | Rechazar la selección sin ejecutar la transición; no convertir automáticamente este caso en acceso denegado a la tarea. |
| Tarea activa autorizada cuyo StateId difiere del tokenVersion recibido | WORKFLOW_TASK_CONCURRENCY_CONFLICT | 409 | Indicar que la tarea cambió y debe actualizarse; no clasificarla como inexistente/inactiva. |
| Usuario sin acceso a la tarea | WORKFLOW_TASK_ACCESS_DENIED | 403 | Conservar el rechazo de autorización existente. |
| Tarea inexistente, cerrada o no seleccionada para terminación manual | WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE | 404 | Conservar el rechazo por tarea no disponible y el comportamiento existente de replay idempotente. |

La distinción de token desactualizado aplica a una tarea activa ya autorizada; no permite revelar estado de tareas ajenas. Un token ausente o inválido en formato sigue siendo validación de solicitud, no conflicto de versión. No modificar los errores del token firmado de destino gestionado ni el motor transaccional.

Evidencia actual: `MiApp.Services/Service/Workflow/Terminar/Errors/WorkflowTerminationErrors.cs` ya asigna ConnectorUnavailable y ConcurrencyConflict a 409. `WorkflowTerminationPreparationResolver` devuelve actualmente TaskNotFoundOrInactive cuando StateId no coincide. `WorkflowTerminationPreparationResolverTests.ResolveAsync_RejectsObsoleteStateIdBeforeConnectorRead` reproduce esa clasificación y debe cambiar a conflicto; `ResolveAsync_RejectsTaskClosedAfterPreviewBeforeConnectorRead` debe conservar tarea no disponible.

Implementación pendiente: propagar un resultado tipado de conflicto desde preparación hasta CompleteWorkflowTaskServiceStatus.ConcurrencyConflict y el catálogo existente; diferenciar el conector no autorizado actual de una configuración incompleta y de PreparationUnavailable. Conservar la revalidación bajo bloqueo y la consulta de replay ya existentes. Los rechazos deben ocurrir antes de la transición y exponer Code/UserMessage/requestId sanitizados.

Referencia histórica de solo lectura: `D:/imagenesda/DocuachiNet/DocuArchiNet/Services/Workflow/Terminar/ServicioTransicionTarea.vb:165` distingue WORKFLOW_VERSION_CONFLICT de WORKFLOW_CONNECTOR_UNAVAILABLE. Se conserva esa distinción funcional con los nombres públicos actuales; ese pasaje VB no constituye evidencia del HTTP histórico.

Matriz complementaria de la capacidad compartida (conservar los demás errores de requisitos y motor de sus catálogos vigentes):

| Situación | GET | POST manual |
|---|---|---|
| ID de tarea inválido | 400 WORKFLOW_TASK_ID_INVALID | 400 WORKFLOW_REQUEST_INVALID |
| Token de estado ausente/no positivo o solicitud inválida | No aplica | 400 WORKFLOW_REQUEST_INVALID |
| Identidad inexistente o propietario ajeno | 403 WORKFLOW_TASK_ACCESS_DENIED | 403 WORKFLOW_TASK_ACCESS_DENIED |
| Identidad/tarea ambigua, grupo obligatorio no resoluble, fuente contradictoria, actividad de flujo inválida o duplicado incompatible | 409 WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | 409 WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE |
| Fuente válida sin conectores autorizados | 200, lista vacía y fuente determinada | 409 WORKFLOW_CONNECTOR_NOT_AVAILABLE al seleccionar un conector |
| Excepción inesperada de persistencia/resolución | 500 WORKFLOW_PREVIEW_UNEXPECTED_ERROR | 500 WORKFLOW_TRANSACTION_UNEXPECTED_ERROR |
| Cancelación solicitada | Propagar cancelación | Propagar cancelación |

No convertir una excepción inesperada en lista vacía exitosa ni en configuración incompleta. No usar PreparationUnavailable (503) para los rechazos funcionales anteriores. Verificar formato de solicitud primero; en el recorrido manual validar acceso antes de revelar estado/token, luego token, configuración y pertenencia del conector. Conservar la precedencia de replay existente. No se agrega evidencia firmada manual ni se reutiliza el token gestionado.

### D-05 — Cambios entre preview y confirmación: decisión funcional

Acuerdo final del usuario: el procedimiento administrativo exige eliminar primero el conector antes de cambiar su destino o el grupo responsable asociado a la actividad, y crear un conector con ID nuevo cuando corresponda. El POST revalida el ID seleccionado; si fue eliminado, rechaza sin sustituirlo por el nuevo. Esta es una invariante del procedimiento, no una restricción garantizada por la base de datos.

No todo cambio de configuración invalida la selección:

| Cambio | Comportamiento requerido |
|---|---|
| Conector eliminado o excluido por la autorización actual | Rechazar como conector no disponible conforme a D-05. |
| Estado activo/token cambiado | Rechazar como conflicto de concurrencia conforme a D-05. |
| Evidencia de flujo inconsistente | Rechazar por configuración incompleta conforme a D-02. |
| Nuevo conector distinto, conservándose el elegido válido | No rechazar únicamente por esa adición. |
| Solo cambia un nombre descriptivo, sin cambiar identidad del destino | No rechazar únicamente por ese cambio. |
| Cambia el grupo efectivo pero la identidad sigue autorizada, conserva acceso a la tarea y el conector sigue permitido | Revalidar con el grupo vigente; no rechazar solo porque cambió el grupo. |
| Cambian requisitos del conector | Evaluar requisitos vigentes; no continuar si se incumplen. |
| Conector eliminado y reemplazado por otro ID | Rechazar el ID anterior con WORKFLOW_CONNECTOR_NOT_AVAILABLE (409), aunque StateId no cambie; nunca sustituir por el nuevo. |
| Misma actividad, cambio del grupo responsable asociado | El procedimiento administrativo elimina primero el conector; el POST del ID anterior devuelve 409. Para un conector vigente, conservar la resolución del grupo actual por el motor, incluidos rechazos por ausencia o ambigüedad. |

Limitación comprobada: `MiApp.DTOs/DTOs/Workflow/Terminar/CompleteWorkflowTaskDtos.cs` contiene tokenVersion e idConector para selección manual. PolicyVersion y ManagedDestinationPreviewToken pertenecen a la modalidad gestionada. El preview manual no aporta actualmente evidencia autenticada del destino mostrado, y StateId no versiona la configuración del conector. No afirmar que la relectura de configuración por sí sola permite detectar el cambio respecto del preview anterior.

Decisión 3.5 cerrada: conservar tokenVersion numérico e idConector. No agregar token, caché de preview, campo HTTP, cambios de frontend ni tablas. El motor resuelve el destinatario vigente después de validar el conector. Las actualizaciones directas de base de datos que omitan la eliminación previa quedan fuera de la garantía de detectar cambios respecto del preview; no se afirma que StateId detecte esas alteraciones. La no reutilización de IDs forma parte de la invariante administrativa.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-421-terminar-tarea-unificar-resolucion-ruta.

## PR Composition Strategy

Strategy: multi_repo_breaking_sequence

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

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/705

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | bridge | repo_build | none | Introducir el resultado tipado compartido y metadata que conectan preview y ejecución; conservar constructores de conectores |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.Models | Nuevo grupo obligatorio en lectura Ruta; integrar junto con Services, sin migración de datos |
| 3 | MiApp.Services | cleanup | repo_build | MiApp.Models, MiApp.Repository | Retirar la política duplicada del preview/preparación, conservar ResolveAsync como adaptador y verificar consumidores |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Repository, MiApp.Services | Cero tareas bloqueantes; publicar mediante orquestador |

Este orden define dependencias de integración, no autorización de despliegues parciales. Los contratos internos añaden grupo obligatorio en Repository y dependencias en Services; por ello se declara secuencia con cambio de contratos, sin afirmar compatibilidad de binarios intermedios. No desplegar hasta la integración completa. Models, Repository y Services contienen implementación; Core coordina e integra. API y DTOs permanecen solo en trazabilidad: DI y controladores actuales ya son compatibles y fueron verificados. La decisión final de 3.5 conserva HTTP y excluye cambios de frontend.

Las fases `bridge` y `cleanup` identifican cambios reales: Models introduce el contrato común sin eliminar los constructores de conectores, y Services retira las decisiones y normalización paralelas cuando ambos consumidores adoptan ese contrato. No se crean PR vacíos para satisfacer el gate. La compatibilidad HTTP permanece; no se promete ejecución de combinaciones intermedias de versiones internas.

### Evidencia y acuerdo final de 3.5

Ver Docs/Workflow/Terminar/Core/SCRUM-421-unificar-resolucion-ruta-flujo/03-Identidad-Conector-Y-Destinatario.md. Altas con LastInsertedId, extremos inmóviles y eliminación por ID respaldan el reemplazo administrativo. Los flags se actualizan y se reevalúan. El usuario confirmó que cambiar el grupo responsable también requiere eliminar primero el conector, aunque SQL permita otra cosa. Se conserva el motor y se rechaza el ID eliminado; no hay ampliación HTTP/frontend.
