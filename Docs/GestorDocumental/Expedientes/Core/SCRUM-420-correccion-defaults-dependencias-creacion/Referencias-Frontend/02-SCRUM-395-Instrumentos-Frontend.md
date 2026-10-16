# SCRUM-395 — Documento técnico frontend

> Procedencia SCRUM-424 — Fuente: `SCRUM-395-instrumentos-archivisticos-listado-detalle/06-Documento-Tecnico-Frontend.md`; prompt `PROMPT-02`; API instrumentos; actualización 2026-10-16.

## Contrato vigente desde SCRUM-424

La consulta sin contexto conserva el listado global. En creación enviar `soloActivos=true&organigramaId={idOrganigrama}&areaId={idArea}`: la respuesta incluye únicamente instrumentos activos del organigrama y área con series seleccionables dentro del alcance. Cambiar instrumento limpia ciclo, serie y subserie; luego consultar ciclos y series. El frontend no debe reconstruir ni ampliar el alcance.

## Objetivo

Consumir listado y detalle sin replicar en UI las reglas de autorización del backend.

## Seguridad

Enviar solo el token habitual; nunca enviar ni persistir alias de tenant, `organigramaId` o scope solicitado.

## Consumo

El frontend envía únicamente `soloActivos` en el listado y `idInstrumento` en el path del detalle. Debe usar el token autenticado habitual y no intentar calcular ni enviar el scope.

```ts
type InstrumentoArchivistico = {
  idInstrumento: number;
  nombreInstrumento: string;
  idTipoInstrumento: number;
  tipoInstrumento: "TRD" | "TVD" | "DESCONOCIDO";
  idOrganigrama: number | null;
  activo: boolean;
  scopeEfectivo: "GLOBAL" | "ORGANIGRAMA";
};

type InstrumentoArchivisticoDetalle = InstrumentoArchivistico & {
  descripcion: string | null;
};
```

## Manejo de errores

Usar el HTTP status y `errors[0].code` para el flujo; mostrar `errors[0].userMessage`. Conservar `meta.requestId` para soporte. No mostrar ni registrar el token.

## Tabla de flujo

| Acción | Request | Response | Estado UI |
|---|---|---|---|
| Cargar lista | `GET ...?soloActivos=true` | `AppResponses<InstrumentoArchivistico[]>` | loading, content, empty o error |
| Abrir detalle | `GET .../{id}` | `AppResponses<InstrumentoArchivisticoDetalle>` | loading, detail, not-found o error |

## Estados UI

La UI diferencia carga, contenido, vacío, 400, 403, 404 y error recuperable 500. El mensaje visible proviene de `userMessage`.

## Valores que frontend debe conservar

Conservar `idInstrumento`, `scopeEfectivo` solo para presentación y `meta.requestId` para soporte. No reinterpretar permisos ni el organigrama retornado.

## Checklist

- [ ] No enviar `scope` ni `organigramaId`.
- [ ] Codificar el ID como segmento numérico.
- [ ] Manejar `success=false` aunque exista cuerpo HTTP.
- [ ] No registrar tokens ni respuestas completas con datos del negocio.
