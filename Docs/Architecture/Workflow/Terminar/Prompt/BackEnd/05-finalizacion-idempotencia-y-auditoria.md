# Prompt 05 — Conectores finales, idempotencia y auditoría

## CONTEXTO

Los dos motores del legado no establecen con claridad qué marca el final: el evento `FINALIZAR` se configura y puede compilarse, pero no es invocado directamente por los métodos de terminación analizados. El diseño nuevo elimina esa ambigüedad: la finalización es una propiedad declarativa del conector y se ejecuta sobre el motor atómico, no por ausencia de destino ni por una convención de script.

Los reintentos de red, doble clic y solicitudes concurrentes deben producir una sola transición lógica. La evidencia persistida —idempotencia y auditoría— es parte de la misma unidad de consistencia, no telemetría opcional posterior.

## ROL ESPERADO

Actúa como desarrollador senior de dominio, persistencia y concurrencia .NET 10. Implementa finalización explícita, idempotencia y auditoría sobre el motor atómico del Prompt 03 y el outbox seguro del Prompt 04, únicamente con las decisiones `D-03` (semántica de finalización) y `D-05` (idempotencia/auditoría) aprobadas. Inspecciona las convenciones del repositorio y no copies lógica, SQL, scripts o estados implícitos del legado.

## OBJETIVO

Hacer que el resultado de cada terminación sea único, trazable y seguro ante reintento y concurrencia. Para un conector `Final`, cerrar exactamente una tarea activa, no crear tarea sucesora activa, aplicar la actualización terminal de DA si la configuración lo exige, registrar una auditoría inmutable y producir como máximo un evento final lógico a través de outbox.

La reapertura no es una transición inversa ni un reintento de finalización: queda fuera de este caso de uso y debe tratarse como operación administrativa independiente, explícita y auditada.

## ALCANCE FUNCIONAL

Extender el comando y el modelo de transición existentes con:

1. En este corte sólo `Normal` y `Final` son resultados ejecutables. `Automatico` y `Reasignacion` son capacidades reservadas con contratos separados; no se serializan como conectores ejecutables ni se infieren desde flags técnicos.
2. Regla de ejecución: `Final` cierra la tarea activa y termina la instancia/ruta conforme a D-03; no crea una sucesora activa. `Normal` conserva el comportamiento del Prompt 03. La variante de destino gestionado continúa siendo `Normal` y no habilita `Automatico`.
3. `BeforeFinalization` puro y determinista, capaz de vetar antes de mutar. No ejecuta scripts legacy ni efectos externos.
4. Registro de auditoría append-only de la transición con estado inicial/final, ruta efectiva, actividad, conector, usuario lógico, aliases lógicos, modo de consistencia, correlación, fecha, resultado y referencias de outbox.
5. Registro de idempotencia persistente con alcance, hash canónico del comando, resultado y vínculo a auditoría/transición.
6. Inserción del intent `AfterFinalization` en outbox dentro de la misma transacción. El dispatcher del Prompt 04 lo entrega tras commit y no revierte Workflow/DA si falla.

Fuera de alcance: reabrir ordinariamente, borrar o editar auditoría, ejecutar `FINALIZAR` legacy, publicar eventos de forma síncrona, enviar correo, compensar manualmente una transacción fallida, permitir que el cliente escoja estado/destino/alias, o habilitar tipos automático/reasignación sin decisión posterior.

## RUTAS CANONICAS DEL MULTI-REPO

Conservar el corte vertical existente y ubicar extensiones en:

- DTOs: `MiApp.DTOs/DTOs/Workflow/Terminar/`.
- Modelos de transición, auditoría e idempotencia: `MiApp.Models/Models/Workflow/Terminar/`.
- Servicios de dominio: `MiApp.Services/Service/Workflow/Terminar/`.
- Repositorios y migraciones permitidas: `MiApp.Repository/Repositorio/Workflow/Terminar/`.
- Pruebas focales: proyecto de pruebas existente, por ejemplo `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/`.

La estructura multi-repo sigue las plantillas `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`, `MiApp.Models/Models/<Dominio>/<Componente>/`, `MiApp.Services/Service/<Dominio>/<Componente>/` y `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`; aquí se materializan como `Workflow/Terminar`. No crear proyectos, tablas genéricas o una segunda ruta de terminación paralela.

## RESTRICCIONES CRITICAS

- Usar .NET 10, C#, `async/await` y propagar `CancellationToken` hasta operaciones de persistencia.
- Reutilizar la unidad de trabajo elegible del Prompt 03: una única conexión y transacción para cierre de tarea, DA terminal cuando aplique, auditoría, idempotencia e intent de outbox. Si `AtomicRequired` no es elegible, rechazar antes de escribir conforme a `WORKFLOW_ATOMICITY_UNAVAILABLE`.
- Cada mutación debe validar estado/token esperado y filas afectadas. Cero o más filas de las esperadas implica rollback y conflicto controlado.
- La idempotency key se asocia como mínimo a tenant/alias lógico, usuario efectivo, operación, tarea e identificador de key; guarda además un hash canónico del comando autorizado. No registrar tokens ni datos sensibles en el hash o auditoría.
- Misma key y mismo comando confirmado: devolver el resultado persistido; misma key con hash distinto: conflicto; key distinta sobre tarea ya finalizada/modificada: conflicto. No crear una segunda auditoría, sucesora, actualización DA u outbox.
- Si dos solicitudes compiten, la restricción única de idempotencia y el control condicional de tarea determinan una sola ganadora. La perdedora recupera el resultado idempotente o recibe conflicto controlado.
- `BeforeFinalization` sólo puede validar/vetar y no genera outbox, correo, integración o escritura. `AfterFinalization` se registra como intent antes de commit y se ejecuta únicamente por el worker posterior.
- No usar WebForms, `Session`, `HttpContext.Current`, `DataTable`, `dynamic`, `VBCodeProvider`, scripts legacy, SQL concatenado, datos no confiables del cliente ni reglas codificadas por ruta.
- Todas las consultas usan parámetros y metadatos de servidor confiables. No construir sentencias con valores externos.
- Auditoría e idempotencia son inmutables tras confirmación, excepto estados técnicos de ejecución establecidos por flujos explícitos y auditables; no hay update destructivo de la evidencia de negocio.

## CONTRATO HTTP Y OPENAPI

No crear una ruta paralela de finalización. Este prompt extiende el mismo comando del Prompt 03:

`POST /api/workflow/tareas/{idTarea}/terminaciones`

El request conserva exactamente el contrato de escritura existente: body con `idConector`, `tokenVersion` opaco y sólo datos funcionales permitidos por `ConnectorRuleSet`; header obligatorio `Idempotency-Key`. Para un conector `Final`, el servidor vuelve a resolver tarea, autorización, conector, reglas y token antes de mutar. El cliente no envía ni decide estado final, destino, ruta, alias, actividad, modo de consistencia, flags ni configuración de outbox.

El response exitoso usa `AppResponses<WorkflowTransitionResult>` y distingue el final de forma explícita. Como mínimo contiene el identificador de tarea cerrada, `tipo: "Final"`, `tareaSucesora: null`, el estado terminal seguro de instancia/ruta, el estado de sincronización DA que sea seguro exponer y la referencia de auditoría/correlación disponible. No expone payload de eventos, secretos, configuraciones internas ni estado de entrega de correo.

Documentar en Swagger/OpenAPI y mediante `ProducesResponseType` los estados `200`/`201`, `400`, `401`, `403`, `404`, `409`, `422`, `500` y `503` cuando apliquen. Los conflictos de token, idempotencia o tarea ya modificada usan el catálogo de errores del Prompt 03; un veto o regla incumplida devuelve `Code`, `UserMessage` y `requestId` sanitizados.

## DISEÑO DE PERSISTENCIA Y CONTRATOS

Definir contratos pequeños, por ejemplo:

- `IWorkflowTransitionAuditRepository` para registrar y consultar auditoría por transición.
- `IWorkflowIdempotencyRepository` para reclamar/leer la key y recuperar el resultado original.
- `IWorkflowFinalizationService` o extensión explícita de `ICompleteWorkflowTaskService` que aplica las invariantes por `TransitionKind`.
- `IWorkflowFinalizationPolicy` para interpretar D-03 sin repartir condiciones por rutas.

Para operaciones CRUD convencionales usar `DapperCrudEngine` y `QueryOptions` de acuerdo con los patrones del repositorio. Las operaciones de compare-and-swap, restricción única, lock, auditoría append-only e idempotencia pueden usar Dapper parametrizado en repositorios especializados; documentar por qué no son CRUD genérico. No interpolar datos de usuario en consultas.

La secuencia transaccional de un `Final` es:

```text
validar autorización, tarea activa, conector Final, reglas y BeforeFinalization
  -> BEGIN en unidad de trabajo elegible
       reclamar/comprobar idempotency key
       verificar token/estado y cerrar tarea activa condicionalmente
       marcar finalización de instancia/ruta según D-03
       actualizar DA terminal si configuración lo exige
       insertar auditoría append-only
       insertar resultado de idempotencia
       insertar intent AfterFinalization en outbox si está configurado
     COMMIT
  -> dispatcher posterior entrega el evento una única vez lógica
```

Todo error, cancelación, conteo inesperado o veto previo debe dejar la tarea, DA, auditoría, idempotencia y outbox sin cambios. El resultado de un `Final` nunca contiene una tarea sucesora activa.

## SEGURIDAD Y OBSERVABILIDAD

Aplicar el mismo catálogo de errores y sanitización ya introducido por los Prompts 03 y 04. Los mensajes funcionales deben identificar de forma estable finalización no permitida, concurrencia, idempotencia incompatible o reapertura no soportada, sin exponer SQL, secretos, datos documentales o detalles de infraestructura.

Registrar telemetría estructurada por fase/stage (`ValidateFinal`, `IdempotencyClaim`, `CloseTask`, `FinalizeInstance`, `UpdateRadicacion`, `Audit`, `Outbox`, `Commit`, `Rollback`) con `requestId`, `usuarioId`, ids no sensibles, `durationMs`, `errorCode` y `metaStatus`. No registrar tokens, passwords, connection strings, contenido documental, SQL sensible, cuerpo completo ni datos personales innecesarios.

## DOCUMENTACION TECNICA

Antes de documentar, ubicar documentación existente de Workflow/Terminar y actualizar documentación existente sobre finalización, auditoría o idempotencia; si no se encuentra, solicitar ruta al usuario antes de crear documentación paralela. Mantener el cambio en `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`; para este módulo, `Docs/Workflow/Terminar/Core/SCRUM-377-motor-transaccion-atomica-terminar-tarea/`.

Incluir o actualizar `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `03-Funciones.md`, `04-Contratos.md`, `05-Pruebas.md`, `06-Observabilidad.md` y `09-Riesgos-Y-Compatibilidad.md`. En `03-Funciones.md`, documentar cada función pública con parámetros, retorno, errores, autorización, transacción, auditoría e idempotencia.

Documentar la matriz `TransitionKind` y, en particular, qué dato persistido marca el final según D-03; el esquema/índices únicos de idempotencia; la retención y consulta de auditoría; y la regla administrativa separada para reapertura.

## PRUEBAS OBLIGATORIAS

Agregar pruebas unitarias y focales de repositorio/servicio/transacción con las convenciones existentes. Cubrir como mínimo:

1. Final exitoso: una tarea cerrada, ninguna sucesora activa, final de instancia/ruta según D-03, DA terminal si aplica, una auditoría, una idempotencia y un intent de outbox.
2. Final con regla previa o `BeforeFinalization` vetado: cero mutaciones y ningún evento posterior.
3. Dos solicitudes `Final` concurrentes: una sola transición/auditoría/outbox; la segunda devuelve resultado idempotente o conflicto.
4. Misma idempotency key y mismo comando: devuelve resultado original; misma key con comando distinto: conflicto; key distinta sobre tarea cerrada: conflicto.
5. Fallo inducido después de cerrar WF y antes de auditoría/DA/outbox: rollback completo.
6. `Normal` conserva sucesora única; `Automatico` y `Reasignacion` se rechazan sin mutación hasta política posterior.
7. Reapertura por el comando ordinario: rechazo controlado y sin alterar auditoría.
8. Restricción de base de datos/compare-and-swap e inserciones parametrizadas impiden doble resultado bajo concurrencia.
9. Cancelación y excepción inesperada: rollback, telemetría sanitizada y cero despacho síncrono.

Ejecutar `dotnet build` sobre los proyectos impactados y `dotnet test` para pruebas unit y focales/afectadas. Reportar los comandos realmente ejecutados, número de pruebas, resultados y limitaciones reproducibles.

## CRITERIOS DE ACEPTACION

- `TransitionKind.Final` es explícito y no depende de ausencia de destino ni de scripts legacy.
- Un final confirmado cierra una sola tarea activa, no crea sucesora activa y actualiza DA terminal únicamente si la configuración lo exige.
- Auditoría, idempotencia y outbox final se confirman o revierten con la misma transacción elegible del motor.
- Reintentos y concurrencia no duplican cierre, sucesora, DA, auditoría, idempotencia ni evento final lógico.
- Veto previo, conflicto, fallo o cancelación dejan todos los estados persistidos intactos mediante rollback.
- Reapertura está fuera del comando ordinario y se rechaza de forma controlada.
- Repositorios usan `DapperCrudEngine` y `QueryOptions` donde aplican, con consultas parametrizadas y restricciones persistidas.
- Documentación técnica, `dotnet build` y pruebas unit/focales describen y verifican el comportamiento.

## ENTREGABLE FINAL

Entregar:

1. Archivos creados/modificados y su responsabilidad.
2. Contratos de finalización, auditoría e idempotencia, incluyendo claves y estados.
3. Secuencia transaccional, índices/restricciones y política de concurrencia.
4. Decisión D-03 materializada y riesgos abiertos de reapertura/retención.
5. Evidencia de `dotnet build` y `dotnet test`, con cobertura ejecutada y limitaciones.
6. Enlaces a la documentación técnica actualizada.
