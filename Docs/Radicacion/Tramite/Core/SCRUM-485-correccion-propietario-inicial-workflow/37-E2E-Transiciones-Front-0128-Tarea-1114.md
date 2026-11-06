# SCRUM-485 — E2E de transiciones de la tarea1114 / radicado0128

Fecha: 2026-11-05. Alcance autorizado: probar la siguiente API indicada por la política del radicado2600496700128 y revisar sus resultados. Solo autenticación y GET; no ejecutar transición ni crear otro radicado. Continúa [la consulta de política del estado300](36-E2E-Politica-Terminacion-Front-0128.md).

## Resultado real

`GET /api/workflow/tareas/1114/transiciones` respondió HTTP200, success=true, errors vacío. Las16comprobaciones ejecutadas pasaron. El parser actual de React aceptó el mismo objeto de respuesta, sin modificar sus fuentes. No se ejecutó navegador.

| Campo | Resultado observado |
|---|---|
| Radicado / estado Radicación | 2600496700128 /300, asignado0 |
| Tarea / versión del estado | 1114 /2796 |
| Estado de tarea informado | Activa |
| Actor Gestión / propietario Workflow | 141 /137 |
| Ruta efectiva | 9 — CONTABILIDADCCV |
| Actividad actual | 91 — ESCANERVILLAVO |
| Flujo / nodo actual | 22 /170 |
| Conectores disponibles | 1 |
| Conector / origen | 258 /Flujo |
| Nombre público | Enviar a SUPERVISOR |
| Destino potencial | Actividad130 — SUPERVISOR, nodo179 según configuración consultada |
| Permitida | true |
| Configuración informada en Requisitos | EMAIL_NOTIFICATION_CONFIGURED — Notificacion por correo configurada |
| HTTP sin token / autenticado | 401 /200 |
| Duración autenticada | 116ms en esta ejecución |
| Parser React | accepted, tarea1114 y tokenVersion2796 |

SUPERVISOR es la actividad de destino del conector, no una persona receptora confirmada. La tarea permaneció en la actividad91; no se envió ni se asignó a otro usuario. La notificación es configuración informativa devuelta por el preview, no un correo emitido por esta prueba.

## Contrato y reglas contrastadas

Desde el coordinador:

- `../DocuArchi.Api/Controllers/Workflow/Terminar/WorkflowTransitionPreviewController.cs`, `GetAsync`: ruta autenticada por ID de tarea y cancelación. No requiere body ni query tokenVersion. Devuelve AppResponses con DTO interno PascalCase.
- `../MiApp.Services/Service/Workflow/Terminar/ConsultarTransicionesDisponiblesService.cs`, `ConsultarAsync`: valida autorización, tarea seleccionada/activa, propietario y contexto; proyecta `TokenVersion` con el ID del estado vigente.
- `../MiApp.Services/Service/Workflow/Terminar/TransitionConnectorResolver.cs`, `ResolveSelectionAsync`: vuelve a validar la tarea, origen dinámico y nodo; flujo positivo selecciona conectores de Flujo. No se cambió esa precondición durante la prueba.
- `../MiApp.Repository/Repositorio/Workflow/Terminar/TransitionConnectorRepository.cs`, `GetFlowConnectorsAsync`: filtra flujo22, nodo fuente170 y usuario fuente compatible con137; valida el vínculo del nodo destino con el flujo/actividad.
- `../MiApp.Services/Service/Mapping/Workflow/Terminar/WorkflowTransitionPreviewMapping.cs`: publica nombre «Enviar a …», destino, requisitos configurados y Permitida=true; no realiza todas las validaciones finales del comando.

Se contrastó la lista pública con una lectura SQL de solo consulta que reproduce el filtro/join de elegibilidad del repositorio sobre la configuración actual. Conector258: actividad fuente91/nodo170 y actividad destino130/nodo179. La prueba confirma concordancia entre configuración consultada y respuesta; no es una especificación independiente de todas las reglas de negocio ni prueba de ejecución final.

`Permitida=true` indica que el conector fue incluido por el resolvedor canónico. No certifica que todos los requisitos de terminación, documentales u otras condiciones del POST estén satisfechos. No se invocó el POST de terminaciones ni se emitió una clave de idempotencia.

## Compatibilidad React observada

Ruta relativa a `D:/imagenesda/React/DocuArchiCore.react`: `src/modules/Workflow/Terminar/types/workflowTransitionPreview.parser.ts`, `parseWorkflowPreview`.

Ese parser consume `IdTarea`, `TokenVersion`, `RutaEfectiva`, `Transiciones`, `ConnectorSource`, `Destino` y `Requisitos` con el casing real del backend. Se compiló en memoria con esbuild y aceptó el objeto HTTP real para tarea esperada1114; conservó versión2796 y conector258 de origenFlujo permitido.

La compatibilidad es distinta de la primera API: el parser de política de Radicación rechaza PascalCase y sigue bloqueando su propio recorrido. El resultado positivo de este preview no lo corrige ni demuestra que el usuario pueda llegar a esta pantalla. Cualquier normalización de la primera API debe respetar esta frontera; convertir globalmente las respuestas a camelCase afectaría al parser de transiciones que exige PascalCase.

## Ejecución reproducible

Se inspeccionó `Tools/e2e-agent/test/scrum390WorkflowPreview.live.e2e.test.js` y se reutilizaron sus comprobaciones de autenticación, tokenVersion igual al estado, origen, campos públicos y snapshots. No se ejecutaron sus ciclos de fixtures, limpieza, carga ni concurrencia sobre el registro del usuario.

Arnés específico: `Tools/e2e-agent/run-workflow-preview-existing.cjs`. Reutiliza login, cliente HTTP, lanzador y lectura protegida SQL ya existentes. Exige radicado/tarea explícitos y confirma que ambos estén vinculados en un estado asignado antes de consultar.

```text
node --check Tools/e2e-agent/run-workflow-preview-existing.cjs
node Tools/e2e-agent/run-workflow-preview-existing.cjs --live --current-test-db --radicado 2600496700128 --task 1114
```

Ejecutado con Kestrel completo en Production y las bases actuales DA/WF de prueba, login real Gestión141 y aliases autenticados contrastados. El proceso efímero deshabilitó EventLog de Windows y conservó Console; no modificó archivos de configuración ni necesitó habilitar la bandera de política de Radicación para esta API. Secretos DA/WF/JWT permanecieron en memoria. El lanzador existente deshabilita trabajadores documentales de su proceso y el arnés cerró únicamente esa API propia al finalizar.

La evidencia conserva hashes de binarios y fuentes; los cuatro assemblies API/Services/Repository/Models coincidieron con las salidas de sus repositorios. Esa igualdad identifica los binarios usados, pero no prueba por sí sola correspondencia fuente/binario ni una compilación nueva. No se modificó código productivo.

## Integridad y límites

Comparación antes/después de todas las columnas de los registros objetivo: RAD_GESTION, ra_rad_estados_modulo_radicacion, ra_registro_general_radicacion, ra_respuesta_radicado, INICIO_TAREAS_WORKFLOW y ESTADOS_TAREA_WORKFLOW. Se comprobó también el conjunto filtrado de conectores y nombres de actividades destino, mediante hashes. Todos quedaron iguales. No se certifica la totalidad de tablas ni se excluye auditoría propia del login.

Las16aserciones cubren401,200,success,ID de tarea, versión, ruta/actividad, lista, RequestId, coincidencia de conectores, origen/permitida, destinos, ausencia de campos internos de ejecución, parser React y tres invariantes antes/después. No certifican el contrato completo de errores ERR-01..08, otros usuarios, ruta sin flujo, selección de conector, documentos obligatorios, POST de envío o comportamiento visual del navegador. El arnés actual exige un flujo positivo y no se presenta como cobertura universal.

Evidencia sanitizada: [transiciones0128/tarea1114](Evidencias/transiciones-2600496700128-tarea-1114-e2e-real.json). Estado: `passed_api_and_react_parser`. El usuario conserva la decisión de realizar cualquier envío posterior.
