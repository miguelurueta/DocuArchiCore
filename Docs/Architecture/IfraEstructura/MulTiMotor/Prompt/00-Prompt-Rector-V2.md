# Prompt rector — Infraestructura MultiMotor V2

## ROL ESPERADO

Actúa como arquitecto de software y desarrollador senior .NET, especializado en Dapper, compatibilidad de motores relacionales, transacciones y migración incremental de sistemas legacy.

## CONTEXTO

DocuArchi tiene una capa de datos construida principalmente para MySQL 5.1. Existe `DapperCrudEngine + QueryOptions`, que debe permanecer operativo como infraestructura legacy durante la transición, pero no debe convertirse en el núcleo V2. Se requiere una infraestructura nueva, extensible y seleccionada una sola vez por despliegue, con cobertura inicial obligatoria para MySQL 5.1, MySQL 8 y SQL Server 2022.

Usa como fuente de verdad los documentos `Docs/Architecture/IfraEstructura/MulTiMotor/Exploracion/01-Exploracion-Estrategia-MultiMotor.md` a `07-Plan-Detallado-Implementacion-MultiMotor-V2.md`. Si una decisión no está cubierta, detén esa parte y registra una ADR; no inventes comportamiento funcional.

Decisión tecnológica vinculante: aplicar `Exploracion/08-ADR-Seleccion-Dapper-Para-MultiMotor-V2.md`. V2 utiliza Dapper como micro-ORM interno detrás de contratos neutrales; Entity Framework está fuera de alcance. No reutilizar `DapperCrudEngine + QueryOptions` como núcleo V2.

## OBJETIVO

Implementar exclusivamente el Programa A de MultiMotor V2 hasta el gate H1: contratos neutrales, núcleo de ejecución y unidad de trabajo, adaptadores de MySQL y SQL Server, validación operacional, un piloto vertical y habilitación de V2 para toda implementación nueva. No migrar masivamente repositorios existentes en esta ejecución.

## ALCANCE Y SECUENCIA

Ejecuta en orden los prompts `01` a `06`. No inicies una fase si no pasa su gate. Mantén un registro de evidencia, decisiones y desviaciones. La migración de repositorios legacy es Programa B y queda explícitamente fuera de alcance; solo se permite adaptar un piloto representativo y reversible.

## RESTRICCIONES CRÍTICAS

- Un único motor activo por despliegue; no hay enrutamiento por tenant ni mezcla de motores durante una transacción.
- Perfiles soportados inicialmente: `mysql51`, `mysql8`, `sqlserver2022`. PostgreSQL queda fuera de alcance.
- El dominio y los casos de uso no pueden depender de tipos, excepciones ni sintaxis del proveedor.
- SQL siempre parametrizado; no introducir Entity Framework.
- No modificar en masa `DapperCrudEngine + QueryOptions`; tratarlos como legacy coexistente.
- No agregar nuevas dependencias de proveedor fuera de adaptadores V2.
- No romper contratos públicos ni semántica transaccional existente.
- Ubicar documentación existente, actualizar documentación existente y solicitar ruta al usuario si no se encuentra.
- La DI debe estar encapsulada en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`; `Program.cs` solo invoca `builder.Services.Add<Modulo>(builder.Configuration)`.

## CRITERIOS DE ACEPTACIÓN

- Compilación `build` limpia y pruebas `unit` y `focal` exitosas.
- Matriz física verde para MySQL 5.1, MySQL 8 y SQL Server 2022 en conexión, comandos, parámetros, transacciones, commit, rollback, cancelación y clasificación de errores.
- Selección fail-fast ante perfil ausente, desconocido o configuración incompatible.
- Ningún assembly neutral referencia paquetes concretos de MySQL o SQL Server.
- Un piloto demuestra equivalencia funcional y rollback hacia legacy.
- El gate H1 declara V2 como camino obligatorio para desarrollo nuevo sin afirmar que el legacy ya fue migrado.

## PRUEBAS OBLIGATORIAS

Ejecutar build, unit, focal, pruebas de contrato por adaptador, pruebas de integración contra instancias físicas de los tres perfiles y pruebas de arquitectura/DI. Ejecutar inventario local E2E (`e2e:inventory`) y, si no aplica `Tools/e2e-agent/`, registrar justificación formal con evidencia.

## DOCUMENTACIÓN TÉCNICA

Crear o actualizar en la ruta canónica `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/`: `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `05-Pruebas.md`, ADR, matriz de compatibilidad y evidencia de gates. Documentar funciones, parámetros, retorno y errores. Cuando aplique, actualizar diagramas renderizables sin duplicar los documentos de exploración.

## ENTREGABLE FINAL

Entregar inventario de archivos cambiados, trazabilidad requisito-decisión-prueba, resultados por motor, riesgos residuales, estado de cada gate y declaración inequívoca de si H1 fue aprobado. No declarar éxito con pruebas omitidas o sustituidas por mocks.

## SALVAGUARDA HTTP DEL REVISOR

El programa no crea endpoints ni controllers. Si un cambio incidental toca HTTP, ubicarlo en `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, usar `[ApiController]`, `[Authorize]` y `AppResponses<T>` con `requestId`, `Code` y `UserMessage`; aplicar Sanitizacion, no exponer ex.Message crudo, no incluir SQL ni acceso directo a repositorios y delegar a service/use case. Documentar Swagger/OpenAPI, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md` y `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`.
