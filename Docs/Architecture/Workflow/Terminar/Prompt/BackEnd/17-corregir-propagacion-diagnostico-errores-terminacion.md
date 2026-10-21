# Prompt 17 — Corregir propagación y diagnóstico de errores de terminación

## Rol

Actúa como arquitecto y desarrollador backend senior ASP.NET Core del ecosistema DocuArchiCore. Corrige el manejo de errores del comando existente de terminación Workflow, reutilizando sus resultados tipados, catálogos, repositorios y pruebas. Inspecciona las instrucciones AGENTS.md de cada repositorio antes de modificarlo y conserva cambios de otros agentes.

## Objetivo

Evitar que un requisito documental incumplido se pierda durante la preparación y termine presentado como indisponibilidad técnica genérica. Conservar la causa desde su origen hasta la respuesta HTTP y los logs, con diagnóstico seguro y correlación consistente.

Operación afectada: `POST /api/workflow/tareas/{idTarea}/terminaciones`.
No crear otra ruta ni trasladar validaciones al frontend. La clasificación Normal/Final sigue resuelta por backend; el preview continúa informativo y desacoplado.

## Evidencia inicial que debe revalidarse

Los siguientes hallazgos proceden de la inspección local; registrar los commits y el estado actual antes de implementar, pues pueden cambiar por trabajo concurrente:

- `WorkflowDocumentRequirementEvaluator` distingue requisitos satisfechos, incumplidos y configuración incompleta, y produce `Violations`.
- `WorkflowTerminationPreparationResolver` convierte `!finalRequirementResult.Allowed` y `!requirementResult.Allowed` en `Unavailable()`. Esa conversión pierde la causa y produce `PreparationUnavailable`.
- El catálogo asigna `WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE` a HTTP 503.
- `CompleteWorkflowTaskServiceResult` dispone de `RuleViolations`, pero `WorkflowTerminationErrorResponseFactory` construye una respuesta genérica desde el estado y no conserva ese detalle.
- `WorkflowTaskTerminationsController` genera un identificador de request, mientras varios logs del servicio usan `IdempotencyKey.ClientRequestId`. No asumir equivalencia entre correlación HTTP e identidad del comando.

No deducir del hallazgo que todas las validaciones están implementadas: faltan lectores documentales concretos en el código revisado. Este corte debe representar esa ausencia correctamente, sin simular evidencia satisfecha.

## Inspección y rutas canónicas

Desde el repositorio coordinador, revisar como mínimo:

```text
../MiApp.Services/Service/Workflow/Terminar/WorkflowDocumentRequirementEvaluator.cs
../MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs
../MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs
../MiApp.Services/Service/Workflow/Terminar/Errors/WorkflowTerminationErrors.cs
../MiApp.Services/Service/Mapping/Workflow/Terminar/CompleteWorkflowTaskMapping.cs
../MiApp.Models/Models/Workflow/Terminar/
../MiApp.DTOs/DTOs/Workflow/Terminar/CompleteWorkflowTaskDtos.cs
../MiApp.DTOs/DTOs/Errors/
../MiApp.DTOs/DTOs/Utilidades/
../MiApp.Repository/Repositorio/Workflow/Terminar/
../DocuArchi.Api/Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs
../DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs
../DocuArchi.Api/Program.cs
tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/
```

Ubicar las suites reales antes de añadir pruebas. Revisar el consumidor React en `D:/imagenesda/React/DocuArchiCore.react`, especialmente `src/shared/api/appResponseError.ts`, cliente HTTP y consumidores de terminación. Inventariar request, response, casing, nulabilidad, serialización y decisiones de reintento por HTTP status/Code. No basta leer los DTO.

## Alcance y decisiones de implementación

1. Propagar resultados tipados de evaluación a preparación, servicio y fábrica HTTP. No utilizar textos de excepción como códigos ni analizar mensajes para decidir reglas. Evitar un segundo catálogo paralelo.
2. Diferenciar estos resultados, reutilizando los códigos existentes:

   | Situación comprobada | Resultado requerido |
   |---|---|
   | Requisito obligatorio evaluado e incumplido | `WORKFLOW_RULE_VALIDATION_FAILED`, HTTP 422, sin escritura. |
   | Lector obligatorio ausente/duplicado o configuración indeterminada | `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE`, HTTP 409, sin escritura; nunca afirmar cumplimiento. |
   | Indisponibilidad técnica real de preparación | Mantener el 503 previsto por contrato, con causa segura cuando se conozca. |
   | Fallo inesperado | Error técnico sanitizado según catálogo existente; no disfrazarlo de requisito incumplido. |

3. Documentar explícitamente el cambio observable de los casos erróneamente clasificados como 503 a 409/422. Mantener los significados y códigos de los demás escenarios. Probar consumidores y reglas de reintento para ese cambio; no declararlo compatible sólo por ser una corrección.
4. Conservar el error principal en `errors[]` y el significado de `message`. Si se publican detalles de requisitos, usar el mecanismo existente compatible de errores estructurados; definir y probar el contrato antes de ampliarlo. Permitir únicamente códigos, campos y mensajes funcionales autorizados, sin exponer el modelo interno `ConnectorRuleSet` ni el objeto completo de violaciones. El frontend anterior debe seguir entendiendo el error principal.
5. Revisar ramas Normal y Final y los puntos compartidos del destino gestionado. Preservar los códigos específicos de respuesta requerida/incompleta/aprobación pendiente; no unificar todos los rechazos en un error genérico.
6. Resolver correlación HTTP una vez en la frontera mediante el mecanismo existente y propagarla a las capas afectadas. Un replay es otra petición HTTP de la misma intención: no cambiar la llave ni el fingerprint de idempotencia al añadir correlación. No registrar la llave completa.
7. Mantener autorización, concurrencia, atomicidad, rollback y auditoría. Un rechazo previo a la transacción no inserta estados, sucesoras, auditoría de éxito, idempotencia de éxito, outbox ni notificaciones. Un fallo durante escritura conserva las garantías de rollback existentes.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente. Alcance: modificación explícita de clasificación, propagación, diagnóstico y correlación de errores del POST de terminación Workflow.

Leer y aplicar [ERR-01 a ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) durante diseño, implementación y pruebas:

- ERR-01: separar `errors[].Code`, `errors[].UserMessage` y `meta.RequestId`; conservar el significado de `message`. El mensaje funcional no contiene detalles de infraestructura.
- ERR-02: publicar contexto técnico útil y sanitizado mediante `meta.Metadata.Stage`, `Operation`, `TechnicalCode` y `TechnicalDetail` cuando esté disponible, o demostrar equivalencia del mecanismo existente. No inventar causas ni repetir el código público como supuesto diagnóstico.
- ERR-03: preservar la causa disponible entre repositorio, evaluador, preparación, servicio y frontera HTTP, incluidos resultados fallidos sin excepción. Si falla rollback/compensación, conservar la causa principal y distinguir el fallo secundario.
- ERR-04: sanitizar antes de truncar respuestas y logs. Prohibir `ex.Message` crudo, `ex.ToString()`, SQL, stack traces, rutas absolutas, tokens, contraseñas, connection strings y datos personales/documentales. Usar descripciones controladas cuando no pueda garantizarse la limpieza del proveedor.
- ERR-05: correlacionar respuesta y logs con el mismo requestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando se conozca y corresponda. No incluir secretos, cuerpos completos ni claves completas de idempotencia.
- ERR-06: mantener diagnóstico público seguro en Production, observable en la respuesta HTTP/Network, sin depender de Development, stdout o páginas de excepción. No prometer salida automática en Console de React.
- ERR-07: inspeccionar consumidores, serializadores y resolución de HTTP status. Mantener contratos existentes salvo la corrección explícita descrita, aportando pruebas del comportamiento anterior y posterior, códigos y reintentos. No migrar otras APIs.
- ERR-08: ejecutar pruebas de respuesta HTTP serializada, propagación de causa, sanitización, correlación, compatibilidad y Production. Registrar evidencia por requisito; compilación y `prompt-review` no certifican ejecución.

## Pruebas y evidencia obligatorias

| Caso | Aserciones mínimas |
|---|---|
| Lector retorna incumplimiento | Causa conservada hasta HTTP 422; código funcional seguro; cero escrituras. |
| Lector ausente, duplicado o resultado indeterminado | HTTP 409 de configuración; no 503 genérico ni éxito; cero escrituras. |
| Evaluación satisfecha | Normal/Final mantienen su comportamiento y contrato de éxito; no se introduce clasificación en preview. |
| Fallo técnico conocido y desconocido | Diagnóstico real cuando exista; mensaje seguro cuando no; no causa fabricada. |
| Resultado fallido sin excepción | La causa atraviesa todas las capas y llega al diagnóstico HTTP permitido. |
| Fallo de rollback/compensación, si aplica | No reemplaza el error primario; ambos quedan diferenciados de forma segura. |
| Payloads sensibles y textos extensos | Sanitización previa a truncado; ausencia de secretos en respuesta y logs. |
| Correlación y replay | RequestId de cada respuesta coincide con sus logs; misma intención conserva idempotencia y no duplica efectos. |
| Consumidor existente | Lee el error principal; reacciona correctamente a 409/422/503; no depende de nuevos detalles opcionales. |
| Host en Production | HTTP real serializado y logs capturados acreditan diagnóstico seguro, casing y status; no basta invocar el controller directamente. |
| Regresión | Token obsoleto, acceso denegado, respuesta requerida y resultados de éxito/replay conservan su contrato salvo cambios documentados. |

Ejecutar build de proyectos afectados y suites focales existentes. Para demostrar ausencia de escrituras usar aserciones de efectos y, cuando corresponda, persistencia real en entorno aislado autorizado. Separar dobles de prueba de integración real. No simular evidencia aprobada ni usar tareas productivas.

Registrar comandos ejecutados, resultados, entorno, commits y limitaciones. Si falta infraestructura, describir el bloqueo reproducible y no declarar aprobada la verificación HTTP/Production o transaccional pendiente.

## Dependencias y exclusiones

- Este corte complementa los Prompts 02/03/05 y entrega evidencia consumible por [Prompt 07 / SCRUM-381](07-pruebas-rollout-y-observabilidad.md). No delegar allí la corrección del error para considerarla terminada.
- No implementa lectores documentales faltantes, fuentes de firma/expediente ni nuevas reglas de negocio. La ausencia de lector debe permanecer bloqueante para el requisito afectado y tener diagnóstico correcto.
- No implementa catálogo/worker/outbox, flags ni DryRun. No altera el POST de cierre directo de Radicación de SCRUM-422, trabajado por otro agente.
- No amplía el preview con Normal/Final, formularios o estados de cumplimiento. No modifica React salvo pruebas de compatibilidad autorizadas dentro del repositorio consumidor.
- No crea ni modifica tickets Jira como efecto de ejecutar este prompt.

## Entregable y aceptación

Entregar archivos modificados por repositorio, matriz de causa → resultado interno → Code/HTTP → comportamiento del consumidor, pruebas ejecutadas y riesgos residuales. Actualizar la documentación existente de Workflow/Terminar, sin abrir una arquitectura paralela.

Registrar `architecture-review.json.apiErrorReview` con `scope: existing_api_errors`, razón y las ocho entradas ERR-01..ERR-08, explicación, rutas/hash de código, pruebas y resultados, comandos reales y commits revisados según la norma. No marcar requisitos pendientes como passed.

En cada traspaso a repos hermanos incluir el enlace resuelto a `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`, estas obligaciones, las rutas de evidencia y commits revisados: las instrucciones AGENTS del coordinador no se heredan allí.

Se acepta cuando los rechazos funcionales/configuración conservan su causa y clasificación correcta, los fallos técnicos siguen distinguiéndose, la correlación es verificable y las pruebas HTTP/Production y compatibilidad aportan evidencia. Un PASS de revisión textual no satisface estos criterios.
