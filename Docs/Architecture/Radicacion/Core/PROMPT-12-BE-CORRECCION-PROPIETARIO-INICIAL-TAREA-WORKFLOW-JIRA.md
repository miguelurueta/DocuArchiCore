# BE-12 — Corregir propietario inicial Workflow en Radicación Entrante

Fecha: 2026-10-29. Estado: prompt de implementación, sin corrección runtime ejecutada. Asignar un SCRUM nuevo.

Esta versión está preparada para la descripción de Jira. La [especificación completa](PROMPT-12-BE-CORRECCION-PROPIETARIO-INICIAL-TAREA-WORKFLOW.md) permanece en el repositorio, ruta `Docs/Architecture/Radicacion/Core/PROMPT-12-BE-CORRECCION-PROPIETARIO-INICIAL-TAREA-WORKFLOW.md`. Leerla antes de implementar: contiene el diagnóstico, las fuentes y el detalle de validación. Ambos documentos describen el mismo cambio; no crear dos implementaciones ni dos tickets por estas versiones.

## ROL ESPERADO

Actúa como arquitecto y desarrollador backend senior .NET especializado en Radicación, Workflow, identidad, Dapper y contratos HTTP compatibles. Inspecciona código, consumidores y pruebas reales antes de editar. Reutiliza la implementación existente.

## CONTEXTO

El alta actual separa correctamente al radicador del destinatario en Radicación, pero crea la tarea inicial usando al destinatario como propietario Workflow:

```text
usuarioid autenticado -> actor Gestión -> radicador
Destinatario.id_Remit_Dest_Int -> Relacion_Workflow -> usuario/grupo/actividad inicial Workflow
```

`RegistrarRadicacionEntranteService.ValidarUsuarioWorkflowInternoAsync` consulta al destinatario; luego se obtiene su grupo/actividad y se pasan a `RegistrarTareaWorkflowAsync`. El repositorio guarda el usuario recibido en `estados_tarea_workflow.Id_Usuario`.

Caso observado mediante SELECT el 2026-10-29:

| Dato | Actor `luz.aguilera` | Destinatario `carolina.cruz` |
|---|---:|---:|
| Gestión | 141 | 136 |
| Workflow | 137 | 139 |
| Grupo | 44 | 63 |
| Actividad del grupo | 91 | 116 |
| Ruta | 9 | 9 |

La tarea 1071 / estado Workflow 2742 tenía usuario 139, actividad 116, ruta 9, flujo 19, actividad de flujo 91 y usuario específico de flujo cero. Estaba abierta, con selección inicial y marcador de Radicación cero. El estado de Radicación 255 tenía radicador 27, estado 0 y tarea 1071. La respuesta 735 tenía responsable Gestión 136, relacionado con Workflow 139.

Son datos históricos de diagnóstico, no fixtures ni autorización para repararlos. No se capturó el JWT ni la traza del alta para certificar el binario que creó esa fila. No confundir con tarea 968/estado 223 ni con tarea 1070/estado 254.

## OBJETIVO Y ALCANCE

Corregir la preparación de nuevas tareas iniciales en el endpoint existente:

```http
POST /api/radicacion/registrar-entrante
```

El propietario, grupo y actividad iniciales deben proceder del actor autenticado, con identidad única y configuración coherente de ruta/flujo. El destinatario debe conservar su papel de destino de gestión y responsable de respuesta.

Conservar ruta HTTP, query `tipoModuloRadicacion`, request, respuesta y consumidores existentes. Incluir únicamente ajustes mínimos de servicio, resolución de identidad, persistencia o DI que se demuestren necesarios, más sus pruebas y diagnóstico de errores. No crear otra API ni trasladar la decisión al frontend.

## ANTECEDENTES OBLIGATORIOS

Leer y enlazar desde la documentación del nuevo SCRUM:

- [SCRUM-92](../../../Radicacion/Tramite/SCRUM-92-Integracion-Backend.md): resolución histórica del usuario interno. El blame revisado ubica la consulta por destinatario en Services `c8877ee`.
- [SCRUM-93](../../../Radicacion/Tramite/SCRUM-93-Integracion-Backend.md): actividad relacionada al grupo.
- [SCRUM-95](../../../Radicacion/Tramite/SCRUM-95-Integracion-Backend.md): evolución histórica del tipo de envío; contrastar con código actual.
- [SCRUM-98](../../../Radicacion/Tramite/SCRUM-98-Integracion-Backend.md): creación/reutilización de tarea y argumentos.
- [SCRUM-329](BE-06-fuente-tipo-modulo-envio-radicacion/01-Resumen.md): fuente canónica backend.
- [PROMPT-11](PROMPT-11-BE-CORRECCION-TOMAR-PENDIENTE-MODULOS-2-Y-3.md): límites con tomar pendiente y módulo 3.
- [Exploración de terminación, sección 15](../TerminarTarea/Exploracion/EXPLORACION-TERMINAR-TAREA-RADICACION-ENTRANTE.md#15-diagnóstico-de-identidad-y-propietario-de-la-tarea-968) y [diagnóstico de política/envío](../TerminarTarea/Exploracion/DIAGNOSTICO-POLITICA-Y-ENVIO-RADICACION-2026-10-28.md): separación actor/destinatario y causas independientes.

Revisar los contratos implementados de SCRUM-417, 418 y 421 como regresión. La documentación histórica no sustituye el código actual.

## EVIDENCIA LEGACY

Leer en `D:/imagenesda/DocuachiNet/DocuArchiNet/`:

- `radicador/Class_ra_rad_estados_modulo_radicacion.vb`, `Asignar_radicado`, llamada a `Registra_flujo_documento` alrededor de líneas 1475-1482.
- `workflow/ClassWorkflow.vb` y el origen de los valores de sesión usados allí.

El legado entrega `Session("Id_actividad_Workflow")` y `Session("Id_Usuario_Workflow")` como actividad/usuario iniciales. Verificar sus fuentes y distinguirlos del destinatario y del usuario específico de flujo. No copiar WebForms, Session, ASMX ni SQL concatenado.

## RUTAS CANÓNICAS Y ARQUITECTURA

Desde el coordinador, revisar:

```text
../DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionController.cs
../MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs
../MiApp.Services/Service/Radicacion/Tramite/TomarRadicadoPendienteService.cs
../MiApp.Services/Service/Workflow/Terminar/WorkflowPreviewAuthorizationService.cs
../MiApp.Services/Service/Radicacion/Terminar/WorkflowTerminationPolicyGateway.cs
../MiApp.Repository/Repositorio/GestorDocumental/usuario/RemitDestInternoR.cs
../MiApp.Repository/Repositorio/Workflow/Usuario/UsuarioWorkflowR.cs
../MiApp.Repository/Repositorio/Workflow/Grupo/GruposWorkflowR.cs
../MiApp.Repository/Repositorio/Workflow/Flujo/SolicitaDatosActividadInicioFlujoRepository.cs
../MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs
../MiApp.Repository/Repositorio/Workflow/RutaTrabajo/RegistroRadicadoTareaWorkflowRepository.cs
../MiApp.Repository/Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs
../MiApp.Repository/Repositorio/Radicador/Tramite/RegistroSolicitudRespuestaBuilder.cs
```

Inspeccionar interfaces, modelos, catálogo, serializadores y DI reales. El patrón `DocuArchi.Api/Controllers/<Dominio>/<Componente>/` se concreta en el controller existente anterior; el de servicio es `MiApp.Services/Service/<Dominio>/<Componente>/`. No generar reemplazos.

Conservar `[ApiController]`, `[Authorize]` y `AppResponses<T>`. El controller debe delegar a service/use case: no SQL ni acceso directo a repositorios. Verificar Swagger/OpenAPI y documentar únicamente los errores afectados sin cambiar el contrato exitoso.

Reutilizar `DapperCrudEngine` + `QueryOptions` para lecturas que lo requieran; conservar el INSERT parametrizado y su transacción actual. No migrar el repositorio completo ni introducir otro ORM.

Reutilizar `ErrorCatalog`, `ErrorDescriptor` y `ErrorResponseFactory` del módulo o demostrar un mecanismo existente equivalente. No crear otra infraestructura por cumplir nombres de clases.

Si cambia DI, usar extensión modular conforme a `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`; revisar `RadicacionServiceCollectionExtensions.cs` y `WorkflowTerminarServiceCollectionExtensions.cs`. En `Program.cs` solo llamada de alto nivel equivalente a `builder.Services.Add<Modulo>(builder.Configuration)`, sin registros individuales nuevos ni reorganización ajena al cambio. Resolver los marcadores a nombres reales.

Frontend a revisar como consumidor: `D:/imagenesda/React/DocuArchiCore.react/src/modules/radicacion/adapters/radicacionRegistroRequest.mapper.ts`. No rediseñar React ni exigirle nuevos IDs de propietario.

## CAMBIOS REQUERIDOS Y DECISIONES CERRADAS

### 1. Inventariar identidad y efectos

Trazar controller -> servicio -> repositorio -> INSERT. Para actor Gestión, radicador, destinatario, propietario Workflow, grupo, actividad, ruta y contexto de flujo, documentar fuente y consumidor. Identificar qué validaciones deben resolverse antes de las escrituras. Revisar contratos y consumidores antes de editar; no tratar pruebas que replican el error como autoridad funcional.

### 2. Resolver al actor Workflow

Reutilizar la estructura de Gestión ya consultada con `idUsuarioGestion` y, cuando corresponda, el mecanismo canónico de resolución por Gestión usado por autorización Workflow. Evitar consultas duplicadas y resolvedores incompatibles.

Exigir:

- Actor Gestión positivo, procedente de autenticación validada. `usuarioid` no es directamente ID Workflow ni ID radicador.
- Relación Workflow válida cuando el módulo requiera crear tarea.
- Identidad Workflow única por actor Gestión, coherente entre `remit_dest_interno.Relacion_Workflow` y `usuario_workflow.Relacion_Gestion`, y con la identidad que resolverá la autorización posterior.
- Cuenta habilitada según campos/reglas reales; no inventar columnas ni asumir habilitación por ID positivo.
- Rechazo de ausencia, relaciones cruzadas o ambigüedad antes de escribir. Una consulta por clave con `Limit = 1` no demuestra unicidad por `Relacion_Gestion`.

No buscar otro usuario por compartir el radicador ni usar al destinatario como fallback. Alias, usuario, grupo y actividad autoritativos proceden del servidor. Usar nombres internos que distingan al actor del destinatario; no crear DTOs públicos para esta decisión.

### 3. Resolver grupo, actividad y ruta coherentes

Obtener grupo del actor y actividad inicial configurada para ese grupo. Validar existencia, habilitación y relaciones con mecanismos existentes. La ruta del trámite sigue la resolución canónica backend; comprobar que admite al actor/grupo/actividad. No sustituir silenciosamente la ruta por la del actor ni conservar actividad del destinatario.

Rechazar conflictos de configuración antes del repositorio de alta. Cambiar únicamente `Id_Usuario` dejando actividad 116 de otra identidad no es una solución.

### 4. Conservar la semántica del contexto inicial de flujo

Son argumentos diferentes:

```text
idUsuarioWorkflow -> estados_tarea_workflow.Id_Usuario
actividadInicioFlujo.IdUsuarioWorkflowFlujoTrabajo
  -> ID_USUARIO_WORKFLOW_FLUJO_TRABAJO
```

El segundo procede de configuración y era cero en 1071. Inspeccionar también la semántica de actividad y actividad de flujo; no intercambiar identificadores de tablas distintas por ser positivos.

Con usuario específico cero, conservar la semántica vigente. Cuando esté informado, validar compatibilidad con el propietario efectivo y el origen de Radicación. No copiarle el actor ni borrarlo para superar el gateway. Si prescribe un propietario incompatible y no existe mecanismo soportado de fases, rechazar antes de escribir y documentar la limitación; no cambiar globalmente el modelo de propietarios.

### 5. Integrar la creación y preservar las demás responsabilidades

`RegistrarTareaWorkflowAsync` debe recibir:

- `idUsuarioWorkflow`: identidad validada del actor.
- `idActividadWorkflow`: actividad inicial coherente del grupo del actor.
- Ruta/nombre de ruta, flujo, gabinete y relaciones: fuentes canónicas backend vigentes y validadas.
- Actividad/usuario específico de flujo: configuración validada según su semántica.

El repositorio materializa esos parámetros; no debe reinterpretar la identidad. Conservar parametrización, `FECHA_SELECCION`, duración inicial, marcador, estados y límites transaccionales actuales. No prometer atomicidad DA/Workflow no demostrada.

Mantener `requestCanonico.Destinatario` y sus validaciones. `RegistroSolicitudRespuestaBuilder` debe conservar al destinatario en `ID_REMIT_DEST_INT`; no sustituirlo por el actor. Mantener al radicador del actor y las fuentes correctas de auditoría sin cambios ajenos.

### 6. Respetar módulos, tareas existentes y autorizaciones

La decisión de creación sigue `util_tipo_modulo_envio` canónico backend. Módulo 2 conserva creación/reutilización vigente; módulo 3 no incorpora creación ni nuevos requisitos Workflow por este cambio.

Si hay tarea existente, conservar el recorrido vigente sin reasignarla ni crear una sustituta. Revisar el provisionador de tomar pendiente como referencia y consumidor común, sin cambiar su política.

Mantener las comprobaciones de propietario del gateway, preview y POST. Una alta corregida no demuestra que todo envío posterior sea ejecutable: selección, respuesta, aprobaciones, conectores, tokens y topología conservan sus validaciones.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente.

Alcance: validaciones y fallos afectados de `POST /api/radicacion/registrar-entrante` hasta su respuesta HTTP. Aplicar [ERR-01 a ERR-08](../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), preservando contratos vigentes. Este documento no certifica runtime.

- **ERR-01/02:** publicar en respuesta HTTP diagnóstico técnico sanitizado con etapa (`Stage`), operación (`Operation`), código técnico (`TechnicalCode`) y detalle (`TechnicalDetail`) disponibles, mediante contrato existente equivalente o metadata aditiva compatible. Separar `errors[].Code` estable y `errors[].UserMessage` funcional; conservar significado de `message` y `meta.RequestId`. No inventar información desconocida ni usar el error genérico como supuesta causa.
- **ERR-03:** preservar causa y cadena entre repositorio, servicio y frontera HTTP, incluidos resultados fallidos sin excepción (`Success=false`/`success=false`). Distinguir ausencia, inconsistencia, ambigüedad y fallo del proveedor cuando exista evidencia. Conservar causa principal y distinguir fallos secundarios de rollback/compensación.
- **ERR-04:** sanitizar antes de truncar. No exponer `ex.Message` crudo, `ex.ToString()`, SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Preferir códigos y descripciones controladas si no se garantiza limpieza del proveedor.
- **ERR-05:** correlacionar respuesta/logs por `RequestId`; registrar `stage`, `operation`, `errorCode`, `metaStatus`, `durationMs` y `usuarioId` resuelto cuando sea pertinente. No registrar JWT, tokens, passwords, connection strings, contenido documental, request completo ni SQL sensible.
- **ERR-06:** mantener diagnóstico seguro disponible en Production y visible en Network sin depender de stdout, Development, debugger, dumps ni páginas de excepción. No prometer mensajes de Console sin un comportamiento frontend implementado y probado.
- **ERR-07:** inspeccionar consumidores, serializadores y resolución de HTTP status antes de editar. Preservar significado de `message`, códigos y estados existentes de condiciones no modificadas; documentar errores nuevos y demostrar compatibilidad. Si hay contrato diagnóstico equivalente, identificarlo y probarlo sin duplicación ni migración general.
- **ERR-08:** ejecutar pruebas de respuesta HTTP serializada, contrato, sanitización, propagación, compatibilidad y correlación observable, también en Production. Cubrir causa conocida/desconocida, resultado fallido sin excepción y fallo secundario cuando exista. Un PASS textual, build o lista de campos no certifica cumplimiento ni resolución del incidente histórico.

Registrar `architecture-review.json.apiErrorReview` con `scope = existing_api_errors`, razón concreta y exactamente ocho entradas ERR-01..ERR-08. Cada una debe incluir explicación observada, código/prueba/resultado con rutas y hashes finales, comando realmente ejecutado y resultado sanitizado. No marcar como aprobada una prueba omitida ni fabricar evidencia. Limitar los cambios de errores a las ramas afectadas; no remapear globalmente la política de terminación.

## PRUEBAS OBLIGATORIAS

### Unitarias/focales del servicio

Usar identidades, grupos y actividades diferentes para actor y destinatario:

| Escenario | Resultado |
|---|---|
| Actor A / destinatario B | INSERT con usuario/actividad A; respuesta y destino continúan B. |
| Actor igual al destinatario | Alta válida sin duplicación. |
| Solo cambia destinatario B -> C | Propietario inicial sigue A. |
| Solo cambia actor A -> D | Propietario y actividad proceden de D. |
| Actor sin relación, destinatario válido | Rechazo previo a escrituras, sin fallback. |
| Relación cruzada o ambigua | Rechazo sin elegir primera fila. |
| Usuario/grupo/actividad inexistentes o no habilitados | Rechazo conforme a reglas reales antes del alta. |
| Ruta incompatible | Rechazo sin sustituir ruta ni grupo. |
| Usuario específico de flujo cero/compatible | Propietario efectivo coherente; preservar configuración. |
| Usuario específico incompatible | Rechazo sin borrar/sobrescribir el campo. |
| Hints del cliente manipulados | No deciden identidad, grupo, actividad ni alias. |
| Alias requerido ausente | Error controlado anterior a las escrituras. |
| Módulo 3 sin identidad/alias Workflow | Conserva recorrido de Radicación sin exigencias Workflow nuevas. |
| Tarea existente reutilizable | No crear otra ni cambiar propietario/actividad. |

La prueba `RegistrarRadicacionEntranteAsync_CuandoNoExisteTareaWorkflow_RegistrarTareaWorkflowAsyncSeEjecuta` prepara Workflow 901 para destinatario 33, invoca con actor 10 y espera 901. Corregir esa expectativa funcional; no quitar las aserciones exactas ni reemplazarlas por `It.IsAny<int>()`.

### Persistencia y contrato HTTP

En infraestructura aislada con proveedor real afectado:

1. Registrar A/B y consultar estado Workflow, vínculo de Radicación y solicitud de respuesta. Verificar propietario, actividad, ruta y contexto de flujo, radicador A y responsabilidad B.
2. Verificar que identidad/configuración inválida se rechaza antes de crear filas de Radicación, respuesta o Workflow.
3. Conservar preparación de selección/marcador/estado y relaciones documentales. Comprobar fallos de persistencia/rollback en sus límites reales; registrar cualquier riesgo de alta parcial sin compensaciones improvisadas.
4. Probar el host público con autenticación de prueba: mismo request/response, actor desde claims, errores y HTTP status documentados, causa conocida/desconocida, fallos sin excepción, sanitización antes del truncado, correlación y Production.
5. Verificar que `message`, `Code`, status y consumidor conservan comportamiento para fallos preexistentes no modificados. Comprobar ausencia de secretos/datos documentales en respuesta y logs.

No usar tareas 968, 1070 o 1071 como fixtures mutables ni ejecutar altas/terminaciones sobre los registros del diagnóstico.

### Autorización y regresión

- Una tarea nueva coherente no falla por diferencia de propietario al resolver la autorización del actor si las otras precondiciones están satisfechas.
- Destinatario y tercero siguen rechazados para terminar la tarea inicial por su sola participación en la respuesta.
- Propietario efectivo inconsistente sigue rechazado.
- Enviar/tomar pendiente no reasigna tareas por cambios compartidos.
- Workflow/Gestión de Respuesta, preview y terminación manual/gestionada conservan sus contratos de identidad.
- Los fallos posteriores de respuesta, selección, conectores o token conservan su causa y no se atribuyen automáticamente a este cambio.

## VERIFICACIÓN TÉCNICA

Revisar SDK, referencias, fixtures y conexiones antes de ejecutar. Base focal:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RegistrarRadicacionEntranteServiceTests|FullyQualifiedName~RegistroRadicadoTareaWorkflowRepositoryTests|FullyQualifiedName~RegistrarRadicacionEntranteRepositoryTransactionTests"
```

Agregar las pruebas nuevas de identidad/HTTP y regresiones de gateway/provisionador según archivos afectados. Ejecutar integraciones aisladas y build en el orden real de referencias. No usar binarios previos sin demostrar su procedencia.

Realizar inventario local E2E en `Tools/e2e-agent/`; reutilizar el arnés de registro para un caso focal A/B con verificación persistida. Si no puede ejecutarse, registrar justificación, comando, precondición ausente y bloqueo; dejar pendiente, sin sustituirlo por PASS unitario ni afirmar resolución integral.

Registrar comandos, commits, configuración, aprobadas/fallidas/omitidas y sus razones. Revisar aserciones y resultados además del exit code. No ampliar E2E a envío o terminación productiva.

## DOCUMENTACIÓN TÉCNICA

Ubicar documentación existente enlazada y actualizar documentación existente de navegación con referencias al nuevo SCRUM cuando corresponda. Conservar historia y evidencias anteriores; cambios y pruebas nuevas van en carpeta propia:

```text
Docs/Radicacion/Tramite/Core/SCRUM-<nuevo>-correccion-propietario-inicial-workflow/
```

Es la aplicación de `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`; sustituir el marcador por el ID real.

Documentos requeridos:

- `01-Resumen.md`: problema y antes/después.
- `02-Modelo-De-Requerimientos.md`: decisiones y trazabilidad.
- `03-Cambios-Tecnicos.md`: archivos/justificación por repo.
- `04-Funciones.md`: funciones, parámetros, retorno, efectos y errores.
- `05-Contratos-Api.md`: contrato, errores y compatibilidad HTTP.
- `06-Documento-Tecnico-Frontend.md`: consumidor y compatibilidad.
- `07-Pruebas.md`: comandos, aserciones, resultados y límites.
- `08-Observabilidad.md`: correlación y evidencias ERR-01..08.
- `09-Riesgos-Y-Compatibilidad.md`: flujo, transacciones y datos históricos.
- `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md` y `Diagramas/04-Clases.md`: roles, alta y dependencias afectadas, con representación renderizable.

Los nombres históricos `02-Cambios-Tecnicos.md` / `05-Pruebas.md` tienen otra numeración; aquí usar `03-Cambios-Tecnicos.md` / `07-Pruebas.md` y enlazar antecedentes con sus nombres reales, sin duplicados vacíos.

Guardar evidencia nueva y sus hashes finales en esta carpeta, enlazada desde `architecture-review.json`. No mezclarla con SCRUM anteriores. El diagnóstico 1071 no sustituye casos nuevos aislados de aceptación.

## COORDINACIÓN ENTRE REPOSITORIOS

- `DocuArchiCore`: documentación, pruebas y revisión.
- `MiApp.Services`: corrección principal.
- `MiApp.Repository`: solo ampliación mínima demostrada de resolución/validación; mantener INSERT parametrizado.
- `DocuArchi.Api`: conservar frontera; tocar únicamente para adaptación HTTP compatible necesaria.
- `MiApp.DTOs`/`MiApp.Models`: evitar cambios públicos; internos solo con necesidad demostrada.
- React: revisar consumo; sin nueva selección de propietario.

Cada traspaso debe incluir enlaces al [AGENTS del coordinador](../../../../AGENTS.md), la [norma ERR-01..08](../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), la especificación completa y las rutas reales de evidencia del nuevo SCRUM. Las obligaciones no se heredan automáticamente en repos hermanos. Identificar archivos autorizados, pruebas y commits revisados; la revisión final debe vincular los commits efectivamente probados.

## RESTRICCIONES CRÍTICAS Y CRITERIOS DE ACEPTACIÓN

1. Nuevas tareas con usuario/grupo/actividad del actor, identidad única y contexto de ruta/flujo coherente; no constantes por login, tarea, plantilla o IDs observados.
2. Destinatario y responsable de respuesta separados y preservados. Actor igual/distinto del destinatario demostrado mediante parámetros exactos y filas persistidas.
3. Ausencia, ambigüedad, relación cruzada o configuración incompatible rechazada antes de escribir; sin fallback ni evasión del propietario efectivo.
4. Módulo 3 preservado, fuente canónica backend y tareas existentes reutilizadas sin reasignación ni sustitución.
5. No debilitar gateway, preview, POST ni Gestión de Respuesta. No rediseñar motor, políticas de pendiente/terminación, selección ni `CloseRadication`.
6. No reparar las tareas del diagnóstico, ejecutar migraciones/reasignaciones masivas ni cambiar esquemas o transacciones entre alias. Reparaciones históricas requieren análisis individual y autorización específica.
7. Contrato y consumidor compatibles; evidencia ERR-01..08 ejecutada y revisada por requisito, con Production y correlación.
8. No declarar envío completo resuelto por corregir el alta, ni cumplimiento runtime por prompt-review o build.

## ENTREGABLE FINAL

Entregar archivos/commits por repo; trazabilidad autenticación -> propietario/actividad; comparación A/B; contrato y errores afectados; resultados unitarios, persistencia, HTTP y E2E con omisiones explícitas; `apiErrorReview` verificable; documentación propia enlazada a antecedentes; riesgos y límites residuales. No afirmar reparación del incidente histórico ni ejecución de pruebas pendientes.
