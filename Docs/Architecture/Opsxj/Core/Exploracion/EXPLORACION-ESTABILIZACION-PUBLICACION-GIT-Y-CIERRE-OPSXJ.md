# Exploración: estabilización de publicación Git y cierre OPSXJ

Fecha: 2026-10-24. Estado: exploración registrada; cambio no implementado ni aprobado como diseño definitivo. No tiene un nuevo SCRUM asignado.

## Objetivo

Reducir las repeticiones de publicación, validación y cierre observadas durante SCRUM-416, manteniendo la comprobación del código presentado, las dependencias y la evidencia real antes de mergear y cerrar Jira.

El alcance propuesto es el tooling de `DocuArchiCore`: OPSXJ, integración con GitHub Actions, pruebas del flujo y documentación. No incluye cambios en APIs, React, DTOs, reglas de negocio, SQL ni despliegue IIS. Tampoco requiere la migración a monorepo descrita en otros documentos de esta carpeta.

## Evidencia y baseline

Exploración contrastada con el código local en `main`, commit `e5886d5be057fda135fd82e9cc896d539963689f`. Las líneas son orientativas; verificar las funciones contra el código vigente antes de editar.

La evidencia histórica está en [closure.json de SCRUM-416](../../../../../Docs/Radicacion/Tramite/Core/SCRUM-416-tomar-pendiente-modulos-2-y-3/evidencias/closure.json). El cambio de producto quedó finalizado; se usa como caso de reproducción, no se reabre su alcance.

| Hecho registrado | Evidencia |
|---|---|
| Implementación del coordinador mergeada | [PR #732](https://github.com/miguelurueta/DocuArchiCore/pull/732), merge `5b58864256247372d64c66a6a436437fba1ca50b`. |
| Reconstrucción completa remota aprobada | [Run 40045927894](https://github.com/miguelurueta/DocuArchiCore/actions/runs/40045927894). |
| Gate del SHA final de implementación aprobado | [Run 40088406986](https://github.com/miguelurueta/DocuArchiCore/actions/runs/40088406986). |
| Archivo verificado en main | [PR #733](https://github.com/miguelurueta/DocuArchiCore/pull/733), merge `2ba1c7d130f8795f10c3aaa6acd2b7a5678409d3`; [run 40091340662](https://github.com/miguelurueta/DocuArchiCore/actions/runs/40091340662). |
| Cierre documental posterior | [PR #734](https://github.com/miguelurueta/DocuArchiCore/pull/734), merge `e5886d5be057fda135fd82e9cc896d539963689f`. |
| El auto-merge rechazó jobs opcionales omitidos | Registrado en `closure.json`; se completaron merges normales de GitHub verificando el SHA y los gates reales, sin bypass de administrador. |
| GitHub no inició algunos jobs por cuota/facturación | Anotaciones observadas durante la operación; se reintentó mediante ventanas públicas temporales autorizadas y se restauró PRIVATE. La evidencia de cierre no constituye una exportación completa de esas anotaciones. |

No se ha calculado una medición exhaustiva del tiempo activo, las esperas de aprobación y las colas de esa sesión. Las estimaciones de ahorro de este documento no son resultados medidos.

## Diagnóstico del código actual

| ID | Hallazgo confirmado | Ubicación e implicación |
|---|---|---|
| H-01 | La evaluación admite una excepción limitada para jobs omitidos, pero no cubre todas las ramas válidas del workflow. | `Get-OrchestrationCheckSummary`, `opsxj.ps1`, aproximadamente línea 7097: exige `success` para los checks recibidos salvo ciertos nombres omitidos en modo `docs_only`. Puede rechazar un job de documentación no aplicable, incluso con el gate aprobado. |
| H-02 | La consulta `-Resume` ya es de solo lectura. El auto-merge sigue otro recorrido. | `Invoke-OrchestratePublishResume`, aproximadamente línea 7550, consulta GitHub y rechaza `-Resume -AutoMerge`. `Invoke-OrchestratePublish` envía `-AutoMerge` a `Invoke-OrchestratePublishResumeLegacyMutable`, aproximadamente línea 7285. No hay que construir de nuevo el modo de consulta existente. |
| H-03 | El recorrido mutable registra observaciones como commits de la rama. | `Save-OrchestrationResumeProjection` y el bloque `reconcile resumable publish state`: actualizan estado/fechas y realizan commit/push. El SHA cambia y se vuelve a evaluar CI. No implica que cada nuevo commit deba reconstruir todo, pues ya existe reutilización. |
| H-04 | Ya existe una unidad de validación y reutilización de evidencia compatible. | `ci-validation-plan.ps1` compara identidad, perfiles y manifest; el workflow localiza una attestation compatible. Se debe ampliar/corregir la integración actual, no crear un segundo mecanismo. |
| H-05 | La ventana pública está ligada a la duración del comando, no necesariamente a todos los jobs remotos. | En `Invoke-OrchestratePublish`, `-TemporaryPublicRepos` abre la ventana y restaura PRIVATE en `finally`. Un workflow asíncrono puede seguir pendiente cuando el comando termina. |
| H-06 | El archivo parte de `origin/main`, que puede contener una captura operativa anterior al merge final. | `New-OrchestratedArchiveWorktree` toma el SHA de la base remota. La preparación debe reconciliar los hechos remotos y transportar el run de validación correcto antes de capturar el archivo. En SCRUM-416 se corrigió esa captura en el PR de archivo. |
| H-07 | Los avisos documentales de estado se actualizaron en varias tandas. | Fue una ineficiencia de ejecución de la sesión, además de los defectos del tooling. Consolidar documentos y evidencia reduce PRs posteriores; el cierre real solo puede afirmarse después de verificarse. |

Referencias: [opsxj.ps1](../../../../../Tools/jira-open/opsxj.ps1), [ci-validation-plan.ps1](../../../../../Tools/jira-open/ci-validation-plan.ps1), [validation-gate.ps1](../../../../../Tools/jira-open/validation-gate.ps1), [workflow](../../../../../.github/workflows/multirepo-backend-build.yml).

## Propuesta de corrección por etapas

| Etapa | Cambio propuesto | Condición de aceptación |
|---|---|---|
| E-01. Evaluación de checks | Compartir una evaluación basada en el plan y los checks obligatorios entre consulta, publicación y archivo. Reconocer las omisiones esperadas de las ramas del workflow. | Un job obligatorio omitido, ausente o fallido bloquea. Una omisión no aplicable solo se acepta con justificación verificable del plan y el gate correspondiente aprobado. No usar una excepción general para todos los `skipped`. |
| E-02. Separación del estado | Reutilizar la consulta remota existente y desacoplar las observaciones temporales de los archivos versionados. Capturar hechos consolidados al preparar el archivo. | Consultar/reintentar sin transición efectiva no cambia HEAD ni crea commits. Las acciones de merge/publicación siguen siendo explícitas, auditables y recuperables. |
| E-03. Reutilización de validación | Conservar la identidad y los contratos existentes. Evitar reconstrucción pesada cuando la evidencia compatible cubra la misma unidad; ejecutar las verificaciones documentales que correspondan. | Cambiar código, dependencias, manifest o configuración relevante invalida la evidencia conforme al plan. La ausencia o incompatibilidad de evidencia bloquea o exige nueva ejecución. |
| E-04. Gestión de capacidad | Si se conserva la opción temporal, coordinar apertura, ejecución seleccionada, espera acotada y restauración verificada. Mantener registro recuperable ante interrupciones. | Opción explícita; conservar la visibilidad previa. Fallos, cancelaciones y timeouts no dejan la restauración sin diagnóstico ni recuperación. `finally` por sí solo no cubre una terminación abrupta del proceso. |
| E-05. Archivo y cierre | Obtener merges, SHAs y runs reales antes de preparar la captura de archivo. Verificar el archivo en main antes de cerrar Jira. Consolidar la documentación de estado. | No se cierra Jira si falla el merge, la identidad de evidencia o la verificación remota. Reintentar no duplica PRs ni cambia hechos terminales. |

La identidad exacta de los checks obligatorios debe resolverse con el plan, el workflow vigente y las protecciones remotas aplicables. No basta una lista de nombres ni que el workflow global figure en verde. El merge debe verificar también que el head del PR sigue siendo el validado, para detectar cambios concurrentes.

El almacenamiento y esquema de observaciones fuera de Git quedan pendientes de diseño. Debe reutilizarse infraestructura operativa existente cuando sea compatible, conservar la lectura del estado previo y definir cómo reconstruir el avance desde GitHub si falta la caché local.

## Decisión pendiente: propuesta previa y capacidad de CI

Existe el cambio activo [opsxj-validation-unit-hardening](../../../../../openspec/changes/opsxj-validation-unit-hardening/proposal.md), con 27 tareas sin marcar en su [tasks.md](../../../../../openspec/changes/opsxj-validation-unit-hardening/tasks.md) al revisar esta exploración. Esto no prueba que todos sus mecanismos estén ausentes: el código actual ya contiene parte de ellos.

Se solapa en unidad inmutable, reconciliación, archive y capacidad de CI. Además propone retirar de forma incompatible `-TemporaryPublicRepos`, usar capacidad privada y añadir un waiver. La conversación actual propone conservar y mejorar la opción temporal utilizada con autorización. Son alternativas que deben conciliarse antes de implementar.

No se decide aquí retirar la opción, introducir un waiver, cambiar branch protection, contratar runners ni ampliar al hardening completo. Antes de crear un SCRUM nuevo o ampliar el existente, contrastar artefactos con código y decidir dónde incorporar este alcance sin duplicar iniciativas. Una autorización operativa pasada no activa automáticamente ventanas públicas futuras.

## Reglas de decisión para CI

| Caso | Comportamiento esperado |
|---|---|
| Check obligatorio aprobado y ligado a la identidad esperada | Puede avanzar si los demás gates también cumplen. |
| Obligatorio pendiente o ausente | Esperar; si vence el plazo, informar el bloqueo y la siguiente acción. |
| Obligatorio fallido o cancelado | Bloquear y preservar la causa. |
| Job omitido y plan demuestra que no aplica | No bloquear por esa omisión; comprobar la evidencia/gate que cubre la rama ejecutada. |
| Job omitido sin explicación verificable | Bloquear. |
| Evidencia válida para la misma unidad y perfiles | Reutilizarla y verificar el head presentado mediante el gate. |
| Evidencia ajena, incompatible, incompleta o no disponible | No aceptarla como PASS; exigir la ruta de validación correspondiente. |
| Fallo de cuota/facturación antes de iniciar el job | Distinguir falta de capacidad de un fallo de código. No informar que la compilación falló si no se ejecutó. |

## Archivos candidatos y reutilización de pruebas

| Área | Archivos existentes a revisar/adaptar |
|---|---|
| Publicación, consulta, evaluación y archivo | `Tools/jira-open/opsxj.ps1` |
| Identidad y evidencia compatible | `Tools/jira-open/ci-validation-plan.ps1`, `validation-gate.ps1`, `multirepo-contracts.ps1` y fixtures existentes |
| Jobs condicionales y gate | `.github/workflows/multirepo-backend-build.yml`, `.github/workflows/reusable-multirepo-backend-build.yml` |
| Ventana temporal | `Tools/jira-open/repo-visibility.ps1` e integración con publicación/archivo |
| Regresión de publicación/estado | `test-opsxj-orchestrate-publish-flow.ps1`, `test-opsxj-orchestrate-status.ps1`, `test-opsxj-orchestration-state.ps1` |
| Regresión de archivo y dependencias | `test-opsxj-orchestrate-archive-flow.ps1`, `test-opsxj-orchestrate-worktree-flow.ps1`, `test-opsxj-multirepo-dependency-flow.ps1` |
| Regresión de validación/capacidad | `test-validation-gate.ps1`, `test-ci-pr-validation.ps1`, `test-repo-visibility.ps1` y fixtures de contratos multi-repo |

Los fixtures de publicación ya comprueban que `-Resume` no cambia HEAD, archivos de estado ni dispara CI. Extenderlos para el problema observado y mantener esas garantías. Los cambios de esquema, si fueran necesarios, requieren compatibilidad de lectura y pruebas de migración.

## Matriz mínima de aceptación y regresión

| ID | Escenario | Comprobación |
|---|---|---|
| QA-01 | Implementación completa aprobada; documentación no aplicable omitida | Merge automático permitido solo con plan/gates y head correctos. |
| QA-02 | Rama documental o reutilización compatible; build pesado omitido | No exigir un build redundante; sí la evidencia y las comprobaciones documentales aplicables. |
| QA-03 | Job obligatorio omitido, ausente, fallido o cancelado | Bloqueo en todos los caminos de publicación y archivo. |
| QA-04 | Consultar o repetir sin cambios remotos | HEAD, estado versionado y número de commits sin cambios; no reejecución de CI. |
| QA-05 | Misma unidad frente a cambio de código/dependencia/perfil | Reutilización válida en el primer caso; invalidación verificable en el segundo. |
| QA-06 | Interrupción y reanudación | Recupera el avance sin duplicar PRs, merges ni ejecuciones por observaciones repetidas. |
| QA-07 | Ventana temporal, si se conserva | Restauración de visibilidad previa comprobada en éxito, fallo y timeout; recuperación documentada ante terminación abrupta. |
| QA-08 | Merge remoto manual o captura local desactualizada | Archivo incorpora los hechos y runIds reales, no la captura anterior. |
| QA-09 | Falla el archivo o no aparece en main | Jira permanece abierto; reintento posterior idempotente. |
| QA-10 | Cambia el head entre comprobación y merge | Operación rechazada; no mergear código sin validar. |
| QA-11 | Estado de un cambio anterior | Lectura compatible; no alterar SCRUMs ajenos ni cambios locales del usuario. |

Validación propuesta: suites focales existentes con fixtures y fallos inducidos; después un ensayo integrado con repositorios de prueba autorizados, eventos/workflows reales y registro de SHAs, runIds, decisiones y limpieza. Las pruebas con mocks no sustituyen ese ensayo. En esta exploración no se ejecutaron estas pruebas ni se declaró la corrección aprobada.

## Estimación de implementación

| Actividad | Esfuerzo orientativo |
|---|---|
| Corrección de checks omitidos y pruebas focales | 3–5 horas |
| Separación de observaciones y commits repetidos | 4–8 horas |
| Capacidad temporal, recuperación y cierre | 3–5 horas |
| Validación integrada y documentación | 4–6 horas |
| Total del alcance acotado | 14–24 horas; aproximadamente 2–3 jornadas de 8 horas |

El arreglo focal de checks se estimó en medio día, sujeto a la revisión de protecciones y plan. La estimación completa no incluye la migración a monorepo, todo `opsxj-validation-unit-hardening`, contratación/configuración de nueva capacidad, esperas de aprobación ni colas externas. Debe ajustarse al decidir E-04 y el almacenamiento del estado.

## Ahorro esperado y cómo medirlo

Hipótesis comunicada: reducir aproximadamente 40–60 % del tiempo de publicación/cierre en casos similares con reintentos. Un flujo hipotético de 60 minutos podría quedar en 25–35 minutos. No es un SLA ni una medición de SCRUM-416; depende de cuánto tiempo se deba a repeticiones evitables.

| Repetición evitable | Ahorro orientativo por caso |
|---|---|
| Bloqueo por jobs opcionales omitidos | 5–15 minutos |
| Validaciones repetidas por commits operativos | 10–25 minutos |
| Reapertura de ventanas y reintentos por cuota | 5–15 minutos |
| Correcciones documentales de cierre en tandas | 5–10 minutos |

Estos rangos se superponen y no se suman. Registrar antes/después: inicio de publicación, fin de validación, merge de cada dependencia/coordinador, archivo verificado y cierre Jira; commits operativos, ejecuciones pesadas, reutilizaciones, reintentos y ventanas temporales. Separar tiempo de cómputo, colas y esperas humanas. Comparar varias publicaciones equivalentes, no un único caso.

## Riesgos y límites

- Aceptar omisiones sin plan puede permitir merges sin pruebas necesarias.
- Reutilizar evidencia con identidad incorrecta puede validar otro código o dependencias.
- Separar el estado sin recuperación compatible puede perder avance al interrumpir el proceso.
- Una ventana temporal mal coordinada puede dejar visibilidad incorrecta o fallar antes de completar los jobs.
- Consolidar cierre antes de verificarlo puede introducir documentación falsa o cerrar Jira anticipadamente.
- El límite de facturación no desaparece con este cambio; requiere una política de capacidad explícita.
- Las estimaciones no garantizan ausencia de regresiones. La aceptación depende de las pruebas y el ensayo integrado.

## Próximo paso propuesto

Conciliar esta exploración con `opsxj-validation-unit-hardening`, resolver la estrategia de capacidad y refinar tareas atómicas con trazabilidad H/E/QA. Priorizar E-01 como corrección focal, sin introducir en esa primera etapa la migración de estado ni cambios de visibilidad. Registrar el alcance aprobado en el SCRUM que se determine antes de implementar.

Este registro documental no crea un ticket, no modifica el flujo ejecutable y no autoriza publicación Git, cambios de visibilidad ni ejecución de workflows.
