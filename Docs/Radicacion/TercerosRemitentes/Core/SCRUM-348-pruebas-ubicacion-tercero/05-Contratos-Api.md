# Contratos API

## AppResponses<TerceroFormularioResponseDto>

SCRUM-348 verifica por serializacion que el contrato mantiene:

- `ubicacion`
- `habilitada`
- `camposRequeridos`
- `campos`
- `nombreCampoLegacy`
- `nombreCanonico`
- `etiqueta`
- `control`
- `valorActual`
- `idValorActual`
- `opciones`
- `dependencia`

## Compatibilidad Legacy Permitida

`Departemento` solo se permite como valor de `nombreCampoLegacy` o dato historico recibido desde la plantilla dinamica. La etiqueta publica debe mantenerse como `Departamento`.

## Deuda Bloqueada En DTOs

Los DTOs modernos no deben exponer:

- `Class_config_general_service_drowlist`
- `ilist_row_drowlist`
- `drow_name_controls_destino`
- `campo_tip`
- clases/metodos modernos con `Departemento`

## Endpoints Validados

| Metodo | Ruta | Response |
|---|---|---|
| GET | `api/PlantillaRadicado/terceros/ubicacion/paises?idScript={idScript}` | `AppResponses<List<TerceroCampoOpcionDto>>` |
| GET | `api/PlantillaRadicado/terceros/ubicacion/departamentos?idScript={idScript}&idPais={idPais}` | `AppResponses<List<TerceroCampoOpcionDto>>` |
| GET | `api/PlantillaRadicado/terceros/ubicacion/municipios?idScript={idScript}&idDepartamento={idDepartamento}` | `AppResponses<List<TerceroCampoOpcionDto>>` |

## Autenticacion Y Autorizacion

- Autenticacion: JWT Bearer obligatoria por `[Authorize]`.
- Claim requerido: `defaulalias`.
- Permisos: se reutiliza la validacion de terceros existente en backend; frontend no decide autorizacion final.

## Codigos HTTP

- `200 OK`: listas y metadata correctas.
- `400 BadRequest`: parametros invalidos, claim faltante o ubicacion deshabilitada.
- `500 InternalServerError`: error tecnico sanitizado por factory.

## Codigos Funcionales

- `TERCEROS_UBICACION_VALIDATION`
- `TERCEROS_UBICACION_CLAIM_REQUIRED`
- `TERCEROS_UBICACION_DISABLED`
- `TERCEROS_UBICACION_CAMPO_NO_CONFIGURADO`
- `TERCEROS_UBICACION_REPOSITORY_ERROR`
- `TERCEROS_UBICACION_UNEXPECTED`

## Sanitizacion

Los errores tecnicos deben pasar por `TercerosPlantillaValidacionErrorResponseFactory`, que elimina SQL, rutas, stack traces y secretos antes de exponer `message`.
