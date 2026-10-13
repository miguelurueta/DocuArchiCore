# Evidencia de implementación SCRUM-417

## Baseline

| Repositorio | Baseline `origin/main` | Estado inicial |
|---|---|---|
| DocuArchiCore | `e5d7079223a0eb1513c79e54b5a238043f1056b1` | rama SCRUM-417 limpia |
| MiApp.Models | `30e103994a3755c307532c506e8606ba5802f6d2` | limpio |
| MiApp.Repository | `642acbfdfab76f4ca499a435c0eae02e590027b4` | checkout canónico limpio; worktree SCRUM-417 aislado |
| MiApp.Services | `92453c292ff6f95fe9729027a2695d4e2f4fe7ca` | checkout canónico limpio; worktree SCRUM-417 aislado |
| DocuArchi.Api | `d787ad8025baf00da0479623d6460b1d4818d058` | checkout canónico limpio; worktree SCRUM-417 aislado |

Los checkouts canónicos que seguían sobre ramas fusionadas de SCRUM-423 no se cambiaron. Los
worktrees de SCRUM-417 se crearon desde `origin/main` bajo `.tmp/opsxj/scrum-417/` para no
interferir con otras consolas.

## Contraste moderno y legacy

- La política moderna ya valida propietario de Radicación, estado `0`, plantilla/tipo documental,
  matriz de modalidad e `IdTareaWorkflow > 0` antes de invocar el gateway.
- `WorkflowPreviewAuthorizationService` resuelve de claims la identidad Gestión–Workflow y exige
  una única relación con usuario, grupo y ruta positivos.
- `WorkflowTaskPreviewRepository` exige tarea seleccionada, sin fecha fin y `ESTADO_TAREA = 0`, con
  límite dos para detectar ambigüedad.
- `IWorkflowRadicacionPreparationRepository` ya resuelve una única fila de
  `ra_rad_estados_modulo_radicacion` por tarea y estado mediante Dapper/QueryOptions; el gateway
  debe comparar el identificador resuelto con el solicitado. No se requiere cambio Repository.
- Legacy `Auto_terminar_flujo_documental` comprueba tarea seleccionada, radicado relacionado,
  respuesta del usuario cuando existe, confirmación de respuesta y ausencia de aprobaciones
  pendientes. Luego obtiene plantilla/radicado, usuario destino configurado, relación única con
  usuario Workflow, grupo y actividad, y presenta confirmación humana.
- La confirmación legacy vuelve a validar respuesta y aprobaciones antes de terminar. Por tanto,
  una fecha no basta y el gateway no puede inventar destino/token ni sustituir la revalidación del
  comando.
- La semántica de destino gestionado no está demostrada equivalente a `ResponsibleUser`; la rama
  permanecerá en `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE` hasta disponer del servicio compartido.

## Pruebas baseline

| Filtro | Resultado |
|---|---|
| `FullyQualifiedName~RadicationCompletionPolicy` | 10 aprobadas, 0 fallidas, 0 omitidas |
| `FullyQualifiedName~WorkflowPreview` | 28 aprobadas, 0 fallidas, 0 omitidas |
| `FullyQualifiedName~WorkflowTermination` | 36 aprobadas, 0 fallidas, 8 omitidas (integración MySQL/SQL Server) |
| `FullyQualifiedName~WorkflowRadicacionPreparation` | 4 aprobadas, 0 fallidas, 0 omitidas |

La primera compilación con `--no-restore` evidenció activos NuGet desactualizados para
`Microsoft.AspNetCore.Mvc.Testing`; después de `dotnet restore`, los filtros ejecutaron. Persisten
advertencias preexistentes NU1510/NU1903 y NU1900 por consulta de vulnerabilidades sin acceso al
índice de NuGet.

## Implementación y validación focal

- `MiApp.Models`: el contrato interno transporta estado Radicación, plantilla, tipo documental y
  alias Radicación; el DTO HTTP no cambió.
- `MiApp.Repository`: sin diff. El gateway consume únicamente los puertos read-only existentes de
  tarea activa y preparación Radicación.
- `MiApp.Services`: gateway real con revalidación de identidad, tarea, propietario y relación
  tarea–Radicación; URI canónica de preview; destino gestionado detrás de resolvedor explícito con
  fallback cerrado.
- `DocuArchi.Api`: DI modular reemplaza el gateway indisponible como registro predeterminado; no se
  modificó `Program.cs`.
- Frontend, `CloseRadication`, esquema, creación/cierre de tareas y comandos Workflow no cambiaron.

| Validación aislada SCRUM-417 | Resultado |
|---|---|
| `dotnet build MiApp.Models.csproj --configuration Debug --no-restore` | 0 errores |
| `dotnet build MiApp.Services.csproj --configuration Debug --no-restore` | 0 errores; advertencias preexistentes |
| `dotnet build DocuArchi.Api.csproj --configuration Debug --no-restore` | 0 errores; advertencias preexistentes |
| arnés focal enlazado a los worktrees SCRUM-417 | 23 aprobadas, 0 fallidas, 0 omitidas |

El arnés temporal vive bajo `.tmp/opsxj/scrum-417` y no se versiona. Permite probar el código de
los satélites sin cambiar los checkouts canónicos que pueden estar siendo usados por otra consola.
La reconstrucción estándar de Core se ejecutará después de integrar los satélites, según el orden
compatible del cambio.

## E2E live

Se creó el escenario oficial
`Tools/e2e-agent/test/scrum417RadicationWorkflowPolicy.live.e2e.test.js`, diseñado para autenticar,
descubrir un estado/tarea real del usuario, ejecutar únicamente GET y comparar las filas de
Radicación/Workflow antes y después.

La API aislada SCRUM-417 arrancó en un puerto dedicado con la feature habilitada. El login real
respondió `200` pero exigió segundo factor y no entregó JWT. El flujo normal de autenticación creó
un challenge OTP transitorio en su persistencia; no se leyó ni reutilizó el código y no se eliminó
el registro de seguridad. El endpoint de política no llegó a invocarse y no hubo escritura en
Radicación o Workflow. La instancia aislada fue detenida. El E2E queda bloqueado, no aprobado,
hasta disponer de un mecanismo autorizado de segundo factor/token.
