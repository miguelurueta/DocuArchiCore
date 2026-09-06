# Prompt 06 — Piloto vertical y habilitación H1

## ROL ESPERADO

Actúa como arquitecto responsable de adopción incremental, equivalencia funcional y control de riesgo productivo.

## CONTEXTO

V2 ya debe haber superado gates A–F para MySQL 5.1, MySQL 8 y SQL Server 2022. El legado `DapperCrudEngine + QueryOptions` continúa funcionando. Se requiere un único piloto representativo antes de obligar V2 en desarrollos nuevos; la migración masiva aún no comienza.

Decisión tecnológica vinculante: aplicar `Exploracion/08-ADR-Seleccion-Dapper-Para-MultiMotor-V2.md`. El piloto consume contratos neutrales implementados internamente con Dapper V2; Entity Framework queda fuera del alcance y el piloto no depende directamente de Dapper.

## OBJETIVO

Seleccionar y adaptar un caso vertical acotado con lectura, escritura y transacción, demostrar equivalencia en los tres perfiles, ensayar rollback y aprobar o rechazar H1 con evidencia objetiva.

## TRABAJO REQUERIDO

- Elegir el piloto mediante criterios documentados: valor, representatividad, acoplamiento y reversibilidad.
- Priorizar un piloto con `BEGIN/COMMIT/ROLLBACK` acotado. Evaluar primero `Workflow/RutaTrabajo/RegistroRadicadoTareaWorkflowRepository.cs` y, como alternativa, una operación de `Radicador/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionRepository.cs`. No usar `RegistrarRadicacionEntranteRepository.cs` como primera validación de la UoW V2.
- Capturar baseline funcional y de rendimiento antes del cambio.
- Adaptar solo la frontera de persistencia del piloto a V2 sin reescritura funcional.
- Ejecutar comparación de resultados, errores y atomicidad contra el comportamiento aceptado.
- Definir feature toggle/configuración de rollback temporal sin selección dinámica por solicitud.
- Activar reglas para que toda implementación nueva use V2 después de H1.

## RESTRICCIONES CRÍTICAS

- No iniciar migración masiva ni mezclar V1/V2 dentro de una misma frontera transaccional.
- No cambiar contratos funcionales para facilitar el piloto.
- SQL parametrizado; no introducir Entity Framework.
- Si se toca un repositorio existente, conservar comportamiento; `DapperCrudEngine + QueryOptions` queda disponible para rollback y la nueva ruta consume V2 mediante un adaptador explícito.
- Un solo motor configurado por despliegue.
- Ubicar documentación existente, actualizar documentación existente y solicitar ruta al usuario si no se encuentra.

## CRITERIOS DE ACEPTACIÓN

- El piloto pasa la misma suite funcional en `mysql51`, `mysql8` y `sqlserver2022` físicos.
- Commit/rollback preserva la frontera transaccional y no hay conexiones paralelas accidentales.
- Rollback operativo fue ensayado y tiene tiempo/condiciones documentados.
- Rendimiento cumple umbral acordado o existe aceptación explícita del desvío.
- CI bloquea nuevas implementaciones sobre legacy después de H1.
- El dictamen H1 separa claramente “V2 lista para trabajo nuevo” de “legacy migrado”.

## PRUEBAS OBLIGATORIAS

Ejecutar build, unit, focal, contrato, DI, integración física y regresión del piloto. Ejecutar inventario local E2E (`e2e:inventory`) y las pruebas aplicables en `Tools/e2e-agent/`; si no aplican, adjuntar justificación formal y evidencia. Incluir prueba de rollback y comparación de resultados.

## DOCUMENTACIÓN TÉCNICA

Actualizar `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/` con `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `05-Pruebas.md`, decisión H1 y runbook de rollback. Documentar funciones, parámetros, retorno y errores, baseline, resultados por motor y riesgos residuales.

## ENTREGABLE FINAL

Entregar piloto, evidencia comparativa, ensayo de rollback, controles CI y acta H1 aprobada o rechazada. Si se aprueba, dejar V2 lista y obligatoria para nuevas implementaciones; crear los prompts de migración legacy en una iniciativa posterior, no en esta ejecución.

## SALVAGUARDA HTTP Y COMPOSICIÓN DEL REVISOR

El piloto no crea endpoints ni controllers. Si un cambio incidental toca HTTP, ubicarlo en `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, usar `[ApiController]`, `[Authorize]` y `AppResponses<T>` con `requestId`, `Code` y `UserMessage`; aplicar Sanitizacion, no exponer ex.Message crudo, no incluir SQL ni acceso directo a repositorios y delegar a service/use case. Documentar Swagger/OpenAPI, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md` y `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`.

Si esa superficie fuera crítica, aplicar `ErrorCatalog`, `ErrorDescriptor` y `ErrorResponseFactory`; correlacionar `requestId`, `usuarioId`, fase, `durationMs`, `errorCode` y `metaStatus`. Los logs no pueden contener tokens, passwords, connection strings, contenido documental ni SQL sensible.

Si el piloto requiere DI, concentrarla en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs` y limitar `Program.cs` a `builder.Services.Add<Modulo>(builder.Configuration)`.
