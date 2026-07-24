# Observabilidad

SCRUM-348 no modifica logging ni telemetria productiva. Las pruebas agregadas verifican que las respuestas de error mantienen `requestId` por medio de `meta.RequestId`.

## Campos Validados En Pruebas

- `meta.Status`
- `meta.RequestId`
- codigos funcionales `TERCEROS_UBICACION_*`
- fase/stage funcional: `ubicacion`, `pais`, `departamento`, `municipio`, `claims`, `repository`.

## Riesgo Cubierto

Las validaciones de error impiden que los casos de request invalido queden como excepciones sin control. El patron vigente sigue en:

- `MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorCatalog.cs`
- `MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorResponseFactory.cs`
