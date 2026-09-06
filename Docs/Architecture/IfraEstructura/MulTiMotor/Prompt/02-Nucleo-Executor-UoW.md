# Prompt 02 — Núcleo de ejecución y unidad de trabajo V2

## ROL ESPERADO

Actúa como desarrollador principal .NET experto en Dapper, manejo de recursos, asincronía y transacciones ACID.

## CONTEXTO

Parte únicamente de contratos aprobados por el gate A. El sistema legacy continúa usando `DapperCrudEngine + QueryOptions`; V2 debe coexistir y ofrecer primitives neutrales para desarrollo nuevo.

Decisión tecnológica vinculante: aplicar `Exploracion/08-ADR-Seleccion-Dapper-Para-MultiMotor-V2.md`. Implementar el executor V2 con Dapper como detalle interno; no introducir Entity Framework ni copiar la superficie de `DapperCrudEngine`.

## OBJETIVO

Implementar el núcleo neutral V2: executor parametrizado, sesión, unidad de trabajo, políticas de timeout/cancelación, lifecycle de conexión y traducción de fallos a errores neutrales, sin incorporar detalles de MySQL o SQL Server.

## TRABAJO REQUERIDO

- Implementar ejecución escalar, comando y consulta tipada con parámetros.
- Garantizar una única conexión y transacción compartida dentro de la unidad de trabajo.
- Definir commit y rollback idempotentes según el estado permitido.
- Manejar dispose síncrono/asíncrono, cancelación y fallos durante rollback sin ocultar la causa primaria.
- Agregar extensión modular de DI en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`; `Program.cs` queda limitado a `builder.Services.Add<Modulo>(builder.Configuration)`.
- Si fuera necesario crear un componente, respetar `MiApp.Services/Service/<Dominio>/<Componente>/` y `MiApp.Repository/Repositorio/<Dominio>/<Componente>/` según su capa.

## RESTRICCIONES CRÍTICAS

- Cero referencias a paquetes o tipos concretos de proveedor en el núcleo.
- SQL parametrizado; no introducir Entity Framework.
- No crear repositorios funcionales ni migrar legacy.
- `Program.cs` queda vedado para invocaciones directas de AddScoped, AddTransient, AddSingleton o AddHostedService.
- No ocultar transacciones internas dentro de operaciones que participen en una UoW externa.
- Ubicar documentación existente, actualizar documentación existente y solicitar ruta al usuario si no se encuentra.

## CRITERIOS DE ACEPTACIÓN

- Las pruebas demuestran commit, rollback, doble finalización, excepción, cancelación y liberación de recursos.
- Ninguna operación abre una segunda conexión dentro de la misma UoW.
- La composición DI valida lifetimes y falla al faltar contratos.
- El comportamiento es reutilizable por los tres perfiles sin recompilar consumidores.
- Gate B aprobado.

## PRUEBAS OBLIGATORIAS

Ejecutar build, unit y focal; incluir pruebas de contrato del executor/UoW, concurrencia controlada, cancelación, disposal y resolución DI. Dobles de prueba son válidos aquí, pero no reemplazarán la matriz física de fases proveedoras.

## DOCUMENTACIÓN TÉCNICA

Actualizar `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/` con `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `05-Pruebas.md` y ADR del lifecycle transaccional. Documentar funciones, parámetros, retorno y errores, además de ejemplos seguros de uso.

## ENTREGABLE FINAL

Entregar núcleo compilable, extensión DI, suite focal, métricas de cobertura pertinente, decisiones y evidencia del gate B.

## SALVAGUARDA HTTP DEL REVISOR

El alcance no crea endpoints ni controllers. Si un cambio incidental toca HTTP, ubicarlo en `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, usar `[ApiController]`, `[Authorize]` y `AppResponses<T>` con `requestId`, `Code` y `UserMessage`; aplicar Sanitizacion, no exponer ex.Message crudo, no incluir SQL ni acceso directo a repositorios y delegar a service/use case. Documentar Swagger/OpenAPI, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md` y `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`.
