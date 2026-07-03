# SCRUM-139 — Implementación Detallada — Configuración Upload

## Archivos

- `DocuArchi.Api/Controllers/GestorDocumental/ConfiguracionUpload/SolicitaEstructuraConfiguracionUploadController.cs`
- `MiApp.DTOs/DTOs/GestorDocumental/ConfiguracionUpload/ConfiguracionUploadResponseDto.cs`
- `MiApp.Services/Service/GestorDocumental/ConfiguracionUpload/ServiceSolicitaEstructuraConfiguracionUpload.cs`
- `MiApp.Repository/Repositorio/GestorDocumental/ConfiguracionUpload/SolicitaEstructuraConfiguracionUploadNameProcesoRepository.cs`
- `MiApp.Models/Models/GestorDocumental/ConfiguracionUpload/RaConfiguracionUploadModel.cs`

## Controller

- Ruta base: `api/gestor-documental/configuracion-upload`
- SCRUM-315 agrega `[Authorize]`.
- SCRUM-315 documenta `200` y `400` con `ProducesResponseType`.
- Validaciones:
  - Claim `defaulalias`
  - `nameProceso` no vacío
- Respuestas:
  - `BadRequest` si claim o `nameProceso` inválidos o si `service` retorna `success=false`
  - `Ok` si `success=true`
- Contrato público: `AppResponses<List<ConfiguracionUploadResponseDto>>`.

## Service

- Valida `defaultDbAlias` y `nameProceso`
- Llama repository `SolicitaEstructuraConfiguracionUploadNameProcesoAsync`
- Mapea `RaConfiguracionUploadModel` a `ConfiguracionUploadResponseDto`.
- Normaliza salida a `AppResponses<List<ConfiguracionUploadResponseDto>>`.

## Repository

- Usa `DapperCrudEngine + QueryOptions`.
- Usa `RawSelect` con aliases explícitos, no `SELECT *`.
- Filtra por `NAME_PROCESO` y usa `DefaultAlias` desde el claim `defaulalias`.

