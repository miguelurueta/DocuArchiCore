## Context

- Jira issue key: SCRUM-504
- Jira summary: RBAC-01 — Base segura y consultas administrativas (8 APIs)
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-504

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

OPSXJ-MANAGED-BEGIN:opsxj-prompt-a239922380edce7a3e791a65f66d71f1 Fuente: .tmp/rbac-jira-publicacion/01-base-consultas.md <!-- opsxj: {"id":"rbac-admin-01-base-consultas","group":"backend","summary":"RBAC-01 — Base segura y consultas administrativas (8 APIs)","dependsOn":[],"annexes":["00-reglas-comunes-rbac.md"]} -->

Publicación Jira del prompt: D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Administracion/Core/SCRUM-PENDIENTE-plan-implementacion-rbac/PROMPT-01-BASE-Y-CONSULTAS-RBAC.md
SHA256 original: 54ddeb9c0f50bf294f371fe9cc384b4acf66a13ec0c530184c117161b32e0f53
Las reglas comunes completas están anexas a RBAC-01, predecesor de este lote. Aplicarlas junto con este prompt; no reconstruir la base en las entregas siguientes. Resolver enlaces locales desde el archivo original indicado.

# PROMPT 01 — Base segura y consultas administrativas

Estado: instrucciones de implementación, no APIs implementadas. SCRUM pendiente. [Orden y alcance](PLAN-DE-PROMPTS.md).

Base: `/api/administracion/seguridad/rbac`.

| ID | Método y ruta relativa | Objetivo |
|---|---|---|
| R01 | GET `/perfiles` | Listar/buscar perfiles con filtros y paginación. |
| R02 | GET `/perfiles/{perfilCodigo}` | Consultar detalle del perfil. |
| R03 | GET `/permisos` | Consultar permisos administrativos existentes. |
| R04 | GET `/perfiles/{perfilCodigo}/permisos` | Consultar relaciones y estado independiente de perfil/permiso/enlace. |
| R05 | GET `/perfiles/{perfilCodigo}/usuarios` | Consultar miembros e impacto, con paginación. |
| R06 | GET `/usuarios/{usuarioId}/perfiles` | Consultar asignaciones múltiples y estado de cada relación/perfil. |
| R07 | GET `/usuarios/{usuarioId}/permisos-efectivos` | Consultar unión administrativa actual y perfiles de origen; no emitir un token. |
| R16 | GET `/auditoria` | Consultar eventos con filtros, paginación y permiso específico. |

## Reglas y alcance de esta entrega

Tipo: API nueva. Alcance exclusivo: base compartida y R01..R07/R16 (ocho consultas). Este prompt es el único que implementa soporte de seguridad, políticas, transacciones, auditoría/idempotencia y entrega su SQL incremental manual.

Leer y transportar [REGLAS-COMUNES-RBAC.md](REGLAS-COMUNES-RBAC.md) con el prompt; contiene las reglas transversales y la propiedad del soporte compartido. Aplicar explícitamente [ERR-01..08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Exigir evidencia HTTP serializada, causa/sanitización/correlación/Production, XML y revisión semántica de métodos afectados, y documentación contrastada con fuentes vigentes. Un PASS textual o build no acredita comportamiento.

## Objetivo y orden de trabajo

Reutilizar la exploración realizada y completar en una sola entrega la base segura y las ocho consultas de esta tabla. La formalización es una tarea inicial interna de este prompt; no exige otro prompt de investigación. Las pruebas y documentación forman parte de la implementación.

### 1. Cerrar contratos y soporte compartido antes de las escrituras

1. Consumir [la exploración](EXPLORACION-EXHAUSTIVA-RBAC.md), el contexto y sus hashes; revalidar solo deltas. Formalizar DTOs, códigos/status, filtros, paginación, expectativas, no-op y replay para las tres entregas. Distinguir destinatario de actor, identidad de Gestión y ámbito autorizado; no rehacer login/menú/claims ni introducir una búsqueda de personas no solicitada.
2. Cerrar la matriz de delegación y capacidades para consultas, ciclo de perfil, usuario–perfil y permiso–perfil. Proteger ADM_RBAC_* y ADMIN_SEGURIDAD_RBAC; definir autoadministración e impacto de activar perfiles. No exigir acceso documental personal a cada permiso de negocio para administrar una delegación autorizada. Entregar escenarios permitidos/denegados.
3. Diseñar y entregar SQL aditivo manual de auditoría y capacidades, con prevalidación/reversión revisable. La auditoría anterior exige permiso NOT NULL: no usar permisos ficticios para eventos de perfil/usuario–perfil. Resolver key/huella/replay entre familias, historia y resultado de commit incierto. Validar en fixture externo; no instalar desde startup ni aplicar en bases reales como efecto de ejecutar este prompt.
4. Implementar políticas mediante DI modular, autorización vigente, conexión/transacción compatible y propagación de diagnóstico reutilizando componentes existentes. No crear un emisor por permiso ni otra infraestructura de datos. Probar política ausente, actor sin capacidad, JWT antiguo tras revocación, fuente caída, alias inyectado, unicidad y fallo de auditoría/rollback.

### 2. Implementar las ocho consultas

5. R01..R06: contratos/proyecciones propios sobre tablas existentes, paginación con total real y orden estable, estados de entidad y enlace separados, campos mínimos de identidad. Probar vacío, varias páginas, 400, 401/403, recurso inexistente y dependencia caída. No exponer directamente DTOs internos incompletos como si ya fueran contratos HTTP.
6. R07: reutilizar la unión efectiva activa y devolver los perfiles de origen mediante lecturas acotadas. Probar dos perfiles para el mismo permiso y una vía revocada; no emitir JWT ni mezclar permisos PDF/legacy como ADM. SourceAvailable=false debe producir 503, no una lista vacía exitosa; preservar consumidores internos actuales.
7. R16: consultar auditoría con autorización específica, filtros, orden/paginación estables y procedencia de eventos históricos/nuevos. Validar con eventos sintéticos de las tres familias y posteriormente con la integración de las otras entregas. Controlar exposición de actor/destinatario/motivo, distinguir historia vacía de fuente caída y correlación histórica de la petición actual. No hay endpoints para editar/borrar eventos.

### 3. Aceptar y documentar esta entrega

8. Ejecutar pruebas focales, Repository con fixture externo, DI y HTTP serializado en Production para cada consulta; verificar ERR, sanitización/correlación, aislamiento entre bases, longitudes/charset y compatibilidad del proveedor/motor realmente probado. Probar login real y regresión de menú/claims; el endpoint TestUserClaim no sustituye aceptación productiva.
9. Entregar contratos, matriz de capacidades/delegación/estados, soporte transaccional probado, SQL revisable y documentación propia por SCRUM con evidencia ERR/LEG/DOC. Los comandos de las entregas siguientes consumen estos contratos y soporte. No marcar PASS de APIs futuras por validar aquí su fixture o esquema.

**Salida:** base compartida y ocho consultas aceptadas, con contratos listos para la gestión de perfiles/usuarios y BE-04. La aceptación integrada de eventos, permisos efectivos y login se repite al incorporar las escrituras; no se crea un prompt separado de cierre. Fuente: .tmp/rbac-jira-publicacion/00-reglas-comunes-rbac.md # Reglas comunes del plan RBAC

Documento de referencia obligatorio, **no un cuarto prompt de ejecución**. Esta es la fuente única de reglas transversales. Cada traspaso a un repo hermano debe incluir este archivo y los enlaces normativos; los prompts ejecutan únicamente el alcance de sus rutas.

## ROL ESPERADO

**Rol y fuentes.** Actúa como arquitecto/desarrollador senior del backend existente. Inspecciona el código y sus consumidores antes de editar. Usa el [inventario de fuentes y brechas](README.md), [BE-04](PROMPT-BE-04-API-ASIGNAR-REVOCAR-PERMISOS-PERFIL.md), el SQL base administrativo, el catálogo real de repos y las normas del coordinador. Revalida HEAD y estado local; conserva cambios ajenos. No confundir rutas propuestas con APIs ya desplegadas.

## CONTEXTO Y ÁREAS

**Áreas.** API: `DocuArchi.Api/Controllers/Administracion/Seguridad/Rbac/`; DTOs: `MiApp.DTOs/DTOs/Administracion/Seguridad/Rbac/`; modelos: `MiApp.Models/Models/Administracion/Seguridad/Rbac/`; servicios: `MiApp.Services/Service/Administracion/Seguridad/Rbac/`; repositorios: `MiApp.Repository/Repositorio/Administracion/Seguridad/Rbac/`. Extender `DocuArchi.Api/Infrastructure/DependencyInjection/AdministracionServiceCollectionExtensions.cs`. Son áreas objetivo, no obligación de duplicar interfaces/componentes existentes.

Convención obligatoria: `DocuArchi.Api/Controllers/<Dominio>/<Componente>/` y las raíces equivalentes de DTOs, modelos, servicios y repositorios; aquí `<Dominio>` es `Administracion` y `<Componente>` es `Seguridad/Rbac`. DI sigue `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`, donde `<Modulo>` es `Administracion`.

## RESTRICCIONES CRITICAS

**Construcción.** Exigir controller delgado con `[ApiController]`, `[Authorize]` y `AppResponses<T>` compatible con el serializador existente. No SQL ni acceso directo a repositories desde controller; delegar a service/use case. Reutilizar DapperCrudEngine, QueryOptions y métodos transaccionales sobre una conexión/alias aprobado; SQL parametrizado exclusivamente en Repository. No introducir Entity Framework ni SQL concatenado. AutoMapper para DTO/modelo cuando corresponda, nunca para decidir identidad, ámbito o autorización. DI modular: Program.cs solo invoca AddAdministracion; no añadir registros individuales allí. La llamada de alto nivel sigue `builder.Services.Add<Modulo>(builder.Configuration)`, con `<Modulo>` resuelto a `Administracion`. No crear otro login, menú, proveedor de claims o infraestructura de datos paralela.

**Identidad y autoridad.** Actor del JWT validado, ámbito de configuración/sesión autorizada del servidor. El usuario de la ruta es el destinatario de la relación y nunca sustituye al actor. No aceptar actorId, alias, DSN, tenant o SQL arbitrarios del cliente. Autorizar antes de revelar recursos. Mutaciones: comprobar también autoridad vigente dentro de la unidad transaccional y su concurrencia con revocaciones. Fallo de la fuente produce 503 y cero escrituras; ausencia real de autoridad, 403. Evitar autodelegación y ampliación de autoridad mediante perfiles protegidos/capacidades reservadas. El prompt 01 fija la delegación permitida; no equiparar capacidad de administrar con poseer todos los permisos de negocio.

**Estados y auditoría.** Varias asignaciones por persona; unión de permisos activos, deduplicada. Conservar historia, motivo y actor de cada transición; no borrar físicamente relaciones. Motivo, expectativa de estado e Idempotency-Key obligatorios para comandos según su contrato. El prompt 01 fija códigos HTTP, replay, clave/huella y alcance de idempotencia por familia; misma key/comando autorizado debe devolver resultado persistido, otro comando debe dar conflicto. Una transacción InnoDB para cambio y auditoría; rollback si falla cualquiera. Serializar casos ausentes/actualizaciones y conflictos de claves, con pruebas de concurrencia. No inventar columnas, JSON nativo, CHECK efectivo o mecanismos que MySQL 5.1 no ofrezca. DDL y bootstrap manuales separados, nunca startup, API o reparación automática.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API nueva.
Alcance: implementar APIs nuevas y crear o modificar funciones C# de producción exclusivamente para las rutas asignadas al prompt acompañado. El prompt 01 entrega soporte y ocho consultas; el 02 consume ese soporte para seis comandos; BE-04 lo consume para dos comandos. Preservar los contratos existentes de login y menú.

Crear y modificar funciones C# de producción en Controllers, DTOs, Models, Services y Repository únicamente dentro de las responsabilidades asignadas al prompt acompañado.

Requisitos comunes de las APIs nuevas. Cada prompt declara su alcance HTTP propio; estas reglas se aplican a sus métodos, respuestas y pruebas. El soporte se implementa únicamente en el prompt 01 y se consume en las demás entregas.

Reutilizar el patrón existente ErrorCatalog, ErrorDescriptor y ErrorResponseFactory para los errores RBAC; extender sus equivalentes compatibles solo cuando el código inspeccionado lo requiera. Mantener Sanitizacion de respuestas y logs. No crear un framework de errores paralelo ni repetir el soporte compartido en las entregas 02/BE-04.

Aplicar [ERR-01..08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), ruta desde el coordinador `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`:

- Separar código público estable y mensaje funcional mediante `errors[].Code` y `errors[].UserMessage`; conservar el significado de `message`, el envelope AppResponses y `meta.RequestId` reales.
- Publicar diagnóstico técnico sanitizado disponible en la respuesta HTTP: `meta.Metadata.Stage`, `Operation`, `TechnicalCode` y `TechnicalDetail`. Distinguir causa conocida/desconocida; no inventar detalle ni repetir un genérico como causa real.
- Preservar la causa y cadena entre Repository, Service y HTTP, incluso `QueryResult.Success=false` sin excepción. Conservar la causa principal y distinguir errores secundarios de rollback/compensación.
- Sanitizar antes de truncar respuestas y logs. Usar códigos y descripciones controladas cuando no se pueda garantizar la limpieza del diagnóstico del proveedor. Prohibir `ex.Message` crudo, `ex.ToString()`, stack traces, SQL sensible, rutas absolutas, tokens, passwords, DSN y datos personales/documentales. No registrar el body o motivo privado.
- Correlacionar respuesta y logs por requestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId resuelto cuando corresponda. No registrar tokens, passwords, connection strings, contenido documental, SQL sensible ni datos personales. No inventar identidad no resuelta ni registrar secretos.
- Mantener diagnóstico público seguro en Production, observable en Network, sin depender de Development/stdout ni prometer Console desde el backend.
- Inspeccionar serializadores, consumidores, HTTP status y envelope existentes; preservar códigos/status y semántica del login/menú/lectores vigentes. Justificar contratos alternativos con evidencia, no con la palabra legacy.
- Ejecutar pruebas de contrato y respuesta HTTP serializada, propagación de causa conocida/desconocida, resultado fallido, sanitización antes de truncado, correlación, Production, compatibilidad y rollback secundario cuando exista. Registrar ERR-01..ERR-08 en `architecture-review.json.apiErrorReview`, con código/prueba/resultado y SHA256 vigentes, comandos y resultados reales. Pendientes no son PASS; prompt-review y compilación no certifican runtime.

## LEGIBILIDAD DE FUNCIONES

Aplicar [LEG-01..08](../../../Core/REGLA-LEGIBILIDAD-METODOS.md), ruta `Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md`, a funciones nuevas y modificadas: exigir nombres de métodos descriptivos en español con verbo/objeto, conservar Async, sin renombrado general de código histórico intacto. Exigir XML útil encima de métodos públicos/privados, interfaces y constructores explícitos/primarios; summary de comportamiento, param reales no vacíos y returns significativo cuando corresponde. Justificar por miembro excepciones impuestas por framework/dependencia/contrato compatible; XML sigue obligatorio. Inspeccionar código y semántica por miembro y registrar hash SHA256/evidencia en architecture-review.json.codeReadabilityReview; PASS textual no demuestra significado.

## DOCUMENTACION TECNICA

Aplicar [DOC-01..08](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), ruta `Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md`, durante el cierre adoptante: fuentes/contexto/exclusiones, inventario real de firmas, casos y diagramas contrastados con código y evidencia local vigente. Los enlaces/normas deben acompañar explícitamente cada traspaso a repos hermanos, donde AGENTS del coordinador no se hereda. Una carpeta técnica por SCRUM real con contratos, pruebas y evidencias propios; mantener enlaces históricos. No añadir trabajo a CI por esta norma ni certificar comportamiento por inventario/build.

La carpeta sigue `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`, resuelta para esta área como `Docs/Architecture/Administracion/Core/SCRUM-<real>-<asunto>/`. Entregar `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md` y `Diagramas/04-Clases.md`. Documentar funciones, parámetros, retorno y errores; contratos Swagger/OpenAPI con requests/responses, estados HTTP y autorización. Ubicar documentación existente y actualizar documentación existente afectada, enlazándola desde la carpeta propia sin mezclar SCRUM ni reescribir evidencia histórica.

## PRUEBAS OBLIGATORIAS

Ejecutar build, pruebas unitarias y focales, Repository con fixture externo, contract tests HTTP/DI y regresiones afectadas. Ejecutar las pruebas ERR/LEG/DOC exigidas anteriormente; registrar comandos, configuración Production, resultados, fuentes y límites reales. Mantener el SQL de fixture como paso externo explícito; no escribir en bases reales ni provisionar desde la aplicación.

Para el recorrido E2E, reutilizar `Tools/e2e-agent/`. Revalidar el inventario local `npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope <modulo-o-ticket> --format json` y registrar la decisión entre escenario/runner existente, escenario nuevo o justificación verificable de bloqueo. El inventario no sustituye el recorrido con login real. Una dependencia indisponible queda pendiente; no inventar PASS ni prometer cobertura de módulos no probados.

## CRITERIOS DE ACEPTACION

- Todas las rutas de la entrega cumplen sus contratos, autorización, estados y pruebas observables; el resto de rutas conserva su propietario en el plan.
- Ninguna consulta ni comando concede acceso por alias/actor inyectado, fuente caída o autoridad revocada; las escrituras y auditoría son atómicas y respetan concurrencia/replay.
- Conservar compatibilidad de login, claims y menú; documentar impacto y limitaciones del JWT vigente mediante pruebas reales.
- Registrar evidencia vigente ERR/LEG/DOC y pendientes por requisito. Un PASS textual de prompt-review no certifica código, despliegue ni aceptación funcional.

## ENTREGABLE FINAL

**Entrega.** Por cada endpoint descomponer tareas de contrato, caso de uso/persistencia, frontera HTTP/DI y prueba observable según las dependencias reales. Identificar área, origen de requisito, complejidad y verificación primaria por tarea; no una casilla genérica «implementar todas las APIs». Entregar commits por repo, archivos, compatibilidad, pruebas/comandos/resultados, límites y estado de provisionamiento. No publicar, mergear, cambiar visibilidad o ejecutar escrituras reales automáticamente.

## Propietario de cada responsabilidad

- Prompt 01: contratos compartidos, capacidades/políticas, resolución de actor/ámbito, unidad transaccional, auditoría/idempotencia y las ocho consultas. Diseña/entrega SQL manual incremental.
- Prompt 02: seis operaciones de perfil/usuario–perfil que consumen esos servicios; agrega solo componentes específicos de sus casos de uso.
- BE-04: dos operaciones permiso–perfil que consumen la misma base; no repite bootstrap, DDL, políticas ni infraestructura compartida.
- Cada entrega añade sus pruebas y documentación y ejecuta regresión sobre dependencias. Reutilizar el inventario E2E y el runner existente, no levantar otro sistema de autenticación/pruebas por prompt.
- Usar [QA-01 de la base](../Referencias-Base-RBAC/REFERENCIA-QA-01-PRUEBAS-INTEGRALES.md) como referencia de regresión de persistencia, login/claims y menú dentro de las entregas afectadas. No implica repetir BE-01/02/03 ni dar por aprobadas pruebas no ejecutadas; declarar explícitamente alcance, resultados y pendientes de frontend/otros módulos. OPSXJ-MANAGED-END:opsxj-prompt-a239922380edce7a3e791a65f66d71f1

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-504-rbac-01-base-segura-y-consultas-administ.

## PR Composition Strategy

Strategy: pending

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |