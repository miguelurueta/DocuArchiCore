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
| regresión integrada `RadicationCompletionPolicy|WorkflowPreview|WorkflowRadicacionPreparation|WorkflowTermination` en el arnés aislado | 94 aprobadas, 0 fallidas, 8 omitidas |
| `opsxj:docs-review` sobre documentación SCRUM-417 | PASS |
| `openspec validate scrum-417-terminar-tarea-activa-enviar-gestion --strict` | PASS |

El arnés temporal vive bajo `.tmp/opsxj/scrum-417` y no se versiona. Permite probar el código de
los satélites sin cambiar los checkouts canónicos que pueden estar siendo usados por otra consola.
La reconstrucción estándar de Core se ejecutará después de integrar los satélites, según el orden
compatible del cambio.

Los ocho casos omitidos son seis integraciones MySQL, una integración SQL Server y un smoke SQL
Server condicionados a contenedores/conectividad. La evidencia live reutilizada de SCRUM-379 sí
cubre commit, replay, rollback y concurrencia MySQL del motor que SCRUM-417 no modifica. Un intento
de ejecutar el proyecto estándar antes de fusionar satélites falló al compilar, porque el checkout
canónico de Services aún no contiene el gateway nuevo; esto confirma la necesidad del orden
multi-repo y no se presenta como regresión funcional.

## Evidencia E2E reutilizada

SCRUM-417 no introduce un comando de terminación, un endpoint nuevo ni escrituras: compone en la
política de Radicación capacidades read-only existentes de Workflow. Por ello se reutiliza la
evidencia live reciente de los componentes propietarios, en lugar de duplicar su fixture SQL:

| Evidencia | Cobertura reutilizada | Resultado |
|---|---|---|
| SCRUM-390, `Docs/Workflow/Terminar/Core/SCRUM-390-preview-transiciones-workflow/Evidencias/e2e-live-summary.json` | JWT y Kestrel reales; autorización y propietario; preview Ruta/Flujo; 100 lecturas concurrentes; tablas y tareas sin cambios; cleanup del fixture | aprobada |
| SCRUM-379, `Tools/e2e-agent/reports/scrum-379-conectores-finales-live/summary.json` y documentación canónica | terminación Final real, replay idempotente y cleanup; confirma que el comando Workflow que SCRUM-417 no modifica permanece operativo | aprobada; reporte local histórico |
| SCRUM-417, arnés focal enlazado a worktrees | composición de política, identidad, tarea activa, propietario, relación exacta Radicación–Workflow, URI canónica, DI y ausencia de puertos de escritura | 23 aprobadas |

La reutilización no se presenta como una ejecución live del GET de política con el nuevo gateway.
Se intentó esa ejecución contra la API aislada, pero el login exigió segundo factor y no entregó
JWT. El flujo normal creó un challenge OTP transitorio; no se leyó el código, no se alteraron
datos de Radicación/Workflow y la API fue detenida. Dado que el escenario propuesto duplicaba
autenticación, descubrimiento y fixture ya probados en SCRUM-379/390, se retiró del agente E2E.
El riesgo residual de ensamblaje HTTP queda acotado y declarado; lo cubren las pruebas focales de
servicio, contrato y DI, pero no se afirma una nueva corrida live de SCRUM-417.

El inventario `e2e:inventory` para el alcance SCRUM-417 devolvió `specificCoverageFound=false`.
Este resultado confirma que no debe atribuirse cobertura directa inexistente; la decisión de
reutilización y el riesgo residual quedan expresos en la documentación canónica.

## Revisión arquitectónica y alcance del diff

La comparación contra `origin/main` confirma la secuencia declarada:

- `MiApp.Models`: un modelo interno de contexto; sin DTO HTTP.
- `MiApp.Services`: gateway read-only nuevo y propagación de contexto desde la política.
- `DocuArchi.Api`: únicamente composición DI modular.
- `MiApp.Repository`, `MiApp.DTOs`, `DocuArchiCore.Abstractions` y frontend: sin cambio de código.
- `DocuArchiCore`: pruebas, documentación, OpenSpec y evidencia; sin código productivo.

La revisión según `backend-architecture-review` no encontró hallazgos bloqueantes. Conserva como
riesgos no bloqueantes el destino gestionado indisponible y la falta de una corrida live específica
del GET compuesto; ambos fallan o se declaran de forma explícita, sin atribuir cobertura falsa.
