# Prompt 06 - E2E final Document Processing y cierre documental

## ESTANDAR ENTERPRISE OPSXJ OBLIGATORIO

Este prompt debe cumplir `opsxj prompt-review`.

Rutas canonicas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`

Si crea/modifica API/controller debe exigir `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, controller sin SQL, No acceso directo a repositories desde controller, Delegar a service/use case, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Sanitizacion, `requestId`, `usuarioId`, `errorCode`, `metaStatus`, `Code`, `UserMessage`.

Repository: usar `DapperCrudEngine`, `QueryOptions`, prohibir Entity Framework y SQL concatenado.

DI: usar extension method modular. Program.cs debe limitarse a una llamada de alto nivel, por ejemplo `builder.Services.Add<Modulo>(builder.Configuration)`. Prohibido registrar servicios uno a uno en Program.cs.

Documentacion tecnica obligatoria en:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Archivos minimos:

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

Los archivos que no apliquen deben existir y explicar `No aplica` con justificacion tecnica. Documentar funciones, parametros, retorno y errores. Si es FIX/actualizacion/deuda tecnica, ubicar y actualizar documentacion existente o solicitar ruta al usuario si no se encuentra.

Pruebas obligatorias: build, unit, focal, contract si hay API/DTO, DI si hay registros, repository si hay repositorios, E2E real en `Tools/e2e-agent/` cuando aplique.

Observabilidad: incluir `requestId`, `usuarioId`, `operationId`, `stableSourceId`, `durationMs`, `errorCode`, `metaStatus`, `Code`, `UserMessage`. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

## LIMITE DE ALCANCE SOBRE ESTRUCTURA EXISTENTE

Este prompt es un gate final de E2E, evidencia y documentacion. No debe crear arquitectura nueva ni ocultar fallos reales de OCR, Office, permisos, almacenamiento o dependencias externas.

Reglas obligatorias:

- No simular exito E2E.
- No usar permisos hardcodeados.
- No ocultar fallos de OCR/Office.
- No cerrar si no hay evidencia SQL.
- No crear servicios nuevos salvo ajustes menores de cierre, wiring, tests o correcciones estrictamente necesarias para que el flujo real funcione.
- No implementar upload chunk nuevo.
- No exponer rutas fisicas en respuestas ni evidencias publicables.
- No registrar contenido documental completo en logs.
- Si un componente externo requerido no esta disponible, documentar fallo real bloqueante con evidencia, no marcar como exitoso.

Organizacion esperada para evidencias:

- `Evidencias/`
- `Sql/`
- `Pruebas/`
- `Logs/` si aplica y sin contenido sensible
- `Diagramas/`

Documentacion raiz a sincronizar obligatoriamente:

- `Docs/Architecture/ServicioDocumentProcessing/README.md`
- `Docs/Architecture/SevicioOCR/README.md`
- `Docs/Architecture/ServicioOfficeExtraction/README.md`
## ENTREGABLE FINAL

Reportar archivos modificados, SQL/migraciones, carpeta tecnica creada, documentacion actualizada, pruebas con comandos exactos, E2E o razon si no aplica, riesgos residuales y evidencia de `opsxj prompt-review` sin blockers.

## ROL ESPERADO
Arquitecto senior de calidad enterprise para cierre E2E, evidencia, documentacion y readiness operativa.

## CONTEXTO
Depende de Prompts 01-05 y de servicios OCR/Office internos.

## OBJETIVO
Ejecutar y documentar el E2E completo de Document Processing con las tres fuentes y los dos procesadores internos.

## RESTRICCIONES CRITICAS
- No simular exito E2E.
- No usar permisos hardcodeados.
- No ocultar fallos de OCR/Office.
- No cerrar si no hay evidencia SQL.

## ESTRUCTURA AFECTADA
- Tests E2E Tools/e2e-agent/.
- Documentacion tecnica del SCRUM.
- Documentos de arquitectura.

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS
No crear servicios nuevos salvo ajustes de cierre. Usar componentes implementados en prompts anteriores.

## MATRIZ E2E OBLIGATORIA

Cada caso debe registrar `operationId`, `stableSourceId`, `sourceType`, `processorType`, estado comun, estado especializado, artefactos, eventos, comando ejecutado y evidencia SQL.

| Caso | Fuente | Archivo | Processor esperado | Resultado esperado |
| --- | --- | --- | --- | --- |
| 1 | `temporary-upload` | PDF/imagen | `OCR` | `ready` si OCR real disponible; fallo bloqueante documentado si no |
| 2 | `temporary-upload` | Office | `OFFICE` | `ready` si perfil upload lo permite |
| 3 | `stored-document` | Documento almacenado real/controlado | `OCR` u `OFFICE` segun extension | no re-subir; resolver gabinete/idDocumento/alias |
| 4 | `physical-path` | archivo interno permitido | `OCR` u `OFFICE` segun extension | ruta segura, permiso interno |
| 5 | OCR real | PDF/imagen | `OCR` | tabla OCR especializada y artefacto reflejado |
| 6 | Office real | `.docx`, `.xlsx`, `.txt/.csv` o legacy si aplica | `OFFICE` | tabla Office especializada y artefacto reflejado |
| 7 | negativo | extension unsupported o permiso/ruta invalida | `UNSUPPORTED` o error especifico | no `ready`, errorCode especifico |

## QUERIES SQL OBLIGATORIAS

Incluir queries reales ejecutadas y resultados resumidos por cada `operationId`.

Minimas:

```sql
SELECT *
FROM ra_docproc_job
WHERE operation_id = @operationId;
```

```sql
SELECT *
FROM ra_docproc_event
WHERE operation_id = @operationId
ORDER BY created_at;
```

```sql
SELECT *
FROM ra_docproc_artifact
WHERE docproc_job_id = @docprocJobId;
```

Segun procesador:

```sql
SELECT *
FROM ra_ocr_job
WHERE operation_id = @operationId;
```

```sql
SELECT *
FROM ra_office_job
WHERE operation_id = @operationId;
```

Si el schema especializado usa otra llave, documentar query real equivalente y justificar.

## EVIDENCIA MINIMA POR CASO

Por cada caso E2E documentar:

- comando/API ejecutada;
- usuario/JWT o mecanismo real de autenticacion usado;
- `operationId`;
- `stableSourceId`;
- `sourceType`;
- `processorType`;
- `docprocJobId`;
- `processorJobId`;
- estado comun;
- estado especializado;
- conteo de eventos;
- conteo de artefactos comunes;
- conteo de artefactos especializados;
- `errorCode` cuando aplique;
- evidencia de que artifact API no expone path fisico;
- evidencia de reporte operativo.

## CRITERIOS DE EXITO Y FALLO

Caso positivo exitoso:

- `ra_docproc_job.status = ready` o estado final esperado documentado.
- `processor_type` correcto.
- `processor_job_id` informado cuando aplica.
- job especializado existe.
- eventos completos existen.
- artefactos comunes reflejados existen cuando aplica.
- status API coincide con base de datos.
- artifact API no expone path fisico.
- reporte operativo incluye el job.

Caso negativo exitoso:

- estado final no es `ready`.
- `errorCode` es especifico.
- existe evento de fallo o rechazo.
- no se crean artefactos falsos.
- no se simula exito.

Fallo bloqueante:

- OCR real no disponible cuando el caso lo requiere.
- Office real/LibreOffice no disponible cuando el caso lo requiere y no hay fallback documentado.
- permisos reales no disponibles.
- no hay evidencia SQL.
- E2E usa mocks para el flujo final.
- artifact API expone path fisico.

## COMANDOS Y EVIDENCIAS

La documentacion debe incluir comandos exactos de:

- build;
- unit tests;
- focal tests;
- contract tests si hay API;
- DI tests;
- repository tests;
- E2E en `Tools/e2e-agent/` o herramienta real del repo;
- queries SQL ejecutadas.
## REPOSITORIOS
- D:\imagenesda\GestorDocumental\DocuArchiCore

## FLUJO OFICIAL
Ejecutar E2E: temporary-upload, stored-document, physical-path, OCR, Office, unsupported, artifacts y reportes.

## OBSERVABILIDAD OBLIGATORIA
Evidencia cruzada: ra_docproc_job, ra_docproc_artifact, ra_docproc_event, ra_ocr_job/ra_office_job, logs con operationId.

## PRUEBAS OBLIGATORIAS

Suite obligatoria antes de cierre:

- build completo del proyecto afectado;
- unit tests;
- focal tests de Document Processing;
- contract tests de API si hay endpoints;
- DI tests;
- repository tests;
- pruebas de seguridad/permisos;
- E2E real completo de la matriz obligatoria.

## E2E

Casos obligatorios:

1. `temporary-upload` con archivo PDF/imagen.
2. `temporary-upload` con Office si perfil upload lo permite.
3. `stored-document` real/controlado sin re-subida.
4. `physical-path` interno con ruta segura.
5. OCR real.
6. Office real.
7. Caso negativo `unsupported`, permiso invalido, converter unavailable, OCR unavailable o ruta insegura.
8. Consulta status API/servicio.
9. Consulta artifact seguro.
10. Consulta reporte operativo.

Cada caso debe anexar evidencia SQL y resultado esperado/real. Si un caso no puede ejecutarse por dependencia externa, documentar bloqueo real con evidencia y no marcar como exitoso.
## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Cada prompt debe crear su propia carpeta de documentacion tecnica bajo:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Para Document Processing, mapear el placeholder corporativo a la carpeta concreta del servicio de arquitectura: `Docs/Architecture/ServicioDocumentProcessing/SCRUM-000-e2e-final-documentacion-cierre/`. Esta ruta documental no autoriza crear una carpeta `Core/` dentro del codigo del servicio ni mover archivos por deuda tecnica. Mantener referencia cruzada en:

`Docs/Architecture/ServicioDocumentProcessing/README.md`

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO
Actualizar ServicioDocumentProcessing, SevicioOCR, ServicioOfficeExtraction y carpeta tecnica del SCRUM con evidencia E2E, comandos, SQL, resultados y riesgos.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO
Actualizar cualquier documento que contradiga el flujo final.

## CRITERIOS DE ACEPTACION
E2E real completo pasa o documenta fallos reales bloqueantes; evidencia SQL y documental completa.
