# Prompt 05 — Selección, CI y observabilidad de MultiMotor V2

## ROL ESPERADO

Actúa como arquitecto de plataforma y confiabilidad, con responsabilidad sobre composición segura, automatización y diagnóstico operacional.

## CONTEXTO

Los tres perfiles V2 deben seleccionarse una vez al inicio del despliegue. La capa legacy basada en `DapperCrudEngine + QueryOptions` coexistirá temporalmente. Esta fase impide nueva deuda y hace observable la adopción sin filtrar información sensible.

Decisión tecnológica vinculante: aplicar `Exploracion/08-ADR-Seleccion-Dapper-Para-MultiMotor-V2.md`. CI debe permitir Dapper solo en infraestructura autorizada, impedir su exposición a dominio/aplicación y bloquear la introducción de Entity Framework en esta iniciativa.

## OBJETIVO

Implementar validación tipada de configuración, selección fail-fast, composición DI modular, health/readiness, telemetría neutral y gates CI que ejecuten la matriz física e impidan nuevas dependencias de proveedor fuera de adaptadores.

## TRABAJO REQUERIDO

- Validar nombre de perfil, connection string, opciones y compatibilidad al arrancar.
- Componer servicios en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`; dejar en `Program.cs` únicamente `builder.Services.Add<Modulo>(builder.Configuration)`.
- Emitir motor/perfil, operación, duración y resultado sin SQL ni datos sensibles.
- Crear prueba de arquitectura/CI contra referencias, namespaces, comparaciones de motor y SQL dialectal no autorizado.
- Ejecutar matriz para `mysql51`, `mysql8`, `sqlserver2022` con evidencia por job.

## RESTRICCIONES CRÍTICAS

- Un motor por despliegue; no fallback silencioso ni selección por solicitud.
- `Program.cs` queda vedado para invocaciones directas de AddScoped, AddTransient, AddSingleton o AddHostedService.
- Nunca registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.
- No exponer stack traces o mensajes crudos del proveedor.
- SQL parametrizado; no introducir Entity Framework.
- Ubicar documentación existente, actualizar documentación existente y solicitar ruta al usuario si no se encuentra.

## CRITERIOS DE ACEPTACIÓN

- Perfil ausente/desconocido/incompatible bloquea el arranque con diagnóstico sanitizado.
- Health/readiness diferencia configuración, conectividad y disponibilidad.
- CI bloquea nueva deuda de proveedor y conserva excepciones legacy en allowlist versionada.
- La matriz física produce artefactos auditables para los tres perfiles.
- Métricas tienen cardinalidad acotada y no contienen secretos.
- Gate F aprobado.

## PRUEBAS OBLIGATORIAS

Ejecutar build, unit y focal; pruebas de opciones, selección, DI, arquitectura, logging sanitizado, health/readiness y matriz física. Verificar explícitamente casos inválidos y escaneo de secretos en artefactos/logs.

## DOCUMENTACIÓN TÉCNICA

Actualizar `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/` con `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `05-Pruebas.md`, runbook y matriz CI. Documentar funciones, parámetros, retorno y errores, variables requeridas, alertas y procedimiento de diagnóstico.

## ENTREGABLE FINAL

Entregar composición, validadores, health, telemetría, pipeline, allowlist baseline y evidencia del gate F, indicando qué controles son obligatorios para todo cambio nuevo.

## SALVAGUARDA HTTP DEL REVISOR

El alcance no crea endpoints ni controllers. Si un cambio incidental toca HTTP, ubicarlo en `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, usar `[ApiController]`, `[Authorize]` y `AppResponses<T>` con `requestId`, `Code` y `UserMessage`; aplicar Sanitizacion, no exponer ex.Message crudo, no incluir SQL ni acceso directo a repositorios y delegar a service/use case. Documentar Swagger/OpenAPI, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md` y `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`.
