# BE-13 — Normalizar la selección Workflow al tomar un pendiente de Radicación

Fecha: 2026-10-30. Estado: prompt para implementación posterior, sin cambios runtime ni reparación de datos. Asignar un SCRUM nuevo.

## ROL ESPERADO

Actúa como arquitecto y desarrollador backend senior .NET de Radicación/Workflow. Revisa código y consumidores; reutiliza el caso de uso, diagnósticos y transacciones existentes. Prepara la tarea al tomar pendientes, sin rediseñar Terminar Tarea.

## CONTEXTO Y DIAGNÓSTICO

El alta moderna crea el estado inicial Workflow con `FECHA_INICIO = fechaIni`, `FECHA_SELECCION = fechaIni` y `ESTADO_TAREA = 0`. La decisión de esta exploración es conservar ese comportamiento para evitar cambios transversales en las validaciones de terminación manual.

Existen tareas históricas con selección nula. La lectura compartida `WorkflowSelectedTaskQuery` exige `FECHA_SELECCION IS NOT NULL`, tarea abierta y `ESTADO_TAREA = 0`; la consumen política manual, preview de transiciones, resolvedor de conectores y preparación del POST. Tener fecha no autoriza por sí solo la terminación: siguen vigentes propietario, vínculo, cardinalidad, configuración y concurrencia.

En el código revisado, tomar pendiente tiene dos atajos:

1. `TomarRadicadoPendienteService.TomaPendienteCore` reutiliza directamente `registro.IdTareaWorkflow` positivo sin invocar al provisionador.
2. `TomarRadicadoPendienteWorkflowProvisioner.ObtieneOTomaTareaWorkflow` devuelve inmediatamente el ID si ya existe.

El repositorio de tomar pendiente actualiza `ra_rad_estados_modulo_radicacion.estado` de 1 a 0 y el vínculo de tarea. No lee ni completa la selección del estado Workflow existente. Cuando falta tarea, el provisionamiento actual crea una con selección inicial.

La tarea histórica 1070/estado 2740 tenía selección nula y marcador 1, pero su radicado estaba activo: no lo cubre tomar pendientes. No es fixture ni autorización de reparación. Revalidar datos; no codificar IDs, usuarios o plantillas.

## OBJETIVO Y ALCANCE

Actualizar la preparación de una tarea Workflow persistida cuando se ejecuta el endpoint existente:

```http
POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar
```

Para módulo 2, validar el estado inicial Workflow vinculado y, solo cuando su selección sea nula y el contexto sea inequívoco, completar `FECHA_SELECCION` con su `FECHA_INICIO` existente. Conservar una selección ya registrada. Coordinar esta preparación con la activación de Radicación para que una normalización nueva no quede confirmada si falla la toma del pendiente, ni se confirme la activación cuando falla la preparación exigida.

Conservar el alta moderna, el contrato HTTP del endpoint, la separación de módulos 2/3 y los filtros de Workflow y Gestión de Respuesta. El ID persistido prevalece sobre cualquier hint del request.

Implementar también ERR-01..08 en el manejo completo del endpoint tomar: claims, validaciones, recuperación y persistencia, además de normalización. Es entregable runtime con pruebas, no solo documentación; sin migrar otras APIs.

Esta actualización no implementa el envío completo desde Radicación. No modifica la fecha inicial ni el marcador para forzar la terminación. No introduce otra API, parámetros HTTP de fechas ni una bandera cliente para omitir validaciones.

## ANTECEDENTES OBLIGATORIOS

Leer y enlazar desde la documentación del nuevo SCRUM:

- [BE-05: tomar pendiente y contexto Workflow](PROMPT-05-BE-TOMAR-PENDIENTE-CONTEXTO-WORKFLOW.md).
- [BE-11: módulos 2 y 3](PROMPT-11-BE-CORRECCION-TOMAR-PENDIENTE-MODULOS-2-Y-3.md). Es antecedente; contrastar qué está implementado en el checkout.
- [BE-12: propietario inicial](PROMPT-12-BE-CORRECCION-PROPIETARIO-INICIAL-TAREA-WORKFLOW.md). La normalización no reasigna propietarios ni sustituye esa corrección.
- [Diagnóstico de política y envío](../TerminarTarea/Exploracion/DIAGNOSTICO-POLITICA-Y-ENVIO-RADICACION-2026-10-28.md), incluida la actualización de alcance sobre fechas y pendientes.
- [Contrato y diagnóstico de errores de política](../TerminarTarea/Exploracion/ANALISIS-CONTRATO-ERRORES-POLITICA-TERMINACION-RADICACION.md).
- [Exploración original](../TerminarTarea/Exploracion/EXPLORACION-TERMINAR-TAREA-RADICACION-ENTRANTE.md), conservando la trazabilidad histórica.
- Contratos implementados de SCRUM-417, SCRUM-418 y SCRUM-421, especialmente [lectura seleccionada compartida](../../../Workflow/Terminar/Core/SCRUM-421-unificar-resolucion-ruta-flujo/06-Lectura-Seleccionada-Compartida.md).

Las recomendaciones antiguas de eliminar la fecha inicial o admitir selección nula en todo el recorrido no forman parte de este prompt. La decisión actual conserva el alta y las validaciones compartidas.

## RUTAS CANÓNICAS Y RESPONSABILIDADES

Rutas relativas al coordinador para inspeccionar antes de implementar:

```text
../DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionPendientesController.cs
../MiApp.Services/Service/Radicacion/Tramite/TomarRadicadoPendienteService.cs
../MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs
../MiApp.Services/Service/Radicacion/Tramite/Errors/TomarRadicadoPendienteErrors.cs
../MiApp.Repository/Repositorio/Radicador/Tramite/TomarRadicadoPendienteRepository.cs
../MiApp.Repository/Repositorio/Workflow/RutaTrabajo/RegistroRadicadoTareaWorkflowRepository.cs
../MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowSelectedTaskQuery.cs
../MiApp.Services/Service/Radicacion/Terminar/WorkflowTerminationPolicyGateway.cs
../MiApp.Services/Service/Workflow/Terminar/ConsultarTransicionesDisponiblesService.cs
../MiApp.Services/Service/Workflow/Terminar/TransitionConnectorResolver.cs
../MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs
../MiApp.Repository/Repositorio/Workflow/Terminar/DapperCrudWorkflowTransitionStores.cs
../MiApp.Services/Service/Workflow/BandejaCorrespondencia/WorkflowInboxQueryBuilder.cs
../MiApp.Repository/Repositorio/GestorDocumental/ContextoDocumental/IContextoDocumentalRepository.cs
../MiApp.Services/Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs
```

Localizar los DTO, modelos, DI, dialectos y motores de datos usados realmente; no duplicarlos. Revisar los tipos de fecha y nulabilidad reales, no inferirlos de un DTO.

Mantener `[ApiController]`, `[Authorize]` y `AppResponses<T>` en la frontera existente. No SQL ni acceso directo a repositorios desde el controller: delegar a service/use case. Conservar Swagger/OpenAPI y documentar respuestas y errores realmente serializados. Reutilizar DapperCrudEngine + QueryOptions y su variante transaccional; SQL especial de bloqueo solo parametrizado y encapsulado según el patrón vigente del proveedor. No introducir Entity Framework. Si se necesita DI adicional, usar extension method modular en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`; Program.cs solo debe contener la llamada de alto nivel `builder.Services.Add<Modulo>(builder.Configuration)`, sustituyendo el marcador por el módulo real. Documentar funciones modificadas, parámetros, retorno, precondiciones y errores.

El controller conserva la frontera; Services decide y orquesta; Repository persiste de forma parametrizada. Para componentes adicionales respetar `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, `MiApp.Services/Service/<Dominio>/<Componente>/`, `MiApp.Repository/Repositorio/<Dominio>/<Componente>/` y `MiApp.Models/Models/<Dominio>/<Componente>/`, concretados en Radicación/Tramite o Workflow/RutaTrabajo. Sin motor paralelo ni modelos de persistencia en DTOs públicos.

## REGLAS DE PREPARACIÓN

### P-01. Conservar las validaciones previas

Mantener autenticación, resolución del radicador, pertenencia, plantilla, estado pendiente, módulo soportado y ausencia de otro radicado activo en el ámbito vigente de usuario/plantilla. Ejecutar esos rechazos antes de escribir Workflow. No confundir esta restricción de Radicación con la selección de una única tarea Workflow por usuario/actividad.

Módulo 3 conserva su activación sin consultar, crear o normalizar Workflow, incluso sin alias Workflow. La tarea ausente de módulo 2 conserva la recuperación backend existente; el request no puede inventar el vínculo.

### P-02. No saltar la preparación por existir un ID

En módulo 2 con tarea persistida, sustituir el atajo del servicio por una preparación confiable del estado existente. Modificar solo el provisionador no basta porque el servicio lo omite en esa rama. Evitar que el otro retorno temprano permita eludir la regla en consumidores autorizados del mismo caso de uso.

No exigir escrituras cuando la selección ya es válida; tampoco aceptar una tarea cerrada o de otro propietario solo porque tiene fecha. Leer el estado y comprobar el contexto antes de activar el radicado.

### P-03. Demostrar que es el estado inicial de Radicación

Resolver el estado por vínculo persistido, alias de la sesión y contexto servidor. Comprobar:

- Relación inequívoca entre el radicado objetivo y la tarea; detectar vínculos incompatibles o duplicados relevantes.
- Un único estado abierto, examinando los estados abiertos antes de aceptar solo los de `ESTADO_TAREA = 0`. Un segundo estado abierto no puede quedar oculto por un filtro de estado activo.
- `FECHA_FIN IS NULL`, `ESTADO_TAREA = 0`, fecha de inicio válida y propietario efectivo coherente con el actor autenticado.
- Ruta, actividad y campos de flujo consistentes entre sí y con la configuración autorizada. Si hay usuario específico de flujo contradictorio, rechazar; no ponerlo en cero.
- Evidencia de que se trata del estado inicial todavía controlado por Radicación, no de una asignación posterior cuya relación quedó histórica o desactualizada.

Documentar el predicado exacto de estado inicial y las fuentes inspeccionadas. El marcador 1 es un indicio del contexto Radicación; no sustituye propietario, vínculo y unicidad. Para marcador 0 no basta el ID compartido ni que el radicado siga pendiente: admitirlo solo si otras fuentes persistidas demuestran inequívocamente el estado inicial. Si no existe evidencia suficiente, devolver rechazo diagnosticable y conservar datos. No fabricar una regla basada en IDs, antigüedad o nombre de actividad.

No corregir silenciosamente propietario, actividad, destinatario, contexto de flujo, marcador, respuesta ni vínculos al normalizar una fecha. Los casos afectados por BE-12 deben identificarse como dependencia o incompatibilidad, no resolverse por reasignación.

### P-04. Normalizar únicamente una selección ausente

Tras las validaciones, aplicar al estado inicial elegido:

```text
si FECHA_SELECCION es NULL:
    FECHA_SELECCION = FECHA_INICIO existente del mismo estado
    Duracion_Inicio_Seleccion = 0, coherente con ambas fechas
si FECHA_SELECCION ya tiene valor válido:
    conservar fecha y duración
```

No usar la fecha de hoy como sustitución automática, no aceptar fechas del cliente y no cambiar `FECHA_INICIO`. Rechazar una fecha de inicio inválida o una incoherencia temporal que no pueda justificarse. La elección de FECHA_INICIO mantiene la convención moderna y el fallback del cierre; no acredita una interacción histórica del usuario.

Registrar la operación como normalización de compatibilidad, con actor, correlación, estado afectado, valores técnicos permitidos y motivo. Reutilizar auditoría existente cuando sea apta; distinguir el instante real de normalización de la fecha inferida de selección. No escribir contenido documental ni tokens en auditoría o logs.

### P-05. Conservar el resto del ciclo

No modificar `ESTADO_ACTIVIDA_MODULO_RAD` para superar el POST. La preparación manual actual rechaza un marcador distinto de cero y no construye por sí sola todo el cierre de Radicación. Esta corrección de selección no resuelve esos puntos.

No retirar `FECHA_SELECCION IS NOT NULL` de `WorkflowSelectedTaskQuery`, ni cambiar GET de política, preview, conectores o POST de terminación para permitir una tarea no seleccionada. Eliminar ese filtro global contradice el alcance.

No cambiar filtros de bandejas. Gestión de Respuesta exige selección nula, estado abierto, tarea 0, marcador del estado 0, campo dinámico `estado_modulo_radicado = 1`, propietario y actividad correctos. El acceso documental vuelve a validar esas condiciones. El listado normal Workflow legado tiene otras reglas y su excepción ENLASE no debe trasladarse a Gestión de Respuesta.

La fecha del estado inicial cerrado no contamina el sucesor: comparten IdTareaWorkflow pero tienen diferentes id_Estado. Al terminar se conserva el insert sucesor con selección nula, marcador 0 y propietario/actividad resueltos según la operación. La normalización nunca debe actualizar todas las filas de una tarea ni ejecutarse sobre ese sucesor.

## TRANSACCIONES, CONCURRENCIA Y REINTENTOS

Inspeccionar proveedor/versión, motores, ubicación de alias, CRUD y transacciones. No asumir conexión compartida. Reutilizar infraestructura apta; no invocar el motor de terminación para normalizar.

Activación, nueva selección y auditoría deben confirmar o revertir en una transacción elegible. No encadenar autocommits ni asumir que TransactionScope garantiza coordinación entre bases. Ante topología no soportada, rechazar antes de escribir con diagnóstico. No presentar compensaciones como atomicidad.

La actualización Workflow debe ser condicional sobre el id_Estado exacto, la tarea esperada, propietario/contexto validado, estado abierto y selección todavía nula; usar bloqueo y/o control de concurrencia del proveedor. Si cambió entre lectura y escritura, releer bajo el contexto apropiado y distinguir un resultado ya compatible de un conflicto. No sobrescribir una selección concurrente ni transformar una anomalía en éxito sin validarla.

Conservar el update condicional de Radicación `estado = 1` y exigir una fila afectada. Serializar o proteger el ámbito usuario/plantilla necesario para que dos tomas concurrentes de distintos pendientes no creen dos activos ni dos normalizaciones confirmadas cuando una debía rechazarse. Demostrarlo con persistencia real; un check previo separado no es prueba.

Un reintento no debe duplicar normalización ni auditoría de cambio efectivo, ni sustituir el vínculo. Conservar el rechazo público existente para un radicado ya activo; no convertirlo en replay exitoso ni exigir una nueva Idempotency-Key por este prompt.

Inventariar aparte las garantías del provisionamiento cuando falta tarea. Preservar su comportamiento y pruebas, sin atribuirle la atomicidad comprobada solo para la rama de normalización existente. Cualquier ampliación necesaria de esa rama debe justificarse y quedar explícita en diseño, riesgos y evidencia; no ocultar escrituras parciales preexistentes.

## CONTRATO Y CONSUMIDORES

Conservar ruta, método, request, respuesta, casing real, `IdTareaWorkflow` nullable, significado de `MetadataOperativa.WorkflowFueCreado` y tratamiento HTTP existente. Normalizar una tarea existente no significa crearla: `WorkflowFueCreado` debe seguir siendo false.

Revisar `RadicacionPendientesController`, consumidores React de tomar pendiente, serializador del host y helpers de errores antes de modificar contratos. La implementación revisada distingue forbidden con HTTP 403, otros errores de servicio con 400 y excepciones no controladas con 500; comprobar el checkout y preservar códigos/estados existentes salvo cambio contractual expresamente justificado. Los motivos nuevos necesitan código técnico estable, no una excepción sin contexto ni un falso WORKFLOW_TASK_NOT_ACTIVE que oculte la causa.

No exigir cambios frontend para enviar propietario, fecha, marcador o un ID sustituto. El servidor resuelve todos esos datos. Cualquier dato diagnóstico aditivo debe respetar el consumidor actual y no exponer valores internos sensibles.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente. Alcance: ampliar preparación y manejo de errores de `POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar` para rechazos de elegibilidad, normalización, concurrencia y topología. Aplicar [ERR-01 a ERR-08](../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) durante diseño, implementación y pruebas; no ordenar una migración general de APIs.

ERR-01/02: Publicar en la respuesta HTTP diagnóstico sanitizado con etapa (Stage), operación (Operation), código técnico (TechnicalCode) y detalle (TechnicalDetail) disponibles. Separar `errors[].Code` estable y `errors[].UserMessage` funcional, conservar `message` y `meta.RequestId`. Usar aditivamente `meta.Metadata` o demostrar el contrato equivalente existente; no inventar causas desconocidas. Distinguir selección ausente normalizable, estado no inicial, propietario incompatible, ambigüedad, conflicto, inicio inválido y topología no soportada. Los nombres de esas causas son categorías de diseño, no nuevos códigos públicos aprobados.

ERR-03: Preservar la causa y cadena interna entre repositorio, servicio y frontera HTTP, incluso un resultado fallido sin excepción (`Success=false`). Conservar la causa principal y distinguir fallos secundarios de compensación o rollback. Reutilizar `DatabaseOperationDiagnostics` y la factoría vigente cuando correspondan; evitar que nuevos catches o retornos genéricos borren la etapa original.

Reutilizar los equivalentes de ErrorCatalog, ErrorDescriptor y ErrorResponseFactory en TomarRadicadoPendienteErrors y el controller. Hoy Failure sin diagnóstico repite código/mensaje funcional, y SafeProjection limita códigos, operaciones y detalles admitidos. Incorporar descriptores controlados por rechazo y ampliar esa proyección para las nuevas etapas, sin aceptar metadata arbitraria ni perder la causa en un wrapper. Una validación conocida requiere su motivo técnico; una causa desconocida se declara desconocida. No crear infraestructura paralela por nombres.

ERR-04: Exigir sanitización antes de truncar. No exponer ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Preferir descripciones controladas cuando no se pueda garantizar la limpieza del proveedor.

ERR-05: Correlacionar respuesta y logs por RequestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. Conservar el TraceIdentifier válido del host, incluidos formatos con dos puntos; no regenerarlo silenciosamente entre capas.

ERR-06: Mantener diagnóstico seguro disponible en Production, visible en Network sin depender de stdout, Development ni páginas de excepción. Console requiere comportamiento frontend y no se promete automáticamente.

ERR-07: Inspeccionar consumidores, serializadores y resolución de HTTP status; conservar significado de message, códigos y estados existentes. Exigir evidencia y pruebas de compatibilidad. Si existe diagnóstico equivalente, documentar contrato alternativo y evidencia de equivalencia sin duplicarlo ni migrarlo por convención.

ERR-08: Ejecutar pruebas de contrato, sanitización, propagación de causa, compatibilidad y correlación observable. Cubrir causa conocida/desconocida, resultado fallido sin excepción y fallo de rollback cuando exista. Probar respuesta HTTP serializada con configuración Production y correlación con logs. Un PASS de prompt-review o una compilación no demuestra cumplimiento runtime.

Registrar `architecture-review.json.apiErrorReview` con `scope: existing_api_errors`, reason y exactamente ocho requisitos ERR-01..08 conforme a la norma: explicación de comportamiento observado, referencias y hashes finales de código/prueba/resultado, comando ejecutado y resultado. No completar como passed con pruebas pendientes. Cada traspaso a repos hermanos debe llevar estas obligaciones, rutas de evidencia y commits revisados.

## PRUEBAS OBLIGATORIAS

Reutilizar y ampliar suites reales; localizar nombres/proyectos vigentes antes de ejecutar:

```text
Tests/TramiteDiasVencimiento.Tests/TomarRadicadoPendienteServiceTests.cs
Tests/TramiteDiasVencimiento.Tests/TomarRadicadoPendienteWorkflowProvisionerTests.cs
Tests/TramiteDiasVencimiento.Tests/TomarRadicadoPendienteRepositoryTests.cs
Tests/TramiteDiasVencimiento.Tests/TomarRadicadoPendienteMySqlTests.cs
Tests/TramiteDiasVencimiento.Tests/TomarRadicadoPendienteModuleTests.cs
Tests/TramiteDiasVencimiento.Tests/TomarRadicadoPendienteControllerDiagnosticTests.cs
Tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowSelectedTaskParityTests.cs
Tests/TramiteDiasVencimiento.Tests/WorkflowInboxQueryBuilderTests.cs
Tests/TramiteDiasVencimiento.Tests/ContextoDocumentalWorkflowRepositoryTests.cs
```

Pruebas unitarias verifican decisiones y propagación; no sustituyen transacciones, bloqueo y HTTP reales. Usar fixtures sintéticos aislados, sin tocar tareas históricas del diagnóstico ni ejecutar carga sobre el entorno del usuario.

| Caso | Evidencia requerida |
|---|---|
| Módulo 2 elegible, selección nula | Activa 1 -> 0; conserva tarea/inicio; normaliza solo el estado autorizado. |
| Selección registrada | Conserva fecha/duración; WorkflowFueCreado=false. |
| Hint diferente | No sustituye vínculo ni autoriza otra tarea. |
| Abiertos duplicados, aun con diferente ESTADO_TAREA | Rechazo sin escrituras. |
| Propietario, actividad/flujo o vínculo incompatibles | Rechazo diagnosticado, sin reasignación. |
| Marcador 0 sin prueba del estado inicial | Rechazo; sucesores intactos. |
| Inicio inválido o incoherencia temporal | Rechazo, sin NOW ni cambio de inicio. |
| Selección concurrente | No sobrescribe; revalidación o conflicto. |
| Falla activación después de preparar | Rollback de fecha/auditoría; radicado pendiente. |
| Falla preparación o auditoría | Sin activación parcial; conserva causa principal/secundaria. |
| Dos tomas, mismo radicado o ámbito | Una válida; perdedor sin normalización confirmada. |
| Alias no transaccionables | Rechazo previo a escrituras y diagnóstico. |
| Módulo 3 sin alias Workflow | Toma sin llamadas Workflow. |
| Módulo 2 sin tarea | Recuperación backend, sin confiar en hint. |
| Ya activo | Rechazo actual, sin modificar selección ni reencolar. |
| Terminar Tarea | Reconoce fecha preparada; otros casos sin selección siguen rechazados. No acredita envío completo. |
| Sucesor Gestión de Respuesta | Selección nula, bandeja/acceso conservados; fila intacta. |
| HTTP/errores | Casing, códigos/status, correlación y Production según ERR-01..08. |

Cuando el proyecto soporte MySQL y SQL Server, cubrir dialectos afectados; si una versión/topología no puede ejecutarse, declarar la limitación y no certificarla. No usar una fecha o un ID real del usuario como fixture.

Ejecutar prueba focal según impacto, empezando por el proyecto y filtro reales:

```powershell
dotnet test Tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~TomarRadicadoPendiente"
```

Añadir los casos de persistencia y HTTP nuevos, y las regresiones de lectura seleccionada y acceso documental afectadas. La integración HTTP/MySQL con claims o servicios simulados es complementaria; no satisface el E2E real obligatorio siguiente.

### E2E REALES OBLIGATORIOS — condición de aprobación

Ejecutar el recorrido autenticación real -> HTTP del host completo DocuArchi.Api -> DI y servicios reales -> repositorios y proveedor real -> consulta independiente de las filas persistidas. Usar JWT obtenido por el login real y un host construido desde los commits revisados, con configuración Production para comprobar también ERR-06. No simular claims, autenticación, respuestas HTTP, servicios ni repositorios. No basta instanciar el servicio en un test, un dry-run o un exit code cero con escenarios skipped.

Realizar inventario E2E en `Tools/e2e-agent/` y registrar la decisión antes de crear runner. Revisar `Tools/e2e-agent/test/scrum416TomarPendienteModulos.live.e2e.test.js` (API/JWT/MySQL aislado) y `scrum322TomarPendienteRadicacion.live.e2e.test.js` (recorrido). Reutilizar auth/httpClient, parametrizando identidad, fixtures y reportes del nuevo SCRUM. No ejecutar runners que muten registros compartidos, heredar IDs/cuentas ni sobrescribir o reutilizar evidencia histórica como nueva.

Usar bases/containers y registros sintéticos propios en un entorno autorizado. El login real no autoriza modificar documentos del usuario: todas las mutaciones deben apuntar a fixtures aislados. Verificar conexiones, motores y enrutamiento antes del primer POST. Conservar instantáneas sanitizadas por id_Estado y radicado antes/después; limpiar solo recursos creados por la ejecución, incluso si falla. No terminar tareas del diagnóstico ni ampliar este E2E al envío completo.

La ejecución real debe demostrar al menos:

1. Pendiente módulo 2 con estado inicial elegible y selección nula: POST exitoso; mismo IdTareaWorkflow e id_Estado; inicio intacto, selección igual al inicio y duración coherente; Radicación 1 -> 0; una auditoría de cambio efectivo.
2. Selección preexistente: fecha/duración preservadas y ninguna auditoría de normalización; reintento ya activo conserva el rechazo y no escribe.
3. Actor no autorizado, estado ambiguo o sucesor no elegible: error HTTP real y ausencia de modificaciones. No usar solo un mock para probar el predicado del estado inicial.
4. Fallo controlado de base durante la activación, después de alcanzar la preparación: verificar que efectivamente se ejerció ese punto de fallo y que fecha, activación y auditoría no quedan parcialmente confirmadas. La inyección debe estar confinada al fixture, sin sustituir repositorios.
5. Dos solicitudes HTTP concurrentes sobre el mismo pendiente y sobre dos del mismo ámbito: como máximo una toma válida; verificar activos, fechas y auditorías de ambos después. Es una prueba focal aislada, no carga sobre el entorno del usuario.
6. Módulo 3 y recuperación módulo 2 sin tarea: contratos y persistencia preservados, sin normalización improcedente. Para topología no elegible, demostrar rechazo HTTP previo a escrituras.
7. Una fila sucesora sintética de Gestión de Respuesta conserva selección nula y resulta consultable mediante bandeja y contexto documental reales; normalizar el estado inicial no la modifica. No acreditar solo que el QueryBuilder contiene los campos.
8. Errores de claims, negocio y dependencia, previos y nuevos: HTTP Production conserva código/status y muestra motivo técnico seguro, causa propagada y RequestId correlacionado; probar dato sensible y causa desconocida.

Guardar en la carpeta de evidencia del nuevo SCRUM comando exacto, fecha, entorno, versiones y commits/binario, escenarios esperados/ejecutados/aprobados/fallidos/omitidos, HTTP status y JSON sanitizado, RequestId correlacionado con logs, consultas/asserts antes/después y limpieza. Ningún escenario obligatorio omitido o skipped cuenta como aprobado. No guardar JWT, credenciales, conexiones ni datos documentales. Identificar esta evidencia como E2E de API; no atribuir una prueba de navegador que no se realizó.

Si faltan API, login, Docker, permisos o conectividad, registrar la precondición pendiente y conservar el requisito: la implementación NO está validada ni aprobable hasta ejecutar y aprobar los E2E reales. Una justificación de imposibilidad no exime la prueba, ni permite cerrar el SCRUM como completo por unitarios, mocks, compilación o prompt-review.

## RESTRICCIONES CRÍTICAS

1. No cambiar el alta moderna ni eliminar la selección obligatoria de los consumidores manuales existentes.
2. No modificar FECHA_INICIO ni una FECHA_SELECCION existente; no actualizar por IdTareaWorkflow todas sus filas.
3. No reasignar propietario/actividad/flujo ni cambiar los dos campos de módulo como efecto lateral.
4. No activar si la preparación exigida falla ni confirmar una normalización nueva si falla la toma.
5. No introducir escrituras en GET de política, transiciones, estado activo o consultas documentales.
6. No ejecutar reparaciones manuales, migraciones masivas, SQL operativo contra las tareas del diagnóstico ni reencolar activos automáticamente.
7. No modificar React ni los filtros de bandejas para ocultar inconsistencias de preparación.
8. No declarar corregido el propietario inicial, el marcador del POST, el envío completo o todas las tareas históricas por completar esta actualización.

## CRITERIOS DE ACEPTACIÓN

La rama de tarea existente deja de eludir preparación; normaliza únicamente selección ausente de un estado inicial validado; conserva contrato, identidad y fechas existentes; activa Radicación coordinadamente; mantiene módulos y consumidores; demuestra concurrencia y ausencia de cambios parciales en la topología admitida; publica diagnóstico seguro y compatible con evidencia ERR-01..08. Los E2E reales obligatorios deben estar ejecutados y aprobados, sin sustituirlos por skips o justificaciones; de lo contrario, no aprobar la implementación ni declarar completo el SCRUM.

La reparación de históricas ya activas queda expresamente fuera del endpoint tomar: conserva su rechazo. Documentar esos casos y el contrato/diseño de una preparación controlada futura como trabajo separado, sin implementar otra API por este prompt. El caso 1070 no es criterio de éxito de tomar pendiente mientras siga activo.

## DOCUMENTACIÓN TÉCNICA Y COORDINACIÓN

Asignar un SCRUM real antes de implementar y crear su propia carpeta, siguiendo `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`, concretada en `Docs/Radicacion/Tramite/Core/SCRUM-[ID]-normalizar-seleccion-al-tomar-pendiente/`. No usar literalmente un ID ficticio ni acumular cambios en SCRUM anteriores o en esta exploración.

Documentar diseño, cambios por capa, contrato/errores, transacciones, pruebas ejecutadas, observabilidad, límites y rollback. Separar evidencia nueva de datos históricos. Frontend documenta compatibilidad, sin atribuir cambios inexistentes.

Ubicar documentación existente y actualizar documentación existente de navegación con enlaces al nuevo SCRUM cuando corresponda, preservando versiones y evidencias previas. En la carpeta propia generar `01-Resumen.md`, `03-Cambios-Tecnicos.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `07-Pruebas.md`, `08-Observabilidad.md`, `09-Riesgos-Y-Compatibilidad.md` y `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`. Los antecedentes pueden usar `02-Cambios-Tecnicos.md` o `05-Pruebas.md`; enlazarlos con sus nombres reales sin duplicar documentos vacíos para cambiar numeración.

Mantener en esa carpeta las evidencias sanitizadas y `architecture-review.json`. Revisión final vinculada a commits efectivos de Services, Repository, API y demás repos tocados, no a referencias anteriores al último cambio.

El coordinador conserva documentación y pruebas; Services orquesta y decide; Repository persiste y coordina la transacción mediante infraestructura aprobada; API conserva frontera/errores; Models solo recibe tipos internos necesarios. Evitar cambios de DTO público. Cada traspaso debe incluir [AGENTS del coordinador](../../../../AGENTS.md), [ERR-01..08](../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), este prompt, archivos autorizados y rutas de evidencia. Estas instrucciones no se heredan automáticamente en repos hermanos.

## ENTREGABLE FINAL

Entregar commits, predicado inicial, normalización, transacciones, contrato HTTP, resultados, revisión ERR-01..08, documentación y riesgos residuales. Sin atribuir reparaciones o E2E no ejecutados.
