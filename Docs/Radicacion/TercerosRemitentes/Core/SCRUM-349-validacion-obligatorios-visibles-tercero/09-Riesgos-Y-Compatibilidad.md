# Riesgos Y Compatibilidad

## Compatibilidad

El cambio es compatible hacia atras:

- No modifica payloads.
- No modifica respuestas.
- No modifica codigos HTTP.
- No modifica claims.
- No modifica metadata expuesta al formulario.
- No modifica persistencia ni estructura fisica de tablas.

## Riesgos

| Riesgo | Mitigacion |
|---|---|
| Exigir campos no visibles bloquea usuarios | Regla corregida con `Visible_Campo == 1` |
| Relajar validacion de campos no permitidos | Whitelist existente se conserva |
| Permitir cambios de primary key | Filtro de primary key se conserva |
| Divergencia backend/frontend | Documento frontend declara contrato estable y regla alineada |
| Traer deuda legacy | Se migra solo regla funcional, no WebForms/ASMX/controles |

## Decision Sobre Repository

No se modifica `CamposPlantillaValidacionR` porque ya entrega los dos datos necesarios para la regla:

- `Visible_Campo`
- `Obligatorio_Campo`

Cambiar el query sin evidencia agregaria riesgo innecesario.

## Rollback

Rollback de codigo:

- Revertir el cambio en `ValidateCamposGuardar` que agrega `x.Visible_Campo == 1`.

Rollback operativo de E2E:

- La prueba restaura `Visible_Campo_pqr` y `Obligatorio_Campo` en `finally`.
- Si una ejecucion se interrumpe fuera de Node, restaurar manualmente el campo reportado en `Tools/e2e-agent/reports/scrum-349-terceros-obligatorio-oculto-live/summary.json`.

Rollback de despliegue:

- Volver al paquete anterior de `MiApp.Services`.
- No requiere rollback de DB, DTO, controller ni frontend.
