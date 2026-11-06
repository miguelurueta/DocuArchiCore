# Refinamiento propuesto de SCRUM-485 — BE-12

## Ampliación aprobada 2026-11-05: D-28 / RQ-28

La modalidad depende de relaciones validadas: sin vínculos Nuevo1; solo expediente Anexo2; uno o varios radicados Relacionado3; expediente y radicados simultáneos Relacionado3 conservando ambos. Interna/Externa sigue independiente. Retirar casillas React y mostrar modalidad derivada; backend autoritativo y contrato público existente conservado. No descartar identidades inválidas ni eludir obliga_exp_radicado. Conservar rechazo compatible de relacionado3 explícito sin referencias; el formulario nuevo envía1 cuando se limpian ambas relaciones.

Plan30.1..30.16: auditar configuración y consumidores antes de cambiar su clave; resolver modalidad canónica después de validar identidades; preservar expediente/Q04 y rollback; separar mapper/UI; verificar unitarias, SQL, contrato HTTP Production, errores y regresión; preparar y ejecutar E2E real una a una autorizada. El caso combinado es decisión nueva aprobada, no compatibilidad legacy ya demostrada. No hay implementación ni nuevas altas por esta planificación. Véase [documento35](../../../Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/35-Politica-Nuevo-Anexo-Relacionado.md).

Fuente: [BE-12 completo](../../../Docs/Architecture/Radicacion/Core/PROMPT-12-BE-CORRECCION-PROPIETARIO-INICIAL-TAREA-WORKFLOW.md), incorporado en Jira y design.md. Aplican [OPSXJ_BACKEND_RULES](../../context/OPSXJ_BACKEND_RULES.md), [AGENTS del coordinador](../../../AGENTS.md), [ERR-01..08](../../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Contexto: [multi-repo](../../context/multi-repo-context.md).

Estado: refinamiento original aplicado a las 53 tareas iniciales de tasks.md. Ampliación autorizada el 2026-11-01: ocho correcciones de alta, D-08..D-15/RQ-08..RQ-15 y aceptación E2E posterior a la corrección. Las tareas completadas originales se conservan; la revisión global vuelve a pendiente. Los borradores de `.tmp/scrum485/stage` y el mapa preliminar de 21 tareas son antecedentes; tasks.md es la fuente vigente.

## Problema y resultado esperado

Hoy el alta obtiene al radicador desde el actor autenticado, pero obtiene usuario Workflow, grupo y actividad inicial desde el destinatario. La autorización posterior obtiene su identidad por el actor Gestión. Esto permite crear una tarea que el propio radicador no puede operar por diferencia de propietario.

| Dato | Fuente actual observada | Fuente propuesta |
|---|---|---|
| Actor Gestión | Claim `usuarioid` validado por el controller | Se conserva |
| Radicador | Relación del actor Gestión | Se conserva |
| Propietario inicial Workflow | `Relacion_Workflow` del destinatario | Identidad única del actor Gestión, contrastada con su relación Workflow |
| Grupo y actividad inicial | Cuenta/grupo del destinatario | Cuenta/grupo del actor compatibles con la ruta backend |
| Destinatario y responsable de respuesta | Destinatario del request canónico | Se conservan |
| Ruta, gabinete y flujo | Resolución backend existente y sus validaciones | Se conservan; los conflictos se rechazan |
| Usuario específico del flujo | Configuración de inicio del flujo | Se conserva si es cero o compatible; no sustituirlo por el actor |

Ejemplo de aceptación con datos aislados: actor A tiene Workflow A/grupo A/actividad A y radica para B. El estado inicial debe guardar usuario y actividad A, mientras la respuesta debe conservar B. Cambiar solo B por C no debe cambiar al propietario inicial. Los IDs del incidente histórico son diagnóstico y no se usan como constantes ni fixtures mutables.

## Evidencia contra el código actual

| Archivo | Hallazgo verificable | Consecuencia |
|---|---|---|
| `DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionController.cs`, `RegistrarEntrante` | Valida `usuarioid` y delega `idUsuarioGestion`; respuestas fallidas del servicio son HTTP 400 | Mantener frontera, ruta y manejo de estados ajenos al cambio |
| `MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs`, líneas 153, 357 y 821 | Lee al actor al inicio, pero el validador privado vuelve a consultar usando `Destinatario.id_Remit_Dest_Int` | Reutilizar la estructura del actor; retirar al destinatario de esa decisión |
| Mismo servicio, `ValidarActividadRelacionadaGrupoAsync` y `RegistrarTareaWorkflowInternaAsync` | Grupo/actividad se derivan de esa cuenta y se entregan juntos al repositorio | Corregir el conjunto; cambiar solo el usuario es insuficiente |
| `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs`, `FindByManagementUserAsync` | Consulta por `Relacion_Gestion` con `Limit = 2` | Reutilizar la lectura canónica y comprobar unicidad explícita |
| `MiApp.Services/Service/Workflow/Terminar/WorkflowPreviewAuthorizationService.cs`, `ResolveAsync` | Rechaza cero/múltiples identidades y forma la identidad del actor | No debilitar autorización ni crear resolución incompatible |
| `MiApp.Services/Service/Radicacion/Terminar/WorkflowTerminationPolicyGateway.cs`, resolución de propietario | Usuario específico de flujo contradictorio con propietario normal produce inconsistencia | Rechazar la configuración antes de crear una tarea contradictoria |
| `MiApp.Repository/Repositorio/Workflow/RutaTrabajo/RegistroRadicadoTareaWorkflowRepository.cs`, líneas 157–168 | Guarda actividad y usuario recibidos, selección inicial y marcador | Mantener INSERT y preparación; corregir los argumentos en el servicio |
| `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroSolicitudRespuestaBuilder.cs` | `ID_REMIT_DEST_INT` procede del destinatario | No reemplazarlo por el actor |
| `DocuArchi.Api/Program.cs` y `WorkflowTerminarServiceCollectionExtensions.cs` | Ya existen registro del servicio, identidad Workflow e IHttpContextAccessor | No se demuestra necesidad de cambiar DI ni Program.cs |

Estas observaciones describen los checkouts revisados; no certifican qué binario creó la tarea histórica 1071.

## Decisiones

- D-01 / RQ-01: reutilizar la estructura Gestión ya leída y `IWorkflowPreviewIdentityRepository.FindByManagementUserAsync` (Limit=2). Exigir exactamente una fila y coincidencia con Relacion_Workflow del actor, grupo y ruta de la cuenta. No consultar al destinatario para elegir propietario.
- D-02 / RQ-02: leer la cuenta con el repositorio existente y diagnóstico en memoria. Verificar Relacion_Gestion, ESTADO_USUARIO y fecha_limite_acceso conforme a login Workflow (comparación de fecha local). Validar grupo habilitado, ruta habilitada y actividad existente de esa ruta mediante una consulta focal DapperCrudEngine/QueryOptions. La actividad no tiene columna de habilitación: no inventarla.
- D-03 / RQ-03: conservar ruta y configuración backend. El usuario específico de flujo cero sigue cero; un usuario distinto del actor es incompatible con el propietario efectivo del gateway y se rechaza antes de escribir. La actividad de grupo y el registro de actividad de flujo son identificadores de conceptos diferentes; no sustituirlos.
- D-04 / RQ-04: conservar request/destinatario, radicador, solicitud de respuesta, selección, marcadores, INSERT parametrizado y transacciones. Módulo 3 no consulta identidad nueva. La tarea existente se reutiliza sin reasignación.
- D-05 / RQ-05: errores nuevos de identidad/configuración devuelven HTTP 400 como las validaciones actuales, con código, mensaje funcional y metadata técnica controlada. Reutilizar diagnósticos existentes de persistencia y su proyección por lista permitida; no publicar mensajes del proveedor. Correlacionar con TraceIdentifier mediante IHttpContextAccessor y logs estructurados seguros. Las ramas preexistentes ajenas al cambio conservan su contrato.
- D-06 / RQ-06: demostrar parámetros exactos actor A/destinatario B, diferencias de grupo/actividad, rechazos previos a escritura, compatibilidad y autorización posterior; HTTP real en host de prueba Production. Inspeccionar y ejecutar integración aislada y E2E focal cuando las precondiciones estén disponibles. Un bloqueo deja aceptación pendiente.
- D-07 / RQ-07: documentos propios de SCRUM-485 con antecedentes y evidencia real. Inventario y diagramas contra fuentes, control local DOC, revisión semántica LEG y evidencia ERR por requisito. Ninguna tarea nueva en CI.

## Decisiones ampliadas D-08..D-15

Autorización: el 2026-11-01 el usuario pidió agregar las correcciones exploradas como tareas de SCRUM-485 y continuar con E2E después. Se enlaza el detalle y las fuentes en [10-Ampliacion-Correcciones-Alta-Radicacion.md](../../../Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/10-Ampliacion-Correcciones-Alta-Radicacion.md).

- D-08 / RQ-08: un estado 0 por alias/radicador/plantilla en las modalidades de alta que lo crean (hoy módulos de envío 2 y 3). Proteger alta y toma con el mismo mecanismo de exclusión respaldado por la base; definirlo contra las filas y motores reales en 11.1 antes de implementar. El rechazo no genera nuevo radicado ni consume consecutivo. No confundir actor Gestión con id_usuario_radicado. Si ya existen varios activos, rechazar la creación y diagnosticar la inconsistencia sin elegir uno ni corregir históricos.
- D-09 / RQ-09: generar RADICADO dinámico desde el consecutivo backend definitivo. La comprobación previa de relaciones no reemplaza su preparación posterior. Mantener relaciones/configuración, reutilización y autoría; impedir que un hint del request sustituya el consecutivo.
- D-10 / RQ-10: separar el remitente externo de DESTINATARIO de respuesta, el responsable interno y el propietario inicial. Usar requiere_respuesta para TIPO_RESPUESTA_ELAB_USUARIO, conforme a la lectura legacy comprobada; no sustituirla por obliga_respuesta_radicado_tramite.
- D-11 / RQ-11: retirar asignaciones constantes erróneas de Flag_Flow solo con matriz de etapas/modalidades/consumidores. Para el caso módulo 2 comparado, plantilla 2 antes del vínculo y 7 después de confirmarlo; general 0 al alta. Sin aplicar 7 al fallo, a todos los módulos ni al GET de política; no confundir Flag_Flow con estado DA ni marcadores Workflow.
- D-12 / RQ-12: una fecha operativa local tipada por alta mediante IDateHelper existente, transmitida internamente a las escrituras que representan ese mismo evento. Conservar fecha documental, vencimiento y tiempos técnicos UTC separados; no sustituir selección histórica por Now ni migrar reloj del sistema completo.
- D-13 / RQ-13: resolver la incompatibilidad de vencimiento reproduciendo la regla de días laborales contrastada con el legado para Radicación y sus feriados configurados. Probar otros consumidores antes de modificar el servicio compartido. No forzar el resultado con constantes ni recalcular silenciosamente el vencimiento recibido en el POST.
- D-14 / RQ-14: completar desc_op/CAMPOS de la auditoría de dominio usando campos y formato reales, dentro del límite DA actual. No copiar SQL concatenado legacy ni publicar el contenido documental en logs técnicos/respuestas/evidencias.
- D-15 / RQ-15: nuevo E2E después de correcciones y pruebas focales sobre las bases actuales del equipo, sin Docker y con procedencia del binario. Entradas equivalentes salvo TipoRadicado moderno válido declarado; no inventar PLACA ni fechas para superar validación. Comparar tablas, distinguir diferencias esperadas de defectos y mantener la matriz de configuraciones pendiente hasta ejecutar cada caso con el usuario. Preservar evidencia original y reabrir aceptación/revisión global.

La conservación original de todos los marcadores/fechas de D-04 se limita por D-11/D-12 para las nuevas altas autorizadas. BE-13 y Prompt 18 siguen separados. No se autoriza reparar registros previos ni se declara aprobada una implementación aún pendiente. ERR-01..08 aplica a los rechazos nuevos y al manejo de fallos afectado; conservar contratos HTTP existentes y demostrar compatibilidad, causa, sanitización y correlación Production.

## Impacto propuesto por repositorio

Esta matriz conserva el impacto del alcance original. Para la ampliación prevalecen la sección siguiente de decisiones ampliadas y sync.md; Services/Repository también cambiarán preparación/persistencia de alta, no solo identidad/grupo.

| Repositorio | Cambio previsto | Archivos o límites |
|---|---|---|
| MiApp.Services | Implementación principal | `Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs` y catálogo/factory focal de errores dentro de `Tramite/Errors` si los mecanismos actuales no cubren los motivos |
| MiApp.Repository | Ampliación focal de lectura | `Repositorio/Workflow/Grupo/GruposWorkflowR.cs`: comprobar contexto completo de grupo/actividad/ruta con QueryOptions y causa preservada. No cambiar el INSERT de tareas |
| DocuArchiCore | Especificación, pruebas, documentos y evidencias | Tests existentes de Radicación/Workflow, caso HTTP y carpeta propia SCRUM-485 |
| DocuArchi.Api | Consulta y prueba del consumidor HTTP | Sin cambio de controller/DI previsto; verificar serialización real y correlación |
| MiApp.DTOs / MiApp.Models | Consulta de contratos y campos existentes | Sin cambios previstos; no agregar DTO público ni inventar esquema |
| React | Revisión del consumidor existente | Sin cambio previsto ni envío de IDs de propietario |

La matriz inicial fue refinada en `sync.md` y `orchestration-state.json` con Services/Repository como implementación, sin abrir PRs vacías para API/DTOs/Models. Composición propuesta: secuencia compatible Repository → Services → coordinador; verificación integrada de los SHAs efectivos y reconstrucción final antes de merge. No se han creado ramas ni PRs satélite.

## Matriz mínima de aceptación

| Caso | Resultado exigido | Evidencia requerida |
|---|---|---|
| A radica para B | Propietario/grupo/actividad A; respuesta y destino B | Parámetros exactos y filas persistidas aisladas |
| A radica para A | Alta válida sin duplicación | Conteo y parámetros exactos |
| Solo cambia destinatario B → C | Propietario inicial sigue A | Prueba diferencial del servicio |
| Solo cambia actor A → D | Propietario y actividad proceden de D | Prueba diferencial del servicio |
| Actor sin relación y destinatario válido | Error anterior a toda escritura; sin fallback | Repositorios de escritura no invocados |
| Relación cruzada o múltiples cuentas por Gestión | Rechazo; no elegir primera fila | Consulta canónica y prueba de cardinalidad |
| Cuenta bloqueada/vencida; grupo ausente/bloqueado; actividad ausente | Rechazo anterior al alta | Casos por causa y consulta real de contexto |
| Ruta incompatible o deshabilitada | Rechazo sin sustituir la ruta backend | Parámetros, diagnóstico y ausencia de escrituras |
| Usuario específico de flujo cero o igual al actor | Configuración conservada y propietario efectivo coherente | Parámetros y regresión del gateway |
| Usuario específico de flujo distinto | Error previo sin borrar ni cambiar el campo | Ausencia de escrituras y request intacto |
| Hints manipulados o alias ausente | Datos del cliente no deciden identidad; alias requerido falla antes de escribir | Pruebas negativas y contrato HTTP |
| Módulo 3 sin identidad Workflow | No incorporar nuevas consultas/requisitos Workflow | Regresión del recorrido actual |
| Tarea reutilizable | No crear otra ni reasignar la existente | Verificación de llamadas y estado sin modificación |
| Tercero o destinatario intenta terminar | Mantener rechazo por propietario | Regresiones de autorización, preview y gateway |
| Dependencia falla con causa conocida/desconocida o resultado fallido | Diagnóstico seguro con causa disponible y correlación | HTTP serializado y logs en Production |
| Persistencia falla y rollback también, cuando esa rama exista | Conservar causa principal y distinguir la secundaria | Integración aislada de los límites transaccionales existentes |

## Mapa atómico propuesto para reemplazar la plantilla

No se trata de una lista de tareas ejecutadas. Cada entrada especifica resultado, área, decisión/requisito y verificación. El diseño anterior permite revisar estas tareas antes de implementarlas.

- [ ] 1.1 [S] Sincronizar el impacto Services/Repository y la secuencia compatible de integración. Área/archivos: `sync.md`, `orchestration-state.json`, `design.md`. Origen: D-01, RQ-01. Verificación: satélites de código identificados y sin PRs vacías de contratos intactos.
- [ ] 1.2 [M] Completar la trazabilidad de autenticación, fuentes de sesión legacy y contratos previos. Área/archivos: antecedentes SCRUM-92/93/95/98/329/417/418/421 y carpeta de evidencias SCRUM-485. Origen: D-04, RQ-04. Verificación: tabla fuente/consumidor con archivos y commits revisados, distinguiendo observación de inferencia.
- [ ] 2.1 [M] Incorporar lectura del grupo con actividad y ruta habilitadas conservando causa de consulta fallida. Área/archivos: `MiApp.Repository/Repositorio/Workflow/Grupo/GruposWorkflowR.cs`. Origen: D-02, RQ-02. Verificación: QueryOptions parametrizados, relaciones comprobadas y prueba de éxito/ausencia/fallo.
- [ ] 2.2 [M] Resolver identidad única del actor con la consulta canónica y contrastar relación inversa y cuenta vigente. Área/archivos: `MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs`. Origen: D-01, RQ-01. Verificación: A/B, ausencia, ambigüedad y relaciones cruzadas sin escrituras.
- [ ] 2.3 [M] Validar contexto de grupo/actividad/ruta y usuario específico de flujo antes del alta. Área/archivos: validación privada del servicio de registro. Origen: D-02, RQ-02; D-03, RQ-03. Verificación: tabla de configuraciones compatibles/incompatibles con request conservado.
- [ ] 2.4 [S] Entregar usuario y actividad del actor a la creación inicial conservando los demás argumentos. Área/archivos: llamada a `RegistrarTareaWorkflowAsync` en el servicio. Origen: D-04, RQ-04. Verificación: aserciones exactas; destinatario, radicador, selección y marcador preservados.
- [ ] 3.1 [M] Añadir diagnóstico focal de identidad/configuración mediante catálogo y proyección segura existente. Área/archivos: `MiApp.Services/Service/Radicacion/Tramite/Errors`. Origen: D-05, RQ-05. Verificación: códigos y motivos distinguibles sin publicar mensajes crudos ni datos sensibles.
- [ ] 3.2 [S] Correlacionar las respuestas afectadas y logs estructurados con la solicitud HTTP. Área/archivos: servicio de registro y pruebas del host. Origen: D-05, RQ-05. Verificación: mismo RequestId, Stage, Operation, ErrorCode, MetaStatus, DurationMs y usuario resuelto, sin secretos.
- [ ] 4.1 [M] Corregir fixtures y expectativas históricas que atribuyen el propietario al destinatario. Área/archivos: `tests/TramiteDiasVencimiento.Tests/RegistrarRadicacionEntranteServiceTests.cs`. Origen: D-06, RQ-06. Verificación: actor/destinatario distintos; conservar aserciones exactas de usuario y actividad.
- [ ] 4.2 [M] Cubrir matriz diferencial y rechazos previos a escrituras. Área/archivos: pruebas focales del servicio SCRUM-485. Origen: D-01, RQ-01; D-02, RQ-02; D-03, RQ-03. Verificación: cada fila de la matriz de identidad/contexto con resultado esperado y ninguna escritura en rechazo.
- [ ] 4.3 [M] Probar la respuesta HTTP real con autenticación de prueba y configuración Production. Área/archivos: pruebas HTTP de registro en `TramiteDiasVencimiento.Tests`. Origen: D-05, RQ-05. Verificación: claims del actor, JSON, HTTP 200/400 preservados donde corresponda, causa conocida/desconocida y fallo sin excepción.
- [ ] 4.4 [M] Comprobar sanitización, correlación y compatibilidad de errores ajenos al cambio. Área/archivos: pruebas HTTP/logs y consumidor React revisado. Origen: D-05, RQ-05. Verificación: secretos/rutas/SQL ausentes y message/Code/status preexistentes sin modificación.
- [ ] 4.5 [M] Ejecutar persistencia aislada con proveedor real del recorrido afectado. Área/archivos: fixtures y pruebas de integración de registro/tarea/relaciones. Origen: D-06, RQ-06. Verificación: filas A/B y rechazo sin filas; fallos/rollback en límites actuales, u omisión explícita si falta infraestructura.
- [ ] 4.6 [M] Incorporar y ejecutar E2E focal A/B con verificación persistida y datos aislados. Área/archivos: `Tools/e2e-agent`. Origen: D-06, RQ-06. Verificación: evidencia real de alta con propietario A/responsabilidad B; sin tocar tareas del diagnóstico ni ampliar a terminación productiva.
- [ ] 4.7 [M] Verificar regresiones de módulo 3, reutilización, toma de pendientes y autorización posterior. Área/archivos: pruebas del servicio, provisioner y gateway/preview Workflow. Origen: D-04, RQ-04. Verificación: sin reasignación, sin nuevos requisitos en módulo 3 y rechazo de terceros conservado.
- [ ] 5.1 [M] Documentar el cambio en carpeta propia con antecedentes, contratos, inventario y casos de uso. Área/archivos: `Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/01..09`. Origen: D-07, RQ-07. Verificación: fuentes y comportamiento documentados coinciden con los archivos finales; pendientes enumerados.
- [ ] 5.2 [M] Preparar los cuatro diagramas requeridos y contratos estructurales del alcance. Área/archivos: `Diagramas/01..04`, `documentation-local.json`, `diagram-contract.json`, `local-documentation.json`. Origen: D-07, RQ-07. Verificación: símbolos y firmas reales, actores/conceptos explícitos, sin duplicar documentación histórica.
- [ ] 5.3 [M] Ejecutar validación documental local y revisión semántica LEG de miembros afectados. Área/archivos: comandos `opsxj:docs-validate-local`, `opsxj:code-readability` y evidencia por hash. Origen: D-07, RQ-07. Verificación: resultado vigente local, sin añadir CI ni declarar validación semántica por etiquetas XML.
- [ ] 5.4 [M] Registrar revisión ERR-01..08 por requisito con resultados y hashes finales. Área/archivos: `architecture-review.json.apiErrorReview` y evidencias SCRUM-485. Origen: D-05, RQ-05. Verificación: ocho requisitos con evidencia ejecutada, sin aprobar omisiones ni artefactos exclusivamente textuales.
- [ ] 6.1 [M] Verificar build y suite focal contra los commits finales de cada repo. Área/archivos: proyectos Services/Repository/Api/coordinador y evidencias de pruebas. Origen: D-06, RQ-06. Verificación: compilación y pruebas reales del código final, sin depender de binarios previos.
- [ ] 6.2 [S] Publicar solo después de revisión vigente y aceptación verificable. Área/archivos: PR coordinador y PRs satélite requeridas. Origen: D-07, RQ-07. Verificación: SHAs revisados, gates satisfechos y pendientes declarados; respetar `-MeasurePublish` al ejecutar publish. <!-- opsxj:post-publish -->

Conteo propuesto: 21 tareas, 4 S y 17 M; sin tareas L. Cobertura D-01..D-07 y RQ-01..RQ-07. Propone sustituir las 38 tareas genéricas actuales; no borra trabajo completado, pues todas estaban sin marcar.

## Verificación ya ejecutada y pendientes

- Prueba base ejecutada antes de aplicar código: `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RegistrarRadicacionEntranteServiceTests|FullyQualifiedName~RegistroRadicadoTareaWorkflowRepositoryTests|FullyQualifiedName~RegistrarRadicacionEntranteRepositoryTransactionTests" --no-restore --verbosity quiet`: 60 aprobadas, 0 fallidas, 0 omitidas. Es baseline del código actual, no aceptación de una corrección.
- Inventario `npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope SCRUM-485 --format json`: sin cobertura específica para SCRUM-485. Falta preparar y ejecutar el escenario focal. Hay arneses históricos de Radicación que deben revisarse para reutilización segura.
- Pendiente: completar fuente de las sesiones legacy hasta autenticación; no basta la llamada observada de Asignar_radicado.
- Pendiente: demostrar con proveedor real que la lectura de contexto y las reglas de habilitación usan el esquema efectivo. Los modelos C# y consultas existentes sustentan el diseño, pero no sustituyen prueba SQL.
- Pendiente: ejecución HTTP Production, integraciones, E2E, revisión LEG/DOC/ERR y reconstrucción final. No hay PASS de aceptación ni aprobación arquitectónica de implementación.
- Impacto y tareas sincronizados al retomar el flujo; no repetir `orchestrate:new` para regenerar y perder el contenido refinado.

## Límites y trazabilidad de fuentes

Revisión inicial: Services ce728b92662ae86ba0ea8a4d3c93ee0cb49a3aa3; Repository 1133fe1b1959005ef0b91effaad7826e95618c14; API e4966c48ac128829115641b125c008ce0600d237. API contiene cambios locales previos ajenos (logger de política y configuración), que deben conservarse fuera del diff de SCRUM-485. DTOs permanece en otra rama de trabajo y se consulta sin editar.

El alta DA confirma su transacción antes de crear Workflow: esta corrección adelanta validaciones, pero no crea atomicidad distribuida. No implementar compensaciones nuevas. Las tareas 968, 1070 y 1071 son exclusivamente diagnóstico.

En legado, Asignar_radicado entrega actividad/usuario de sesión a Registra_flujo_documento. Contrastar el origen de sesión y documentar evidencia; no copiar Session ni SQL concatenado.


### Entrada positiva y resultado posterior — 2026-11-02

Para ejecutar la E2E solicitada se reutilizó la entrada legacy 0100 y se declararon dos diferencias modernas: TipoRadicado INTERNA (2) y PLACA del fixture existente 0098. No se inventaron valores ni se cambió metadata; PLACA es independiente de interna/externa. La elección del fixture es del agente, no una selección atribuida al usuario. Resultado: 0101/0102 creados y retenidos, 37 comprobaciones aprobadas y dos búsquedas reales por consecutivo; contraste de ocho grupos/171 columnas con siete diferencias residuales documentadas en 13-E2E-Real-Comparacion-Legacy.md. La matriz de configuraciones y revisión integral siguen abiertas; no se declara paridad completa ni se reanuda publicación.


## Ampliación planificada de radicación relacionada — D-27 / RQ-27

Solicitud del usuario: registrar tareas de implementación futura y E2E real. Se agregan29.1..29.15, todas pendientes (14M/1S), conservando123 tareas completadas y los cinco pendientes globales anteriores. El diagnóstico del legado/backend/esquema y los criterios de comparación están en Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/30-Plan-Radicacion-Relacionada-Y-E2E-Real.md.

Primera dependencia: fijar contrato canónico relacionado3 y configuración efectiva sin mezclar interna/externa ni modalidades de envío. La referencia legacy relacionada real ya está disponible:2600576700116 →2600576700082, verificada por lectura SQL y documentada en31. La confirmación manual del futuro resultado moderno sigue siendo dependencia de aceptación; no se considera satisfecha por0115 u otras pruebas anteriores. No se ejecuta ahora una nueva alta ni se modifica lógica productiva. Backend y arnés siguen pendientes de implementar; la comparación debe usar la referencia0116 y sus parámetros persistidos, declarando las diferencias de trámite/vencimiento frente a la captura.


RQ-27 en implementación: usuario confirma TUTELAS después de captura. Backend/SQL/HTTP/regresión verificados; fixture0117 creado con relación correcta, comparación de entrada pendiente por error del arnés. IDs correctos remitente190/destinatario195 según convención física histórica. No dar por aprobado el E2E completo ni mover el activo sin autorización.


RQ-27 retoma autorizada:0117 queda pendiente1; E2E corregida0118/documento1011/estado291/tarea1105/relación3 conservada asignada0. Comparación9tablas/178columnas sin diferencias sin explicar. Las diferencias PLACA/TipoRadicado son de fixture, no relación con interna/externa ni autorización para cambiar validaciones.29.14 y cinco pendientes globales se conservan.

RQ-27 aceptación del usuario: mensaje literal «aprobado», posterior al resultado corregido2600576700118 relacionado con2600576700082, tarea1105/relación3.29.14 cerrada por aceptación del resultado presentado; no se especificó módulo ni observación UI, carga o terminación. Evidencia: Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/Evidencias/aceptacion-usuario-relacionado-0118-rq27.json. Las29.1..29.15 quedan completas; se conservan10.5,10.6,19.4,20.5 y22.4. Sin escrituras de negocio ni publicación en este cierre de aceptación.
