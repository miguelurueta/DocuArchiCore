# Contratos API

Todas las APIs de Consulta Previa retornan `AppResponses<T>` y requieren autenticacion Bearer por `[Authorize]`.

## Endpoints

| Metodo | Ruta | Response T | Claims Base |
|---|---|---|---|
| GET | `/api/radicacion/consulta-previa/plantillas/{idPlantilla}/estructura?tipo=entrante` | `ConsultaPreviaRadicadoEstructuraDto` | `defaulalias`, `usuarioid` |
| POST | `/api/radicacion/consulta-previa/query` | `DynamicUiTableDto` | `defaulalias`, `usuarioid` |
| GET | `/api/radicacion/consulta-previa/{radicado}/detalle?idPlantilla=1&tipo=entrante` | `ConsultaPreviaRadicadoDetalleDto` | `defaulalias`, `usuarioid` |
| POST | `/api/radicacion/consulta-previa/copiar-datos` | `ConsultaPreviaRadicadoCopiarDatosResponseDto` | `defaulalias`, `usuarioid` |
| POST | `/api/radicacion/consulta-previa/anexar-expediente` | `ConsultaPreviaRadicadoAnexarExpedienteResponseDto` | `defaulalias`, `usuarioid`, permiso backend |
| POST | `/api/radicacion/consulta-previa/relacionar` | `ConsultaPreviaRadicadoRelacionResponseDto` | `defaulalias`, `usuarioid`, permiso backend |

## Forma Base

```json
{
  "success": true,
  "message": "OK",
  "data": {},
  "errors": [],
  "meta": {
    "Status": "OK",
    "RequestId": "trace-id"
  }
}
```

## Codigos HTTP Esperados

| Codigo | Uso |
|---|---|
| 200 | Operacion o consulta exitosa. |
| 400 | Request invalido o claim base faltante. |
| 401 | Token ausente o invalido por middleware. |
| 403 | Permiso backend insuficiente en acciones. |
| 404 | Radicado origen/destino no existe. |
| 409 | Conflicto funcional o duplicidad controlada. |
| 500 | Error tecnico sanitizado. |

## Codigos Funcionales

Los codigos funcionales provienen de `ConsultaPreviaRadicadoErrorCatalog` y deben viajar en `errors[].Code` cuando la respuesta no sea exitosa.

| Familia | Escenario | HTTP Esperado | Uso Frontend |
|---|---|---|---|
| Claims/seguridad | Falta `defaulalias`, `usuarioid` o permiso requerido | 400/403 | Bloquear accion y mostrar mensaje funcional. |
| Validacion request | Body nulo, plantilla invalida, radicado invalido, modo invalido | 400 | Marcar formulario o modal con error de validacion. |
| No encontrado | Radicado origen/destino o expediente no ubicable | 404 | Mostrar estado vacio/no encontrado. |
| Conflicto | Relacion duplicada o accion ya aplicada | 409 | Mostrar resultado controlado sin reintento automatico. |
| Infraestructura | Error SQL, conexion o excepcion inesperada | 500 | Mostrar error generico con `requestId`. |

## Sanitizacion

- No se expone SQL completo al cliente.
- No se exponen rutas fisicas, connection strings, tokens, cookies ni stack traces.
- `message` y `errors[].Message` deben estar sanitizados por el factory/catalogo de errores.
- `meta.RequestId` se conserva para soporte sin filtrar datos sensibles.

## Compatibilidad

- No hay cambio de rutas HTTP respecto a SCRUM-350 a SCRUM-354.
- No hay cambio de envoltorio `AppResponses<T>`.
- No se cambian nombres publicos de DTOs retornados por los endpoints.
- Frontend puede seguir construyendo AppTable, detalle, copia y acciones con los contratos existentes.
- Las pruebas de SCRUM-355 son de proteccion contractual; si fallan, el contrato debe corregirse antes de mergear.

## Restricciones

- Frontend no envia nombres de tabla, columnas SQL, alias SQL ni fragmentos `where/order by`.
- Frontend no envia controles WebForms ni IDs de grilla legacy.
- Backend resuelve `requestId` y lo conserva en errores.
- Backend decide permisos; frontend solo habilita u oculta acciones.
