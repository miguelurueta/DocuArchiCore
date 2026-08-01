# SCRUM-359 - Homonimia tercero

## Ficha Tecnica

| Campo | Valor |
|---|---|
| SCRUM | SCRUM-359 |
| Modulo | Radicacion / TercerosRemitentes |
| Objetivo | Homonimia empresarial revisable para crear y editar terceros/remitentes dinamicos. |
| Tipo de cambio | Actualizacion de API/proceso end to end sobre capacidad existente de reglas de duplicidad. |
| Documentacion existente actualizada | `Docs/Radicacion/TercerosRemitentes/Core/SCRUM-357-reglas-duplicidad-terceros/README.md` y diagrama de secuencia. |
| Documentacion puntual del cambio | `Docs/Radicacion/TercerosRemitentes/Core/SCRUM-359-homonimia-tercero/` |

## Objetivo

Implementar soporte backend para homonimia empresarial revisable en terceros/remitentes dinamicos.

## Alcance

- La regla se evalua desde configuracion de duplicidad existente.
- No se hardcodean nombres empresariales, tablas ni campos fisicos.
- Las reglas `BLOQUEAR` siguen bloqueando siempre.
- Las reglas `HOMONIMIA` o `PERMITIR_CON_CONFIRMACION` requieren revision.
- El usuario puede confirmar y persistir solo cuando el codigo confirmado coincide con la regla detectada.

## Repos Impactados

| Repo | Alcance |
|---|---|
| DocuArchi.Api | Swagger 409 para crear/editar tercero. |
| MiApp.DTOs | Campos de confirmacion y respuesta `Homonimia`. |
| MiApp.Models | `TipoRegla` en modelo de regla de duplicidad. |
| MiApp.Repository | Lectura de `tipo_regla`. |
| MiApp.Services | Evaluacion, codigos de error y confirmacion de homonimia. |
| DocuArchiCore | Tests, OpenSpec y documentacion. |

## Rutas De Codigo Modificadas

| Repo | Ruta |
|---|---|
| DocuArchi.Api | `Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs` |
| MiApp.DTOs | `DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs` |
| MiApp.Models | `Models/Radicacion/PlantillaValidacion/TercerosDuplicidadReglasModels.cs` |
| MiApp.Repository | `Repositorio/Radicador/PlantillaValidacion/TercerosDuplicidadReglasRepository.cs` |
| MiApp.Services | `Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs` |
| MiApp.Services | `Service/Radicacion/PlantillaValidacion/TercerosDuplicidadValidacionService.cs` |
| MiApp.Services | `Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorCatalog.cs` |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/TercerosPlantillaValidacionServiceTests.cs` |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/TercerosDuplicidadValidacionServiceTests.cs` |
| DocuArchiCore | `Tools/e2e-agent/test/scrum000TercerosHomonimiaEmpresarial.live.e2e.test.js` |

## Contratos Afectados

- `TerceroGuardarRequestDto`
- `TerceroActualizarRequestDto`
- `TerceroOperacionResponseDto`
- `TerceroHomonimiaConfirmacionDto`
- `POST api/PlantillaRadicado/terceros`
- `PUT api/PlantillaRadicado/terceros/{idRegistro:int}`
- `AppResponses<TerceroOperacionResponseDto>` con 409 de homonimia.

## Funciones Agregadas O Modificadas

- `TercerosPlantillaValidacionService.CrearAsync`
- `TercerosPlantillaValidacionService.ActualizarAsync`
- `TercerosPlantillaValidacionService.EvaluarDuplicidadAsync`
- `TercerosDuplicidadValidacionService.EvaluarAsync`
- normalizador interno de `NOMBRE_SIN_SUFIJO_JURIDICO`
- `TercerosDuplicidadReglasRepository.ObtenerReglasActivasAsync`
- `TercerosPlantillaValidacionErrorCatalog`

## Servicios Agregados O Modificados

No se agrega un servicio nuevo. Se modifican servicios existentes de terceros/remitentes y duplicidad configurable.

## Repositorios Agregados O Modificados

No se agrega repository nuevo. Se modifica `TercerosDuplicidadReglasRepository` para leer `tipo_regla`.

## Modelos/DTOs Afectados

- `TerceroReglaDuplicidad.TipoRegla`
- campos de confirmacion en requests de crear/editar
- `TerceroOperacionResponseDto.Homonimia`
- `TerceroHomonimiaConfirmacionDto`

## DI Afectado

No se agregan registros DI nuevos. Se conserva extension method modular existente del modulo.

## Flujo Funcional

1. Usuario intenta crear/editar tercero.
2. Backend valida metadata y campos.
3. Motor evalua reglas configurables.
4. Duplicidad fuerte bloquea siempre.
5. Homonimia empresarial retorna revision con candidatos.
6. Usuario confirma tras revisar.
7. Backend valida codigo de regla/candidatos y persiste.

## Actualizacion Relacionada SCRUM-360

En edicion, la homonimia empresarial solo debe evaluarse si cambia un campo participante de la regla, por ejemplo el campo nombre empresarial. Editar un campo no participante como correo electronico no debe retornar `TERCEROS_HOMONIMIA_REQUIERE_REVISION`.

Documentacion puntual: `Docs/Radicacion/TercerosRemitentes/Core/SCRUM-360-edicion-parcial-validacion-reglas-tercero/`.

## Validaciones

- Metadata dinamica activa.
- Regla activa por plantilla.
- Campo nombre resuelto desde metadata.
- Normalizacion empresarial sin sufijo juridico.
- Confirmacion ligada a la regla detectada.
- Duplicidad fuerte no bypassable.

## Pruebas Ejecutadas

- Build backend `dotnet build`.
- Tests focales de service.
- Tests de controller/DI.
- E2E real con candidatos de `destinatario_externo` que ya contienen sufijo/siglas juridicas.

## Pruebas No Ejecutadas Y Motivo

No se agrego una E2E especifica de edicion confirmada en esta fase; queda cubierta parcialmente por tests focales y por el flujo comun de evaluacion. Riesgo residual documentado en `09-Riesgos-Y-Compatibilidad.md`.

## Riesgo Principal

La concurrencia sigue dependiendo de la persistencia dinamica existente. No se agrega indice fisico normalizado en esta fase.
