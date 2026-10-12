## Context

- Jira issue key: SCRUM-417
- Jira summary: TERMINAR-TAREA-ACTIVA-ENVIAR-GESTION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-417

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 13 — Activar el gateway real de política Workflow para Radicación ROL ESPERADO Actúa como arquitecto y desarrollador backend senior .NET 10 especializado en Workflow, Radicación, Dapper, autorización, contratos entre módulos y pruebas de regresión. Realiza un cambio focal y de bajo riesgo sobre la política de terminación ya existente. Antes de modificar código: Inspecciona completamente la política moderna de Radicación y el módulo Workflow/Terminar . Confirma las rutas físicas de los repositorios satélite. Revisa las pruebas actuales y las decisiones técnicas documentadas. Contrasta en sólo lectura la conducta relevante del repositorio legacy. No supongas que activar DI basta para completar Enviar a gestión . CONTEXTO La API ya expone la política declarativa: GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion La matriz vigente es: Configuración efectiva Modo util_tipo_modulo_envio = 2 y requiere_respuesta = 1 WorkflowManagedDestination util_tipo_modulo_envio = 2 y requiere_respuesta != 1 WorkflowConnectorSelection util_tipo_modulo_envio = 3 CloseRadication El servicio de Radicación ya valida pertenencia, estado disponible, coherencia de plantilla, modalidad e identificador positivo de tarea. Sin embargo, el composition root registra actualmente: IWorkflowTerminationPolicyGateway
  -> UnavailableWorkflowTerminationPolicyGateway Como resultado, toda modalidad Workflow falla cerrada aunque la tarea y la política sean válidas. Esta implementación debe reemplazar ese adaptador temporal por un gateway real que integre Radicación con las capacidades autorizativas de Workflow/Terminar , sin replicar reglas en controllers ni confiar en datos del navegador. RELACIÓN CON “COMPLETAR ENVIAR A GESTIÓN” Esta tarea es complementaria de la implementación específica de Enviar a gestión : Este prompt implementa el gateway, su autorización, la validación de tarea y el despacho por modalidad. La capacidad complementaria implementa la resolución completa del destinatario gestionado, el token de preview y su revalidación durante el POST. El gateway debe consumir esa capacidad mediante un contrato interno; no duplicar sus consultas ni su algoritmo. WorkflowManagedDestination sólo se devuelve como éxito cuando la capacidad complementaria está realmente implementada y es ejecutable de extremo a extremo. Si esa dependencia todavía no existe o no puede producir un token válido para el comando, fallar cerrado con WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE . No generar tokens ficticios, no devolver un destino parcial y no habilitar un botón que el POST actual no pueda ejecutar. OBJETIVO Implementar y registrar un IWorkflowTerminationPolicyGateway real para que: Valide el request interno y los alias confiables. Resuelva la identidad Workflow relacionada con el usuario de gestión. Verifique que la tarea indicada exista, esté seleccionada, activa y pertenezca al usuario Workflow efectivo. Para WorkflowConnectorSelection , devuelva exclusivamente la referencia segura al preview de conectores de la tarea. Para WorkflowManagedDestination , delegue en la capacidad gestionada compartida, la cual valida radicado, plantilla, respuesta, aprobaciones y destino, y produce un token que el comando pueda revalidar. Falla cerrado ante ausencia, ambigüedad, cambio de estado o configuración incompleta. Reemplace en DI el adaptador temporal únicamente cuando las dependencias requeridas estén registradas y probadas. EVIDENCIA MODERNA OBLIGATORIA Revisar como mínimo: D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Models/
  Models/Radicacion/Terminar/RadicationCompletionPolicyModels.cs
  Models/Workflow/Terminar/CompleteWorkflowTaskModels.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/
  Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs
  Service/Radicacion/Terminar/UnavailableWorkflowTerminationPolicyGateway.cs
  Service/Workflow/Terminar/WorkflowPreviewAuthorizationService.cs
  Service/Workflow/Terminar/ConsultarTransicionesDisponiblesService.cs
  Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Repository/
  Repositorio/Radicacion/Terminar/RadicationCompletionPolicyRepository.cs
  Repositorio/Workflow/Terminar/WorkflowTerminationPreparationTaskRepository.cs
  Repositorio/Workflow/Terminar/WorkflowVirtualDestinationRepository.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api/
  Infrastructure/DependencyInjection/RadicacionTerminarServiceCollectionExtensions.cs
  Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs
  Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs Confirmar expresamente antes de implementar: La política exige TaskId + TransitionsPreviewUri para selección de conector. La política exige TaskId + DestinationLabel + PreviewToken + CommandUri para destino gestionado. El POST acepta superficialmente policyVersion y managedDestinationPreviewToken . La preparación actual puede rechazar la selección gestionada si la capacidad complementaria aún no fue implementada. Los tests actuales de política usan un mock del gateway y no demuestran integración real ni resolución de destino. EVIDENCIA LEGACY OBLIGATORIA — SÓLO LECTURA Consultar como evidencia funcional, sin copiar código: D:/imagenesda/DocuachiNet/DocuArchiNet/workflow/ClassWorkflow.vb
  Auto_terminar_flujo_documental

D:/imagenesda/DocuachiNet/DocuArchiNet/radicador/
  WebFormRadicacionEntrante.aspx.vb
  ClassRaSolicitudesAprobacion.vb

D:/imagenesda/DocuachiNet/DocuArchiNet/Gestion/Classgestionrespuesta.vb

D:/imagenesda/DocuachiNet/DocuArchiNet/workflow/
  Class_usuario_workflow.vb
  Class_Listado_Actividades_workflow.vb La evidencia legacy demuestra que Enviar a gestión valida, entre otros elementos: tarea seleccionada y radicado relacionado
  -> respuesta perteneciente al usuario, cuando corresponda
  -> requisitos efectivos de confirmación/respuesta
  -> ausencia de aprobaciones pendientes
  -> plantilla concreta del radicado
  -> destinatario configurado en esa plantilla
  -> relación única con usuario Workflow activo
  -> grupo Workflow
  -> actividad destino
  -> presentación del destino
  -> confirmación humana
  -> revalidación antes de terminar No reducir “respuesta válida” a comprobar únicamente que una fecha no sea nula. DIFERENCIA CRÍTICA DEL DESTINO EXISTENTE No reutilizar ciegamente WorkflowVirtualDestinationRepository para representar Auto_terminar . La modalidad ResponsibleUser moderna consulta actualmente un campo de responsable interno, mientras que el Auto_terminar_flujo_documental legacy resuelve el destinatario gestionado mediante otra relación de la plantilla. Además, no están demostradas como idénticas las reglas de grupo, ruta y actividad. Antes de compartir código: Probar que la semántica y las columnas son equivalentes, o Crear un resolvedor específico para destino gestionado, reutilizando sólo piezas cuya equivalencia esté comprobada. Nunca cambiar la semántica de ResponsibleUser para hacerla coincidir accidentalmente con Enviar a gestión . CONTRATO INTERNO REQUERIDO Revisar y ampliar WorkflowTerminationPolicyRequest para que el gateway disponga del contexto confiable necesario. Debe transportar, como mínimo, si no existe un contexto equivalente ya aprobado: IdEstadoRadicado
IdTareaWorkflow
IdPlantilla
IdTipoDocEntrante
IdUsuarioGestion
DefaultRadicacionAlias
DefaultWorkflowAlias
RequestId
Mode Estos datos provienen de la política, claims y persistencia del servidor. No se agregan al request HTTP ni se aceptan desde el frontend como autoridad. El resultado del gateway debe mantener el contrato seguro existente: WorkflowConnectorSelection
  -> TaskId
  -> TransitionsPreviewUri

WorkflowManagedDestination
  -> TaskId
  -> DestinationLabel
  -> PreviewToken
  -> CommandUri No exponer usuario destino, grupo, actividad, ruta, alias, nombres de tabla ni campos internos como datos autoritativos para el cliente. ALGORITMO DEL GATEWAY Validación común validar request interno y modo soportado
  -> validar alias confiables
  -> resolver relación Gestión -> Workflow de forma única
  -> cargar exactamente un estado activo y seleccionado de la tarea
  -> resolver propietario Workflow efectivo
  -> comprobar pertenencia al usuario autenticado
  -> comprobar correspondencia tarea <-> estado de Radicación
  -> despachar por Mode No basta con comprobar que idTarea > 0 . WorkflowConnectorSelection Para este modo: Reutilizar la misma autorización y semántica de tarea activa que usa el preview. No consultar ni materializar conectores dentro de la política de Radicación si el endpoint canónico de preview es quien los entrega. Devolver URI relativa construida exclusivamente desde la tarea validada: /api/workflow/tareas/{idTarea}/transiciones No devolver un subconjunto fijo, un máximo artificial ni conectores calculados por el frontend. No aceptar usuario, grupo, ruta o actividad desde el consumidor. WorkflowManagedDestination Para este modo: Invocar un servicio interno compartido de preview de destino gestionado. Ese servicio debe ser la misma fuente funcional que la ejecución vuelve a consultar. Requerir respuesta/aprobaciones válidas, destino único y comando ejecutable. Devolver únicamente una etiqueta informativa y un token opaco. No confiar en la etiqueta durante la ejecución. No construir el token en el gateway si existe un emisor/validador compartido. Si la ejecución gestionada aún no está implementada, devolver fallo cerrado. La implementación complementaria debe garantizar que el token quede ligado, como mínimo, a tarea, estado/version, actor, estado de Radicación, modalidad, destino, versión de política y expiración. El POST vuelve a resolver y comparar; nunca usa el contenido enviado por el frontend como destino autoritativo. DISEÑO Y SEPARACIÓN DE RESPONSABILIDADES Crear una implementación con nombre explícito, por ejemplo: WorkflowTerminationPolicyGateway El nombre final debe seguir las convenciones reales del repositorio. El gateway es un adaptador/orquestador. No debe convertirse en una clase monolítica con SQL, mapeo HTTP, emisión criptográfica, reglas de respuesta y ejecución Workflow. Debe depender de servicios/repositorios especializados existentes o nuevos: Autorización/identidad Workflow. Lectura de tarea activa seleccionada. Relación tarea–Radicación. Preview de selección de conectores. Preview de destino gestionado. Catálogo estable de errores. Controllers no acceden directamente a esos repositorios. REGISTRO DE DEPENDENCIAS En RadicacionTerminarServiceCollectionExtensions : Sustituir UnavailableWorkflowTerminationPolicyGateway por la implementación real. Registrar sus dependencias en la extensión modular correcta. No agregar registros dispersos directamente en Program.cs . Evitar registros duplicados entre AddRadicacionTerminar y AddWorkflowTerminar . Comprobar mediante prueba de DI que todos los servicios pueden resolverse para cada motor de base soportado. No eliminar necesariamente la clase UnavailableWorkflowTerminationPolicyGateway si todavía funciona como fallback explícito para una configuración deshabilitada. Si se conserva, no debe ser el registro productivo predeterminado después de activar la capacidad. ERRORES Y FALLA CERRADA Mapear de forma estable, sin filtrar existencia o infraestructura: Condición Resultado esperado Identidad no autorizada RADICACION_COMPLETION_ACCESS_DENIED o equivalente vigente Tarea ausente, cerrada, no seleccionada o cambió de versión WORKFLOW_TASK_NOT_ACTIVE Relación tarea–radicado ausente o ambigua conflicto/configuración incompleta segura Preview de conectores no disponible configuración Workflow incompleta Respuesta incompleta error funcional específico o destino gestionado no disponible Aprobaciones pendientes error funcional específico o destino gestionado no disponible Destinatario, relación, grupo o actividad ausente/ambigua WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE Token no emitible o ejecución gestionada no disponible WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE Token vencido/alterado al ejecutar WORKFLOW_COMPLETION_PREVIEW_TOKEN_INVALID Actualizar el mapeo de errores de la política si hoy colapsa una condición relevante en un código incorrecto. Mantener UserMessage , requestId y logs sanitizados. RESTRICCIONES CRÍTICAS No modificar frontend. No implementar CloseRadication en este ticket. No crear ni asociar tareas Workflow desde la consulta de política. No degradar WorkflowManagedDestination a selección de conectores cuando falle. No degradar selección de conectores a destino gestionado. No confiar en idTarea , alias, usuario, grupo, actividad, ruta, plantilla o destino enviados por navegador. No devolver IDs internos de destino como autoridad del cliente. No portar WebForms, Session , HttpContext.Current , DataSet , SQL concatenado ni clases VB. No introducir acceso directo a Radicación desde el controller Workflow. No duplicar las reglas de preview y ejecución en dos implementaciones divergentes. No inventar un idConector para Enviar a gestión . No alterar la rama manual probada del POST salvo la mínima integración explícita que requiera la capacidad complementaria. No habilitar WorkflowManagedDestination mientras su POST continúe rechazando esa selección. Propagar CancellationToken en toda la cadena. PRUEBAS OBLIGATORIAS Gateway Cubrir como mínimo: Request interno inválido: falla sin consultar persistencia. Alias Workflow ausente: falla cerrada. Relación Gestión–Workflow inexistente o ambigua: acceso/configuración denegada. Tarea inexistente, cerrada, no seleccionada o duplicada: no entrega capacidad. Tarea perteneciente a otro usuario Workflow: acceso denegado. Relación tarea–estado de Radicación ausente o ambigua: falla cerrada. WorkflowConnectorSelection válido: retorna tarea y URI canónica. WorkflowConnectorSelection no consulta ni ejecuta la capacidad gestionada. WorkflowManagedDestination válido: delega exactamente una vez al resolvedor gestionado y mapea etiqueta, token y URI. WorkflowManagedDestination sin capacidad complementaria ejecutable: no retorna éxito parcial. Modo desconocido: falla cerrado. Cancelación: propaga OperationCanceledException . Integración con política de Radicación Demostrar: Módulo 2 sin respuesta retorna WorkflowConnectorSelection cuando la tarea es válida. Módulo 2 con respuesta retorna WorkflowManagedDestination sólo cuando el preview gestionado es ejecutable. Un fallo gestionado no degrada a WorkflowConnectorSelection . Módulo 3 no invoca el gateway Workflow. IdTareaWorkflow <= 0 no habilita acciones Workflow. El usuario no propietario no provoca consultas Workflow. No hay escrituras en Workflow, Radicación, auditoría, idempotencia, outbox o notificaciones durante la consulta. DI y regresión Verificar que IWorkflowTerminationPolicyGateway resuelve a la implementación real. Verificar que la gráfica completa de dependencias se construye. Mantener las pruebas existentes de preview y terminación manual. Si la capacidad gestionada ya fue implementada, agregar prueba extremo a extremo de preview → confirmación → revalidación, sin confiar en destino del cliente. VERIFICACIÓN TÉCNICA Ejecutar como mínimo los filtros reales equivalentes a: dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RadicationCompletionPolicy"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~WorkflowPreview"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~WorkflowTerminationPolicyGateway" Compilar todos los proyectos satélite modificados y el host en orden de dependencia. Reportar comandos exactos, proyectos, pruebas aprobadas/fallidas/omitidas y cualquier limitación reproducible. DOCUMENTACIÓN Actualizar la documentación técnica existente de Radicación/TerminarTarea y Workflow/Terminar. Registrar: Implementación real registrada para el gateway. Fuentes de autorización y pertenencia. Diferencia entre selección de conectores y destino gestionado. Dependencia explícita con la capacidad Enviar a gestión . Condición de activación: no anunciar una modalidad no ejecutable. Errores y estrategia de falla cerrada. Evidencia de pruebas. No crear una arquitectura documental paralela si ya existe un documento canónico. CRITERIOS DE ACEPTACIÓN IWorkflowTerminationPolicyGateway ya no usa el adaptador indisponible como registro productivo predeterminado. El gateway valida identidad, tarea activa, propietario y relación con Radicación. WorkflowConnectorSelection entrega la URI canónica sólo para una tarea autorizada. El gateway no materializa ni limita conectores que pertenecen al preview canónico. WorkflowManagedDestination delega en una capacidad compartida y ejecutable; no contiene reglas duplicadas. El modo gestionado no se anuncia con token ficticio ni mientras el POST lo rechace. Respuesta, aprobaciones, plantilla y destino se validan con datos del servidor en la capacidad complementaria. No se envían usuario, grupo ni actividad destino como autoridad del frontend. No existe degradación automática entre modalidades. No hay escrituras durante la consulta de política. DI, build y pruebas focales finalizan correctamente. La ejecución manual existente conserva su comportamiento. FUERA DE ALCANCE Implementar el comando CloseRadication . Cambiar la matriz funcional de módulos 2 y 3. Modificar TomarRadicadoPendiente . Crear tareas Workflow durante la consulta. Reescribir el motor completo de terminación. Corregir reglas no relacionadas de conectores. Cambiar el contrato del frontend fuera de los campos declarativos ya aprobados. Ejecutar pruebas contra producción. ENTREGABLE FINAL Entregar: Lista de archivos modificados por repositorio. Implementación y registro DI del gateway real. Evidencia de autorización, tarea activa y relación tarea–Radicación. Evidencia del modo WorkflowConnectorSelection funcional. Evidencia de integración o falla cerrada de WorkflowManagedDestination . Confirmación de que no se inventan destino, conector ni token. Resultados de build y pruebas focales. Documentación actualizada y riesgos residuales.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-417-terminar-tarea-activa-enviar-gestion.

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