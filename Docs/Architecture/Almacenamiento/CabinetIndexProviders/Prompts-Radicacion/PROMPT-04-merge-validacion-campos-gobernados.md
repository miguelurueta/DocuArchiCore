# PROMPT-04 - Merge, campos gobernados y validacion

## Rol

Actua como ingeniero senior .NET. Ajusta el merge entre request seed y provider para soportar reglas especiales de RADICACION sin romper otros providers.

## Contexto

La regla general de arquitectura dice que el provider prevalece para campos que gobierna. RADICACION introduce una excepcion explicita:

```text
IdTipoDocumento y NombreTipoDocumento son frontend-owned.
El provider puede completar TRD heredable, pero no debe pisar tipo documental del frontend.
```

## Tarea

1. Revisar `CabinetIndexMergeService` o componente equivalente.
2. Agregar soporte para propiedad de campos por provider/politica:
   - `FrontendOwned`
   - `ProviderOwned`
   - `ProviderOwnedWhenSourceExists`
   - `SeedFallback`
3. Configurar RADICACION con:
   - frontend-owned: `ID_TIPODOCUMENTO`, `TIPODOCUMENTO`, `NombreTipoDocumento` o nombres fisicos equivalentes.
   - provider-owned condicional: area, serie, subserie y nombres asociados.
4. Asegurar que la validacion final ocurra contra `EffectiveCamposIndexacion`.
5. Si el provider intenta devolver tipo documental distinto, el merge debe:
   - conservar valor frontend;
   - registrar warning tecnico;
   - no fallar, salvo que la politica explicita indique conflicto critico.

## Restricciones

- No hardcodear reglas de RADICACION dentro del orchestrator.
- No crear ramas especiales por controller.
- Mantener el comportamiento general de provider-wins para otros providers.

## Criterios de aceptacion

- RADICACION respeta tipo documental frontend-owned.
- Otros providers conservan precedencia normal si su politica lo define.
- Los campos finales quedan en `StorageContext.EffectiveCamposIndexacion`.
- Campos obligatorios vacios fallan despues del merge, no antes.

