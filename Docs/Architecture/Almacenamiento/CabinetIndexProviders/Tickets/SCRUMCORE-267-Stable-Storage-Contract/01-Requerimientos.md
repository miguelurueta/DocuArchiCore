# SCRUM-267 - Requerimientos

## Objetivo

Agregar `CabinetIndexSeed` como envelope opcional al contrato de almacenamiento
para habilitar parametros especializados de Cabinet Index Providers sin crecer
el contrato raiz por cada modulo.

## Reglas

- `CabinetIndexSeed` es opcional.
- El request actual sin seed conserva compatibilidad.
- `Payload` solo transporta parametros especializados del provider.
- Datos comunes como `Trd`, `Expediente`, `Workflow`, `AnexoRespuesta` e
  `Inventario` permanecen en el contrato actual.
- `ProviderKey` es hint para policy resolution, no seleccion directa.
- `EffectiveCamposIndexacion` es la fuente interna final.

## No Alcance

- No implementar provider RADICACION real.
- No crear repositorios de negocio.
- No crear endpoints nuevos.
- No resolver indices dentro de `StorageTransactionCoordinator`.
