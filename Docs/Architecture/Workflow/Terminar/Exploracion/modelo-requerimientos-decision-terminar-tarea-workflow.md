# Modelo de requerimientos y decisiones — Terminación de tareas Workflow

| Campo | Valor |
|---|---|
| Identificador | `ARQ-WF-TERM-REQ-001` |
| Estado | Propuesta para decisión |
| Fecha | 2026-08-14 |
| Patrocinador | Por asignar |
| Responsables de decisión | Negocio Radicación, líder Workflow, Arquitectura, DBA y Seguridad |
| Documento base | [Exploración arquitectónica](exploracion-terminar-tarea-workflow.md) |
| Alcance técnico | Multi-repo: API, DTOs, Models, Repository, Services, Web y pruebas |

## 1. Propósito

Definir los requisitos y decisiones necesarias para implementar un único motor que termine tareas Workflow, preserve las reglas configurables de Ruta y Flujo, y trate Radicación como una política del mismo motor.

Este documento permite tomar decisiones antes de habilitar escrituras. No autoriza la copia de los métodos legacy `Terminar_Tarea_Workflow` ni `Terminar_Tarea_Workflow_Bacth`.

## 2. Problema y objetivo

El legado mantiene dos motores divergentes. Ambos cierran una tarea y pueden crear una sucesora, pero difieren en eventos, reglas de Radicación, manejo de errores y orden de persistencia. Batch confirma Workflow y después actualiza Radicación con otra conexión, por lo que puede dejar datos inconsistentes.

El objetivo es ofrecer una terminación única, auditable, idempotente y segura:

```text
Solicitud autenticada
  -> tarea activa y ruta efectiva
  -> conector permitido y reglas configuradas
  -> validación/evento previo
  -> transición atómica WF + DA, cuando aplique
  -> auditoría e idempotencia
  -> evento posterior o integración controlada
```

### 2.1 Resultados esperados

- Un motor de escritura, no dos variantes por módulo.
- Conectores dinámicos resueltos en backend desde la tarea activa.
- Reglas de negocio configurables sin decisiones de seguridad en frontend.
- Ninguna transición parcial en rutas con atomicidad obligatoria.
- Integraciones externas trazables, reintentables y sin ejecutar código arbitrario en la API.
- Finalización explícita y no dependiente de convenciones implícitas.

### 2.2 Fuera de alcance

- Rediseñar el diagramador de rutas o la administración completa de Workflow.
- Migrar todos los scripts legacy sin clasificación funcional y de seguridad.
- Cambiar la estructura física de todas las bases de datos antes de demostrar la transacción requerida.
- Habilitar una transición productiva antes de aprobar las decisiones de la sección 7.

## 3. Alcance funcional

El motor cubre dos clases de transición:

| Clase | Fuente de destinos | Criterio de aplicación |
|---|---|---|
| Ruta | `actividades_disponibles_envio` | La tarea no tiene flujo de trabajo asociado. |
| Flujo | `wf_registro_conectores_actividades_envio_flujo_trabajo` | La tarea tiene `FLUJO_TRABAJO_WF` asociado. |

Las reglas de conectores incluyen, según configuración: autorización, autorización con firma digital, firma documental, relación documental, copia a expediente/estructura, asignación de expediente, balance de carga, correo y validaciones específicas de Radicación.

## 4. Principios de solución

1. **Una tarea activa es la fuente de verdad.** Ruta, actividad, conector y autorización se resuelven en servidor.
2. **Un conector es una configuración de dominio.** El cliente solo puede solicitar un identificador ya permitido.
3. **La configuración define reglas; el motor define orden, transacción, seguridad y auditoría.**
4. **Radicación no es otro motor.** Es una política de transición que incorpora escrituras y validaciones adicionales.
5. **La consistencia se elige explícitamente.** No existe degradación automática de atomicidad a dos commits.
6. **Las integraciones externas no se confunden con transacciones de base de datos.**
7. **La reejecución es segura.** Toda terminación tiene idempotencia y control de concurrencia.
8. **Las acciones administrativas son distintas de las operaciones ordinarias.** Reabrir, reparar o compensar requiere permisos y auditoría propios.

## 5. Roles y responsabilidades

| Rol | Responsabilidad de decisión |
|---|---|
| Negocio Radicación | Define estados DA, reglas documentales, finalización y tolerancia a asincronía. |
| Líder Workflow | Define conectores, actividades finales, reglas de Ruta/Flujo y asignación. |
| Arquitectura | Define motor único, contratos, aislamiento de eventos, idempotencia y consistencia. |
| DBA | Confirma topología, permisos cruzados, motores de tabla, rollback y operaciones por tenant. |
| Seguridad | Aprueba ejecución dinámica, permisos mínimos, secretos, auditoría y límites del worker. |
| Equipo API/Servicios | Implementa contratos aprobados, pruebas y feature flags. |
| QA | Mantiene fixtures, regresión, pruebas concurrentes y evidencia de aceptación. |

## 6. Requisitos

### 6.1 Requisitos funcionales

| ID | Requisito | Prioridad | Criterio de aceptación resumido |
|---|---|---|---|
| FR-001 | El sistema deberá resolver la tarea activa desde `idTarea` y los claims autenticados. | Crítica | No se termina una tarea inexistente, cerrada, no asignada o perteneciente a otro usuario. |
| FR-002 | El sistema deberá derivar ruta, actividad y tipo de decisión efectivos desde la tarea. | Crítica | No se usa la ruta por defecto del tipo documental ni datos de frontend como fuente de verdad. |
| FR-003 | El sistema deberá resolver los conectores dinámicos de Ruta o Flujo según la tarea. | Crítica | Solo se acepta un conector habilitado para usuario, grupo, actividad, ruta y flujo efectivos. |
| FR-004 | El sistema deberá validar las reglas activas del conector antes de persistir. | Crítica | Autorizaciones, firmas, documentos, expediente, copias y balance bloquean según configuración. |
| FR-005 | El sistema deberá soportar destinos de usuario, grupo, usuario responsable y usuario radicador. | Alta | El destino se resuelve en backend sin aceptar un usuario destino arbitrario del cliente. |
| FR-006 | El sistema deberá cerrar el estado activo y crear la sucesión que corresponda. | Crítica | Un conector normal produce un único sucesor válido; no deja dos tareas activas equivalentes. |
| FR-007 | El sistema deberá actualizar Radicación cuando la política de la transición lo requiera. | Crítica | El estado DA objetivo es parametrizado por configuración y queda auditado. |
| FR-008 | El sistema deberá tratar un conector final como una transición explícita. | Crítica | Cierra la tarea y no crea una sucesora activa; registra finalización una sola vez. |
| FR-009 | El sistema deberá registrar auditoría de solicitud, validación, transición y resultado. | Crítica | Se conserva usuario, aliases, tarea, conector, estado previo/posterior, correlación y fecha. |
| FR-010 | El sistema deberá ser idempotente ante reintentos. | Crítica | Misma clave devuelve el resultado original; clave nueva sobre tarea ya cambiada genera conflicto. |
| FR-011 | El sistema deberá exponer una previsualización sin escritura. | Alta | Devuelve destinos y requisitos aplicables sin modificar Workflow ni Radicación. |
| FR-012 | El sistema deberá mantener las integraciones de correo y servicios según política de evento aprobada. | Alta | Las integraciones quedan en outbox o compensación; no se pierden silenciosamente. |
| FR-013 | El sistema deberá exponer mensajes funcionales y códigos de error estables. | Alta | Los errores de negocio no exponen SQL, secretos, stack trace ni rutas internas. |
| FR-014 | El sistema deberá permitir habilitación gradual por ruta, grupo, usuario o tenant. | Alta | Un feature flag puede activar preview y escritura de forma independiente. |
| FR-015 | El sistema deberá permitir reparación administrativa controlada. | Media | Las inconsistencias, reaperturas o compensaciones quedan separadas de la terminación ordinaria. |
| FR-016 | El sistema deberá clasificar todo evento configurable antes de habilitarlo. | Crítica | Cada evento se registra como validación, integración diferida, integración compensable, regla, handler o plugin aprobado. |
| FR-017 | El sistema deberá solicitar notificaciones mediante el nuevo Servicio de Notificaciones. | Alta | Workflow publica una intención idempotente vía outbox/gateway sin usar repositorios, clases ni tablas legacy de correo. |

### 6.2 Requisitos no funcionales

| ID | Requisito | Prioridad | Criterio de aceptación resumido |
|---|---|---|---|
| NFR-001 | Consistencia | Crítica | En `AtomicRequired`, un fallo deja WF y DA sin cambio persistido. |
| NFR-002 | Concurrencia | Crítica | Dos solicitudes simultáneas no pueden terminar una tarea más de una vez. |
| NFR-003 | Seguridad de aliases | Crítica | Alias, usuario y permisos provienen de claims/backend; el body no puede sustituirlos. |
| NFR-004 | Seguridad de eventos | Crítica | Un script no obtiene cadena de conexión, acceso ilimitado a archivos/red ni privilegios del proceso API. |
| NFR-005 | Trazabilidad | Crítica | Cada resultado tiene `requestId`, clave idempotente y referencia de auditoría. |
| NFR-006 | Observabilidad | Alta | Se emiten logs y métricas de transición, rechazo, conflicto, outbox y compensación. |
| NFR-007 | Disponibilidad | Alta | El fallo de una integración posterior no bloquea consultas ni produce reintentos duplicados de escritura. |
| NFR-008 | Rendimiento | Alta | Las validaciones y la transacción no dependen de llamadas externas lentas. Los límites medibles se acordarán por ambiente. |
| NFR-009 | Compatibilidad | Alta | El rollout permite convivir con legado por ruta sin ejecutar ambos motores sobre la misma tarea. |
| NFR-010 | Protección de secretos | Crítica | Credenciales solo se obtienen de configuración segura; nunca viajan al cliente, auditoría ni script. |
| NFR-011 | Aislamiento de extensiones | Crítica | Código programable no se ejecuta dentro de `DocuArchi.Api`, no recibe `HttpContext`, `Session` ni conexión, y se somete a límites de proceso, red, tiempo y recursos. |
| NFR-012 | Desacoplamiento de notificaciones | Crítica | Workflow no administra SMTP/proveedor/secretos ni consulta configuración legacy; solo depende de un gateway contractual al servicio nuevo. |

## 7. Decisiones obligatorias

Cada decisión debe ser aprobada por los roles indicados, tener evidencia y quedar con fecha. Las recomendaciones no sustituyen la aprobación funcional.

### D-01 — Consistencia entre Workflow y Radicación

| Campo | Definición |
|---|---|
| Pregunta | ¿La transición debe revertir WF y DA juntos si falla cualquier escritura? |
| Alternativas | `AtomicRequired`, `EventualConsistency`, política mixta por ruta/conector. |
| Recomendación | `AtomicRequired` predeterminado para Radicación. |
| Decisor | Negocio Radicación + Arquitectura + DBA. |
| Evidencia requerida | Prueba en ambiente no productivo de una única conexión MySQL, tablas InnoDB, permisos cruzados y rollback de ambas bases. |
| Consecuencia si no se aprueba | No se habilita escritura productiva para rutas que modifican WF y DA. |

**Criterio de prueba:** iniciar una transacción única, cambiar una fila WF y una DA, forzar un error antes de commit y comprobar que ninguna modificación permanece.

### D-02 — Semántica de `TERMINARACTIVIDAD`

| Campo | Definición |
|---|---|
| Pregunta | ¿Qué eventos bloquean antes de la transición y cuáles se ejecutan después? |
| Alternativas | Validación previa, integración diferida por outbox, integración compensable. |
| Recomendación | `BeforeTransition` para validaciones sin efectos externos; `AfterTransition` por outbox como opción predeterminada. |
| Decisor | Líder Workflow + Negocio dueño del servicio + Arquitectura + Seguridad. |
| Evidencia requerida | Inventario de scripts, dueño funcional, sistema llamado, idempotencia, timeout y posibilidad de compensación. |
| Consecuencia si no se aprueba | El script no se ejecuta en el motor nuevo; la ruta queda detrás de feature flag. |

**Regla:** ningún evento externo puede prometer rollback total sin un contrato de compensación idempotente del sistema tercero.

### D-03 — Finalización de proceso

| Campo | Definición |
|---|---|
| Pregunta | ¿Cómo se identifica una tarea final y qué efecto produce? |
| Alternativas | Inferir por ausencia de destino, actividad final, flujo cerrado o conector marcado `Final`. |
| Recomendación | Propiedad explícita del conector: `TransitionKind = Final`. |
| Decisor | Líder Workflow + Negocio Radicación. |
| Evidencia requerida | Inventario de conectores finales y estado DA esperado por ruta. |
| Consecuencia si no se aprueba | No se habilitan conectores terminales en el motor nuevo. |

**Regla recomendada:** un final no crea tarea activa sucesora; persiste auditoría, resultado terminal y actualizaciones DA dentro de la misma transacción. `AfterFinalization` se emite una sola vez después de commit.

### D-04 — Ejecución dinámica de eventos

| Campo | Definición |
|---|---|
| Pregunta | ¿Cómo se conserva adaptabilidad sin compilar código arbitrario dentro de la API? |
| Alternativas | Scripts aislados y versionados, catálogo de handlers configurables, integración HTTP declarativa. |
| Recomendación | Worker aislado con contrato limitado; preferir handlers/integraciones declarativas para casos nuevos. |
| Decisor | Arquitectura + Seguridad + dueños de integraciones. |
| Evidencia requerida | Modelo de permisos, referencias permitidas, timeout, auditoría, aprobación y política de secretos. |
| Consecuencia si no se aprueba | No se migra la ejecución dinámica; se mantiene solo preview o se crea adaptador temporal aislado. |

**Decisión de seguridad obligatoria:** no se portará el patrón de `VBCodeProvider`/CodeDom que compila código de `SCRIPT_ACTIVIDADES` al momento de ejecutar una tarea. Un evento se implementa primero como regla declarativa, servicio tipado o handler de integración. El plugin programable es la excepción y debe ejecutarse fuera del proceso API, con versión, hash, autor, aprobación, timeout, capacidades mínimas y contexto DTO limitado.

### D-07 — Compatibilidad y retiro de scripts legacy

| Campo | Definición |
|---|---|
| Pregunta | ¿Qué scripts legacy se requieren temporalmente y cuál es su destino definitivo? |
| Alternativas | Retirar, convertir en regla, convertir en handler/outbox, convertir en plugin aislado o mantener adaptador temporal. |
| Recomendación | Inventario y clasificación obligatoria; prohibir nuevos scripts VB en BD. |
| Decisor | Negocio dueño del script + Workflow + Arquitectura + Seguridad. |
| Evidencia requerida | Dueño, rutas afectadas, efectos externos, pruebas, plan de retiro y fecha objetivo. |
| Consecuencia si no se aprueba | El script no se habilita en el motor nuevo. |

### D-08 — Servicio de notificaciones

| Campo | Definición |
|---|---|
| Pregunta | ¿Quién administra configuración, entrega y reintentos de correos de notificación? |
| Alternativas | Reutilizar repositorio legacy, integrar el nuevo servicio por gateway, o duplicar SMTP en Workflow. |
| Recomendación | Integrar exclusivamente el nuevo Servicio de Notificaciones mediante `INotificationGateway` y outbox. |
| Decisor | Arquitectura + dueño del Servicio de Notificaciones + Seguridad + Negocio Workflow. |
| Evidencia requerida | Contrato de comando, reglas de destinatarios, `templateKey`, idempotencia, reintentos, observabilidad y propiedad de secretos. |
| Consecuencia si no se aprueba | Workflow no envía correo directamente ni adopta el repositorio legacy. |

**Regla:** Workflow es dueño de la intención funcional de notificar; el Servicio de Notificaciones es dueño de proveedores, secretos, plantillas, variables permitidas, configuración técnica, entrega, reintentos y cola de errores.

### D-05 — Idempotencia y respuesta HTTP

| Campo | Definición |
|---|---|
| Pregunta | ¿Cómo se comportan doble clic, reintentos de red y concurrencia? |
| Alternativas | Sin idempotencia, clave por solicitud, clave por tarea/usuario/comando. |
| Recomendación | `idempotencyKey` única con hash del comando, usuario, alias y tarea dentro de la transacción. |
| Decisor | Arquitectura + API + QA. |
| Evidencia requerida | Pruebas paralelas y contrato de respuesta. |
| Consecuencia si no se aprueba | Riesgo de doble sucesor y doble integración; no habilitar escritura. |

### D-06 — Reapertura y reparación

| Campo | Definición |
|---|---|
| Pregunta | ¿Un final puede reabrirse y cómo se corrige una inconsistencia excepcional? |
| Alternativas | Irreversible, reapertura administrativa, compensación automática limitada. |
| Recomendación | Reapertura administrativa separada, con permisos especiales, motivo y auditoría. |
| Decisor | Negocio Radicación + Auditoría + Seguridad. |
| Evidencia requerida | Política de retención, trazabilidad y usuarios autorizados. |

## 8. Contratos de interacción propuestos

### 8.1 Previsualización

```text
GET /api/workflow/tareas/{idTarea}/transiciones
```

Debe devolver tarea efectiva, ruta, actividad, destinos permitidos, reglas aplicables, token de versión y bloqueos. Nunca escribe datos ni ejecuta integraciones.

### 8.2 Terminación

```text
POST /api/workflow/tareas/{idTarea}/terminar

Body mínimo:
  idConector
  tokenVersion o estadoEsperado
  idempotencyKey
  respuesta/metadatos autorizados
```

El body no incluye alias, usuario autenticado, ruta, actividad destino ni conexión. Estos valores se resuelven en backend.

### 8.3 Respuesta de resultado

El resultado debe informar, sin revelar detalles sensibles:

- `requestId` y referencia de auditoría;
- estado previo y estado resultante;
- tarea sucesora, cuando exista;
- indicador de finalización;
- estado de actualización de Radicación;
- estado de integración posterior (`none`, `pending`, `completed`, `failed`);
- mensajes funcionales, advertencias y errores normalizados.

## 9. Modelo de datos y auditoría mínimos

Se requiere una entidad de comando/transición idempotente, independiente de las tablas legacy de estado.

| Campo | Uso |
|---|---|
| Identificador de transición | Referencia única de auditoría. |
| `idTarea` e identificador del estado origen | Concurrencia y trazabilidad. |
| Ruta, actividad y conector efectivos | Evidencia de la decisión. |
| Usuario y aliases efectivos | Autoría y aislamiento por tenant. |
| Clave idempotente + hash del comando | Reintentos seguros. |
| Modo de consistencia | `AtomicRequired`, `EventualConsistency` o saga aprobada. |
| Resultado | Éxito, bloqueo, conflicto, error técnico o reparación pendiente. |
| Estado DA y tarea sucesora | Efectos persistidos. |
| Eventos/outbox | Estado, intentos, próxima ejecución y último error sanitizado. |
| Fechas y correlación | Diagnóstico y auditoría. |

## 10. Matriz de escenarios de aceptación

| ID | Escenario | Resultado obligatorio |
|---|---|---|
| AT-001 | Usuario intenta terminar tarea de otro usuario | Rechazo de autorización; cero mutaciones. |
| AT-002 | Conector no pertenece a actividad/ruta efectiva | Rechazo de validación; cero mutaciones. |
| AT-003 | Regla de firma/autorización/documento incumplida | Rechazo funcional; cero mutaciones. |
| AT-004 | Dos solicitudes paralelas con claves distintas | Una transición exitosa; la otra conflicto; una sola sucesora. |
| AT-005 | Reintento con misma clave | Mismo resultado y referencia; no duplica estados ni integraciones. |
| AT-006 | Falla escritura DA en `AtomicRequired` | Rollback de WF, DA, auditoría e idempotencia confirmada. |
| AT-007 | Evento previo rechaza | Cero mutaciones y ningún evento posterior. |
| AT-008 | Evento posterior falla | La transición sigue confirmada; outbox conserva reintento o compensación. |
| AT-009 | Conector final | Cierra tarea, no crea sucesora activa y emite finalización una sola vez. |
| AT-010 | Ruta de Flujo con usuario fuente restringido | Solo aparecen y se aceptan conectores habilitados para ese usuario. |
| AT-011 | Ruta sin flujo | Usa conectores de Ruta y sus reglas configuradas. |
| AT-012 | Alias no elegible para atomicidad | Rechazo previo a escritura con código técnico sanitizado y trazable. |
| AT-013 | Evento configurable de validación | Puede bloquear sin mutar WF/DA ni invocar un efecto externo persistente. |
| AT-014 | Integración posterior | Se registra una vez en outbox, reintenta con idempotencia y no duplica la transición. |
| AT-015 | Plugin excepcional | Se ejecuta con contexto limitado, timeout y sin acceso a credenciales o proceso API. |
| AT-016 | Notificación de correo | La transición registra una única intención de notificación; no invoca repositorio legacy y el fallo de entrega no revierte una transición confirmada. |

## 11. Entregables previos a escritura productiva

| Entregable | Responsable | Gate de aprobación |
|---|---|---|
| Inventario de conectores, reglas y scripts activos | Workflow + Radicación | Dueño funcional identificado por cada elemento. |
| Mapa de aliases y topología por tenant | DBA + Arquitectura | Evidencia de transacción/rollback o modo alternativo explícito. |
| Clasificación de eventos | Dueños de integración + Seguridad | Validación, outbox o compensación definidos. |
| Contrato del Servicio de Notificaciones | Dueño de notificaciones + Arquitectura + Seguridad | Gateway, `templateKey`, destinatario lógico, idempotencia, secreto y reintento aprobados. |
| Catálogo de conectores finales | Workflow + Radicación | Estado terminal WF/DA aprobado. |
| Contrato API y catálogo de errores | API + Arquitectura | Consumidor Front y QA validan compatibilidad. |
| Fixtures anonimizados y regresión | QA + Servicios | Escenarios AT-001 a AT-012 automatizados o con evidencia equivalente. |
| Plan de feature flags y reversión | Arquitectura + Operación | Preview y escritura habilitables por separado. |

## 12. Criterios de salida y despliegue gradual

Una ruta solo puede habilitar escritura cuando:

1. Su conector, reglas, eventos y responsables están inventariados.
2. Tiene modo de consistencia aprobado y probado.
3. Sus conectores terminales están identificados.
4. Sus escenarios de aceptación relevantes están aprobados.
5. El endpoint está protegido por feature flag y observabilidad.

El rollout será secuencial:

```text
1. Preview de lectura
2. Dry-run / validación sin escritura
3. Escritura en una ruta piloto sin integración crítica
4. Escritura en rutas con Radicación atómica
5. Integraciones posteriores mediante outbox
6. Retiro controlado del flujo legacy por ruta
```

Nunca se ejecutarán el motor legacy y el motor nuevo sobre la misma tarea productiva para comparar resultados.

## 13. Registro de decisiones

| Decisión | Estado | Responsable | Fecha | Evidencia/enlace |
|---|---|---|---|---|
| D-01 Consistencia WF/DA | Pendiente |  |  |  |
| D-02 Semántica `TERMINARACTIVIDAD` | Pendiente |  |  |  |
| D-03 Finalización | Pendiente |  |  |  |
| D-04 Ejecución dinámica | Pendiente |  |  |  |
| D-05 Idempotencia | Recomendado; pendiente de aprobación |  |  |  |
| D-06 Reapertura/reparación | Pendiente |  |  |  |
| D-07 Retiro de scripts legacy | Pendiente |  |  |  |
| D-08 Servicio de notificaciones | Pendiente |  |  |  |

## 14. Formato de respuesta para la toma de decisiones

```text
D-01 Consistencia WF/DA
Decisión: [AtomicRequired / EventualConsistency / Mixta]
Ámbito: [rutas o tenants]
Evidencia DBA: [enlace o responsable/fecha]

D-02 TERMINARACTIVIDAD
Script o integración: [nombre]
Clasificación: [BeforeTransition / AfterTransition / CompensableIntegration]
Puede bloquear: [sí/no]
Idempotencia y compensación: [detalle]

D-03 Finalización
Conector/actividad/ruta: [identificador]
Marcador de final: [TransitionKind Final u otra decisión]
Estado DA esperado: [valor/regla]
Reapertura permitida: [sí/no y responsable]

D-04 Ejecución dinámica
Modelo aprobado: [worker aislado / handler / integración declarativa]
Dueño de seguridad: [nombre]

D-07 Compatibilidad legacy
Script: [identificador]
Clasificación/destino: [retirar / regla / handler / plugin / adaptador temporal]
Dueño y plan de retiro: [detalle]

D-08 Notificaciones
Gateway/servicio: [identificador]
Evento y templateKey: [detalle]
Destinatario lógico: [detalle]
Idempotencia, reintento y política de fallo: [detalle]

Aprobación
Negocio Radicación: [nombre/fecha]
Workflow: [nombre/fecha]
Arquitectura: [nombre/fecha]
DBA: [nombre/fecha]
Seguridad: [nombre/fecha]
```

## 15. Política de extensibilidad .NET 10

El sistema conserva adaptabilidad sin trasladar el mecanismo legacy de compilar VB desde base de datos en cada flujo de usuario. Aunque dicho mecanismo se denomina precompilación, la ejecución legacy puede recompilar un evento individual y depende de valores almacenados en sesión. No ofrece artefacto inmutable, permisos mínimos, aislamiento ni contrato de ejecución.

| Tipo de necesidad | Implementación permitida |
|---|---|
| Regla de proceso | Configuración declarativa + validador de dominio. |
| Lógica mantenida por el producto | Servicio tipado y probado. |
| Correo/notificación | Intención `AfterTransition` por outbox hacia el nuevo Servicio de Notificaciones. |
| Integración HTTP | Handler declarativo con idempotency key, timeout y reintento. |
| Caso excepcional programable | Plugin aprobado en worker/proceso aislado. |

Los contratos de evento son:

- `BeforeTransition`: validación sin efecto externo persistente; puede bloquear.
- `AfterTransition`: integración posterior a commit; no revierte la transición y se reintenta mediante outbox.
- `CompensableIntegration`: integración crítica que aporta operaciones idempotentes de ejecución y compensación.
- `BeforeFinalization` y `AfterFinalization`: equivalentes para conectores `Final`.

El aislamiento no se satisface solo con cargar ensamblados dinámicamente ni con un hosted service dentro de la API. El plugin excepcional se compila al publicar su versión, no al terminar una tarea; se ejecuta en proceso separado, sin acceso por defecto a WF/DA, `HttpContext`, `Session` o cadenas de conexión. Debe contar con hash, autor, aprobador, referencias permitidas, red permitida, timeout, cancelación, límites de recursos, logs correlacionados y feature flag.

No se admitirán nuevos scripts VB almacenados en base de datos. Un adaptador legacy solo se permite temporalmente para scripts inventariados, con dueño funcional y plan explícito de retiro.

### Notificaciones desacopladas

Workflow publica un comando contractual por `INotificationGateway`; no usa repositorios legacy ni administra SMTP, proveedores, secretos, plantillas físicas o reintentos. La intención contiene `transitionId`, tarea, conector, tipo de evento, usuario origen, destino lógico, `templateKey`, datos permitidos e `idempotencyKey`.

El Servicio de Notificaciones resuelve la configuración técnica y operativa. Para correo ordinario, un fallo de entrega se reintenta y no revierte una transición ya confirmada. Cualquier política bloqueante necesita aprobación funcional explícita.
