# Consolidación de la exploración del motor de orquestación

Fecha de corte: 12 de noviembre de 2026. Estado: exploración arquitectónica previa a implementación y redacción de prompts.

La evolución de OPSXJ puede apoyarse en `DocuArchi.Orchestrator`, desarrollado en C# sobre .NET 10. El proyecto aporta CLI, adaptadores, validadores, ejecución de herramientas y observabilidad. Su incorporación requiere corregir defectos de ejecución y establecer una autoridad que el agente implementador no pueda modificar para aprobar su propio trabajo.

Esta consolidación reúne el recorrido actual, los resultados de las verificaciones y la arquitectura propuesta. Las decisiones propuestas describen trabajo futuro; no representan capacidades implementadas ni una aprobación para publicar, fusionar o desplegar.

## 1 Alcance y fuentes revisadas

| Fuente | Referencia de la exploración |
|---|---|
| DocuArchi.Orchestrator | Commit `a931de0c6b803c9159f963f9dfa39f36be11142d`. |
| DocuArchiCore al revisar OPSXJ | Commit `3be6c1b6bf38f73de5b3bf092dc8a9f91b283182`. |
| DocuArchiCore al consolidar | Commit `f78baae01747e29d3873bcdad70fa5cb5c3744aa`. Se contrastaron ambos commits y no presentaron diferencias en `Tools/jira-open`, `.github/workflows` ni `openspec/context`. |
| Verificación del proyecto C# | Copia aislada de archivos versionados; 158 archivos originales contrastados sin diferencias. |
| Efectos de las comprobaciones | Repositorios temporales, remotos bare locales y respuestas HTTP simuladas. Las verificaciones no publicaron cambios reales en Jira ni GitHub. |

La inspección incluyó comandos, pipeline, manifiestos, políticas, marcadores, procesos, publicación, almacenamiento, API operacional, dashboard y CI. Las protecciones remotas de ramas, SQL Server e IIS quedaron fuera de la verificación ejecutada.

Los documentos anteriores de orquestación son antecedentes históricos. Sus propuestas y diagnósticos deben leerse en su contexto y contrastarse con el código del commit que se modifique; esta exploración no los reemplaza ni altera sus evidencias.

## 2 Qué significa motor y qué hace el agente

El motor es la lógica que determina qué transición puede realizar una operación, comprueba sus requisitos, controla los efectos autorizados y conserva información para recuperarse de una interrupción.

| Participante propuesto | Responsabilidad |
|---|---|
| Agente o desarrollador | Analizar el ticket, proponer alcance y diseño, implementar, documentar, ejecutar pruebas y presentar evidencias. Solicitar operaciones al motor y corregir bloqueos. |
| Núcleo del motor | Evaluar plan, estado, políticas, candidatos y evidencias; permitir o bloquear la transición solicitada. |
| Revisor autorizado | Aprobar alcance, candidatos o excepciones concretas mediante una identidad verificable. |
| Ejecutor privilegiado | Realizar operaciones de publicación e integración con credenciales restringidas. |
| Mantenedor del motor | Cambiar y publicar las reglas y versiones del tooling mediante revisión independiente. |

Estos roles son una propuesta. El código actual no implementa esta separación completa. Un nombre escrito en un JSON o una variable local no demuestra la identidad ni la independencia de un aprobador.

## 3 Recorrido actual de OPSXJ

El comando npm invoca `Tools/jira-open/opsxj.ps1`. El modo `NonInteractive` no concede autorización ni evita efectos externos.

| Etapa | Funciones reales y comportamiento observado |
|---|---|
| Entrada | Resolución del repositorio, `Acquire-IssueLock` por ticket, `Invoke-Preflight` y despacho del comando. El preflight comprueba herramientas, configuración y limpieza según la operación. |
| Alcance | `Invoke-OrchestrateNew`, `Resolve-ImpactReposForIssue` y `Resolve-OrchestratedImpactTypes` leen Jira y clasifican repositorios. La selección y la obligación de implementar son decisiones distintas. |
| Preparación | `Invoke-New` con publicación diferida y `Write-ChangeArtifacts` crean artefactos faltantes y conservan refinamientos existentes. Se ejecuta la validación OpenSpec. |
| Dependencias y estado | `Resolve-DependencyResolution` fija SHA de dependencias; `New-OrchestrationStateFromPlan` construye el estado y `Write-OrchestrationStateAtomically` lo persiste. |
| PR inicial | `Ensure-GitHubPullRequest` prepara rama, commit, push y PR coordinador. Jira puede pasar a revisión desde esta etapa, antes de terminar la implementación. |
| Implementación | El agente refina contratos y tareas, implementa por repositorio y produce documentación y pruebas. La generación de plantillas no ejecuta ese trabajo. |
| Entrega local | `Invoke-LocalDeliveryCheckpoint` utiliza `local-delivery.cjs` para materializar fuentes en checkouts principales, preservar respaldos, comprobar referencias y ejecutar build. `api-run` verifica la entrega antes de iniciar la API administrada. |
| Publicación | `Invoke-OrchestratePublishCore` comprueba reglas, tareas, revisión, composición e impacto. Publica repositorios autorizados cuando sus dependencias permiten avanzar. Puede existir progreso parcial. |
| Consulta y merge | `Invoke-OrchestratePublishResume` consulta estado remoto. La operación `AutoMerge` utiliza una ruta mutable que puede crear PR, relanzar CI y fusionar. Resume y AutoMerge juntos se rechazan. |
| Integración | El manifiesto fija fuentes; reconstrucción y CI validan una unidad identificada por contenido y perfiles, o reutilizan una atestación compatible. |
| Archivo | `Invoke-OrchestrateArchive` prepara un worktree y un PR de archivo. `Invoke-PreparedArchiveResume` recupera el proceso y comprueba CI y estado remoto. |
| Cierre | `Complete-OrchestratedArchiveAfterRemoteVerification` realiza entrega local final y conciliación antes de terminar Jira. |

Existen controles valiosos que deben conservarse: clasificación de impacto, publicación diferida de satélites, fuentes fijadas, reconstrucción aislada, revisión arquitectónica, comprobación de archivo remoto y entrega local final.

## 4 Límites actuales de los controles OPSXJ

Los siguientes puntos proceden de la lectura del código del coordinador. Son independientes de las doce sondas ejecutadas sobre el proyecto C#.

| Control | Límite identificado |
|---|---|
| Tareas y revisión OpenSpec | `ForceIncompleteTasks` permite continuar con pendientes y omitir la confirmación de revisión. |
| Revisión arquitectónica | Admite modos `required`, `advisory` y `off`; los controles contenidos en ese gate también dependen del modo. |
| Evidencia general | La publicación la exige mediante `RequireValidationEvidence`; el registro manual de PASS no demuestra ejecución por sí mismo. |
| Estado operacional | La publicación normal actualiza URL de PR en `sync.md`; la consulta Resume utiliza las URL del JSON persistido. Puede existir desfase. |
| Checks de merge | El resumen admite checks exitosos sin exigir nombres específicos cuando el llamador no los proporciona. El archivo sí exige `Immutable validation gate`. |
| Respuesta de merge | La ruta funcional puede marcar merge después de recibir la respuesta sin comprobar explícitamente el campo `merged`. |
| Rama y publicación inicial | Una rama nueva puede partir del HEAD actual. Encontrar un PR existente puede provocar retorno antes del push de un commit local reciente. |
| Estado y grafo | La validación estructural de `phase` no establece una máquina completa de transiciones. La detección de ciclos debe preceder cualquier efecto externo. |
| Gobernanza del tooling | La evidencia editable y los marcadores textuales aportan trazabilidad, pero no una autorización independiente. |

La existencia de un control local no demuestra que GitHub impida su elusión. Esa garantía depende también de credenciales, permisos y reglas remotas que no se inspeccionaron.

## 5 Base existente en DocuArchi Orchestrator

| Componente real | Utilidad y adaptación necesaria |
|---|---|
| `Program`, `FlowCommand.ExecuteAsync`, `ValidateCommand.ExecuteAsync`, `TicketRunCommand.ExecuteAsync` | Entrada y coordinación inicial. Todas las rutas mutantes deben compartir autorización y semántica de resultados. |
| `RunOrchestrator.ExecuteAsync` | Pipeline existente. Requiere corregir orden, gates y efectos, y separar decisiones de ejecución. |
| `ManifestLoader`, validadores y `ManifestExecutionResolver.Resolve` | Base de configuración. Requiere una única resolución de rutas, grafo y alcance autorizado. |
| `SensitiveActionGovernanceService.Evaluate` | Decisiones allow, block y dry run. Requiere política protegida e identidad verificable. |
| `ValidateMarkerService.RequireRecentMarker` | Comprobación previa por vigencia y manifiesto. Requiere identidad del ticket y vínculo con contenido aprobado. |
| `GitCoordinator`, `BuildCoordinator.ExecuteAsync` | Preparación y comandos técnicos. Deben operar sobre candidatos autorizados y conservar historia. |
| `GitRemoteAdapter.PublishAsync`, `PullRequestCoordinator.ExecuteAsync` | Integración Git y PR. Requiere simulación efectiva y conciliación de resultados ambiguos. |
| `JiraAdapter.ApplyFeedbackAsync` | Comentarios y transiciones. Debe depender de la transición autorizada y de sus prerrequisitos completos. |
| `ProcessRunner.RunAsync`, `ExternalCommandExecutor.ExecuteAsync` | Ejecución de herramientas. Requiere cancelación efectiva, clasificación de fallos y aislamiento de capacidades. |
| `OperationalStoreService`, `OperationalAuditService`, reportes y dashboard | Observabilidad aprovechable. El estado autoritativo y recuperable del ticket necesita un contrato adicional. |
| API operacional y store SQL opcional | Ingestión y consulta de reportes. Su idempotencia no equivale a autorización ni a idempotencia de operaciones externas. |

El recorrido de `run` ejecuta preparación Git y build antes de la implementación asistida. Después ejecuta adaptadores, publica PR, actualiza Jira y evalúa postimplementación. Los adaptadores pueden ejecutar pruebas según su configuración, pero ese orden no garantiza una validación completa del candidato posterior a la implementación.

## 6 Hallazgos reproducidos

Las sondas adicionales expresan invariantes necesarias para el motor propuesto. Se ejecutaron en la copia aislada y sus doce aserciones fallaron al comprobar esas garantías. No son doce fallos de la suite original ni todos representan una regresión respecto del contrato histórico.

| ID | Prioridad | Resultado observado | Garantía requerida |
|---|---|---|---|
| F01 | Crítica para fiabilidad | Una implementación requerida falló; la validación postimplementación falló; se produjeron dos PR y una transición Jira simulados; el resultado global fue éxito y exit 0. | Los fallos obligatorios deben conservarse y bloquear antes de publicar o avanzar Jira. |
| F02 | Alta | Con proveedor real y `DryRun=true`, se creó un commit en un repositorio temporal. Push y PR estaban deshabilitados en esta sonda. | La simulación debe impedir efectos mutantes. |
| F03 | Alta | `update` hizo commit y push a un remoto bare local pese a políticas block de commit y push. | Todas las entradas deben aplicar la misma frontera de autorización. |
| F04 | Alta | El helper de selección de rama movió la punta de una rama existente al HEAD de otra rama. | Conservar historia y rechazar divergencias no autorizadas. |
| F05 | Media | `verify` cambió `origin`. | Distinguir consultas de reparaciones y autorizar sus efectos explícitamente. |
| F06 | Alta | Un repositorio marcado Disabled ejecutó su adaptador y escribió un archivo. | Aplicar la exclusión en todas las etapas. |
| F07 | Alta | El resolver colocó un consumidor antes de su dependencia declarada. | Validar y ordenar topológicamente el grafo. |
| F08 | Alta | La ruta aceptada por el validador difirió de la ruta calculada para ejecutar. | Resolver una sola vez las rutas canónicas del plan. |
| F09 | Alta | Copiar un marcador de SCRUM-1 a la ubicación de SCRUM-2 permitió superar el gate del segundo ticket. | Comparar identidad del marcador con la solicitud. |
| F10 | Alta | Modificar el diseño después de generar el marcador no lo invalidó. | Vincular revisión al contenido y candidatos aprobados. |
| F11 | Alta | Un proceso hijo escribió un archivo después de cancelarse su espera; el runner había devuelto exit -1. | Contener procesos activos y registrar efectos pendientes al cancelar. |
| F12 | Alta | Una respuesta HTTP perdida produjo dos POST de PR y ninguna lectura de conciliación en el doble de prueba. | Resolver resultados desconocidos antes de repetir una escritura. |

### Causa del falso éxito

`AssistedExecutionCoordinator` utiliza el primer diagnóstico no nulo. Un stderr vacío impide seleccionar el mensaje alternativo. `PostImplementationValidationService` agrega esa cadena vacía como error y devuelve fallo. `RunHealthPolicy` elimina mensajes vacíos y calcula éxito según los mensajes restantes, perdiendo el estado requerido de fallo.

La decisión debe conservar estados y resultados tipados. La ausencia de texto diagnóstico no puede convertir un fallo en éxito. Mover únicamente la evaluación al inicio de publicación tampoco corrige esta pérdida de información.

### Entradas de mantenimiento

`UpdateCommand` llama directamente a `GitMaintenanceService` para preparar rama, commit y push. Esa ruta no atraviesa la gobernanza usada por `run`. Además, `CheckoutOrCreateBranchAsync` emplea checkout con opción `-B`, que puede restablecer una rama existente.

`VerifyCommand` llama a `EnsureOriginAsync`, que puede cambiar el remoto. Su comportamiento mutante debe quedar explícito o separarse en una reparación independiente.

### Alcance y rutas

El resolver filtra repositorios Disabled, pero el bucle de adaptadores vuelve a recorrer el manifiesto completo. El orden se calcula por ExecutionOrder y nombre, sin usar DependsOn como restricción topológica. La validación de rutas usa la raíz derivada del manifiesto; la ejecución usa rootDirectory. Los manifiestos externos pueden interpretar rutas relativas con bases distintas.

### Cancelación y respuestas ambiguas

Cancelar la espera de un proceso no garantiza su terminación. Un reintento tampoco demuestra que la operación anterior no haya sucedido. F12 acredita repetición de solicitudes en un doble HTTP; no acredita creación de dos PR reales en GitHub.

## 7 Observaciones adicionales por inspección

Estas observaciones no se sometieron a pruebas de concurrencia, caída de procesos o despliegue real durante la exploración.

| Área | Observación y efecto arquitectónico |
|---|---|
| Concurrencia | El índice JSON utiliza lectura, modificación y escritura sin una actualización atómica coordinada. Hace falta definir exclusión por recursos y control de versión del estado. |
| Recuperación | Los workspaces describen corridas; falta un protocolo durable de intención, efecto, confirmación y conciliación por operación del ticket. |
| Auditoría | El reporte se persiste antes de finalizar publicación operacional y la auditoría se agrega después. Debe conservarse el resultado recuperable aun cuando falle la telemetría. |
| Credenciales | Los procesos pueden heredar el entorno. No se identificó una frontera que separe completamente las credenciales privilegiadas del agente. |
| Distribución | El wrapper ejecuta fuente mutable mediante dotnet run. El ejecutor privilegiado debe verificar una versión aprobada desde una configuración protegida. |
| Política | La configuración editable y una política ausente que toma allow no constituyen aprobación independiente. |
| Validación OpenSpec | El validador textual comprueba estructura y checkboxes; no acredita terminación de tareas ni correspondencia funcional. |
| API operacional | Almacena reportes enviados por clientes. Esos reportes no deben autorizar automáticamente transiciones protegidas. |
| CI | El workflow restaura las pruebas CLI y después intenta construir otros proyectos con no-restore. El grafo completo necesita restauración en un runner limpio. |
| Cobertura | Las pruebas existentes no acreditan todavía las propiedades negativas exigidas al motor protegido. |

## 8 Arquitectura propuesta

Se propone conservar los comandos npm de OPSXJ y evolucionar el proyecto C# mediante extracción gradual de un núcleo de decisiones. PowerShell puede mantener la entrada compatible y adaptadores necesarios durante la transición.

| Unidad propuesta | Responsabilidad |
|---|---|
| Núcleo C# | Plan canónico, estados, transiciones, reglas y decisiones sobre evidencias y candidatos. |
| Ejecutor controlado | Operaciones autorizadas, aislamiento de credenciales, confirmación de efectos y recuperación. |
| Adaptadores | Git, Jira, OpenSpec y comandos técnicos con resultados explícitos. |
| CLI y entrada OPSXJ | Solicitudes y presentación de resultados, sin autoridad para rebajar unilateralmente la política. |
| Estado protegido | Aprobaciones, versiones, intención y resultado de operaciones. |
| Proyecciones | sync.md, reportes, estado visible y dashboard. |

El flujo objetivo es: solicitud, autorización, carga del plan, comprobación de transición, verificación de candidatos y evidencias, registro de intención, ejecución, confirmación y persistencia del resultado.

Una versión fija favorece reproducibilidad. La protección exige que el agente no pueda reemplazar esa versión ni utilizar directamente las credenciales para eludirla. El ejecutor puede alojarse en infraestructura existente; el tipo de host y su identidad deben concretarse en el diseño.

### Estados y decisiones propuestos

| Estado o etapa | Condición para avanzar | Alternativa |
|---|---|---|
| Plan en preparación | Alcance, rutas, contratos y grafo completos. | Refinar el plan. |
| Plan aprobado | Aprobación ligada al contenido y versión del plan. | Solicitar revisión ante ampliación de alcance. |
| Implementación | Producir candidatos y documentación por repositorio. | Corregir y conservar trabajo local. |
| Validación | Ejecutar pruebas aplicables sobre los candidatos posteriores a implementar. | Registrar fallo requerido y bloquear publicación. |
| Revisión | Evidencias vigentes y aprobación para esos candidatos. | Invalidar aprobaciones afectadas por cambios. |
| Publicación | Impacto autorizado, dependencias y SHA coincidentes. | Publicación parcial explícita o bloqueo. |
| Integración | Checks requeridos, atestación compatible y autorización vigente. | Esperar CI o conciliar resultado desconocido. |
| Archivo | PR funcionales integrados y preparación de archivo verificable. | Recuperar PR de archivo existente. |
| Cierre | Archivo confirmado en remoto, entrega local final y conciliación completas. | Mantener Jira abierto e informar pendientes. |

Los nombres de estados y unidades de esta sección son propuestas. Deben transformarse en contratos versionados antes de implementar su integración.

## 9 Contratos que necesita el motor

| Contrato | Información mínima y regla |
|---|---|
| Plan autorizado | Ticket, versión, repositorios, impacto, rutas canónicas, remotos, ramas, dependencias, operaciones y validaciones requeridas. |
| Candidato | SHA o identidad de fuentes por repositorio; cualquier cambio relevante invalida la evidencia afectada. |
| Evidencia | Comando realmente ejecutado, alcance, resultado e identidad de las fuentes verificadas. El hash acredita integridad, no ejecución independiente. |
| Aprobación | Identidad verificable, rol, operación, plan y candidatos aprobados, vigencia y alcance de la excepción cuando exista. |
| Transición | Estado previo, versión esperada, prerrequisitos y resultado permitido. |
| Operación externa | Identificador estable, intención, estado conocido o desconocido, resultado confirmado y procedimiento de conciliación. |
| Resultado | Éxito, fallo obligatorio, cancelación, pendiente o resultado desconocido; el diagnóstico textual no sustituye el estado. |
| Auditoría | Actor, versión del motor, operación, transición, fuentes y evidencias, con protección de secretos. |

El motor debe distinguir un fallo previo al efecto, un efecto confirmado y un resultado remoto desconocido. Las escrituras con resultado desconocido requieren conciliación antes de repetirse. Los bloqueos deben cubrir también recursos compartidos entre tickets y la persistencia debe impedir que una versión antigua sobrescriba otra más reciente.

## 10 Integración y responsabilidades por repositorio

| Repositorio | Trabajo propuesto |
|---|---|
| DocuArchi.Orchestrator | Corregir los hallazgos, extraer decisiones, incorporar estado recuperable, evidencias y autorizaciones, reforzar ejecutores y publicar versiones verificables. |
| DocuArchiCore | Adaptar Tools/jira-open para consumir el motor, preservar los comandos y transportar los contratos de impacto, revisión, CI, archivo y entrega local. |
| Repositorios satélite | Incorporar controles específicos de publicación e integración cuando su adopción lo requiera; no asumir que las reglas del coordinador se heredan. |

Los comandos existentes seguirían siendo la entrada del usuario y del agente. El plan persistido gobernaría las decisiones y sync.md sería una proyección coherente. La migración debe conservar lectura e historia de estados existentes, identificar ambigüedades y bloquear antes de mutar cuando falte información.

La evidencia general, la clasificación de impacto, la composición de PR, los manifiestos, las atestaciones de CI y la entrega local final requieren mapeo explícito. Cambiar el ejecutable invocado no transporta esos contratos automáticamente.

## 11 Secuencia recomendada de evolución

| Orden | Entrega | Criterio de salida |
|---|---|---|
| 1 | Corrección de simulación, falso éxito y gates previos a efectos. | Fallos obligatorios bloquean; dry run no modifica repositorios ni servicios. |
| 2 | Cobertura de todas las entradas y conservación de historia. | Update, verify y selección de rama respetan autorización y sus efectos declarados. |
| 3 | Plan canónico y grafo. | Rutas, exclusiones, dependencias y remotos tienen una interpretación única. |
| 4 | Ejecución y recuperación. | Cancelación efectiva, persistencia por operación y conciliación ante respuestas ambiguas. |
| 5 | Evidencias y aprobación. | Marcadores y aprobaciones identifican ticket, plan y candidatos; los cambios invalidan lo afectado. |
| 6 | Autoridad y distribución protegidas. | El agente no puede autorizarse una excepción ni eludir el ejecutor con sus credenciales. |
| 7 | Integración gradual en DocuArchiCore. | Se comparan decisiones y se transfieren operaciones conservando los contratos de OPSXJ. |
| 8 | Adopción operativa. | Escenarios de éxito, rechazo, interrupción y recuperación demostrados antes de sustituir el flujo previo. |

La corrección de pruebas y CI debe acompañar las entregas afectadas. La validación documental DOC conserva su ejecución local; esta propuesta no añade su ejecución a CI.

## 12 Verificación y límites

| Verificación | Resultado |
|---|---|
| Build de CLI, dashboard y API con configuración predeterminada | Correcto en la copia aislada. |
| Suite original CLI | 71 pruebas correctas. |
| Suite original dashboard | 12 pruebas correctas. |
| Suite Operational API | No compila: falta referencia a Microsoft.AspNetCore.Mvc.Testing e importación de Xunit; errores CS0234 y CS0246. |
| Sondas adicionales consolidadas | Doce aserciones fallidas que reproducen las garantías incumplidas F01 a F12. |
| Comparación de fuentes | 158 archivos originales iguales a los utilizados en la copia. |

Los 83 resultados correctos de las suites originales corresponden a la revisión previa sobre el mismo snapshot. Las doce sondas son verificaciones adicionales; no se interpretan como una caída de esas regresiones originales.

Los resultados locales previos permanecen en [el diagnóstico estructurado](../../../../.tmp/orchestrator-review-20261112/deep-review-summary.json) y [el resultado consolidado](../../../../.tmp/orchestrator-review-20261112/TestResults/final-motor-review-probes.trx). Son referencias a archivos temporales existentes, sujetos a limpieza; los hallazgos y resultados principales quedan conservados en esta consolidación.

La revisión no acredita comportamiento contra Jira o GitHub reales, despliegue de SQL Server o IIS, configuración de protecciones remotas, aprobación independiente ni cumplimiento completo DOC, LEG o ERR. La API SQL opcional no forma parte del build predeterminado comprobado.

## 13 Decisiones pendientes para el diseño

Antes de redactar los prompts de implementación deben concretarse el host e identidad del ejecutor privilegiado, el mecanismo de autenticación y aprobación, la persistencia y concurrencia del proceso, la distribución verificable del motor y el contrato de migración de OPSXJ.

Cada entrega posterior deberá identificar su ticket real, alcance, dependencias, código afectado, pruebas negativas y positivas y documentación propia. Las implementaciones tendrán carpeta técnica independiente por SCRUM y enlazarán sus antecedentes. Esta exploración no asigna tickets ni constituye implementación.

Los traspasos deberán incluir explícitamente las normas locales aplicables y los commits revisados. Los cambios C# nuevos o modificados deberán aplicar LEG-01 a LEG-08, con revisión semántica y compatibilidad. Los cambios de API o manejo de errores deberán identificar contrato y consumidores y aplicar ERR-01 a ERR-08 con pruebas observables; un PASS textual no certifica ejecución.

## 14 Referencias

- [Auditoría previa del comando OPSXJ](../01-Auditoria-arquitectonica-opsxj-orchestrate-new.md).
- [Evaluación y extracción del orquestador](../03-Ticket-tecnico-opsxj-orchestrate-new.md).
- [Exploración histórica de orquestación idempotente](../04-Exploracion-OPSXJ-Orquestacion-Idempotente-SCRUM-368.md).
- [Modelo de integración multirrepositorio](../07-Modelo-Requerimientos-Decision-Arquitectonica-Integracion-Multirepo.md).
- [Implementación OPSXJ](../../../../Tools/jira-open/opsxj.ps1).
- [Pipeline C# actual](../../../../../../DocuArchi.Orchestrator/src/DocuArchi.Orchestrator.Cli/Services/RunOrchestrator.cs).
- [Publicación Git y PR](../../../../../../DocuArchi.Orchestrator/src/DocuArchi.Orchestrator.Cli/Services/GitRemoteAdapter.cs).
- [Marcador de validación](../../../../../../DocuArchi.Orchestrator/src/DocuArchi.Orchestrator.Cli/Services/ValidateMarkerService.cs).
- [Política de resultado final](../../../../../../DocuArchi.Orchestrator/src/DocuArchi.Orchestrator.Cli/Services/RunHealthPolicy.cs).
- [Actualización de repositorios](../../../../../../DocuArchi.Orchestrator/src/DocuArchi.Orchestrator.Cli/Commands/UpdateCommand.cs).
- [Verificación de repositorios](../../../../../../DocuArchi.Orchestrator/src/DocuArchi.Orchestrator.Cli/Commands/VerifyCommand.cs).
- [Resolución del plan](../../../../../../DocuArchi.Orchestrator/src/DocuArchi.Orchestrator.Cli/Services/ManifestExecutionResolver.cs).
- [Ejecución de procesos](../../../../../../DocuArchi.Orchestrator/src/DocuArchi.Orchestrator.Cli/Services/ProcessRunner.cs).
- [Validación documental local DOC](../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md).
- [Legibilidad de métodos LEG](../../Core/REGLA-LEGIBILIDAD-METODOS.md).
- [Diagnóstico de errores API ERR](../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md).
