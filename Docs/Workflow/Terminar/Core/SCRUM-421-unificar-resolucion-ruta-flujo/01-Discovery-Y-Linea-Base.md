# SCRUM-421: discovery y línea base

Fecha: 2026-10-18. Estado: discovery realizado; implementación funcional pendiente.
Contexto: `openspec/context/multi-repo-context.md` y `openspec/context/OPSXJ_BACKEND_RULES.md`.

## Alcance

FIX de selección manual por conector: unificar fuente Ruta/Flujo, identidad efectiva y filtros entre preview y preparación del POST. Conservar el motor transaccional, idempotencia, auditoría, outbox y notificaciones. No implementar los Prompts 12, 13, 14 o 15 dentro de este cambio.

## Checkouts inspeccionados

| Repo | Rama | HEAD | Estado previo |
|---|---|---|---|
| DocuArchiCore | scrum-421-terminar-tarea-unificar-resolucion-ruta | 5bd34358b5282269c3cf629d509de791a9dbda25 | Corrección local de workspace-doctor y sus tests |
| DocuArchi.Api | main | 31faa03bd7ab558409b91d19af4c88fcc3bc6ba1 | DocuArchi.Api.csproj.user modificado previamente |
| MiApp.Services | scrum-419-terminar-tarea-corregir-contrato-token | 541dd327c3cdac1cd0495135e300d04f711e8beb | Limpio |
| MiApp.Repository | scrum-419-terminar-tarea-corregir-contrato-token | 7762417ae1bd6cef0ab568e7e130ccbd9ed0ad55 | Limpio |
| MiApp.Models | main | fe8b3eeced39bd0b6ddacb3e92f821a8e19e18d0 | Limpio |
| MiApp.DTOs | scrum-419-terminar-tarea-corregir-contrato-token | 16c2e8506c1d15d0168021c931d166bab2c4fb5b | Limpio |

No se cambiaron ramas ni archivos de los satélites durante este discovery.

## Evidencia de código

| Tema | Hallazgo | Archivo/componente |
|---|---|---|
| Identidad GET | Claims UsuarioIdInt/defaulaliaswf; consulta Relacion_Gestion; exige una relación con usuario, grupo y ruta positivos | MiApp.Services/Service/Workflow/Terminar/WorkflowPreviewAuthorizationService.cs; MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs |
| Identidad POST | Controller obtiene IdUsuarioWorkflow de claims. Preparación compara el propietario con command.WorkflowUserId, pero no reconsulta la relación Gestión–Workflow ni el grupo | DocuArchi.Api/Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs; WorkflowTerminationPreparationResolver.cs |
| Estado activo | estados_tarea_workflow: ESTADO_TAREA=0, FECHA_FIN NULL, FECHA_SELECCION NOT NULL para selección manual; hasta dos filas para detectar ambigüedad | WorkflowTaskPreviewRepository; WorkflowTerminationPreparationTaskRepository |
| Contexto Flujo | ID_FLUJO_TRABAJO, ID_ACTIVIDAD_FLUJO_TRABAJO, ID_USUARIO_WORKFLOW_FLUJO_TRABAJO se proyectan desde el estado activo | Ambos repositorios de tarea |
| Fuente GET | Usa FLUJO_TRABAJO_WF de DAT_ADIC_TAR{RouteName}; no comprueba igualdad con task.FlowId | ConsultarTransicionesDisponiblesService; ResolveConnectorSourceAsync |
| Fuente POST | Usa task.FlowId; valores no positivos llegan como contexto sin flujo | WorkflowTerminationPreparationResolver; TransitionConnectorResolver |
| Ruta GET | Filtra grupo/actividad origen, ruta del conector y pertenencia del destino a la ruta | WorkflowConnectorPreviewRepository.FindRouteAsync |
| Ruta POST | Filtra ruta y actividad, sin grupo ni join de pertenencia del destino | TransitionConnectorRepository.GetRouteConnectorsAsync |
| Flujo GET | Admite usuario fuente NULL/0/usuario efectivo, con joins de destino y pertenencia al flujo | WorkflowConnectorPreviewRepository.FindFlowAsync |
| Flujo POST | Admite NULL/usuario efectivo; no admite 0 y no comparte joins con preview | TransitionConnectorRepository.GetFlowConnectorsAsync |
| Duplicados | Preview rechaza duplicados; ejecución agrupa y elige una fila por prioridad/destino | TryMap; TransitionConnectorResolver.ResolveAsync |
| Revalidación | CompleteWorkflowTaskService vuelve a resolver conectores y usa LockActiveAsync; valida token, propietario y contexto antes de TaskClose | CompleteWorkflowTaskService; WorkflowTaskTransitionRepository |
| Bloqueo MySQL | El lector usa SELECT ... FOR UPDATE | MySqlWorkflowTaskLockReader |

## Dependencias verificadas

- Prompt 12: GetRouteConnectorsAsync y GetFlowConnectorsAsync ya no tienen Limit=2. No reintroducirlo. El límite de dos filas en consultas de tarea/identidad detecta ambigüedad y no limita conectores.
- Prompt 15: ConsultarTransicionesDisponiblesService asigna TokenVersion=task.StateId; preparación compara task.StateId con command.TokenVersion. No rehacer el cambio de contrato.
- El cuerpo HTTP no aporta alias, grupo, ruta ni actividad como autoridad para la selección manual. El usuario Workflow del comando procede de claims, pero falta contrastarlo con la relación persistida vigente en preparación.
- La documentación vigente de SCRUM-390 y las exploraciones describen DAT_ADIC_TAR como fuente del preview. Esto no demuestra que sea prescindible como invariante. Antes de implementar debe decidirse/documentarse la comprobación de consistencia con el estado activo; no eliminarla por suposición.

## Áreas previstas

- MiApp.Services/Service/Workflow/Terminar/: autorización compartida, resolvedor canónico, consumidores preview/preparación.
- MiApp.Repository/Repositorio/Workflow/Terminar/: lectura de tarea y consulta canónica mediante DapperCrudEngine + QueryOptions.
- MiApp.Models/Models/Workflow/Terminar/: ajustes de contexto interno si resultan necesarios; sin nueva tabla prevista.
- DocuArchi.Api: composición DI modular si cambia el constructor; conservar rutas y contrato HTTP.
- MiApp.DTOs: contrato externo a preservar; sin cambio justificado por ahora.
- DocuArchiCore/tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/: pruebas de fuente, filtros, paridad y regresión.
- Documentación existente a actualizar: Docs/Workflow/Terminar/Core/SCRUM-390-preview-transiciones-workflow/ y SCRUM-377-motor-transaccion-atomica-terminar-tarea/.

## Línea base intentada

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~WorkflowPreview|FullyQualifiedName~TransitionConnector|FullyQualifiedName~WorkflowTerminationPreparation" --logger "trx;LogFileName=scrum421-baseline.trx" --results-directory .tmp/scrum421-baseline
```

Resultado: exit 1 durante compilación del proyecto de tests. Ninguna prueba ejecutada; no hay resultado TRX válido de la línea base. Los proyectos de producto referenciados compilaron, pero eso no acredita las pruebas.

Bloqueos preexistentes:

- ExpedienteCreateModelTests.cs:6 y Scrum400DocumentationContractTests.cs:7: CS0234, no existe DocuArchi.Api.Controllers.Usuarios.
- ExpedienteCreateModelTests.cs:268: CS0246, no existe IResponsableGestionRepository.
- La búsqueda en los checkouts actuales no encontró la clase ResponsablesGestionController ni la interfaz IResponsableGestionRepository.

El filtro de dotnet test no evita compilar las otras pruebas. No se eliminaron ni deshabilitaron tests para ocultar el bloqueo. Antes de cambiar Workflow debe reconciliarse la dependencia API/Repository esperada por estas pruebas o establecerse un proyecto focal reproducible que incluya todas las pruebas de este alcance, dejando explícito que la suite general sigue bloqueada.

## E2E

```powershell
npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope SCRUM-421 --format json
```

Exit 0; modo local_read_only; findings=0; specificCoverageFound=false. No existe cobertura específica descubierta con este scope. Falta definir cobertura de paridad Ruta/Flujo. No se ejecutó E2E autenticado ni se activaron gates: AGENTS.md del directorio GestorDocumental exige autorización explícita del ambiente y cuentas para esas operaciones.

## Siguiente paso

Resolver la compilación de línea base sin modificar las expectativas de pruebas; completar decisiones de diseño y especificaciones; descomponer tasks.md en tareas atómicas; después implementar la resolución común. No publicar ni declarar terminado SCRUM-421 con la línea base pendiente.
