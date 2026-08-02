# SCRUM-360 - Edicion parcial y validacion selectiva de reglas de tercero

## Objetivo

Corregir la politica de edicion de terceros/remitentes para que duplicidad y homonimia no se evalúen como si todos los campos hubieran cambiado.

El backend debe cargar el registro actual, comparar contra el payload recibido y ejecutar solo las reglas cuyos campos participantes realmente cambiaron.

## Problema

Si el usuario solo cambia un campo como correo electronico, el flujo de edicion no debe disparar homonimia por nombre ni duplicidad por identificacion cuando esos campos no cambiaron.

## Diagnostico E2E Real 2026-08-02

Se ejecuto una prueba real contra `PUT /api/PlantillaRadicado/terceros/7` con el registro EMSA existente:

- `id_dest_ext`: `7`
- `Nombre_Remitente`: `EMSA`
- `IDENTIFICACION`: `8920022106`

El request mantuvo nombre e identificacion sin cambio y envio valores de ubicacion. El backend respondio `409 TERCEROS_DUPLICIDAD_DETECTADA` por `IDENTIFICACION`.

La matriz E2E posterior tambien confirmo que payloads parciales con solo `Municipio` o solo `CORREO_ELECTRONICO` responden `400 TERCEROS_EDITAR_REQUIRED_FIELD` por requeridos ya persistidos.

Conclusion post-fix: el bug quedo corregido en los dos puntos del flujo. La edicion valida requeridos contra valores efectivos, filtra reglas por campos realmente modificados y evita persistir campos equivalentes enviados en payload completo.

## Alcance

- Edicion de terceros/remitentes.
- Reglas configurables de duplicidad y homonimia.
- Comparacion backend contra valores persistidos.
- Valores efectivos para reglas compuestas.
- Pruebas focales y E2E real.
- Pruebas E2E reales de regresion para municipio-only, correo-only, payload completo con campos de regla sin cambio, payload sin cambios reales, identificacion duplicada, nombre homonimo y forma cruda enviada por frontend.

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
