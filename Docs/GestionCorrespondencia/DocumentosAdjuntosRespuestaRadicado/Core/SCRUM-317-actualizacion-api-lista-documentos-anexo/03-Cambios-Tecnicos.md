# Cambios tecnicos

## Tabla general

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `DocuArchi.Api` | `Controllers/GestionCorrespondencia/GestionRespuesta/DocumentosAdjuntosRespuestaController.cs` | Controller canonico | Expone lista paginada de anexos por respuesta radicada. | `idRespuestaRadicado`, query params, claims `defaulalias` y `usuarioid`. | `AppResponses<DocumentoAdjuntoRespuestaRadicadoListDto>` | API REST nueva. |
| `DocuArchi.Api` | `Controllers/GestionCorrespondencia/GestionRespuesta/SolicitaDocumentosAdjuntosRespuestaRadicadoController.cs` | Controller legacy | Conserva contrato historico y agrega validacion de `usuarioid`. | Query `idRespuestaRadicado`, claims. | `AppResponses<List<DocumentoAdjuntoRespuestaRadicadoDto>>` | Compatibilidad. |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection/GestionCorrespondenciaRespuestaServiceCollectionExtensions.cs` | DI | Registra service y repository del componente. | `IServiceCollection`, `IConfiguration`. | Servicios registrados. | Composicion modular. |
| `MiApp.DTOs` | `DTOs/GestionCorrespondencia/GestionRespuesta/Core/DocumentoAdjuntoRespuestaRadicadoDto.cs` | DTOs | Define request normalizado, lista paginada e item canonico. | Parametros de paginacion y orden. | DTOs serializables. | Contratos publicos. |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/Core/ServiceSolicitaDocumentosAdjuntosRespuestaRadicado.cs` | Service | Normaliza query, valida acceso y conserva overload legacy. | `idRespuestaRadicado`, `usuarioId`, `defaultDbAlias`, query. | `AppResponses` canonico o legacy. | Orquestacion y reglas de aplicacion. |
| `MiApp.Repository` | `Repositorio/GestionCorrespondencia/GestionRespuesta/Core/SolicitaDocumentosAdjuntosRespuestaRadicadoRepository.cs` | Repository | Consulta `ra_anexos_respuesta` con filtro, paginacion, orden y count opcional. | `QueryOptions`, alias, id respuesta. | Filas de anexos y total. | Persistencia con `DapperCrudEngine`. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/` | Tests | Cubre controller, service, repository y contrato. | Casos focales. | Tests passed. | Validacion automatizada. |
| `DocuArchiCore` | `Tools/e2e-agent/reports/...060701Z...` | E2E | Valida API real con login y datos reales. | `idRespuestaRadicado=552`. | HTTP 200, contrato valido. | Evidencia end to end. |

## Controller canonico

Nombre: `DocumentosAdjuntosRespuestaController.Get`  
Repo: `DocuArchi.Api`  
Ubicacion: `Controllers/GestionCorrespondencia/GestionRespuesta/DocumentosAdjuntosRespuestaController.cs`  
Responsabilidad: atender `GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/documentos-adjuntos`, validar claims y delegar al service.  
Parametros: `idRespuestaRadicado`, `page`, `pageSize`, `sortField`, `sortDir`, `includeTotal`.  
Retorno: `200` con `AppResponses<DocumentoAdjuntoRespuestaRadicadoListDto>`, `400` por validacion, `403` por acceso denegado.  
Validaciones: `defaulalias`, `usuarioid` numerico, `idRespuestaRadicado > 0`.  
Dependencias: `IServiceSolicitaDocumentosAdjuntosRespuestaRadicado`, `IClaimValidationService`, `ILogger`.  
Observabilidad: log de inicio con id, usuario, alias y paginacion.

## Service

Nombre: `ServiceSolicitaDocumentosAdjuntosRespuestaRadicado`  
Repo: `MiApp.Services`  
Responsabilidad: mantener compatibilidad legacy y ejecutar la consulta canonica con reglas de normalizacion.  
Reglas: `page <= 0` a `1`, `pageSize <= 0` a `25`, `pageSize > 100` a `100`, `sortDir` invalido a `DESC`, `sortField` invalido a `idAnexoRespuesta`.  
Errores: retorna `AppResponses` con `meta.Status` controlado para validacion, forbidden y errores de repositorio.  
Pruebas: `ServiceSolicitaDocumentosAdjuntosRespuestaRadicadoTests`.

## Repository

Nombre: `SolicitaDocumentosAdjuntosRespuestaRadicadoRepository`  
Repo: `MiApp.Repository`  
Tabla principal: `ra_anexos_respuesta`.  
Tabla de validacion: `ra_respuesta_radicado`.  
Columnas relevantes: `id_anexo_respuesta`, `ra_respuesta_radicado_ID_RESPUESTA_RADICADO`, `id_imagen_gabinete`, `nombre_gabinete`, `nombre_archivo`.  
Filtro obligatorio: `ra_respuesta_radicado_ID_RESPUESTA_RADICADO = idRespuestaRadicado`.  
Mecanismo: `DapperCrudEngine` + `QueryOptions`.  
Paginacion: `Limit` y `Offset`.  
Orden permitido: `idAnexoRespuesta`, `idImagen`, `nombreArchivo`, `gabinete`.  
Count: opcional cuando `includeTotal=true`.

## Composicion DI

Nombre: `AddGestionCorrespondenciaRespuesta`  
Repo: `DocuArchi.Api`  
Responsabilidad: centralizar registro del service y repository.  
Lifetime: `Scoped`.  
Regla cumplida: `Program.cs` solo invoca extension modular y no registra piezas internas del componente una a una.
