## Context

SCRUM-416, endpoint existente POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar. Refinamiento basado en lectura de backend, consumidor React y legacy; hashes en evidence/exploration-baseline.json. No se implementó código ni se ejecutaron pruebas funcionales durante esta fase.

## Goals / Non-Goals

Separar módulos 2/3 sin decisiones del frontend; conservar pertenencia, estado, plantilla y recuperación compatible. Fuera: registro inicial, Enviar pendiente, UI, terminación, DDL productivo, motor DapperCRUD y atomicidad distribuida. Aplicar openspec/context/OPSXJ_BACKEND_RULES.md y norma ERR-01..08.

## Decisions

### D-01 — Fuente canónica y modelo real (RQ-01)

Ampliar BuildSelectOptions/SolicitaRegistro en `MiApp.Repository/Repositorio/Radicador/Tramite/TomarRadicadoPendienteRepository.cs` con `COALESCE(tde.util_tipo_modulo_envio, 0) AS UtilTipoModuloEnvio`. Reutilizar LEFT JOIN existente, filtros y una sola lectura. El modelo TomarRadicadoPendienteRegistroRow vive en Repository, no en Models: agregar int allí sin trasladarlo. Join faltante/null produce 0 y falla cerrado. No exponer el módulo como campo de request/response ni modificar motores base.

### D-02 — Política módulo 2 y autoridad del servidor (RQ-02, RQ-04)

Después de pertenencia/plantilla/estado/activo, si módulo=2 y registro.IdTareaWorkflow>0, reutilizarla sin invocar el provisionador. Si falta, llamar a ITomarRadicadoPendienteWorkflowProvisioner con datos de servidor y sin autoridad del hint. En TomarRadicadoPendienteWorkflowProvisioner eliminar el atajo requestTask; conservar firma existente por compatibilidad y resolver desde registro/servidor. La única llamada runtime encontrada está en este servicio. El hint se ignora tanto si coincide como si contradice o viene sin tarea persistida; no se introduce código de conflicto nuevo. Exigir recuperación positiva antes de update. WorkflowFueCreado=false si reutiliza y true cuando el recorrido existente RegistrarTareaWorkflowAsync confirma creación. El claim WF sólo es necesario para recuperación, no para reutilizar tarea persistida.

### D-03 — Módulo 3 y módulo desconocido (RQ-03, RQ-05)

Módulo=3 omite provisionador y toda consulta/registro Workflow. Pasar null al update, devolver IdTareaWorkflow=null, WorkflowFueCreado=false y conservar contexto documental, estadoActual=0 y destinoPostRegistro=documentos. Ignorar hint y preservar cualquier tarea incidental en DB. El controller ya trata defaulaliaswf como opcional: conservar ese comportamiento, no cambiar otros endpoints. Módulos 0,1,negativos/desconocidos producen RADICACION_TOMAR_PENDIENTE_MODULE_TYPE_UNSUPPORTED, sin Workflow ni update; no degradar a 2/3.

### D-04 — Actualización condicional sin borrar relaciones (RQ-06)

Elegir firma TomaPendiente(..., long? idTareaWorkflow, ...) en interfaz/repositorio y helper existente. Null autoriza sólo estado=0; positivo agrega id_tarea_workflow; 0/negativo explícitos siguen siendo validación inválida. Sincronizar UpdateValues, ReglasValidacionCampo y CampoParameterRegla: módulo 3 no incluye tarea en ninguno. Mantener filtros id_estado_radicado, estado=1, id_usuario_radicado, plantilla. Servicio exige exactamente una fila: 0→CONCURRENCY existente; >1→REPOSITORY_ERROR existente con diagnóstico de cardinalidad. No agregar un método/consulta por módulo ni SQL concatenado.

### D-05 — DTO, serialización y HTTP observables (RQ-07, RQ-08)

Response.IdTareaWorkflow pasa de long a long?; request long? no cambia. Mantener ruta, autorización y nombres reales de JSON: Program.cs usa PropertyNamingPolicy=null y data.IdTareaWorkflow conserva PascalCase; verificar respuesta HTTP real, no copiar camelCase de ejemplos históricos como contrato nuevo. OpenAPI declara nullability. El cambio de tipo requiere recompilar consumidores .NET; no se promete compatibilidad binaria de ensamblados independientes. Controller devuelve hoy 400 para todos los rechazos del servicio: conservarlo salvo FORBIDDEN→403 por pertenencia/plantilla explícito del ticket. Nuevo MODULE_TYPE_UNSUPPORTED=400; resto Code/HTTP/message estable, incluida concurrencia=400 y catch del controller=500. No migración general a 409/500.

### D-06 — Errores útiles y causa disponible (RQ-09)

Aplicabilidad existing_api_errors, ERR-01..08. Extender helpers existentes del módulo; AppResponses y AppMeta.Metadata ya existen. Preservar significado de message y primer Code/UserMessage; diagnóstico aditivo Stage/Operation/TechnicalCode/TechnicalDetail con descripciones controladas. Repositorio actual pierde QueryResult.Cause y catch sin ex; permitir señal tipada local con operación y InnerException hasta catch específico del servicio, preservando REPOSITORY_ERROR público y HTTP anterior. Capturar causa también en fallos QueryResult de dependencias Workflow directamente disponibles; AppResponses de dependencias ajenas que ya descartaron causa sólo permiten diagnóstico de operación, no inventar/parsear ex.Message. Distinguir consulta exitosa vacía de fallo y cero filas de excepción. Reutilizar Cause del engine, sin modificar DapperCrudEngine, DTO de error ni crear infraestructura global. Proyección permitida antes de truncar, nunca excepción/SQL/alias/conexión/ruta/token/datos personales en respuesta o logs. No añadir códigos públicos salvo módulo no soportado; códigos técnicos quedan separados en catálogo propio.

### D-07 — Correlación, logs y frontera (RQ-09)

Reutilizar correlación HTTP existente del endpoint (TraceIdentifier o contexto transversal ya registrado), resolver una vez y pasar mismo RequestId a servicio, response y log. Logger de servicio/acción con RequestId, etapa/operación, duración, usuario resuelto, idEstadoRadicado, tipoModuloEnvio como valor técnico sólo en log, WorkflowFueCreado/presencia de tarea, errorCode y metaStatus. No loguear request, JWT, strings de conexión ni SQL. En /tomar normalizar también errores de claims a AppResponses seguro/correlacionado sin cambiar otros métodos del controller. Si se requiere registro DI, usar RadicacionPendientesServiceCollectionExtensions, nunca Program.cs; preservar constructores de pruebas mediante parámetro opcional sólo si hace falta. Diagnóstico debe funcionar en Production, sin depender de páginas Development ni consola React.

### D-08 — Pruebas reales y fronteras de regresión (RQ-10)

Extender suites Service/Repository/Controller existentes. Añadir cobertura del provisionador real con dependencias controladas, JSON/OpenAPI y host HTTP Production. Reusar auth/httpClient/config/fixtures del agente Tools/e2e-agent y patrón 322; su runner actual convierte hasta cinco activos encontrados y carece de snapshots SQL, por lo que no debe ejecutarse tal cual. Crear variante SCRUM-416 con API real, login real, MySQL propio etiquetado, registros sintéticos aislados y limpieza comprobable. Matriz: módulo2 persistida/recovery/fallo/hint, módulo3 tarea null/0/incidental +hint sin aliasWF, desconocidos, permisos, activo existente y competencia sobre misma fila. Consultar antes/después DA y WF para demostrar columnas/estados/tareas y ausencia de escrituras en rechazos. Casos simulados de unidad/hosting no se presentan como E2E. No producción, carga ni navegador obligatorio; React sólo lectura/ejecución de pruebas existentes sin modificarlo.

### D-09 — Documentación propia y compatibilidad histórica (RQ-11)

Carpeta propia `Docs/Radicacion/Tramite/Core/SCRUM-416-tomar-pendiente-modulos-2-y-3/` enlazada a SCRUM-322 del mismo Core. Entregar 01-Resumen,02-Modelo-De-Requerimientos,03-Cambios-Tecnicos,04-Funciones,05-Contratos-Api,06-Documento-Tecnico-Frontend,07-Pruebas,08-Observabilidad,09-Riesgos-Y-Compatibilidad y Diagramas; estado de cada afirmación y evidencias separadas. Actualizar puntualmente premisas activas de 322 en contratos/frontend/riesgos con referencia al corte 416, sin copiar/reclasificar sus capturas antiguas como nuevas. Catálogo con Code/significado/causa/HTTP/acción/descripción; técnicos propuestos separados de emitidos. Referencia legacy sólo lectura: condición Asignar_radicado incluye módulo2, tarea0 y evalua_registro_flujo=1; módulo3 habilita documentos y selección por idEstado cuando no hay tarea. No copiar Session/VB/SQL concatenado.

### D-10 — Composición y límites de concurrencia (RQ-06, RQ-10, RQ-11)

Secuencia DTOs→Repository→Services→API→Core, PRs sólo con diff real. Lecturas Models/Abstractions sin PR vacío; Core.Web y React sin código. No cambiar RegistrarRadicacionEntrante, EnviarRadicadoPendiente ni legacy. La comprobación de otro activo sigue siendo lectura previa al update: no se garantiza exclusión concurrente entre dos filas diferentes ni creación exactly-once en recuperación DA/WF. La recuperación puede crear tarea y luego perder update: documentar riesgo existente sin introducir compensación/atomicidad distribuida. Pruebas concurrentes del corte acreditan update condicional de la misma fila; no atribuir garantía global. Publicación exige ERR aprobado, SHAs finales y reconstrucción; no marcar pendientes como PASS. Conservar runId final de CI y perfil real para que el archivo consuma su evidencia inmutable.

### D-11 — Tratamiento uniforme local de errores (RQ-09, RQ-12)

Extensión solicitada por el usuario: concretar el estándar ERR-01..08 para todo el recorrido de /tomar, además de la política por módulo. Reutilizar AppResponses, AppError, AppMeta.Metadata, QueryResult.Cause y correlación ya existentes. WorkflowTerminationDiagnostics, CloseRadicationErrorResponseFactory y ExpedienteDetailDiagnostic son referencias de patrón con tipos propios de sus dominios; no introducir dependencia de Tomar hacia esas clases ni un servicio global nuevo.

Unificar la proyección de servicio, provisionador y frontera HTTP en un catálogo/fábrica local de Services, ruta prevista Service/Radicacion/Tramite/Errors/TomarRadicadoPendienteErrors.cs, con diagnóstico local TomarRadicadoPendienteDiagnostic.cs si requiere responsabilidad separada. Ampliar/extractar los helpers existentes, no mantener dos fábricas paralelas para los mismos fallos. Repository conserva validaciones/resultados funcionales y transporta fallos técnicos mediante señal tipada local (ruta prevista Repositorio/Radicador/Tramite/TomarRadicadoPendientePersistenceException.cs) con operación y causa interna; no referencia Services ni serializa Exception. El engine base queda intacto.

La fábrica conserva la semántica y formato de message (descripción controlada + Code + requestId), no lo convierte a un código solo por copiar CloseRadication. Conservar Code públicos conocidos, significado de UserMessage, primer error y HTTP previos salvo FORBIDDEN403 ya autorizado. Inventariar los códigos delegados realmente usados por la recuperación antes de cambiar FirstCode; no reenviar objetos/códigos/textos arbitrarios como contrato. Cambios necesarios de literal por sanitización o por corregir mensaje falso de NOT_FOUND se documentan y prueban contra consumidor; no se promete igualdad de todos los textos crudos actuales.

Metadata aditivo contiene Stage,Operation,TechnicalCode,TechnicalDetail con descripciones no vacías y controladas. Clasificar por tipo/código de proveedor cuando disponible; fallback explícito sólo si la causa no está disponible tras preservar las fronteras de D-12, sin inferir desde texto. Aplicar limpieza/proyección antes de truncar a300; cubrir Message y UserMessage, errores delegados, claims y catch. Nunca sustituir fallo de consulta por NOT_FOUND ni error de cardinalidad por éxito vacío. No inventar RollbackFailed/CompensationFailed ni una reversión observada: /tomar no orquesta compensación propia y DA/WF no son una transacción distribuida. Si una dependencia aporta un fallo secundario fiable, conservarlo separado del principal y describir la evidencia; no crear compensaciones para completar la matriz.

La ampliación no agrega endpoint, campos compartidos de DTO, middleware global, nuevo esquema ni cambia reglas de registro inicial, Enviar pendiente, consultas vecinas o React. Su aceptación requiere HTTP Production serializado, resultados fallidos sin throw, causa conocida/desconocida, filtrado de datos sensibles, errores delegados, correlación y capturas E2E de errores reales de lectura/escritura en fixtures propios. El catálogo de documentación distingue Code públicos, técnicos y fallbacks; un PASS textual no aprueba runtime.

### D-12 — Causas preservadas en las fronteras de consulta y registro (RQ-13)

La pérdida de causa en dependencias compartidas identificadas en evidence/database-error-chain-audit.json pertenece al alcance diagnóstico de /tomar. No basta agregar un fallback al final. Corregir la transferencia en los ocho puntos inventariados y en el repository propio. QueryResult.Cause es internal en Repository: Services no puede leerlo directamente. Usuario/grupo Workflow devuelven AppResponse, no QueryResult; capturar la causa antes de esa conversión.

Introducir acceso diagnóstico aditivo y tipado para este recorrido en las dependencias compartidas, conservando las firmas previas como adaptadores compatibles sobre un único núcleo de ejecución, sin duplicar SQL. Las nuevas sobrecargas reciben contexto diagnóstico de servidor explícito; nunca un parámetro HTTP ni un parámetro opcional añadido a la firma existente. Conservar causa interna, operación y secundarios en ese contexto, separado del DTO público; no serializar Exception. La ubicación de su contrato en Repository debe ser neutral respecto de Workflow/Radicación, sin referenciar Services ni modificar DapperCrudEngine. No es una migración de consumidores: /tomar opta por el diagnóstico; los otros consumidores conservan contrato, política y SQL, con regresión de firmas y comportamiento. RouteService debe propagar el contexto sin perderlo. Las correcciones no autorizan cambiar las reglas del registro inicial.

Separar Success=false de Success=true sin filas. Sólo ausencia confirmada permite NOT_FOUND/configuración ausente. En registro Workflow conservar la causa primaria y etapa Q00/Q01/Q02/Q03/Q04/commit reales. Rollback, Dispose de transacción y Dispose de conexión se intentan independientemente cuando corresponda y sus fallos observados se describen como secundarios. No declarar rollback completo si falló, ni devolver éxito falso ante limpieza fallida tras commit; distinguir persistencia confirmada de resultado incierto para evitar reintentos duplicados. No agregar compensación DA/WF.

Ningún rechazo del recorrido puede producir Code sin UserMessage comprensible. Cada TechnicalCode lleva TechnicalDetail controlado, incluida causa desconocida, código delegado y fallo secundario. El fallback describe operación y límite real, nunca inventa proveedor/causa ni sustituye causas que estas fronteras sí conservan. Mantener significado de message, códigos públicos compatibles y HTTP ya acordado. El catálogo debe identificar estados existente/propuesto y enlazar resultados reales sólo tras ejecución. El placeholder de integración vacío/Skip no aprueba esta obligación.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | bridge | repo_build | none | tarea nullable, request sin cambios |
| 2 | MiApp.Repository | bridge | repo_build | MiApp.DTOs | lectura canónica y update nullable compatible con llamadas positivas |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Repository | política y diagnóstico de tomar pendiente |
| 4 | DocuArchi.Api | consumer | repo_build | MiApp.DTOs, MiApp.Services | HTTP/OpenAPI/correlación del endpoint existente |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api | E2E, consumidor, docs propias, revisión y reconstrucción |

Contexto multi-repo vigente: openspec/context/multi-repo-context.md.

### D-13 — Excepción mínima al límite del motor base (RQ-14)

El E2E real detectó que UpdateDynamicWithValidationAsync descarta la excepción antes de retornar QueryResult. Las exclusiones generales de D-06/11/12 se precisan: se permite exclusivamente asignar result.Cause=ex en su catch existente. No se cambia SQL, validación, auditoría, filas afectadas, firma ni JSON; no se migra el motor. Esta decisión prevalece sobre la exclusión previa sólo para esa línea y requiere trigger MySQL real, proyección segura y estado persistido comprobados. La comparación fallida del primer E2E es evidencia del defecto, no PASS.
