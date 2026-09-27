# Modelo De Requerimientos

| ID | Requerimiento | Criterio testable |
|---|---|---|
| RF-01 | El contrato `estado-activo` expone `ContextoDocumental.TipoPlantillaTramite` cuando hay activo. | Contract test serializa el DTO y verifica el campo. |
| RF-02 | `tipo_plantilla_radicado=1` retorna `RADICACION ENTRANTE`. | Service test parametrizado. |
| RF-03 | `tipo_plantilla_radicado=2` retorna `RADICACION SALIENTE`. | Service test parametrizado. |
| RF-04 | Valores null, 0 u otros retornan null sin inventar direccion. | Service test parametrizado. |
| RF-05 | `IdTipoTramite` conserva fuente `tipo_doc_entrante.tipo_tramite`. | Service/repository tests y E2E read-only. |
| RNF-01 | El cambio es read-only y compatible. | No hay controller nuevo, no hay SQL mutante, no hay endpoint nuevo. |

## Actor

- Frontend de Radicacion autenticado con JWT.

## Precondiciones

- JWT valido con `defaulalias` y `usuarioid`.
- El usuario gestion resuelve usuario radicador.
- Existe plantilla default de radicacion.

## Resultados

- Con activo: `ContextoDocumental.TipoPlantillaTramite` contiene direccion canonica o null.
- Sin activo: `ContextoDocumental` permanece null.
