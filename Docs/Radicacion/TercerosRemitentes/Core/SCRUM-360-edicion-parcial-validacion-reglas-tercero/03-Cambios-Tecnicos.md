# Cambios Tecnicos

## Tabla General

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Services | `Service/Radicacion/PlantillaValidacion/` | `TercerosPlantillaValidacionService` | Orquestar edicion, cargar valores actuales y calcular campos modificados | idRegistro, idScript, campos del request | valores efectivos y campos modificados | Requerido |
| MiApp.Services | `Service/Radicacion/PlantillaValidacion/` | `TercerosDuplicidadValidacionService` | Filtrar reglas de edicion por campos participantes modificados | reglas, camposModificados, valoresEfectivos | evaluacion de duplicidad/homonimia | Requerido |
| MiApp.Repository | `Repositorio/Radicador/PlantillaValidacion/` | Repository existente o nuevo metodo | Cargar registro actual validando metadata | plantilla, tabla validada, idRegistro | valores actuales | Si aplica |
| MiApp.DTOs | `DTOs/Radicacion/PlantillaValidacion/` | DTO de edicion existente | Mantener contrato compatible para payload parcial o completo | idScript, idRegistro, campos, homonimia si aplica | request compatible | Sin cambio esperado |
| DocuArchi.Api | `Controllers/Radicacion/PlantillaRadicado/` | Controller existente | Mantener frontera HTTP sin logica de reglas | request editar | `AppResponses<T>` | Sin cambio esperado |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/` | Tests | Cubrir edicion parcial y filtrado de reglas | casos focales | PASS/FAIL | Requerido |

## Flujo Tecnico

1. `ActualizarAsync` recibe request de edicion.
2. Carga metadata y registro actual.
3. Fusiona valores actuales con campos enviados.
4. Compara valores actuales vs efectivos.
5. Produce `camposModificados`.
6. Invoca motor de reglas con contexto de edicion.
7. El motor omite reglas sin interseccion con campos modificados.
8. Las reglas aplicables se evaluan con valores efectivos.
9. Si no hay bloqueos ni homonimia pendiente, persiste la edicion.

## Restricciones

- No SQL ni repository directo desde controller.
- No hardcodear tabla, campo ni empresa.
- No confiar en frontend para saber que cambio.
- Usar `DapperCrudEngine` y `QueryOptions` si se agrega persistencia.
