# Documento Tecnico Frontend

Objetivo frontend: abrir una vista vertical de detalle desde una fila de la grilla de Consulta Previa.

Seguridad:
- Enviar Bearer JWT.
- El backend requiere claims `defaulalias` y `usuarioid`.
- No persistir token ni payload completo en logs de navegador.

Valores Que Frontend Debe Conservar:

Origen: fila de resultado entregada por SCRUM-351.
- `radicado`
- `idPlantilla`
- `tipo`
- `idRadicado` si el frontend lo necesita para otras acciones futuras.

Tabla De Flujo:

| Paso | Evento UI | API | Resultado |
|---|---|---|---|
| 1 | Usuario abre menu de fila | n/a | seleccionar `detalle_radicado` |
| 2 | Frontend llama detalle | `GET /api/radicacion/consulta-previa/{radicado}/detalle` | recibe campos verticales |
| 3 | UI renderiza detalle | n/a | secciones/campos ordenados |
| 4 | UI habilita acciones | n/a | usa `accionesDisponibles`; no ejecuta acciones aqui |

Response:
- `data.campos[]`: lista vertical ordenada.
- `data.accionesDisponibles`: banderas informativas.
- `data.requestId`: trazabilidad para soporte.

Estados UI:
- loading: mientras se consulta el endpoint.
- success: renderizar campos visibles.
- empty: mostrar detalle sin campos si `campos[]` llega vacio.
- validation-error: mostrar mensaje de `UserMessage`.
- not-found: indicar que el radicado ya no existe para plantilla/tipo.
- unauthorized: redirigir o renovar sesion.

Manejo De Errores:
- 400: revisar parametros enviados.
- 401: renovar autenticacion.
- 404: cerrar modal o refrescar grilla.
- 500: mostrar mensaje generico y registrar `requestId`.

Reglas UI:
- Renderizar `campos[]` en orden ascendente.
- Mostrar primero `destacado=true`.
- No crear campos artificiales si no llegan.
- No interpretar `accionesDisponibles` como ejecucion backend.
- No esperar documentos en este endpoint.

Tipo TypeScript:

```ts
type ConsultaPreviaRadicadoDetalleDto = {
  radicado: string;
  idRadicado?: number | null;
  idPlantilla: number;
  tipo: 'entrante' | 'saliente';
  nombrePlantilla: string;
  campos: ConsultaPreviaRadicadoDetalleCampoDto[];
  accionesDisponibles: ConsultaPreviaRadicadoAccionesDto;
  requestId: string;
};
```

Checklist:
- Tomar `radicado`, `idPlantilla` y `tipo` de la fila.
- No enviar SQL, columnas ni aliases.
- No esperar documentos en este endpoint.
- Ordenar/mostrar usando `campos[].orden`.
- Destacar usando `campos[].destacado`.
- Usar `requestId` para soporte.
