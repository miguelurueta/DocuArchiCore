# Reglas comunes del plan RBAC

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
- Usar [QA-01 de la base](../Referencias-Base-RBAC/REFERENCIA-QA-01-PRUEBAS-INTEGRALES.md) como referencia de regresión de persistencia, login/claims y menú dentro de las entregas afectadas. No implica repetir BE-01/02/03 ni dar por aprobadas pruebas no ejecutadas; declarar explícitamente alcance, resultados y pendientes de frontend/otros módulos.
