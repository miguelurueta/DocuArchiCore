# Prompt 08 - Pruebas y E2E real de consultas administrativas de Contexto Historico

## ROL ESPERADO

Actua como arquitecto senior de calidad backend, especializado en E2E real, pruebas contract, repository tests, seguridad API, evidencia SQL y cierre documental enterprise.

## CONTEXTO

Las APIs de consulta administrativa deben reemplazar el diagnostico manual por SQL directo usado en SCRUM-325. Por tanto, el cierre debe demostrar que las respuestas HTTP coinciden con la evidencia SQL real y que la sanitizacion funciona.

## OBJETIVO

Crear una suite de pruebas que valide:

- contratos HTTP;
- permisos;
- paginacion;
- filtros;
- correlacion por `operationId`;
- documentos por respuesta;
- fragmentos truncados;
- eventos;
- fallidos;
- integridad;
- artefactos sanitizados;
- ausencia de datos sensibles.

## PRUEBAS OBLIGATORIAS

### Build

Ejecutar:

```powershell
dotnet build DocuArchiCore.sln
```

Si requiere permisos para proyectos hermanos, documentar el motivo y repetir con permisos adecuados.

### Unit/controller tests

Casos:

- cada endpoint valida `[Authorize]`;
- cada endpoint valida claims `defaulalias` y `usuarioid`;
- cada endpoint valida permisos;
- `pageSize` excesivo devuelve 400;
- filtro invalido devuelve 400;
- detalle inexistente devuelve 404;
- sin permiso devuelve 403;
- preview sin permiso devuelve 403;
- respuesta usa `AppResponses<T>`.

### Contract tests

Validar shape JSON de:

- `/resumen`;
- `/operaciones`;
- `/operaciones/{operationId}`;
- `/documentos`;
- `/documentos/{documentContextId}`;
- `/documentos/{documentContextId}/fragmentos`;
- `/eventos`;
- `/fallidos`;
- `/integridad`;
- `/artefactos`.

### Repository tests

Casos:

- filtros parametrizados;
- paginacion;
- orden permitido;
- consulta por `operationId`;
- consulta por `idRespuestaRadicado`;
- consulta por `documentContextId`;
- consulta por `errorCode`;
- integridad de hashes;
- no retorna campos prohibidos.

### DI tests

Si se agregan services/repositories/extension methods:

- validar que el contenedor resuelve controller/service/repository;
- validar que no se registran servicios manualmente en `Program.cs`;
- validar lifetime consistente con patrones existentes.

## E2E REAL

Crear:

```text
Tools/e2e-agent/test/scrum000ContextHistoryAdminConsultas.live.e2e.test.js
```

El numero SCRUM debe reemplazarse por el ticket real al implementar.

Variables:

```text
RUN_SCRUM000_CTX_HIST_ADMIN_CONSULTAS_E2E=1
E2E_BASE_URL=http://localhost:5000
E2E_USER=...
E2E_PASSWORD=...
SCRUM000_ID_RESPUESTA_RADICADO=615
SCRUM000_OPERATION_ID=<opcional>
SCRUM000_MYSQL_CONNECTION_STRING=<opcional si appsettings no aplica>
```

Reglas:

- Login real.
- JWT real.
- Validar claim `perm` requerido.
- No imprimir token.
- No imprimir connection string.
- No imprimir contenido documental.
- Usar DB real para comparar conteos.

### Flujo E2E minimo

1. `GET /resumen`
   - validar 200;
   - validar conteos principales;
   - comparar al menos total por estado contra SQL.

2. `GET /operaciones`
   - validar lista paginada;
   - obtener `operationId` real.

3. `GET /operaciones/{operationId}`
   - validar detalle;
   - comparar conteo de jobs/eventos contra SQL.

4. `GET /documentos?idRespuestaRadicado=615`
   - validar documentos;
   - comparar total contra SQL.

5. `GET /documentos/{documentContextId}`
   - validar detalle;
   - validar `stableSourceHash`, estado y processorType.

6. `GET /documentos/{documentContextId}/fragmentos`
   - validar hashes;
   - validar sequence;
   - validar preview truncado o ausente segun permiso.

7. `GET /eventos?operationId=...`
   - validar eventos;
   - comparar total contra SQL.

8. `GET /fallidos`
   - validar 200 aunque no existan fallidos;
   - si hay fallidos, validar `errorCode` y `categoria`.

9. `GET /integridad?scope=todos&idRespuestaRadicado=615`
   - validar hallazgos;
   - comparar checks clave contra SQL.

10. `GET /artefactos?operationId=...`
    - validar metadata;
    - asegurar que no hay paths, bytes ni URLs temporales.

### E2E negativa

- usuario sin permiso recibe 403;
- consulta pesada sin filtros recibe 400;
- `pageSize` mayor al maximo recibe 400;
- `operationId` inexistente en detalle recibe 404;
- `includePreview=true` sin permiso recibe 403.

## VALIDACION DE CAMPOS PROHIBIDOS

El E2E debe escanear todo payload JSON y fallar si encuentra claves o valores que parezcan:

- `internalPath`;
- `InternalPath`;
- `physicalPath`;
- `rutaFisica`;
- `Authorization`;
- `Bearer `;
- `password`;
- `connectionString`;
- `Server=`;
- `fragmentText` completo;
- bytes base64 extensos;
- rutas `C:\` o `/var/` cuando no esten sanitizadas.

## EVIDENCIA SQL MINIMA

Incluir SQL en documentacion:

```sql
SELECT extraction_status, COUNT(*) AS total
FROM ra_context_history_document_index
WHERE id_respuesta_radicado = @idRespuestaRadicado
GROUP BY extraction_status;
```

```sql
SELECT COUNT(*)
FROM ra_context_history_context_events
WHERE operation_id = @operationId;
```

```sql
SELECT COUNT(*)
FROM ra_docproc_job
WHERE operation_id = @operationId;
```

```sql
SELECT document_context_id,
       COUNT(*) AS fragment_count,
       SUM(CASE WHEN stable_source_hash IS NULL THEN 1 ELSE 0 END) AS missing_source_hash,
       SUM(CASE WHEN fragment_hash IS NULL THEN 1 ELSE 0 END) AS missing_fragment_hash
FROM ra_context_history_document_fragment
WHERE document_context_id = @documentContextId
GROUP BY document_context_id;
```

## CRITERIOS DE ACEPTACION

- Build pasa.
- Unit/controller tests pasan.
- Contract tests pasan.
- Repository tests pasan.
- DI tests pasan si aplica.
- E2E real pasa con API y DB reales.
- Conteos HTTP coinciden con SQL.
- No hay datos sensibles en payloads.
- Documentacion de pruebas queda completa.

## ANEXO OPSXJ OBLIGATORIO

Rutas canonicas por repo:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`

DI obligatorio:

- Usar extension method modular.
- `Program.cs` debe limitarse a `builder.Services.Add<Modulo>(builder.Configuration)`.
- Prohibido registrar servicios uno a uno en `Program.cs`.

Documentacion tecnica obligatoria:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos.md
05-Pruebas.md
06-Observabilidad.md
02-Modelo-De-Requerimientos.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Documentar funciones, parametros, retorno y errores. Si el cambio es FIX, actualizacion, refactor o deuda tecnica, ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra.

## PRUEBAS OBLIGATORIAS

Ejecutar y reportar comandos exactos de build, unit tests, pruebas focales, contract tests, DI tests, repository tests y E2E real en `Tools/e2e-agent/` o justificacion formal si no aplica.

Observabilidad y sanitizacion obligatorias:

- Incluir `requestId`, `usuarioId`, `durationMs`, `errorCode`, `metaStatus`, `Code` y `UserMessage`.
- No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

## ENTREGABLE FINAL

Reportar archivos modificados, contratos API, documentacion tecnica, pruebas ejecutadas, evidencia E2E, riesgos residuales y estado de `opsxj prompt-review`.

## RESTRICCIONES CRITICAS COMPLEMENTARIAS

- Todo controller nuevo debe usar `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI con request, response success/error y codigos HTTP.
- Controller sin SQL, no acceso directo a repositories desde controller y delegar a service/use case.
- API critica debe usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, Tests y `Sanitizacion`.
- Repository debe usar `DapperCrudEngine` + `QueryOptions`.
