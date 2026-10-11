# PROMPT-13-BE-CIERRE-BRECHAS-INTEGRIDAD-EDICION-EXPEDIENTE

## Propósito de esta revisión

Este prompt es una corrección diferencial sobre el código ya integrado de edición de expedientes. No debe reimplementar el FIX original ni reabrir el cambio OpenSpec archivado `correccion-integridad-edicion-expediente`.

Debe ejecutarse mediante una nueva clave Jira y un nuevo cambio OpenSpec, desde un worktree limpio basado en `origin/main`:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive
```

No ejecutar `orchestrate:new` pasando esta ruta como argumento. El comando recibe una clave Jira cuya descripción debe contener este alcance.

## Contexto

Este trabajo es un FIX sobre APIs críticas ya existentes y consumidas por frontend. La primera corrección fue integrada y archivada; esta nueva tarea solo cierra brechas verificadas contra el código as-built. Debe conservar rutas, wrapper institucional, reglas legacy, atomicidad y compatibilidad JSON.

## Objetivo

Cerrar de forma focal las brechas residuales del responsable histórico, catálogo de errores, OpenAPI, resultado posterior al commit, observabilidad, pruebas MySQL y documentación, demostrando que no se alteran estado, autorregistro, permisos, creación ni identidad contextual de ciclos.

## Rol esperado

Actúa como arquitecto y desarrollador backend senior .NET 10, especialista en Dapper, MySQL legacy, concurrencia optimista, contratos REST, OpenAPI y pruebas de integración.

Primero verifica el código as-built de `origin/main`. Trata el comportamiento ya implementado como baseline protegido. Realiza solamente los cambios necesarios para cerrar las brechas enumeradas en este documento.

## Endpoints en alcance

```http
GET /api/gestion-expedientes/{idExpediente}/edit-model
PUT /api/gestion-expedientes/{idExpediente}
```

No crear endpoints paralelos ni modificar rutas públicas.

Ruta física canónica del controller:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/GestorDocumental/Expedientes/
```

El controller debe cumplir literalmente: no SQL, no acceso directo a repositories y delegar a service o delegar a use case. Debe conservar `[ApiController]`, `[Authorize]` y `ActionResult<AppResponses<T>>`.

## Repositorios propietarios

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore
```

`DocuArchiCore` contiene únicamente coordinación, OpenSpec y documentación técnica. No agregar allí código productivo ni nuevas pruebas C# de esta corrección. No modificar `MiApp.Models` ni `DocuArchiCore.Abstractions` salvo evidencia técnica indispensable y documentada.

## Baseline implementado y protegido

El código integrado ya contiene las siguientes decisiones. Deben conservarse mediante pruebas de regresión:

1. `expediente_archivo.ESTADO_EXPEDIENTE` es el estado funcional autoritativo.
2. Solo `ESTADO_EXPEDIENTE = 1` permite edición.
3. `ESTADO_ARCHIVO_EXPEDIENTE` no participa en la decisión de edición.
4. `IdAutoRegistro != 0` bloquea precarga editable y actualización manual.
5. El manager puede participar en propiedad/autorización, pero no puede saltarse estado cerrado ni autorregistro.
6. El organigrama de la precarga se deriva desde `CODIGO_AREA_TRD` mediante `areas_depart_radicacion` y debe ser único y positivo.
7. `areasIniciales` se carga usando el organigrama derivado.
8. `IdResponsable = null` conserva nombre e identificación persistidos; no significa eliminar responsable.
9. `RowVersion` es obligatoria, opaca y se decodifica en service/use case.
10. El repository recibe una versión tipada y ejecuta un único `UPDATE` condicionado por `ID_EXPEDIENTE + fecha_registro`.
11. Cero filas afectadas producen `EXPEDIENTE_EDIT_CONCURRENCY`, HTTP 409 y no insertan `ra_log_expediente`.
12. La actualización y el log funcional comparten transacción.
13. La identidad de ciclo continúa siendo `(IdInstrumento, IdCiclo)` y los ciclos contextualizados conservan `IdTipoInstrumento` y `TipoInstrumento`.
14. Los controllers mantienen `[ApiController]`, `[Authorize]` y `ActionResult<AppResponses<T>>` y delegan al service/use case.
15. La inyección permanece en `GestionExpedientesServiceCollectionExtensions`; no registrar dependencias específicas en `Program.cs`.

## Patrones arquitectónicos obligatorios

- Repository: conservar `DapperCrudEngine`, `IDapperCrudTransactionalEngine`, `QueryOptions` y parámetros; prohibido concatenar SQL o introducir acceso alterno directo.
- Errores: mantener el patrón institucional `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Contrato público de error: mantener `AppResponses<T>`, `requestId`, `Code` y `UserMessage` seguro en errores y metadata aplicable.
- Prohibido devolver `ex.Message` crudo, stack trace, SQL, rutas físicas, secretos o connection strings al frontend.
- No ex.Message crudo hacia frontend; usar mensaje sanitizado y `UserMessage`.
- DI: todo registro nuevo o modificado permanece en el extension method modular `GestionExpedientesServiceCollectionExtensions`.
- `Program.cs` se limita a la llamada de alto nivel `builder.Services.AddGestionExpedientes(builder.Configuration)`; no registrar allí dependencias específicas.

Rutas y forma empresarial exigidas para DI:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
builder.Services.Add<Modulo>(builder.Configuration)
```

## Brechas confirmadas que sí deben corregirse

### 1. Contrato incompleto del responsable histórico

El repository conserva `NombreResponsable` e `IdentificacionResponsable`, y el PUT preserva ambos cuando `IdResponsable = null`. Sin embargo, `ExpedienteDetalleDto`, usado por `edit-model`, no publica `identificacionResponsable` y el mapper solo expone el nombre.

Corrección requerida:

- agregar `identificacionResponsable` de forma aditiva y nullable al contrato devuelto por `edit-model`;
- mapear el valor persistido sin inventarlo ni resolverlo desde el navegador;
- conservar compatibilidad de todos los consumidores de `ExpedienteDetalleDto`;
- no renombrar ni eliminar propiedades JSON existentes;
- no convertir `null` en una orden de eliminación.

Si el DTO compartido afecta otros endpoints, demostrar mediante pruebas de serialización que el cambio es aditivo. No crear una estructura paralela incompatible solo para ocultar la brecha.

### 2. Código funcional de responsable ausente

El catálogo no contiene `EXPEDIENTE_EDIT_RESPONSIBLE_INVALID`. Un `IdResponsable > 0` inexistente o inactivo termina actualmente como referencia genérica inválida.

Corrección requerida:

- incorporar `EXPEDIENTE_EDIT_RESPONSIBLE_INVALID` al catálogo/factory institucional;
- diferenciar responsable inválido de instrumento, clasificación u otra referencia inválida;
- mantener `IdResponsable = null` como preservación válida;
- mapear el código a HTTP 422, salvo convención institucional demostrada diferente;
- agregar pruebas de catálogo, factory, service y controller.

### 3. OpenAPI incompleto

`GET edit-model` puede devolver `EXPEDIENTE_EDIT_ORGANIZATION_INVALID` con HTTP 422, pero Swagger no declara actualmente esa respuesta.

Corrección requerida:

- declarar HTTP 422 y `AppResponses<ExpedienteEditModelDto>` para `edit-model`;
- documentar `rowVersion` como obligatorio y opaco en PUT;
- documentar HTTP 409 para versión vencida;
- mantener sin cambios los códigos y wrappers ya publicados;
- verificar el documento OpenAPI generado, no únicamente los atributos fuente.

### 4. Resultado ambiguo después del commit

`ExpedienteWriteRepository.UpdateAsync` confirma la transacción y después ejecuta `GetForEditAsync` para recuperar `CodigoUnico`. Si esa lectura falla, el service puede responder `EXPEDIENTE_EDIT_FAILED` aunque la escritura y el log ya hayan quedado confirmados.

Corrección requerida:

- no ejecutar una lectura imprescindible después del `Commit` para construir el resultado exitoso;
- construir `ExpedienteEditResult` con valores conocidos y validados antes de confirmar la transacción;
- mantener el resultado explícito `actualizado`, `conflicto` o `fallo técnico`;
- no convertir un éxito confirmado en error por una consulta posterior;
- no ampliar la transacción ni introducir un segundo UPDATE;
- probar que después del commit no se invoca `GetForEditAsync`.

### 5. Observabilidad incompleta

Los logs actuales no garantizan en todos los caminos los campos requeridos y registran la excepción completa sin una política de sanitización explícita.

Corrección requerida:

- registrar de forma estructurada `requestId`, `usuarioId` cuando esté disponible, `stage`, `durationMs`, `errorCode`, `metaStatus` y `httpStatus`;
- cubrir éxito, error funcional, acceso denegado, concurrencia y fallo técnico;
- no registrar `rowVersion`, passwords, tokens, claims completos, connection strings, alias físico, SQL, contenido documental ni rutas sensibles;
- conservar diagnóstico interno útil mediante una sanitización explícita;
- nunca propagar `ex.Message`, SQL o stack trace al contrato público;
- prohibir logs de SQL sensible y sanitizar excepciones antes de registrar detalles técnicos;
- agregar pruebas sobre el contrato público y, cuando sea razonable, sobre los campos estructurados.

### 6. Evidencia de pruebas insuficiente

La prueba focal existente usa un engine y una conexión falsos. Es útil como prueba unitaria, pero no demuestra el comportamiento real de Dapper/MySQL ni dos actualizaciones concurrentes.

Corrección requerida:

- crear pruebas en los repositorios propietarios, no en `DocuArchiCore`;
- agregar una prueba de integración desechable con MySQL compatible, preferiblemente Testcontainers;
- no usar bases de tenant, QA compartida ni datos persistentes;
- ejecutar dos actualizaciones realmente concurrentes con el mismo token;
- comprobar exactamente un éxito y un `EXPEDIENTE_EDIT_CONCURRENCY`;
- comprobar una sola actualización de datos y un solo log funcional;
- comprobar rollback conjunto si falla la inserción del log;
- documentar versión de MySQL, precisión de `fecha_registro` y estrategia de limpieza;
- la ausencia de Docker puede documentarse como bloqueo local, pero no sustituye la evidencia exigida en CI.
- agregar o actualizar E2E focal en `Tools/e2e-agent`; si el ambiente impide ejecutarlo, registrar una justificación formal, reproducible y aprobada, sin declararlo aprobado.
- ejecutar `e2e:inventory` o una exploración E2E equivalente y registrar la evidencia de la decisión antes de crear o modificar escenarios.

### 7. Documentación contradictoria o incompleta

La documentación canónica todavía contiene afirmaciones como “validar `rowVersion` si viene informado”, aunque el token ya es obligatorio. La revisión anterior tampoco actualizó todos los documentos requeridos.

Por tratarse de un FIX, primero ubicar documentación existente y actualizar documentación existente. Si la ruta canónica no se encuentra, solicitar ruta al usuario antes de crear otra estructura. Patrón empresarial de referencia:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
```

En este repositorio los nombres históricos `03-Cambios-Tecnicos.md` y `07-Pruebas.md` corresponden funcionalmente a los nombres esperados por el estándar `02-Cambios-Tecnicos.md` y `05-Pruebas.md`. Actualizar los archivos canónicos existentes; no crear duplicados solo para cambiar la numeración.

Actualizar, según corresponda al cambio real:

```text
Docs/GestorDocumental/Expedientes/Core/SCRUM-402-editar-expediente/01-Resumen.md
Docs/GestorDocumental/Expedientes/Core/SCRUM-402-editar-expediente/03-Cambios-Tecnicos.md
Docs/GestorDocumental/Expedientes/Core/SCRUM-402-editar-expediente/04-Funciones.md
Docs/GestorDocumental/Expedientes/Core/SCRUM-402-editar-expediente/05-Contratos-Api.md
Docs/GestorDocumental/Expedientes/Core/SCRUM-402-editar-expediente/06-Documento-Tecnico-Frontend.md
Docs/GestorDocumental/Expedientes/Core/SCRUM-402-editar-expediente/07-Pruebas.md
Docs/GestorDocumental/Expedientes/Core/SCRUM-402-editar-expediente/08-Observabilidad.md
Docs/GestorDocumental/Expedientes/Core/SCRUM-402-editar-expediente/09-Riesgos-Y-Compatibilidad.md
Docs/GestorDocumental/Expedientes/Core/SCRUM-402-editar-expediente/10-Flujo-Tecnico-Operacion.md
Docs/GestorDocumental/Expedientes/Core/SCRUM-402-editar-expediente/Diagramas/01-Casos-De-Uso.md
Docs/GestorDocumental/Expedientes/Core/SCRUM-402-editar-expediente/Diagramas/02-Secuencia.md
Docs/GestorDocumental/Expedientes/Core/SCRUM-402-editar-expediente/Diagramas/03-Estados.md
Docs/GestorDocumental/Expedientes/Core/SCRUM-402-editar-expediente/Diagramas/04-Clases.md
```

No afirmar cobertura que no exista. Separar claramente pruebas unitarias, integración con MySQL, contrato HTTP y E2E.

`04-Funciones.md` debe documentar funciones, parámetros, retorno y errores, además de ruta, repositorio, clase, firma, validaciones, dependencias, observabilidad y pruebas.

## Pruebas obligatorias de regresión

Como mínimo deben quedar automatizados en repositorios propietarios:

1. `ESTADO_EXPEDIENTE = 1` permite edición con `ESTADO_ARCHIVO_EXPEDIENTE = 0`.
2. `ESTADO_EXPEDIENTE = 1` continúa editable con `ESTADO_ARCHIVO_EXPEDIENTE = 1`.
3. Estado funcional `0`, desconocido, nulo o diferente de `1` falla cerrado.
4. Autorregistro positivo bloquea precarga editable y PUT, incluso para manager.
5. Área válida resuelve un organigrama único, positivo y carga `areasIniciales`.
6. Área sin organigrama o con relación ambigua devuelve `EXPEDIENTE_EDIT_ORGANIZATION_INVALID` y HTTP 422.
7. Responsable histórico no resoluble devuelve `idResponsable = null`, nombre e identificación persistidos.
8. PUT con `idResponsable = null` conserva nombre e identificación.
9. Responsable activo positivo reemplaza nombre e identificación con valores resueltos por backend.
10. Responsable inexistente o inactivo devuelve `EXPEDIENTE_EDIT_RESPONSIBLE_INVALID` y HTTP 422.
11. Identificación duplicada no selecciona arbitrariamente un responsable.
12. PUT sin `rowVersion` y con token mal formado se rechaza sin escritura.
13. Dos PUT concurrentes con la misma versión producen exactamente un éxito y un conflicto.
14. El conflicto no inserta log funcional.
15. Éxito confirma actualización y log juntos; fallo del log revierte ambos.
16. Una lectura posterior no puede transformar una actualización confirmada en error.
17. Swagger declara 422 para `edit-model`, 400 para token inválido y 409 para concurrencia.
18. El JSON de `edit-model` incluye `identificacionResponsable` sin retirar campos existentes.
19. Los ciclos mantienen valores positivos y la identidad `(IdInstrumento, IdCiclo)`.
20. `create-model` y las reglas de creación no cambian como efecto lateral.

## Restricciones antirregresión

- No cambiar esquema de base de datos.
- No cambiar rutas, verbos HTTP ni wrapper `AppResponses<T>`.
- No usar `ESTADO_ARCHIVO_EXPEDIENTE` para autorizar edición.
- No relajar estado, autorregistro, propiedad, permisos generales ni permisos de nivel.
- No permitir que manager ignore estado cerrado o autorregistro.
- No confiar en nombres, estado, propietario, permisos o responsable enviados por frontend.
- No borrar responsable histórico por omisión.
- No reemplazar el UPDATE atómico por `SELECT` seguido de `UPDATE` solo por ID.
- No modificar la creación de expedientes.
- No alterar el contrato contextual de ciclos.
- No reabrir ni cerrar expedientes como efecto lateral.
- No crear código o pruebas C# en `DocuArchiCore`.
- No reutilizar el cambio OpenSpec archivado ni la rama anterior.
- No trabajar sobre un checkout con cambios locales ajenos; usar worktrees limpios desde `origin/main`.

## Restricciones críticas

- Implementación estrictamente diferencial: si el código actual ya satisface un requisito, agregar evidencia o prueba; no reescribirlo.
- Detenerse ante cualquier cambio que altere rutas, esquema, autorización, creación o ciclos fuera de las brechas enumeradas.
- No mezclar archivos locales de otras tareas ni ejecutar mutaciones sobre bases compartidas.
- No publicar ni mergear si fallan las pruebas de regresión, el contrato OpenAPI o la integración MySQL requerida.
- No presentar como resuelta una brecha sustentada únicamente por mocks cuando el criterio exige infraestructura real.

## Validación multi-repositorio

Orden recomendado de integración:

```text
MiApp.DTOs
  -> MiApp.Repository
  -> MiApp.Services
  -> DocuArchi.Api
  -> DocuArchiCore (documentación/OpenSpec)
```

Antes de publicar:

- comparar cada diff contra `origin/main`;
- confirmar que solo existen cambios del alcance declarado;
- compilar cada repositorio propietario;
- ejecutar pruebas unitarias, integración MySQL y contrato HTTP;
- validar OpenSpec en modo estricto;
- verificar el OpenAPI generado;
- documentar cualquier bloqueo sin presentarlo como cumplimiento.

`MiApp.Models` y `DocuArchiCore.Abstractions` deben declararse `no_code_change` si no existe una necesidad demostrada.

## Criterios de aceptación

1. La corrección ya integrada de estado, autorregistro, organigrama y concurrencia permanece sin regresiones.
2. `edit-model` expone nombre e identificación histórica del responsable.
3. `IdResponsable = null` continúa preservando ambos valores en PUT.
4. Responsable positivo inválido produce código específico y HTTP estable.
5. `edit-model` documenta y devuelve correctamente HTTP 422 para organización inválida.
6. Un commit exitoso no puede terminar reportado como fallo por una lectura posterior.
7. Observabilidad contiene los campos definidos y no filtra información sensible.
8. La concurrencia queda demostrada con MySQL real y dos operaciones simultáneas.
9. Actualización y log mantienen atomicidad en éxito y rollback.
10. Los veinte escenarios de regresión tienen evidencia trazable o un bloqueo explícito aprobado.
11. No cambian creación, rutas, esquema, permisos ni contrato contextual de ciclos.
12. La documentación coincide con el código y no contiene afirmaciones obsoletas.

## Entregable final

Entregar:

- archivos modificados agrupados por repositorio;
- tabla `brecha -> causa -> corrección -> prueba`;
- contrato JSON final de `edit-model` y PUT;
- documento OpenAPI generado o evidencia equivalente;
- resultado de build y pruebas por repositorio;
- evidencia de concurrencia real MySQL;
- evidencia de rollback ante fallo del log;
- comparación antirregresión de rutas, DTOs, estado, autorregistro, ciclos y create-model;
- riesgos residuales y decisiones no verificables, sin declarar como implementado aquello que no tenga prueba.
