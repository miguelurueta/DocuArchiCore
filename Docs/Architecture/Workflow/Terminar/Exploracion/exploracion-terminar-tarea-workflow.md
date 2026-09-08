# Exploración arquitectónica: terminar una tarea de Workflow

**Estado:** exploración; no es una especificación de implementación.  
**Fecha:** 2026-08-14  
**Última actualización:** 2026-08-14 — revisión quirúrgica del legado y decisión arquitectónica.  
**Alcance:** migrar la capacidad legacy de terminar tareas Workflow al ecosistema multi-repo, incluyendo el contexto de Radicación.

## Conclusión de arquitectura

Es viable migrar la capacidad, pero no copiar literalmente los dos métodos legacy. El destino debe ser un solo motor de transición, con políticas configurables para el contexto general y para Radicación.

```text
Web / API
  -> CompleteWorkflowTaskService
       -> resolver de tarea, ruta y conector efectivo
       -> reglas configuradas y evento previo
       -> coordinador transaccional
       -> auditoría e idempotencia
       -> evento posterior / integración
```

El motor no debe depender de `Page`, `Session`, campos ocultos, SQL concatenado ni de decisiones tomadas por la interfaz.

## Punto de partida legacy

Existen dos comportamientos divergentes:

| Motor legacy | Papel principal | Diferencia relevante |
|---|---|---|
| `Terminar_Tarea_Workflow` | Terminación transversal de Workflow | Mantiene comportamientos generales como balance, reasignación y bitácora. |
| `Terminar_Tarea_Workflow_Bacth` | Terminación usada desde Radicación | Aplica reglas documentales y actualiza el estado de Radicación. |

La divergencia más sensible está en los eventos. El método general puede ejecutar `TERMINARACTIVIDAD` después de persistir, mientras que Batch lo puede ejecutar antes y bloquear la terminación. El motor destino debe definir de forma inequívoca qué eventos pueden vetar y cuáles son posteriores.

## Decisiones recogidas durante la exploración

1. Los conectores son dinámicos: se resuelven desde la configuración de la ruta y actividad efectiva.
2. Los eventos existen para integrar servicios y adaptarse sin recompilar la aplicación; su compilación y ejecución es en tiempo de ejecución.
3. Workflow y Radicación usan aliases distintos (`WF` y `DA`) y, normalmente, bases distintas en el mismo servidor MySQL. Existen casos que pueden compartir destino físico.
4. La reversión total de escrituras de base de datos debe ser configurable y, para rutas que lo requieran, obligatoria.
5. Anexos, firmas, autorizaciones, expediente, copias y demás validaciones se comportan según configuración de cada conector.

## 1. Inventario de conectores, reglas y eventos

No basta con exportar tablas de configuración. El inventario debe distinguir configuración existente de comportamiento realmente usado en producción.

Para cada **ruta + actividad origen + conector** se debe registrar:

- Actividad destino y si el conector es normal, final, automático o de reasignación.
- Usuarios, grupos, roles y condiciones de autorización.
- Reglas configuradas: respuesta, anexos, firma, autorización, expediente, copias, balance de carga, correo y otras.
- Evento asociado: `PRETERMINARACTIVIAD`, `TERMINARACTIVIDAD` o `FINALIZAR`; fase de ejecución y capacidad de veto.
- Tipo de evento: validación sin efecto externo, integración diferida o integración compensable.
- Tablas, aliases y cambios de estado afectados.
- Volumen real, última ejecución conocida, dueño funcional y estado de prueba.

El resultado será una matriz versionada con la clasificación `migrar`, `reformular`, `retirar` o `bloquear hasta decisión funcional`.

| Ruta | Actividad | Conector | Destino | Reglas | Evento | Decisión |
|---|---|---|---|---|---|---|
| Radicación entrante | Revisar | Enviar a gestión | Gestión | Anexo obligatorio | Preterminar | Migrar |
| Radicación entrante | Gestión | Finalizar | Final | Firma obligatoria | Finalizar | Reformular |
| Ruta antigua | A | B | C | Ninguna | Script VB sin dueño | Investigar o retirar |

### Eventos de ejecución dinámica

La extensibilidad sin recompilación es un requisito válido, pero no debe equivaler a ejecutar código arbitrario en el proceso de la API. Cada evento debe tener versión, autor, aprobación, hash, límite de tiempo y trazabilidad. El motor le entrega un contrato estable:

```text
WorkflowEventContext
  tarea, ruta, actividad, conector, usuario, aliases, radicado

WorkflowEventResult
  permitir | rechazar
  mensajes y datos calculados
  metadatos de compensación, cuando aplique
```

Los scripts deben compilarse por versión y cachearse, con ejecución aislada. La política de referencias permitidas, permisos, acceso a red y archivos debe ser explícita.

## 2. Topología y transacción

El repositorio actual dispone de una fábrica de conexiones multiplexada en `MiApp.Repository/Repositorio/DataAccess/DbConnectionFactory.cs`. Esta resuelve el alias y abre una conexión `MySqlConnection` nueva por cada llamada. Por tanto, abrir `WF` y `DA` por separado no crea una transacción única, aunque ambos aliases apunten al mismo servidor.

También existe un antecedente de dos conexiones y dos transacciones en `StorageDeleteTransactionCoordinator`. Ese patrón puede intentar rollback antes de confirmar, pero no garantiza atomicidad después de que una de las dos transacciones haya hecho commit; no debe usarse como coordinador de terminación estricta.

La configuración por ruta debe elegir uno de estos modos:

| Modo | Comportamiento |
|---|---|
| `AtomicRequired` | La operación solo se ejecuta si todas las tablas se modifican desde una única conexión/una única transacción. Si no es posible, no se escribe nada. Recomendado para Radicación. |
| `EventualConsistency` | Workflow confirma localmente y se registra una sincronización idempotente mediante outbox. Solo para rutas que acepten consistencia eventual. |
| `CompensableSaga` | Para integraciones externas críticas que implementen compensación idempotente. |

Para el caso principal —mismo servidor MySQL, bases lógicas distintas— `AtomicRequired` debe abrir una sola conexión autorizada y usar tablas calificadas por base:

```text
BEGIN
  actualizar workflow_db.ESTADOS_TAREA_WORKFLOW
  crear estado/tarea sucesora en workflow_db
  actualizar radicacion_db.ra_rad_estados_modulo_radicacion
  insertar auditoría e idempotencia
COMMIT
```

Antes de habilitar este modo se debe comprobar: mismo host e instancia, tablas InnoDB, permisos cruzados del usuario de conexión y nombres físicos de bases por tenant. Si falla alguna condición, el motor debe rechazar la solicitud; no degradarse silenciosamente a dos commits.

### Límite de la reversión con servicios web

Una base de datos y un servicio web no tienen rollback atómico genérico:

- Si se llama al servicio antes del commit y la base falla, el servicio pudo tener efecto.
- Si se llama después del commit y el servicio falla, la base ya cambió.

Por ello los eventos se clasifican así:

- **Previo de validación:** no tiene efectos externos; puede vetar antes de abrir la transacción.
- **Posterior diferido:** se emite desde outbox después del commit y se reintenta.
- **Compensable:** el servicio externo debe exponer ejecución y compensación idempotentes. Si la compensación falla, queda una incidencia operativa trazable.

## 3. Matriz de comportamiento objetivo

| Escenario | Cierra actual | Crea siguiente | Actualiza Radicación | Resultado ante fallo |
|---|---:|---:|---:|---|
| Conector normal | Sí | Sí | Según ruta | Rollback DB en modo atómico |
| Conector de Radicación | Sí | Sí | Sí | Rollback completo con `AtomicRequired` |
| Conector final | Sí | No, o estado final explícito | Según configuración | Proceso finalizado o rollback previo |
| Regla documental incumplida | No | No | No | Error funcional |
| Evento previo rechaza | No | No | No | Error funcional |
| Evento posterior falla | Sí | Sí | Según modo | Outbox, reintento o compensación |
| Usuario sin permiso | No | No | No | 403 |
| Doble solicitud | Una sola vez | Una sola vez | Una sola vez | Conflicto o respuesta idempotente |

La regla de orden es:

```text
validar tarea y conector
-> validar reglas
-> evento previo sin efectos externos
-> transacción de estados, Radicación, auditoría e idempotencia
-> evento posterior / outbox
```

## 4. Idempotencia, concurrencia y ruta efectiva

### Idempotencia

Cada solicitud de terminación debe incluir una clave idempotente única. El backend la guarda junto a tarea, usuario, aliases, hash del comando y resultado, dentro de la misma transacción.

```text
Primera solicitud: tarea 100, clave K1 -> termina y registra resultado
Reintento:          tarea 100, clave K1 -> devuelve el resultado original
Nueva clave:        tarea 100, clave K2 -> conflicto; la tarea ya no está activa
```

Además debe existir una mutación condicional por estado esperado. Dos peticiones concurrentes no pueden cerrar la misma tarea: una afectará exactamente una fila y la otra recibirá conflicto controlado.

### Ruta efectiva

La ruta no se obtiene del tipo documental ni de parámetros de interfaz. Se deriva de la tarea activa:

```text
idTarea
  -> estado activo
    -> ruta efectiva
      -> actividad efectiva
        -> conectores válidos para esa actividad
```

Así se cubren reasignaciones, cambios de ruta y tareas creadas en flujos especiales. El conector enviado por el cliente solo es válido si pertenece a esa actividad efectiva.

## 5. Pruebas y criterios de aceptación

Las pruebas deben verificar base de datos, auditoría e integraciones, no solo códigos HTTP.

| Caso | Verificación |
|---|---|
| Doble terminación | Un cierre, una sucesora, una auditoría y un único resultado idempotente. |
| Veto previo | No cambia estado Workflow ni Radicación; no hay eventos posteriores. |
| Fallo entre WF y DA | Con `AtomicRequired`, no queda ningún cambio en ninguna base. |
| Permisos | El usuario sin asignación, grupo o rol no puede terminar la tarea. |
| Tarea final | No aparece nueva tarea activa y `FINALIZAR` se ejecuta una vez. |
| Reintento | Misma clave devuelve respuesta original; clave distinta sobre tarea cerrada genera conflicto. |
| Ruta efectiva | Solo se aceptan conectores de la ruta y actividad efectivas de la tarea. |
| Reglas configuradas | Anexos, firmas, autorizaciones, expediente y copias bloquean o permiten según configuración. |
| Evento externo | Se valida outbox o compensación, según el modo configurado. |

La prueba de rollback estricto debe inyectar un fallo después de preparar el cierre de Workflow y antes de actualizar Radicación. Al finalizar debe comprobarse que no existe cambio de estado, tarea sucesora, auditoría ni registro idempotente confirmado.

## Próximos entregables de descubrimiento

1. `workflow-transition-inventory` con todos los conectores activos, reglas y eventos.
2. Mapa de topología por tenant/ruta: alias, host lógico, base física, tablas y modo transaccional permitido.
3. Matriz funcional aprobada por negocio, Workflow y Radicación.
4. Fixtures anonimizados y suite de regresión antes de habilitar cualquier ruta.

## Riesgos abiertos

- Scripts dinámicos sin dueño, pruebas o aislamiento suficiente.
- Servicios externos que exijan reversión sin ofrecer compensación.
- Rutas donde los aliases no permitan una única conexión transaccional.
- Configuraciones históricas activas que no tengan uso funcional comprobado.
- Credenciales en configuración local que deban gestionarse como secretos y rotarse si fueron versionadas.

## 6. Hallazgos confirmados en el legado

La revisión de `GestionDocumental-Docuarchi.net` confirmó que el problema no es hipotético: existen dos modelos de conectores, dos motores de terminación y una transacción incompleta entre Workflow y Radicación.

### 6.1 Dos modelos de conector dinámico

El selector de transición depende de `FLUJO_TRABAJO_WF` de la tarea:

```text
FLUJO_TRABAJO_WF > 0
  -> conector de Flujo
  -> wf_registro_conectores_actividades_envio_flujo_trabajo

FLUJO_TRABAJO_WF = 0
  -> conector de Ruta
  -> actividades_disponibles_envio
```

Un conector de Ruta se determina por grupo actual, actividad origen y ruta. Su configuración incluye destino y reglas como correo, autorización, firma, copia a estructura, expediente y balance. Un conector de Flujo añade la actividad de flujo origen/destino y puede restringirse al usuario fuente.

El nuevo repositorio de conectores debe recalcular los destinos en el servidor y comprobar que el `idConector` solicitado pertenece a la tarea activa. El cliente no decide ruta, actividad destino, usuario destino ni alias.

### 6.2 Autorización y tarea activa

La previsualización legacy solo considera una tarea si cumple simultáneamente:

- pertenece al usuario Workflow autenticado;
- fue seleccionada/asignada a dicho usuario;
- no tiene fecha de finalización;
- permanece activa (`ESTADO_TAREA = 0`);
- pertenece a la ruta y actividad efectivas.

Para Ruta, los destinos se restringen además por el grupo y actividad origen. Para Flujo, el conector debe admitir al usuario fuente o ser abierto. Estas son reglas de autorización de dominio, adicionales a la autenticación HTTP.

### 6.3 Eventos dinámicos: comportamiento real y límite de seguridad

`InicioWorkflow.CompilaScriptUsuario` obtiene los eventos activos de `SCRIPT_ACTIVIDADES` para la actividad relacionada con el grupo. Los eventos `*-WEB` se almacenan en `Session` y `ClassEdtiScript.Compila_Evalua` construye, compila y ejecuta código VB dinámico mediante `VBCodeProvider`.

El script recibe conexión, usuario, tarea, ruta, destino y datos de flujo. Esto explica la adaptabilidad sin recompilar, pero confirma que el modelo legacy expone privilegios de proceso y de base de datos al código configurado. No se debe trasladar tal cual.

La divergencia funcional es explícita:

| Evento | `Terminar_Tarea_Workflow` | `Terminar_Tarea_Workflow_Bacth` |
|---|---|---|
| `PRETERMINARACTIVIAD` | Antes del cambio; bloquea si falla. | Antes del cambio; bloquea si falla. |
| `TERMINARACTIVIDAD` | Después del commit; informa advertencia si falla. | Antes del cambio; bloquea si falla. |
| `FINALIZAR` | Se configura/carga, pero no es invocado directamente por los dos motores revisados. | Igual. |

### 6.4 Atomicidad legacy insuficiente

`Cambia_Estado_tramite_workflow` confirma localmente el cierre del estado actual y la creación del siguiente. Después, Batch llama a `Actualiza_estado_registro_modulo_radicacion` mediante una conexión `Dbase_Conction_Mysql_RA` independiente. Si falla DA después del commit de WF, el legado deja una transición parcial.

Este comportamiento no es aceptable como base del motor nuevo y no debe preservarse por compatibilidad.

### 6.5 Diseño moderno legacy: fuente de contrato, no de ejecución

El legado contiene un diseño parcial moderno: `ServicioTransicionTarea`, DTOs de previsualización, token de versión, feature gate y repositorios de lectura para Ruta y Flujo. Es aprovechable como fuente de contrato y consultas de lectura.

No obstante, su `WorkflowLegacyExecutorAdapter` devuelve `WORKFLOW_MODERN_EXECUTION_PENDING`; el web service asociado solo permite previsualización. No existe un executor moderno de escritura reutilizable.

## 7. Decisión arquitectónica recomendada

### 7.1 Un único motor y dos proveedores de transición

No migrar ni conservar `Terminar_Tarea_Workflow` y `Terminar_Tarea_Workflow_Bacth` como dos motores. El destino es:

```text
CompleteWorkflowTaskService
  -> ActiveTaskResolver
  -> RouteTransitionProvider | FlowTransitionProvider
  -> ConnectorRuleValidator
  -> BeforeTransitionEventExecutor
  -> AtomicTransitionCoordinator
  -> AfterTransitionOutbox
```

Radicación es una política y una escritura adicional del mismo motor; no una variante Batch.

### 7.2 Atomicidad predeterminada

Para Radicación, el modo predeterminado es `AtomicRequired`:

```text
una conexión MySQL
  -> BEGIN
     WF: cerrar estado y crear sucesor, si aplica
     DA: actualizar estado del radicado, si aplica
     WF: auditoría e idempotencia
  -> COMMIT
```

Si los aliases no pueden operar sobre una misma instancia, usuario y transacción, la terminación se rechaza antes de cualquier escritura. `EventualConsistency` solo puede habilitarse por configuración explícita para rutas que negocio autorice; nunca como degradación automática.

### 7.3 Eventos canónicos

| Contrato | Efectos permitidos | ¿Puede bloquear? | Momento |
|---|---|---:|---|
| `BeforeTransition` | Validación sin efectos externos persistentes | Sí | Antes de `BEGIN` |
| `AfterTransition` | Correo e integración tolerante a reintento | No | Outbox después de `COMMIT` |
| `CompensableIntegration` | Efecto externo crítico con compensación idempotente | Según política | Saga explícita |

Los scripts dinámicos deben ejecutarse aislados, con versión, autor, aprobación, hash, timeout y un contexto limitado. Nunca reciben una cadena de conexión ni acceso libre al proceso de la API.

### 7.4 Finalización explícita

La condición de final debe ser una propiedad del conector (`TransitionKind = Final`), no una deducción de que no exista actividad destino. Un conector final:

1. valida reglas de finalización;
2. cierra la tarea actual;
3. no crea una tarea activa sucesora;
4. actualiza Radicación, auditoría e idempotencia en la transacción atómica;
5. emite `AfterFinalization` una sola vez mediante outbox.

Si se requiere validación de cierre, se implementa como `BeforeFinalization`; no se reutiliza de forma ambigua el evento legacy `FINALIZAR`.

La reapertura, si existe, será una operación administrativa distinta, con permiso especial y auditoría; no una transición inversa ordinaria.

## 8. Preparación para implementación

La exploración es suficiente para iniciar los contratos, el endpoint de previsualización y los repositorios de lectura. La escritura productiva queda condicionada únicamente a estas verificaciones eliminatorias:

1. Probar en ambiente no productivo que una conexión MySQL puede modificar las tablas WF y DA y revertir ambas al forzar un fallo.
2. Clasificar cada script `TERMINARACTIVIDAD` como validación previa, integración diferida o integración compensable.
3. Identificar y marcar en configuración los conectores terminales de las rutas activas.

Hasta completar esas verificaciones, el endpoint de terminación debe permanecer detrás de feature flag y no realizar mutaciones productivas.

## 9. Decisión sobre eventos precompilados y ejecución dinámica en .NET 10

### 9.1 Dictamen

No se debe portar el mecanismo legacy de cargar código VB desde `SCRIPT_ACTIVIDADES`, guardarlo en `Session` y compilarlo/ejecutarlo dentro del proceso de la aplicación. Aunque el legado lo denomina precompilación, la terminación puede volver a compilar el código individual del evento; no existe un artefacto versionado, inmutable, aislado ni con una política de permisos.

Esto traslada deuda técnica alta por cinco motivos:

1. El comportamiento depende de la sesión y puede quedar desactualizado frente a la configuración vigente.
2. El código se ejecuta con las credenciales, acceso a red y privilegios del proceso de la aplicación.
3. El evento recibe datos de infraestructura, incluida conexión en el legado, que no deben exponerse a extensiones configurables.
4. No hay contrato uniforme de timeout, cancelación, idempotencia, versión, autor, aprobación ni trazabilidad.
5. `TERMINARACTIVIDAD` tiene órdenes de ejecución incompatibles entre el motor general y Batch.

`AssemblyLoadContext` puede servir para carga y descarga técnica de dependencias, pero no constituye un sandbox. Un `BackgroundService` alojado dentro de la API tampoco crea aislamiento: comparte proceso, configuración y privilegios. Por tanto, ninguna de las dos opciones resuelve por sí sola la ejecución de código no confiable.

### 9.2 Modelo de extensibilidad recomendado

La extensibilidad se mantiene, pero se clasifica antes de ejecutar:

| Necesidad legacy | Destino recomendado |
|---|---|
| Firma, autorización, documento, expediente, copias o balance | Regla declarativa y validador de dominio. |
| Cálculo de negocio conocido | Servicio de dominio tipado. |
| Correo o notificación | `AfterTransition` mediante outbox. |
| Llamada HTTP tolerante a reintento | Handler de integración declarativo, con idempotency key. |
| Lógica excepcional no expresable de otra forma | Plugin versionado y aprobado, ejecutado en worker aislado. |

Los eventos canónicos son:

```text
BeforeTransition
  validación sin efectos externos persistentes
  puede rechazar

AfterTransition
  efecto posterior, reintentable e idempotente
  se registra en outbox dentro de la transacción

CompensableIntegration
  efecto externo crítico
  requiere Execute y Compensate idempotentes
```

`PRETERMINARACTIVIAD` se migra hacia `BeforeTransition`. `TERMINARACTIVIDAD` se migra por defecto hacia `AfterTransition`; solo puede bloquear si se reclasifica expresamente como validación sin efecto externo. `FINALIZAR` se divide en `BeforeFinalization` y `AfterFinalization`.

### 9.3 Condiciones para plugins excepcionales

Si algún evento requiere código programable, no se ejecutará en `DocuArchi.Api`. Debe cumplir todas estas condiciones:

- Fuente, hash, versión, autor y aprobador persistidos.
- Compilación al publicar la versión, no durante una transición.
- Referencias, capacidades de red y acceso a archivos restringidos por lista permitida.
- Proceso o servicio worker separado, con cuenta de mínimo privilegio y sin credenciales de WF/DA por defecto.
- Contexto DTO limitado; nunca `HttpContext`, `Session`, conexión ni cadena de conexión.
- Timeout, cancelación, límite de recursos, logs correlacionados y resultado estructurado.
- Clave idempotente propagada a servicios externos.
- Feature flag, pruebas de regresión y fecha/plan de retiro para todo adaptador legacy.

La compatibilidad temporal con scripts legacy solo es aceptable detrás de un adaptador aislado y por rutas inventariadas. No se crearán nuevos scripts VB almacenados en base de datos.

### 9.4 Frontera con el Servicio de Notificaciones

El correo de notificación se integra exclusivamente mediante el nuevo Servicio de Notificaciones. Workflow no consulta tablas, repositorios ni clases legacy de correo, y tampoco administra SMTP, proveedores, secretos, plantillas físicas o reintentos de entrega.

```text
Transición confirmada WF/DA
  -> registro transaccional de outbox
  -> INotificationGateway
  -> Servicio de Notificaciones
  -> configuración, plantilla, destinatarios, proveedor y entrega
```

Workflow conserva la configuración funcional mínima por conector: si genera notificación, evento de negocio, destinatario lógico, `templateKey`, prioridad y política. El Servicio de Notificaciones es dueño de la configuración técnica y operativa: proveedor, secretos, plantillas, variables permitidas, reglas de destinatario, reintentos, cola de errores y estado de entrega.

El comando publicado debe incluir al menos `transitionId`, `idTarea`, `idConector`, tipo de evento (`TransitionCompleted` o `FinalizationCompleted`), usuario origen, destino lógico, `templateKey`, datos permitidos de plantilla y `idempotencyKey`.

El fallo del correo normal no revierte una transición ya confirmada: queda pendiente/reintentable en el servicio de notificaciones. Una política bloqueante requiere decisión funcional explícita y no es el comportamiento predeterminado.
