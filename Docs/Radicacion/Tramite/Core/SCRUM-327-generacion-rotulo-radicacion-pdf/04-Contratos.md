# Contratos

## Resumen

| Contrato | Metodo | Ruta | Respuesta exitosa |
| --- | --- | --- | --- |
| Rotulo por estado | `GET` | `/api/radicacion/rotulos/{idEstadoRadicado}/pdf` | `application/pdf` |
| Rotulo por radicado | `GET` | `/api/radicacion/rotulos/por-radicado/{consecutivoRadicado}/pdf` | `application/pdf` |

Ambos endpoints estan protegidos con `[Authorize]` y requieren Bearer token valido. El exito retorna archivo PDF sin envolver en `AppResponses<T>`. Los errores retornan JSON funcional.

## Autenticacion y claims

| Dato | Fuente | Uso |
| --- | --- | --- |
| Bearer token | Header `Authorization` | Autenticacion ASP.NET Core. |
| `defaulalias` | Claim autenticado | Alias/base usada por repositorios. |
| `usuarioid` | Claim autenticado | Usuario de gestion para resolver usuario radicador. |

El frontend no debe enviar `defaulalias`, usuario, empresa ni nombre de tabla como query/body. Esos datos se resuelven en backend.

## Contrato 1 - PDF por estado

```txt
GET /api/radicacion/rotulos/{idEstadoRadicado}/pdf
Authorization: Bearer <token>
Accept: application/pdf
```

### Parametros

| Nombre | Tipo | Ubicacion | Requerido | Validacion |
| --- | --- | --- | --- | --- |
| `idEstadoRadicado` | `long` | path | Si | Mayor que cero. |

### Uso

Aplica cuando la pantalla conoce el identificador tecnico del estado del radicado. Este dato normalmente existe en bandejas, tramites o vistas que operan sobre `ra_rad_estados_modulo_radicacion`.

### Fuentes backend

| Fuente | Uso |
| --- | --- |
| `ra_rad_estados_modulo_radicacion` | Consecutivo, codigo de barras, plantilla y usuario radicador. |
| `system_plantilla_radicado` | Tabla dinamica de la plantilla. |
| `plantilla_impresion_radicacion` | Campos configurados para impresion. |
| Tabla dinamica de plantilla | Valores del radicado. |

## Contrato 2 - PDF por radicado

```txt
GET /api/radicacion/rotulos/por-radicado/{consecutivoRadicado}/pdf
Authorization: Bearer <token>
Accept: application/pdf
```

### Parametros

| Nombre | Tipo | Ubicacion | Requerido | Validacion |
| --- | --- | --- | --- | --- |
| `consecutivoRadicado` | `string` | path | Si | No vacio. Debe conservar formato exacto. |

### Uso

Aplica cuando la pantalla solo tiene el numero de radicado. Es obligatorio para cubrir radicados reales que no quedaron registrados en `ra_rad_estados_modulo_radicacion`.

### Resolucion backend

| Orden | Fuente | Resultado esperado |
| --- | --- | --- |
| 1 | `ra_rad_estados_modulo_radicacion` por `consecutivo_radicado` | Si existe, usa el flujo por estado. |
| 2 | `ra_registro_general_radicacion` por `Consecutivo_Rad` | Si no hay estado, obtiene consecutivo, codigo de barras y nombre de plantilla. |
| 3 | `system_plantilla_radicado` por `Nombre_Plantilla_Radicado` | Resuelve `id_Plantilla`. |
| 4 | `plantilla_impresion_radicacion` | Obtiene campos del rotulo. |
| 5 | Tabla dinamica | Obtiene valores guardados del radicado. |

## Respuesta exitosa

```txt
HTTP/1.1 200 OK
Content-Type: application/pdf
Content-Disposition: inline; filename*=UTF-8''rotulo-{consecutivo}.pdf
Cache-Control: no-store
```

### Body

Archivo binario PDF. El contenido debe iniciar con:

```txt
%PDF
```

### Notas de frontend

- Consumir como `Blob`.
- No usar `response.json()`.
- No esperar `AppResponses<T>` en exito.
- Usar `Print.js` con el `ObjectURL` del blob.
- Revocar el `ObjectURL` despues de imprimir o descargar.

## Error funcional

Los errores se retornan como JSON compatible con el patron `AppResponses`.

```json
{
  "success": false,
  "message": "Validacion fallida",
  "data": null,
  "meta": {
    "status": "BadRequest",
    "requestId": "00-..."
  },
  "errors": [
    {
      "field": "idEstadoRadicado",
      "code": "RADICACION_ROTULO_VALIDATION",
      "message": "Identificador invalido.",
      "userMessage": "No hay informacion suficiente para imprimir el rotulo.",
      "type": "Validation"
    }
  ]
}
```

## Matriz de codigos HTTP

| HTTP | Codigo funcional | Escenario | Accion recomendada |
| --- | --- | --- | --- |
| 400 | `RADICACION_ROTULO_VALIDATION` | Identificador invalido, consecutivo vacio o claims invalidos. | Corregir seleccion de radicado o renovar contexto de sesion. |
| 401 | Plataforma | Token ausente o vencido. | Redirigir a autenticacion. |
| 403 | Plataforma | Usuario autenticado sin permiso. | Bloquear accion en UI. |
| 404 | `RADICACION_ROTULO_NOT_FOUND` | Radicado no existe en fuentes soportadas o no hay plantilla de impresion. | Validar radicado o configuracion de plantilla. |
| 409 | `RADICACION_ROTULO_CONFLICT` | Datos dinamicos insuficientes o PDF generado invalido. | Revisar datos de radicacion. |
| 500 | `RADICACION_ROTULO_TECHNICAL` | Error tecnico controlado. | Registrar requestId y permitir reintento manual. |

## Ejemplos de consumo

### Axios por estado

```ts
const response = await api.get(
  `/api/radicacion/rotulos/${idEstadoRadicado}/pdf`,
  {
    responseType: 'blob',
    headers: {
      Accept: 'application/pdf'
    }
  }
);
```

### Axios por radicado

```ts
const response = await api.get(
  `/api/radicacion/rotulos/por-radicado/${encodeURIComponent(consecutivoRadicado)}/pdf`,
  {
    responseType: 'blob',
    headers: {
      Accept: 'application/pdf'
    }
  }
);
```

## Restricciones de contrato

- No hay request body.
- No hay query string obligatoria.
- No se retornan rutas fisicas, SQL ni detalles internos.
- No se aceptan nombres de tabla dinamica desde cliente.
- No se debe cachear el PDF.
- No se debe modificar el consecutivo desde frontend.
- No se debe crear columna nueva para corregir el typo workflow.

## Compatibilidad y no breaking change

| Tema | Resultado |
| --- | --- |
| WebForms legacy | No se modifica. |
| Handlers `.ashx` | No se migran ni se consumen. |
| WebClientPrint | No se usa en backend nuevo. |
| Print.js | Compatible con `Blob` PDF. |
| Radicados sin estado | Soportados por endpoint por consecutivo. |
| Exito binario | No rompe `AppResponses` porque aplica solo a archivo. |

## Evidencia de contrato

| Prueba | Cobertura |
| --- | --- |
| `RotuloRadicacionControllerTests` | Headers, status y `FileContentResult`. |
| `RotuloRadicacionServiceTests` | Validaciones y resultado PDF. |
| `RotuloRadicacionRepositoryTests` | Fuente principal y fallback por registro general. |
| E2E secuencial real | Contrato HTTP completo con base real. |
| E2E concurrencia real | 20 solicitudes paralelas retornando PDF. |

