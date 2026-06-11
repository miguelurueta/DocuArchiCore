## Why

La API de almacenamiento ya tiene un contrato amplio con contexto documental comun
(`Inventario`, `Trd`, `Expediente`, `Workflow`, `AnexoRespuesta`,
`CamposIndexacion`, documentos temporales, full text y paginacion). Si cada
Cabinet Index Provider agrega sus parametros al contrato raiz, el contrato queda
acoplado a RADICACION, WORKFLOW, PQRS y futuros modulos.

SCRUM-267 define una extension estable y backward-compatible para permitir
parametros especializados por provider sin romper consumidores actuales ni mover
datos comunes fuera del contrato existente.

## What Changes

- Agregar `CabinetIndexSeed` como envelope opcional al request actual de
  almacenamiento documental.
- Construir internamente `CabinetIndexProviderExecutionContext` como:
  `CommonContext` desde el contrato actual + `SpecializedPayload` desde
  `CabinetIndexSeed.Payload`.
- Mantener los datos comunes en su ubicacion actual; `Payload` solo transporta
  parametros especializados que no existen en el contrato comun.
- Validar envelope, version semver, payload, provider unico y campos efectivos
  antes de cualquier transaccion.
- Generar `StorageContext.CabinetIndexResolution` como auditoria de resolucion y
  `StorageContext.EffectiveCamposIndexacion` como fuente interna final de campos
  de indexacion.
- Aplicar `FieldOwnershipPolicy` para resolver conflictos entre
  `CamposIndexacion` del request y campos construidos por provider.
- Documentar, probar y cubrir E2E el flujo con y sin `CabinetIndexSeed`.

## Out Of Scope

- Implementar un provider funcional especifico de RADICACION, WORKFLOW o PQRS.
- Crear repositorios de negocio por provider.
- Crear SQL nuevo o consultas Dapper especificas para modulos.
- Agregar endpoints nuevos.
- Cambiar nombres o eliminar propiedades actuales del contrato.
- Resolver indices dentro de `StorageTransactionCoordinator`.
- Persistir datos durante la resolucion del provider.

## Capabilities

### New Capabilities

- `jira-scrum-267`: Extension estable del contrato de almacenamiento para
  Cabinet Index Providers mediante `CabinetIndexSeed`, `CommonContext`,
  `SpecializedPayload`, `FieldOwnershipPolicy` y campos efectivos.

### Modified Capabilities

- Ninguna capacidad existente se elimina. El contrato actual se mantiene
  compatible.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-267
- OpenSpec change path:
  `openspec/changes/scrum-267-implementacion-extension-contrato-amacen/`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
- Context reference: `openspec/context/multi-repo-context.md`
- Documentacion tecnica afectada:
  `Docs/Architecture/Almacenamiento/CabinetIndexProviders/`
