# Riesgos Y Compatibilidad

## SCRUM-391

El riesgo residual es un ID ausente, tercero inexistente o usuario interno inactivo. En los tres casos se omite la referencia sin romper el preview visible. La lista blanca evita otras columnas o tipos cruzados; no cambian request, endpoint, códigos HTTP ni propiedades existentes.

| Riesgo | Mitigacion |
|---|---|
| Copia entre tipos distintos no modelada | El contrato actual solo trae `tipoDestino`; se usa tambien para origen. Extender con `tipoOrigen` si negocio lo exige. |
| Sobrescritura accidental en UI | Backend marca `sobrescribeValorExistente`; frontend debe confirmar antes de aplicar. |
| Duplicar SQL de detalle/estructura | No se agrega repository nuevo; se reutilizan servicios existentes. |
| Campos dinamicos no coinciden entre plantillas | Se reportan en `camposNoMapeados` con motivo. |
| Copiar identificadores internos | Se excluyen canonicos operativos en backend. |
| API local vieja durante E2E | La evidencia final se ejecuto contra endpoint disponible en `localhost:5000`; build actual paso antes de E2E. |

Compatibilidad:

- No rompe endpoints BE-01, BE-02 ni BE-03.
- No cambia contrato de query/detalle existentes.
- Agrega endpoint nuevo y DTOs nuevos.

## Rollback

Rollback tecnico:

- Revertir cambios en controller y DI de `DocuArchi.Api`.
- Revertir DTOs nuevos en `MiApp.DTOs`.
- Revertir modelos internos en `MiApp.Models`.
- Revertir servicio `Acciones/`, fachada y codigos `CONSULTA_PREVIA_COPIAR_*` en `MiApp.Services`.
- Retirar E2E y documentacion SCRUM-353 del coordinador.

Rollback funcional: ocultar o deshabilitar en frontend la accion `copiar_datos_radicado`; los endpoints BE-01/BE-02/BE-03 permanecen intactos.
