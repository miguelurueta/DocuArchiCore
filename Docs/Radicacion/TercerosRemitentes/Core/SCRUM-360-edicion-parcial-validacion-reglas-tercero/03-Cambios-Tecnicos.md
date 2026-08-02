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

## Bug Confirmado

Evidencia real:

- Endpoint: `PUT /api/PlantillaRadicado/terceros/7`
- Tabla: `destinatario_externo`
- PK: `id_dest_ext`
- Campo nombre: `Nombre_Remitente`
- Campo identificacion: `IDENTIFICACION`
- Valor persistido: `IDENTIFICACION=8920022106`
- Valor enviado: `IDENTIFICACION=8920022106`
- Resultado real: `409 TERCEROS_DUPLICIDAD_DETECTADA`

El comportamiento esperado es no evaluar la regla de identificacion cuando el valor efectivo es igual al valor persistido del mismo registro.

Fallas adicionales confirmadas por matriz E2E:

- Payload parcial `Municipio` solamente: `400 TERCEROS_EDITAR_REQUIRED_FIELD` por `Nombre_Remitente`.
- Payload parcial `CORREO_ELECTRONICO` solamente: `400 TERCEROS_EDITAR_REQUIRED_FIELD`.
- Payload completo sin cambios reales en campos de regla: `409 TERCEROS_DUPLICIDAD_DETECTADA`.
- Edicion parcial de `IDENTIFICACION` y `Nombre_Remitente` no llega a evaluar su regla esperada porque primero falla por obligatorios omitidos.

## Correccion Tecnica Obligatoria

`TercerosPlantillaValidacionService.ActualizarAsync` debe:

1. Cargar el registro actual antes de llamar al motor de reglas.
2. Construir `valoresEfectivos` con `actual + payload` antes de validar campos requeridos.
3. Validar campos requeridos sobre `valoresEfectivos`, no solo sobre campos enviados.
4. Calcular `camposModificados` con comparacion normalizada.
5. Pasar al motor `modoOperacion=EDICION`, `idRegistro`, `valoresActuales`, `valoresEfectivos` y `camposModificados`.
6. Persistir solo los campos realmente modificados; los campos equivalentes enviados en payload completo no deben llegar al repositorio de update.

`TercerosDuplicidadValidacionService` debe:

1. Saltar toda regla de edicion sin interseccion con `camposModificados`.
2. Evaluar reglas compuestas con `valoresEfectivos`.
3. Excluir siempre el registro actual de candidatos.

## Restricciones

- No SQL ni repository directo desde controller.
- No hardcodear tabla, campo ni empresa.
- No confiar en frontend para saber que cambio.
- Usar `DapperCrudEngine` y `QueryOptions` si se agrega persistencia.
