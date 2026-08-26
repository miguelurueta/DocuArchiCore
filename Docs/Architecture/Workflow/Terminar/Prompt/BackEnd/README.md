# Prompts de implementación — Backend de terminación Workflow

Estos prompts implementan el motor nuevo de forma incremental. Deben ejecutarse en orden y dentro de un cambio OpenSpec dedicado; no son autorización para copiar código legacy.

## Documentos obligatorios

- [Exploración arquitectónica](../../Exploracion/exploracion-terminar-tarea-workflow.md)
- [Modelo de requerimientos y decisiones](../../Exploracion/modelo-requerimientos-decision-terminar-tarea-workflow.md)

## Gates antes de escribir en producción

| Gate | Decisión/requisito |
|---|---|
| G-01 | D-01: `AtomicRequired` probado o política alternativa aprobada por ruta. |
| G-02 | D-02/D-04/D-07: cada evento dinámico está clasificado y aprobado. |
| G-03 | D-03: conectores `Final` y estado DA terminal identificados. |
| G-04 | D-05: contrato de idempotencia y concurrencia aprobado. |
| G-05 | D-08: contrato del nuevo Servicio de Notificaciones aprobado. |

La ausencia de un gate no bloquea la implementación de lectura, contratos o pruebas. Sí bloquea la activación de escritura para la ruta afectada.

## Orden de ejecución

1. [00 — Política de terminación de Radicación](00-politica-terminacion-radicacion.md)
2. [01 — Contratos y preview](01-contratos-y-preview.md)
3. [02 — Conectores y reglas](02-conectores-y-reglas.md)
4. [03 — Transición atómica](03-transicion-atomica.md)
5. [04 — Eventos y extensibilidad](04-eventos-y-extensibilidad.md)
6. [05 — Finalización, idempotencia y auditoría](05-finalizacion-idempotencia-y-auditoria.md)
7. [06 — Notificaciones y outbox](06-notificaciones-y-outbox.md)
8. [07 — Pruebas, rollout y observabilidad](07-pruebas-rollout-y-observabilidad.md)

## Reglas transversales para todos los prompts

- Usar .NET 10, capas existentes y SQL parametrizado mediante Dapper.
- El cliente no aporta alias, usuario, actividad destino, ruta ni conexión; esos valores se resuelven en backend.
- No usar `Page`, `Session`, clases WebForms, SQL concatenado ni repositorios legacy.
- No ejecutar el motor legacy y el nuevo sobre la misma tarea productiva.
- Conservar `requestId`, idempotency key y códigos de error sanitizados.
- Añadir pruebas proporcionales al cambio y documentar evidencia de ejecución.
- Si una decisión funcional o de seguridad está pendiente, detener solo la parte bloqueada y reportar el gate exacto.

## Vista arquitectónica de la serie

La serie construye el motor de terminación por cortes verticales y dependientes: primero entiende y valida la transición; luego la ejecuta de forma atómica; finalmente agrega extensibilidad, finalización, notificaciones y operación controlada. Los prompts no autorizan copiar código legacy ni ejecutar ambos motores con escritura sobre una misma tarea productiva.

| Prompt | Implementa | Objetivo | Alcance principal |
|---|---|---|---|
| [00](00-politica-terminacion-radicacion.md) | Política de terminación de Radicación | Indicar al front la acción autorizada por tipo de trámite | Modo gestionado, selección de conectores o cierre de Radicación, sin escritura. |
| [01](01-contratos-y-preview.md) | Preview de transiciones | Conocer lo permitido antes de escribir | Lectura de tarea, ruta efectiva, conectores, requisitos y permisos. |
| [02](02-conectores-y-reglas.md) | Resolver de conectores y reglas | Unificar Ruta y Flujo dinámicos | Configuración, precedencia, reglas tipadas y validación sin efectos. |
| [03](03-transicion-atomica.md) | Transición atómica WF/DA | Terminar una transición normal sin estados parciales | Cierre, sucesora, DA, concurrencia e idempotencia transaccionales. |
| [04](04-eventos-y-extensibilidad.md) | Eventos seguros y outbox | Reemplazar scripts runtime legacy | Veto previo, handlers aprobados, outbox, worker y reintentos. |
| [05](05-finalizacion-idempotencia-y-auditoria.md) | Finalización, auditoría e idempotencia | Finalizar sin sucesora ni doble ejecución | Conector final, evidencia inmutable y evento final lógico. |
| [06](06-notificaciones-y-outbox.md) | Notificaciones desacopladas | Integrar el nuevo servicio de notificaciones | Intenciones por outbox e `INotificationGateway`; sin correo legacy. |
| [07](07-pruebas-rollout-y-observabilidad.md) | Calidad y despliegue seguro | Habilitar el motor de forma controlada | Regresión, métricas, flags, dry-run, reversa y retiro por ruta. |

### 00 — Política de terminación de Radicación

Resuelve la política de interfaz desde configuración confiable del tipo de trámite, plantilla y registro de Radicación:

- "util_tipo_modulo_envio = 2" y "requiere_respuesta = 1" devuelve "WorkflowManagedDestination": enviar a gestión con destino resuelto por servidor y confirmación.
- "util_tipo_modulo_envio = 2" y "requiere_respuesta != 1" devuelve "WorkflowConnectorSelection": el frontend consulta el preview del Prompt 01 y presenta los conectores dinámicos con "AppTable".
- "util_tipo_modulo_envio = 3" devuelve "CloseRadication": una operación de Radicación separada, no una transición Workflow.

El frontend no consulta tablas ni replica condiciones legacy; sólo representa la política autorizada. Este prompt es de lectura y no completa tareas ni cierra radicados. El envío a gestión no se clasifica como "Automatico": sigue siendo una terminación Workflow iniciada y confirmada por una persona, con destino controlado por el servidor.

### 01 — Contratos y preview

Implementa el primer corte seguro y de sólo lectura:

- Expone `GET /api/workflow/tareas/{idTarea}/transiciones`.
- Lee la tarea activa y resuelve la ruta efectiva, no la ruta inferida por tipo documental.
- Devuelve conectores permitidos, `ConnectorSource` (`Ruta`/`Flujo`), destino y requisitos declarativos. La operación (`Normal`, `Automatico`, `Final` o `Reasignacion`) se solicita explícitamente y se valida mediante su resolver; no se infiere automáticamente desde la tabla del conector.
- Aplica autorización con contexto y claims confiables en backend.

No cierra tareas, no actualiza DA, no ejecuta scripts, no inserta outbox ni envía correo. Es la base contractual para que el front no invente transiciones y para que los comandos posteriores validen el conector contra la tarea activa.

### 02 — Conectores y reglas configurables

Implementa el núcleo de decisión funcional:

- Lee conectores por Ruta desde `actividades_disponibles_envio`.
- Lee conectores por Flujo desde `wf_registro_conectores_actividades_envio_flujo_trabajo`.
- Unifica fuentes, elimina duplicados de forma determinista y documenta su precedencia.
- Modela `ConnectorRuleSet` para respuesta, anexos, firma, autorización, expediente, copias, balance y reglas de Radicación.
- Devuelve violaciones estructuradas sin efectos de escritura.

El cliente sólo propone `idConector`; ruta, actividad, destino, grupo, permiso y requisitos se recalculan exclusivamente en servidor.

### 03 — Transición atómica WF y DA

Implementa la escritura para conectores `Normal`:

- Cierra la tarea activa mediante estado/token esperado.
- Crea una única tarea sucesora.
- Actualiza Radicación cuando la configuración efectiva lo ordena.
- Persiste auditoría e idempotencia dentro de la misma unidad de trabajo.
- Rechaza antes de escribir cuando WF y DA no puedan compartir una conexión/transacción elegible.
- Protege contra doble clic, concurrencia y reintentos mediante `Idempotency-Key`.

En `AtomicRequired`, Workflow, DA, auditoría e idempotencia se confirman juntos o hacen rollback juntos. Los conectores finales, automáticos y de reasignación se difieren: no deben cerrar una tarea accidentalmente en este corte.

### 04 — Eventos y extensibilidad segura

Sustituye los scripts legacy por contratos gobernados:

- `BeforeTransition`: validación pura y determinista que puede vetar sin efectos externos.
- `AfterTransition`: intención persistida en outbox y ejecutada después del commit.
- `CompensableIntegration`: integración crítica idempotente con compensación explícita.
- Catálogo versionado de eventos/handlers, con aprobación, capacidades y feature flags.
- Dispatcher/worker con lease, deduplicación, reintentos y dead-letter.

No permite `VBCodeProvider`, CodeDom, `Session`, cadenas de conexión expuestas ni código arbitrario dentro de `DocuArchi.Api`. Un error posterior no revierte una transición ya confirmada; queda reintentable y visible en el outbox.

### 05 — Finalización, idempotencia y auditoría

Implementa la semántica explícita de `TransitionKind.Final`:

- El final es una propiedad del conector, nunca la ausencia de destino.
- Cierra una tarea activa y no crea sucesora activa.
- Marca la instancia/ruta y el estado terminal de DA conforme a D-03.
- Ejecuta `BeforeFinalization` como veto puro e inserta `AfterFinalization` en outbox.
- Persiste auditoría append-only e idempotencia junto con la transición.

Una misma solicitud reintentada devuelve su resultado original, y una solicitud concurrente no duplica el cierre, auditoría ni evento final. La reapertura es un caso administrativo separado; no es una transición inversa ordinaria.

### 06 — Notificaciones desacopladas y outbox

Implementa la frontera con el nuevo servicio de notificaciones:

```text
Transición confirmada
  -> Outbox
  -> Dispatcher
  -> INotificationGateway
  -> Nuevo Servicio de Notificaciones
```

Workflow decide si una transición requiere notificación y publica una intención tipada: transición, conector, evento, destino lógico, `templateKey`, prioridad e idempotency key. El servicio de notificaciones es dueño del proveedor, SMTP, secretos, plantillas, destinatarios finales, reintentos y estado de entrega.

Workflow no puede reutilizar repositorios, tablas, clases, proveedores ni secretos del correo legacy. El fallo de una notificación ordinaria no revierte Workflow/DA; se reintenta de forma idempotente.

### 07 — Pruebas, rollout y observabilidad

Convierte el motor en una capacidad operable:

- Pruebas de permisos, reglas, conectores, concurrencia, rollback WF/DA, finalización, veto, outbox e idempotencia.
- `Preview` de sólo lectura y `DryRun` que valida sin modificar WF, DA, auditoría, idempotencia, outbox ni notificaciones.
- Telemetría con `requestId`, `transitionId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus`.
- Métricas de éxito, conflicto, rollback, atomicidad no disponible, outbox pendiente/fallido e idempotencia.
- Feature flags seguros por tenant, ruta, grupo y usuario, evaluados en servidor y reversibles.

El rollout sigue la secuencia:

```text
Disabled
  -> Preview
  -> DryRun
  -> Pilot
  -> AtomicRequiredEnabled
  -> EventsAndNotificationsEnabled
  -> LegacyRetiredByRoute
```

La reversa detiene nuevas transiciones del motor nuevo para el alcance afectado, sin revertir ni reprocesar transiciones confirmadas.

## Dependencias críticas entre prompts

```text
00 Política Radicación
  -> 01 Preview
    -> 02 Resolver y reglas
      -> 03 Transición Normal atómica
        -> 04 Eventos y outbox genérico
          -> 05 Finalización
          -> 06 Notificaciones mediante gateway
            -> 07 Evidencia, rollout y retiro por ruta
```

- Los Prompts 01 y 02 pueden avanzar sin habilitar escritura productiva.
- El Prompt 00 es el adaptador de Radicación: decide qué experiencia puede representar el consumidor sin filtrar configuración ni contaminar el núcleo reusable de Workflow.
- El Prompt 03 requiere G-01 y G-04 para habilitar una transición normal con escritura.
- El Prompt 04 modifica la transición para insertar la intención de outbox en la misma transacción; el dispatcher opera después del commit.
- El Prompt 05 depende de que D-03 defina qué representa el final y cuál es el estado DA terminal.
- El Prompt 06 depende de D-08 y sólo consume el puerto `INotificationGateway` del servicio nuevo.
- El Prompt 07 no habilita producción automáticamente: exige gates, aprobación y evidencia operacional por cada alcance.

## Observación de consistencia de gates

El README define G-04 como la aprobación de D-05 (idempotencia y concurrencia). En el Prompt 03, toda referencia a G-04 debe entenderse con ese significado. La política de atomicidad/conexión compartida pertenece a D-01 y G-01. Mantener esta nomenclatura evita habilitar escritura por una decisión de gate equivocada.
