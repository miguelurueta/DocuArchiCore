# Prompt 04 - Extraccion documental para contexto de solicitud

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en procesamiento documental, extraccion de texto, seguridad de archivos y rendimiento.

## CONTEXTO

Los documentos fisicos deben ser leidos por un servicio .NET/worker deterministico, no por un agente de IA. La IA debe consumir texto ya extraido, fragmentado, sanitizado y persistido.

## OBJETIVO

Implementar extraccion documental controlada para `ra_contex_solic_document_index`:

- resolver documento.
- validar tipo y tamano.
- extraer texto con parsers/librerias existentes.
- fragmentar.
- calcular hash.
- guardar resumen/fragmentos.
- marcar estado `ready`, `partial`, `failed` o `unsupported`.

La extraccion debe producir evidencia consumible por IA mediante `stableSourceId` y `fragmentId`, no mediante URLs temporales, rutas fisicas ni contenido completo sin limites.

## RESTRICCIONES CRITICAS

- No usar agente IA para abrir archivos fisicos.
- No OCR en esta fase salvo decision explicita.
- No leer archivos gigantes sin limite.
- No bloquear API online.
- No guardar bytes.
- No guardar paths fisicos.
- No guardar URLs temporales.
- No exponer rutas internas ni tokens de visualizacion en contratos publicos.
- No loguear texto completo.
- No agregar dependencias pesadas sin aprobacion.

## RESOLUCION DOCUMENTAL

`VisualizacionDocumentoService` no es contrato de extraccion para IA. Puede servir como referencia arquitectonica para entender resolucion documental existente, pero AgentContext debe usar una abstraccion interna, por ejemplo `DocumentContextResolver` o `DocumentExtractionLocator`, que reutilice piezas existentes de ubicacion/rutas sin devolverlas al agente.

La abstraccion interna puede apoyarse en servicios existentes como repositorios de ubicacion, storage route, politicas legacy de carpetas y resolucion de path, pero sus salidas persistidas/publicas deben limitarse a:

- metadata documental segura.
- `stableSourceId`.
- `contentHash`.
- estado de extraccion.
- resumen sanitizado.
- fragmentos sanitizados y limitados.

## ESTRUCTURA AFECTADA

Rutas canonicas enterprise:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `Tools/e2e-agent/`

Para este cambio:

- `<Dominio>`: `GestionCorrespondencia`
- `<Componente>`: `GestionSolicitud/AgentContext`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Services:

- `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/DocumentExtraction/ISolicitudDocumentalExtractionService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/DocumentExtraction/SolicitudDocumentalExtractionService.cs`

## REPOSITORIOS

- Usar `ra_contex_solic_document_index`.
- Usar `ra_contex_solic_document_fragment`.
- Usar `ra_contex_solic_document_event`.
- Usar `IDapperCrudEngine`, `DapperCrudEngine` y `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.

## FLUJO OFICIAL

```text
SolicitudDocumentalExtractionService
  -> toma documento pending
  -> resuelve ubicacion mediante servicios existentes
  -> valida extension/tamano
  -> extrae texto con parser deterministico
  -> fragmenta y sanitiza
  -> calcula fragmentId por cada fragmento
  -> calcula contentHash
  -> persiste fragmentos
  -> actualiza extractionStatus
  -> registra evento
```

Si se crea API administrativa, debe usar `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, no SQL, no acceso directo a repositorios y delegar a service/use case.

Errores:

- Usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Todo error funcional debe incluir `requestId`, `Code` y `UserMessage`.

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `requestId` o `correlationId`.
- `usuarioId` si aplica.
- `stableSourceId`.
- `idDocumento`.
- `gabinete`.
- `extension`.
- `extractionStatus`.
- `fragmentCount`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear tokens, passwords, connection strings, contenido documental, SQL sensible, bytes, paths fisicos ni texto extraido completo.

## PRUEBAS OBLIGATORIAS

Unit tests:

- documento inexistente -> `failed`.
- extension no soportada -> `unsupported`.
- texto grande -> fragmenta y limita.
- hash igual -> no reprocesa.
- error de parser -> evento y `failed`.
- no guarda bytes ni paths fisicos.

Pruebas de impacto:

- ejecutar `dotnet build`.
- ejecutar unit tests.
- ejecutar prueba focal de extraccion.

## E2E

En `Tools/e2e-agent/`:

- documento TXT simulado.
- extraccion exitosa.
- documento no soportado.
- validacion de fragmentos.
- validacion de seguridad.

## DOCUMENTACION TECNICA OBLIGATORIA

Crear/actualizar:

- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/01-Resumen.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/02-Cambios-Tecnicos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Pruebas.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Contratos-Api.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/06-Documento-Tecnico-Frontend.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/01-Casos-De-Uso.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/02-Secuencia.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/03-Estados.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/04-Clases.md`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitud/Extraccion-Documental-Contexto-Solicitud.md`

Debe incluir funciones, parametros, retorno, errores, formatos soportados, limites y seguridad.

## CRITERIOS DE ACEPTACION

- La extraccion es deterministica y no usa agente IA para leer archivos.
- No bloquea API online.
- Persiste resumen/fragmentos sanitizados.
- No guarda bytes ni paths fisicos.
- Registra estados y eventos.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

- Archivos creados/modificados.
- Formatos soportados.
- Resultado de pruebas.
- Riesgos residuales.
