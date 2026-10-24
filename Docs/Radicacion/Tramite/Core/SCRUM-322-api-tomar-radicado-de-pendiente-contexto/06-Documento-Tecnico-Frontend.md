> Corte posterior SCRUM-416: la política vigente separa módulos2/3, tarea nullable y pertenencia403. Ver [documentación propia416](../SCRUM-416-tomar-pendiente-modulos-2-y-3/README.md). Este documento conserva evidencia histórica322.

# Documento Tecnico Frontend

## 1. Objetivo Frontend

Consumir `POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar` desde la accion de asignacion/tomar radicado pendiente y navegar a Documentos solo si backend confirma `estadoActual = 0`.

## 2. Alcance Funcional Para UI

| Vista | Accion | Endpoint | Resultado |
|---|---|---|---|
| Modal/lista pendientes | Tomar/asignar | `POST /api/radicacion/pendientes/{id}/tomar` | Activa el radicado. |
| Contador pendientes | Refrescar | `GET /api/radicacion/pendientes/contador` | Actualiza badge. |
| Estado activo | Confirmar contexto | `GET /api/radicacion/pendientes/estado-activo` | Rehidrata Documentos. |

## 3. Seguridad Y Permisos

Frontend no debe enviar usuario, alias, plantilla, radicador ni claims. Solo debe enviar `idTareaWorkflow` cuando venga en la fila del listado.

## 4. Tabla De Flujo Frontend

| Paso | Evento UI | Request | Success | Error |
|---|---|---|---|---|
| 1 | Usuario selecciona fila pendiente | leer `idEstadoRadicado` e `idTareaWorkflow` | habilitar accion | deshabilitar si falta id |
| 2 | Click tomar | POST `/tomar` | esperar `estadoActual=0` | mostrar mensaje backend |
| 3 | Success | conservar response | navegar a `/dashboard/radicacion/registro/{idEstadoRadicado}/documentos` | no aplica |
| 4 | Post success | refrescar listado/contador | UI queda en Documentos | no reintentar automatico |

## 5. Contrato Por Endpoint

Request:

```ts
type TomarRadicadoPendienteRequest = {
  idTareaWorkflow?: number | null;
};
```

Response:

```ts
type TomarRadicadoPendienteResponse = {
  idEstadoRadicado: number;
  idRadicado?: number | null;
  consecutivoRadicado: string;
  idTareaWorkflow: number;
  estadoAnterior: 1;
  estadoActual: 0;
  requiereGestionDocumental: boolean;
  tieneTramiteDocumentalActivoEstado0: boolean;
  destinoPostRegistro: 'documentos';
  contextoDocumental?: {
    idGabinete?: number | null;
    nombreGabinete?: string | null;
    idTipoTramite?: number | null;
    nombreTramite?: string | null;
    utilEstadoPendienteRad: boolean;
  } | null;
  metadataOperativa: {
    workflowFueCreado: boolean;
    metaStatus: string;
    durationMs: number;
    requestId: string;
  };
};
```

## 6. Tabla General De Campos

| Campo | Tipo | Fuente | Uso UI |
|---|---|---|---|
| `idEstadoRadicado` | number | route/fila/response | Navegacion y refresh. |
| `idTareaWorkflow` | number | fila o response | Contexto Documentos. |
| `estadoActual` | number | response | Debe ser `0` para navegar. |
| `destinoPostRegistro` | string | response | Debe ser `documentos`. |
| `contextoDocumental` | object | response | Rehidratar Documentos. |
| `metadataOperativa.requestId` | string | response | Soporte/debug. |

## 7. Reglas De Validacion Y Negocio

- No navegar a Documentos si `success=false`.
- No navegar si `estadoActual !== 0`.
- Si backend retorna `RADICACION_TOMAR_PENDIENTE_ACTIVE_EXISTS`, mostrar mensaje y sugerir terminar o enviar a pendiente la tarea actual.
- Si backend retorna `RADICACION_TOMAR_PENDIENTE_ALREADY_ACTIVE`, refrescar estado activo y navegar solo si coincide.

## 8. Estados UI Recomendados

| Estado | Comportamiento |
|---|---|
| Loading | Deshabilitar boton de tomar. |
| Success | Refrescar contador/lista y navegar. |
| Error negocio | Mostrar `errors[0].userMessage`. |
| Error tecnico | Mostrar mensaje generico con `requestId`. |

## 9. Ejemplo End To End

```ts
const response = await api.post(`/api/radicacion/pendientes/${idEstadoRadicado}/tomar`, {
  idTareaWorkflow: row.idTareaWorkflow ?? null
});

if (response.success && response.data.estadoActual === 0) {
  navigate(`/dashboard/radicacion/registro/${response.data.idEstadoRadicado}/documentos`);
}
```

## 10. Restricciones

- No guardar tokens ni response completo en logs de navegador.
- No enviar aliases ni usuarios desde UI.
- No crear workflow desde frontend.
