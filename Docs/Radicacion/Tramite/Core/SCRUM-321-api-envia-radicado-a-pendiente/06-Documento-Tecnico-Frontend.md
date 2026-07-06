## 1. Objetivo Frontend

Permitir que la UI envie el tramite activo de radicacion a pendientes y abandone el contexto documental solo cuando backend confirme `estadoActual = 1`.

## 2. Alcance Funcional Para UI

- Consumir `POST /api/radicacion/pendientes/{idEstadoRadicado}/enviar-pendiente`.
- Invocar solo si existe contexto activo con `estadoActual = 0`.
- No enviar usuario, alias, plantilla ni radicador.
- No limpiar contexto ni desactivar Documentos ante errores.

## 3. Seguridad Y Permisos

| Requisito | Detalle |
|---|---|
| Auth | Bearer JWT |
| Claims backend | `defaulalias`, `usuarioid` |
| Body sensible | No incluir credenciales ni ids de usuario |
| Logging frontend | No persistir token ni contenido documental en logs |

## 4. Tabla De Flujo Frontend

| Paso | Accion UI | API | Condicion | Resultado UI |
|---|---|---|---|---|
| 1 | Usuario confirma enviar a pendiente | N/A | Hay contexto activo `estado=0` | Mostrar loading |
| 2 | Ejecutar POST | `/api/radicacion/pendientes/{id}/enviar-pendiente` | JWT vigente | Esperar respuesta |
| 3 | Success | AppResponses success | `estadoActual=1` | Limpiar contexto activo, desactivar Documentos, navegar a resumen |
| 4 | Error | AppResponses error | `success=false` | Conservar contexto activo y mostrar mensaje |
| 5 | Refresco opcional | contador/listado | Si estan montados | Refrescar pendientes |

## 5. Contrato Por Endpoint

```ts
export interface EnviarRadicadoPendienteRequestDto {
  motivo?: string | null;
}

export interface EnviarRadicadoPendienteResponseDto {
  idEstadoRadicado: number;
  consecutivoRadicado?: string | null;
  estadoAnterior: 0;
  estadoActual: 1;
  tieneTramiteDocumentalActivoEstado0: false;
  destinoPostRegistro: 'resumen';
  mensaje: string;
}
```

## 6. Tabla General De Campos

| Campo | Tipo | Fuente | Obligatorio | Uso UI |
|---|---|---|---|---|
| `idEstadoRadicado` | number | route/contexto activo | si | Identifica registro a enviar |
| `motivo` | string/null | UI | no | Auditoria funcional futura |
| `estadoAnterior` | number | backend | si | Validar transicion |
| `estadoActual` | number | backend | si | Confirmar pendiente |
| `destinoPostRegistro` | string | backend | si | Navegacion post success |
| `tieneTramiteDocumentalActivoEstado0` | boolean | backend | si | Desactivar Documentos |
| `message/errors` | string/list | backend | si | Mensajes de usuario |

## 7. Relacion Entre Pasos

Esta API complementa:

- `GET /api/radicacion/pendientes/estado-activo`: detecta contexto activo.
- `GET /api/radicacion/pendientes/contador`: refresca contador.
- `GET/POST /api/tramite/tramites/apListaRadicadosPendientes`: refresca listado.

## 8. Valores Que Frontend Debe Conservar

Antes del success, conservar `idEstadoRadicado`, consecutivo y contexto documental activo. Descartarlos solo cuando `success=true` y `estadoActual=1`.

## 9. Reglas De Validacion Y Negocio

- No llamar si no hay contexto activo.
- No asumir idempotencia: estado 1 antes de llamar es error funcional.
- No reintentar automaticamente un POST que pudo haber mutado; primero refrescar estado.
- No habilitar Documentos despues del success.

## 10. Estados De UI Recomendados

| Estado | UI |
|---|---|
| idle | Boton disponible si contexto activo |
| loading | Boton deshabilitado |
| success | Toast y navegacion a resumen |
| validation-error | Mensaje funcional, conservar contexto |
| unexpected-error | Mensaje generico y opcion reintentar tras refrescar |

## 11. Manejo De Errores

| Codigo | Mensaje UI sugerido | Accion UI |
|---|---|---|
| `RADICACION_ENVIAR_PENDIENTE_ALREADY_PENDING` | El radicado ya esta pendiente. | Refrescar contexto/listado |
| `RADICACION_ENVIAR_PENDIENTE_INVALID_STATE` | El radicado ya no esta activo. | Refrescar estado activo |
| `RADICACION_ENVIAR_PENDIENTE_FORBIDDEN` | No tiene permisos sobre este radicado. | Conservar contexto y mostrar alerta |
| `RADICACION_ENVIAR_PENDIENTE_CONCURRENCY` | El estado cambio durante la operacion. | Refrescar estado |

## 12. Ejemplo End To End

```ts
async function enviarRadicadoPendiente(http, idEstadoRadicado: number) {
  const response = await http.post(`/api/radicacion/pendientes/${idEstadoRadicado}/enviar-pendiente`, {
    motivo: null
  });
  if (response.data?.success && response.data.data?.estadoActual === 1) {
    clearActiveDocumentContext();
    setDocumentosEnabled(false);
    navigate('/radicacion/resumen');
  }
  return response.data;
}
```

## 13. Checklist De Integracion Y Debug

- Verificar JWT vigente.
- Verificar que `idEstadoRadicado` viene de estado activo.
- Revisar `meta.requestId` en errores.
- Confirmar que frontend no envia usuario/alias.
- Confirmar que Documentos se desactiva solo en success.

## 14. Compatibilidad Y Restricciones

No cambia listado, contador, estado activo, tomar pendiente ni workflow. No consume ASMX ni Session legacy.
