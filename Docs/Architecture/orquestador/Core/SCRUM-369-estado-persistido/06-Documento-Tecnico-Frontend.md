# Documento técnico frontend

`no_aplica`: no existe consumidor frontend ni contrato HTTP asociado a SCRUM-369.

El consumidor es el operador del CLI `opsxj`. Debe editar `design.md` para declarar el PR Plan o una plantilla de topología antes de publicar. No debe editar manualmente `sync.md` para cambiar el grafo; debe actualizar el estado mediante los comandos OPSXJ posteriores.

## Objetivo

No existe frontend. Esta sección comunica al operador la integración CLI/JSON.

## Seguridad

No hay autenticación UI. Tokens y secretos no se incluyen en Request, Response, logs ni estado.

## Tabla De Flujo

| Paso | Acción | Request | Response | Estado UI |
|---|---|---|---|---|
| 1 | Declarar PR Plan | `design.md` | grafo válido | no_aplica |
| 2 | Ejecutar CLI | issueKey | `orchestration-state.json` | no_aplica |

## Estados UI y Manejo De Errores

`no_aplica` a UI. El CLI devuelve códigos `OPSXJ_*` y siguiente acción segura.

## Valores Que Frontend Debe Conservar

`no_aplica`; el estado persistente conserva URL de PR, SHA y resultado CI para los prompts siguientes.

## Checklist

- Confirmar PR Plan o plantilla declarada.
- Ejecutar `orchestrate:new`.
- No editar manualmente `sync.md` para alterar dependencias.
