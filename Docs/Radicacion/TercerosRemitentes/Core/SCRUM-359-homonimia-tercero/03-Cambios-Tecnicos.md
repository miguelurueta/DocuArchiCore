# Cambios Tecnicos

## Tabla General De Cambios

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs` | Controller existente | Exponer en Swagger el conflicto 409 de homonimia para crear y editar terceros. Mantiene delegacion completa al service. | `TerceroGuardarRequestDto`, `TerceroActualizarRequestDto`, `idRegistro`, claims/permisos existentes | `ActionResult<AppResponses<TerceroOperacionResponseDto>>` con 200, 400, 409 o errores catalogados | Contrato HTTP existente, sin logica de negocio nueva |
| MiApp.DTOs | `DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs` | DTO request/response | Agregar confirmacion explicita de homonimia y detalle semantico `Homonimia` sin romper `Duplicidad`. | `ConfirmarHomonimia`, `CodigoConfirmacionHomonimia`, `TerceroHomonimiaConfirmacionDto` | Requests backward compatible y response con `Duplicidad` + `Homonimia` | Contrato API consumible por frontend |
| MiApp.Models | `Models/Radicacion/PlantillaValidacion/TercerosDuplicidadReglasModels.cs` | Modelo interno | Incorporar `TipoRegla` para distinguir duplicidad bloqueante de homonimia revisable. | Fila de `ra_tercero_regla_duplicidad` | `TerceroReglaDuplicidad.TipoRegla` | Soporte de metadata de reglas |
| MiApp.Repository | `Repositorio/Radicador/PlantillaValidacion/TercerosDuplicidadReglasRepository.cs` | Repository existente | Leer `tipo_regla` desde configuracion real y mapearlo al modelo. | `idPlantillaValidacion`, alias, metadata validada | Reglas activas enriquecidas con `TipoRegla` | Persistencia por DapperCrudEngine + QueryOptions |
| MiApp.Services | `Service/Radicacion/PlantillaValidacion/TercerosDuplicidadValidacionService.cs` | Service de reglas | Resolver codigo funcional segun `accion` y `tipo_regla`; normalizar nombres sin sufijo juridico con secuencias `S A`, `S A S`, `E S P`. | Regla configurada, campos del request, candidatos reales | Resultado de duplicidad u homonimia con candidatos | Motor de comparacion configurable |
| MiApp.Services | `Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs` | Use case crear/editar | Orquestar validacion de homonimia: bloquear fuerte, pedir revision si falta confirmacion, permitir persistencia si confirmacion valida. | Request de crear/editar, metadata dinamica, resultado de reglas, usuario, requestId | `AppResponses<TerceroOperacionResponseDto>` con codigos catalogados | Flujo funcional end to end |
| MiApp.Services | `Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorCatalog.cs` | ErrorCatalog | Agregar codigos seguros para revision, confirmacion invalida y confirmacion exitosa. | Codigo funcional | Descriptor con HTTP status, meta status y mensajes seguros | Contrato de errores sanitizado |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests` | Tests focales | Cubrir homonimia sin confirmacion, confirmacion valida, confirmacion invalida indirecta y no bypass de duplicidad fuerte. | Mocks de servicios/repositorios y datos controlados | Tests unitarios verdes | Validacion de negocio |
| DocuArchiCore | `Tools/e2e-agent/test/scrum000TercerosHomonimiaEmpresarial.live.e2e.test.js` | E2E real | Probar candidatos reales de `destinatario_externo` con sufijo/siglas juridicas, exigir 409 sin confirmacion, confirmar uno y limpiar. | API local, DB real, metadata `idScript=794`, regla `HOMONIMIA_NOMBRE_EMPRESARIAL` | `summary.json` con detalle de fortaleza | Validacion end to end real |
| DocuArchiCore | `Docs/Radicacion/TercerosRemitentes/Core/SCRUM-357-reglas-duplicidad-terceros/README.md` | Documentacion existente | Actualizar la documentacion vigente de reglas de duplicidad para incluir la extension de homonimia de SCRUM-359. | Cambio SCRUM-359 | Trazabilidad entre capacidad base y evolucion | Cumplimiento del skill para FIX/actualizacion |

## Detalle Por Pieza

### Controller/API

Nombre: `TercerosPlantillaValidacionController`

Repo: `DocuArchi.Api`

Ubicacion dentro del repo: `Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs`

Namespace: ruta existente de controllers de radicacion.

Clase/interfaz: controller existente.

Funcion o metodo principal: acciones de crear y editar tercero.

Firma: retorna `ActionResult<AppResponses<TerceroOperacionResponseDto>>`.

Responsabilidad: mantener frontera HTTP, autorizacion y delegacion al service. El cambio solo documenta `409 Conflict` en Swagger/OpenAPI para el nuevo caso funcional de homonimia revisable.

Parametros: body `TerceroGuardarRequestDto` o `TerceroActualizarRequestDto`; route `idRegistro` en edicion; claims existentes, incluido `defaulalias`.

Retorno: `200 OK` cuando se crea/edita, `400 BadRequest` para confirmacion invalida, `409 Conflict` para revision de homonimia o duplicidad fuerte.

Errores/excepciones: se conservan los errores catalogados del servicio. El controller no expone `ex.Message` crudo.

Validaciones: permisos reales de crear/editar, alias desde claims y requestId desde `HttpContext.TraceIdentifier`.

Dependencias: `ITercerosPlantillaValidacionService`, `ITercerosPlantillaValidacionPermissionService`.

Observabilidad: requestId propagado al service.

Alcance: documentacion del contrato HTTP.

Fuera de alcance: SQL, comparadores, normalizadores o reglas de negocio dentro del controller.

Pruebas que lo cubren: `TercerosPlantillaValidacionControllerTests`, `TercerosPlantillaValidacionDependencyInjectionTests`.

### DTOs

Nombre: contratos de plantilla validacion de terceros.

Repo: `MiApp.DTOs`

Ubicacion dentro del repo: `DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs`

Namespace: `MiApp.DTOs.DTOs.Radicacion.PlantillaValidacion`.

Clase/interfaz: `TerceroGuardarRequestDto`, `TerceroActualizarRequestDto`, `TerceroOperacionResponseDto`, `TerceroHomonimiaConfirmacionDto`.

Funcion o metodo principal: contratos de entrada/salida usados por crear y editar.

Firma: propiedades publicas de DTO.

Responsabilidad: permitir confirmacion explicita sin romper payloads existentes.

Parametros: `ConfirmarHomonimia`, `CodigoConfirmacionHomonimia`, objeto opcional `Homonimia` con `Confirmada`, `CodigoRegla` y `CandidatosRevisados`.

Retorno: `TerceroOperacionResponseDto.Homonimia` con detalle semanticamente separado de `Duplicidad`.

Errores/excepciones: no aplica; los DTOs no ejecutan logica.

Validaciones: model binding mantiene valores por defecto cuando el frontend no envia confirmacion.

Dependencias: tipos de duplicidad existentes.

Observabilidad: no aplica.

Alcance: contrato publico backward compatible.

Fuera de alcance: no se agregan nombres fisicos de tabla/campo ni SQL al contrato.

Pruebas que lo cubren: contract/controller tests y E2E real.

### Modelos Internos

Nombre: `TerceroReglaDuplicidad`

Repo: `MiApp.Models`

Ubicacion dentro del repo: `Models/Radicacion/PlantillaValidacion/TercerosDuplicidadReglasModels.cs`

Namespace: `MiApp.Models.Models.Radicacion.PlantillaValidacion`.

Clase/interfaz: modelo de regla de duplicidad.

Funcion o metodo principal: transportar configuracion de regla desde repository hacia services.

Firma: propiedad nueva `TipoRegla`.

Responsabilidad: habilitar que services diferencien `HOMONIMIA` de reglas bloqueantes.

Parametros: valor `tipo_regla` leido desde `ra_tercero_regla_duplicidad`.

Retorno: modelo interno enriquecido.

Errores/excepciones: no aplica.

Validaciones: si `TipoRegla` no viene, el service conserva comportamiento de duplicidad existente segun `Accion`.

Dependencias: repository de reglas.

Observabilidad: no aplica.

Alcance: metadata interna.

Fuera de alcance: persistencia nueva o cambio de esquema obligatorio.

Pruebas que lo cubren: `TercerosDuplicidadValidacionServiceTests`.

### Repository

Nombre: `TercerosDuplicidadReglasRepository.ObtenerReglasActivasAsync`

Repo: `MiApp.Repository`

Ubicacion dentro del repo: `Repositorio/Radicador/PlantillaValidacion/TercerosDuplicidadReglasRepository.cs`

Namespace: repository existente de radicacion/plantilla validacion.

Clase/interfaz: `TercerosDuplicidadReglasRepository`, `ITercerosDuplicidadReglasRepository`.

Funcion o metodo principal: `ObtenerReglasActivasAsync`.

Firma: metodo asincrono existente que retorna reglas activas por plantilla.

Responsabilidad: seleccionar y mapear `tipo_regla AS TipoRegla` junto con campos de regla.

Parametros: identificador de plantilla validado por el service.

Retorno: coleccion de `TerceroReglaDuplicidad`.

Errores/excepciones: errores de infraestructura se manejan por el patron existente del modulo.

Validaciones: identificadores de tabla/campo no vienen del frontend; salen de metadata validada.

Dependencias: `DapperCrudEngine`, `QueryOptions`, conexion por alias.

Observabilidad: logs existentes de repository; no registrar SQL sensible.

Alcance: lectura de metadata de regla.

Fuera de alcance: decidir si una regla bloquea o requiere confirmacion.

Pruebas que lo cubren: tests focales de service y E2E real que valida regla activa.

### Service De Duplicidad

Nombre: `TercerosDuplicidadValidacionService.EvaluarAsync`

Repo: `MiApp.Services`

Ubicacion dentro del repo: `Service/Radicacion/PlantillaValidacion/TercerosDuplicidadValidacionService.cs`

Namespace: service existente de radicacion/plantilla validacion.

Clase/interfaz: `TercerosDuplicidadValidacionService`, `ITercerosDuplicidadValidacionService`.

Funcion o metodo principal: `EvaluarAsync`.

Firma: metodo asincrono existente de evaluacion de reglas configurables.

Responsabilidad: evaluar reglas activas contra candidatos reales, resolver `TERCEROS_HOMONIMIA_REQUIERE_REVISION` para reglas `tipo_regla = HOMONIMIA` o `accion = PERMITIR_CON_CONFIRMACION`, y conservar bloqueo para `BLOQUEAR`.

Parametros: idPlantilla, metadata de campos, tabla validada, valores enviados, idRegistro excluido en edicion.

Retorno: resultado de duplicidad/homonimia con regla, campos normalizados y candidatos.

Errores/excepciones: errores tecnicos se propagan al use case para respuesta catalogada.

Validaciones: normalizador `NOMBRE_SIN_SUFIJO_JURIDICO` remueve sufijos tokenizados como `S A`, `S A S`, `E S P`, ademas de tokens `SA`, `SAS`, `LTDA`, `LTD`, `ESP`, `INC`, `CIA`, `COMPANIA`, `EMPRESA`.

Dependencias: repository de reglas y candidatos.

Observabilidad: no registra valores sensibles completos; expone datos de regla para logs del use case.

Alcance: comparacion configurable.

Fuera de alcance: persistir o confirmar registros.

Pruebas que lo cubren: `TercerosDuplicidadValidacionServiceTests` y E2E con candidatos reales.

### Use Case Crear/Editar

Nombre: `TercerosPlantillaValidacionService.CrearAsync` y `ActualizarAsync`

Repo: `MiApp.Services`

Ubicacion dentro del repo: `Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`

Namespace: service existente de radicacion/plantilla validacion.

Clase/interfaz: `TercerosPlantillaValidacionService`, `ITercerosPlantillaValidacionService`.

Funcion o metodo principal: crear y actualizar tercero dinamico.

Firma: metodos asincronos existentes que retornan `AppResponses<TerceroOperacionResponseDto>`.

Responsabilidad: validar metadata y campos, invocar duplicidad, impedir persistencia si falta revision, validar confirmacion, permitir persistencia solo cuando la homonimia confirmada corresponde a la regla detectada.

Parametros: request, alias, requestId, usuario.

Retorno: `TERCEROS_HOMONIMIA_REQUIERE_REVISION`, `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`, `TERCEROS_HOMONIMIA_CONFIRMADA`, duplicidad fuerte o success existente.

Errores/excepciones: error publico sanitizado por catalogo/factory existente; no exponer SQL, stack traces, rutas, tokens ni connection strings.

Validaciones: una confirmacion de homonimia no aplica a reglas `BLOQUEAR`; en edicion se excluye el mismo registro como candidato.

Dependencias: metadata, repository dinamico existente, `ITercerosDuplicidadValidacionService`, ErrorCatalog.

Observabilidad: eventos `terceros_homonimia_detected`, `terceros_homonimia_confirmation_invalid`, `terceros_homonimia_confirmed`.

Alcance: orquestacion de negocio.

Fuera de alcance: indice fisico normalizado o tabla dedicada de auditoria.

Pruebas que lo cubren: `TercerosPlantillaValidacionServiceTests`.

### ErrorCatalog

Nombre: `TercerosPlantillaValidacionErrorCatalog`

Repo: `MiApp.Services`

Ubicacion dentro del repo: `Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorCatalog.cs`

Namespace: errores del modulo de plantilla validacion.

Clase/interfaz: catalogo de errores existente.

Funcion o metodo principal: descriptores de errores funcionales.

Firma: constantes y descriptors existentes.

Responsabilidad: exponer codigos `TERCEROS_HOMONIMIA_REQUIERE_REVISION`, `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`, `TERCEROS_HOMONIMIA_CONFIRMADA`.

Parametros: codigo funcional.

Retorno: descriptor con HTTP status recomendado y mensaje seguro.

Errores/excepciones: no aplica.

Validaciones: codigos unicos y mensajes aptos para UI.

Dependencias: factory/constructor de respuestas del modulo.

Observabilidad: code y metaStatus quedan disponibles para logs.

Alcance: contrato de error.

Fuera de alcance: traducciones dinamicas.

Pruebas que lo cubren: tests focales de service/controller.

## Persistencia

No se agrega una tabla nueva en esta fase. El cambio reutiliza:

- `ra_tercero_regla_duplicidad`
- `ra_tercero_regla_duplicidad_campo`
- metadata de `plantilla_validacion`
- metadata de `campos_plantilla_validacion`
- tabla dinamica resuelta desde la plantilla, por ejemplo `destinatario_externo` en la E2E

La regla `HOMONIMIA_NOMBRE_EMPRESARIAL` se configura por metadata y no almacena nombres concretos como `EMSA`, `TAX META` o `PROVENTO`.

## Composicion

No se agregan registros DI nuevos. Se reutilizan los servicios y repositorios ya registrados por la extension modular de terceros/remitentes. No hay cambios directos en `Program.cs`.

## Compatibilidad

Los payloads existentes sin campos de confirmacion siguen siendo validos. El response conserva `data.Duplicidad` para clientes actuales y agrega `data.Homonimia` para que frontend distinga revision de homonimia frente a duplicidad fuerte.
