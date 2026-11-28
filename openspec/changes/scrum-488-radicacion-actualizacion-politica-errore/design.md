## Context

Ubicación actual: checkout principal D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore, en la rama scrum-488-radicacion-actualizacion-politica-errore. Se retiró el worktree temporal a petición del usuario después de verificar todos los archivos y conservar su prompt local. Las observaciones de la tabla siguiente corresponden a la inspección inicial, anterior al traslado. Implementar desde los checkouts principales; no crear worktrees temporales para este cambio.

Ver proposal.md y specs/jira-scrum-488/spec.md (RQ-01..RQ-12). Endpoint único: GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion. Estado actual: implementación local; 173 pruebas .NET en Docker y 182 React pasan, LEG de 42 miembros y DOC de 334 símbolos/cuatro diagramas pasan. La matriz sintética autorizada completa las condiciones reproducibles; la corrida con datos existentes conserva alcance parcial. Aprobación y entrega finales pendientes. La tabla siguiente conserva el baseline de planificación; los commits de implementación se registran en evidencias/commits-satelites.json de la carpeta propia.

La fuente efectiva conserva SHA256 57492c2b9da5f604808fbeca1bcb947abf9b7fca0250b5b4970a99b3b74ab9ba, coincidente con la descripción Jira incorporada por new. El prompt versionado en el worktree es anterior: 38ea96198bf4f025305d0ab4b55d8ac683a7ed81abf572f23a56dbe3bcf08c23. Se guardó una copia exacta de la fuente efectiva en evidencias/prompt-origen.md de la carpeta propia, conservando el cambio local del usuario.

### Baseline inspeccionado

| Repo | HEAD observado | Estado local observado |
|---|---|---|
| Core principal | 0189aec7 | Prompt fuente modificado, conservar |
| Core worktree SCRUM-488 | 408bdb64 | Limpio antes del refinamiento; PR creado #798 según log |
| DocuArchi.Api | 72d236d0cc9c8030e89806b408b53041d9bca4f3 | .csproj.user y appsettings.Development.json ajenos |
| MiApp.Models | c96faebb5c81f8c4538ca1327ccdd958ab398a5b | Limpio |
| MiApp.Repository | d8280ca36b63d7a5ea872d4a093a9132811a4359 | Limpio |
| MiApp.Services | d614447d971bf921006f93e60ecb9bb0ad9e84e9 | Limpio |
| MiApp.DTOs | 9fd1371b94bffd0d3a1332b81d70abadf76993b6 | Limpio, contexto |
| DocuArchiCore.Abstractions | d3208150e16bdebeeddbbb50b018fedd77f0fd65 | packages.lock.json ajeno sin seguimiento |
| React | 2d2e16645ecb05eef10bacbffd668a1ec832948f | Lectura de parser/servicio; limpieza no auditada |

Hashes por archivo y comandos en evidencias/inspeccion-planificacion.json. Revalidar al implementar; el log de creación no prueba el estado remoto posterior del PR. Los 30 PASS del prompt son antecedentes, no pruebas de este refinamiento.

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->

- openspec/context/multi-repo-context.md: generado desde checkouts reales y actualizado tras el traslado al coordinador principal, cuyos ejecutores están en los repositorios hermanos del catálogo.
- openspec/context/OPSXJ_BACKEND_RULES.md.
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08).
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08).
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08).
- Docs/Radicacion/Terminar/Core/SCRUM-374-politica-terminacion-radicado/.
- Docs/Radicacion/Terminar/Core/SCRUM-417-gateway-politica-workflow/.
- Docs/Workflow/Terminar/Core/SCRUM-418-terminar-tarea-completar-gestion/.
- Docs/Workflow/Terminar/Core/SCRUM-421-unificar-resolucion-ruta-flujo/.
- Docs/Workflow/Terminar/Core/SCRUM-428-propagacion-diagnostico-errores/.

Models define resultados internos; Repository conserva causas; Services compone/proyecta; API entrega HTTP; Core valida. Mantener controller en API, DTOs públicos en DTOs, modelos internos en Models, servicios en Services y persistencia en Repository. DapperCrudEngine + QueryOptions y lecturas parametrizadas/cancelables permanecen; no SQL en controller/service ni Entity Framework.

Las rutas del prompt ya concretan los archivos autorizados. No se requieren controller, DTO ni modelo de tabla nuevos. Interfaces propias permanecen junto a implementación. La instrucción genérica antigua de DI en Program.cs se concreta según la fuente específica y el estándar modular: DI adicional en Infrastructure/DependencyInjection/RadicacionTerminarServiceCollectionExtensions.cs; Program.cs solo invoca el módulo.

## Goals / Non-Goals

**Goals:** explicar cada fallo observado, preservar causa/correlación, demostrar compatibilidad y ausencia de escrituras con focales, HTTP Production y E2E aisladas reales.

**Non-Goals:** reparar/crear/cerrar tareas; intervenir estados 271/1070/1071; envío inicial, cierre DA/WF desde el GET, filtros, propietarios, fechas, nuevos permisos/modalidades/APIs, etiquetas Ruta/Flujo, parser/Axios o serialización global. Conservar preparación gestionada con token/destino dentro del GET.

## Decisions

### D-01 — Conservar contrato público y remapeos

Ampliar metadata de la fábrica existente sin reemplazar errors ni metadata compatible. Mantener message, errors[].Code/Type/Message/Field y estructura de UserMessage, data nula, meta.Status/ResponseVersion y casing (Program.cs usa PropertyNamingPolicy = null).

| Código público | HTTP |
|---|---:|
| RADICACION_COMPLETION_POLICY_DISABLED | 503 |
| RADICACION_COMPLETION_POLICY_NOT_CONFIGURED | 400 |
| RADICACION_COMPLETION_POLICY_CONFLICT | 409 |
| RADICACION_RECORD_NOT_FOUND_OR_NOT_AVAILABLE | 404 |
| RADICACION_COMPLETION_ACCESS_DENIED | 403 |
| WORKFLOW_TASK_NOT_ACTIVE | 409 |
| WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE | 503 |
| WORKFLOW_COMPLETION_PREVIEW_TOKEN_INVALID | 409 |
| RADICACION_COMPLETION_POLICY_UNEXPECTED | 500 |

La ambigüedad y el fallo técnico del repositorio hoy terminan en RecordUnavailable/404. AccessDenied del gateway se remapea por modo a 409/503: preservar remapeo y transportar causa aparte. No importar 422 del POST SCRUM-428. PreviewTokenInvalid está catalogado, pero el GET no recibe token: no crear una rama artificial.

Conservar en éxito URI de transiciones manual, destino/token/versiones/confirmación/URI gestionados y comportamiento de CloseRadication. Alternativa descartada: recatalogar HTTP para mejorar diagnóstico; rompe compatibilidad.

### D-02 — Transporte interno tipado y captura reutilizada de datos

DatabaseOperationDiagnostics distingue Failed aun con Cause nula y conserva error principal/secundarios. Usar la sobrecarga existente SolicitaEstructuraIdUsuarioGestion que recibe ese contexto; no proyectar textos del AppResponses legado, que pueden contener datos internos.

En RadicationCompletionPolicyRepository agregar una entrada diagnóstica con nombre español e interfaz en el mismo archivo; reutilizar consulta/validaciones y capturar QueryResult.Cause/excepciones. Mantener GetAsync histórico mediante delegación compatible. Los códigos controlados existentes y el contexto Failed distinguen lectura fallida, vacío y ambigüedad, sin analizar mensajes. El contexto interno nunca se adjunta a Metadata.

En Models/Radicacion/Terminar/RadicationCompletionPolicyModels.cs definir un transporte inmutable con motivo de política tipado, etapa/operación controladas, WorkflowTerminationDiagnostic opcional y campo faltante de catálogo cuando aplica. WorkflowTerminationPolicyResolution lo agrega opcionalmente. Models no depende de Services; no hay excepciones en DTOs.

Reutilizar WorkflowPersistenceFailure y WorkflowTerminationDiagnostics para causa técnica y proyección allowlisted. En resultados compartidos agregar solo diagnóstico opcional indispensable; si se amplían enums, añadir valores sin renumerar. Causa desconocida permanece desconocida; conservar operación de origen. Alternativa descartada: nuevo motor genérico o campos de excepción en AppResponses global.

### D-03 — Conservar condiciones en gateway, adaptador y guardas

Reject/Failure debe devolver la causa que registra. Distinguir Denied/ConfigurationIncomplete/UnexpectedFailure y conservar Diagnostic de WorkflowPreviewAuthorizationResult; no reducirlos a un rechazo indistinto.

Mantener FindActiveAsync en gestionado y FindSelectedActiveAsync en manual. Cero/múltiples tareas, propietario ajeno/inconsistente, estructura y vínculo DA/WF deben tener motivos distintos. No hacer consultas invasivas adicionales para inferir historia de exclusión.

Conservar estados gestionados de respuesta requerida/ambigua/incompatible/incompleta, aprobación pendiente y destino inválido; el adaptador deja de perderlos y preserva la causa técnica anidada. No cambiar reglas del evaluador ni selección/aprobación.

El servicio conserva diagnóstico al remapear ErrorCode. ID de tarea <=0 produce RADICATION_TASK_LINK_MISSING sin invocar gateway. Success=true incompleto mantiene el rechazo público vigente y añade WORKFLOW_POLICY_RESULT_INCOMPLETE con campo faltante controlado. TransitionsPreviewUri nula es válida en gestionado. Alternativa descartada: éxito parcial o relajación de reglas.

### D-04 — Proyección única con descriptores permitidos

Ampliar RadicationCompletionPolicyErrors.cs para traducir motivos internos a Stage, Operation, TechnicalCode y TechnicalDetail. Reutilizar la proyección allowlisted de Workflow para causas técnicas específicas (timeout, acceso, conexión, etc.); no sustituirlas por un motivo genérico. Detalle requerido:

    Descripción del fallo (motivo: condición comprobada).

Mantener separado el mensaje funcional. No usar texto libre del proveedor, ex.Message/ex.ToString, SQL, stack traces, rutas, secretos, nombres/asignaciones ajenas ni datos documentales. Sanitizar/seleccionar contenido permitido antes de truncar. TechnicalDetail no es protocolo frontend; no agregar TecnicalDetail. Alternativa descartada: truncar un texto crudo y publicarlo.

### D-05 — Correlación única, observabilidad y cancelación

Tomar el identificador del contexto HTTP del host una vez en frontera y pasarlo intacto, aceptando el formato seguro con dos puntos. Resolver fallback una sola vez si falta; la fábrica no regenera otro ID entre capas. No modificar reglas globales de encabezados ni aceptar datos cliente como autoridad.

Reutilizar ILogger y contexto de correlación apto del host. Registrar stage/operation/errorCode/metaStatus/durationMs y usuarioId cuando resuelto; sin logger TEMP, DTOs completos ni excepciones crudas. Incluir bandera apagada, claims rechazados y catch inesperado. OperationCanceledException se propaga.

### D-06 — HTTP Production, compatibilidad y regresión

Extender suites existentes y agregar Tests/TramiteDiasVencimiento.Tests/Radicacion/Terminar/RadicationCompletionPolicyErrorHostingTests.cs siguiendo WorkflowTerminationErrorHostingTests. Sus dobles deben identificarse como HTTP complementario, nunca E2E live.

Observar cuerpo serializado y status con Production, contrato baseline, metadata, mismo ID en respuesta/message/logs, sanitización y ausencia de escrituras. Cubrir causa conocida/desconocida, fallo sin excepción, remapeos y éxitos de los tres modos.

El parser/servicio React en D:/imagenesda/React/DocuArchiCore.react/src/modules/radicacion/terminarTarea/ acepta alias PascalCase/camelCase y metadata desconocida. Ejecutar suites vigentes de parser/servicio/acciones sin reimplementar parser ni prometer Console/navegador por pruebas API. Probar preview/POST cuando se amplíen componentes compartidos.

### D-07 — Evidencia real conservada y matriz sintética Docker autorizada

Inventario e2e:inventory ejecutado en modo local_read_only, con evidencia completa. Reutilizar auth/httpClient y patrones de SCRUM-417/418/428 inspeccionados. Los runners históricos realizan mutaciones, comandos y escriben evidencia histórica: extraer patrón apto, no lanzarlos indiscriminadamente.

Primera corrección explícita del usuario: usar datos reales existentes y retirar Docker/datos fabricados de aquella corrida. El runner Tools/e2e-agent/test/scrum488RadicationPolicyDiagnostics.live.e2e.test.js invoca RadicationCompletionPolicyRealDataTests con Kestrel Production, login/JWT y DI/servicios/repositorios/MySQL reales. Su evidencia se conserva como parcial, sin reemplazarla por resultados sintéticos.

Instrucción más reciente: «va tcoar crear las preubas sinteticas es muy complejo» y «dame el resultado de cada prueba, trabaja en docker». Autoriza completar condiciones en MySQL Docker con datos sintéticos propios y devolver cada resultado individual. El nuevo runner Tools/e2e-agent/docker/run-scrum488.ps1 exporta fuentes por Git archive, aplica solo el overlay explícito de la prueba y ejecuta SDK/API/Kestrel Production en un contenedor, con MySQL en otro. No crea worktrees ni copia el perfil Production privado o .env. La prueba conserva middleware JwtBearer, servicios y repositorios reales; el JWT firmado de fixture se identifica como sintético y no acredita login E2E. Cada caso crea un esquema GUID, verifica un marcador de propiedad antes de retirarlo y compara todas sus tablas antes/después del GET. La limpieza de contenedores/volúmenes se limita al proyecto Compose exclusivo de esa corrida. No se modifica la base del usuario.

La exploración envía únicamente SELECT y el recorrido documental únicamente GET. No clonar, crear, actualizar, terminar ni borrar registros; excluir 271/1070/1071 y marcas técnicas SCRUM/E2E/TEST/PRUEBA/FIXTURE. La cuenta configurada es LUZ.AGUILERA. El host usa las conexiones locales existentes de API/Core y una clave criptográfica efímera propia para emitir JWT mediante el login real; no modifica archivos ni claves de la aplicación existente.

Siete grupos live: (1) bandera/ausencia/no activo; (2) vínculo/selección/exclusión módulo 2; (3) propiedad/identidad; (4) respuesta/aprobación/destino gestionado; (5) fallo real de datos; (6) éxitos Ruta/Flujo/gestionado/módulo 3; (7) Production/correlación sin secretos. Conservar etiqueta vigente.

Guardar HTTP redactado, ID/logs, commits/binario y huellas SQL antes/después. Tokens/etiquetas se validan en memoria y se redactan al guardar. Registrar los escenarios disponibles y las brechas sin fabricar condiciones ni declarar aprobados los siete grupos por una muestra parcial. Las pruebas focales/HTTP previas conservan su clasificación con dobles. Sin login/datos aptos/E2E, la validación correspondiente sigue pendiente; no cerrar por skip o build. El enfoque previo de contenedor queda como antecedente de Git y evidencia histórica.

### D-08 — Documentación y revisión con evidencia vigente

Carpeta diferencial: Docs/Radicacion/Terminar/Core/SCRUM-488-diagnostico-errores-politica/. Enlazar antecedentes 374/417/418/421/428 reales, preservar evidencia histórica y agregar navegación al incremento.

LEG-01..08 para miembros C# afectados: nombres españoles de acción/finalidad, Async y XML útil sobre públicos/privados/interfaces/constructores primarios, param reales y returns relevantes. Excepciones por framework/dependencia/contrato compatible justificadas por miembro; no renombrar histórico intacto. Registrar inventario/aceptación semántica con hashes en architecture-review.json.codeReadabilityReview.

DOC-01..08 al cerrar: inventario real, casos, firmas, cuatro diagramas canónicos, diagram-contract.json y documentation-local.json con alcance/exclusiones. local-documentation.json del cambio apunta a esa carpeta. Validación local sin tareas CI; estructura no demuestra fidelidad de comportamiento.

apiErrorReview declara existing_api_errors, reason y exactamente ERR-01..08 con código/prueba/resultado, SHA256 finales, comandos, resultados y commits. No crear aprobación ficticia en planificación. Cada traspaso incluye enlaces resolubles a AGENTS.md, ERR, LEG, DOC, fuente efectiva, archivos autorizados y evidencias/commits; no se heredan reglas en hermanos.

### D-09 — Plan por repositorio, aislamiento y entrega local

El estado inicial dejó todos los satélites traceability_only y no registró el PR coordinador. Antes de implementar, alinear explícitamente state/sync con los cuatro ejecutores necesarios del ticket, conservando snapshot inicial, flowRunId/createdAtUtc y dependencyResolution originales. Esto corrige la inicialización genérica en planning; no permite promover impactos durante publish ni incorporar diffs ajenos.

MiApp.DTOs conserva trazabilidad. Abstractions/Web permanecen sin cambio. No inventar PR/SHA satélite. Preparar las ramas del ticket en los checkouts principales de los ejecutores y verificar las rutas del catálogo antes de build/reconstruct. Respetar cambios ajenos, incluidos configuración API y packages.lock.json; desarrollo/final requieren gates de entrega local al destino canónico. No crear worktrees temporales para SCRUM-488. La preparación del plan no inicia API, fixtures ni publicación.

## Matriz de motivos técnicos

Reutilizar equivalentes estables y documentar correspondencias; no sustituir causas específicas conocidas por estos nombres genéricos.

| Fuente | Motivos técnicos de referencia | Límite |
|---|---|---|
| Frontera | Bandera/claim/contexto inválido, inesperado controlado | No afirmar consulta de tarea no ejecutada |
| Usuario Gestión | Identidad ausente/relación inválida/lectura fallida | Limit=1 no prueba unicidad |
| Registro DA | RADICATION_RECORD_NOT_FOUND, RADICATION_RECORD_NOT_ACTIVE, RADICATION_RECORD_AMBIGUOUS, RADICATION_RECORD_READ_FAILED | Vacío requiere lectura satisfactoria |
| Configuración | RADICATION_POLICY_CONFIGURATION_INVALID | Motivo concreto comprobado |
| Vínculo | RADICATION_TASK_LINK_MISSING | Sin invocar gateway |
| Identidad Workflow | WORKFLOW_CONTEXT_INVALID, WORKFLOW_IDENTITY_UNAVAILABLE, WORKFLOW_IDENTITY_CONFIGURATION_INVALID, WORKFLOW_IDENTITY_READ_FAILED | Conservar Diagnostic |
| Lookup | WORKFLOW_TASK_LOOKUP_EMPTY, WORKFLOW_TASK_LOOKUP_AMBIGUOUS | Cero no prueba tarea inexistente/cerrada/no seleccionada |
| Propiedad/estructura | WORKFLOW_TASK_OWNER_DENIED, WORKFLOW_TASK_OWNER_INCONSISTENT, WORKFLOW_TASK_STRUCTURE_INVALID | Sin asignaciones ajenas |
| Relación DA/WF | RADICATION_WORKFLOW_LINK_INVALID | Distinción observada sin inventar |
| Respuesta | WORKFLOW_MANAGED_RESPONSE_REQUIRED, WORKFLOW_MANAGED_RESPONSE_AMBIGUOUS, WORKFLOW_MANAGED_RESPONSE_MISMATCH, WORKFLOW_MANAGED_RESPONSE_INCOMPLETE | Reglas actuales |
| Aprobación/destino | WORKFLOW_MANAGED_APPROVAL_PENDING, WORKFLOW_MANAGED_DESTINATION_INVALID | Sin identidades destino |
| Guardas/dependencia | WORKFLOW_POLICY_RESULT_INCOMPLETE, WORKFLOW_DEPENDENCY_FAILED | Campo permitido, causa desconocida explícita |

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente. Cambio explícito de diagnóstico, correlación y propagación del GET; scope existing_api_errors.

ERR-01/02: conservar errors[].Code/UserMessage, message y meta.RequestId; añadir Stage/Operation/TechnicalCode/TechnicalDetail sanitizados, sin repetir el error público como falsa causa. ERR-03: preservar causa/cadena incluso Success=false sin excepción y separar principal/secundarias. ERR-04: sanitizar antes de truncar, excluir ex.Message crudo, ex.ToString, SQL, secretos, rutas, stack traces y datos personales/documentales. ERR-05: correlacionar respuesta/logs con campos de D-05. ERR-06: diagnóstico seguro HTTP disponible en Production sin depender de stdout/Development. ERR-07: inspeccionar/probar serialización, consumidor, message/códigos/HTTP y éxito. ERR-08: ejecutar propagación, sanitización, correlación, compatibilidad, HTTP Production y E2E exigidas; PASS textual/build no aprueba comportamiento.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | bridge | repo_build | none | Tipos internos aditivos y consumidores anteriores compatibles |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.Models | Lectura vigente y causa preservada, entrada histórica compatible |
| 3 | MiApp.Services | consumer | repo_build | MiApp.Models, MiApp.Repository | Focales y regresión preview/POST, revisión ERR/LEG |
| 4 | DocuArchi.Api | consumer | repo_build | MiApp.Services | HTTP Production compatible y correlacionado |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | Integración Docker autorizada, evidencia real parcial conservada, DOC/LEG/ERR; entrega local final tras merge |

Solo abrir PRs satélite con diffs propios revisados. Probar localmente el conjunto exacto aunque el merge siga dependencias; no añadir tareas CI. Entradas históricas se conservan mediante extensiones aditivas/delegación.

### Ventana pública autorizada para el merge final

Por instrucción del usuario, conservar privados los repositorios durante planificación e implementación. Abrir la ventana pública únicamente al entrar en la etapa de merge final de SCRUM-488, con código, pruebas y revisión preparados. El alcance inicial era DocuArchiCore, MiApp.Models, MiApp.Repository, MiApp.Services y DocuArchi.Api; la continuación github.token descrita al final amplía la ventana a MiApp.DTOs y DocuArchiCore.Abstractions como dependencias requeridas sin implementación ni PR funcional. Web queda fuera de la ventana.

En esa etapa, verificar visibilidad, ejecutar o reintentar los checks requeridos sobre los HEAD finales y respetar el orden de dependencias del PR Plan. Después de confirmar los merges y las validaciones requeridas, restaurar PRIVATE y verificarlo por repositorio, conservando evidencia de ambas transiciones. La autorización no adelanta merges ni sustituye CI o pruebas pendientes.

Reutilizar Tools/jira-open/repo-visibility.ps1 con lista explícita de repositorios. No usar -TemporaryPublicRepos como sustituto de este ciclo: ese modo restaura PRIVATE al salir de publish y no representa la instrucción de conservar la ventana hasta confirmar el merge final. La apertura no se ejecuta durante esta planificación.

## Risks / Trade-offs

- HTTP genérico preservado → diferenciar en metadata sin recatalogar.
- Consulta filtrada no explica exclusión histórica → informar lookup vacío.
- Componentes compartidos con preview/POST → cambios aditivos y regresión.
- Respuesta legada de usuario puede contener textos internos → capturar contexto y no proyectar esos mensajes.
- Runners históricos escriben/mutan → aislar runner propio y no tocar evidencias previas.
- Inventario amplio contiene referencias no específicas → inspeccionar runners, no afirmar cobertura por presencia.
- Estado/tipos de impacto iniciales genéricos → corrección explícita y auditada de planificación antes de publicar.
- Cambios ajenos en checkouts principales → conservarlos y verificar el mapa real de ejecutores antes de build/documentación/entrega.
- Estado 271 histórico → fuera de fixtures y de cualquier afirmación de reparación.

## Migration Plan

1. Incorporar tipos y entradas internas aditivas, después consumidores según PR Plan.
2. Reconstruir conjunto exacto; ejecutar focales, HTTP Production, compatibilidad y siete grupos live autorizados.
3. Completar documentación, revisiones y entrega local antes de publish; este plan no activa flags ni despliega.
4. Si falla integración, revertir API → Services → Repository → Models, coordinando consumidores antes de retirar tipos. Sin migración ni reparación de datos.


Ampliación autorizada por el usuario: `errors[].UserMessage` explica la condición tipada comprobada e indica el siguiente paso. Se conserva el mensaje genérico del catálogo cuando falta un diagnóstico reconocido. Los textos usan constantes controladas; no incluyen SQL, nombres ajenos ni datos del proveedor. `message`, `errors[].Message`, códigos, HTTP y estructura permanecen compatibles. Véase [mensajes detallados](../../../Docs/Radicacion/Terminar/Core/SCRUM-488-diagnostico-errores-politica/12-Mensajes-Funcionales-Detallados.md).

### Continuación CI: token automático

Por instrucción del usuario se usa github.token para checkout y acceso anónimo a dependencias públicas. El secreto de lectura solo se considera para remotos que permanezcan privados y se verifica antes de materializar. La ventana final incluye los siete repositorios de backend, incluidos DTOs/Abstractions como contexto sin PR ni cambios funcionales. Se conserva la autorización pública solo durante CI/merge y la restitución a privados. Detalle y pruebas: Docs/Radicacion/Terminar/Core/SCRUM-488-diagnostico-errores-politica/14-CI-Github-Token.md.
