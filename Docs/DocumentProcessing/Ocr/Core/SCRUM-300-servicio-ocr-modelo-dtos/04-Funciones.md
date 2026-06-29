# Funciones

## IOcrConfigurationResolver.ResolveAsync

- Ruta: `MiApp.Services/Service/DocumentProcessing/Ocr/Configuration/OcrConfigurationResolver.cs`
- Entrada: `ResolveOcrConfigurationRequestDto`
- Retorno: `ResolveOcrConfigurationResponseDto`
- Responsabilidad: resolver perfil OCR activo desde `ra_ocr_profile_config` y motor desde `ra_ocr_engine_config`; si no existe configuracion valida, usar fallback appsettings.
- Errores: validaciones `OCR_CONFIG_*` o `OCR_CONFIG_RESOLUTION_FAILED`.
- Observabilidad: log con `operationId`, `stableSourceId`, `profileKey`, `provider`, `usedFallback`.

## IOcrConfigurationResolver.CreatePreparedJobAsync

- Entrada: `CreateOcrJobRequestDto`, `usuario`
- Retorno: `CreateOcrJobResponseDto`
- Responsabilidad: resolver configuracion, serializar snapshot y crear `ra_ocr_job` en estado `prepared`.
- No ejecuta OCR real.

## IOcrConfigurationRepository.GetActiveProfileAsync

- Entrada: `defaultDbAlias`, `sourceKind`, `fileExtension`, `requestedProfileKey`.
- Retorno: `OcrProfileConfig?`
- Responsabilidad: consultar perfiles activos y seleccionar el compatible por fuente/extension.

## IOcrConfigurationRepository.GetActiveEngineAsync

- Entrada: `defaultDbAlias`, `engineConfigId`.
- Retorno: `OcrEngineConfig?`
- Responsabilidad: consultar motor activo asociado al perfil.

## IOcrJobRepository.CreatePreparedJobAsync

- Entrada: `OcrJob`, alias y usuario.
- Retorno: id creado.
- Responsabilidad: insertar job preparado con `selected_config_json`.

## IOcrArtifactRepository.CreateArtifactAsync

- Entrada: `OcrArtifact`, alias y usuario.
- Retorno: id creado.
- Responsabilidad: dejar lista la persistencia de artefactos para prompts posteriores.
