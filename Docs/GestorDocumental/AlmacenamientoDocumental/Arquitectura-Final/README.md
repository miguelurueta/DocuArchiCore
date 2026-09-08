# Arquitectura Final - StorageEngine

## Uso de esta carpeta
- **Raiz de `Arquitectura-Final`**: documentos finales publicables por SCRUM y cierre integral de StorageEngine.
- **`Historico-Evolucion`**: documentos de arquitectura de iteraciones previas (`SCRUM-163..191` no finales de cierre).
- **`PlantUML`**: fuentes UML consolidadas del cierre final.

## Fuente principal para revision
1. `SCRUM-189-Documento-Maestro-StorageEngine.md`
2. `SCRUM-189-Arquitectura-Integral-StorageEngine.md`
3. `SCRUM-189-Diagramas-StorageEngine.md`
4. `SCRUM-189-Arquitectura-Cierre-Integral.md`

## Evolución incluida
- Se incorporó actualización post-cierre `SCRUM-193` (compensación DB post-fallo físico).
- Nuevo PlantUML de secuencia:
  - `PlantUML/SCRUM-189/Sequence-SCRUM-193-DbCompensation-PostPhysicalFailure.puml`
- Se incorporó actualización `SCRUM-234` de normalización enterprise de errores `STO-*`.
- Documentación asociada:
  - `../StorageEngine/SCRUM-234-Normalizacion-Errores-Almacenamiento.md`
  - `../StorageEngine/SCRUM-234-Catalogo-Codigos-Error-Almacenamiento.md`
  - `../StorageEngine/SCRUM-234-Integracion-Frontend-Errores-Almacenamiento.md`
  - `../StorageEngine/SCRUM-234-Pruebas-Errores-Almacenamiento.md`
  - `../StorageEngine/SCRUM-234-Observabilidad-Errores-Almacenamiento.md`
- Se incorporó actualización `SCRUM-250` de anexos de respuesta en StorageEngineV2:
  - `StorageTransactionCoordinator` inserta opcionalmente `ra_anexos_respuesta` antes del commit.
  - `AnexoRespuesta` es opcional; si no se envía, el flujo previo se conserva.
  - `NombreArchivo` viene del frontend, se valida y se trunca a 120 antes de persistir.
  - Limpieza temporal post-consumo: el upload completado se elimina después de almacenamiento físico exitoso; los `chunks` se limpian al completar.
- Documentación asociada:
  - `SCRUM-250-Documento-Tecnico-Publicable-AnexosRespuesta.md` (fuente principal publicable)
  - `SCRUM-250-Integracion-Frontend-AnexosRespuesta.md`
  - Soporte no final: `../StorageEngine/SCRUM-250-*`
- Nuevo PlantUML de secuencia:
  - `PlantUML/SCRUM-189/Sequence-SCRUM-250-AnexosRespuesta.puml`
- Se incorporó actualización `SCRUM-267` de contrato estable para Cabinet Index Providers:
  - `CabinetIndexSeed` opcional en el contrato de almacenamiento.
  - `ProviderKey + Version` se valida contra `StorageCabinetIndexProviders:Providers`.
  - `StorageCabinetIndexPolicyResolver` no contiene providers hardcodeados.
  - `StorageContext.EffectiveCamposIndexacion` queda como fuente interna final de indices.
- Documentación asociada:
  - `SCRUM-267-Documento-Tecnico-Publicable-CabinetIndexSeed.md`
  - Soporte no final: `../StorageEngine/SCRUM-267-*`
- Nuevo PlantUML de secuencia:
  - `PlantUML/SCRUM-189/Sequence-SCRUM-267-CabinetIndexSeed.puml`
- Se incorporó actualización `SCRUM-302` de contrato de salida versionado por bloques:
  - El request de almacenamiento no cambia.
  - La respuesta exitosa expone `data.Documento` como bloque obligatorio.
  - `data.AnexoRespuesta`, `data.Indice` y `data.Workflow` son bloques opcionales segun evidencia del flujo.
  - `meta.ResponseVersion` queda en `1.1`.
  - Para frontend, el identificador resultante se lee desde `data.Documento.IdAlmacen`.
- Documentación asociada:
  - `SCRUM-250-Integracion-Frontend-AnexosRespuesta.md` se actualiza con el contrato de salida vigente.
  - `SCRUM-250-Documento-Tecnico-Frontend-AnexosRespuesta-Workflow.md` contiene el caso especifico workflow/RADICACION.
  - `../StorageEngine/SCRUM-302-extension-contrato-almacenamiento/`
- Se incorporó actualización `SCRUM-331` de politica configurable de paginas por carpeta:
  - `StorageIdentityPolicy` conserva `NUMPAG_CARP` como paginas acumuladas y operador legacy `>`.
  - `StorageEngine:FolderPolicy` permite configurar `MaxPaginasPorCarpeta`; default tecnico 230 y recomendado operativo 700.
  - `MaxNumeroCarpeta` bloquea carpeta superior a 99999.
  - `WarnNumeroCarpetaDesde` activa warning operacional desde la capa `StorageIdentityAllocator`.
  - No cambia contrato API, frontend, delete ni estructura fisica de carpetas.
- Documentación asociada:
  - `../Core/SCRUM-331-politica-configurable-paginas-carpeta/`
