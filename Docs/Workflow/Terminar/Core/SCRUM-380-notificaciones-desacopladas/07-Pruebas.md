# Pruebas de SCRUM-380

## Estado del E2E real

Fecha de verificación: 2026-10-02.

El E2E real de notificaciones desacopladas queda **no ejecutado y no aprobado** por ausencia de recursos operativos. La disposición de su tarea OpenSpec se completó trasladándolo al gate obligatorio de `13-Gate-Operativo-Pendiente.md`; documentar el diferimiento no equivale a aprobar la prueba. La inspección no destructiva de la infraestructura local encontró:

- no existe `Tools/e2e-agent/test/scrum380NotificacionesDesacopladas.live.e2e.test.js`;
- no existe `Tools/e2e-agent/config.local.json`;
- no están definidas las variables requeridas para URL, usuario, contraseña, empresa, destinatarios ni conexión E2E;
- los `appsettings` locales contienen aliases MySQL, pero no una sección operativa `EmailDispatch` ni una selección `AZURE_ACS` verificable;
- no se proporcionó una base objetivo autorizada en la que comprobar `NOTIFICACION_TAREA_WORKFLOW`, remitentes de empresa o estados posteriores por `MessageId`.

Por estas razones no se enviaron solicitudes HTTP, no se modificaron tareas reales, no se escribieron filas de outbox y no se intentó una entrega de correo.

## Matriz pendiente

| Escenario | Resultado requerido | Estado 2026-10-02 |
|---|---|---|
| Transición con destinatario individual | HTTP exitoso, `IdEmailOutbox`, `MessageId` y consulta posterior de estados | Bloqueado por entorno no configurado |
| Transición con destino grupal | `To` con integrantes activos y una identidad durable de envío | Bloqueado por entorno no configurado |
| Finalización | estado final creado, tarea sucesora nula y correo relacionado con tarea/estado | Bloqueado por entorno no configurado |
| Configuración de correo ausente | terminación confirmada y alarma sanitizada sin rollback | Bloqueado por falta de fixture/base autorizada |

## Precondiciones para reanudar

1. API desplegada desde las ramas de SCRUM-380 y accesible desde el runner.
2. Credenciales E2E no productivas y empresa autorizada, inyectadas por variables de entorno o almacén seguro.
3. Base Workflow con fixtures recuperables para destino individual, grupal y actividad final.
4. Catálogo activo `NOTIFICACION_TAREA_WORKFLOW` con proveedor `AZURE_ACS` y tipo `NORMAL`.
5. Un remitente activo inequívoco para la empresa o un selector explícito autorizado.
6. Broker y worker propios del servicio de correo operativos; Workflow no inicia otro worker.
7. Destinatarios controlados de prueba y autorización expresa para producir los cuatro cambios de estado.

La evidencia futura debe conservar únicamente request/response sanitizados, IDs técnicos, códigos y estados. No debe almacenar JWT, contraseñas, connection strings, cuerpos completos ni direcciones de correo completas.

## Cobertura automática disponible

Las pruebas unitarias y contractuales sí validan el orden `commit -> despacho`, resolución individual/grupal, finalización sin tarea sucesora, alarmas no bloqueantes, IDs de outbox y replay idempotente. Esa cobertura no sustituye el E2E real ni demuestra la entrega física del mensaje.

También se valida el modo de capacidad instalada: con `EmailDispatch:EnableDispatchService=false`, DI resuelve `DisabledWorkflowTaskNotificationDispatcher`, no registra `IServiceDespachoCorreo`, no agrega un worker Workflow y devuelve `NotRequested` sin I/O. Esto demuestra compatibilidad del modo apagado, no un envío de correo.

## Corrida controlada terminada sin servicio de correo

Se ejecutó una cadena única mediante `CompleteAsync_DryRunFromControllerToEmailBoundary_BuildsRequestAfterCommitWithoutSending`:

```text
WorkflowTaskTerminationsController.CompleteAsync
  -> claims IdUsuarioWorkflow=71 y emp=10
  -> AutoMapper / CompleteWorkflowTaskCommand
  -> CompleteWorkflowTaskService.CompleteAsync
  -> transición final y commit controlado
  -> WorkflowTaskNotificationDispatcher.DispatchAsync
  -> contexto individual y destinatario controlado
  -> WorkflowTaskNotificationMessageComposer.Compose
  -> WorkflowTaskEmailDispatchRequestFactory.Create
  -> IServiceDespachoCorreo capturador de pruebas
```

La corrida afirmó que el capturador fue invocado después del commit; la tarea cerrada fue `501`, el estado final creado `779` y `IdTareaSucesora` permaneció nulo. También verificó `emp=10`, destinatario, asunto, cuerpos, codificación HTML, proceso, entidad, referencias, correlación, idempotencia y que remitente/proveedor/tipo quedaron nulos para resolución server-side.

El capturador no persiste `ra_email_outbox`, no publica en broker y no llama proveedor. Por tanto, esta corrida completa la verificación interna de construcción y orquestación, pero no sustituye la E2E real de despacho/entrega ni permite consultar estados reales por `MessageId`.

Validación incremental del modo apagado, ejecutada el 2026-10-02:

| Comando/filtro | Resultado |
|---|---|
| `dotnet build MiApp.Services.csproj --no-restore --verbosity quiet` | Aprobado; 0 errores; `NU1900` por feed de vulnerabilidades |
| `dotnet build DocuArchi.Api.csproj --no-restore` | Aprobado; 0 errores; advertencias preexistentes |
| `FullyQualifiedName~WorkflowTerminarDependencyInjectionTests\|FullyQualifiedName~Scrum380NotificationDocumentationTests` | 9 aprobadas, 0 fallidas, 0 omitidas |
| `FullyQualifiedName~CompleteAsync_DryRunFromControllerToEmailBoundary` | 1 aprobada, 0 fallidas, 0 omitidas; sin consumo del servicio de correo |
| `FullyQualifiedName~Workflow.Terminar` | 250 aprobadas, 0 fallidas, 8 omitidas por fixtures MySQL/SQL Server |
| `openspec.cmd validate scrum-380-notificaciones-desacopladas --strict` | Aprobado; código 0 |
| `opsxj:docs-review -- SCRUM-380` | Aprobado; revisión local sin Jira ni GitHub |

## Revalidación desde los checkouts locales canónicos

Después de retirar los worktrees temporales de preparación, los seis repositorios locales normales quedaron posicionados en `scrum-380-notificaciones-desacopladas`. Desde `DocuArchiCore` se reejecutó:

| Comando/filtro | Resultado |
|---|---|
| `openspec.cmd validate scrum-380-notificaciones-desacopladas --strict` | Aprobado; código 0 |
| `FullyQualifiedName~Scrum380NotificationDocumentationTests\|FullyQualifiedName~CompleteAsync_DryRunFromControllerToEmailBoundary` | 5 aprobadas, 0 fallidas, 0 omitidas |

La recompilación emitió advertencias preexistentes de nulabilidad y `NU1903` para `Microsoft.OpenApi` 2.3.0; no produjo errores. Esta revalidación demuestra que documentación, diagramas y preparación del despacho se resuelven desde las rutas locales canónicas. No sustituye el E2E real con outbox, broker, worker y proveedor.

### Contrato de documentación y diagramas

Comando ejecutado:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~Scrum380NotificationDocumentationTests" --no-restore --verbosity minimal
```

Resultado 2026-10-02: 4 aprobadas, 0 fallidas, 0 omitidas. Se observaron advertencias preexistentes de compilación y `NU1900` por indisponibilidad del índice de vulnerabilidades; no alteraron el resultado.

El filtro documental completo usado por CI también se ejecutó localmente después de integrar SCRUM-380: 28 aprobadas, 0 fallidas y 0 omitidas.

La misma clase se añadió al paso `Validate documentation diagrams against compiled code` de `.github/workflows/reusable-multirepo-backend-build.yml`. La ejecución local valida:

- inventario explícito de cuatro diagramas requeridos y documentos obligatorios;
- bloques Mermaid cerrados y gramática soportada;
- archivos fuente trazados dentro del repositorio declarado;
- tipos, interfaces, DTOs, propiedades, métodos, pertenencia, parámetros, retornos y sobrecarga exacta mediante reflexión sobre ensamblados compilados;
- exclusión de resolución únicamente para etiquetas con convención `EXT:` y `CONCEPT:`.

Esta prueba demuestra existencia y correspondencia estructural. No demuestra por sí sola fidelidad completa del comportamiento, entrega real de correo ni cobertura de todos los casos de uso.

## Validación final multirrepositorio

Ejecución 2026-10-02:

| Validación | Resultado |
|---|---|
| `dotnet build MiApp.DTOs.csproj --no-restore` | Aprobada; 0 errores, 0 advertencias |
| `dotnet build MiApp.Models.csproj --no-restore` | Aprobada; 0 errores, 0 advertencias |
| `dotnet build MiApp.Repository.csproj --no-restore` | Aprobada; 0 errores; `NU1900` por feed de vulnerabilidades |
| `dotnet build MiApp.Services.csproj --no-restore` | Aprobada; 0 errores; `NU1900` por feed de vulnerabilidades |
| `dotnet build DocuArchi.Api.csproj --no-restore` | Aprobada; 0 errores; `NU1900` por feed de vulnerabilidades |
| Suites focales Workflow/DTO/mapping/DI/controller/documentación | 101 aprobadas, 0 fallidas, 0 omitidas |
| `EmailRepository.Tests` completa | 53 aprobadas, 0 fallidas, 1 omitida (`IdempotenciaMySqlTests`, requiere fixture real) |
| OpenSpec estricto | Aprobado con código 0 |

Los cinco repos satélite no contienen proyectos `*Tests.csproj`; sus contratos se ejercitan desde los dos proyectos de prueba coordinadores. La advertencia `NU1510` de `EmailRepository.Tests` y las `NU1900` son preexistentes y no se ocultaron.

## Compatibilidad durante publicación secuencial

Revalidación 2026-10-04 después de detectar que el CI de `MiApp.Services` recompila temporalmente la API anterior:

| Validación | Resultado |
|---|---|
| `dotnet build MiApp.Services.csproj --configuration Release --no-restore --verbosity quiet` | Aprobada; 0 errores, 0 advertencias en la ejecución incremental |
| `FullyQualifiedName~ServicioDespachoCorreoTests` | 15 aprobadas, 0 fallidas, 0 omitidas |
| `LegacyOverloadRejectsMissingCompanyWithoutSideEffects` | Aprobada; `EMAIL_COMPANY_REQUIRED`, cero llamadas a repositorio y cola |

La sobrecarga obsoleta existe únicamente como puente para publicar los repositorios en orden. No se usa para el flujo nuevo, no sustituye el claim `emp` y no habilita envío sin empresa autenticada.
