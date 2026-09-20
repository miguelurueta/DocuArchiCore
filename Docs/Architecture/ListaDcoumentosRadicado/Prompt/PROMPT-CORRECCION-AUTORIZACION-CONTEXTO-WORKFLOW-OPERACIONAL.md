# PROMPT — Corrección de autorización Workflow en lista documental operacional

## ROL ESPERADO

Actúa como arquitecto senior y ejecutor multirrepositorio experto en ASP.NET Core, JWT, autorización por recurso, MySQL legacy, `DapperCrudEngine`, `QueryOptions`, Workflow, Dynamic UI y E2E real. Implementa, prueba y documenta completamente; no entregues sólo análisis o pseudocódigo. Reemplaza `SCRUM-XXX` por el Jira definitivo.

## INCIDENTE

```http
POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query
```

En Gestión de Respuesta, una solicitud `ResolutionSource=WORKFLOW`, tarea `933`, retorna:

```http
403 Forbidden
{"message":"No tiene acceso al contexto documental solicitado."}
```

La implementación usa `wf_gestion_tarea_usuario + login` como prueba de pertenencia. Esa tabla contiene gestiones/comentarios históricos; no es la fuente canónica de asignación vigente. Su ausencia no demuestra falta de acceso y su existencia no demuestra propiedad actual.

## OBJETIVO

Corregir sólo la autorización de `ResolutionSource=WORKFLOW` para que:

- `GESTION_RESPUESTA` autorice tareas activas asignadas directamente al usuario Workflow autenticado.
- `WORKFLOW_INBOX` sea compatible con el legacy: tarea asignada directamente o tarea no asignada disponible para la actividad/grupo del usuario.
- `RADICACION` conserve íntegramente contrato, resolver y comportamiento.
- ruta, tarea, radicado, estado, actividad, usuario, gabinete y campo se resuelvan/revaliden en backend.
- `wf_gestion_tarea_usuario` deje de ser autoridad de acceso y permanezca sólo como historial/auditoría.
- la E2E reproduzca el falso 403 sin usar fixtures descubiertos mediante la misma regla defectuosa.

## FUENTES OBLIGATORIAS

Leer completamente:

```text
Docs/Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-JIRA-LISTA-DOCUMENTOS-RADICADO-OPERACIONAL.md
Docs/Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-FULLSTACK-LISTA-DOCUMENTOS-RADICADO-OPERACIONAL.md
Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-405-lista-documentos-radicado-operacional/
DocuArchi.Api/Controllers/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacionalController.cs
MiApp.DTOs/DTOs/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosDtos.cs
MiApp.Services/Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosOperacionalService.cs
MiApp.Services/Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs
MiApp.Repository/Repositorio/GestorDocumental/ContextoDocumental/IContextoDocumentalRepository.cs
MiApp.Services/Service/Workflow/BandejaCorrespondencia/WorkflowInboxContextResolverService.cs
MiApp.Services/Service/Workflow/BandejaCorrespondencia/WorkflowInboxQueryBuilder.cs
Tools/e2e-agent/test/scrum405ListaDocumentosRadicadoOperacional.live.e2e.test.js
```

Contrastar con el legacy, sin copiar SQL inseguro:

```text
D:/imagenesda/DocuachiNet/DocuArchiNet/Gestion_correspondencia/Class_Lista_tramites_por_responder.vb
D:/imagenesda/DocuachiNet/DocuArchiNet/workflow/ClassListandoTareas.vb
D:/imagenesda/DocuachiNet/DocuArchiNet/workflow/Class_wf_gestion_tarea_usuario.vb
D:/imagenesda/DocuachiNet/DocuArchiNet/workflow/Class_estados_tarea_workflow.vb
```

## ESTRUCTURA AFECTADA

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/GestorDocumental/Documentos/
MiApp.DTOs/DTOs/GestorDocumental/Documentos/ListaDocumentosRadicados/
MiApp.Models/Models/GestorDocumental/ContextoDocumental/
MiApp.Services/Service/GestorDocumental/ContextoDocumental/
MiApp.Services/Service/Workflow/BandejaCorrespondencia/
MiApp.Repository/Repositorio/GestorDocumental/ContextoDocumental/
DocuArchi.Api/Infrastructure/DependencyInjection/
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
Tools/e2e-agent/
```

El controller debe conservar `[ApiController]`, `[Authorize]`, ruta HTTP coherente y `AppResponses<T>`. Prohibido SQL o acceso directo a repositories desde el controller; debe delegar a service/use case. Mantener DI modular mediante `ServiceCollectionExtensions`. `Program.cs` conserva sólo la llamada de alto nivel:

```csharp
builder.Services.Add<Modulo>(builder.Configuration)
```

## RESTRICCIONES CRITICAS

- No modificar contratos públicos sin documentación y regresión.
- No introducir Entity Framework; usar `DapperCrudEngine + QueryOptions`.
- Prohibido SQL concatenado con valores del request.
- No desactivar autorización ni aceptar tareas no verificables.
- No usar `wf_gestion_tarea_usuario` como requisito ni fallback.
- No confiar en `WorkflowAccessMode` como permiso.
- No duplicar el resolvedor de identidad Workflow.
- No modificar RADICACION para acomodar WORKFLOW.
- No realizar writes desde el listado o la E2E.
- No ex.Message crudo hacia frontend; usar mensaje sanitizado y `UserMessage`.
- Sanitizar errores técnicos, SQL, rutas, secretos y stack traces.

## DIAGRAMA DE EXPLORACIÓN — REFERENCIA BASE

Este diagrama es la base obligatoria del cambio. Las áreas `NUEVO` y `MODIFICAR` delimitan la corrección.

```text
┌────────────────────────────────────────────────────────────────────┐
│ Cliente                                                            │
│                                                                    │
│ POST .../ListaDocumentosRadicadosOperacional/query                 │
│                                                                    │
│ ListaDocumentosRadicadosTreeQueryRequestDto                        │
│ • ResolutionSource = RADICACION | WORKFLOW                         │
│ • WorkflowAccessMode = GESTION_RESPUESTA | WORKFLOW_INBOX          │
│ • Radicado / IdRutaWorkflow / IdTareaWorkflow                      │
│                                                                    │
│ El request declara contexto; NO concede acceso.                    │
└────────────────────────────────┬───────────────────────────────────┘
                                 │
                                 ▼
┌────────────────────────────────────────────────────────────────────┐
│ Controller                                                         │
│                                                                    │
│ • valida JWT                                                       │
│ • obtiene usuarioid, login, defaulalias, defaulaliaswf             │
│ • obtiene correlationId                                            │
│ • no recibe usuario Workflow, grupo o actividad como autoridad     │
└────────────────────────────────┬───────────────────────────────────┘
                                 │
                                 ▼
┌────────────────────────────────────────────────────────────────────┐
│ Servicio operacional                                               │
│                                                                    │
│ RADICACION ───────────────→ FLUJO ACTUAL INTACTO                    │
│ WORKFLOW  ────────────────→ AUTORIZACIÓN CORREGIDA                  │
└────────────────────────────────┬───────────────────────────────────┘
                                 │ WORKFLOW
                                 ▼
╔════════════════════════════════════════════════════════════════════╗
║ NUEVO — Identidad Workflow canónica                                ║
║                                                                    ║
║ usuarioid autenticado                                              ║
║   → remit_dest_interno.Relacion_Workflow                            ║
║   → usuario_workflow.idU_suario                                    ║
║   → usuario_workflow.Grupos_Workflow_Id_Grupo                      ║
║   → grupos_workflow.id_Actividad                                   ║
║                                                                    ║
║ Resultado: usuario Workflow + grupo + actividad + ruta.            ║
╚════════════════════════════════┬═══════════════════════════════════╝
                                 │
                                 ▼
╔════════════════════════════════════════════════════════════════════╗
║ MODIFICAR — Fuente canónica de tarea                               ║
║                                                                    ║
║ estados_tarea_workflow etw                                        ║
║   INNER JOIN DAT_ADIC_TAR{ruta} dat                                ║
║     ON etw.Inicio_Tareas_Workflow_id_Tarea =                       ║
║        dat.INICIO_TAREAS_WORKFLOW_ID_TAREA                         ║
║                                                                    ║
║ Verificar tarea, ruta, radicado, usuario, actividad y estado.      ║
║ ELIMINAR COMO AUTORIDAD: wf_gestion_tarea_usuario + login.         ║
╚════════════════════════════════┬═══════════════════════════════════╝
                                 │
                                 ▼
                    ┌────────────────────────┐
                    │ WorkflowAccessMode     │
                    └───────────┬────────────┘
                               │
             ┌─────────────────┴──────────────────┐
             ▼                                    ▼
┌─────────────────────────────────┐  ┌────────────────────────────────┐
│ GESTION_RESPUESTA               │  │ WORKFLOW_INBOX                 │
│                                 │  │                                │
│ • asignación directa            │  │ • asignación directa           │
│ • misma actividad               │  │              O                 │
│ • tarea activa                  │  │ • sin usuario asignado         │
│ • contexto documental operativo │  │   y misma actividad/grupo      │
└────────────────┬────────────────┘  └────────────────┬───────────────┘
                 │                                    │
                 └──────────────────┬─────────────────┘
                                    ▼
                    ┌────────────────────────┐
                    │ ¿Autorizado?           │
                    └───────────┬────────────┘
                           SÍ   │   NO
                ┌───────────────┴────────────────┐
                ▼                                ▼
┌──────────────────────────────┐   ┌───────────────────────────────┐
│ Resolver gabinete + ENLASE   │   │ 403 público sanitizado       │
│ Consultar documentos         │   │ denialReason sólo en logs    │
│ Responder 200 Dynamic UI     │   └───────────────────────────────┘
└──────────────────────────────┘
```

## CONTRATO COMPATIBLE

Agregar al DTO:

```csharp
public string? WorkflowAccessMode { get; set; }
```

Valores:

```text
GESTION_RESPUESTA
WORKFLOW_INBOX
```

Reglas cerradas:

- `RADICACION`: modo `null`/vacío. Si viene informado, `400`.
- `WORKFLOW` sin modo: normalizar a `GESTION_RESPUESTA` para compatibilidad con el consumidor actual.
- `WORKFLOW` con modo desconocido: `400`, sin fallback.
- El modo selecciona una política, pero nunca autoriza por sí mismo.
- El futuro adaptador de la bandeja Workflow enviará `WORKFLOW_INBOX`.

Ejemplo actual:

```json
{
  "ResolutionSource": "WORKFLOW",
  "WorkflowAccessMode": "GESTION_RESPUESTA",
  "SourceModule": "WORKFLOW",
  "Radicado": "2600466700123",
  "IdRutaWorkflow": 9,
  "IdTareaWorkflow": 933,
  "Tipo": null,
  "DocumentRelationScope": "documentsOnly",
  "Page": 1,
  "PageSize": 25,
  "Search": "",
  "StructuredFilters": [],
  "ViewMode": "flatDocuments",
  "IncludeConfig": true
}
```

Ejemplo futuro:

```json
{
  "ResolutionSource": "WORKFLOW",
  "WorkflowAccessMode": "WORKFLOW_INBOX",
  "SourceModule": "WORKFLOW",
  "Radicado": "2600466700123",
  "IdRutaWorkflow": 9,
  "IdTareaWorkflow": 933,
  "Tipo": null,
  "DocumentRelationScope": "documentsOnly",
  "Page": 1,
  "PageSize": 25,
  "StructuredFilters": []
}
```

No aceptar desde el cliente `UsuarioWorkflowId`, `GrupoWorkflowId`, `ActividadWorkflowId`, aliases ni permisos.

## IDENTIDAD WORKFLOW

Reutilizar o extraer `WorkflowInboxContextResolverService`; no mantener dos algoritmos para convertir usuario de gestión en usuario Workflow. Modelo interno esperado o equivalente existente:

```csharp
WorkflowAuthenticatedContext(
    UsuarioGestionId,
    UsuarioWorkflowId,
    GrupoWorkflowId,
    ActividadWorkflowId,
    RutaWorkflowId,
    LoginWorkflow)
```

## TAREA CANÓNICA

Resolver desde `estados_tarea_workflow + DAT_ADIC_TAR{NombreRuta}` y recuperar explícitamente:

```text
etw.Inicio_Tareas_Workflow_id_Tarea
etw.Id_Usuario
etw.Id_Actividad
etw.Estado_Tarea
etw.Fecha_Seleccion
etw.Fecha_Fin
dat.RADICADO
dat.ID_GABINETE
dat.estado_modulo_radicado
dat.ESTADO_ACTIVIDA_MODULO_RAD
```

Usar `QueryOptions`, parámetros y nombre de tabla derivado sólo de una ruta resuelta y validada como identificador seguro. No usar `LIMIT 1` para ocultar duplicados:

```text
0 filas  -> 404
1 fila   -> evaluar
>1 filas -> 409
```

## POLÍTICAS

Crear/reutilizar una abstracción pura, por ejemplo `IWorkflowTaskAuthorizationPolicy`, sin efectos laterales.

### GESTION_RESPUESTA

Exigir simultáneamente:

```text
tarea.IdUsuario = contexto.UsuarioWorkflowId
tarea.IdActividad = contexto.ActividadWorkflowId
tarea.EstadoTarea = 0
tarea.FechaFin IS NULL
dat.estado_modulo_radicado = 1
etw.ESTADO_ACTIVIDA_MODULO_RAD = 0
radicado recibido = dat.RADICADO
ruta recibida = ruta efectiva
```

Confirmar con datos reales si `FechaSeleccion IS NULL` sigue siendo requisito. El legacy de Gestión de Respuesta lo exige para listar. Una tarea sin usuario no queda autorizada en este modo.

### WORKFLOW_INBOX

Compatibilidad legacy para el acceso documental posterior a la bandeja:

```text
tarea.IdUsuario = contexto.UsuarioWorkflowId
etw.ESTADO_ACTIVIDA_MODULO_RAD = 0
si Tipo_Actividad <> ENLASE: dat.estado_modulo_radicado = 0
si Tipo_Actividad = ENLASE: dat.estado_modulo_radicado no decide autorización

Una tarea grupal con IdUsuario IS NULL puede aparecer en la bandeja, pero debe
asignarse antes de invocar la lista documental. Este endpoint no asigna tareas.
AND tarea.IdActividad = contexto.ActividadWorkflowId
```

En ambos casos verificar ruta, actividad, estado, fechas y radicado. Una tarea asignada a otro usuario se deniega aunque comparta actividad. Listar documentos no asigna, selecciona ni reclama la tarea.

## FLUJO FINAL

```text
Controller.Query
  -> obtiene claims y DTO
  -> OperationalService.QueryAsync
     -> valida/normaliza WorkflowAccessMode
     -> ContextoDocumentalService.ResolveAsync
        -> WorkflowContextResolver
           -> identidad Workflow canónica
           -> ruta segura
           -> tarea desde estados_tarea_workflow + DAT_ADIC_TAR{ruta}
           -> política GESTION_RESPUESTA | WORKFLOW_INBOX
           -> gabinete + ENLASE
     -> ListaDocumentosRepository
     -> StorageDeleteRestrictionPipeline por fila
     -> DynamicUiTableDto / DynamicUiRowsOnlyDto
```

## ERRORES

Conservar catálogo público:

```text
400 GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST
403 GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN
404 GD_OPERATIONAL_DOCUMENT_CONTEXT_NOT_FOUND
409 GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT
422 GD_OPERATIONAL_DOCUMENT_SCOPE_UNSUPPORTED
500 GD_OPERATIONAL_DOCUMENT_LIST_UNEXPECTED
```

Mapeo:

```text
modo/combinación inválida                  -> 400
ruta o tarea inexistente                   -> 404
radicado incompatible                      -> 409
duplicidad                                 -> 409
identidad Workflow no resuelta             -> 403
tarea ajena/otra actividad/no operable     -> 403
configuración persistente inválida         -> 500
```

No revelar propietario, grupo, actividad o existencia sensible en la respuesta pública.

La API crítica debe conservar el patrón:

```text
ErrorCatalog -> ErrorDescriptor -> ErrorResponseFactory -> Tests -> Sanitizacion
```

Todo error usa `AppResponses<T>`, `Code`, `UserMessage`, metadata y `requestId`. Prohibido retornar `ex.Message` crudo; usar mensaje técnico sanitizado y `UserMessage` seguro.

Swagger/OpenAPI debe documentar `WorkflowAccessMode`, valores, default compatible, ejemplos de ambos modos, request, response success/error y códigos HTTP.

## OBSERVABILIDAD

Registrar estructuradamente:

```text
requestId/correlationId
usuarioGestionId
usuarioWorkflowId
grupoWorkflowId
actividadWorkflowId
radicadoHash
idRutaWorkflow
idTareaWorkflow
workflowAccessMode
authorizationRule
authorizationDecision
denialReason
durationMs
```

Razones internas mínimas:

```text
WORKFLOW_IDENTITY_NOT_RESOLVED
ROUTE_NOT_FOUND
TASK_NOT_FOUND
TASK_AMBIGUOUS
RADICADO_MISMATCH
TASK_ASSIGNED_TO_OTHER_USER
TASK_ACTIVITY_MISMATCH
TASK_NOT_ACTIVE
GROUP_TASK_NOT_AVAILABLE
DOCUMENT_CONTEXT_INVALID
```

Nunca registrar tokens, passwords, JWT, connection strings, contenido documental, SQL sensible ni radicado completo si la política exige hash. Incluir `metaStatus` cuando corresponda.

## PRUEBAS OBLIGATORIAS

Antes de modificar o crear E2E, ejecutar `e2e:inventory` o exploración E2E equivalente y registrar evidencia de la decisión, cobertura, fixtures y brechas. Ejecutar build, unitarias, focales, contractuales, DI, repository y E2E live.

Cubrir:

- serialización y default compatible de `WorkflowAccessMode`;
- RADICACION sin cambios y rechazo de combinaciones inválidas;
- identidad `usuarioid -> Relacion_Workflow -> usuario -> grupo -> actividad`;
- tarea directa propia, ajena, sin usuario, cerrada y con radicado distinto;
- tarea propia sin fila en `wf_gestion_tarea_usuario` permite;
- gestión histórica propia sobre tarea ajena deniega;
- `WORKFLOW_INBOX`: directa permite; sin usuario/misma actividad permite; otra actividad deniega; asignada a otro deniega;
- listar tarea grupal no produce writes;
- `QueryOptions` contiene fuente/join canónicos, columnas explícitas y parámetros;
- la consulta de autorización no contiene `wf_gestion_tarea_usuario`.

## E2E LIVE OBLIGATORIA

Corregir focalmente:

```text
Tools/e2e-agent/test/scrum405ListaDocumentosRadicadoOperacional.live.e2e.test.js
```

La E2E debe ser real, no simulada. Debe ejecutar obligatoriamente:

```text
credenciales E2E reales configuradas de forma segura
  -> endpoint real de autenticación
  -> JWT real emitido por la aplicación
  -> API ASP.NET Core real levantada
  -> aliases reales obtenidos de los claims
  -> bases MySQL reales de Gestión Documental y Workflow
  -> consultas read-only sobre datos persistidos reales
  -> POST HTTP real al endpoint operacional
  -> respuesta HTTP real y evidencia reproducible
```

No se acepta como E2E:

- mocks, stubs, fakes o servidores HTTP simulados;
- `WebApplicationFactory`, `TestServer` o repositorios en memoria como sustituto de la prueba live;
- DTOs o respuestas fabricadas para forzar el resultado;
- fixtures que sólo existan dentro del proceso de prueba;
- sustituir MySQL por SQLite/InMemory;
- afirmar éxito usando únicamente pruebas unitarias o de integración;
- omitir la ejecución porque exista un reporte histórico anterior.

La prueba debe ser read-only respecto a datos de negocio. No puede crear, reasignar, seleccionar, cerrar ni modificar tareas para preparar un escenario. Si un fixture real requerido no existe, el escenario debe quedar `blocked`/`not-run` con diagnóstico preciso; no debe marcarse como aprobado ni transformar la ausencia en un fixture artificial.

Antes de ejecutar, comprobar y registrar sin secretos:

```text
baseUrl efectivo y health/login accesible
API/proceso realmente activo
presencia de credenciales E2E
claims requeridos presentes
aliases resolubles
conectividad a ambas bases reales
esquema/tablas requeridas disponibles
```

Defectos a eliminar:

1. Descubrir fixtures Workflow mediante `wf_gestion_tarea_usuario` hace la prueba circular.
2. Un fallo previo de RADICACION no debe impedir ejecutar y reportar WORKFLOW.
3. Cada intento debe conservar HTTP, código y requestId; no terminar con `scenarios: []`.
4. Respetar `E2E_BASE_URL`; no depender de un puerto rígido desactualizado.

Descubrir fixtures desde:

```text
JWT.usuarioid
  -> remit_dest_interno.Relacion_Workflow
  -> usuario_workflow
  -> grupo/actividad/ruta
  -> estados_tarea_workflow
  -> DAT_ADIC_TAR{ruta}
```

No utilizar el endpoint bajo prueba ni `wf_gestion_tarea_usuario` para decidir si el fixture debe estar autorizado.

Escenarios independientes:

| Escenario | Modo | Precondición | HTTP |
|---|---|---|---:|
| Gestión Respuesta directa | GESTION_RESPUESTA | tarea activa propia | 200 |
| Regresión falso 403 | GESTION_RESPUESTA | propia sin historial de gestión | 200 |
| Historial no autoriza | GESTION_RESPUESTA | historial propio, tarea ajena | 403 |
| Tarea ajena | GESTION_RESPUESTA | otro usuario | 403 |
| Tarea grupal | GESTION_RESPUESTA | usuario null, misma actividad | 403 |
| Workflow directo | WORKFLOW_INBOX | activa propia | 200 |
| Workflow grupal | WORKFLOW_INBOX | usuario null, misma actividad | 403 |
| Workflow otro grupo | WORKFLOW_INBOX | usuario null, otra actividad | 403 |
| Workflow ajeno | WORKFLOW_INBOX | otro usuario | 403 |
| Radicado alterado | ambos | radicado no coincide | 409 |
| Sin JWT | ambos | sin bearer | 401 |
| Regresión RADICACION | no aplica | fixture válido actual | 200 |

Intentar incluir la tarea `933` si existe. Si cambia el ambiente, seleccionar otra con las mismas propiedades y registrar la tarea usada. `IdRespuestaRadicado=640` no es `Radicado` salvo coincidencia real con `DAT_ADIC_TAR{ruta}.RADICADO`.

La evidencia JSON/HTML debe acumular por escenario:

```text
fixture
workflowAccessMode
precondición canónica
HTTP esperado/obtenido
errorCode
requestId
durationMs
status
```

Debe demostrar explícitamente:

```text
La tarea pertenece al usuario según estados_tarea_workflow,
no tiene fila en wf_gestion_tarea_usuario,
y el endpoint responde 200.
```

## COMPATIBILIDAD

- `ListaDocumentosRadicados/query` CONSULTA no cambia.
- RADICACION no cambia.
- WORKFLOW sin modo usa `GESTION_RESPUESTA`.
- Dynamic UI no cambia.
- `CanDelete` y DELETE mantienen revalidación independiente.
- listar nunca asigna tareas ni realiza writes.
- gabinete, campo, usuario, grupo y actividad nunca se confían al frontend.
- `wf_gestion_tarea_usuario` conserva su uso histórico, pero no autoriza.

## DOCUMENTACION TECNICA

Este trabajo es un FIX/actualización de la implementación documentada en SCRUM-405. La documentación técnica existente es la fuente que debe corregirse transversalmente. No crear otra carpeta técnica, otro paquete documental ni una segunda descripción paralela de la misma API.

Incorporar dentro de los documentos existentes una sección identificable como:

```text
Corrección SCRUM-XXX — Autorización canónica del contexto Workflow
```

La sección debe permitir distinguir la implementación original, la causa del falso `403`, la decisión corregida y la evidencia de no regresión. Los artefactos nuevos de OpenSpec/Jira pueden registrar la trazabilidad del cambio, pero no sustituyen ni duplican la documentación técnica de la API.

Si la ruta existente no puede localizarse, solicitar ruta al usuario antes de crear documentación. Para otros componentes realmente nuevos, el patrón empresarial continúa siendo:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
```

Actualizar quirúrgicamente estos archivos existentes:

```text
Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-405-lista-documentos-radicado-operacional/
01-Resumen.md
02-Modelo-De-Requerimientos.md
03-Cambios-Tecnicos.md
03-Flujo-Tecnico-Detallado.md
04-Funciones.md
05-Pruebas.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
06-Seguridad.md
07-Pruebas.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
10-SQL-Y-Rollback.md
METADATA.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/02b-Secuencia-Workflow.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
Diagramas/diagram-contract.json
```

La convención empresarial genérica menciona `02-Cambios-Tecnicos.md`; en este paquete ya consolidado su equivalente existente es `03-Cambios-Tecnicos.md`. Actualizar el archivo existente y no renombrarlo ni crear un duplicado sólo para satisfacer la convención.

`Diagramas/02a-Secuencia-Radicacion.md` sólo debe modificarse si es necesario documentar explícitamente la prueba de no regresión; su flujo funcional permanece intacto.

Contenido mínimo por área:

- `01-Resumen.md`: autorización corregida y compatibilidad.
- `02-Modelo-De-Requerimientos.md`: reemplazar la regla `login_Usuario` y ampliar requisitos E2E.
- `03-Cambios-Tecnicos.md`: DTO, resolvedor, policy, repository y E2E afectados.
- `03-Flujo-Tecnico-Detallado.md`: sustituir `wf_gestion_tarea_usuario` por el flujo canónico.
- `04-Funciones.md`: documentar `WorkflowAccessMode`, funciones, parámetros, retornos y errores.
- `05-Contratos-Api.md`: `GESTION_RESPUESTA`, `WORKFLOW_INBOX` y default compatible.
- `05-Pruebas.md` y `07-Pruebas.md`: nueva matriz y resultados E2E reales, sin conservar resultados históricos como evidencia vigente.
- `06-Documento-Tecnico-Frontend.md`: modo enviado por cada consumidor.
- `06-Seguridad.md`: identidad, asignación y fuente canónica.
- `08-Observabilidad.md`: regla, decisión y `denialReason`.
- `09-Riesgos-Y-Compatibilidad.md`: cerrar el riesgo ya registrado sobre asignación histórica versus vigente y documentar riesgos residuales.
- `10-SQL-Y-Rollback.md`: describir `estados_tarea_workflow + DAT_ADIC_TAR{ruta}` sin SQL inseguro copiable.
- diagramas: reflejar ambos modos, decisiones y fuente canónica.

Usar Mermaid en los diagramas mantenibles. Incorporar el diagrama de exploración de este prompt, contrato, políticas, compatibilidad RADICACION, trazabilidad y evidencia E2E real.

## CRITERIOS DE ACEPTACIÓN

1. Tarea activa propia de Gestión de Respuesta responde `200` aun sin historial en `wf_gestion_tarea_usuario`.
2. Un historial propio no concede acceso a una tarea ajena.
3. `GESTION_RESPUESTA` sólo permite asignación directa válida.
4. `WORKFLOW_INBOX` permite asignación directa o tarea no asignada de la actividad/grupo.
5. Tarea asignada a otro usuario responde `403` en ambos modos.
6. Ruta/radicado incompatibles conservan `404/409`, no un `403` genérico.
7. RADICACION pasa sus pruebas previas sin cambios.
8. La E2E descubre fixtures desde la fuente canónica y prueba ambos modos.
9. Logs indican regla y razón sin filtrar datos sensibles.
10. La E2E se ejecuta contra autenticación, API y MySQL reales; mocks o reportes históricos no satisfacen el criterio.
11. Compilación, pruebas focalizadas, suite relacionada y E2E live quedan verdes o con bloqueo externo reproducible.

## ENTREGABLE FINAL

1. Matriz `reutilizar / modificar / crear`.
2. Implementación multirrepositorio.
3. Pruebas unitarias e integración.
4. E2E live con `GESTION_RESPUESTA` y `WORKFLOW_INBOX`.
5. Evidencia JSON/HTML.
6. Documentación y diagrama actualizado.
7. Archivos modificados, comandos ejecutados y resultados.
8. Riesgos residuales y decisiones de compatibilidad.
