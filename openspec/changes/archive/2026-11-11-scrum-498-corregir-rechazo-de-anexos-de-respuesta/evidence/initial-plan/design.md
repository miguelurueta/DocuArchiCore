## Context

- Jira issue key: SCRUM-498
- Jira summary: Corregir rechazo de anexos de respuesta en estado inicial 0
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-498

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

OPSXJ-MANAGED-BEGIN:opsxj-prompt-04ff5c5cd81dee7b8ce7fd274c4aea3b Fuente: Docs/Architecture/Almacenamiento/PROMPT-Corregir-Anexos-Respuesta-Estado-Inicial.md # PROMPT ARQUITECTONICO — Correccion de anexos de respuesta en estado inicial

<!-- opsxj: {"id":"corregir-anexos-respuesta-estado-inicial","summary":"Corregir rechazo de anexos de respuesta en estado inicial 0"} -->

Fecha: 2026-11-09.
Estado: preparado para ticket Jira; SCRUM pendiente de asignar. Este archivo define trabajo futuro, no acredita implementacion ni autoriza publicacion.

## ROL ESPERADO

Actua como arquitecto backend .NET responsable de compatibilidad con el legado, integridad transaccional y regresiones de StorageEngine. Implementa la correccion dentro de las capas y contratos existentes, con evidencia revisable. Tramita primero este prompt mediante ticket Jira y OpenSpec; no implementes una correccion informal sobre main.

## OBJETIVO

Corregir la validacion backend de POST `/api/gestor-documental/almacenamiento` para que una respuesta padre existente con identificador positivo y `ESTADO_RESPUESTA=0` pueda recibir anexos. El estado inicial no debe interpretarse por si solo como respuesta inactiva, anulada o inexistente. Conservar las restricciones independientes y el comportamiento de los otros casos, salvo cambios explicitamente justificados en el ticket.

La decision funcional aprobada es permitir anexos durante la preparacion de la respuesta. No exigir respuesta contestada, formalizada, radicado saliente o documento definitivo para superar esta validacion. Esto no elimina la exigencia de un registro padre existente cuando se informa `AnexoRespuesta`.

## CONTEXTO Y DICTAMEN DE REGRESION

En Gestion de Correspondencia, un PDF del radicado `2600456700139`, tramite TUTELAS y tipologia Fallo, llega a la fase React «Registrando documento». El backend rechaza la relacion `AnexoRespuesta.IdRespuestaRadicado=758` con el mensaje «No se puede subir el anexo porque la respuesta asociada no permite anexos».

La investigacion previa utilizo solo lecturas de codigo, eventos de Windows y SELECT; no repitio la carga. Resultados observados el 2026-11-09, historicos y no garantizados como estado futuro:

| Elemento | Evidencia sanitizada |
|---|---|
| Respuesta padre | `758`, radicado `2600456700139`, tarea `1124`, ruta `9`; unica para el radicado y tarea consultados |
| Estado de respuesta / aprobacion | `0` / `NULL`; sin fecha de formalizacion ni radicado de respuesta |
| Workflow | Estado `2824`, actividad `115`, tarea `1124`, sin fecha de finalizacion |
| Windows Application | RecordId `220922`, UTC `2026-11-09T21:03:20.6114547Z`, ruta `/api/gestor-documental/almacenamiento` |
| Codigo funcional registrado | `STORAGE_ANEXO_RESPUESTA_INACTIVE`, `mutationStep=parent_validation`, respuesta `758` |
| requestId de almacenamiento | `documental-e74ed0c8-9683-4c35-9b70-cb740456f74e` |
| RequestId HTTP de ASP.NET | `0HNPUK7IOCFR0:00000001`; no confundirlo con el requestId de almacenamiento |
| TraceId | `b4406b2a00858d995f22895a5c6faf2b` |
| Rollback | RecordId `220924`: `rollbackExecuted=True`, `anexoRelationCreated=False`; lectura posterior sin anexos para `758` ni fila CORRESPO `10066` |

No se obtuvo el status HTTP efectivo ni el cuerpo HTTP serializado de aquella solicitud. El catalogo de anexos declara 409; el codigo del controlador inspeccionado consulta el catalogo generico, que desconoce ese codigo y resuelve su fallback 500. Esto es un hallazgo estatico adicional, no prueba del HTTP entregado en el incidente. No deducir HTTP, identificadores ni codigos desde el video. Para completar esa evidencia se necesita un HAR/Network ya existente o un registro de acceso correlacionado que contenga el status; no repetir la carga original para obtenerlo.

El dictamen es una regresion funcional de migracion respecto al codigo legado inspeccionado, no una regresion reciente demostrada entre dos versiones del backend moderno. La condicion `EstadoRespuesta is <= 0` existe desde el commit `2bcde71a` de MiApp.Services, implementacion SCRUM-250. SCRUM-330, commit `29713b5a`, amplio el mensaje sin cambiar esa condicion. La especificacion de SCRUM-250 exige elegibilidad real, pero no establece que `0` sea anulacion. Las pruebas actuales reproducen esa interpretacion equivocada.

El alta moderna no informa otro estado en RegistroSolicitudRespuestaBuilder y la columna consultada tiene default `0`. El flujo legado de anexos comprueba existencia y responsable en la apertura; su almacenamiento y registro de relacion no exigen estado positivo ni formalizacion. Esta comparacion es estatica: no afirmar una ejecucion exitosa del legado ni equivalencia completa de todos sus permisos y estados.

## FUENTES Y RUTAS DE TRABAJO

Resolver rutas de repos hermanos desde el coordinador; verificar HEAD y diff antes de editar. No confundir el checkout local con el codigo desplegado.

| Repositorio | Ruta relativa al repositorio | Papel |
|---|---|---|
| MiApp.Services | `Service/GestorDocumental/AlmacenamientoDocumental/Validation/StorageAnexoRespuestaValidator.cs` | Correccion principal: ValidateParent y detalle de no elegibilidad |
| MiApp.Services | `Service/GestorDocumental/AlmacenamientoDocumental/Transaction/StorageTransactionCoordinator.cs` | Consumidor de ValidateParent; validar integridad y rollback, no reescribir orquestacion |
| MiApp.Services | `Service/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoUseCase.cs` | Propagacion de errores, requestId y contrato existente |
| MiApp.Services | `Service/GestorDocumental/AlmacenamientoDocumental/Errors/` | Reutilizar StorageAnexoRespuestaErrorCatalog, StorageAnexoRespuestaErrorFactory y StorageErrorResponseFactory |
| MiApp.Repository | `Repositorio/GestionCorrespondencia/GestionRespuesta/Core/RespuestaRadicadoAnexoWriteRepository.cs` | Contexto: lectura bloqueada de padre y relacion transaccional |
| MiApp.Repository | `Repositorio/Radicador/Tramite/RegistroSolicitudRespuestaBuilder.cs` | Contexto: alta de solicitud de respuesta |
| MiApp.Models | `Models/GestorDocumental/AlmacenamientoDocumental/AnexosRespuesta/StorageAnexoRespuestaParentValidationRow.cs` | Contexto: estados nullable |
| DocuArchi.Api | `Controllers/GestorDocumental/AlmacenamientoDocumental/AlmacenamientoDocumentalController.cs` | Frontera y caracterizacion HTTP; sin cambio de status no aprobado |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/StorageAnexoRespuestaValidatorTests.cs` | Regresion del validador |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/StorageTransactionCoordinatorAnexoRespuestaTests.cs` | Regresion de commit, relacion y rollback |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/StorageAnexoRespuestaErrorTests.cs` y `AlmacenamientoDocumentalControllerTests.cs` en la misma carpeta | Caracterizacion y compatibilidad de errores y HTTP |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/StorageAnexoRespuestaMySqlIntegrationTests.cs` | Revisar y ampliar integracion existente segun impacto |

HEAD observados durante la investigacion: MiApp.Services `77395d2f05ac932acfca26b2d3911f79e6ebfc91`, MiApp.Repository `bd0747f1ab29bd1ffa511ffee79d723974fb982a`, DocuArchi.Api `6c4789063f68fcabf0cd359adf3123dace3ae57d`. No sustituyen los commits y hashes que debera registrar la revision final.

Fuentes de contexto legado, bajo `D:/imagenesda/DocuachiNet/DocuArchiNet/`: `Gestion_correspondencia/WebForm_interface_gestion_tramite.aspx.vb` (Button_anexo_cargar_Click), `generic_control/FileUploadHandler_.ashx.vb` (SUBE_ANEXO), `Gestion/Classgestionrespuesta.vb` (upload_subir_anexo_a_la_respuesta) y `radicador/Class_ra_anexos_respuesta.vb` (Registra_anexo_respuesta). Contrastar las funciones completas, no solo una busqueda de texto.

Contrato de referencia: [especificacion SCRUM-250](../../../openspec/specs/jira-scrum-250/spec.md). Antes de implementar, ubicar documentacion existente y contrastarla con codigo: [implementacion SCRUM-250](../../GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-250-Implementacion-Detallada-AnexosRespuesta.md), [pruebas SCRUM-250](../../GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-250-Pruebas-AnexosRespuesta.md) e [integracion frontend](../../GestorDocumental/AlmacenamientoDocumental/Arquitectura-Final/SCRUM-250-Integracion-Frontend-AnexosRespuesta.md). Localizar tambien los antecedentes SCRUM-330 por historial y conservar sus referencias.

## ALCANCE Y DECISION DE IMPLEMENTACION

1. Caracterizar el comportamiento actual de ValidateParent, sus consumidores, mensajes y contrato HTTP. Registrar el diff semantico esperado antes de editar.
2. Permitir `ESTADO_RESPUESTA=0` con padre existente e identificador positivo cuando no concurra otra restriccion independiente. Incluir aprobacion `NULL`, `0` y positiva; una aprobacion negativa conserva su rechazo actual.
3. Corregir el detalle de no elegibilidad para que no describa el estado inicial `0` como inactividad o anulacion. No cambiar indiscriminadamente el mensaje publico, el catalogo o la fabrica de todos los errores.
4. Mantener la semantica actual para valores positivos y estados nulos, identificadores invalidos, padre inexistente y estados negativos. No atribuir nombres de negocio a estados negativos sin evidencia de sus escritores y consumidores. No convertir esta correccion en un rediseño de la matriz completa de estados.
5. Mantener la relacion en la misma conexion y transaccion de almacenamiento, el bloqueo del padre, duplicados, FK, integridad y compensacion existentes. No eliminar validaciones de payload ni autorizacion para desbloquear el caso.
6. Actualizar las pruebas que usan `0` como ejemplo de padre inactivo. Conservar pruebas de rechazos independientes y agregar aserciones de insercion unica, commit y ausencia de rollback para el nuevo caso permitido.
7. La discrepancia entre catalogo de anexos y resolucion HTTP se debe caracterizar y documentar. Una reparacion de status es otro cambio observable: no incluirla implicitamente en la correccion del estado `0`; registrar el hallazgo para ticket separado o ampliacion explicita del alcance. No declarar 409 como HTTP actual probado.

## RESTRICCIONES CRITICAS

- No modificar datos de negocio, estados ni documentos del radicado original; no volver a cargar su PDF. No liberar tareas ni radicados ajenos para preparar pruebas. Usar fixtures controlados y aislados.
- No modificar React para ocultar el error, omitir AnexoRespuesta o cambiar el identificador. La evidencia corresponde al padre correcto; la responsabilidad de esta correccion es backend.
- Reutilizar la interfaz y validacion existentes. No crear endpoints, DTOs, modelos, tablas ni servicios paralelos para una regla local. Evitar renombrado general de miembros historicos intactos.
- La ruta canonica de controladores es `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`; aqui se conserva el controlador de almacenamiento existente, `[ApiController]`, `[Authorize]`, su autorizacion efectiva y `AppResponses<T>`. No SQL en controller, no acceso directo a repositories; delegar a service/use case. No ampliar permisos.
- Mantener DapperCrudEngine + QueryOptions y SQL parametrizado en la persistencia existente. No introducir Entity Framework ni SQL concatenado. No refactorizar repositorios de contexto sin necesidad demostrada.
- No crear nuevas dependencias de inyeccion ni alterar la composicion por esta correccion. Si se demuestra necesaria una dependencia, aplicar DI modular en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`; Program.cs solo admite la llamada de alto nivel `builder.Services.Add<Modulo>(builder.Configuration)`, sin registros individuales.
- No agregar trabajo a CI por la politica documental. No publicar, desplegar, mergear ni cerrar el ticket por el resultado de una revision textual.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente.
Alcance: elegibilidad y diagnostico de anexos en POST `/api/gestor-documental/almacenamiento`. Aplicar [ERR-01 a ERR-08](../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) durante diseño, implementacion y pruebas. No es una migracion general de errores ni autorizacion para cambiar otros contratos HTTP.

ERR-01/02: Se debe publicar en la respuesta HTTP diagnostico sanitizado con etapa (Stage), operacion (Operation), codigo tecnico (TechnicalCode) y detalle (TechnicalDetail) disponibles. Separar `errors[].Code` estable y `errors[].UserMessage` funcional, conservar el significado de `message` y `meta.RequestId`. No inventar informacion desconocida. Reutilizar ErrorCatalog, ErrorDescriptor y ErrorResponseFactory existentes; si el contrato ofrece diagnostico equivalente en otro campo, identificarlo y demostrar equivalencia con evidencia, sin duplicarlo por cumplir nombres.

ERR-03: Preservar la causa y cadena interna entre repositorio, servicio y frontera HTTP, incluso un resultado fallido `Success=false` sin excepcion. Conservar la causa principal y distinguir fallos secundarios de compensacion o rollback. Identificar antes de implementar los puntos concretos donde se pierde la causa y reutilizar los mecanismos existentes en el recorrido afectado.

ERR-04: Exigir sanitizacion antes de truncar. No exponer ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Preferir descripciones controladas cuando no se pueda garantizar la limpieza del proveedor.

ERR-05: Correlacionar respuesta y logs por requestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. Distinguir el requestId funcional de almacenamiento del RequestId HTTP de ASP.NET y del TraceId; no intercambiarlos en las evidencias.

ERR-06: Mantener diagnostico seguro disponible en Production, visible en Network sin depender de stdout ni Development. Console requiere comportamiento frontend y no se promete automaticamente.

ERR-07: Inspeccionar consumidores, serializadores y resolucion de HTTP status; conservar significado de message, codigos y estados existentes para fallos independientes. La diferencia intencional de esta correccion es que `0` deja de producir el rechazo y permite continuar el almacenamiento. Exigir evidencia y pruebas de compatibilidad del consumidor React. Documentar cualquier contrato alternativo equivalente y su evidencia; no alterar el status de otros rechazos silenciosamente.

ERR-08: Ejecutar pruebas de contrato, sanitizacion, propagacion de causa, compatibilidad y correlacion observable. Una aprobacion textual no demuestra cumplimiento runtime ni resuelve el incidente original. Antes de aprobar, inspeccionar codigo y aserciones y ejecutar pruebas de respuesta HTTP serializada en Production, incluyendo causas conocidas/desconocidas, resultado fallido sin excepcion y fallo secundario de compensacion cuando exista en el recorrido.

Registrar `architecture-review.json.apiErrorReview` con `scope: existing_api_errors`, razon y ocho entradas ERR-01..ERR-08 con explicacion, rutas y SHA256 vigentes de codigo, pruebas y resultados sanitizados, comando realmente ejecutado y resultado. No marcar passed sin evidencia observada. Si aparece una brecha fuera del alcance, registrarla y resolver su tratamiento explicito antes de aprobar; no certificarla como cumplida por añadir campos o por compilar.

## LEGIBILIDAD DE FUNCIONES

LEG-NORMA: Aplicar LEG-01 a LEG-08 de [REGLA-LEGIBILIDAD-METODOS.md](../Core/REGLA-LEGIBILIDAD-METODOS.md), ruta del coordinador `Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md`.

LEG-NOMBRES: Exigir nombres descriptivos en español, con verbo y objeto/finalidad del dominio, coherentes con el comportamiento real.

LEG-ALCANCE: Aplicar a funciones nuevas y modificadas; mantener Async cuando corresponde, sin renombrado general del historico intacto.

LEG-XML: Documentar con XML util encima de metodos publicos y privados, interfaces y constructores incluidos primarios. Exigir summary del proposito, param reales no vacios y returns significativo cuando aplica; describir errores y efectos reales cuando pertinente.

LEG-EXCEPCIONES: Justificar por miembro excepciones de nombre impuestas por framework, dependencia o contrato compatible. Mantener XML obligatorio. Para ValidateParent y cualquier miembro compatible afectado, identificar todos sus consumidores antes de elegir conservar el contrato con excepcion justificada o actualizarlo coordinadamente; no romper la interfaz ni dejar referencias historicas presentadas como firmas actuales.

LEG-EVIDENCIA: Exigir inspeccion del codigo y registrar revision semantica por miembro y hash SHA256 vigente en `architecture-review.json.codeReadabilityReview`. Un PASS textual no acredita el significado del codigo.

## PRUEBAS OBLIGATORIAS

Ejecutar build y pruebas unit/focal de los proyectos afectados y revisar los resultados. No ejecutar suites live existentes que escriban sobre el radicado original. Seleccionar comandos reales segun el checkout y las dependencias resueltas, registrandolos con su salida y hashes.

| Caso | Resultado requerido |
|---|---|
| Padre existente, estado `0`, aprobacion `NULL` | Validador acepta; reproduce la combinacion del incidente sin usar sus registros reales |
| Padre existente, estado `0`, aprobacion `0` o positiva | Acepta esta validacion; almacenamiento puede continuar |
| Estado `0`, aprobacion negativa | Conserva rechazo independiente; rollback sin relacion persistida |
| Identificador no positivo / padre inexistente | Conserva errores Invalid / NotFound del recorrido correspondiente |
| Estado negativo | Conserva rechazo actual; no inventar significado de anulacion para el valor elegido |
| Estado positivo elegible / estados nulos | Conserva comportamiento previo para cada combinacion, incluso aprobacion nula |
| AnexoRespuesta ausente | Conserva almacenamiento previo sin relacion de anexo |
| Nombre/metadata invalidos, duplicado, FK o insert fallido | Conserva los controles y rollback existentes |
| Coordinador con padre inicial permitido | Inserta una unica relacion usando misma conexion y transaccion; commit una vez, sin rollback |
| Fallo posterior o secundario aplicable | No deja artefactos parciales y distingue causa principal de compensacion |
| Frontera HTTP con dependencias controladas | Observa respuesta serializada, AppResponses, status real, Code, UserMessage y requestId; no sustituir por una prueba aislada de fabrica |
| Production y datos sensibles sinteticos | Diagnostico seguro, sanitizacion antes del truncado, correlacion y ausencia de secretos/rutas/SQL/contenido documental |

Ampliar la integracion MySQL existente usando esquema y seed minimos en base aislada, preferentemente fixture Testcontainers disponible. Si Docker no esta disponible, declarar el skip y su razon; no sustituirlo silenciosamente con escrituras en DA/WF ni declarar integracion aprobada.

### E2E REALES OBLIGATORIAS

Antes de implementar el arnes, realizar inventario local E2E o exploracion E2E de `Tools/e2e-agent` y registrar que cobertura se reutiliza. El inventario, un dry-run, mocks y pruebas de host HTTP con dependencias simuladas no sustituyen las E2E reales. Implementar y ejecutar un escenario focal en `Tools/e2e-agent` sobre la API completa configurada como Production, con autenticacion real, repositorios reales, MySQL real y almacenamiento fisico real de prueba. No reemplazar el validador, repositorios, transaccion, proveedor documental ni persistencia por dobles para declarar esta E2E aprobada.

Preparar un entorno de prueba aislado con sus bases, configuracion, gabinete y rutas fisicas de prueba. Crear fixtures propios y un PDF sintetico sin datos personales, con respuesta padre vinculada al radicado y tarea del fixture; comprobar y registrar su propiedad y aislamiento antes de escribir. No reutilizar la respuesta `758`, la tarea `1124`, el radicado `2600456700139` ni su PDF. No cambiar estados de negocio compartidos, liberar activos ajenos ni redirigir a produccion para conseguir un PASS. Si no existen recursos aislados accesibles, registrar el bloqueo concreto; la E2E sigue pendiente y el ticket no puede cerrarse como validado.

Ejecutar el flujo HTTP real de carga temporal `init -> chunk(s) -> status -> complete -> POST /api/gestor-documental/almacenamiento`, usando las rutas y contratos efectivos descubiertos en OpenAPI y el arnes existente. El POST final debe informar `AnexoRespuesta.IdRespuestaRadicado` del fixture y el contexto documental coherente. Usar TUTELAS y tipologia Fallo si estan disponibles en la configuracion aislada; en otro caso preparar sus equivalentes mediante seed aislado y documentar la configuracion, sin elegir silenciosamente otro tramite o tipologia. Cada caso usa identidades propias; ante una respuesta incierta, reconciliar primero por requestId y lecturas, sin reenviar el POST a ciegas.

| E2E real | Ejecucion y evidencia requerida |
|---|---|
| E2E-01: estado inicial `0`, aprobacion `NULL` | Carga completa del PDF por HTTP; observar status efectivo, `success=true` y resultado de creacion de anexo; consultar MySQL y comprobar una unica relacion con el padre correcto, gabinete/documento e inventario persistidos y archivo fisico accesible. Verificar que el estado del padre sigue siendo `0` y no fue formalizado para permitir la carga. |
| E2E-02: estado inicial `0`, aprobacion `0` | Repetir el flujo completo con otro fixture; comprobar el mismo resultado persistido sin alterar su estado para desbloquearlo. Los demas valores positivos de aprobacion se cubren ademas en pruebas focales. |
| E2E-03: control compatible con estado positivo previamente elegible | Cargar otro PDF sintetico y comprobar que sigue almacenandose y relacionandose correctamente, sin cambiar el contrato del caso existente. |
| E2E-04: estado `0`, aprobacion negativa | Ejecutar la carga hasta el POST final con fixture propio; comprobar el rechazo independiente, codigo funcional y requestId de la respuesta real, sin relacion ni artefactos transaccionales persistidos para esa solicitud. |
| E2E-05: padre inexistente | Cargar temporal de prueba y enviar un identificador cuya inexistencia se verifico en la base aislada; comprobar `STORAGE_ANEXO_RESPUESTA_NOT_FOUND`, status real y rollback, sin documentos/relaciones/inventario parciales atribuibles al intento. |

En los casos positivos comprobar tambien las escrituras de expediente, indice y Workflow que correspondan a la configuracion efectiva del fixture. En los negativos contrastar snapshots antes/despues del gabinete, inventario, relacion de anexos y demas artefactos transaccionales aplicables; un log de rollback por si solo no demuestra ausencia de escrituras. Distinguir temporales retenidos para recuperacion, reservas de identidad, auditoria de intentos y compensacion de documentos confirmados; evaluar cada uno segun su contrato, sin exigir desaparicion de toda traza ni borrar evidencia para obtener el resultado esperado.

Capturar por caso fecha UTC, entorno, commits y binarios ejecutados, comando exacto, metodo/ruta, payload sanitizado, status HTTP efectivo, cuerpo serializado sanitizado, `errors[].Code`/`UserMessage` cuando haya error, requestId de almacenamiento y correlacion disponible con logs. Registrar los identificadores de fixtures, consultas/snapshots sanitizados y comprobacion fisica del documento. No registrar credenciales, tokens, cookies, rutas fisicas completas ni contenido documental. No atribuir al incidente original el HTTP observado con estos fixtures; la discrepancia de status del catalogo se caracteriza respetando el alcance aprobado.

Guardar arnes, resultados y evidencia sanitizada bajo la carpeta SCRUM propia, con referencias a las fuentes del arnes en `Tools/e2e-agent`, hashes y aserciones observadas. Registrar preparacion y limpieza limitada a los recursos propios del entorno aislado; preservar los resultados y no limpiar antes de comprobar la persistencia. Una ejecucion omitida, bloqueada o fallida no cuenta como PASS. El skip de Docker permitido para una suite de integracion no dispensa estas E2E reales: si no pueden ejecutarse, informar pendiente y no aprobar ni cerrar el cambio como validado.

Estas son E2E backend con persistencia real. No afirmar cobertura de interfaz React sin una ejecucion UI observada; el texto «Registrando documento» no demuestra exito del POST ni de la persistencia.

La prueba antigua que espera rechazo con estado `0` debe fallar con la nueva regla y se debe reemplazar por pruebas que expresen la decision aprobada. No limitarse a cambiar la expectativa: verificar que existe insercion, commit y preservacion de los rechazos independientes.

## DOCUMENTACION TECNICA Y TRAZABILIDAD

Este prompt se conserva en la ruta indicada por el usuario. Al asignar el ticket, registrar su clave real y crear documentacion propia de la implementacion en:

`Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-<ID>-anexos-respuesta-estado-inicial/`

Convencion general obligatoria: `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/`, sustituyendo placeholders por el SCRUM real antes de implementar. No inventar una clave ni acumular evidencias de este cambio en SCRUM-250 o SCRUM-330.

Ubicar documentacion existente, contrastarla con codigo y actualizar documentacion existente mediante referencias al nuevo SCRUM y correcciones del contrato vigente cuando corresponda, conservando versiones, evidencia e historia. Si no se encuentra la fuente, registrar la ausencia y solicitar ruta al usuario. Separar siempre cambios, contratos, pruebas y evidencias propios de los antecedentes.

Entregar en la carpeta propia: `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `architecture-review.json` y `Evidencias/`. Documentar funciones, parametros, retorno, errores, dependencias y limites reales del cambio. Mantener Swagger/OpenAPI, request/response y codigos HTTP coherentes con el contrato probado; no ampliar la API por documentacion.

Incluir y contrastar con simbolos reales los diagramas `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md` y `Diagramas/04-Clases.md`. El diagrama de estados debe distinguir existencia del padre, preparacion, formalizacion y elegibilidad de anexos; no identificar automaticamente `0` con anulacion.

Adoptar `documentation-local-policy: v1` y aplicar [DOC-01 a DOC-08](../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), ruta del coordinador `Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md`. Declarar alcance y exclusiones, contrastar documentacion con codigo, diagramas, inventario Roslyn, firmas y casos de uso. Generar los contratos locales, ejecutar la validacion y conservar comando, reporte y revision semantica ligados a hashes vigentes antes de publicar. No añadir tareas a CI; esta validacion estructural no certifica fidelidad funcional completa.

## TRASPASO A REPOS HERMANOS

El coordinador no transmite automaticamente su AGENTS.md a MiApp.Services, MiApp.Repository, MiApp.Models, MiApp.DTOs ni DocuArchi.Api. Cada traspaso debe incluir expresamente:

- Alcance autorizado de la correccion de `0`, contratos y consumidores afectados; rutas concretas y commits reales que se revisan. Declarar los repos de contexto sin cambios para evitar commits satelite vacios.
- Enlaces del coordinador a `Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md` (LEG-01..08), `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md` (ERR-01..08) y `Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md` (DOC-01..08), sus obligaciones y el estandar `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- Obligacion de inspeccionar codigo, preservar compatibilidad, reutilizar mecanismos, ejecutar pruebas HTTP serializadas, sanitizacion antes de truncar, propagacion de causa, correlacion y Production. Incluir rutas efectivas de evidencias, comandos, resultados, hashes y commits revisados en architecture-review.json.apiErrorReview y codeReadabilityReview.
- Prohibicion de alterar datos del incidente o repetir su carga, y distincion entre revision textual del prompt y aprobacion funcional del codigo.

## CRITERIOS DE ACEPTACION

1. La respuesta padre inicial `0` ya no produce STORAGE_ANEXO_RESPUESTA_INACTIVE por ese unico motivo; quedan probadas aprobacion nula y no negativa.
2. La carga conserva todas las validaciones independientes y la atomicidad. El padre sigue siendo obligatorio cuando se informa AnexoRespuesta.
3. Las pruebas sustituyen la equivalencia incorrecta entre `0` e inactividad y observan insercion/commit, errores independientes y rollback.
4. No se cambian React ni datos de negocio para resolver el incidente. No se declara carga original exitosa sin evidencia; no se vuelve a ejecutar para validar este ticket.
5. Existe evidencia ejecutada de compatibilidad y respuesta HTTP serializada en Production; la discrepancia de status esta caracterizada y su tratamiento separado o ampliacion aprobada queda explicitamente registrado.
6. Documentacion, contratos, diagramas, inventario, LEG y ERR tienen evidencia vigente. Los skips y pendientes se informan sin convertirlos en PASS.
7. Las E2E reales E2E-01..E2E-05 se ejecutaron sobre fixtures aislados con API completa en Production, autenticacion, MySQL y almacenamiento fisico reales. Existen capturas HTTP, correlacion, snapshots y verificacion de persistencia/rollback. Un inventario, mock, dry-run, skip o ejecucion bloqueada no satisface este criterio ni permite cerrar el ticket como validado.

## ENTREGABLE FINAL

Entregar diff minimo por repositorio, ticket y cambio OpenSpec asociados, explicacion de causa y regresion, decisiones funcionales, comandos y resultados verificables, evidencia sanitizada y hashes vigentes, commits revisados y riesgos pendientes. Incluir reporte por E2E-01..E2E-05 con resultado real y enlaces a capturas HTTP, comprobaciones de base y almacenamiento fisico. Identificar que pruebas demuestran la correccion y cuales solo caracterizan contratos existentes. El PASS de prompt-review, una compilacion o una lista de campos no aprueban la implementacion ni acreditan resolucion del incidente original. OPSXJ-MANAGED-END:opsxj-prompt-04ff5c5cd81dee7b8ce7fd274c4aea3b

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-498-corregir-rechazo-de-anexos-de-respuesta.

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