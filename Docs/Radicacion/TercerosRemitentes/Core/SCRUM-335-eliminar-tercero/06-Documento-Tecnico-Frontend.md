# Documento Tecnico Frontend

## Objetivo Frontend

Consumir la API moderna de eliminacion de terceros/remitentes para retirar del selector el registro seleccionado sin invocar el ASMX legacy `Service_delete_tercero_plantilla_validacion_simplificada`.

## Alcance Funcional Para UI

La UI debe permitir eliminar un tercero/remitente ya seleccionado cuando:

- Existe un `idRegistro` asociado a la opcion seleccionada.
- La pantalla conoce el `idScript` del campo de tercero/remitente.
- El usuario autenticado tiene permiso backend `ra.interna.tercero.eliminar`.

La UI no debe resolver tablas, primary keys, nombres de plantilla ni campos dinamicos. Esa resolucion queda en backend.

## Seguridad Y Permisos

| Elemento | Valor | Responsable |
|---|---|---|
| Autenticacion | Bearer token actual | Frontend |
| Claim requerido | `defaulalias` | Backend valida |
| Permiso requerido | `ra.interna.tercero.eliminar` | Backend valida |
| Feature flag | No aplica en este SCRUM | No aplica |

El frontend puede ocultar o deshabilitar el boton de eliminar por permisos conocidos en UI, pero la seguridad real esta en backend. Si backend retorna `TERCEROS_ELIMINAR_FORBIDDEN`, la UI debe mostrar mensaje controlado y no reintentar automaticamente.

## Tabla De Flujo Frontend

| Paso | Evento UI | Datos Requeridos | Llamado Backend | Estado UI Esperado |
|---|---|---|---|---|
| 1 | Usuario abre o carga formulario | `idScript` del campo tercero | No aplica | Selector cargado |
| 2 | Usuario selecciona opcion | `idRegistro` desde opcion TomSelect | No aplica | Boton eliminar disponible |
| 3 | Usuario confirma eliminar | `idRegistro`, `idScript` | `DELETE /api/PlantillaRadicado/terceros/{idRegistro}` | Loading y controles bloqueados |
| 4 | Backend responde success | `data.rowTom.idValue` | No aplica | Remover opcion del selector |
| 5 | Backend responde error funcional | `errors[0].UserMessage`, `meta.requestId` | No aplica | Mostrar mensaje recuperable |
| 6 | Backend responde error tecnico | `errors[0].UserMessage`, `meta.requestId` | No aplica | Mostrar mensaje y conservar seleccion |

## Contrato Del Endpoint

Metodo: `DELETE`

Ruta:

```text
/api/PlantillaRadicado/terceros/{idRegistro}
```

Headers:

```http
Authorization: Bearer <token>
Content-Type: application/json
Accept: application/json
```

Route params:

| Campo | Tipo | Obligatorio | Regla | Ejemplo |
|---|---|---|---|---|
| `idRegistro` | number | Si | Entero mayor que 0 | `10` |

Body:

```json
{
  "idScript": 794
}
```

| Campo | Tipo | Obligatorio | Regla | Uso |
|---|---|---|---|---|
| `idScript` | number | Si | Entero mayor que 0 | Permite a backend resolver plantilla dinamica y primary key |

Success `200 OK`:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "idScript": 794,
    "idRegistro": 10,
    "rowTom": {
      "idValue": 10,
      "texValue": "123 | ACME"
    }
  },
  "meta": {
    "status": "OK",
    "requestId": "0HN..."
  },
  "errors": []
}
```

## Tipos TypeScript Recomendados

```ts
export type AppResponses<T> = {
  success: boolean;
  message: string;
  data: T;
  meta?: {
    status?: string;
    requestId?: string;
    metadata?: Record<string, unknown>;
  };
  errors?: AppError[];
};

export type AppError = {
  type?: string;
  code?: string;
  message?: string;
  userMessage?: string;
  field?: string;
};

export type TerceroEliminarRequestDto = {
  idScript: number;
};

export type TerceroOperacionResponseDto = {
  idScript: number;
  idRegistro: number;
  rowTom: {
    idValue: number | string;
    texValue?: string;
  };
};
```

## Ejemplo De Consumo

```ts
export async function eliminarTerceroPlantillaValidacion(params: {
  idRegistro: number;
  idScript: number;
  token: string;
  signal?: AbortSignal;
}): Promise<AppResponses<TerceroOperacionResponseDto>> {
  const response = await fetch(`/api/PlantillaRadicado/terceros/${params.idRegistro}`, {
    method: "DELETE",
    headers: {
      Authorization: `Bearer ${params.token}`,
      "Content-Type": "application/json",
      Accept: "application/json",
    },
    body: JSON.stringify({ idScript: params.idScript }),
    signal: params.signal,
  });

  const payload = (await response.json()) as AppResponses<TerceroOperacionResponseDto>;

  if (!response.ok || !payload.success) {
    const error = payload.errors?.[0];
    throw new Error(error?.userMessage || error?.message || payload.message || "No fue posible eliminar el tercero.");
  }

  return payload;
}
```

## Integracion Con TomSelect

Despues de una respuesta exitosa, remover usando `rowTom.idValue`. No usar `texValue`, nombre, documento ni texto visible como identificador.

```ts
const result = await eliminarTerceroPlantillaValidacion({
  idRegistro,
  idScript,
  token,
});

const valueToRemove = String(result.data.rowTom.idValue);
tomSelect.removeOption(valueToRemove);

if (String(tomSelect.getValue()) === valueToRemove) {
  tomSelect.clear(true);
}

tomSelect.refreshOptions(false);
```

## Tabla General De Campos

| Campo | Tipo | Fuente | Obligatorio | Regla | Uso UI |
|---|---|---|---|---|---|
| `idRegistro` | number | Opcion seleccionada | Si | `> 0` | Route param |
| `idScript` | number | Configuracion del campo dinamico | Si | `> 0` | Body |
| `success` | boolean | Backend | Si | `true` para exito | Control de flujo |
| `data.idRegistro` | number | Backend | Si | Igual al eliminado | Auditoria local |
| `data.rowTom.idValue` | number/string | Backend | Si | Identificador real de opcion | Remover opcion |
| `data.rowTom.texValue` | string | Backend | No | Texto descriptivo | Log UI opcional |
| `meta.status` | string | Backend | Si en errores | Codigo funcional o `OK` | Diagnostico |
| `meta.requestId` | string | Backend | Si | Trace id | Soporte |
| `meta.metadata.plantillasRelacionadas` | string[] | Backend | No | Solo para `TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES` | Diagnostico o soporte |
| `errors[0].userMessage` | string | Backend | Si en errores | Mensaje apto para usuario | Notificacion |

## Manejo De Errores

| HTTP | Codigo | Escenario | Mensaje UI Sugerido | Accion UI |
|---|---|---|---|---|
| 400 | `TERCEROS_ELIMINAR_VALIDATION` | `idRegistro` o `idScript` invalido | No se pudo identificar el tercero a eliminar. | Conservar seleccion y recargar datos si aplica |
| 400 | `TERCEROS_ELIMINAR_CLAIM_REQUIRED` | Sesion sin `defaulalias` | La sesion no tiene una base de datos asociada. | Solicitar nuevo inicio de sesion |
| 400 | `TERCEROS_ELIMINAR_FORBIDDEN` | Sin permiso eliminar | No tienes permisos para eliminar terceros. | Deshabilitar boton si el permiso esta disponible en UI |
| 400 | `TERCEROS_ELIMINAR_NOT_FOUND` | Registro inexistente | El tercero seleccionado ya no existe. | Remover opcion local o recargar selector |
| 400 | `TERCEROS_ELIMINAR_DUPLICATED_PK` | Inconsistencia de datos | No fue posible eliminar por inconsistencia de datos. | Conservar seleccion y escalar soporte |
| 400 | `TERCEROS_ELIMINAR_HAS_GUIAS_ENVIO` | Existen guias de envio relacionadas | El tercero tiene guias de envio registradas y no se puede eliminar. | Conservar seleccion |
| 400 | `TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES` | Existen referencias en plantillas de radicacion | El tercero tiene registros relacionados en plantillas de radicacion y no se puede eliminar. | Conservar seleccion |
| 400 | `TERCEROS_ELIMINAR_HAS_RADICACION_RELATION` | Existe relacion validacion-radicacion | El tercero esta relacionado con radicados y no se puede eliminar. | Conservar seleccion |
| 500 | `TERCEROS_ELIMINAR_REPOSITORY_ERROR` | Error controlado de persistencia | No fue posible eliminar el tercero. | Permitir reintento manual |
| 500 | `TERCEROS_ELIMINAR_UNEXPECTED` | Error inesperado sanitizado | No fue posible eliminar el tercero. | Conservar seleccion y reportar `requestId` |

## Estados UI Recomendados

| Estado | Condicion | Comportamiento |
|---|---|---|
| Idle | Hay tercero seleccionado | Boton eliminar habilitado si UI conoce permiso |
| Confirmacion | Usuario pulsa eliminar | Mostrar confirmacion con texto visible del tercero |
| Loading | Request en curso | Deshabilitar selector y boton eliminar |
| Success | `success = true` | Remover opcion por `rowTom.idValue` y limpiar seleccion si coincide |
| ValidationError | HTTP 400 funcional | Mostrar `userMessage`, conservar datos salvo `NOT_FOUND` |
| ServerError | HTTP 500 | Mostrar mensaje generico, conservar seleccion |

## Valores Que Frontend Debe Conservar

- `idScript` del campo de tercero/remitente.
- `idRegistro` de la opcion seleccionada.
- Valor actual del selector para comparar contra `rowTom.idValue`.
- `requestId` cuando ocurra error para soporte.

## Valores Que Frontend No Debe Enviar

- Nombre de tabla.
- Nombre de primary key.
- Nombre visible del tercero.
- Documento/identificacion como criterio de eliminacion.
- Datos de SQL, alias de tabla o metadata dinamica.

## Compatibilidad Con Legacy

La API reemplaza la llamada Ajax legacy a:

```text
../webservice/WebService_plantilla_validacion.asmx/Service_delete_tercero_plantilla_validacion_simplificada
```

La compatibilidad funcional se mantiene porque backend retorna `rowTom.idValue`, equivalente al valor que la UI necesita para limpiar la opcion seleccionada.

Tambien se mantiene la restriccion legacy previa al delete: backend bloquea eliminacion si hay guias de envio, referencias en plantillas de radicacion o relacion validacion-radicacion. En esos casos la UI debe conservar la opcion seleccionada porque el registro no fue eliminado.

## Checklist De Integracion

- Confirmar que la opcion seleccionada contiene `idRegistro`.
- Confirmar que la pantalla tiene `idScript`.
- Enviar body JSON tambien en metodo `DELETE`.
- Usar `rowTom.idValue` para remover la opcion.
- Mostrar `errors[0].userMessage` cuando exista.
- Registrar o exponer `meta.requestId` para soporte.
- No reintentar automaticamente errores de permiso o validacion.
- No consumir ASMX legacy desde nuevas pantallas.
