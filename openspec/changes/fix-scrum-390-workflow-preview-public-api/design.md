## Context

El contrato, DTOs, servicio, repositorios y dialectos de SCRUM-390 ya están en `origin/main`. El controller y su composición preview quedaron en `DocuArchiCore`, mientras `DocuArchi.Api` contiene el POST de terminación, autenticación JWT, Swagger, `ICurrentUserService` y la selección de dialecto por `DbEngine`.

## Context Reference

- `openspec/context/multi-repo-context.md` identifica las referencias cruzadas entre `DocuArchi.Api`, `DocuArchiCore`, DTOs, modelos, repositorios y servicios.
- `openspec/context/OPSXJ_BACKEND_RULES.md` exige controller delgado, `AppResponses<T>`, errores seguros, DI modular y pruebas focales.
- Solo `DocuArchi.Api` y `DocuArchiCore` requieren cambios. Los cuatro proyectos de capas compartidas son dependencias reutilizadas sin modificaciones.

## Goals / Non-Goals

**Goals:**

- Publicar el GET preview desde el assembly y pipeline reales de `DocuArchi.Api`.
- Mantener un único controller ejecutable y un único grafo DI preview.
- Demostrar por pruebas la ruta, atributos, firma, assembly, mapeo HTTP, dialecto y ausencia de duplicados.
- Mantener la documentación y `diagram-contract.json` resolviendo símbolos compilados reales.

**Non-Goals:**

- Cambiar el servicio, repositorios, consultas o reglas Ruta/Flujo.
- Cambiar `tokenVersion`, DTOs o el POST de terminación.
- Crear proxy, segunda API, migración de datos o prueba contra producción.

## Decisions

1. **Mover por eliminación y creación entre repositorios.** Git no conserva un rename entre repositorios; el contenido del controller se mantiene salvo namespace y saneamiento uniforme del `requestId`. Alternativa descartada: proxy hacia Core, porque perpetúa dos hosts y contradice el objetivo.
2. **Extender el `AddWorkflowTerminar` existente en API.** Los cinco contratos preview se registran scoped junto al grafo de terminación. No se registra `ICurrentUserService` ni otro dialecto porque API ya posee ambos.
3. **Eliminar el módulo preview de Core.** Su extensión solo registra dependencias preview, de modo que se elimina completa y se retira su única invocación de `Program.cs`.
4. **Conservar las pruebas en el proyecto existente de Core.** Ese proyecto ya referencia `DocuArchi.Api` y todas las capas. Las pruebas usarán el namespace API y comprobarán ambos assemblies sin crear un proyecto paralelo.
5. **Validar HTTP real sin arrancar producción.** La evidencia 401 y Swagger se obtiene contra un host local/de pruebas de `DocuArchi.Api`; nunca se apunta a producción.

## Risks / Trade-offs

- **El checkout principal de Core está atrasado y contiene trabajo ajeno** → implementar únicamente en worktrees basados en `origin/main`.
- **Los tests DI antiguos omitían `DbEngine`** → configurar explícitamente `mysql` y cubrir `sqlserver` al comprobar dialectos.
- **El identificador exitoso podía reutilizar un `TraceIdentifier` no seguro** → aplicar la misma convención permitida antes de publicarlo.
- **Una prueba por reflexión no demuestra middleware 401** → complementar el contrato estructural con una solicitud HTTP local sin credenciales.

## Migration Plan

1. Integrar primero `DocuArchi.Api` con controller y DI.
2. Integrar Core con retiro del duplicado, pruebas y documentación coordinada.
3. Construir API y ejecutar pruebas focales usando las referencias `main` compatibles.
4. Verificar Swagger `workflow` y 401 en ambiente local/no productivo.
5. Rollback: revertir ambos commits coordinadamente; no hay datos ni migraciones que deshacer.
