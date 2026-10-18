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

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-421-terminar-tarea-unificar-resolucion-ruta.

## PR Composition Strategy

Strategy: pending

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

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |