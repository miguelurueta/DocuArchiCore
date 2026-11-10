## Context

Refinamiento vigente: [refinement.md](refinement.md). Contiene decisiones D-01..07, autoridad por campo/actor, contratos, alternativas, responsabilidades, compatibilidad y prerrequisitos E2E. Requisitos RQ-01..09 en specs/jira-scrum-499/spec.md y 32 tareas atómicas en tasks.md. Estado: preparado para revisión; no implementado ni aprobado para publicación. El texto Jira bajo Problem Statement se conserva como antecedente y requisitos de origen.

- Jira issue key: SCRUM-499
- Jira summary: Corregir continuidad de autorizacion del responsable tras Terminar por Gestion
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-499

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

OPSXJ-MANAGED-BEGIN:opsxj-prompt-bd373f413bce4344faf2e1ac4e043d8d Fuente: Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/20-corregir-continuidad-autorizacion-gestion-preparacion.md # Prompt 20 — Corregir continuidad de autorizacion entre Terminar por Gestion y Preparacion

<!-- opsxj: {"id":"continuidad-autorizacion-gestion-preparacion","summary":"Corregir continuidad de autorizacion del responsable tras Terminar por Gestion"} -->

Fecha: 2026-11-09. Preparado para ticket Jira y OpenSpec propios, pendientes de asignar. Su revision textual no implementa la correccion ni autoriza escrituras sobre datos compartidos.

## ROL ESPERADO

Actua como arquitecto backend senior .NET de Workflow y Gestion de Correspondencia. Contrasta escritores y lectores de responsabilidad, autorizacion por objeto y compatibilidad antes de elegir el cambio minimo. Tramita ticket, diseño y tareas atomicas OpenSpec propios; no implementar informalmente sobre main.

## OBJETIVO

Corregir metodos C# de produccion del recorrido existente para que el destinatario operativo autorizado de una terminacion por Gestion pueda consultar la preparacion de su respuesta sin quedar rechazado por el propietario registrado del alta.

El flujo protegido es:

`POST /api/workflow/tareas/{idTarea}/terminaciones` con destino gestionado -> tarea asignada al destinatario -> `GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/preparacion?idTareaWf=...`.

Conservar autenticacion, permiso de Gestion Respuesta, empresa, area y pertenencia respuesta/radicado/tarea. La correccion no otorga acceso universal al propietario, al responsable o a quienes solo puedan consultar estructura o anexos. Preparar sigue siendo una consulta sin escrituras, sin formalizar ni enviar.

## CONTEXTO Y CAUSA COMPROBADA

La investigacion fue de solo lectura: codigo, registros existentes y SELECT. No se ejecutaron endpoints de terminacion, preparacion, carga o sincronizacion para obtener este diagnostico.

Comparacion observada en las bases locales configuradas, consulta UTC `2026-11-09 23:13:27`; los valores son evidencia historica, no fixtures ni constantes de implementacion:

| Campo | Caso informado como funcional | Caso rechazado |
|---|---|---|
| Radicado | `2500456700023` | `2600456700139`, TUTELAS |
| Respuesta / tarea / ruta | `636` / `924` / `9` | `758` / `1124` / `9` |
| ID_REMIT_DEST_INT, responsable de respuesta | `144` | `144` |
| id_usuario_gestion_propietario | `144` | `141` |
| ID_AREA de respuesta | `45` | `45` |
| Area del propietario registrado | `45` | `46` |
| ESTADO_RESPUESTA / ESTADO_APROBACION | `0` / `NULL` | `0` / `NULL` |

Los usuarios de Gestion `141` y `144` estaban activos y habilitados para respuesta, en empresa `2`. La configuracion de perfil consultada tenia `Permiso_Gestion_Respuesta=1` para ambos. Esto no acredita los claims del JWT de una solicitud historica concreta.

La terminacion de la tarea `1124` esta confirmada en persistencia:

| Evidencia | Resultado sanitizado |
|---|---|
| workflow_terminaciones_idempotencia | Registro `34`, `COMPLETED`, `WORKFLOW_TERMINATION_COMPLETED`, radicacion_actualizada=true |
| client_request_id de terminacion | `07ed9768-e250-4c2b-aa8b-9c4dbf4304fe`; no confundir con un RequestId HTTP |
| wf_log_workflow | Log `170`, `TERMINACION DESTINO GESTIONADO`; origen `managed_destination`, conector nulo |
| Origen cerrado | Estado `2812`, Workflow `137` relacionado con Gestion `141`, actividad `91` |
| Sucesor creado | Estado `2824`, Workflow `135` relacionado con Gestion `144`, actividad `115`, sin fecha fin |
| Fecha persistida de terminacion | `2026-11-09 07:54:49`, sin offset en la columna; no presentarla como UTC sin contraste |
| Estado de Radicacion | Registro `311`, estado `2`, tarea `1124` |

El destino Workflow es coherente con el responsable `144`; no hay evidencia de una confusion entre los IDs Workflow `135` y Gestion `144`. La incompatibilidad esta entre dos criterios de responsabilidad:

- `WorkflowManagedDestinationRepository.ResolveResponseAsync` proyecta `ID_REMIT_DEST_INT AS InternalResponsibleId`; `WorkflowManagedDestinationResolver.ResolveAsync` usa ese responsable para resolver destinatario, y compara ese mismo campo con el actor para decidir si exige confirmacion de respuesta.
- `DapperCrudWorkflowRadicacionTransitionStore.UpdateAsync` cambia el estado de Radicacion y, solo si BindLegacyResponse, completa ID_RUTA_WF/ID_TAREA_WF. No transfiere id_usuario_gestion_propietario.
- `PreparacionRespuestaService.Preparar` exige coincidencia de area y autoriza mediante `(IdPropietario > 0 ? IdPropietario : IdResponsable)`. Para el responsable `144` prevalece propietario `141`; para `141` falla el area `46 != 45`.
- `RegistroSolicitudRespuestaBuilder` escribe el actor de registro en `ID_USER`/`id_usuario_gestion_propietario` y al destinatario en `ID_REMIT_DEST_INT`. La auditoria de alta de la respuesta `758` identifica a `141`. No atribuir a la terminacion haber creado ese propietario: el recorrido lo conserva y la preparacion posterior lo interpreta como autorizacion operativa.

El usuario proporciono esta respuesta real: GET de preparacion `758`, tarea `1124`, HTTP 403, `PREPARACION_FORBIDDEN`, «No tiene acceso a esta respuesta», requestId `0HNPULEP3HFIR:00000001`, Stage `preparacion`, Operation `Contexto`. No se encontro una correlacion local que identifique al actor de esa solicitud. Operation=Contexto tampoco identifica una unica rama: es el default de la fabrica para ausencia del permiso y para UnauthorizedAccessException. No afirmar el usuario del request desde capturas, otra carga o la asignacion actual. La incompatibilidad del codigo y la entrega persistida estan comprobadas independientemente de esa correlacion faltante.

## ANTECEDENTES Y LIMITES ENTRE CAMBIOS

Leer y contrastar [Prompt 14](14-completar-enviar-a-gestion.md), [SCRUM-418](../../../../../Workflow/Terminar/Core/SCRUM-418-terminar-tarea-completar-gestion/01-Resumen.md), [SCRUM-472](../../../../../GestionCorrespondencia/GestionRespuesta/Core/SCRUM-472-preparacion-formulario/01-Resumen.md), sus contratos/pruebas y [exploracion de reasignacion](../../../../GestionRespuesta/Reasignar/Exploracion/Exploracion-Reasignar-Tramite.md). Esta ultima aporta contexto, no autoriza implementar todo el componente de reasignacion.

Revisar [Prompt 18](18-corregir-envio-inicial-radicacion-terminacion-manual.md) y el alta de SCRUM-485 como contexto. No absorber cambios de conectores Normal/Final, reasignacion, formalizacion, firma, correo o aprobaciones. SCRUM-498 corrige por separado los anexos con estado 0. Preservar ramas, tareas y evidencia de los antecedentes.

HEAD de contexto: Services `77395d2f05ac932acfca26b2d3911f79e6ebfc91`, Repository `bd0747f1ab29bd1ffa511ffee79d723974fb982a`, API `6c4789063f68fcabf0cd359adf3123dace3ae57d`. No acreditan despliegue; registrar bases, commits, cambios locales y binarios revisados al implementar.

## DISEÑO Y ALCANCE DE CORRECCION

1. Inventariar escritores y consumidores de ID_REMIT_DEST_INT, id_usuario_gestion_propietario, ID_AREA y asignacion Workflow. Distinguir actor historico del alta, responsable de respuesta, destinatario del paso y actor autenticado. Documentar la semantica por campo con codigo y evidencia, sin deducirla del nombre propietario.
2. Definir una unica regla de responsabilidad operativa coherente con el destino que el backend calcula para Terminar por Gestion. Para el escenario confirmado, el destinatario B relacionado con el responsable de respuesta debe poder preparar su respuesta despues de la entrega valida, aunque A figure como actor/propietario registrado del alta. Usar identidades del servidor y las relaciones persistidas; no permitir al cliente seleccionar al usuario autorizable.
3. La alternativa preferida es alinear la autorizacion del lector de preparacion con la responsabilidad operativa comprobada, preservando la historia del alta. No ordenar UPDATE del propietario por defecto. Si el inventario demuestra que ese campo es propiedad operativa transferible y debe escribirse al terminar, justificar la alternativa en el diseño con consumidores, compatibilidad, auditoria y atomicidad; resolver la decision antes de implementar, sin migracion masiva ni reparacion silenciosa de datos historicos.
4. No sustituir la prioridad actual por `propietario == actor OR responsable == actor`: eso puede ampliar acceso del usuario anterior. Revalidar permiso `ra.gestion.respuesta`, identidad activa/habilitada, empresa, area y pertenencia a respuesta/radicado/tarea con mecanismos existentes. Contrastar la asignacion efectiva del flujo y su relacion Gestion/Workflow; no usar que una tarea exista como prueba suficiente de autorizacion.
5. Determinar compatibilidad para respuestas previas sin responsable o con vinculos incompletos. No usar al propietario historico como fallback automatico ni asignar al actor para que pase. Mantener los casos validos demostrados; toda excepcion debe tener regla y prueba explicitas, sin convertir registros inconsistentes en acceso por defecto. Respuesta/tarea/ruta cruzadas conservan rechazo controlado y sin divulgacion.
6. Preparacion continua siendo una lectura. No reutilizar el GET de estructura como consulta de autorizacion: su fallback puede llamar a ActualizaIdTareaWfPorRadicadoAsync y escribir. No reparar asignaciones desde GET, ni modificar empresa/area para que coincidan con el solicitante.
7. Conservar transaccion, locks, control de concurrencia, preview/fingerprint, idempotencia, auditoria y notificaciones de terminacion. Si el diseño modifica una escritura, realizarla dentro de la unidad atomica existente, revalidar contexto y hacer rollback conjunto ante fallo. Si solo cambia el lector, no añadir escrituras ni modificar la terminacion correcta para justificar el ticket.
8. Diferenciar contratos: estructura, listado/carga de anexos y preparacion tienen controles distintos. El contrato de estructura no concede acceso a preparar. Mantener la pareja respuesta/tarea enviada por React y documentar los rechazos; no resolverlo ocultando el modal, ampliando permisos, omitiendo IDs o cambiando el contexto del navegador.

## RUTAS Y COMPONENTES AFECTADOS

Rutas relativas al repositorio indicado; los repos hermanos se resuelven desde el coordinador. Inspeccionar interfaces, implementaciones y consumidores completos antes de modificar.

| Repo | Ruta | Papel |
|---|---|---|
| MiApp.Services | `Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaService.cs` | Autorizacion y composicion de preparacion; principal punto de correccion |
| MiApp.Repository | `Repositorio/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaRepository.cs` | Lecturas puras de identidad, contexto y empresa; adaptar solo si la regla requiere datos existentes adicionales |
| MiApp.Models | `Models/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/LecturasPreparacion.cs` | Proyecciones internas; no usarlas como DTO publico |
| MiApp.Services | `Service/Workflow/Terminar/WorkflowManagedDestinationResolver.cs` y `WorkflowTerminationPreparationResolver.cs` | Fuente de destino y revalidacion de la entrega; contexto o cambio justificado |
| MiApp.Repository | `Repositorio/Workflow/Terminar/WorkflowManagedDestinationRepository.cs`, `DapperCrudWorkflowTransitionStores.cs`, `WorkflowTransitionUnitOfWork.cs` | Destino, escrituras, limites atomicos; modificar solo si lo exige la decision documentada |
| MiApp.Repository | `Repositorio/Radicador/Tramite/RegistroSolicitudRespuestaBuilder.cs` | Contexto del escritor de actor/propietario y destinatario; no cambiar el alta por conveniencia del lector |
| DocuArchi.Api | `Controllers/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaController.cs` | Frontera HTTP y claims de preparacion |
| DocuArchi.Api | `Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs` | Frontera HTTP de terminacion; conservar el contrato existente |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/PreparacionRespuestaTests.cs` y `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/` | Unit, contratos, integracion y regresiones de ambos extremos |
| DocuArchiCore | `Tools/e2e-agent/test/scrum472PreparacionRespuesta.live.e2e.test.js` y arneses existentes de terminacion | Inventario/reutilizacion E2E; nueva cobertura focal del puente A -> B -> preparar |

Ruta canonica: `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`; reutilizar los controladores existentes. Conservar `[ApiController]`, `[Authorize]`, autorizacion efectiva y `AppResponses<T>`. No SQL en controller ni acceso directo a repositories: delegar a service/use case. Ubicar funciones internas necesarias en las carpetas indicadas, con interfaz; sin endpoints paralelos.

## RESTRICCIONES CRITICAS

- No modificar registros de los radicados `2600456700139` o `2500456700023`, respuestas `758`/`636`, tareas `1124`/`924`, permisos ni asignaciones compartidas. No repetir sus terminaciones, envios o cargas. No crear un script de reparacion sobre ellos como parte de este ticket.
- No desactivar la autorizacion, permitir por mera existencia de respuesta, confiar en un usuario del payload o sumar propietario y responsable como accesos equivalentes. No sustituir los claims del actor con el destinatario para superar un control.
- No cambiar React ni contratos publicos de estructura/anexos para resolver este defecto backend. No ampliar preparacion a confirmar, formalizar o enviar; puede devolver HTTP 200 con bloqueos funcionales y `puedeConfirmar=false` segun el contrato actual.
- Reutilizar DapperCrudEngine + QueryOptions, SQL parametrizado e interfaces existentes; no introducir Entity Framework ni SQL concatenado. No mezclar SQL o autorizacion de objeto en el controlador.
- Mantener DI modular: `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`; Program.cs solo admite `builder.Services.Add<Modulo>(builder.Configuration)`. No añadir registros individuales a Program.cs ni nuevas dependencias cuando baste la regla existente.
- No renombrar codigo historico intacto, migrar permisos/APIs en general, cambiar el mecanismo de idempotencia o agregar trabajo a CI por la validacion documental local.
- Una lectura autorizada no garantiza que todas las dependencias de Assemble esten configuradas. No eliminar bloqueos funcionales de aprobacion, firmantes, correo o documento para obtener un 200 sin bloqueos.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente.
Alcance: autorizacion de preparacion y continuidad con la terminacion gestionada existente. Aplicar [ERR-01 a ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), ruta del coordinador `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`, durante diseño, implementacion y pruebas. No crear un contrato general de errores nuevo.

ERR-01/02: Se debe publicar en la respuesta HTTP diagnostico sanitizado con etapa (Stage), operacion (Operation), codigo tecnico (TechnicalCode) y detalle (TechnicalDetail) disponibles. Separar `errors[].Code` estable y `errors[].UserMessage` funcional, conservar el significado de `message` y `meta.RequestId`. No inventar informacion desconocida. Reutilizar ErrorCatalog, ErrorDescriptor y ErrorResponseFactory existentes; identificar y probar cualquier contrato alternativo equivalente, sin duplicar campos por cumplir nombres. Mantener el mensaje publico de denegacion sin revelar existencia, usuario, area o empresa de objetos ajenos.

ERR-03: Preservar la causa y cadena interna entre repositorio, servicio y frontera HTTP, incluso un resultado fallido `Success=false` sin excepcion. Conservar la causa principal y distinguir fallos secundarios de compensacion o rollback. Antes de editar, identificar el contrato, consumidores y puntos donde se pierde la causa; no convertir un error de lectura en un 403 o una lista vacia exitosa.

ERR-04: Exigir sanitizacion antes de truncar. No exponer ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Preferir descripciones controladas cuando no se pueda garantizar limpieza del proveedor.

ERR-05: Correlacionar respuesta y logs por requestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. Diferenciar client_request_id de idempotencia, RequestId HTTP, requestId de almacenamiento y TraceId. El diagnostico interno debe distinguir el motivo efectivo de denegacion mediante razones controladas, sin atribuir a Operation=Contexto una rama que no demuestra ni divulgar datos de otro usuario en el envelope publico.

ERR-06: Mantener diagnostico seguro disponible en Production, visible en Network sin depender de stdout ni Development. Console requiere comportamiento frontend y no se promete automaticamente. Conservar un envelope seguro con correlacion incluso si el actor esta autenticado y denegado.

ERR-07: Inspeccionar consumidores, serializadores y resolucion de HTTP status; conservar significado de message, codigos y estados existentes salvo el acceso intencionalmente corregido del responsable operativo. Exigir evidencia y pruebas de compatibilidad. Conservar 403 por acceso denegado, 409 por contexto inconsistente autorizado, 500 por fallo de lectura y las fronteras 400/401 existentes; no revelar un objeto por cambiar el orden de autorizacion/contexto. Preservar GET, parametros, no-store, X-Request-Id y ausencia de escrituras. No cambiar el HTTP de terminacion ni duplicar el estado sucesor para corregir preparacion.

ERR-08: Ejecutar pruebas de contrato, sanitizacion, propagacion de causa, compatibilidad y correlacion observable. Antes de aprobar, inspeccionar codigo, aserciones y resultados de respuesta HTTP serializada con Production: causa conocida/desconocida, resultado fallido sin excepcion y fallo secundario transaccional cuando aplique. Una aprobacion textual no demuestra cumplimiento runtime ni resuelve el incidente original.

Registrar `architecture-review.json.apiErrorReview` con `scope: existing_api_errors`, razon y exactamente ocho entradas ERR-01..ERR-08, explicacion del comportamiento observado, referencias y SHA256 vigentes de codigo/pruebas/resultados sanitizados, comando real y resultado. No marcar passed con pendientes ni basarse solo en compilacion, campos o prompt-review. Incluir esas obligaciones y los commits revisados en cada traspaso a repos hermanos.

## LEGIBILIDAD DE FUNCIONES

LEG-NORMA: Aplicar LEG-01 a LEG-08 de [REGLA-LEGIBILIDAD-METODOS.md](../../../../Core/REGLA-LEGIBILIDAD-METODOS.md), ruta `Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md` del coordinador.

LEG-NOMBRES: Exigir nombres descriptivos en español, con verbo y objeto/finalidad del dominio, coherentes con el comportamiento real. No llamar propietario a un responsable operativo si el miembro no representa propiedad historica.

LEG-ALCANCE: Aplicar a funciones nuevas y modificadas; mantener Async cuando corresponde, sin renombrado general del historico intacto.

LEG-XML: Documentar con XML util encima de metodos publicos y privados, interfaces y constructores incluidos primarios. Exigir summary del proposito, param reales no vacios y returns significativo cuando aplica; describir errores y efectos reales cuando pertinente.

LEG-EXCEPCIONES: Justificar por miembro excepciones de nombre impuestas por framework, dependencia o contrato compatible. Mantener XML obligatorio. Inspeccionar consumidores antes de conservar o modificar firmas como Preparar, ResolveAsync y UpdateAsync; no romper interfaces por un renombrado aislado.

LEG-EVIDENCIA: Exigir inspeccion del codigo y registrar revision semantica por miembro y hash SHA256 vigente en `architecture-review.json.codeReadabilityReview`. Un PASS textual no acredita el significado del codigo.

## PRUEBAS OBLIGATORIAS Y REGRESION

Ejecutar build y pruebas unit/focal de los proyectos afectados, contratos HTTP y pruebas de persistencia segun el diseño final. Registrar comandos efectivamente ejecutados, aserciones y resultados; no ejecutar indiscriminadamente suites live sobre DA/WF compartidos.

| Caso | Asercion obligatoria |
|---|---|
| Actor del alta A distinto de responsable B y area de A distinta | Tras entrega valida a B, B supera autorizacion de preparacion con su propia identidad, permiso, empresa y area; no se usa la identidad de A |
| A permanece como propietario registrado | Su valor no bloquea a B ni concede a A acceso por si solo; preservar identidad historica si el diseño elige corregir el lector |
| Responsable y propietario coincidentes | Conserva el caso previamente valido representado por la respuesta 636, mediante fixture equivalente |
| A/B dentro de la misma area | No autorizar automaticamente a ambos por compartir area |
| Tercero C, falta de permiso, actor inactivo/no habilitado, empresa o area ajenas | Denegacion segura sin divulgar contexto; pruebas separadas de cada condicion |
| Respuesta/tarea/ruta cruzadas o vinculos ambiguos | Mantener rechazo controlado; 409 solo despues de acreditar acceso, sin enumeracion de respuestas |
| Responsable inexistente o legado incompleto | No asignar ni reparar desde GET; regla compatible explicita y pruebas, sin fallback historico que amplie acceso |
| Terminacion normal y gestionada previas | Mantener preview, destino, control de actor y confirmacion, estados 0->2 cuando aplica, locks, auditoria e idempotencia |
| Replay/conflicto/concurrencia de terminacion | No duplicar estados ni mover dos veces la responsabilidad; misma intencion reconcilia, payload distinto conserva conflicto; token desactualizado no transfiere |
| Preparacion repetida | Sin cambios en responsable, propietario, area, estados, log de terminacion ni documentos; sin formalizar ni enviar |
| Dependencias de preparacion | HTTP 200 puede mantener bloqueos funcionales; fallos reales conservan causa segura y 500, no se disfrazan de denegacion |
| Flujo no afectado | Almacenamiento/anexos, estructura y conectores Normal/Final conservan su contrato; seleccionar regresiones focales segun consumidores modificados |

Si se modifica una escritura, usar integracion MySQL real aislada para atomicidad, revalidacion y rollback ante fallo entre cierre/origen/sucesor/actualizacion DA. Si Docker no esta disponible para una suite Testcontainers, declarar el skip y su razon; no usar datos compartidos ni declarar PASS. Un skip de esa suite no dispensa las E2E reales obligatorias siguientes.

## E2E REALES OBLIGATORIAS

Realizar inventario local E2E o exploracion E2E de `Tools/e2e-agent`, registrar la decision y reutilizar autenticacion, HTTP, creacion de fixtures y lectores existentes. Implementar y ejecutar un escenario focal del puente Terminar por Gestion -> Preparacion con API completa configurada como Production, autenticacion real de A, B y C, MySQL real y asignacion Workflow persistida. Mocks, dry-run, un GET directo sobre un fixture ya alineado o pruebas de host con repositorios simulados no sustituyen esta E2E.

Preparar bases y almacenamiento de prueba aislados, configuracion propia y fixtures sinteticos identificables. Usar A como actor del alta/propietario registrado y B como responsable destinatario, en areas distintas dentro de la misma empresa; ambos con permisos vigentes apropiados. Usar C sin relacion con la respuesta para el control negativo. Sembrar o crear recursos solo en ese entorno; publicar el prompt no autoriza usar el radicado original. Aislar workers y dependencias de envio para que consultar no envie correo o documentos ni active tareas ajenas.

| Escenario real | Ejecucion y evidencia |
|---|---|
| E2E-01: entrega A -> B y preparacion de B | Autenticar A, obtener politica/preview real y terminar mediante POST real de modalidad gestionada con idempotencia propia. Verificar cierre de origen, sucesor de B, estado DA y auditoria. Autenticar B y consultar GET de preparacion con IDs devueltos/resueltos por backend: HTTP 200 y contexto de su respuesta/tarea, aunque existan bloqueos funcionales. Comprobar que la consulta no modifica datos. |
| E2E-02: aislamiento tras la entrega | Con sesiones reales separadas, intentar preparacion como A y como C. No asumir que el propietario historico concede acceso. Exigir denegacion bajo la politica explicita; si A conserva otro acceso por una delegacion real previamente aprobada, probar su fundamento por separado, sin inventarlo ni sumar permisos para pasar. |
| E2E-03: compatible propietario=responsable | Usar otro fixture con ambos campos coincidentes y verificar que el acceso previamente valido sigue funcionando. Conservar controles de empresa/area/permiso. |
| E2E-04: repeticion e idempotencia | Repetir GET de preparacion como B y comparar snapshots sin escrituras. Verificar replay controlado de la terminacion con misma intencion/clave segun contrato y reconciliacion, sin repetir la entrega ni crear un segundo sucesor. Usar solo el fixture propio y el arnes existente; ante resultado incierto leer y reconciliar antes de cualquier reintento. |
| E2E-05: permiso/contexto no validos | Con otro fixture propio y sesiones reales, comprobar actor sin permiso, empresa ajena y pareja respuesta/tarea cruzada, sin divulgar datos. Capturar el status y codigo real de cada frontera, distinguiendo acceso denegado de conflicto autorizado. |

Las pruebas deben atravesar el mismo comando de terminacion usado por el producto. No establecer propietario=B o responsable=B mediante SQL despues de terminar para hacer que la preparacion pase; eso elimina el defecto del escenario en lugar de probar la correccion. Los fixtures positivos pueden tener condiciones documentales requeridas preparadas previamente en el entorno aislado; no desactivar guardias ni alterar politicas de negocio para facilitar el POST.

Capturar por escenario fecha UTC, entorno, commits y binarios ejecutados, comando, identidad sintetica/ID de actor sin credenciales, metodo/ruta, request/response sanitizados, HTTP efectivo, Code/UserMessage de errores y requestId con correlacion de logs. Registrar permiso efectivo sin tokens, snapshots de responsable/propietario/area y estados antes de terminar, despues de terminar y despues de preparar, auditoria e idempotencia. Mantener separados los IDs de Gestión y Workflow. Si hay escrituras nuevas, incluir evidencia real de rollback que no deje una entrega parcial.

Guardar arnes versionado en `Tools/e2e-agent` y evidencia sanitizada en la carpeta propia del SCRUM, con hashes, aserciones y limpieza limitada a recursos propios. No exportar SQL sensible, secretos, rutas fisicas completas o contenido documental. No atribuir estas capturas nuevas al requestId historico no correlacionado ni presentar cobertura UI React sin ejecutarla.

Una E2E omitida, bloqueada o fallida queda pendiente: no aprobar, publicar ni cerrar como validado. Identificar el recurso faltante; mocks y prompt-review no sustituyen ejecucion real.

## DOCUMENTACION TECNICA Y TRASPASO

Ubicar documentacion existente y contrastarla con codigo antes de redactar. Actualizar documentacion existente con enlaces al nuevo SCRUM y correcciones del contrato vigente, conservando referencias y evidencia historicas. Mantener cambios, contratos, pruebas y resultados propios separados de SCRUM-418, SCRUM-472 y SCRUM-498; solicitar ruta al usuario si no se encuentra una fuente necesaria.

Crear documentacion propia en `Docs/Workflow/Terminar/Core/SCRUM-<ID>-continuidad-autorizacion-gestion-preparacion/`, conforme a `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`, sustituyendo placeholders por el ticket real. No inventar clave ni acumular esta implementacion en la carpeta original de preparacion o terminacion.

Entregar `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `architecture-review.json` y `Evidencias/`. Documentar funciones, parametros, retorno, errores, dependencias, fuente de autoridad, decisiones de compatibilidad y limites. Mantener Swagger/OpenAPI, request/response, HTTP y AppResponses coherentes con pruebas y sin cambios globales al serializador.

Contrastar los diagramas `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md` y `Diagramas/04-Clases.md` con simbolos reales. Mostrar dos actores A/B, IDs Gestion/Workflow, entrega atomica y autorizacion posterior, sin representar conceptos como clases implementadas ni confundir propietario con responsable.

Adoptar `documentation-local-policy: v1` y aplicar [DOC-01 a DOC-08](../../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), ruta `Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md`. Declarar alcance/exclusiones, validar documentacion contra codigo, inventario Roslyn, firmas, casos y diagramas; registrar comandos, resultados, hashes y revision semantica vigente antes de publicar. No añadir tareas a CI ni atribuir fidelidad funcional completa a una validacion estructural.

El AGENTS.md del coordinador no se hereda en repos hermanos. Cada traspaso debe incluir los enlaces explicitos a `Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md` (LEG-01..08), `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md` (ERR-01..08), `Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md` (DOC-01..08) y `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`, con sus obligaciones de implementacion y pruebas. Incluir contratos y consumidores revisados, rutas reales de evidencia, commits revisados y hashes; exigir respuesta HTTP serializada, compatibilidad, propagacion de causa, sanitizacion antes de truncar, correlacion y Production. Declarar repos de contexto sin cambios y no crear entregas satelite vacias. Un PASS textual no aprueba el codigo.

## CRITERIOS DE ACEPTACION

1. Esta definida y probada una regla coherente de responsabilidad operativa entre Terminar por Gestion y Preparacion; B puede continuar tras una entrega valida A -> B sin ampliar acceso a terceros.
2. La decision sobre propietario historico y responsabilidad actual esta documentada por consumidores; no hay sobrescritura ciega, reparacion en GET o migracion masiva.
3. Permisos, empresa, area, identidad, contexto, token/concurrencia, idempotencia, auditoria y atomicidad conservan proteccion y contratos, con regresiones ejecutadas.
4. El caso equivalente a propietario=responsable sigue funcionando; las respuestas con datos incompletos tienen tratamiento explicito y seguro.
5. E2E-01..E2E-05 reales estan ejecutadas y tienen capturas HTTP, correlacion y snapshots de persistencia. Un mock, dry-run, skip o bloqueo no satisface este criterio.
6. Preparacion permanece sin escrituras, formalizacion o envio; puede mantener bloqueos funcionales. No se modificaron datos del incidente ni se repitieron sus operaciones.
7. Existen evidencia ERR-01..08, revision semantica LEG y validacion documental DOC vigentes; los pendientes no se convierten en passed.

## ENTREGABLE FINAL

Entregar ticket/OpenSpec propios, decision y matriz de autoridad por campo/actor, diff minimo por repo, contratos antes/despues y pruebas unit/focal/integracion/E2E-01..E2E-05 con comandos, resultados y evidencia sanitizada con hashes. Explicar acceso de B, rechazos conservados e historia preservada. Registrar commits revisados y limites; la correccion probada en fixtures no identifica al actor historico no correlacionado. Compilacion y revision textual no acreditan resolucion del incidente. OPSXJ-MANAGED-END:opsxj-prompt-bd373f413bce4344faf2e1ac4e043d8d

## Approach

Decisiones ejecutables D-01..07: [refinement.md](refinement.md), contrastadas con escritores/lectores actuales. Prevalecen sobre el plan genérico; se conserva íntegro el contexto Jira anterior.

La estrategia E2E vigente es la matriz de reutilización de D-06: SCRUM-418/421 (entrega/asignación/replay), SCRUM-472 (Preparación/snapshot), helpers exportados y startApi de SCRUM-485. Añadir la unión A -> B -> Preparación antes de cleanup y controles A/C. Comprobar primero MySQL/almacenamiento aislados existentes mediante overrides; no exigir Docker ni construir otro arnés. El inventario por nombre de ticket no sustituye esta búsqueda por recorrido. Evidencia de inspección: evidence/e2e-reuse-inventory.md.

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-499-corregir-continuidad-de-autorizacion-del.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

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

Final integration PR: DocuArchiCore (#766 como coordinador; integración final tras los satélites reales)

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Repository | implementation | repo_build | none | Alta, proyección Contexto y persistencia aislada verificadas |
| 2 | MiApp.Services | implementation | repo_build | MiApp.Repository | Autorización, causa y huella compatibles con Repository; conjunto sin desplegar el intermedio |
| 3 | DocuArchi.Api | implementation | repo_build | MiApp.Services | Claims, DI y contrato HTTP Production; conjunto Services/API coherente |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Repository + MiApp.Services + DocuArchi.Api | Reconstrucción del conjunto, E2E reales, correlación manual y revisión ERR/LEG/DOC |

La secuencia conserva el contrato HTTP externo y exige despliegue conjunto de Services/API; no afirma compatibilidad binaria entre versiones internas cruzadas. No se introduce puente ni migración de datos. Los repos satélite permanecen sin PR hasta tener un diff real; consultar la distinción entre planificación y estado operativo en sync.md.

## Ajuste vigente de Radicación — D-08

Regla explícita del usuario posterior al contraste legacy: en nuevas altas ID_REMIT_DEST_INT y propietario se inicializan con el mismo destinatario B; Q07 conserva al autor A. MiApp.Repository incorpora un diff productivo focal en RegistroSolicitudRespuestaBuilder, sin contrato nuevo ni escritura adicional. La regla de autorización continúa por responsable/asignación. Esta sección sustituye las exclusiones originales del alta para ese único ajuste. El usuario autorizó después corregir el plan operativo del mismo SCRUM; dependencyResolution original se conserva sin atribuir nuevas resoluciones.

## Lectura y referencia operativa — tareas 2.8/2.9

Contexto proyecta `ID_REMIT_DEST_INT AS IdResponsable` y `ID_REMIT_DEST_INT AS IdPropietario`. La huella conserva la propiedad IdPropietario y su posición/tipo dentro del contexto v1, usando `(int?)contexto.IdResponsable` como valor. Los otros 12 campos mantienen orden/tipos; no se serializa directamente el contexto recibido ni se lo modifica. Se mantiene contrato y referencia anterior para contextos ya coherentes. La sustitución no escribe la columna física. Pruebas y evidencia: Evidencias/11-Pruebas-Proyeccion.json de la carpeta técnica Gestión/Preparación SCRUM-499.

El conjunto actualizado requiere Repository -> Services -> API -> integración Core. Repository tiene los dos ajustes focales de D-08; Models y DTOs conservan sus contratos. Esta secuencia sustituye la integración prevista antes de D-08 y exige reconstruir/desplegar el conjunto revisado. La matriz operativa inicial se conserva en evidence/plan-inicial; sync.md contiene la corrección autorizada del mismo ticket, comprobada con las funciones vigentes del publicador.

## Corrección operativa autorizada del mismo SCRUM

El usuario decidió corregir SCRUM-499, sin crear otro ticket. Revisión 1: estado/sync coincidentes con Repository, Services y API implementation_required; dependencias y PR Plan alineados. El plan inicial íntegro se conserva en evidence/plan-inicial/ y la autorización/deltas en evidence/scope-correction.json. Esta sección sustituye las instrucciones anteriores de mantener inalterada la clasificación inicial; no sustituye las pruebas ni la aprobación pendientes.

## Contexto documental de publicación

local-documentation.json declara MiApp.DTOs como contextRepositories con motivo y SHA exacto, conservando traceability_only y checkout limpio. El resolver documental lo inspecciona sin crear ramas ni PRs; rechaza contexto no declarado, alterado o duplicado. Ajuste de tooling sin cambios C# productivos ni CI, documentado en Docs/Architecture/Core/SCRUM-499-publicacion. La revisión final usa los repos principales, con cambios API ajenos temporalmente resguardados y restaurados al terminar.
