# SCRUM-499 — decisiones contrastadas con código

Estado: refinamiento técnico para revisión, 2026-11-10. No acredita implementación, ejecución E2E ni aprobación arquitectónica. Se conserva el prompt Jira íntegro en design.md. La compilación, entrega local y Swagger ejecutados antes corresponden al baseline y no prueban esta corrección.

## Decisión vigente posterior del usuario: D-08

ID_REMIT_DEST_INT es la referencia prioritaria para gestionar la respuesta. El alta inicializa id_usuario_gestion_propietario con el mismo destinatario validado; el actor del alta se conserva en Q07. Esta instrucción sustituye la interpretación del propietario como histórico del alta y la propuesta intermedia de omitirlo para copiar literalmente el INSERT VB. No amplía permisos ni autoriza reparaciones de datos existentes. D-08 prevalece sobre las restricciones de alcance exclusivamente lector de D-01/D-05 y sobre sus fundamentos históricos reproducidos más abajo.

Aplicado en RegistroSolicitudRespuestaBuilder: se reutiliza remitDestInternoId en ambos campos y se prioriza la columna canónica del propietario frente al alias ID_USER. Firmas compatibles, transacción y contrato HTTP conservados. Evidencia: 308 pruebas aprobadas sin omisiones, incluidas consultas del INSERT real y auditoría en MySQL temporal propio. Documentación técnica específica: Docs/Radicacion/Tramite/Core/SCRUM-499-responsable-inicial-respuesta/. La E2E HTTP completa desde el alta pasó: Evidencias/14-E2E-Desde-Alta-Real.json de Gestión/Preparación; cinco escenarios Production y limpieza propia acreditada.

## Ampliación vigente de D-08: fuente de propietario en Preparación

Por aclaración explícita del usuario, Contexto conserva IdPropietario pero lo proyecta desde ID_REMIT_DEST_INT, igual que IdResponsable. ComponerPreparacionAsync conserva esa propiedad dentro de la estructura v1 de contexto, reemplazando su contenido por IdResponsable mediante una proyección explícita de los 13 campos; no elimina la propiedad ni muta el objeto recibido. Con datos/versiones estables, el valor previo de propietario no cambia la referencia. La columna física conserva su valor; no se repara desde GET. Se conserva la referencia previa cuando propietario y responsable ya coincidían. Tareas 2.8/2.9 implementadas y 3.9/3.10 verificadas: 317 pruebas aprobadas, incluidas HTTP Production, referencia canónica previa y SELECT MySQL real aislado con propietario físico null/0/A/B.

## D-01: autoridad por campo

`RegistroSolicitudRespuestaBuilder` escribe actor del alta en `ID_USER`/`id_usuario_gestion_propietario` y destinatario en `ID_REMIT_DEST_INT`. `WorkflowManagedDestinationRepository.ResolveResponseAsync` y `WorkflowManagedDestinationResolver.ResolveAsync` usan este último para la entrega. `DapperCrudWorkflowRadicacionTransitionStore.UpdateAsync` conserva al propietario. La decisión inicial de corregir exclusivamente el lector se reabre por el contraste legacy solicitado por el usuario: el alta antigua omite el campo de propietario y este se escribe posteriormente al responder/confirmar. No representa necesariamente al autor histórico del alta. Resolver la diferencia del builder sin reparar filas históricas; ver el contraste al final.

## D-02: autorización por capas

Validar request, permiso `ra.gestion.respuesta`, identidad Gestión activa/habilitada y empresa; después área y `IdResponsable == actor.UsuarioId > 0`. El propietario no concede acceso, aunque coincida el área. Solo después comprobar tarea/ruta/radicado y asignación Workflow. Ausencia de responsable nunca activa fallback al propietario.

## D-03: asignación real

El alias Workflow procede únicamente del claim `defaulaliaswf`. Reutilizar `IWorkflowPreviewIdentityRepository.FindByManagementUserAsync` y `IWorkflowTaskPreviewRepository.FindActiveAsync`. Exigir identidad Workflow única, estado activo único de la tarea/ruta y usuario asignado coincidente. No aceptar mera existencia de tarea, IDs cliente, identidad sustituta ni GET de estructura (puede escribir). Ausencia de relación/asignación/alias: 403; ambigüedad o contexto cruzado después de acreditar responsable/área: 409. Fallo de lectura: 500 con causa preservada.

## D-04: compatibilidad y observabilidad

Mantener GET, parámetros, 200/400/401/403/409/500, AppResponses, códigos, no-store, X-Request-Id, bloqueos y puedeConfirmar=false. Conservar Preparar por interfaz consumida por controlador/pruebas: excepción LEG justificada por compatibilidad. Añadir XML útil a miembros afectados. Registrar reason controlada solo en logs junto a stage/operation/errorCode/metaStatus/durationMs/usuarioId/requestId; nunca divulgar propietario/área/empresa en envelope público. Reutilizar fábrica existente con detalles controlados.

## D-05: composición y límites

Cambiar servicio/controlador existentes y reutilizar dos lectores Workflow; sin SQL nuevo, DTOs, modelos, endpoints ni escrituras. La DI modular de Gestión debe resolver los lectores sin depender del orden de módulos. No cambiar Program.cs, terminación, React, almacenamiento, formalización ni conectores.

Revisión posterior: este era el alcance implementado y probado. La diferencia de alta descubierta en el legado requiere revisar esta decisión y el impacto de MiApp.Repository antes de una nueva implementación; no está corregida por el diff actual ni cubierta por el PASS E2E de terminación/Preparación.

## D-06: evidencia ejecutable

Unitarias y HTTP Production: B con propietario A; rechazos A/C, misma área, permiso, identidad ausente/inactiva, empresa/área, responsable ausente, contexto cruzado/ambiguo, asignación ajena/inexistente, lecturas fallidas y repetición sin escrituras. Regresiones de terminación/idempotencia. El inventario inicial por nombre SCRUM-499 no encontró cobertura con esa clave, pero la búsqueda focal localizó el recorrido gestionado de SCRUM-418/421, el GET real de SCRUM-472, fixtures exportados, login de destinatario y arranque Production de SCRUM-485: [inventario de reutilización](evidence/e2e-reuse-inventory.md). Enlazar esas piezas para E2E-01..05 con actores A/B/C y snapshots, sin rehacer el arnés. Reutilizar primero MySQL/almacenamiento aislados existentes, usando overrides; Docker no es requisito de los lectores/arneses encontrados. No usar datos del incidente ni configuración compartida para escribir.

### Plan de reutilización del recorrido existente

| Caso SCRUM-499 | Base reutilizable | Ampliación focal necesaria |
|---|---|---|
| E2E-01: entrega A -> B y Preparación de B | SCRUM-418: política/preview/POST/asignación; src/scrum421Managed.js; src/scrum421ManagedFixtures.js; GET de SCRUM-472 | Distinguir A/B antes del POST; obtener sesión real de B y consultar la misma respuesta/tarea devuelta o resuelta por backend. Conservar propietario A, área de B y controles de negocio. |
| E2E-02: rechazo de A/C | loginAsDestination de SCRUM-418 como antecedente; auth.js/config.js/httpClient.js exportados | Tres sesiones obligatorias y separadas, sin reemplazar claims. Exigir 403 de A y C sin datos ajenos, incluso si comparten área. |
| E2E-03: propietario=responsable | SCRUM-472: GET autorizado y contrato de respuesta | Usar fixture sintético independiente coincidente con asignación vigente; conservar bloqueos y confirmación deshabilitada. |
| E2E-04: repetición e idempotencia | Replay y snapshots de SCRUM-418/421; referencia estable y snapshot de SCRUM-472 | Repetir GET de B y POST con la misma intención/clave sobre el fixture propio; comparar estados, auditoría, propietario y responsable sin duplicar sucesor. |
| E2E-05: permiso/empresa/contexto | SCRUM-472: conflicto de tarea y anónimo; controles de autenticación de SCRUM-418 | Añadir identidades sintéticas reales sin permiso o de otra empresa y tarea cruzada, preservando 403/409 y el orden antienumeración. |

Punto de extensión: el escenario de SCRUM-499 debe consultar Preparación antes de limpiar el fixture. runManaged de SCRUM-421 ejecuta limpieza en finally; invocarlo y consultar después perdería el contexto. Reutilizar sus helpers exportados o introducir una extensión opcional antes de cleanup, conservando el comportamiento de sus consumidores existentes. No importar directamente los archivos test live para obtener funciones locales: registran pruebas y pueden activar recorridos ajenos. No duplicar auth, transporte HTTP, cliente MySQL ni arranque de host.

Primero verificar conexiones aisladas existentes con SCRUM421_RADICACION_CONNECTION_STRING y SCRUM421_WORKFLOW_CONNECTION_STRING, y alinear esos destinos con los overrides de la API Production. Reutilizar startApi de run-scrum485-real.cjs con directorios propios, workers controlados y nivel de logs que permita acreditar correlación de Preparación. No usar el modo --current-test-db de otro ticket como autorización de escrituras compartidas para SCRUM-499. Si falta una conexión o credencial, identificar esa precondición concreta; no inferir que falta todo el entorno por el estado de Docker.

La evidencia histórica permanece en sus carpetas: el PASS global de SCRUM-418 no acredita login de destino (not-executed), y la ejecución SCRUM-472 acredita Development. La ejecución propia debe registrar Production, tres logins realmente realizados y sus aserciones; ninguna de esas evidencias anteriores se reclasifica como resultado de SCRUM-499.

## D-07: documentación y publicación

Carpeta propia Docs/Workflow/Terminar/Core/SCRUM-499-continuidad-autorizacion-gestion-preparacion/, enlazada con SCRUM-418 y SCRUM-472. Aplicar DOC-01..08, LEG-01..08 y ERR-01..08 con hashes y revisión semántica. E2E pendiente impide aprobar/publicar/archivar. Referencias: openspec/context/multi-repo-context.md y openspec/context/OPSXJ_BACKEND_RULES.md; DI modular prevalece sobre registros individuales históricos en Program.cs.

## Alternativas y decisión

| Alternativa | Decisión y fundamento |
|---|---|
| Transferir propietario al terminar | No requerido por este ajuste. D-08 corrige la inicialización en el INSERT existente; el autor permanece en Q07. No se añade una escritura a terminación ni al GET. |
| Autorizar propietario OR responsable | Descartada: concede acceso adicional al anterior usuario y contradice el aislamiento requerido. |
| Autorizar solo por responsable/área | Insuficiente: no demuestra asignación Workflow efectiva ni pertenencia a tarea/ruta. |
| Responsable + controles actuales + asignación activa | Seleccionada: corrige el lector y conserva escrituras/historia. Datos incompletos fallan de forma segura; no se reparan desde GET. |

## Matriz de autoridad por campo y actor

| Campo/fuente | Escritor o lector contrastado | Significado en este recorrido | Efecto en autorización |
|---|---|---|---|
| id_usuario_gestion_propietario / ID_USER compatible | RegistroSolicitudRespuestaBuilder; PreparacionRespuestaRepository.Contexto; D-08 | Nuevas altas: mismo destinatario B que ID_REMIT_DEST_INT. El actor A queda en Q07. El contraste VB se conserva como antecedente, no como regla de inicialización seleccionada. | No tiene prioridad sobre ID_REMIT_DEST_INT ni concede acceso independiente; registros previos con valores distintos conservan controles por responsable/asignación. |
| ID_REMIT_DEST_INT | RegistroSolicitudRespuestaBuilder; WorkflowManagedDestinationRepository.ResolveResponseAsync; WorkflowManagedDestinationResolver.ResolveAsync | Responsable de respuesta y base del destino gestionado | Debe ser positivo e igual al actor Gestión autenticado. |
| ID_AREA | PreparacionRespuestaRepository.Contexto e Identidad | Área persistida de respuesta y del actor | Coincidencia obligatoria, sin actualizar ninguno de los campos. |
| Estado_Usuario / estado_usuario_para_gestion_respuesta / empresa | PreparacionRespuestaRepository.Identidad y Politica | Habilitación Gestión y pertenencia empresarial | Preservar filtros 1/1 y empresa de claims; Politica mantiene control de empresa de plantilla. |
| Relacion_Gestion / idU_suario | WorkflowPreviewIdentityRepository.FindByManagementUserAsync | Relación Gestión -> Workflow obtenida del servidor | Identidad única; no confundir IDs ni recibirlos por payload. Este lector no acredita por sí solo habilitación adicional del usuario Workflow. |
| estados_tarea_workflow | WorkflowTaskPreviewRepository.FindActiveAsync | Estado con FECHA_FIN nula y ESTADO_TAREA=0 | Estado único de tarea/ruta asignado a la identidad relacionada; sin asumir autorización por existir. |
| ID_TAREA_WF / ID_RUTA_WF / RADICADO | PreparacionRespuestaRepository.Contexto; store DA de terminación | Pertenencia persistida respuesta/tarea/ruta/radicado | Comprobar después de responsabilidad/área; contexto incompleto o cruzado no amplía acceso. |

La búsqueda directa de id_usuario_gestion_propietario/IdPropietario en producción Services/Repository/Models/API encuentra el builder, la proyección, el lector repository y el servicio de preparación. No se afirma que este inventario describa todo el legado o consumidores externos. ID_REMIT_DEST_INT tiene otros consumidores intactos: no se cambia su escritura ni su significado global.

| Actor | Propietario | Responsable | Asignación/controles | Resultado |
|---|---|---|---|---|
| B | A | B | Vigentes, empresa/área correctas | 200, puede conservar bloqueos funcionales. |
| A | A | B | A sin responsabilidad operativa | 403, incluso en misma área. |
| C | A | B | Sin relación operativa | 403 sin contexto. |
| B | B | B | Vigentes | Caso coincidente conserva 200. |
| Cualquiera | Cualquier valor | Ausente/no positivo | No hay autoridad operativa verificable | 403 sin fallback ni reparación. |
| B | A | B | Estado activo ajeno/ausente | 403 sin composición. |
| B | A | B | Acceso acreditado, contexto cruzado o ambiguo | 409 seguro. |

## Contrato y puntos de pérdida de causa

| Frontera | Contrato actual que debe preservarse | Verificación de implementación |
|---|---|---|
| GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/preparacion?idTareaWf=... | [Authorize], GET sin body, no-store y X-Request-Id; actor desde CurrentUserService | No introducir IDs de actor/alias desde cliente ni modificar React. |
| Claims -> ActorPreparacion | usuarioid, emp, defaulalias y permiso; se propone alias Workflow desde defaulaliaswf | El actor interno cambia coordinadamente con su productor y fixtures. No se modifica DTO JSON. |
| Dapper -> repository | QueryResult.Success/Cause y excepciones tipadas | Lectura fallida nunca equivale a ausencia exitosa. |
| Lectores Workflow -> servicio | WorkflowPersistenceFailure conserva causa; las consultas son puras | Encapsular causa/operación sin capturar cancelación como fallo técnico ni convertirla en 403. |
| Servicio -> fábrica -> HTTP | errors[].Code/UserMessage, message y meta.RequestId; Metadata.Stage/Operation/TechnicalDetail, TechnicalCode cuando conocido | Production serializado, causa conocida/desconocida y fallo sin excepción; descripciones controladas en vez de ex.Message. |
| Logs internos | stage/operation/errorCode/metaStatus/durationMs/usuarioId/requestId | Añadir reason controlada sin datos ajenos; Operation=Contexto no identifica por sí sola la rama de rechazo. |

Mantener 400 por solicitud inválida y 401 por falta de autenticación; 403 por acceso, 409 por contexto de un actor ya autorizado y 500 por lectura fallida. No cambiar el contrato HTTP de terminación. El fallo secundario transaccional se cubre mediante regresiones existentes de terminación; no se añade rollback a una lectura sin escrituras.

## Rutas, responsabilidades y traspasos

| Repositorio | Rutas previstas | Responsabilidad |
|---|---|---|
| MiApp.Services | Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaService.cs | Corregir autorización, verificar asignación, preservar causa y razones internas; documentar interfaz/constructor/miembros afectados. |
| DocuArchi.Api | Controllers/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaController.cs; Infrastructure/DependencyInjection/GestionCorrespondenciaRespuestaServiceCollectionExtensions.cs | Transportar alias de claims y componer lectores en extensión modular. |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests/PreparacionRespuestaTests.cs y PreparacionRespuestaContinuidadTests.cs; Tools/e2e-agent/test/scrum499ContinuidadAutorizacion.live.e2e.test.js; carpeta técnica propia | Tests, fixtures, E2E, documentación y evidencia. |
| MiApp.Repository | RegistroSolicitudRespuestaBuilder y PreparacionRespuestaRepository.Contexto | D-08: propietario inicial=destinatario y proyección de ambos IDs desde ID_REMIT_DEST_INT; lectores Workflow intactos. |
| MiApp.Models | Proyecciones actuales de Preparación y Workflow/Terminar | Contexto reutilizado sin cambio productivo. |
| MiApp.DTOs / Abstractions / frontend | Contratos/fuentes de consulta | Sin cambio previsto ni PR vacío. |

La API mantiene los mismos IDs públicos y envelope. El frontend de contexto está en ../../DocuArchiCore.react; la búsqueda focal en gestionCorrespondencia no localizó un consumidor de Preparación que permita acreditar cobertura UI. No se presenta esa ausencia como prueba de todos los clientes ni se implementa React en este ticket.

Cada traspaso a Services/API debe enlazar explícitamente [AGENTS.md](../../../AGENTS.md), [LEG-01..08](../../../Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [DOC-01..08](../../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y [estándar arquitectónico](../../../Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md). No se heredan desde el coordinador. Exigir XML real y nombres españoles con excepciones de contrato por miembro; API serializada en Production, causa, sanitización antes de truncar, correlación y compatibilidad; revisión apiErrorReview con ocho requisitos y código/prueba/resultado por SHA256, además de codeReadabilityReview y validación documental local. Identificar consumidores, commits revisados y rutas reales de Evidencias. No certificar runtime por un PASS textual.

## Trazabilidad y prerequisitos

| Decisión | Requisitos | Tareas principales |
|---|---|---|
| D-01 | RQ-01, RQ-09 | 1.1, 2.1, 3.1, 5.1 |
| D-02 | RQ-01, RQ-02, RQ-04 | 1.2, 2.1, 3.1, 3.2, 3.6 |
| D-03 | RQ-03, RQ-04 | 1.3, 2.2, 2.3, 3.3 |
| D-04 | RQ-04, RQ-05, RQ-08 | 2.5, 2.6, 3.4, 3.5, 3.6, 5.4, 5.5 |
| D-05 | RQ-08 | 2.4, 5.7 |
| D-06 | RQ-06, RQ-07, RQ-08 | 3.7, 3.8, 4.1..4.7 |
| D-07 | RQ-09 | 5.1..5.7, 6.1 |

E2E-01 entrega y GET de B; E2E-02 rechazos A/C; E2E-03 propietario=responsable; E2E-04 repetición/replay; E2E-05 permiso/empresa/contexto. Reutilizar los componentes de la matriz D-06 en bases y almacenamiento propios ya aislados; provisionar únicamente lo que la verificación demuestre ausente. Ninguna semilla puede copiar datos sensibles. No establecer propietario=B ni alterar responsable después del POST para hacer pasar el caso. No ejecutar sobre respuestas 758/636, tareas 1124/924 ni radicados del incidente. Capturar antes/después, UTC, actor sintético, requestId, HTTP, binarios y hashes, sin tokens/SQL sensible/rutas físicas.

Prerrequisitos por verificar antes de ejecutar: conexión MySQL/almacenamiento aislados existentes, configuración de API Production y tres logins sintéticos. Los arneses encontrados usan MySQL real configurado y permiten overrides sin Docker; no declarar el entorno bloqueado porque su daemon esté apagado. Comprobar disponibilidad y aislamiento antes de proponer nueva infraestructura. Las evidencias históricas de SCRUM-418 omiten login de destino por falta de credencial y SCRUM-472 acredita Development: estos límites no son PASS de SCRUM-499. No hay una decisión funcional que permita sustituir la E2E por mocks.

## Integración y reversión

Secuencia propuesta: Services -> API -> integración Core. La compatibilidad declarada es del contrato HTTP; no afirmar compatibilidad binaria entre versiones cruzadas del constructor/actor internos. Construir y desplegar Services/API juntos desde el conjunto verificado; no desplegar un intermedio que omita el alias y rechace solicitudes legítimas. Revertir ambos binarios al conjunto previo si falla validación. No hay migraciones ni datos que revertir; la reversión devuelve el defecto original y debe declararse.

El PR coordinador #766 existe por la creación inicial del cambio; este refinamiento no crea, publica ni aprueba nuevos PRs. Por instrucción expresa posterior, el plan de este mismo ticket se corrigió antes de publish y conserva snapshot íntegro de la clasificación inicial. La función vigente del publicador comprueba la coincidencia estado/sync corregidos; no se modifica el gate. La fase sigue planning y las validaciones pendientes no se aprueban por corregir el alcance.

## Contraste legacy solicitado por el usuario

La inspección de DocuArchiNet contradice la interpretación anterior del propietario como autor histórico del alta. Ver Docs/Workflow/Terminar/Core/SCRUM-499-continuidad-autorizacion-gestion-preparacion/07-Contraste-Con-Legado.md y Evidencias/08-Contraste-Legado.json. Se reabren D-01/D-05: preservar los resultados anteriores en su alcance, resolver la diferencia de escritura temprana del builder y exigir una E2E nueva desde el alta real aislada. No cambiar propietario al destinatario por inferencia, ni actualizar datos históricos para simular compatibilidad.

## Corrección operativa vigente autorizada por el usuario

«mejor corregir el tiket actual»: conservar SCRUM-499 y ajustar su plan inicial al alcance ya implementado. Repository/Services/API pasan a implementation_required con secuencia Repository -> Services -> API -> Core. DTOs/Models continúan sin diff productivo. Snapshot original y deltas auditables en evidence/plan-inicial/ y evidence/scope-correction.json. Se reemplaza la propuesta de otro ticket; no se desactivan gates ni se acreditan validación manual, PRs satélite o merges pendientes.

## Aceptación manual del usuario

Confirmación expresa posterior: radicado 2600456700156 desde radicación y envío a Gestión, todo OK. La aceptación manual cierra 4.8 y sustituye su demanda anterior de reproducir el fallo histórico como prerrequisito. Evidencia 17 atribuida al usuario; sin inventar URL, actor, HTTP, RequestId ni causa del intento previo. Revisión final y publicación conservan sus comprobaciones pendientes.
