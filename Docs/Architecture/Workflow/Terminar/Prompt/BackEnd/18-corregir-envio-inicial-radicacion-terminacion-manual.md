# Prompt 18 — Corregir envío inicial de Radicación en terminación manual

Fecha: 2026-10-30. Estado: prompt de implementación posterior; sin cambio runtime, reparación histórica ni ticket creado por este documento. Asignar un SCRUM nuevo.

## ROL ESPERADO

Actúa como arquitecto backend senior .NET de Workflow/Radicación. Inspecciona código, consumidores, pruebas e instrucciones locales. Corrige el POST reutilizando preparación y motor existentes; conserva cambios ajenos.

## CONTEXTO Y EVIDENCIA A REVALIDAR

El motor de terminación ya cierra el estado origen, crea el estado siguiente/final correspondiente, puede actualizar Radicación y registra auditoría/idempotencia en una transacción elegible. La actualización DA no aplica a todas las terminaciones: depende de un plan confiable.

El código revisado presenta estas diferencias:

| Rama | Preparación actual |
|---|---|
| Manual Normal | Rechaza `task.RadicacionActivityState != 0`; devuelve `RadicacionAlias = null`, `RequiresRadicacionUpdate = false`, `RadicacionTransition = null`. |
| Manual Final | Mismo rechazo y ausencia de plan DA; construye su StateInstruction final específica. |
| ManagedDestination | Resuelve Radicación con estado esperado 0 y destino 2; entrega alias, transición y RequiresRadicacionUpdate=true. Conserva sus reglas de respuesta/token. |

`RadicacionActivityState` proyecta `estados_tarea_workflow.ESTADO_ACTIVIDA_MODULO_RAD`. No es el campo dinámico `DAT.estado_modulo_radicado` ni `ESTADO_TAREA`. El marcador 1 identifica el contexto operativo de Radicación, pero no basta para demostrar pertenencia o autorización. El alta moderna puede tener marcador 0, y el legado contiene otra escritura administrativa que copia configuración de respuesta a ese marcador; no usarlo como única fuente de la decisión.

`DapperCrudWorkflowTaskTransitionStore.CloseAsync` ya escribe `FECHA_FIN` y marcador 0 en el estado cerrado. Los planes manuales Normal/Final y el gestionado preparan marcador 0 para el siguiente estado. Esta persistencia no debe reimplementarse ni anticiparse en un GET.

El store DA existente actualiza únicamente `ra_rad_estados_modulo_radicacion.estado`, condicionado por id_estado_radicado, id_tarea_workflow y estado esperado. El repositorio exige una fila afectada. Si RequiresRadicacionUpdate=false, no ejecuta ese update.

## OBJETIVO Y ALCANCE

Corregir la preparación manual por conector del endpoint existente:

En este prompt, ManualConnector incluye **envío por Ruta y envío por Flujo**, ambos con selección de conector. Ruta/Flujo determina la fuente de conectores; el contexto inicial de Radicación determina si se prepara DA 0 -> 2. Esta obligación aplica a ambos orígenes y a sus operaciones Normal/Final.

```http
POST /api/workflow/tareas/{idTarea}/terminaciones
```

1. Retirar los dos rechazos automáticos basados exclusivamente en `RadicacionActivityState != 0`, en ramas manuales Normal y Final.
2. Identificar y autorizar en servidor el envío inicial desde Radicación, tanto por Ruta como por Flujo, y construir en ambos casos el plan DA existente `estado 0 -> 2`. Fuera de ese contexto, conservar la terminación sin actualización DA.
3. Entregar ese plan al motor común para coordinarlo con Workflow, auditoría e idempotencia.
4. Conservar las terminaciones Workflow ordinarias sin actualización DA, y preservar el modo gestionado.

El 0 -> 2 corresponde exclusivamente a `ra_rad_estados_modulo_radicacion.estado`: activo en Radicación -> enviado/terminado en ese módulo. No significa finalizar toda instancia Workflow, cambiar ESTADO_TAREA a 2 ni poner el marcador en 2.

Este corte no construye otro motor, otra API o una selección gestionada ficticia. Mantiene request manual, Idempotency-Key, tokenVersion, conector y contratos. No atribuir a este cambio la implementación original del motor o de ManagedDestination.

## ANTECEDENTES Y LÍMITES ENTRE PROMPTS

Leer los documentos y contrastar su contenido con el checkout; una especificación no prueba implementación:

- [03 — Transición atómica](03-transicion-atomica.md): ya exige actualización DA solo cuando aplica. Reutilizar ese motor.
- [05 — Finalización](05-finalizacion-idempotencia-y-auditoria.md): preservar la semántica final implementada y sus pruebas; no convertirla en una transición Normal.
- [14 — Enviar a gestión](14-completar-enviar-a-gestion.md): ya especifica DA 0 -> 2 para ManagedDestination y conserva la rama manual. No duplicarlo ni trasladar sus requisitos de respuesta al envío manual.
- [16 — Selección Ruta/Flujo compartida](16-unificar-resolucion-ruta-flujo-preview-ejecucion.md): conservar filtros canónicos, selección y autorización de conectores.
- [17 — Diagnóstico de errores](17-corregir-propagacion-diagnostico-errores-terminacion.md): reutilizar la propagación/catálogos ya aplicados; implementar solo las ampliaciones necesarias y verificar ERR-01..08.
- [SCRUM-377: preparación y motor](../../../../../Workflow/Terminar/Core/SCRUM-377-motor-transaccion-atomica-terminar-tarea/10-Preparacion-Server-Side.md) y [SCRUM-418: mutaciones gestionadas](../../../../../Workflow/Terminar/Core/SCRUM-418-terminar-tarea-completar-gestion/03-Cambios-Tecnicos.md).
- [Exploración Radicación, decisión de marcador](../../../../Radicacion/TerminarTarea/Exploracion/DIAGNOSTICO-POLITICA-Y-ENVIO-RADICACION-2026-10-28.md#15-decisión-funcional-retirar-el-rechazo-automático-por-marcador-de-radicación).
- [BE-12: propietario inicial](../../../../Radicacion/Core/PROMPT-12-BE-CORRECCION-PROPIETARIO-INICIAL-TAREA-WORKFLOW.md) y [BE-13: selección al tomar pendiente](../../../../Radicacion/Core/PROMPT-13-BE-NORMALIZAR-SELECCION-WORKFLOW-AL-TOMAR-PENDIENTE.md): trabajos separados; no duplicarlos.

Fuera de alcance: cambiar propietario del alta; normalizar fechas históricas; eliminar FindSelectedActiveAsync; crear preparación de históricas activas sin selección; modificar etiquetas de política, parsing React, contratos de preview o filtros/acceso documental de Gestión de Respuesta; módulo 3/CloseRadication; reasignación, balanceo o lectores documentales nuevos. No modificar el alta para poner marcadores distintos ni reparar tareas del diagnóstico.

## RUTAS CANÓNICAS Y ARQUITECTURA

Rutas relativas al coordinador para inspeccionar:

```text
../MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs
../MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs
../MiApp.Services/Service/Workflow/Terminar/TransitionConnectorResolver.cs
../MiApp.Services/Service/Workflow/Terminar/WorkflowPreviewAuthorizationService.cs
../MiApp.Services/Service/Workflow/Terminar/Errors/WorkflowTerminationErrors.cs
../MiApp.Services/Service/Workflow/Terminar/WorkflowManagedDestinationResolver.cs
../MiApp.Services/Service/Radicacion/Terminar/WorkflowTerminationPolicyGateway.cs
../MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowRadicacionPreparationRepository.cs
../MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowRadicacionTransitionRepository.cs
../MiApp.Repository/Repositorio/Workflow/Terminar/DapperCrudWorkflowTransitionStores.cs
../MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowTerminationPreparationTaskRepository.cs
../MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowSelectedTaskQuery.cs
../MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowSuccessorTaskRepository.cs
../MiApp.Models/Models/Workflow/Terminar/
../MiApp.DTOs/DTOs/Workflow/Terminar/CompleteWorkflowTaskDtos.cs
../DocuArchi.Api/Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs
../DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs
Tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/
```

Antes de editar, localizar las fuentes de identidad, pertenencia y configuración de Radicación que usa la política actual. Las filas proyectadas por WorkflowRadicacionPreparationRepository contienen ID, tarea y estado, pero no demuestran por sí solas propietario del radicado, plantilla, modalidad ni origen inicial. Reutilizar las lecturas/validaciones aptas y ampliar internamente lo mínimo necesario.

Controller: mantener `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI; no SQL ni acceso directo a repositorios, delegar a service/use case. Services decide y compone el plan; Repository persiste mediante DapperCrudEngine + QueryOptions y su variante transaccional. SQL especial de bloqueo parametrizado y encapsulado según proveedor; no introducir Entity Framework.

Para componentes indispensables seguir `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, `MiApp.Services/Service/<Dominio>/<Componente>/`, `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`, `MiApp.Models/Models/<Dominio>/<Componente>/`, concretados en Workflow/Terminar o adaptador de Radicación existente. Sin modelos internos en DTO públicos. DI adicional mediante extension method modular en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`; Program.cs solo llama `builder.Services.Add<Modulo>(builder.Configuration)`, con el módulo real. Documentar funciones, parámetros, retornos y errores.

## REGLAS DE IMPLEMENTACIÓN

### R-01. Retirar el rechazo del marcador sin retirar las demás guardias

Eliminar en ambas ramas manuales la condición:

```csharp
if (task.RadicacionActivityState != 0) return Unavailable();
```

El marcador 1 por sí solo no invalida el envío inicial. No reemplazarlo por una condición equivalente oculta en otro componente. Conservar selección activa, cardinalidad, propietario efectivo, StateId/tokenVersion, contexto Ruta/Flujo, conjunto de conectores autorizados y requisitos aplicables.

Un estado con marcador 1 y vínculo/autorización inválidos debe rechazarse por la condición real, con diagnóstico específico. Quitar el marcador como veto automático no permite terminar tareas ajenas ni convertir una inconsistencia en Workflow ordinario.

### R-02. Resolver si DA aplica desde hechos confiables

Formalizar en diseño y pruebas el predicado de envío inicial, antes de escribir. Resolver contexto desde tarea, configuración y vínculos persistidos, más identidad autenticada. No confiar en pantalla, Referer, texto del botón, existencia de un claim DA, marcador aislado ni bandera del cliente. No agregar un parámetro HTTP para saltar controles.

| Situación demostrada | Resultado requerido |
|---|---|
| Envío inicial manual desde Radicación, registro único activo 0, actor y vínculo válidos | Preparar actualización DA 0 -> 2, con marcador inicial 0 o 1. |
| Terminación Workflow ordinaria sin envío inicial DA aplicable | Conservar RequiresRadicacionUpdate=false, transición DA nula y contrato actual. |
| Relación DA histórica ya enviada, estado 2, y tarea actual en actividad posterior válida | No intentar repetir 0 -> 2 ni rechazar únicamente por existir esa relación histórica. |
| Radicado todavía pendiente 1, cuando se acredita que la operación sigue siendo inicial de Radicación | Rechazar; el POST de terminación no toma pendientes ni los salta directamente a enviado. |
| Marcador 1 sin un contexto DA válido o evidencia contradictoria | Rechazo de vínculo/configuración; nunca fallback silencioso a Workflow puro. |
| Vínculos/estados relevantes duplicados o procedencia inicial indeterminada | Rechazo diagnosticable sin escrituras; no elegir arbitrariamente una fila. |

Comprobar que el registro pertenece al radicador relacionado con el actor, la plantilla/tipo están autorizados y la configuración corresponde a la modalidad manual Workflow, no a módulo 3 ni a ManagedDestination. Validar coherencia con estado, ruta y actividad actuales; un ID de tarea compartido con una fila histórica no basta para demostrar envío inicial.

La lectura actual FindAsync filtra por estado esperado 0. Cero coincidencias no prueba por sí solo ausencia de relación: puede haber un pendiente, un enviado o un vínculo incoherente. Clasificar esos casos mediante lecturas mínimas de contexto cuando sean necesarias. No generalizar esas consultas ni exigir alias DA a consumidores Workflow puros que actualmente no lo requieren. Documentar cómo se demuestra la no aplicabilidad sin confundirla con un fallo de consulta o configuración ausente.

Cuando la evidencia no alcance, devolver configuración/vínculo inválido con causa conocida; no inferir estados ni asignar propietarios para desbloquear. No resolver contradicciones del alta BE-12 mediante esta corrección.

### R-03. Construir un plan manual con DA solo cuando corresponda

Para envío inicial validado, componer un único contexto interno confiable y reutilizable por las ramas Normal y Final:

```text
Kind = ManualConnector
RadicacionAlias = alias autorizado resuelto por servidor
RequiresRadicacionUpdate = true
RadicacionTransition = transición validada:
    RadicacionStateId = registro DA autorizado
    WorkflowTaskId = tarea del comando
    ExpectedState = 0
    TargetState = 2
```

Reutilizar IWorkflowRadicacionPreparationRepository.ResolveAsync y TrustedRadicacionStateTransition donde sean aptos, complementando las verificaciones de R-02. No duplicar el UPDATE ni una segunda unidad de trabajo. Verificar que IsUsablePreparation y las invariantes del plan admiten la combinación manual+DA sin relajar las combinaciones gestionadas o la clasificación Normal/Final.

Conservar ConnectorContext, conector elegido, versión, destino, requisitos y operación normal/final. No marcar IsManagedDestinationPreviewValid=true para evitar validaciones ni crear un ManagedDestinationPlan o conector sintéticos. No exigir respuesta confirmada, aprobaciones o token gestionado por reutilizar infraestructura DA: las reglas del conector siguen aplicando y no se sustituyen por la política de ManagedDestination.

Para Workflow ordinario conservar el plan sin DA. No actualizar estado 2 en todas las terminaciones por tener relación documental con un radicado. Los campos de vinculación de respuesta, incluido BindLegacyResponse, solo se usan bajo su política existente; no activar ese efecto en manual por copiar el plan gestionado.

### R-04. Reutilizar ejecución y semántica final existentes

Conservar la UoW, gate de topología, bloqueo, CAS, idempotencia, auditoría, eventos/outbox y notificaciones existentes. El núcleo ya recibe RequiresRadicacionUpdate y actualiza DA cuando el plan lo pide. Ajustarlo únicamente si se demuestra una incompatibilidad concreta de la nueva preparación; no reescribirlo.

Dentro de la transacción elegible:

```text
reservar/verificar idempotencia y bloquear estado esperado
revalidar contexto y vínculo autorizados
cerrar id_Estado origen; FECHA_FIN y marcador origen = 0
crear estado Normal o Final conforme al plan vigente
actualizar DA: estado 0 -> 2, solo cuando el plan lo requiere
auditoría + efectos transaccionales aplicables + resultado idempotente
commit, o rollback del conjunto
```

No cambiar IdTareaWorkflow: el siguiente registro conserva ese ID y obtiene otro id_Estado. Normal mantiene destino, actividad y flujo resueltos por conectores/políticas canónicas. Final conserva su StateInstruction terminal, usuario nulo y reglas vigentes: no prometer una sucesora activa ni inventar destino para uniformar ambos casos.

Mantener la selección nula del nuevo registro y marcador 0 del plan; no copiar al sucesor la selección del origen. No modificar filtros de Gestión de Respuesta ni acceso documental: solo aportar regresión de compatibilidad. El origen puede conservar su selección y el cierre vigente completa desde inicio cuando su contrato lo permite; este prompt no habilita selección nula en las lecturas manuales anteriores.

### R-05. Concurrencia, rollback y replay

Validar topología real cuando DA aplique: alias, conexión, servidor, motor, permisos y dialecto. AtomicRequired exige la transacción compartida elegible existente; no dos autocommits, compensaciones improvisadas o TransactionScope no demostrado. Una topología incompatible se rechaza antes de escribir, con causa segura.

Mantener el UPDATE DA condicionado por id_estado_radicado, id_tarea_workflow y estado esperado. Exactamente una fila confirma; cero o más de una provoca fallo y rollback de Workflow, estado siguiente/final, auditoría, idempotencia y outbox de esa intención. No tratar cero filas como éxito porque el registro ya vale 2, salvo replay confirmado del mecanismo existente.

Revalidar bajo bloqueo/CAS lo necesario para que un cambio concurrente de vínculo/propietario/estado no autorice el plan anterior. La autorización del GET no reemplaza la del POST ni la comprobación transaccional. No ampliar la búsqueda de estado para seleccionar otro id_Estado cuando tokenVersion ya no coincide.

Conservar la consulta/reconciliación de replay antes de exigir condiciones ya consumidas por el primer envío. Después de commit, DA vale 2 y el origen está cerrado: la misma intención compatible debe devolver el resultado original sin reinterpretarse como otra terminación ordinaria, sin exigir otra transición DA y sin duplicar efectos. Una llave incompatible y una intención nueva sobre el origen cerrado conservan sus conflictos.

### R-06. Contrato público y compatibilidad

Conservar método/ruta, request manual (conector, tokenVersion), Idempotency-Key, tipos/nulabilidad, casing y respuestas existentes. No agregar IDs de radicado, alias, usuario, actividad o estado autoritativos desde cliente. Inspeccionar consumidores React y serialización del host antes de modificar cualquier campo.

Es un cambio funcional intencional: los envíos iniciales válidos con marcador 1 dejan de rechazarse por ese valor, y los envíos manuales iniciales con marcador 0 también deben completar DA. Documentar ese antes/después. Las terminaciones posteriores o puramente Workflow conservan su comportamiento y no pasan por la actualización DA.

Conservar preview, destino y token; no exigir cambios frontend.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente. Alcance: preparación y errores del POST manual Normal/Final cuando debe resolver el envío inicial de Radicación. Aplicar [ERR-01 a ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) durante diseño, implementación y pruebas, reutilizando los mecanismos del Prompt 17 y lo realmente implementado. No migrar otras APIs ni abrir otro framework de errores.

- ERR-01/02: Publicar en la respuesta HTTP diagnóstico sanitizado con etapa (Stage), operación (Operation), código técnico (TechnicalCode) y detalle (TechnicalDetail) disponibles. Separar errors[].Code estable y errors[].UserMessage funcional; conservar message y meta.RequestId. Usar meta.Metadata o demostrar contrato equivalente. Distinguir ausencia/ambigüedad de vínculo, propietario inválido, radicado pendiente, contexto inicial inconsistente, fallo de consulta, conflicto de actualización y topología. No inventar causas desconocidas ni repetir un error genérico como supuesto motivo técnico.
- ERR-03: Preservar causa y cadena interna desde repositorio y preparación hasta servicio/frontera HTTP, incluso resultado fallido sin excepción (Success=false). Distinguir causa principal de fallos secundarios de rollback o compensación. Evitar que retirar Unavailable() solo desplace el mismo error genérico a otra capa.
- ERR-04: Exigir sanitización antes de truncar. No exponer ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Usar descriptores controlados si no puede garantizarse la limpieza del proveedor.
- ERR-05: Correlacionar respuesta y logs con RequestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. Prohibir tokens, passwords, connection strings, contenido documental y SQL sensible. No registrar llave completa de idempotencia ni cambiar su fingerprint por agregar correlación.
- ERR-06: Mantener diagnóstico seguro disponible en Production, visible en Network sin depender de stdout, Development ni páginas de excepción. Console requiere comportamiento frontend; no prometerla automáticamente.
- ERR-07: Inspeccionar consumidores, serializadores y resolución de HTTP status. Conservar significado de message y códigos/estados existentes, salvo el éxito intencional de los nuevos casos válidos. Documentar nuevas clasificaciones y aportar evidencia de compatibilidad. Si ya existe diagnóstico equivalente, identificarlo y demostrar equivalencia sin duplicarlo.
- ERR-08: Ejecutar pruebas de contrato HTTP serializado, propagación, sanitización, correlación, compatibilidad y Production; causa conocida/desconocida, fallos sin excepción y fallo secundario de rollback. Revisar resultados y aserciones; un PASS de prompt-review o una compilación no acredita cumplimiento runtime.

Reutilizar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory y la infraestructura de diagnósticos existente, con sus nombres reales. Ampliar las proyecciones seguras y códigos internos necesarios para que la causa no se pierda, sin aceptar metadata arbitraria. No cambiar los códigos gestionados de respuesta/aprobación ni disfrazar un error de configuración como requisito incumplido.

Registrar `architecture-review.json.apiErrorReview` con scope existing_api_errors, reason y ocho requisitos ERR-01..08, explicaciones y evidencia de código/pruebas/resultados con hashes finales, comandos ejecutados y commits revisados según la norma. No declarar passed con pruebas pendientes. Incluir estas obligaciones en todos los traspasos a repos hermanos.

## PRUEBAS OBLIGATORIAS

Establecer línea base y ampliar suites reales, sin reemplazar aserciones de autorización por It.IsAny:

```text
Tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowTerminationPreparationResolverTests.cs
Tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowRadicacionPreparationRepositoryTests.cs
Tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowRadicacionTransitionRepositoryTests.cs
Tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowTerminationMySqlIntegrationTests.cs
Tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowTerminationSqlServerIntegrationTests.cs
Tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowTaskTerminationsControllerTests.cs
Tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowTerminationErrorHostingTests.cs
```

Localizar además pruebas vigentes de Final, ManagedDestination, idempotencia, eventos/outbox, notificaciones y lectura seleccionada. Ejecutar prueba focal según impacto; ejemplo, ajustando el proyecto/filtro a los archivos reales:

```powershell
dotnet test Tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~WorkflowTerminationPreparationResolver|FullyQualifiedName~WorkflowRadicacion|FullyQualifiedName~WorkflowTerminationError"
```

| Caso | Aserción requerida |
|---|---|
| Inicial DA Normal Ruta/Flujo, marcador 0/1 | Plan manual DA 0 -> 2, alias/IDs y destino válidos. |
| Inicial DA Final Ruta/Flujo, marcador 0/1 | DA 0 -> 2 y estado terminal correcto. |
| Workflow puro Normal/Final | Sin UPDATE DA; no exigir alias DA por este cambio. |
| Actividad posterior con DA histórica 2 | Sin repetir cierre DA ni bloqueo por el vínculo. |
| Marcador 1 sin DA coherente, pendiente 1 o duplicidad | Rechazo diagnosticado sin escrituras. |
| Propietario/flujo/módulo/modalidad inválidos | Sin reasignación ni cierre DA. |
| Selección, versión, conector o requisitos inválidos | Mantiene guardias y diagnóstico. |
| DA cambia antes del commit | CAS/revalidación y rollback; sin cerrar otra fila. |
| Topología incompatible | Rechazo previo; Workflow puro conserva su gate. |
| Falla DA después de cierre/insert | Origen abierto; sin estado/éxito/auditoría/outbox confirmados. |
| Replay y concurrencia | Una transición; replay tras DA=2; llave incompatible rechazada. |
| ManagedDestination y módulo 3 | Contratos/reglas/efectos preservados. |
| Gestión de Respuesta | Filtros/acceso intactos; selección no copiada. |
| Errores HTTP Production | Código/status, causa segura, correlación y sanitización. |

### E2E REALES OBLIGATORIOS

Realizar inventario E2E en `Tools/e2e-agent/` y registrar la decisión antes de crear runner. Revisar `scrum418ManagedDestinationCompletion.live.e2e.test.js`, `scrum379ConectoresFinales.live.e2e.test.js`, `scrum428WorkflowTerminationErrors.live.e2e.test.js` y los helpers vigentes como antecedentes. Reutilizar auth/httpClient y fixtures aptos; no ejecutar automáticamente variantes que mutan un radicado real ni reutilizar reportes históricos como evidencia nueva.

Ejecutar autenticación/login real, JWT real, HTTP sobre DocuArchi.Api completo construido desde los commits revisados, DI/servicios/repositorios reales y proveedor real. No simular claims, servicios, repositorios, respuestas o transacción. Usar host Production para comprobar diagnóstico y contrato serializado. Las pruebas con TestServer y dobles de autenticación son complementarias, no sustituyen este E2E de API.

Todas las mutaciones deben ir a bases/containers y filas sintéticas propias en entorno autorizado. Confirmar enrutamiento de conexiones antes de escribir. La cuenta usada para login no autoriza modificar sus documentos. No usar tareas 1070, 1071, 929, 995 ni otros IDs del diagnóstico. Limpiar solo recursos creados por la prueba; sin cargas sobre el entorno del usuario.

Ejecutar y aprobar, con consultas independientes antes/después:

1. Ocho envíos iniciales: Ruta/Flujo x Normal/Final x marcador 0/1, todos con selección válida. Verificar DA 0 -> 2, mismo IdTareaWorkflow, nuevo id_Estado, cierre del origen, marcador 0 y forma Normal/Final correcta.
2. Workflow puro Normal/Final y terminación posterior con DA histórica en 2: confirmar que DA no se modifica ni se exige indebidamente. Incluir consumidor puro sin alias DA si el contrato actual lo admite.
3. Marcador 1 con vínculo inválido, propietario incorrecto, duplicidad y pendiente 1: HTTP controlado y cero escrituras.
4. Fallo real controlado de persistencia al actualizar DA, después de alcanzar cierre/creación: comprobar que ocurrió ese punto de fallo y el rollback completo. Inyección confinada al fixture, sin reemplazar repositorios.
5. Replay compatible después de commit y dos POST concurrentes: un solo resultado efectivo, sin duplicar estados, DA, auditoría o efectos. Verificar conflicto de llave incompatible.
6. Una terminación gestionada y una consulta real de bandeja/contexto documental de Gestión de Respuesta con fixture elegible, para comprobar regresión. Mantener aparte módulo 3 y su contrato existente.
7. Errores nuevos y preexistentes en Production: HTTP status y JSON sanitizado, RequestId/logs, causa disponible y desconocida, resultado fallido sin excepción, datos sensibles y rollback secundario cuando aplique.

Registrar comando exacto, fecha, host/configuración no sensible, versiones y commits/binario, escenarios esperados/ejecutados/aprobados/fallidos/omitidos, HTTP status, JSON sanitizado, consultas/asserts de filas, correlación y limpieza en evidencias del SCRUM nuevo. Un test con exit code cero pero skipped no demuestra ejecución. No guardar JWT, secretos, conexiones ni contenido documental; no atribuir una prueba de navegador si solo se ejecutó API.

Si falta login, API, Docker, permisos o conexión, documentar la precondición pendiente y conservar el requisito. No aprobar la implementación ni declarar completo el SCRUM hasta ejecutar y aprobar los E2E reales obligatorios. Justificación, build, unitarios y prompt-review no los sustituyen. Cubrir proveedores/dialectos afectados; un motor no ejecutado no queda certificado.

## RESTRICCIONES CRÍTICAS

1. No actualizar DA en todas las terminaciones: solo envío inicial desde Radicación demostrado y autorizado.
2. No quitar selección, propietario, vínculo, unicidad, reglas de conectores o controles de concurrencia para permitir marcador 1.
3. No reutilizar requisitos/token de ManagedDestination en la rama manual ni alterar su comportamiento.
4. No crear otro motor/UoW, dos POST, commits independientes o reparación manual para cerrar DA.
5. No cambiar alta, tomar pendientes, filtros de bandejas, lectura documental ni React; sus correcciones específicas permanecen separadas.
6. No escribir marcador 0 antes de confirmar, no convertir consultas GET en preparación mutable, no cambiar FECHA_INICIO ni completar selección por este prompt.
7. No normalizar datos históricos masivamente ni modificar tareas del diagnóstico. Casos sin selección siguen fuera de este corte.
8. No copiar SQL legacy ni introducir constantes por ruta, usuario, plantilla o tarea. No permitir cierre sin plan confiable ni suponer atomicidad por compilar.

## CRITERIOS DE ACEPTACIÓN

Ambas ramas manuales admiten marcador 1 cuando el contexto inicial es válido, preparan la transición DA existente y la ejecutan atómicamente. Marcador 0 también completa DA cuando corresponde. Workflow ordinario/posterior conserva ausencia de actualización DA; ManagedDestination, Final, replay, seguridad, eventos y contratos mantienen regresión comprobada.

Se demuestra mediante E2E real la distinción aplica/no aplica, la persistencia correcta y rollback. Las pruebas muestran que el éxito no se obtuvo solamente retirando dos líneas. ERR-01..08 tiene evidencia por requisito; no hay escenarios obligatorios omitidos declarados como aprobados.

## DOCUMENTACIÓN TÉCNICA Y TRASPASO

Ubicar documentación existente y actualizar documentación existente de navegación con enlaces al nuevo SCRUM, sin mezclar cambios/evidencias en SCRUM-377, 418 o 421. Asignar ID real y crear carpeta propia siguiendo `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`, concretada en `Docs/Workflow/Terminar/Core/SCRUM-[ID]-envio-inicial-radicacion-manual/`.

Generar `01-Resumen.md`, `03-Cambios-Tecnicos.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `07-Pruebas.md`, `08-Observabilidad.md`, `09-Riesgos-Y-Compatibilidad.md` y diagramas Mermaid renderizables `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`. Los antecedentes usan también `02-Cambios-Tecnicos.md` / `05-Pruebas.md`; conservar esos nombres históricos y enlazarlos, sin duplicados vacíos.

Documentar predicado aplica/no aplica DA, propiedad y fuentes, estados 0/1/2, plan manual y contraste gestionado, contrato real, nuevos motivos de error, atomicidad/topologías, replay después de DA=2, pruebas y límites. El documento frontend acredita compatibilidad; no inventa cambios React. Revisar el rollback de despliegue sin ordenar reversa de transiciones de negocio ya confirmadas.

Cada traspaso a Services, Repository, API, Models o DTOs debe incluir [AGENTS del coordinador](../../../../../../AGENTS.md), [ERR-01..08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), este prompt, archivos autorizados, rutas reales de evidencia y commits revisados; esas instrucciones no se heredan automáticamente en repos hermanos. Coordinator conserva documentación/pruebas. Sin publicación automática de código ni ejecución productiva por crear este prompt.

## ENTREGABLE FINAL

Entregar commits, predicado/plan DA, contrato antes/después, resultados unitarios/persistencia/E2E, apiErrorReview, documentación y límites. No atribuir reimplementación del motor ni reparación histórica a esta integración.
