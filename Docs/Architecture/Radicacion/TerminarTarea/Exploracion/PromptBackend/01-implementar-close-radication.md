# Prompt Backend 01 — Implementar `CloseRadication`

## ROL ESPERADO

Actúa como arquitecto y desarrollador backend senior .NET 10 especializado en
Radicación, autorización, Dapper, MySQL 5.1, transacciones, concurrencia,
idempotencia y auditoría. Implementa un cambio focal y seguro sobre la política de
terminación existente.

Este documento es el detalle ejecutable del ítem 7 de la exploración de Radicación y
especializa el prompt canónico
`Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/09-cierre-radicacion.md`; no lo
reemplaza ni crea una segunda arquitectura. Su ejecución requiere que el gate G-07 de
ese prompt esté aprobado para el estado terminal `2`, la autorización, la
confirmación, la concurrencia, la idempotencia y la auditoría aquí descritas.

Antes de modificar código:

1. Inspecciona completamente la política moderna de terminación de Radicación.
2. Confirma y documenta la aprobación de G-07; si falta o contradice este contrato,
   detén la escritura y reporta el gate, sin inferir la decisión.
3. Confirma las rutas físicas de los repositorios satélite y las convenciones DI.
4. Ejecuta las pruebas focales existentes para obtener una línea base.
5. Verifica en el esquema real los tipos de las columnas relacionadas, sin modificar
   una base productiva.
6. Confirma que las tablas definidas en el DDL adjunto existen y son compatibles, o
   aplica la migración mediante el proceso autorizado del proyecto.

## RESTRICCIONES CRÍTICAS

- Aplicar la convención canónica por capa
  `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`,
  `MiApp.Services/Service/<Dominio>/<Componente>/` y
  `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`; para este cambio los
  valores concretos son `Radicacion/Terminar`.
- La única ruta HTTP autorizada es
  `POST /api/radicacion/estados/{idEstadoRadicado}/cierre`; no crear alias, rutas
  alternativas ni una segunda operación equivalente.
- Ubicar el controlador en
  `DocuArchi.Api/Controllers/Radicacion/Terminar/CloseRadicationController.cs`,
  siguiendo las convenciones existentes del módulo.
- El controller no puede contener SQL, Dapper, acceso directo a repositorios ni
  decisiones de política; debe validar el borde HTTP y delegar al servicio/caso de
  uso.
- No exponer ex.Message al cliente. No registrar `ex.Message` crudo, stack traces,
  passwords, contraseñas, tokens JWT,
  cadenas de conexión, contenido documental, cuerpos completos de solicitudes ni
  SQL sensible.
- Modelar los errores con los patrones institucionales `ErrorCatalog`,
  `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`. Toda falla técnica
  debe transformarse en un descriptor estable y sanitizado.
- Conservar sin regresiones el GET de política vigente y las rutas existentes de
  terminación Workflow. No cambiar sus contratos ni reutilizarlas para este
  comando.
- No ejecutar cambios, DDL ni pruebas destructivas sobre bases de datos de
  producción.

## OBJETIVO

Implementar un comando propio de Radicación para ejecutar la política
`CloseRadication`:

```http
POST /api/radicacion/estados/{idEstadoRadicado}/cierre
Authorization: Bearer <token>
Idempotency-Key: <uuid>
Content-Type: application/json

{
  "policyVersion": "1.0",
  "confirmed": true
}
```

La operación debe:

- autenticar y autorizar al usuario exclusivamente con claims y persistencia;
- comprobar nuevamente que la política vigente es `CloseRadication`;
- cambiar condicionalmente `ra_rad_estados_modulo_radicacion.estado` de `0` a `2`;
- persistir idempotencia y auditoría en la misma transacción;
- devolver replay del resultado confirmado para el mismo request;
- devolver `409 Conflict` ante concurrencia o reutilización incompatible de la llave;
- funcionar aunque `IdTareaWorkflow` sea `null`, cero o inexistente;
- no leer, cerrar ni crear tareas Workflow.

## DECISIÓN FUNCIONAL

`CloseRadication` aplica exclusivamente al modo de envío de Radicación tipo `3`.

```text
util_tipo_modulo_envio = 3
  -> Mode = CloseRadication
  -> confirmación humana
  -> estado de Radicación 0 → 2
```

No representa:

- una transición Workflow;
- un conector final;
- `Enviar a gestión`;
- `Enviar por ruta`;
- `Enviar a flujo`.

No debe llamar a:

```text
POST /api/workflow/tareas/{idTarea}/terminaciones
```

ni reutilizar `CompleteWorkflowTaskService`.

## EVIDENCIA ACTUAL OBLIGATORIA

Revisar como mínimo:

```text
D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Models/
  Models/Radicacion/Terminar/RadicationCompletionPolicyModels.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.DTOs/
  DTOs/Radicacion/Terminar/RadicationCompletionPolicyDtos.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/
  Service/Radicacion/Terminar/
    RadicationCompletionPolicyService.cs
    Errors/

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Repository/
  Repositorio/Radicacion/Terminar/RadicationCompletionPolicyRepository.cs
  Repositorio/Radicador/PlantillaRadicado/RaRadEstadosModuloRadicacionR.cs
  Repositorio/GestorDocumental/Common/Audit/ILogDocuarchiRepository.cs
  Repositorio/Workflow/Terminar/WorkflowTerminationAuditRepository.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api/
  Controllers/Radicacion/Terminar/RadicationCompletionPolicyController.cs
  Infrastructure/DependencyInjection/RadicacionTerminarServiceCollectionExtensions.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/
  tests/TramiteDiasVencimiento.Tests/Radicacion/Terminar/
```

Confirmar expresamente:

- La política ya comprueba propietario, estado `0` y matriz del tipo de módulo.
- `BuildClosePolicy` exige confirmación, pero actualmente no publica `CommandUri`.
- `PolicyVersion = "1.0"` es hoy una versión de contrato constante; no es un token
  ligado al estado de la fila.
- El repositorio genérico existente actualiza por identificador, pero no ofrece por sí
  solo idempotencia, auditoría ni la semántica completa del comando.
- La auditoría Workflow exige una tarea positiva y no aplica a módulo 3.
- `ra_log_respuesta_radicado` exige una respuesta y no es una auditoría general de
  cierre.
- `logdocuarchi` obliga a conceptos documentales como gabinete y ruta documental que
  no deben inventarse para este caso de uso.

## ARTEFACTO SQL OBLIGATORIO

Usar como contrato de base de datos:

```text
D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/
  Docs/Architecture/Radicacion/TerminarTarea/Exploracion/PromptBackend/
    01-create-close-radication-mysql51.sql
```

El archivo crea:

- `ra_cierre_radicacion_idempotencia`;
- `ra_cierre_radicacion_auditoria`.

No sustituirlas por `workflow_terminaciones_idempotencia` ni `wf_log_workflow`: esas
tablas pertenecen al agregado y la conexión efectiva de Workflow.

Antes de habilitar la escritura, implementar un topology gate fail-closed sobre la
base efectiva de Radicación. Debe comprobar, sin modificar el esquema:

- existencia y columnas exactas de ambas tablas;
- motor InnoDB para las dos tablas;
- PK, índice único de intención, índices operativos y FK auditoría → idempotencia;
- capacidad de abrir una transacción en la misma conexión física;
- permisos efectivos: `SELECT`/`UPDATE` sobre el estado, `SELECT`/`INSERT`/`UPDATE`
  sobre idempotencia e `INSERT` sobre auditoría;
- ausencia de una variante parcial o incompatible del esquema.

Si el gate no se satisface, devolver `RADICATION_CLOSE_ATOMICITY_UNAVAILABLE` sin
reservar idempotencia ni cambiar el radicado. `CREATE TABLE IF NOT EXISTS` no demuestra
que una tabla preexistente tenga columnas, índices, motor o permisos compatibles.

Si el proyecto necesita también SQL Server, producir el DDL equivalente en un artefacto
separado; no contaminar el archivo MySQL 5.1 con sintaxis de otro motor.

## CONTRATO HTTP

### Request

La ruta contiene la única identidad funcional aportada por el cliente:

```text
idEstadoRadicado > 0
```

Headers:

```text
Authorization: obligatorio
Idempotency-Key: obligatorio, no vacío, longitud máxima 128
```

Body mínimo:

```json
{
  "policyVersion": "1.0",
  "confirmed": true
}
```

Reglas:

- `confirmed` debe ser `true`; su finalidad es expresar la confirmación humana del
  recorrido, no sustituir autorización.
- `policyVersion` debe corresponder a una versión soportada del contrato.
- El cliente no envía estado destino, tipo de módulo, usuario, alias, tarea Workflow,
  plantilla, ruta, actividad ni permisos.
- El controller obtiene `usuarioid`, `defaulalias`, IP y `requestId` desde contexto
  confiable.

### Política

Cuando la política construya `CloseRadication`, debe devolver:

```text
NextAction.Operation = CloseRadication
NextAction.CommandUri = /api/radicacion/estados/{idEstadoRadicado}/cierre
```

La URI puede generarse de acuerdo con las convenciones del proyecto, pero no debe
provenir del frontend ni contener alias.

### Response de éxito

Definir un DTO pequeño y explícito, por ejemplo:

```text
IdEstadoRadicado
PreviousState = 0
CurrentState = 2
ClosedAtUtc
Replayed
AuditId
```

Envolverlo en el contrato `AppResponses<T>` vigente con `requestId`.

No devolver el hash del payload, detalles internos de la tabla, alias de conexión ni
excepciones.

## AUTORIZACIÓN Y REVALIDACIÓN

El comando no puede confiar en que el usuario consultó previamente la política.

Debe resolver nuevamente:

1. `usuarioid` de Gestión autenticado.
2. `defaulalias` de Radicación allowlisted.
3. Relación vigente Gestión → usuario de Radicación.
4. Registro identificado por `idEstadoRadicado`.
5. Pertenencia del registro al usuario de Radicación efectivo.
6. Plantilla y tipo documental coherentes.
7. `util_tipo_modulo_envio = 3`.
8. Política efectiva `CloseRadication`.

Reutilizar una capacidad interna compartida de autorización/política cuando sea
posible. No duplicar la matriz funcional en controller y service. Si se extrae un
resolvedor común, tanto GET como POST deben consumirlo, manteniendo el GET sin
escrituras.

La validación previa sirve para rechazar temprano, pero no autoriza la escritura. Ya
dentro de la misma conexión y transacción del cierre, leer con bloqueo la proyección
autoritativa del registro y su configuración (`SELECT ... FOR UPDATE` o abstracción
equivalente) y volver a comprobar obligatoriamente:

- que el registro continúa en estado `0`;
- que continúa perteneciendo al usuario de Radicación resuelto desde claims;
- que plantilla y tipo documental continúan relacionados;
- que `util_tipo_modulo_envio` continúa siendo `3`;
- que la política efectiva continúa siendo `CloseRadication`.

No usar la fotografía del GET ni una lectura anterior al `BEGIN` como autorización
final. Si la relación Gestión → Radicación reside en la misma base efectiva, también
revalidarla bajo la transacción; si no puede revalidarse de forma confiable, fallar
cerrado antes del `UPDATE`.

No exigir `IdTareaWorkflow > 0` para esta modalidad.

## CONCURRENCIA

La escritura autoritativa debe ser condicional:

```sql
UPDATE ra_rad_estados_modulo_radicacion
SET estado = 2
WHERE id_estado_radicado = @IdEstadoRadicado
  AND estado = 0;
```

Usar `DapperCrudEngine`/`QueryOptions` y el contrato transaccional existente; el SQL
anterior expresa la semántica, no autoriza SQL concatenado en controller o service.

Resultado requerido:

- exactamente una fila afectada: continuar;
- cero filas y replay idempotente confirmado: devolver el resultado almacenado;
- cero filas sin replay: `409 RADICATION_CLOSE_CONCURRENCY_CONFLICT`;
- más de una fila: rollback y error de integridad/configuración.

No implementar `SELECT estado; UPDATE estado` sin protección transaccional, porque dos
requests concurrentes podrían leer `0` y ambos reportar éxito.

## IDEMPOTENCIA

La intención única se compone de:

```text
idEstadoRadicado
idUsuarioGestion
operacion = CLOSE_RADICATION
Idempotency-Key
```

Calcular `payload_hash` mediante una serialización canónica que incluya como mínimo:

```text
idEstadoRadicado
idUsuarioGestion
operacion
policyVersion
confirmed
```

No usar `GetHashCode`, representación dependiente de cultura ni orden no determinista.
Usar SHA-256 y persistir el hexadecimal de 64 caracteres.

Semántica:

| Situación | Resultado |
|---|---|
| Primera intención válida | Reservar `RESERVED` dentro de la transacción. |
| Misma llave y mismo hash en `COMPLETED` | Devolver `resultado_canonico` con `Replayed = true`; no escribir nuevamente. |
| Misma llave con hash diferente | `409 RADICATION_CLOSE_IDEMPOTENCY_CONFLICT`. |
| Reserva incompatible o incompleta observable | Fallar cerrado; no asumir éxito. |
| Excepción antes del commit | Rollback de reserva, cierre y auditoría. |

Al completar:

- actualizar la reserva a `COMPLETED`;
- persistir `codigo_resultado`;
- persistir el resultado canónico necesario para replay;
- enlazar `id_cierre_auditoria`;
- actualizar `fecha_actualizacion`.

La fila `COMPLETED` y su auditoría se conservan permanentemente. No existe expiración
ni cleanup ordinario para este comando: el registro de estado sólo admite un cierre
físico exitoso. Como la reserva, el cambio de estado y la auditoría comparten una sola
transacción, una excepción hace rollback también de `RESERVED`; encontrar una reserva
durable incompleta es una inconsistencia operativa y debe fallar cerrado, sin reciclarla
automáticamente.

## AUDITORÍA

Persistir una fila append-only en `ra_cierre_radicacion_auditoria` dentro de la misma
conexión y transacción que el cambio de estado.

Campos mínimos:

- `id_estado_radicado`;
- estado anterior `0`;
- estado nuevo `2`;
- usuario de Gestión autenticado;
- usuario de Radicación relacionado;
- operación `CLOSE_RADICATION`;
- versión de política recibida;
- `requestId`;
- `Idempotency-Key`;
- `payload_hash`;
- código de resultado;
- IP de la solicitud, sanitizada;
- fecha UTC proporcionada por el servidor;
- referencia a la reserva de idempotencia.

No incluir:

- tokens JWT;
- connection strings;
- SQL;
- datos documentales;
- cuerpo completo del request;
- excepciones;
- campos libres como `detalle`, observaciones o payloads arbitrarios;
- usuario, estado o tipo de módulo suministrados por el frontend.

No crear endpoints ordinarios para actualizar o eliminar auditorías. Los permisos de
base de datos del runtime deben limitarse a `INSERT` y `SELECT` cuando la infraestructura
lo permita.

## TRANSACCIÓN

El orden esperado es:

```text
validación estructural y claims
  -> topology gate satisfecho
  -> resolver política/autorización para rechazo temprano
  -> BEGIN sobre la base efectiva de Radicación
       reservar o resolver idempotencia
       si replay COMPLETED: leer resultado y terminar sin mutaciones
       leer con bloqueo el registro y configuración efectivos
       revalidar obligatoriamente propietario, estado 0, plantilla/tipo y módulo 3
       UPDATE condicional estado 0 → 2
       INSERT auditoría append-only
       UPDATE idempotencia RESERVED → COMPLETED
     COMMIT
  -> responder éxito
```

Estas tres escrituras deben usar la misma conexión física y `IDbTransaction`:

```text
ra_rad_estados_modulo_radicacion
ra_cierre_radicacion_auditoria
ra_cierre_radicacion_idempotencia
```

Si no pueden compartir transacción, responder indisponibilidad controlada y no cerrar
el radicado.

## ERRORES

Agregar descriptores sanitizados siguiendo `ErrorCatalog` y
`ErrorResponseFactory`. Como mínimo:

| Código sugerido | HTTP | Uso |
|---|---:|---|
| `RADICATION_CLOSE_INVALID_REQUEST` | 400 | Ruta, body o llave inválidos. |
| `RADICATION_CLOSE_ACCESS_DENIED` | 403 | Claims, relación o pertenencia inválidos. |
| `RADICATION_CLOSE_NOT_FOUND` | 404 | Registro no disponible según política de exposición. |
| `RADICATION_CLOSE_POLICY_MISMATCH` | 409 | Ya no corresponde a `CloseRadication`. |
| `RADICATION_CLOSE_CONCURRENCY_CONFLICT` | 409 | Estado distinto de `0` sin replay compatible. |
| `RADICATION_CLOSE_IDEMPOTENCY_CONFLICT` | 409 | Misma llave con payload diferente. |
| `RADICATION_CLOSE_ATOMICITY_UNAVAILABLE` | 503 | No puede garantizarse una sola transacción. |
| `RADICATION_CLOSE_UNEXPECTED_ERROR` | 500 | Falla no controlada sanitizada. |

Todos los errores deben conservar `Code`, `UserMessage` y `requestId`. No exponer
`ex.Message` al cliente ni escribirlo crudo en logs. Resolver mensajes técnicos por
medio de `ErrorDescriptor` y `Sanitizacion` antes de producir respuesta o
telemetría.

## CAPAS Y RESPONSABILIDADES

### Controller

- Implementar en
  `DocuArchi.Api/Controllers/Radicacion/Terminar/CloseRadicationController.cs` con
  `[ApiController]`, `[Authorize]` y la ruta canónica exacta.
- Extraer headers, claims, IP y `requestId`.
- Validar forma básica.
- Delegar toda la ejecución al servicio/caso de uso.
- Mapear estados tipados a HTTP.
- Sin SQL, Dapper, acceso directo a repositorios ni lógica de política.
- Regla explícita del borde: no SQL, no acceso directo a repositorios y delegar a
  service/use case.

### Service

- Ubicar la implementación bajo
  `MiApp.Services/Service/Radicacion/Terminar/`, reutilizando contratos existentes
  antes de crear abstracciones nuevas.
- Orquestar autorización, política, idempotencia y transacción.
- Construir únicamente modelos confiables.
- No usar campos del cliente como autorización.
- Devolver resultado tipado.

### Repository / Unit of Work

- Ubicar persistencia y unidad de trabajo bajo
  `MiApp.Repository/Repositorio/Radicacion/Terminar/`, respetando la arquitectura
  satélite existente.
- Abrir una unidad de trabajo sobre el alias de Radicación validado.
- Ejecutar reserva/lectura bloqueante de idempotencia.
- Ejecutar actualización condicional.
- Insertar auditoría.
- Completar idempotencia.
- Confirmar o revertir todo junto.

### DI

Registrar explícitamente controller dependencies, service, resolvedor, unit of work,
repositorios y stores mediante una extensión modular, preferiblemente
`DocuArchi.Api/Infrastructure/DependencyInjection/RadicacionTerminarServiceCollectionExtensions.cs`
o la extensión canónica ya existente que revele la inspección. La convención
general exigida es
`DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`.
`Program.cs` se limita a la llamada de alto nivel
`builder.Services.Add<Modulo>(builder.Configuration)` —sustituyendo `<Modulo>` por
el nombre real confirmado—; no registrar allí dependencias específicas. Agregar
una prueba que resuelva el grafo completo.

## OBSERVABILIDAD

- Emitir logs estructurados por etapas con, cuando aplique: `requestId`,
  `usuarioId`, `idEstadoRadicado`, `stage`, `durationMs`, `errorCode`,
  `metaStatus`, `httpStatus`, `replayed` y `affectedRows`.
- Registrar inicio, autorización resuelta, política revalidada, reserva/replay de
  idempotencia, resultado del update, commit/rollback y resultado HTTP, sin duplicar
  información sensible.
- Sanitizar excepciones y datos técnicos con el patrón institucional
  `Sanitizacion`; nunca registrar `ex.Message` o stack trace crudos.
- No registrar contraseñas, tokens, cadenas de conexión, contenido de documentos,
  cuerpos completos de solicitudes ni SQL con parámetros sensibles.
- Las métricas y logs no sustituyen la auditoría transaccional de negocio.

## PRUEBAS OBLIGATORIAS

### Contrato y controller

1. `idEstadoRadicado <= 0`: `400`.
2. Falta `Idempotency-Key`: `400`.
3. Llave vacía o mayor de 128: `400`.
4. `confirmed != true`: `400`.
5. Claim ausente o inválido: `403`.
6. Respuesta exitosa conserva `requestId`.
7. No se acepta estado destino, usuario, alias o tipo de módulo desde el body.

### Política y autorización

1. Módulo 3, propietario y estado `0`: permitido.
2. Módulo 2: `409 POLICY_MISMATCH`; no llama Workflow.
3. Tipo no configurado: falla cerrado.
4. Usuario no propietario: `403`.
5. Registro inexistente: resultado tipado aprobado.
6. `IdTareaWorkflow = null/0`: módulo 3 continúa correctamente.
7. GET de política para módulo 3 devuelve `CommandUri` ejecutable.

### Estado y concurrencia

1. `estado = 0`: actualiza exactamente a `2`.
2. `estado = 2`: `409`, salvo replay idempotente confirmado.
3. Dos requests concurrentes diferentes: exactamente uno cambia el estado.
4. Cero filas afectadas: no inserta auditoría exitosa ni completa idempotencia.
5. Falla tras el update: rollback devuelve el estado a `0`.
6. Cambio de propietario, plantilla, tipo o módulo entre prevalidación y lock: rollback
   y rechazo sin cierre.
7. La lectura autoritativa dentro de la transacción usa bloqueo y no una fotografía
   previa al `BEGIN`.

### Idempotencia

1. Primera solicitud: `Completed`, `Replayed = false`.
2. Misma llave y mismo payload: mismo resultado, `Replayed = true`.
3. Misma llave y payload diferente: `409`.
4. Llaves diferentes concurrentes: una sola terminación física.
5. Replay no duplica auditoría.
6. Resultado canónico puede deserializarse.
7. El índice único coincide con la intención documentada.
8. `COMPLETED` se conserva permanentemente y continúa permitiendo replay.
9. Un rollback no deja una fila `RESERVED` durable.
10. Una `RESERVED` durable preexistente falla cerrado y no se recicla.

### Auditoría

1. Éxito genera exactamente una fila.
2. Registra estados `0` y `2`.
3. Registra ambos usuarios resueltos por backend.
4. Registra `requestId`, llave, hash, IP y fecha UTC.
5. No registra tokens ni información sensible.
6. Error o rollback no deja auditoría de éxito huérfana.
7. No escribe `wf_log_workflow`, `ra_log_respuesta_radicado` ni `logdocuarchi`.
8. El esquema no contiene `detalle` ni otro campo libre para payload arbitrario.

### Base de datos MySQL 5.1

Validar en una base desechable:

1. El DDL ejecuta sin JSON, `CHECK`, `utf8mb4`, columnas generadas ni `DATETIME(6)`.
2. Ambas tablas usan InnoDB.
3. La segunda ejecución del DDL no falla.
4. Existen PK, índice único e índices operativos definidos.
5. La FK entre las dos tablas nuevas es válida.
6. El usuario runtime posee los permisos mínimos necesarios.
7. El topology gate rechaza tabla ausente, columna faltante, índice incorrecto, motor
   distinto de InnoDB o permiso insuficiente.
8. El contrato no contiene `fecha_expiracion`, índice de cleanup ni eliminación
   ordinaria de idempotencia completada.

## VERIFICACIÓN TÉCNICA

Ejecutar como mínimo:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RadicationCompletionPolicy"

dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~CloseRadication"
```

Ejecutar el build focal de los proyectos modificados. Para las pruebas de integración,
usar solamente infraestructura desechable o autorizada; nunca cerrar un radicado de
producción.

Reportar comandos, proyectos, conteos de pruebas, omitidas y cualquier limitación de
infraestructura.

## DOCUMENTACIÓN TÉCNICA

Antes de crear archivos, ubicar documentación existente con `rg` y confirmar la ruta
aprobada del Jira que implementa este prompt. Actualizar documentación existente; no
crear una narrativa paralela. Si no existe una ruta aprobada o no puede determinarse
el Jira, solicitar ruta al usuario y detener la creación documental. La convención
general obligatoria es
`Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/`;
una vez confirmado el Jira, la estructura concreta esperada para este cambio es:

```text
Docs/Radicacion/Terminar/Core/<JIRA>-close-radication/
  01-Resumen.md
  02-Cambios-Tecnicos.md
  04-Funciones.md
  05-Contratos-Api.md
  05-Pruebas.md
  06-Documento-Tecnico-Frontend.md
  08-Observabilidad.md
  Diagramas/01-Casos-De-Uso.md
  Diagramas/02-Secuencia.md
  Diagramas/03-Estados.md
  Diagramas/04-Clases.md
```

Actualizar como mínimo esos archivos para incluir:

- contrato HTTP;
- relación con la política;
- matriz de autorización;
- transición `0 → 2`;
- idempotencia y replay;
- auditoría append-only;
- transacción y rollback;
- errores;
- DDL MySQL 5.1;
- contrato frontend;
- funciones nuevas o modificadas, con propósito, parámetros, retorno y errores;
- observabilidad, campos estructurados y reglas de sanitización;
- diagramas de casos de uso, secuencia, estados y clases coherentes con el código;
- evidencia de que Workflow no participa.

`05-Contratos-Api.md` debe documentar request, headers, respuestas, códigos y
ejemplos sanitizados. `06-Documento-Tecnico-Frontend.md` debe fijar el contrato que
consume frontend sin trasladarle decisiones de autorización. `05-Pruebas.md` debe
registrar comandos y resultados verificables.

## CRITERIOS DE ACEPTACIÓN

- Existe `POST /api/radicacion/estados/{idEstadoRadicado}/cierre` autenticado.
- La política `CloseRadication` devuelve su `CommandUri`.
- Sólo módulo 3, propietario efectivo y estado `0` pueden cerrar.
- No se exige ni crea una tarea Workflow.
- El único cambio de negocio es `estado 0 → 2`.
- La actualización, auditoría e idempotencia comparten transacción.
- La autorización y política se revalidan bajo bloqueo dentro de esa transacción.
- Un replay compatible devuelve el resultado original sin duplicar escrituras.
- Una concurrencia distinta devuelve `409`.
- La auditoría registra evidencia suficiente sin campos ficticios de documento o
  Workflow.
- El DDL es compatible con MySQL 5.1 e idempotente para tablas ausentes.
- Idempotencia completada y auditoría se conservan permanentemente, sin cleanup
  contradictorio con la FK.
- El topology gate impide cerrar sobre un esquema o permisos incompatibles.
- No se modifica el motor probado de terminación Workflow.
- Build y pruebas focales finalizan correctamente.

## FUERA DE ALCANCE

- Terminar tareas Workflow.
- Seleccionar conectores Ruta/Flujo.
- Implementar `Enviar a gestión`.
- Crear tareas faltantes.
- Enviar correos o eventos Workflow.
- Reabrir un radicado cerrado.
- Borrar o modificar auditorías.
- Reutilizar `estado = 2` como éxito cuando no existe replay compatible.
- Modificar frontend en este ticket backend.
- Ejecutar el DDL o pruebas contra producción.

## ENTREGABLE FINAL

Entregar:

1. Archivos modificados por repositorio.
2. Contrato OpenAPI final.
3. Evidencia de autorización y política revalidada.
4. Evidencia del `UPDATE` condicional y filas afectadas.
5. Evidencia de una sola transacción para las tres escrituras.
6. Pruebas de concurrencia, replay, conflicto y rollback.
7. Evidencia de auditoría sin datos ficticios ni sensibles.
8. Resultado de validación del DDL MySQL 5.1.
9. Resultados de build y pruebas focales.
10. Riesgos residuales y decisiones que requieran aprobación.
