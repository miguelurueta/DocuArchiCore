# SCRUM-139 — Arquitectura — Configuración Upload

## Descripción

Endpoint para consultar `ra_config_upload_gestion` filtrando únicamente por `NAME_PROCESO`.

## Flujo

Controller → Service → Repository → `IDapperCrudEngine` (`QueryOptions`)

## Decisiones

- Validación de claim `defaulalias` vía `IClaimValidationService`.
- `nameProceso` requerido (querystring).
- Repository filtra solo por `NAME_PROCESO`.
- SCRUM-315 moderniza el contrato público: el controller ya no expone `RaConfiguracionUploadModel`, sino `ConfiguracionUploadResponseDto`.
- SCRUM-315 exige `[Authorize]`, `ProducesResponseType`, logs estructurados con `TraceIdentifier` y validación `string.IsNullOrWhiteSpace` para `defaulalias`.
- La consulta de persistencia debe proyectar columnas con aliases explícitos para evitar propiedades en `null`:
  `ID_CONFIG_UPLOAD_GESTION AS IdConfigUploadGestion`,
  `EXTENSION_UPLOAD AS ExtensionUpload`,
  `LENG_UPLOAD AS LengUpload`,
  `NAME_PROCESO AS NameProceso`,
  `ESTADO_PROCESO AS EstadoProceso`.

## SOLID / Deuda técnica

- Single Responsibility: controller valida y delega; service orquesta; repository consulta.
- Deuda residual: la documentación histórica mantiene la carpeta `CofiguracionUpload` por compatibilidad con SCRUM-139; SCRUM-315 agrega documentación formal nueva en `Docs/GestorDocumental/ConfiguracionUpload/Core/SCRUM-315-modernizacion-configuracion-upload-api/`.

