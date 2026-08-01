# SCRUM-360 - Edicion parcial y validacion selectiva de reglas de tercero

## Objetivo

Corregir la politica de edicion de terceros/remitentes para que duplicidad y homonimia no se evalúen como si todos los campos hubieran cambiado.

El backend debe cargar el registro actual, comparar contra el payload recibido y ejecutar solo las reglas cuyos campos participantes realmente cambiaron.

## Problema

Si el usuario solo cambia un campo como correo electronico, el flujo de edicion no debe disparar homonimia por nombre ni duplicidad por identificacion cuando esos campos no cambiaron.

## Alcance

- Edicion de terceros/remitentes.
- Reglas configurables de duplicidad y homonimia.
- Comparacion backend contra valores persistidos.
- Valores efectivos para reglas compuestas.
- Pruebas focales y E2E real.

## Repos

| Repo | Alcance |
|---|---|
| DocuArchi.Api | Controller existente, sin logica de reglas. |
| MiApp.DTOs | Sin cambio esperado de contrato; validar compatibilidad. |
| MiApp.Models | Sin cambio esperado salvo contexto interno si la implementacion lo requiere. |
| MiApp.Repository | Lectura de registro actual si el servicio no la tiene disponible. |
| MiApp.Services | Cambio principal de politica de edicion parcial y filtrado de reglas. |
| DocuArchiCore | OpenSpec, documentacion y pruebas. |

## Endpoint

Endpoint afectado:

`PUT /api/PlantillaRadicado/terceros/{idRegistro}`

Contrato:

`AppResponses<TerceroOperacionResponseDto>`

## Fuera De Alcance

- Cambiar el contrato publico de edicion, salvo que la implementacion lo demuestre necesario.
- Mover reglas al frontend.
- Crear reglas por nombres empresariales fijos.
- Desactivar duplicidad fuerte.

## Artefactos

- Prompt: `Docs/Architecture/Radicacion/TercerosRemitentes/PROMPT-BE-17-EDICION-PARCIAL-VALIDACION-REGLAS-TERCERO.md`
- OpenSpec: `openspec/changes/scrum-360-edicion-parcial-tercero/`
