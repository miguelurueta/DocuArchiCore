# Prompt 13 — Activar el gateway real de política Workflow para Radicación

## ROL ESPERADO

Actúa como arquitecto y desarrollador backend senior .NET 10 especializado en Workflow,
Radicación, Dapper, autorización, contratos entre módulos y pruebas de regresión. Realiza
un cambio focal y de bajo riesgo sobre la política de terminación ya existente.

Antes de modificar código:

1. Inspecciona completamente la política moderna de Radicación y el módulo
   `Workflow/Terminar`.
2. Confirma las rutas físicas de los repositorios satélite.
3. Revisa las pruebas actuales y las decisiones técnicas documentadas.
4. Contrasta en sólo lectura la conducta relevante del repositorio legacy.
5. No supongas que activar DI basta para completar `Enviar a gestión`.

## CONTEXTO

La API ya expone la política declarativa:

```http
GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion
```

La matriz vigente es:

| Configuración efectiva | Modo |
|---|---|
| `util_tipo_modulo_envio = 2` y `requiere_respuesta = 1` | `WorkflowManagedDestination` |
| `util_tipo_modulo_envio = 2` y `requiere_respuesta != 1` | `WorkflowConnectorSelection` |
| `util_tipo_modulo_envio = 3` | `CloseRadication` |

El servicio de Radicación ya valida pertenencia, estado disponible, coherencia de
plantilla, modalidad e identificador positivo de tarea. Sin embargo, el composition
root registra actualmente:

```text
IWorkflowTerminationPolicyGateway
  -> UnavailableWorkflowTerminationPolicyGateway
```

Como resultado, toda modalidad Workflow falla cerrada aunque la tarea y la política
sean válidas.

Esta implementación debe reemplazar ese adaptador temporal por un gateway real que
integre Radicación con las capacidades autorizativas de `Workflow/Terminar`, sin
replicar reglas en controllers ni confiar en datos del navegador.

## RELACIÓN CON “COMPLETAR ENVIAR A GESTIÓN”

Esta tarea es complementaria de la implementación específica de `Enviar a gestión`:

- Este prompt implementa el gateway, su autorización, la validación de tarea y el
  despacho por modalidad.
- La capacidad complementaria implementa la resolución completa del destinatario
  gestionado, el token de preview y su revalidación durante el POST.
- El gateway debe consumir esa capacidad mediante un contrato interno; no duplicar
  sus consultas ni su algoritmo.
- `WorkflowManagedDestination` sólo se devuelve como éxito cuando la capacidad
  complementaria está realmente implementada y es ejecutable de extremo a extremo.
- Si esa dependencia todavía no existe o no puede producir un token válido para el
  comando, fallar cerrado con `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE`.

No generar tokens ficticios, no devolver un destino parcial y no habilitar un botón
que el POST actual no pueda ejecutar.

## OBJETIVO

Implementar y registrar un `IWorkflowTerminationPolicyGateway` real para que:

1. Valide el request interno y los alias confiables.
2. Resuelva la identidad Workflow relacionada con el usuario de gestión.
3. Verifique que la tarea indicada exista, esté seleccionada, activa y pertenezca al
   usuario Workflow efectivo.
4. Para `WorkflowConnectorSelection`, devuelva exclusivamente la referencia segura al
   preview de conectores de la tarea.
5. Para `WorkflowManagedDestination`, delegue en la capacidad gestionada compartida,
   la cual valida radicado, plantilla, respuesta, aprobaciones y destino, y produce un
   token que el comando pueda revalidar.
6. Falla cerrado ante ausencia, ambigüedad, cambio de estado o configuración incompleta.
7. Reemplace en DI el adaptador temporal únicamente cuando las dependencias requeridas
   estén registradas y probadas.

## EVIDENCIA MODERNA OBLIGATORIA

Revisar como mínimo:

```text
D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Models/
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
  Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs
```

Confirmar expresamente antes de implementar:

- La política exige `TaskId + TransitionsPreviewUri` para selección de conector.
- La política exige `TaskId + DestinationLabel + PreviewToken + CommandUri` para
  destino gestionado.
- El POST acepta superficialmente `policyVersion` y
  `managedDestinationPreviewToken`.
- La preparación actual puede rechazar la selección gestionada si la capacidad
  complementaria aún no fue implementada.
- Los tests actuales de política usan un mock del gateway y no demuestran integración
  real ni resolución de destino.

## EVIDENCIA LEGACY OBLIGATORIA — SÓLO LECTURA

Consultar como evidencia funcional, sin copiar código:

```text
D:/imagenesda/DocuachiNet/DocuArchiNet/workflow/ClassWorkflow.vb
  Auto_terminar_flujo_documental

D:/imagenesda/DocuachiNet/DocuArchiNet/radicador/
  WebFormRadicacionEntrante.aspx.vb
  ClassRaSolicitudesAprobacion.vb

D:/imagenesda/DocuachiNet/DocuArchiNet/Gestion/Classgestionrespuesta.vb

D:/imagenesda/DocuachiNet/DocuArchiNet/workflow/
  Class_usuario_workflow.vb
  Class_Listado_Actividades_workflow.vb
```

La evidencia legacy demuestra que `Enviar a gestión` valida, entre otros elementos:

```text
tarea seleccionada y radicado relacionado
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
  -> revalidación antes de terminar
```

No reducir “respuesta válida” a comprobar únicamente que una fecha no sea nula.

## DIFERENCIA CRÍTICA DEL DESTINO EXISTENTE

No reutilizar ciegamente `WorkflowVirtualDestinationRepository` para representar
`Auto_terminar`.

La modalidad `ResponsibleUser` moderna consulta actualmente un campo de responsable
interno, mientras que el `Auto_terminar_flujo_documental` legacy resuelve el
destinatario gestionado mediante otra relación de la plantilla. Además, no están
demostradas como idénticas las reglas de grupo, ruta y actividad.

Antes de compartir código:

1. Probar que la semántica y las columnas son equivalentes, o
2. Crear un resolvedor específico para destino gestionado, reutilizando sólo piezas
   cuya equivalencia esté comprobada.

Nunca cambiar la semántica de `ResponsibleUser` para hacerla coincidir accidentalmente
con `Enviar a gestión`.

## CONTRATO INTERNO REQUERIDO

Revisar y ampliar `WorkflowTerminationPolicyRequest` para que el gateway disponga del
contexto confiable necesario. Debe transportar, como mínimo, si no existe un contexto
equivalente ya aprobado:

```text
IdEstadoRadicado
IdTareaWorkflow
IdPlantilla
IdTipoDocEntrante
IdUsuarioGestion
DefaultRadicacionAlias
DefaultWorkflowAlias
RequestId
Mode
```

Estos datos provienen de la política, claims y persistencia del servidor. No se agregan
al request HTTP ni se aceptan desde el frontend como autoridad.

El resultado del gateway debe mantener el contrato seguro existente:

```text
WorkflowConnectorSelection
  -> TaskId
  -> TransitionsPreviewUri

WorkflowManagedDestination
  -> TaskId
  -> DestinationLabel
  -> PreviewToken
  -> CommandUri
```

No exponer usuario destino, grupo, actividad, ruta, alias, nombres de tabla ni campos
internos como datos autoritativos para el cliente.

## ALGORITMO DEL GATEWAY

### Validación común

```text
validar request interno y modo soportado
  -> validar alias confiables
  -> resolver relación Gestión -> Workflow de forma única
  -> cargar exactamente un estado activo y seleccionado de la tarea
  -> resolver propietario Workflow efectivo
  -> comprobar pertenencia al usuario autenticado
  -> comprobar correspondencia tarea <-> estado de Radicación
  -> despachar por Mode
```

No basta con comprobar que `idTarea > 0`.

### `WorkflowConnectorSelection`

Para este modo:

- Reutilizar la misma autorización y semántica de tarea activa que usa el preview.
- No consultar ni materializar conectores dentro de la política de Radicación si el
  endpoint canónico de preview es quien los entrega.
- Devolver URI relativa construida exclusivamente desde la tarea validada:

```text
/api/workflow/tareas/{idTarea}/transiciones
```

- No devolver un subconjunto fijo, un máximo artificial ni conectores calculados por
  el frontend.
- No aceptar usuario, grupo, ruta o actividad desde el consumidor.

### `WorkflowManagedDestination`

Para este modo:

- Invocar un servicio interno compartido de preview de destino gestionado.
- Ese servicio debe ser la misma fuente funcional que la ejecución vuelve a consultar.
- Requerir respuesta/aprobaciones válidas, destino único y comando ejecutable.
- Devolver únicamente una etiqueta informativa y un token opaco.
- No confiar en la etiqueta durante la ejecución.
- No construir el token en el gateway si existe un emisor/validador compartido.
- Si la ejecución gestionada aún no está implementada, devolver fallo cerrado.

La implementación complementaria debe garantizar que el token quede ligado, como
mínimo, a tarea, estado/version, actor, estado de Radicación, modalidad, destino,
versión de política y expiración. El POST vuelve a resolver y comparar; nunca usa el
contenido enviado por el frontend como destino autoritativo.

## DISEÑO Y SEPARACIÓN DE RESPONSABILIDADES

Crear una implementación con nombre explícito, por ejemplo:

```text
WorkflowTerminationPolicyGateway
```

El nombre final debe seguir las convenciones reales del repositorio.

El gateway es un adaptador/orquestador. No debe convertirse en una clase monolítica
con SQL, mapeo HTTP, emisión criptográfica, reglas de respuesta y ejecución Workflow.
Debe depender de servicios/repositorios especializados existentes o nuevos:

- Autorización/identidad Workflow.
- Lectura de tarea activa seleccionada.
- Relación tarea–Radicación.
- Preview de selección de conectores.
- Preview de destino gestionado.
- Catálogo estable de errores.

Controllers no acceden directamente a esos repositorios.

## REGISTRO DE DEPENDENCIAS

En `RadicacionTerminarServiceCollectionExtensions`:

- Sustituir `UnavailableWorkflowTerminationPolicyGateway` por la implementación real.
- Registrar sus dependencias en la extensión modular correcta.
- No agregar registros dispersos directamente en `Program.cs`.
- Evitar registros duplicados entre `AddRadicacionTerminar` y
  `AddWorkflowTerminar`.
- Comprobar mediante prueba de DI que todos los servicios pueden resolverse para cada
  motor de base soportado.

No eliminar necesariamente la clase `UnavailableWorkflowTerminationPolicyGateway` si
todavía funciona como fallback explícito para una configuración deshabilitada. Si se
conserva, no debe ser el registro productivo predeterminado después de activar la
capacidad.

## ERRORES Y FALLA CERRADA

Mapear de forma estable, sin filtrar existencia o infraestructura:

| Condición | Resultado esperado |
|---|---|
| Identidad no autorizada | `RADICACION_COMPLETION_ACCESS_DENIED` o equivalente vigente |
| Tarea ausente, cerrada, no seleccionada o cambió de versión | `WORKFLOW_TASK_NOT_ACTIVE` |
| Relación tarea–radicado ausente o ambigua | conflicto/configuración incompleta segura |
| Preview de conectores no disponible | configuración Workflow incompleta |
| Respuesta incompleta | error funcional específico o destino gestionado no disponible |
| Aprobaciones pendientes | error funcional específico o destino gestionado no disponible |
| Destinatario, relación, grupo o actividad ausente/ambigua | `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE` |
| Token no emitible o ejecución gestionada no disponible | `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE` |
| Token vencido/alterado al ejecutar | `WORKFLOW_COMPLETION_PREVIEW_TOKEN_INVALID` |

Actualizar el mapeo de errores de la política si hoy colapsa una condición relevante en
un código incorrecto. Mantener `UserMessage`, `requestId` y logs sanitizados.

## RESTRICCIONES CRÍTICAS

- No modificar frontend.
- No implementar `CloseRadication` en este ticket.
- No crear ni asociar tareas Workflow desde la consulta de política.
- No degradar `WorkflowManagedDestination` a selección de conectores cuando falle.
- No degradar selección de conectores a destino gestionado.
- No confiar en `idTarea`, alias, usuario, grupo, actividad, ruta, plantilla o destino
  enviados por navegador.
- No devolver IDs internos de destino como autoridad del cliente.
- No portar WebForms, `Session`, `HttpContext.Current`, `DataSet`, SQL concatenado ni
  clases VB.
- No introducir acceso directo a Radicación desde el controller Workflow.
- No duplicar las reglas de preview y ejecución en dos implementaciones divergentes.
- No inventar un `idConector` para `Enviar a gestión`.
- No alterar la rama manual probada del POST salvo la mínima integración explícita que
  requiera la capacidad complementaria.
- No habilitar `WorkflowManagedDestination` mientras su POST continúe rechazando esa
  selección.
- Propagar `CancellationToken` en toda la cadena.

## PRUEBAS OBLIGATORIAS

### Gateway

Cubrir como mínimo:

1. Request interno inválido: falla sin consultar persistencia.
2. Alias Workflow ausente: falla cerrada.
3. Relación Gestión–Workflow inexistente o ambigua: acceso/configuración denegada.
4. Tarea inexistente, cerrada, no seleccionada o duplicada: no entrega capacidad.
5. Tarea perteneciente a otro usuario Workflow: acceso denegado.
6. Relación tarea–estado de Radicación ausente o ambigua: falla cerrada.
7. `WorkflowConnectorSelection` válido: retorna tarea y URI canónica.
8. `WorkflowConnectorSelection` no consulta ni ejecuta la capacidad gestionada.
9. `WorkflowManagedDestination` válido: delega exactamente una vez al resolvedor
   gestionado y mapea etiqueta, token y URI.
10. `WorkflowManagedDestination` sin capacidad complementaria ejecutable: no retorna
    éxito parcial.
11. Modo desconocido: falla cerrado.
12. Cancelación: propaga `OperationCanceledException`.

### Integración con política de Radicación

Demostrar:

1. Módulo 2 sin respuesta retorna `WorkflowConnectorSelection` cuando la tarea es
   válida.
2. Módulo 2 con respuesta retorna `WorkflowManagedDestination` sólo cuando el preview
   gestionado es ejecutable.
3. Un fallo gestionado no degrada a `WorkflowConnectorSelection`.
4. Módulo 3 no invoca el gateway Workflow.
5. `IdTareaWorkflow <= 0` no habilita acciones Workflow.
6. El usuario no propietario no provoca consultas Workflow.
7. No hay escrituras en Workflow, Radicación, auditoría, idempotencia, outbox o
   notificaciones durante la consulta.

### DI y regresión

- Verificar que `IWorkflowTerminationPolicyGateway` resuelve a la implementación real.
- Verificar que la gráfica completa de dependencias se construye.
- Mantener las pruebas existentes de preview y terminación manual.
- Si la capacidad gestionada ya fue implementada, agregar prueba extremo a extremo de
  preview → confirmación → revalidación, sin confiar en destino del cliente.

## VERIFICACIÓN TÉCNICA

Ejecutar como mínimo los filtros reales equivalentes a:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RadicationCompletionPolicy"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~WorkflowPreview"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~WorkflowTerminationPolicyGateway"
```

Compilar todos los proyectos satélite modificados y el host en orden de dependencia.
Reportar comandos exactos, proyectos, pruebas aprobadas/fallidas/omitidas y cualquier
limitación reproducible.

## DOCUMENTACIÓN

Actualizar la documentación técnica existente de Radicación/TerminarTarea y
Workflow/Terminar. Registrar:

- Implementación real registrada para el gateway.
- Fuentes de autorización y pertenencia.
- Diferencia entre selección de conectores y destino gestionado.
- Dependencia explícita con la capacidad `Enviar a gestión`.
- Condición de activación: no anunciar una modalidad no ejecutable.
- Errores y estrategia de falla cerrada.
- Evidencia de pruebas.

No crear una arquitectura documental paralela si ya existe un documento canónico.

## CRITERIOS DE ACEPTACIÓN

- `IWorkflowTerminationPolicyGateway` ya no usa el adaptador indisponible como registro
  productivo predeterminado.
- El gateway valida identidad, tarea activa, propietario y relación con Radicación.
- `WorkflowConnectorSelection` entrega la URI canónica sólo para una tarea autorizada.
- El gateway no materializa ni limita conectores que pertenecen al preview canónico.
- `WorkflowManagedDestination` delega en una capacidad compartida y ejecutable; no
  contiene reglas duplicadas.
- El modo gestionado no se anuncia con token ficticio ni mientras el POST lo rechace.
- Respuesta, aprobaciones, plantilla y destino se validan con datos del servidor en la
  capacidad complementaria.
- No se envían usuario, grupo ni actividad destino como autoridad del frontend.
- No existe degradación automática entre modalidades.
- No hay escrituras durante la consulta de política.
- DI, build y pruebas focales finalizan correctamente.
- La ejecución manual existente conserva su comportamiento.

## FUERA DE ALCANCE

- Implementar el comando `CloseRadication`.
- Cambiar la matriz funcional de módulos 2 y 3.
- Modificar `TomarRadicadoPendiente`.
- Crear tareas Workflow durante la consulta.
- Reescribir el motor completo de terminación.
- Corregir reglas no relacionadas de conectores.
- Cambiar el contrato del frontend fuera de los campos declarativos ya aprobados.
- Ejecutar pruebas contra producción.

## ENTREGABLE FINAL

Entregar:

1. Lista de archivos modificados por repositorio.
2. Implementación y registro DI del gateway real.
3. Evidencia de autorización, tarea activa y relación tarea–Radicación.
4. Evidencia del modo `WorkflowConnectorSelection` funcional.
5. Evidencia de integración o falla cerrada de `WorkflowManagedDestination`.
6. Confirmación de que no se inventan destino, conector ni token.
7. Resultados de build y pruebas focales.
8. Documentación actualizada y riesgos residuales.
