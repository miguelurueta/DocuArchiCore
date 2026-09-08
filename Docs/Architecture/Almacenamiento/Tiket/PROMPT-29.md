# PROMPT ARQUITECTONICO - TICKET BE

# SCRUMCORE-[ID] - IdRutaWf opcional para resolver contexto WORKFLOW de tipologias documentales

## ROL ESPERADO

Actua como arquitecto senior y desarrollador backend .NET 10. Debes implementar una mejora puntual sobre el resolver transversal de tipologias documentales, manteniendo compatibilidad con la implementacion existente de SCRUM-304 y con el estandar backend del repo.

Tu responsabilidad es cerrar la deuda tecnica donde el frontend queda obligado a conocer `idRutaWf` para resolver tipologias en contexto `WORKFLOW`. El backend debe ser la fuente de verdad para resolver la ruta workflow cuando tenga `idTareaWf`.

Trabaja con criterio enterprise en:

- APIs REST en .NET.
- Controllers con `[Authorize]`.
- Claims `defaulalias`, `defaulaliaswf` y `usuarioid`.
- `AppResponses<T>`.
- Service layer.
- Repository layer.
- `DapperCrudEngine + QueryOptions` sin negociacion.
- SQL parametrizado.
- Observabilidad con `ILogger`.
- Pruebas unitarias, repository y E2E reales.
- OpenAPI sincronizado.
- Documentacion tecnica versionada.
- Patron de errores del repo: `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y sanitizacion obligatoria.

## CONTEXTO

El endpoint transversal de tipologias documentales ya existe:

```http
GET /api/gestor-documental/tipologias-documentales
```

Contextos canonicos soportados:

- `PRODUCCION`
- `RADICACION`
- `WORKFLOW`
- `TRD_SERIE`
- `TRD_SUBSERIE`
- `MIGRACION`

La implementacion de SCRUM-304 agrego un resolver para que `RADICACION` y `WORKFLOW` no dependan exclusivamente de `idTipoTramite` explicito.

Para `WORKFLOW`, el flujo actual exige:

```text
contexto=WORKFLOW
idTareaWf > 0
idRutaWf > 0
```

Esto deja una deuda tecnica: el frontend no siempre conoce `idRutaWf` y no debe ser fuente de verdad para ese dato. En pantallas como gestion de respuesta existe consumo por `idTareaWf`, sin obligar al frontend a enviar ruta workflow.

Referencia ya existente en el repo:

```text
DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/SolicitaEstructuraRespuestaIdTareaController.cs
```

Ese controller consume `idTareaWf` como parametro principal.

Tambien existe precedente tecnico para resolver ruta desde tarea:

```text
MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IWorkflowDeleteRelationRepository.cs
```

En ese modulo se consulta `INICIO_TAREAS_WORKFLOW` por `ID_TAREA` para obtener `Rutas_Workflow_id_Ruta`.

## OBJETIVO

Permitir que el endpoint de tipologias documentales resuelva contexto `WORKFLOW` cuando el frontend envie:

```http
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf={idTarea}
```

`idRutaWf` debe ser opcional.

Reglas esperadas:

1. Si `idTipoTramite > 0`, mantener el flujo directo actual.
2. Si `contexto=WORKFLOW`, no hay `idTipoTramite` y hay `idTareaWf > 0`, el backend debe intentar resolver `idRutaWf`.
3. Si `idRutaWf` llega `null` o `0`, resolverlo desde `INICIO_TAREAS_WORKFLOW`.
4. Si `idRutaWf` llega positivo, validar que corresponda a la ruta real de la tarea.
5. Si hay inconsistencia entre ruta enviada y ruta real, responder error funcional controlado.
6. No romper el contrato de respuesta:

```csharp
AppResponses<List<ResponseDropdownDto>>
```

## RESTRICCIONES CRITICAS

1. No obligar al frontend a enviar `idRutaWf` para `WORKFLOW` si ya envia `idTareaWf`.
2. No confiar ciegamente en `idRutaWf` enviado por frontend.
3. No aceptar `idTipoTramite = 0` como fallback silencioso.
4. No usar `nombreRutaWorkflow` enviado por frontend como fuente confiable.
5. `nombreRutaWorkflow` solo queda para compatibilidad legacy y debe validarse si llega.
6. SQL parametrizado obligatorio en toda consulta. Queda prohibido armar sentencias SQL mediante concatenacion, interpolacion o composicion textual con valores de entrada.
7. Todo acceso nuevo o tocado debe usar `DapperCrudEngine + QueryOptions`.
8. No introducir Entity Framework.
9. No agregar SQL en controller ni service.
10. No agregar registros `AddScoped` directos en `Program.cs`.
11. No cambiar el endpoint publico.
12. No cambiar la respuesta publica exitosa.
13. No exponer campos internos de workflow en el body publico salvo que ya exista metadata aceptada.
14. No registrar SQL completo, connection strings, tokens, claims completos ni datos personales innecesarios.
15. No crear documentacion en raiz del repo.
16. No omitir pruebas E2E reales.
17. No construir nombres de tabla dinamicos con interpolacion libre. Para `dat_adic_tar{Nombre_Ruta}` solo se permite el helper existente `DynamicTableQueryOptions.ForWorkflowRoute` o equivalente ya validado con whitelist/regex estricta antes de construir `QueryOptions`.
18. Todo error funcional nuevo debe pasar por `ErrorCatalog`, `ErrorDescriptor` y `ErrorResponseFactory`.
19. Todo error retornado al cliente debe exponer `Code` y `UserMessage` en errores o metadata, segun patron vigente del modulo.
20. Toda excepcion tecnica debe sanitizarse antes de salir al cliente.

## ESTRUCTURA AFECTADA

Revisar primero:

```text
MiApp.DTOs/DTOs/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRequest.cs
MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/ContextoTipologiaResolverService.cs
MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/ServiceSolicitaListaTipologiasDocumentales.cs
MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRepository.cs
DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesController.cs
```

Ruta fisica canonica obligatoria para controllers:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/
```

Revisar como precedente:

```text
MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IWorkflowDeleteRelationRepository.cs
DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/SolicitaEstructuraRespuestaIdTareaController.cs
```

Documentacion SCRUM-304 a actualizar:

```text
DocuArchiCore/Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-304-resolver-contexto-tipologias-externas/
```

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

No crear un nuevo modulo si la implementacion existente ya tiene el resolver de tipologias. Extender las piezas existentes:

```text
MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/ContextoTipologiaResolverService.cs
MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRepository.cs
```

Si hace falta un modelo interno de repository, ubicarlo en el mismo archivo o carpeta del repository de tipologias, siguiendo el patron actual:

```text
MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/
```

Si se requiere una interfaz nueva, agregarla en:

```text
MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/IContextoTipologiaResolverRepository.cs
```

o extender la interfaz existente si ya esta declarada en el mismo archivo.

## DEPENDENCY INJECTION

No agregar registros directos en `Program.cs`.

Si se crea o toca registro DI, debe ubicarse en una extension modular existente o nueva:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
```

`Program.cs` solo puede invocar una llamada de alto nivel, por ejemplo:

```csharp
builder.Services.Add<Modulo>(builder.Configuration);
builder.Services.AddGestorDocumental(builder.Configuration);
```

Queda prohibido agregar `AddScoped`, `AddTransient` o `AddSingleton` directos en `Program.cs`.

## REPOSITORIOS

Repositorios potencialmente afectados:

```text
DocuArchi.Api
MiApp.Services
MiApp.Repository
MiApp.DTOs
DocuArchiCore
```

`MiApp.DTOs` solo debe cambiar si el contrato/documentacion/OpenAPI exige aclarar anotaciones o metadata. El DTO actual ya permite `IdRutaWf` nullable.

## CONTRATO API ESPERADO

Endpoint:

```http
GET /api/gestor-documental/tipologias-documentales
```

Caso nuevo obligatorio:

```http
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf=156
```

Casos compatibles:

```http
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf=156&idRutaWf=0
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf=156&idRutaWf=9
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTipoTramite=1
```

Regla de contrato:

| Parametro | Tipo | Obligatorio | Regla |
|---|---|---|---|
| `contexto` | string | Si | Debe ser `WORKFLOW` para este flujo |
| `idTareaWf` | long | Condicional | Requerido cuando no se envia `idTipoTramite` |
| `idRutaWf` | int | No | Opcional; si es `null` o `0`, backend lo resuelve |
| `idTipoTramite` | long | Condicional | Si llega positivo, se usa flujo directo |
| `nombreRutaWorkflow` | string | No | Compatibilidad legacy; frontend no debe enviarlo |

## FLUJO OFICIAL

### Controller

Debe conservar el comportamiento actual:

1. Declarar `[Authorize]`.
2. Declarar `[ApiController]`.
3. Usar ruta fisica canonica:

```text
DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesController.cs
```

4. Mantener ruta publica canonica:

```http
GET /api/gestor-documental/tipologias-documentales
```

5. Validar claim `defaulalias`.
6. Obtener `defaulaliaswf` si existe.
7. Obtener `usuarioid` si existe.
8. Obtener `HttpContext.TraceIdentifier` como `requestId`.
9. Recibir query params en `SolicitaListaTipologiasDocumentalesRequest`.
10. Delegar al service.
11. Retornar `BadRequest(result)` si `success == false`.
12. Retornar `Ok(result)` si `success == true`.
13. No ejecutar SQL.
14. No acceder directamente a repositorios.
15. No contener logica de negocio; solo validacion de claims, binding, trazabilidad y delegacion.
16. No SQL, no repository directo, delegar a service/use case.

El controller no debe resolver ruta workflow.

### Service

Debe conservar la orquestacion actual y ajustar la validacion:

1. Normalizar `Contexto`.
2. Si `IdTipoTramite > 0` y contexto es `RADICACION` o `WORKFLOW`, usar flujo directo.
3. Si contexto es `WORKFLOW`, `IdTipoTramite` no es positivo y `IdTareaWf > 0`, invocar resolver workflow aunque `IdRutaWf` sea `null` o `0`.
4. Si contexto es `WORKFLOW`, no hay `IdTipoTramite` y no hay `IdTareaWf`, retornar error funcional.
5. Mantener validaciones actuales para `PRODUCCION`, `RADICACION`, `TRD_SERIE`, `TRD_SUBSERIE` y `MIGRACION`.

### Resolver Workflow

El resolver debe ejecutar este orden:

1. Recibir `IdTareaWf`.
2. Determinar `IdRutaWfEfectivo`:
   - Si `request.IdRutaWf` es `null` o `<= 0`, consultar ruta por tarea.
   - Si `request.IdRutaWf > 0`, consultar ruta real por tarea y validar coincidencia.
3. Si no se pudo resolver ruta, retornar `NoResuelto` o error funcional especifico segun catalogo.
4. Con `IdRutaWfEfectivo`, consultar `configuracion_listado_ruta` para obtener `Nombre_Campo` con `campo_tramite = 1`.
5. Consultar `rutas_workflow` para obtener `Nombre_Ruta`.
6. Consultar `dat_adic_tar{Nombre_Ruta}` filtrando por `INICIO_TAREAS_WORKFLOW_ID_TAREA`.
7. Resolver `IdTipoTramite` en `tipo_doc_entrante` por:
   - `Descripcion_Doc`
   - fallback `nombre_tramite` con `tipo_tramite = 2`
8. Retornar `ContextoTipologiaResuelto` con:
   - `ContextoFinal = WORKFLOW`
   - `IdTipoTramite` resuelto
   - `FuenteResolucion` diferenciada
   - `DurationMs`

### Repository

Agregar o extender funcion:

```csharp
Task<int?> SolicitaIdRutaWorkflowPorTareaAsync(long idTareaWf, string defaultWorkflowDbAlias, string requestId);
```

Consulta logica obligatoria con `DapperCrudEngine + QueryOptions`:

```text
TableName: INICIO_TAREAS_WORKFLOW
Columns:
  Rutas_Workflow_id_Ruta AS IdRutaWf
Filters:
  ID_TAREA = idTareaWf
Limit:
  1
```

No usar SQL directo para esta consulta.

El resultado debe normalizarse:

- Si `null` o `<= 0`, no resuelto.
- Si positivo, usar como `IdRutaWfEfectivo`.

## ERRORES FUNCIONALES ESPERADOS

Agregar al catalogo de errores del modulo si no existen. Deben implementarse con el patron estandar:

```text
ErrorCatalog
ErrorDescriptor
ErrorResponseFactory
Sanitizacion de excepciones tecnicas
```

| Codigo | Condicion | Mensaje sugerido |
|---|---|---|
| `TIPDOC-WF-ROUTE-NOT-RESOLVED` | No se pudo obtener ruta desde `idTareaWf` | `No fue posible resolver la ruta workflow desde la tarea.` |
| `TIPDOC-WF-ROUTE-MISMATCH` | `idRutaWf` enviado no coincide con la ruta real de la tarea | `La ruta workflow enviada no corresponde a la tarea workflow.` |
| `TIPDOC-CTX-NOT-RESOLVED` | No se pudo resolver tramite/tipologias luego de resolver ruta | Mantener mensaje actual |

Si el patron actual centraliza errores en `TIPDOC-CTX-NOT-RESOLVED`, se permite reutilizarlo, pero la observabilidad debe diferenciar la causa (`route-not-resolved`, `route-mismatch`, `tramite-not-resolved`).

Contrato obligatorio de error:

- Incluir `Code`.
- Incluir `UserMessage`.
- Incluir `Field` cuando aplique.
- Incluir `meta.Status = validation_error` o equivalente canonico.
- Incluir `meta.requestId`.
- No exponer stacktrace, SQL, nombres internos sensibles, connection strings ni excepciones crudas.

## OBSERVABILIDAD OBLIGATORIA

Agregar logs estructurados en service/repository.

Eventos minimos:

```text
tipologias.context.resolve.workflow.route_from_task.start
tipologias.context.resolve.workflow.route_from_task.result
tipologias.context.resolve.workflow.route_mismatch
tipologias.context.resolve.workflow.field
tipologias.context.resolve.workflow.route
tipologias.context.resolve.workflow.value
tipologias.context.resolve.external.tramite
tipologias.context.resolve.not_found
```

Campos minimos:

- `requestId`
- `usuarioId` cuando exista
- `alias`
- `workflowAlias`
- `contexto`
- `idTareaWf`
- `idRutaWfRequest`
- `idRutaWfResolved`
- `fuenteResolucion`
- `durationMs`
- `found`
- `errorCode`
- `metaStatus`

Prohibido loguear:

- SQL completo.
- Connection strings.
- Tokens.
- Claims completos.
- Passwords.
- Contenido documental.
- SQL sensible.
- Datos personales innecesarios.

## PRUEBAS OBLIGATORIAS

### Build

Ejecutar build de los proyectos impactados o de la solucion si el repo lo permite.

Comando esperado o equivalente:

```powershell
dotnet build
```

No se permite cerrar el ticket con errores de compilacion.

### Prueba focal

Ejecutar prueba focal de los proyectos tocados:

```powershell
dotnet test --filter "TipologiasDocumentales|ContextoTipologiaResolver|SolicitaListaTipologiasDocumentales"
```

Si el filtro exacto no aplica, documentar el comando real usado y la razon.

### Unitarias service/resolver

Agregar o actualizar pruebas en:

```text
MiApp.Services.Tests/
```

Casos obligatorios:

1. `WORKFLOW` con `IdTareaWf > 0` y `IdRutaWf = null` resuelve ruta por tarea y continua flujo.
2. `WORKFLOW` con `IdTareaWf > 0` y `IdRutaWf = 0` resuelve ruta por tarea y continua flujo.
3. `WORKFLOW` con `IdTareaWf > 0` y `IdRutaWf` positivo correcto conserva compatibilidad.
4. `WORKFLOW` con `IdTareaWf > 0` y `IdRutaWf` positivo incorrecto retorna error funcional.
5. `WORKFLOW` con `IdTareaWf` inexistente retorna no resuelto.
6. `WORKFLOW` sin `IdTipoTramite` y sin `IdTareaWf` retorna error funcional.
7. `WORKFLOW` con `IdTipoTramite > 0` no consulta ruta por tarea.

### Repository

Casos obligatorios:

1. `SolicitaIdRutaWorkflowPorTareaAsync` construye `QueryOptions` con:
   - `TableName = INICIO_TAREAS_WORKFLOW`
   - columna `Rutas_Workflow_id_Ruta AS IdRutaWf`
   - filtro `ID_TAREA`
   - `Limit = 1`
2. Si engine retorna dato positivo, retorna ruta.
3. Si engine retorna vacio, retorna `null`.
4. Si engine retorna error, propaga error segun patron actual sanitizado.

## E2E OBLIGATORIAS

Las pruebas E2E deben ser reales. No se permite marcar `skip`, no se permite mockear API, no se permite inventar datos.

Actualizar o agregar prueba en:

```text
DocuArchiCore/Tools/e2e-agent/test/tipologiasContextoResolver.live.e2e.test.js
```

Variables de entorno esperadas:

```text
TIPDOC_E2E_BASE_URL
TIPDOC_E2E_AUTH_TOKEN
TIPDOC_E2E_ID_TAREA_WF
TIPDOC_E2E_ID_RUTA_WF
```

Si se puede obtener `TIPDOC_E2E_ID_RUTA_WF` desde fixture, usarlo para validar mismatch/correcto; pero la prueba principal no debe depender de enviarlo.

Casos E2E obligatorios:

### 1. WORKFLOW por tarea sin ruta

Request:

```http
GET {BASE_URL}/api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf={TIPDOC_E2E_ID_TAREA_WF}
Authorization: Bearer {TOKEN}
```

Resultado esperado:

- HTTP 200.
- `success = true`.
- `data.length > 0`.
- Cada item tiene `id > 0`.
- Cada item tiene `descripcion` no vacia.

### 2. WORKFLOW por tarea con ruta cero

Request:

```http
GET {BASE_URL}/api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf={TIPDOC_E2E_ID_TAREA_WF}&idRutaWf=0
Authorization: Bearer {TOKEN}
```

Resultado esperado:

- HTTP 200.
- `success = true`.
- `data.length > 0`.

### 3. WORKFLOW por tarea con ruta correcta

Request:

```http
GET {BASE_URL}/api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf={TIPDOC_E2E_ID_TAREA_WF}&idRutaWf={TIPDOC_E2E_ID_RUTA_WF}
Authorization: Bearer {TOKEN}
```

Resultado esperado:

- HTTP 200.
- `success = true`.
- Misma familia de resultados que el caso sin ruta.

### 4. WORKFLOW por tarea con ruta incorrecta

Request:

```http
GET {BASE_URL}/api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf={TIPDOC_E2E_ID_TAREA_WF}&idRutaWf=999999
Authorization: Bearer {TOKEN}
```

Resultado esperado:

- HTTP 400.
- `success = false`.
- Error funcional de mismatch o contexto no resuelto con causa observable.

### 5. WORKFLOW sin datos minimos

Request:

```http
GET {BASE_URL}/api/gestor-documental/tipologias-documentales?contexto=WORKFLOW
Authorization: Bearer {TOKEN}
```

Resultado esperado:

- HTTP 400.
- `success = false`.
- Error de parametro o contexto no resuelto.

La documentacion E2E debe incluir:

- Fecha/hora de ejecucion.
- Ambiente.
- Base URL.
- Parametros reales usados.
- HTTP status.
- Cantidad de filas.
- Ejemplo de salida real sanitizada.
- Evidencia del comando ejecutado.

## OPENAPI OBLIGATORIO

Actualizar OpenAPI/Swagger para reflejar:

1. `idRutaWf` ya no es obligatorio para `WORKFLOW` cuando llega `idTareaWf`.
2. `idRutaWf` es opcional y funciona como hint validable.
3. `idTareaWf` es requerido funcionalmente si no llega `idTipoTramite`.
4. Agregar ejemplos:
   - `WORKFLOW` con solo `idTareaWf`.
   - `WORKFLOW` con `idTareaWf&idRutaWf=0`.
   - `WORKFLOW` con `idTareaWf&idRutaWf={valor}`.
   - Error por ruta inconsistente.

## DOCUMENTACION TECNICA OBLIGATORIA

Actualizar los documentos existentes bajo:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
DocuArchiCore/Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-304-resolver-contexto-tipologias-externas/
```

Archivos minimos a tocar si existen:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
04-Flujo-Oficial.md
05-Pruebas.md
05-Contratos-Api.md
06-Pruebas.md
06-Documento-Tecnico-Frontend.md
07-Documento-Tecnico-Frontend.md
08-Observabilidad.md
09-E2E.md
10-Riesgos-Y-Compatibilidad.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Ruta obligatoria de documentacion tecnica del cambio:

```text
DocuArchiCore/Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-304-resolver-contexto-tipologias-externas/
```

Si el agente detecta que esta ruta no existe en la rama activa, debe:

1. Buscar documentacion tecnica existente del modulo.
2. Actualizar la ruta equivalente del contexto.
3. Si no existe ruta equivalente, solicitar confirmacion antes de crear una nueva.

Para cualquier FIX o actualizacion sobre codigo existente, es obligatorio ubicar y actualizar la documentacion tecnica existente afectada. No se permite modificar codigo sin documentar el cambio.

Regla obligatoria para FIX/actualizacion:

```text
Ubicar documentacion existente, actualizarla y solicitar ruta si no se encuentra.
```

La documentacion debe dejar claro:

- El front no debe depender de `idRutaWf`.
- El consumo recomendado para frontend es `contexto=WORKFLOW&idTareaWf={idTarea}`.
- `idRutaWf` es opcional.
- Si `idRutaWf` llega, el backend lo valida contra la tarea.
- `nombreRutaWorkflow` no debe ser enviado por frontend.
- La ruta se resuelve desde `INICIO_TAREAS_WORKFLOW.Rutas_Workflow_id_Ruta`.
- La consulta debe usar `DapperCrudEngine + QueryOptions`.

Documentacion obligatoria de funciones tocadas o nuevas:

| Funcion | Parametros | Retorno | Errores | Logs | Pruebas |
|---|---|---|---|---|---|
| `ResolverAsync` | Detallar request, aliases, requestId, usuarioId | `ContextoTipologiaResuelto` | Catalogo funcional | Eventos estructurados | Unitarias |
| `TryResolveWorkflowAsync` | Detallar `IdTareaWf`, `IdRutaWf`, alias WF/DA | `ContextoTipologiaResuelto` | Ruta no resuelta, mismatch, tramite no resuelto | Eventos workflow | Unitarias/E2E |
| `SolicitaIdRutaWorkflowPorTareaAsync` | `idTareaWf`, alias workflow, requestId | `int?` | Error repository sanitizado | route_from_task | Repository/E2E |

El documento tecnico de frontend debe ser solo de consumo frontend y debe incluir ejemplos concretos de:

- `WORKFLOW` con solo `idTareaWf`.
- `WORKFLOW` con `idTareaWf&idRutaWf=0`.
- `WORKFLOW` con `idTareaWf&idRutaWf={valor}`.
- Error por ruta inconsistente.

## CODIGO DOCUMENTADO

Agregar comentarios solo donde aclaren una regla no obvia.

Comentario obligatorio cerca de la resolucion de ruta:

```text
// IdRutaWf is optional for public consumers. The workflow task is the source of truth, so the route is resolved from INICIO_TAREAS_WORKFLOW when the request omits it or sends zero.
```

Comentario obligatorio cerca de la validacion de mismatch:

```text
// A route sent by the client is treated as a hint only. It must match the route stored for the workflow task.
```

No agregar comentarios narrativos que repitan el codigo.

## CRITERIOS DE ACEPTACION

1. `WORKFLOW` con solo `idTareaWf` retorna tipologias reales.
2. `WORKFLOW` con `idTareaWf` e `idRutaWf=0` retorna tipologias reales.
3. `WORKFLOW` con ruta correcta mantiene compatibilidad.
4. `WORKFLOW` con ruta incorrecta falla de forma controlada.
5. `WORKFLOW` con `idTipoTramite > 0` mantiene flujo directo sin consultar ruta por tarea.
6. No se rompe ningun contexto existente.
7. OpenAPI queda sincronizado.
8. Documentacion tecnica queda actualizada.
9. E2E real queda ejecutada y documentada.
10. No quedan pruebas omitidas.
11. No hay SQL inseguro.
12. No hay deuda nueva por depender del frontend para `idRutaWf`.

## COMANDOS DE VALIDACION ESPERADOS

Ejecutar los equivalentes reales segun estructura del repo:

```powershell
dotnet test
dotnet build
npm.cmd --prefix Tools/e2e-agent run test -- test/tipologiasContextoResolver.live.e2e.test.js
.\Tools\jira-open\opsxj.ps1 prompt-review Docs\Architecture\Almacenamiento\Tiket\PROMPT-29.md
```

Si el flujo de orquestacion aplica:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-[ID] -NonInteractive
```

Antes de mergear, todos los checks deben correr realmente. Si hay bloqueo por repos privados/minutos de CI, usar el comando oficial de publicacion temporal de repos del repo y restaurar privacidad al final.

## ENTREGABLE FINAL

El agente debe entregar un resumen final con:

- Archivos modificados por repositorio.
- Contrato API final.
- Errores funcionales agregados o reutilizados.
- Evidencia de build.
- Evidencia de pruebas unitarias/focales.
- Evidencia de E2E real con parametros usados y salida resumida.
- Ruta exacta de documentacion tecnica actualizada.
- Ruta exacta de OpenAPI actualizado.
- Riesgos residuales si existen.
- Confirmacion de que `idRutaWf` ya no es obligatorio para frontend en contexto `WORKFLOW`.
