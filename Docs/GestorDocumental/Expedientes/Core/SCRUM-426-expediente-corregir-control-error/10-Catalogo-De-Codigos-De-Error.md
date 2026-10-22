# Catálogo de códigos de error — API de creación de expedientes

Aplica a `POST /api/gestion-expedientes`, implementación SCRUM-426. Complementa el [contrato API](05-Contratos-Api.md). No es un catálogo de todas las APIs ni del endpoint de edición.

## Cómo interpretar la respuesta

| Campo | Significado y uso |
|---|---|
| `message` | Conserva el código público existente en las respuestas construidas por `CrearExpedienteErrorResponseFactory`. |
| `errors[].Code` | Identificador público del error para el consumidor. |
| `errors[].UserMessage` | Mensaje funcional que debe mostrar la interfaz. Puede ser más específico que el texto predeterminado del catálogo. |
| `meta.Metadata.TechnicalCode` | Identifica el punto técnico del fallo cuando hay diagnóstico de infraestructura. No reemplaza el código público. |
| `meta.Metadata.TechnicalDetail` | Descripción segura del fallo y, cuando puede clasificarse, de su causa. Se construye con vocabulario controlado, máximo 300 caracteres; no incluye texto crudo del proveedor. |
| `meta.Metadata.Stage` / `Operation` | Etapa y operación conocidas. Se omiten si no son reconocidas. |
| `meta.RequestId` | Permite buscar el evento correspondiente en el log del backend. |

Ejemplo de interpretación: `EXPEDIENTE_CREATE_FAILED` significa que la creación terminó con un fallo técnico. Por sí solo no permite afirmar que faltó una columna o que falló MySQL. `TechnicalCode=EXPEDIENTE_LOOKUP_FAILED` sitúa el fallo en una consulta de referencias; un detalle clasificado de columna no disponible aporta una causa más específica. La causa original se conserva internamente y no se serializa.

Las causas de las tablas siguientes son posibilidades para orientar la investigación, salvo cuando se señale evidencia concreta. Un código no demuestra por sí solo todas esas causas ni garantiza rollback exitoso.

## Códigos públicos de la fábrica de errores

| `errors[].Code` | HTTP | Significado / posibles motivos | Qué revisar |
|---|---|---|---|
| `EXPEDIENTE_CREATE_FORBIDDEN` | 403 | El usuario no tiene permiso para registrar expedientes. | Permiso efectivo `GA_REGISTRA_EXPEDIENTES` de la identidad autenticada. |
| `EXPEDIENTE_SCOPE_FORBIDDEN` | 403 | El organigrama o área están fuera del alcance autorizado, o no fue posible validar ese alcance por el camino de autorización controlado. | Claims y alcance resuelto por la política; no ampliar permisos desde el payload. |
| `EXPEDIENTE_CONTEXT_INVALID` | 400 | No se pudo resolver el contexto autenticado necesario. | Identidad, empresa y contexto obtenidos de los claims. No equivale al 401 del middleware JWT. |
| `EXPEDIENTE_NAME_INVALID` | 400 | El nombre excede la longitud admitida por la validación efectiva. | `ValidateRequest`: máximo 70 caracteres; omitido, vacío o espacios permite autogeneración. Véase la diferencia del texto predeterminado indicada abajo. |
| `EXPEDIENTE_ALIAS_INVALID` | 400 | El alias normalizado supera 120 caracteres. | Longitud del alias después de `Trim`. |
| `EXPEDIENTE_REQUEST_INVALID` | 400 | Identificadores requeridos o informados no positivos; también se usa para identificación del solicitante demasiado larga. | Campo y `UserMessage` concreto: identificadores positivos, opcionales nulos o positivos; identificación del solicitante hasta 60 caracteres. |
| `EXPEDIENTE_DATES_INVALID` | 400 | Fechas fuera del rango admitido, final anterior a inicial o cálculo de retención fuera de rango. | Fechas extremas y resultado del cálculo de retención. |
| `EXPEDIENTE_FOLIOS_INVALID` | 400 | Número de folios negativo. | Enviar cero, positivo o el valor opcional admitido por el contrato. |
| `EXPEDIENTE_INSTRUMENT_NOT_FOUND` | 404 | Instrumento inexistente o inactivo. | Identificador, existencia y estado del instrumento. |
| `EXPEDIENTE_CLASSIFICATION_INVALID` | 422 | Serie o subserie incompatibles con la clasificación solicitada. | Relación entre instrumento, área, serie y subserie. |
| `EXPEDIENTE_RETENTION_NOT_CONFIGURED` | 422 | Falta la retención obligatoria para la serie o subserie. | Configuración TRD/TVD aplicable y ciclo solicitado. |
| `EXPEDIENTE_REFERENCE_INVALID` | 422 | Una referencia no existe, está inactiva o es incompatible. | Catálogos y relaciones consultadas por el lookup; no implica un defecto SQL. |
| `EXPEDIENTE_CREATE_FAILED` | 500 | Fallo técnico de creación o código no reconocido que la fábrica convierte al fallback. | `Metadata`, `RequestId` y log correlacionado. No atribuir automáticamente el fallo a la base de datos. |

El middleware JWT puede responder 401 antes del caso de uso y DataAnnotations puede producir `ValidationProblemDetails` antes de esta fábrica. Esas respuestas no garantizan la misma estructura ni un código de esta tabla. `EXPEDIENTE_CREATED` corresponde al éxito 201, no a un error.

### Particularidades del código vigente

- El descriptor predeterminado de `EXPEDIENTE_NAME_INVALID` todavía dice obligatorio/máximo 120, mientras que el caso de uso valida 70 y admite autogeneración; en ese camino envía un `UserMessage` específico que sustituye el predeterminado. El texto del descriptor no debe usarse como especificación de validación.
- `ValidateRequest` devuelve internamente `EXPEDIENTE_RESPONSIBLE_INVALID` si el nombre del responsable supera 255 caracteres o su identificación supera 120, después de normalizar. Ese código no está registrado en `CrearExpedienteErrorCatalog`: `Resolve` selecciona `EXPEDIENTE_CREATE_FAILED`, conserva el mensaje específico mediante el override y usa el descriptor HTTP 500. No se documenta como un 400 público implementado ni como un nuevo `TechnicalCode`. Esta diferencia se registra para revisión; la documentación no modifica ese comportamiento.
- La fábrica solo incluye `Metadata` si el descriptor es de infraestructura y recibe un diagnóstico; un HTTP 500 no garantiza por sí solo la presencia de `Metadata`.

## Códigos técnicos de `meta.Metadata`

En estos fallos técnicos del POST, el código público normalmente sigue siendo `EXPEDIENTE_CREATE_FAILED`, HTTP 500. La operación indica dónde se observó el fallo; el detalle seguro y los logs permiten precisar la causa disponible.

| `TechnicalCode` | Etapa / operación | Significado y posibles causas | Qué revisar |
|---|---|---|---|
| `EXPEDIENTE_CONNECTION_FAILED` | `transaction` / `open-connection` | No se pudo abrir la conexión de datos; conectividad, acceso o disponibilidad pueden impedirlo. | Disponibilidad del servidor y configuración autorizada de conexión, sin divulgar credenciales. |
| `EXPEDIENTE_TRANSACTION_BEGIN_FAILED` | `transaction` / `begin-transaction` | No se pudo iniciar la transacción. | Estado de la conexión y capacidad del proveedor para comenzar la transacción. |
| `EXPEDIENTE_SEQUENCE_UNAVAILABLE` | `transaction` / `read-sequence` | No se pudo obtener y bloquear el consecutivo; puede fallar la lectura o no obtenerse el resultado esperado. | Configuración del contador, esquema y detalle de proveedor clasificado. |
| `EXPEDIENTE_INSERT_FAILED` | `transaction` / `insert-expediente` | Falló la inserción o su resultado no permitió continuar. | Restricciones, capacidad de columnas, acceso y resultado de inserción. |
| `EXPEDIENTE_SEQUENCE_UPDATE_FAILED` | `transaction` / `update-sequence` | No se pudo actualizar el contador o no se cumplió el resultado esperado del compare-and-set. | Fila de consecutivo, valor esperado, bloqueo y resultado de actualización. |
| `EXPEDIENTE_LOG_FAILED` | `transaction` / `insert-audit` | Falló la escritura de auditoría o su resultado. | Esquema y restricciones de auditoría; estado del rollback de la transacción. |
| `EXPEDIENTE_XML_FAILED` | `transaction` / `initialize-xml` | Falló la inicialización o escritura del índice XML; puede corresponder a acceso, E/S u otro fallo no más específico. | Almacenamiento, permisos del proceso, detalle seguro y compensación. |
| `EXPEDIENTE_XML_BASE_PATH_NOT_FOUND` | `transaction` / `initialize-xml` | La ubicación base del índice XML no existe o no está disponible según la comprobación del filesystem. | Ruta configurada, montaje y acceso del proceso. No atribuirlo solo a un directorio borrado. |
| `EXPEDIENTE_XML_PATH_INVALID` | `transaction` / `initialize-xml` | La ubicación calculada no supera la guarda de ruta. | Construcción y contención de la ruta dentro de la base permitida; no desactivar la guarda. |
| `EXPEDIENTE_XML_ALREADY_EXISTS` | `transaction` / `initialize-xml` | El XML de destino ya existe. | Expediente y archivo relacionados antes de repetir; no sobrescribir o borrar automáticamente. |
| `EXPEDIENTE_COMMIT_FAILED` | `transaction` / `commit` | No se pudo confirmar el resultado del commit. La persistencia puede quedar incierta. | Consultar expediente, contador, auditoría y XML antes de reintentar; no asumir reversión. |
| `EXPEDIENTE_LOOKUP_FAILED` | `lookup` / `resolve-lookup` | Falló una consulta de referencias; distinto de una referencia de negocio inválida. | Esquema, acceso y detalle seguro de la consulta. |
| `EXPEDIENTE_RESOURCES_RELEASE_FAILED` | `transaction` / `release-resources` | La escritura fue confirmada, pero falló la liberación de recursos. | Consultar lo persistido y revisar liberación de conexión/transacción antes de repetir POST. |
| `EXPEDIENTE_TECHNICAL_FAILURE` | Contexto reconocido disponible | Fallback cuando no existe un código técnico reconocido. Puede ocurrir al resolver identidad, alcance, instrumento, retención, lookup o creación. | `Stage`, `Operation` disponibles y log con el mismo `RequestId`; no inferir una causa desconocida. |

El fallback acepta las operaciones conocidas `resolve-identity`, `resolve-scope`, `read-instrument`, `read-retention`, `calculate-retention`, `resolve-lookup` y `create-expediente`. Las etapas admitidas son `authorize`, `scope`, `retention`, `lookup` y `transaction`. Los valores no reconocidos se omiten.

## Detalles de causa clasificados

Se recorre la cadena principal de excepciones. Para MySQL se usa `MySqlException.Number`; no se interpreta su mensaje libre. La siguiente frase se agrega al detalle de la operación cuando se reconoce la causa:

| Número MySQL | Interpretación | Texto seguro agregado |
|---|---|---|
| 1054 | Columna no disponible. | Una columna requerida no está disponible en el esquema. |
| 1146 | Tabla no disponible. | Una tabla requerida no está disponible en el esquema. |
| 1044, 1045, 1142, 1143 | Acceso rechazado. | El proveedor rechazó el acceso necesario a los datos. |
| 1062 | Restricción de unicidad. | La escritura encontró una restricción de unicidad. |
| 1451, 1452 | Relación de integridad incumplida. | La escritura incumplió una relación de integridad. |
| 1406 | Valor demasiado largo. | Un valor excede la capacidad de una columna. |
| 1205, 1213 | Conflicto de concurrencia. | La base de datos detectó un conflicto de concurrencia. |

Si no hay una causa MySQL reconocida, se busca una causa principal de tipo `UnauthorizedAccessException`, `IOException`, `TimeoutException` u `OperationCanceledException` y se agrega una descripción controlada de acceso rechazado, entrada/salida, tiempo agotado o cancelación. Otros números o tipos no generan una causa inventada.

## Fallos secundarios y recuperación

| Indicador | Dónde aparece | Significado |
|---|---|---|
| `RollbackFailed` | `Metadata` solo si es `true`; también en log. | Falló el intento de revertir la transacción. Verificar persistencia; el fallo principal permanece. |
| `CompensationFailed` | `Metadata` solo si es `true`; también en log. | Falló la compensación del XML. Verificar coherencia entre base de datos y archivos. |
| `CleanupFailed` | Solo en log. | Falló alguna limpieza o liberación secundaria. No reemplaza el código del fallo principal. |

La ausencia de los indicadores no demuestra atomicidad distribuida entre SQL y XML ni resuelve la incertidumbre de un commit fallido. No se indica reintento automático del POST.

## Ejemplos reales y fuentes

El [E2E real](evidencias/scrum426/live-diagnostics.json) capturó cinco errores: lookup MySQL 1054, lectura de consecutivo MySQL 1054, inserción rechazada, auditoría rechazada y base XML ausente. En todos conservó `EXPEDIENTE_CREATE_FAILED` y distinguió la operación en `Metadata`. También comprobó dos controles 201, SQL y XML. Esto no implica que todos los códigos del catálogo hayan sido provocados en ese E2E.

Las respuestas de [causa desconocida](evidencias/scrum426/http-unknown.json) y [commit con fallos secundarios](evidencias/scrum426/http-cleanup.json) provienen de pruebas HTTP Production con persistencia doblada explícitamente; no se presentan como fallos reales de commit de MySQL. El [inventario de ejecuciones](evidencias/scrum426/executed-tests.json) distingue el resto de las pruebas.

Fuentes contrastadas: `MiApp.Services/Service/GestorDocumental/Expedientes/CrearExpedienteErrors.cs`, `CrearExpedienteDiagnostic.cs`, `CrearExpedienteUseCase.cs`, y `MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteWriteException.cs` / `ExpedienteWriteRepository.cs`. Los textos de causa son descripciones controladas de la implementación, no mensajes crudos de MySQL. Este catálogo documenta comportamiento; no cambia contratos ni corrige los desajustes señalados.
