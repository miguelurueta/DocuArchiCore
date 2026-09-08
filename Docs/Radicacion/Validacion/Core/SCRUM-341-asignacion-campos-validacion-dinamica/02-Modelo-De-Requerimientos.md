# Modelo De Requerimientos

## Objetivo Funcional

Permitir que el formulario de radicacion reciba valores destino calculados desde un registro seleccionado en una plantilla de validacion dinamica, sin mezclar esta asignacion con los endpoints de autocomplete.

## Actores

| Actor | Responsabilidad |
|---|---|
| Usuario radicacion | Selecciona un registro en el campo origen con script activo. |
| Frontend React | Carga plantilla, inactiva destinos dinamicos y aplica valores retornados. |
| API Radicacion | Valida claims/request y delega al caso de uso. |
| Service validacion dinamica | Orquesta script, relacion, fuente, destino y normalizacion. |
| MySQL | Persiste scripts, relaciones, plantillas de validacion y detalle de plantilla de radicacion. |

## Precondiciones

- El usuario esta autenticado con JWT.
- El token contiene claim `defaulalias`.
- Existe un script activo en `ra_script_actividades`.
- Existe relacion fuente/destino en `rel_campos_val_radic`.
- Existe fila fuente en la plantilla de validacion.
- El campo destino existe en `detalle_plantilla_radicado`.

## Postcondiciones

- La API retorna `AppResponses<AsignacionCamposValidacionDinamicaResponseDto>`.
- Cada destino retornado trae `soloLectura=true`.
- Cada destino retornado trae `origen=VALIDACION_DINAMICA`.
- React puede inactivar los destinos desde `listaPlantilla`.
- No se modifica informacion en base de datos.

## Reglas De Negocio

- `IdScript` debe ser mayor que cero.
- `CampoRadicacion` es obligatorio.
- `IdPlantillaRadicacion` debe ser mayor que cero.
- `IdRegistroValidacion` es obligatorio y debe identificar la fila fuente.
- `defaulalias` debe venir de claims.
- El script debe existir y estar activo.
- `CampoRadicacion` debe corresponder al campo configurado en el script.
- Los destinos salen de `rel_campos_val_radic`.
- `Tipo_Campo` y `tam_campo` salen de `detalle_plantilla_radicado`.
- Textos se normalizan/truncan respetando `tam_campo`.
- Si no hay destinos configurados, la respuesta funcional puede ser exitosa con lista vacia.

## Flujo Principal

| Paso | Actor | Accion | Resultado |
|---:|---|---|---|
| 1 | Frontend | Llama `GET /api/PlantillaRadicado/listaPlantilla`. | Recibe campos y metadata aditiva. |
| 2 | Frontend | Detecta `validacionDinamicaDestino=true`. | Inactiva destinos dinamicos. |
| 3 | Usuario | Selecciona registro en campo origen. | Frontend obtiene id del registro seleccionado. |
| 4 | Frontend | Llama `POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos`. | API retorna destinos asignados. |
| 5 | Frontend | Aplica `campos[*].valor` por `nombreCampo`. | Formulario queda actualizado y destinos siguen no editables. |

## Flujos Alternos

| Escenario | Resultado |
|---|---|
| Request invalido | HTTP 400 con codigo funcional. |
| Falta claim `defaulalias` | HTTP 400 con `VALIDACION_DINAMICA_CLAIM_REQUIRED`. |
| Script inexistente/inactivo | HTTP 400 con error funcional sanitizado. |
| Campo no corresponde al script | HTTP 400 con `VALIDACION_DINAMICA_FIELD_NOT_ALLOWED`. |
| Fuente sin datos | HTTP 400 con `VALIDACION_DINAMICA_SOURCE_DATA_NOT_FOUND`. |
| Sin destinos configurados | HTTP 200 funcional con `campos=[]`. |

## Criterios De Aceptacion

- Existe API REST para asignar campos de validacion dinamica.
- La API usa claim `defaulalias`.
- La API retorna `AppResponses<T>`.
- El controller no contiene SQL ni acceso directo a repositorios.
- El service concentra la regla migrada.
- Repository usa `DapperCrudEngine` y `QueryOptions`.
- `listaPlantilla` agrega metadata compatible hacia frontend.
- `CODIGOCLIENTE` queda como unico destino dinamico validado en E2E real.
- Pruebas focales, contrato, DI y E2E real pasan.

## Fuera De Alcance

- No registrar radicacion.
- No modificar autocomplete.
- No modificar endpoints de destinatario/restriccion.
- No crear UI nueva.
- No implementar excepcion hardcodeada `DESTINATARIO_COR -> REMITENTE_COR`.
