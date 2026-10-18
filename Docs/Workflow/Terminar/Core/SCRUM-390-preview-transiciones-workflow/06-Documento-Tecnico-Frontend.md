# SCRUM-390 — Integración frontend

## Objetivo

Integrar el preview sin permitir que la UI aporte contexto técnico confiable.

## Seguridad

Usar el cliente autenticado del entorno. No enviar alias, usuario, grupo, ruta, actividad o destino desde UI.

## Tabla De Flujo

| Paso | Request | Response | Estado UI |
|---|---|---|---|
| Abrir preview | GET con `idTarea` | 200 con transiciones | Mostrar opciones |
| Sin opciones | GET con `idTarea` | 200 con lista vacía | Mostrar estado vacío |
| Tarea obsoleta | GET con `idTarea` | 404 | Refrescar bandeja |
| Configuración | GET con `idTarea` | 409 | Mensaje seguro + soporte |

## Response

Consumir `data.rutaEfectiva`, `data.transiciones`, `data.tokenVersion` numérico y `meta.requestId`.

## Estados UI

Los estados se derivan del HTTP y del catálogo, nunca de nombres técnicos de conectores.

## Manejo De Errores

Mostrar `errors[].UserMessage`; conservar `meta.requestId`; no mostrar infraestructura.

## Valores Que Frontend Debe Conservar

Durante la interacción: `idTarea`, `tokenVersion` como número y `requestId`. No persistir alias, IDs internos o configuración.

## Checklist

- [ ] Enviar sólo `idTarea`.
- [ ] Aceptar lista vacía como éxito.
- [ ] Conservar `tokenVersion` como número y enviarlo al POST sin transformarlo.
- [ ] No inferir Final, prioridad o anexo.
- [ ] Tratar 401/403/404/409 por separado.

El consumidor envía únicamente `idTarea` positivo en la URL y conserva `meta.requestId` para soporte. Una respuesta 200 con colección vacía es válida y debe mostrar que no hay transiciones disponibles; no debe tratarse como error.

El frontend no debe interpretar `connectorSource` como tipo de decisión ni derivar Final, reasignación, prioridad o requisito de anexo. Debe copiar literalmente `data.tokenVersion` al body del POST junto con `idConector`; no debe convertirlo a string, generar hashes ni tratarlo como autorización.

```json
{"tokenVersion":92731,"idConector":19}
```

Ante 401 debe iniciar el flujo de autenticación provisto por el entorno; ante 403 no debe revelar si la tarea pertenece a otra persona; ante 404 debe refrescar la bandeja; ante 409 debe mostrar el `UserMessage` y permitir reportar `requestId`; ante 500 puede reintentar de forma controlada.
