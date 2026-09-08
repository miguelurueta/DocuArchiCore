# Prompt 07 — Pruebas, observabilidad y rollout controlado

## CONTEXTO

El motor nuevo de terminación sustituirá comportamientos divergentes del legado: conectores dinámicos, reglas configurables, atomicidad Workflow/Radicación, finalización, eventos/outbox e idempotencia. Un despliegue incorrecto puede dejar tareas bloqueadas, estados inconsistentes o efectos externos duplicados. La habilitación debe ser gradual, demostrable y reversible por alcance funcional, sin ejecutar el motor legado y el nuevo como doble escritura sobre la misma tarea productiva.

Este prompt no añade reglas de negocio ni habilita rutas de producción por sí solo. Construye la evidencia, instrumentación y controles necesarios para que negocio, Workflow, Radicación, DBA y plataforma puedan decidir cada avance.

## RUTAS CANONICAS DEL MULTI-REPO

Si el alcance requiere artefactos de soporte para flags, dry-run, consulta operativa o pruebas, conservar las capas canónicas: `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`, `MiApp.Models/Models/<Dominio>/<Componente>/`, `MiApp.Services/Service/<Dominio>/<Componente>/` y `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`.

Para Workflow/Terminar se materializan como `DocuArchi.Api/Controllers/Workflow/Terminar/`, `MiApp.DTOs/DTOs/Workflow/Terminar/`, `MiApp.Models/Models/Workflow/Terminar/`, `MiApp.Services/Service/Workflow/Terminar/` y `MiApp.Repository/Repositorio/Workflow/Terminar/`. Las pruebas focales permanecen en el proyecto existente, por ejemplo `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/`; no crear proyectos, controllers ni rutas paralelas.

## ROL ESPERADO

Actúa como líder de calidad, plataforma y confiabilidad .NET 10. Completa la estrategia de pruebas automatizadas, observabilidad y feature flags para habilitar el motor por ruta/tenant/grupo/usuario. Inspecciona los mecanismos de pruebas, logging, métricas y configuración existentes antes de crear componentes paralelos o introducir dependencias nuevas.

## OBJETIVO

Proveer evidencia repetible de corrección funcional, atomicidad, seguridad, concurrencia e integración diferida; además de telemetría y controles de rollout que permitan detectar problemas, deshabilitar nuevas transiciones y preservar el diagnóstico.

El resultado debe permitir una secuencia controlada: preview de lectura, dry-run seguro, piloto, habilitación de Radicación bajo atomicidad comprobada, eventos/notificaciones por outbox y retiro por ruta del motor legado.

Las capacidades de reasignación y cierre de Radicación no pueden activarse por los
flags de terminación normal: requieren respectivamente G-06 y G-07, sus contratos
separados y evidencia específica de esta estrategia.

## ALCANCE FUNCIONAL

Implementar o completar, respetando la arquitectura de los Prompts 01–06:

1. Suite automatizada de pruebas unitarias, focales de integración y regresión de transición.
2. Fixtures/constructores de datos que creen tareas, conectores, reglas y topologías de prueba aisladas sin usar datos productivos.
3. Telemetría estructurada, métricas y consultas/tableros operativos para transición y outbox.
4. Feature flags evaluados en servidor y auditables por tenant, ruta, grupo y usuario, con valor seguro por defecto (`Disabled`).
5. Modo `Preview` de solo lectura y `DryRun` que valida la misma decisión sin iniciar escritura, eventos, outbox o notificación.
6. Evidencias versionadas de gates técnicos/funcionales, criterios de avance, reversa y retiro del legado por ruta.

No está autorizado ejecutar cambios de producción, mover rutas, activar flags productivos, borrar el motor legado ni reproducir una transición de producción en ambos motores. Preparar el mecanismo y la evidencia; la activación requiere aprobación operacional explícita.

## RESTRICCIONES CRITICAS

- Usar .NET 10, C#, `async/await` y `CancellationToken` en pruebas que alcancen servicios, worker, repositorios o requests.
- Nunca comparar motores ejecutando dos escrituras sobre la misma tarea productiva. La comparación se hace con preview/dry-run, datos de prueba aislados o replay no mutante previamente autorizado.
- `DryRun` ejecuta la misma resolución de tarea, conector, autorización, reglas y validación de elegibilidad de atomicidad, pero no abre una transacción de escritura ni inserta auditoría, idempotencia, outbox, notificaciones o cambios WF/DA.
- La habilitación de una ruta con Radicación exige evidencia G-01 de una conexión/transacción elegible y rollback real sobre WF y DA. No usar `EventualConsistency` como fallback silencioso.
- Los feature flags se resuelven desde configuración confiable del servidor; el cliente no puede enviar tenant, ruta, grupo, usuario, alias, estado del flag ni modo de consistencia para eludir controles.
- Deshabilitar un flag detiene nuevas transiciones antes de escribir. No revierte transiciones ya confirmadas ni elimina auditoría/outbox; los eventos pendientes se gobiernan por una política explícita y visible.
- No registrar ni exponer SQL, tokens, passwords, connection strings, contenido documental, secretos, request bodies completos o datos personales innecesarios.
- No registrar ni exponer SQL sensible. No introducir una segunda ruta de terminación, mutación directa de tablas desde pruebas de integración de interfaz, mocks que oculten el comportamiento transaccional crítico, ni dependencias del repositorio legado.
- Si se ajusta el límite HTTP existente para exponer Preview, DryRun, estado de flags o consulta operativa, el controller conserva `[ApiController]`, `[Authorize]` y `AppResponses<T>`. **No SQL, no acceso directo a repositorios; delegar a service/use case.**
- No ex.Message crudo hacia frontend. Aplicar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`: los errores presentan `Code`, `UserMessage` y `requestId` seguros, sin stack trace ni detalles de infraestructura.
- Documentar cualquier ajuste del límite HTTP en Swagger/OpenAPI con request/response y códigos HTTP. El cliente no puede habilitar flags, seleccionar alias, alterar alcance ni iniciar cambios productivos.

Para cualquier preview, dry-run o comando bloqueado por rollout, registrar y devolver `WORKFLOW_TRANSITION_FEATURE_DISABLED` con `403`, `UserMessage` y `requestId` sanitizados. La respuesta no revela el valor del flag ni su alcance efectivo (tenant, ruta, grupo o usuario); sólo indica que la operación no está habilitada para el contexto autorizado.

## ESTRATEGIA DE PRUEBAS OBLIGATORIAS

Agregar pruebas unitarias y focales de integración según la convención existente. La suite mínima debe cubrir cambios persistidos, auditoría y efectos secundarios; no sólo códigos HTTP:

1. Tarea inexistente, cerrada, ajena, no asignada o no seleccionable: rechazo sin escritura.
2. Ruta y Flujo: conectores abiertos/restringidos, usuario fuente, grupo/rol/asignación y resolución desde ruta efectiva.
3. Reglas configuradas: respuesta, firma/autorización digital, documento/anexo, expediente, copias, balance y Radicación; configuración ausente o contradictoria.
4. Token/estado obsoleto, doble clic, solicitudes paralelas y concurrencia de workers: una sola transición, sucesora/auditoría/outbox lógicos o conflicto controlado.
5. `AtomicRequired`: fallo inducido entre WF y DA, entre auditoría/idempotencia/outbox y durante cancelación; verificar rollback completo de todas las tablas afectadas.
6. Idempotencia: misma key/mismo comando devuelve resultado original; key repetida con payload diferente y key nueva sobre tarea modificada devuelven conflicto controlado.
7. Finalización única: tarea cerrada, ninguna sucesora activa, estado terminal DA cuando aplique y evento final lógico una sola vez.
8. Veto previo: cero mutaciones y cero outbox; evento posterior fallido: transición confirmada, outbox reintentable y sin reversa WF/DA.
9. Notificación idempotente a través del gateway nuevo, sin clases, tablas ni proveedor de correo legacy.
10. Alias/topología no elegible, permisos insuficientes, feature flag inactivo, Preview, DryRun y mensajes sanitizados.
11. Seguridad de telemetría: los errores y logs no filtran secretos, SQL, contenido documental ni información no autorizada.

Ejecutar `dotnet build` en la solución o proyectos impactados y `dotnet test` para pruebas unit y focales/afectadas. Si se requieren pruebas de integración MySQL, usar entorno aislado/provisionado y declarar precondiciones, limpieza recuperable y datos mínimos. Reportar comandos reales, resultado, número de pruebas y limitaciones reproducibles.

Antes de automatizar el recorrido de interfaz, ejecutar `Tools/e2e-agent` con `e2e:inventory` o registrar una justificacion formal de por qué no aplica. Las pruebas de extremo a extremo sólo usan ambiente y datos autorizados, nunca doble escritura sobre tareas productivas.

## OBSERVABILIDAD OPERATIVA

Instrumentar logs y métricas estructurados por fase/stage: `Preview`, `DryRun`, `Resolve`, `Validate`, `Begin`, `Commit`, `Rollback`, `OutboxPersist`, `OutboxDispatch`, `Retry`, `DeadLetter`, `FlagEvaluate` y `LegacyRetirement`.

Cada evento operativo debe contener, cuando aplique y sin datos sensibles: `requestId`, `transitionId`, `usuarioId`, idempotency key truncada/hash, alias lógico permitido, ruta/conector, fase/stage, `durationMs`, `errorCode`, `metaStatus`, resultado y referencias de auditoría/outbox. Aplicar sanitización antes de persistir o exportar logs.

Definir métricas y alertas al menos para:

- tasas de éxito, rechazo funcional, conflicto, idempotencia recuperada, rollback y atomicidad no disponible;
- duración p50/p95/p99 de resolución y transición;
- outbox pendiente, edad máxima, reintentos, fallidos/dead-letter, deduplicación y compensación;
- uso y rechazo por feature flag, Preview/DryRun, rutas habilitadas y rutas retiradas del legado;
- discrepancias detectadas por validación no mutante, si se aprueba esa comparación.

Proveer tablero o consultas operativas con filtros seguros para transiciones pendientes/fallidas, eventos en retry/dead-letter, flags efectivos, ruta/tenant y correlación. La información operativa no debe permitir ejecutar acciones administrativas destructivas desde el tablero.

Cuando se necesite persistir configuración, auditoría operativa o estados de flag, usar `DapperCrudEngine` y `QueryOptions` para CRUD convencional según el patrón vigente. Consultas de métricas, historial y correlación usan Dapper parametrizado en repositorios especializados; no interpolar entradas de usuario.

## ROLLOUT Y REVERSA

Implementar la máquina de estado de flag y los gates, no una activación automática:

```text
Disabled
  -> Preview (lectura)
  -> DryRun (validación sin escritura)
  -> Pilot (ruta/tenant no crítico, aprobación explícita)
  -> AtomicRequiredEnabled (Radicación con G-01 y G-04 aprobados)
  -> EventsAndNotificationsEnabled (outbox saludable)
  -> LegacyRetiredByRoute (retiro aprobado y auditable)
```

Cada cambio de estado debe registrar quién aprobó, cuándo, alcance, versión desplegada, evidencia de pruebas, gates y motivo. Una reversa lleva el alcance a `Disabled` para nuevas solicitudes; conserva auditoría y no reprocesa/degrada transiciones confirmadas. Debe existir una guía operativa para resolver outbox pendiente y tickets de usuarios sin reactivar el motor legado sobre una tarea ya procesada por el nuevo.

Criterios mínimos para avanzar:

- `Preview` → `DryRun`: conectores/reglas inventariados y respuesta autorizada validada.
- `DryRun` → `Pilot`: build/pruebas verdes, observabilidad disponible y aprobación funcional.
- `Pilot` → `AtomicRequiredEnabled`: G-01/G-04, evidencia DBA, pruebas de rollback y soporte operativo aprobados.
- `AtomicRequiredEnabled` → `EventsAndNotificationsEnabled`: outbox, reintento, deduplicación y gateway de notificación nuevos verificados.
- `EventsAndNotificationsEnabled` → `LegacyRetiredByRoute`: período de estabilidad, métricas dentro de umbrales, pendientes resueltos y aprobación de negocio/plataforma.

## DOCUMENTACION TECNICA

Antes de documentar, ubicar documentación existente de Workflow/Terminar y actualizar documentación existente sobre pruebas, observabilidad, rollout o feature flags; si no se encuentra, solicitar ruta al usuario antes de crear documentación paralela. Mantener la documentación en `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`; para este cambio, `Docs/Workflow/Terminar/Core/SCRUM-377-motor-transaccion-atomica-terminar-tarea/`.

Incluir o actualizar `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `03-Funciones.md`, `04-Contratos.md`, `05-Pruebas.md`, `06-Observabilidad.md` y `09-Riesgos-Y-Compatibilidad.md`. Para cualquier ajuste del límite HTTP, agregar `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md` y diagramas `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`.

`03-Funciones.md` debe describir parámetros, retorno, errores, autorización y efectos de cada función pública de flags, dry-run, consulta operativa y dispatcher. `05-Pruebas.md` registra casos, entornos, datos, comandos, resultados y evidencia G-01/G-04. `06-Observabilidad.md` documenta campos de telemetría, métricas, alertas, tableros, umbrales y runbooks de reversa.

## CRITERIOS DE ACEPTACION

- Las pruebas automatizadas cubren las rutas normales, Radicación, finalización, veto, outbox, idempotencia, concurrencia y fallos con aserciones de estado persistido.
- Ninguna estrategia de prueba o rollout ejecuta ambos motores con escritura sobre la misma tarea productiva.
- `Preview` y `DryRun` no mutan WF, DA, auditoría, idempotencia, outbox ni notificaciones.
- Las rutas con Radicación sólo se habilitan tras evidencia de atomicidad, rollback y aprobación de gates.
- Los feature flags son seguros por defecto, evaluados en servidor, auditables, reversibles y no manipulables por cliente.
- Logs, métricas y tableros contienen correlación y campos operativos suficientes, sin secretos ni contenido sensible.
- La reversa detiene nuevas transiciones del nuevo motor y preserva evidencia/operación de transiciones ya confirmadas.
- `dotnet build`, pruebas unit/focales, documentación técnica y runbooks quedan actualizados y verificables.

## ENTREGABLE FINAL

Entregar:

1. Archivos creados/modificados y responsabilidad de cada uno.
2. Matriz de pruebas con cobertura, entorno, datos, precondiciones y resultado esperado.
3. Evidencia de `dotnet build` y `dotnet test`, incluidas limitaciones reproducibles.
4. Catálogo de métricas/logs/alertas, ejemplo sanitizado de correlación y acceso al tablero/consulta operativa.
5. Matriz de flags/gates con alcance, aprobadores, criterios de avance/reversa y runbook.
6. Riesgos residuales, dependencias de DBA/negocio/plataforma y enlaces a documentación actualizada.
