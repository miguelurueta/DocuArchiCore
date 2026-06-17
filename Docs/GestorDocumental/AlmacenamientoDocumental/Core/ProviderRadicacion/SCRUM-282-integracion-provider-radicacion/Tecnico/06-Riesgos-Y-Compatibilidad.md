# Riesgos y compatibilidad

## Riesgos mitigados

- **Ejecucion dentro de transaccion:** mitigado al ubicar la resolucion antes de `_orchestrator.ExecuteAsync(context)`.
- **Constructor DI incorrecto:** mitigado con overload explicito y test `ServiceProvider_ShouldInjectCabinetIndexResolutionPoint_WhenRegistered`.
- **Regresion legacy:** mitigado al no invocar resolution point cuando no hay seed ni campos de indexacion.
- **Drift API:** no hay cambios en controllers, endpoints, Swagger ni DTOs publicos.
- **Campos tecnicos ocultos:** mitigado al validar metadata completa de gabinete. `VISIBLE` queda como regla de UI, no como regla de existencia del campo.

## Riesgos residuales

- La E2E local persistio correctamente en gabinete `CONTABIL` usando provider `RADICACION`; para gabinete `RADICACION` puro sigue dependiendo de que el ambiente tenga opciones `system1` y metadata configuradas.
- La integracion real con fuentes RADICACION depende de que el ambiente productivo tenga policy/provider configurados como en la cobertura de Cabinet Index Providers.

## Compatibilidad

Los constructores existentes de `AlmacenarDocumentoUseCase` siguen disponibles. Los consumidores manuales que no registren `ICabinetIndexResolutionPoint` mantienen el comportamiento anterior.
