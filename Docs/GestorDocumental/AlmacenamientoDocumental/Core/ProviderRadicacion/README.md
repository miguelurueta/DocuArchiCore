# Provider RADICACION

Esta carpeta agrupa la linea documental de implementacion del provider `RADICACION` para Cabinet Index Providers.

El objetivo es que `Docs/GestorDocumental/AlmacenamientoDocumental/Core/` pueda crecer con otros providers sin mezclar SCRUMs, diagramas ni contratos especificos de RADICACION.

## Paquetes

| SCRUM | Proposito |
|---|---|
| `SCRUM-278-contrato-proveedor-radicacion/` | Contrato base del provider, envelope y ownership inicial. |
| `SCRUM-279-fuentes-provider-radicacion/` | Fuentes de datos RADICACION, documento origen y repositorios read-only. |
| `SCRUM-280-trd-provider-radicacion/` | Herencia TRD y campos de expediente. |
| `SCRUM-281-merge-validacion-campos-gobernados/` | Merge, validacion y campos gobernados por frontend/provider. |
| `SCRUM-282-integracion-provider-radicacion/` | Integracion final con almacenamiento, E2E, frontend, prompts y diagramas especializados. |

## Documento operativo principal

Para integracion frontend usar:

`SCRUM-282-integracion-provider-radicacion/Integracion-Frontend/README.md`

Para arquitectura del componente provider usar:

`SCRUM-282-integracion-provider-radicacion/Diagramas/Provider-RADICACION/README.md`

Para arquitectura de integracion con almacenamiento usar:

`SCRUM-282-integracion-provider-radicacion/Diagramas/Integracion-Almacenamiento/README.md`
