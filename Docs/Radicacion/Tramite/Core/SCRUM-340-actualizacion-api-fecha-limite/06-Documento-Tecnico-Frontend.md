# Documento Tecnico Frontend

## Objetivo Frontend

Permitir que el frontend solicite una nueva fecha limite cuando el usuario cambia el tipo de tramite de un radicado existente.

## Uso

- Radicacion nueva: no enviar `fechaBase`.
- Cambio de tipo sobre radicado existente: enviar la fecha original del radicado en `fechaBase`.

## Tabla De Flujo

| Paso | Accion UI | Request | Backend |
|---|---|---|---|
| 1 | Usuario selecciona tipo de tramite en radicacion nueva | `idTipoTramite` | Calcula desde hoy. |
| 2 | Usuario cambia tipo de tramite en radicado existente | `idTipoTramite`, `fechaBase` | Calcula desde la fecha base enviada. |
| 3 | UI recibe respuesta | `AppResponses<FechaLimiteRespuestaDto>` | Muestra `FechaLimiteRespuesta`. |

## Restricciones

- Frontend no calcula feriados.
- Frontend no excluye fines de semana.
- Frontend no debe persistir `fechaBase` como campo nuevo de respuesta.
- Si `data=null`, la UI debe tratarlo como sin configuracion de vencimiento.

## Helper Sugerido

```ts
type FechaLimiteRespuestaDto = {
  IdTipoTramite: number;
  IdPlantilla: number;
  DiasVencimiento: number;
  FechaLimiteRespuesta: string;
};
```

