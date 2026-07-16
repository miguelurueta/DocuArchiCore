# Prompt 07 - Documentacion, frontend y soporte operativo para consultas administrativas

## ROL ESPERADO

Actua como arquitecto senior de producto tecnico y backend, especializado en documentacion enterprise, contratos API, soporte operativo, frontend de administracion y manuales de diagnostico.

## CONTEXTO

Las consultas administrativas de Contexto Historico seran usadas por soporte tecnico, administradores y operadores para diagnosticar indexacion documental sin acceder directamente a la base de datos.

No son tools del agente redactor. No son endpoints publicos para usuario final.

## OBJETIVO

Crear documentacion tecnica completa y lineamientos frontend/soporte para:

- operar pantallas de diagnostico;
- consultar operaciones;
- consultar documentos;
- revisar fallidos;
- revisar integridad;
- revisar eventos;
- revisar artefactos sanitizados;
- saber cuando usar las APIs mutables existentes.

## DOCUMENTACION OBLIGATORIA

Crear:

```text
Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-000-consultas-administrativas-contexto-historico/
```

Archivos:

```text
01-Resumen.md
02-Modelo-De-Requerimientos.md
03-Cambios-Tecnicos.md
04-Funciones.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
07-Pruebas.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
10-Manual-Soporte-Operativo.md
Sql/01-indices-consultas-admin-contexto-historico.sql
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Actualizar tambien:

```text
Docs/Architecture/ServicioDocumentProcessing/IntegracionContextoHistorico/README.md
Docs/Architecture/ServicioDocumentProcessing/README.md
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Prompts/09-api-operativa-indexacion-contexto-historico.md
```

La actualizacion debe explicar que existen dos superficies:

- operacion administrativa;
- consulta administrativa.

## DOCUMENTO FRONTEND

`06-Documento-Tecnico-Frontend.md` debe definir pantallas sugeridas:

### Dashboard de resumen

Widgets:

- documentos por estado;
- operaciones por modo;
- fallidos recuperables;
- jobs no terminales;
- errores frecuentes;
- ultima operacion exitosa;
- ultima operacion fallida.

### Buscador de operaciones

Filtros:

- operationId;
- modo;
- estado;
- fecha;
- usuario;
- dryRun;
- force.

Acciones:

- ver detalle;
- copiar operationId;
- navegar a documentos;
- navegar a eventos.

### Buscador de documentos

Filtros:

- idRespuestaRadicado;
- idDocumento;
- idAnexoRespuesta;
- stableSourceId;
- estado;
- processorType;
- errorCode.

Acciones:

- ver detalle;
- ver fragmentos;
- ver eventos;
- ver artefactos.

### Fallidos e integridad

Vistas:

- fallidos recuperables;
- fallidos no recuperables;
- dependencia externa;
- unsupported;
- integridad critica;
- recomendaciones de accion.

No incluir botones mutables en esta pantalla salvo que exista decision expresa y permiso operativo. Si se incluyen accesos a reindex/retry, deben llamar las APIs operativas existentes y pedir confirmacion.

## MANUAL DE SOPORTE

`10-Manual-Soporte-Operativo.md` debe incluir:

- como buscar por `operationId`;
- como buscar por `idRespuestaRadicado`;
- como interpretar `ready`;
- como interpretar `pending_ocr`;
- como interpretar `unsupported`;
- como interpretar `low_quality`;
- como interpretar `failed`;
- como decidir si aplica `reintentar-fallidos`;
- como decidir si aplica `reindexar`;
- como detectar dependencia OCR/Office no disponible;
- que informacion nunca se debe copiar en tickets.

## CONTRATOS API

`05-Contratos-Api.md` debe incluir:

- endpoint;
- query params;
- response success;
- response error;
- permisos;
- ejemplos JSON;
- campos omitidos por seguridad;
- limites.

## OBSERVABILIDAD

`08-Observabilidad.md` debe incluir:

- eventos/logs;
- campos permitidos;
- campos prohibidos;
- correlacion por `requestId`, `operationId`, `documentContextId`, `stableSourceId`;
- dashboards sugeridos;
- alertas sugeridas.

## DIAGRAMAS

Minimo:

- casos de uso: operador, soporte, auditor, frontend admin;
- secuencia: frontend -> controller -> service -> repository -> tablas;
- estados: documentos y operaciones;
- clases: controller, DTOs, service, repositories.

## PRUEBAS DOCUMENTADAS

`07-Pruebas.md` debe registrar comandos exactos:

- build;
- unit tests;
- contract tests;
- repository tests;
- DI tests si aplica;
- E2E real;
- SQL de evidencia.

## CRITERIOS DE ACEPTACION

- Documentacion completa creada.
- Frontend sabe que consumir y que no mostrar.
- Soporte tiene manual operativo.
- Contratos incluyen ejemplos.
- Riesgos y limites documentados.
- Se actualiza documentacion transversal existente.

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
