# Inventario quirúrgico de migración — Persistencia legacy a MultiMotor V2

## 1. Propósito

Este documento registra el backlog técnico que deberá convertirse posteriormente en prompts de migración. No autoriza iniciar la migración antes de que MultiMotor V2 supere el gate H1.

El inventario separa deliberadamente:

1. construcción y certificación de V2;
2. piloto de habilitación;
3. migración gradual de consumidores legacy;
4. retiro final de `DapperCrudEngine + QueryOptions` e `IDbConnectionFactory` legacy.

Cada prompt futuro deberá tomar una unidad funcional completa de este inventario, volver a validar sus archivos y preservar su frontera transaccional.

## 2. Alcance y corte del inventario

Fecha de corte: **2026-09-06**.

Repositorio inspeccionado: `MiApp.Repository/Repositorio/`.

Resultados reproducibles del corte:

| Métrica | Resultado |
|---|---:|
| Archivos C# en `MiApp.Repository/Repositorio` | 171 |
| Archivos con señal directa de persistencia legacy | 140 |
| Archivos que referencian `IDapperCrudEngine` | 120 |
| Archivos que referencian `IDbConnectionFactory` | 22 |
| Líneas aproximadas de los 140 candidatos | 37.582 |
| Motores requeridos para aceptar cada migración | MySQL 5.1, MySQL 8, SQL Server 2022 |

La detección de los 140 candidatos buscó `IDapperCrudEngine`, `IDbConnectionFactory`, `DapperCrudEngine` o `QueryOptions`. Las banderas de proveedor, transacción y SQL no constituyen una prueba semántica: sirven para priorizar revisión manual.

Antes de crear cada prompt se debe repetir el inventario, porque pueden haberse agregado o modificado archivos después del corte.

## 3. Decisiones vinculantes

- Aplicar `08-ADR-Seleccion-Dapper-Para-MultiMotor-V2.md`.
- Dapper continúa como detalle interno de infraestructura V2.
- Entity Framework queda fuera de esta iniciativa.
- No copiar la superficie completa de `DapperCrudEngine` a V2.
- No migrar archivo por archivo cuando varios archivos participan en la misma transacción.
- No mezclar V1 y V2 dentro de una frontera transaccional.
- Un único motor se selecciona al iniciar cada despliegue.
- Una migración solo termina cuando pasa la misma caracterización en los tres perfiles físicos.
- El código legacy permanece disponible para rollback hasta terminar la ventana de estabilización de la unidad.

## 4. Leyenda de clasificación

| Nivel | Significado | Tratamiento |
|---|---|---|
| B — Bajo | CRUD declarativo, lectura simple, sin señal transaccional ni de proveedor | Candidato a primeras olas y prompts agrupados pequeños |
| M — Medio | SQL `Raw*`, joins/subconsultas, archivo grande o varias tablas | Caracterización y revisión dialectal obligatorias |
| A — Alto | Conexión directa, proveedor explícito o transacción | Prompt propio por frontera funcional |
| C — Crítico | Orquestación transaccional, escritura documental/radicación o infraestructura compartida | Migrar al final, con rollback ensayado y aprobación arquitectónica |

Las columnas siguientes significan:

- **Prov.**: cantidad de archivos de la unidad con señal de proveedor o SQL dialectal conocida.
- **Tx**: cantidad con manejo explícito de conexión/transacción.
- **Raw**: cantidad con `RawSelect`, `RawConditions`, `SubQuery` o joins configurables detectados.

## 5. Registro maestro por unidad migrable

| ID | Unidad funcional | Archivos | LOC aprox. | Prov. | Tx | Raw | Riesgo | Ola propuesta |
|---|---|---:|---:|---:|---:|---:|---|---|
| MIG-001 | Account | 2 | 591 | 0 | 0 | 0 | B | 1 |
| MIG-002 | Administracion/Seguridad | 1 | 135 | 0 | 0 | 0 | B | 1 |
| MIG-003 | Autenticacion + Recovery | 2 | 450 | 0 | 0 | 0 | M | 2 |
| MIG-004 | Configuracion | 1 | 152 | 0 | 0 | 0 | B | 1 |
| MIG-005 | Docuarchi/Grupo y Usuario | 3 | 357 | 0 | 0 | 0 | B | 1 |
| MIG-006 | Home/Menu | 1 | 89 | 0 | 0 | 0 | B | 1 |
| MIG-007 | UI/MuiTable | 1 | 81 | 0 | 0 | 0 | B | 1 |
| MIG-008 | Workflow/BandejaCorrespondencia | 1 | 241 | 0 | 0 | 0 | B | 2 |
| MIG-009 | Workflow/Eventos y Grupo | 2 | 336 | 0 | 0 | 0 | B | 2 |
| MIG-010 | Workflow/Flujo | 1 | 154 | 0 | 0 | 1 | M | 2 |
| MIG-011 | Workflow/usuario | 7 | 1.057 | 1 | 0 | 0 | M | 3 |
| MIG-012 | Workflow/RutaTrabajo | 7 | 1.459 | 1 | 1 | 0 | A | 5 |
| MIG-013 | Workflow/Terminar | 9 | 1.199 | 2 | 2 | 6 | C | 6 |
| MIG-014 | Radicacion/Terminar | 1 | 153 | 0 | 0 | 1 | M | 5 |
| MIG-015 | Radicador/Configuracion | 1 | 172 | 0 | 0 | 0 | B | 2 |
| MIG-016 | Radicador/PlantillaRadicado | 10 | 2.153 | 0 | 0 | 2 | M | 3 |
| MIG-017 | Radicador/PlantillaValidacion | 7 | 2.331 | 0 | 0 | 5 | A | 4 |
| MIG-018 | Radicador/RelacionCamposRutaWorkflow | 1 | 168 | 0 | 0 | 1 | M | 4 |
| MIG-019 | Radicador/Usuario | 1 | 201 | 1 | 0 | 0 | A | 4 |
| MIG-020 | Radicador/ConsultaPrevia | 3 | 911 | 1 | 1 | 2 | C | 5 |
| MIG-021 | Radicador/Tramite — consultas/estado | 14 | 3.266 | 3 | 0 | 7 | A | 5 |
| MIG-022 | Radicador/Tramite — registrar entrada | 1 | 1.042 | 1 | 1 | 0 | C | 7 |
| MIG-023 | GestionCorrespondencia/Firmas | 2 | 152 | 0 | 0 | 2 | M | 3 |
| MIG-024 | GestionCorrespondencia/TiposRespuesta | 1 | 62 | 0 | 0 | 0 | B | 2 |
| MIG-025 | GestionCorrespondencia/PlantillaValidacion | 1 | 268 | 1 | 0 | 0 | A | 4 |
| MIG-026 | GestionCorrespondencia/GestionRespuesta | 7 | 3.036 | 1 | 1 | 6 | C | 6 |
| MIG-027 | GestorDocumental/ConfiguracionUpload | 1 | 137 | 0 | 0 | 1 | M | 3 |
| MIG-028 | GestorDocumental/Sede | 1 | 103 | 0 | 0 | 1 | M | 3 |
| MIG-029 | GestorDocumental/TipologiasDocumentales | 1 | 480 | 0 | 0 | 1 | M | 3 |
| MIG-030 | GestorDocumental/usuario | 4 | 1.048 | 0 | 0 | 2 | M | 4 |
| MIG-031 | GestorDocumental/Documentos | 3 | 541 | 0 | 0 | 1 | M | 4 |
| MIG-032 | GestorDocumental/Common/Audit | 1 | 233 | 0 | 1 | 0 | A | 5 |
| MIG-033 | GestorDocumental/PermisosVisorPdf | 1 | 674 | 0 | 1 | 0 | A | 5 |
| MIG-034 | GestorDocumental/Editor | 11 | 2.215 | 3 | 10 | 0 | C | 7 |
| MIG-035 | GestorDocumental/AlmacenamientoDocumental | 20 | 4.633 | 1 | 11 | 3 | C | 7 |
| MIG-036 | GestorDocumental/EliminarDocumento | 4 | 2.517 | 0 | 2 | 2 | C | 8 |
| MIG-037 | DocumentProcessing/Core | 1 | 472 | 0 | 0 | 0 | M | 4 |
| MIG-038 | DocumentProcessing/Ocr | 1 | 1.243 | 0 | 0 | 1 | A | 6 |
| MIG-039 | DocumentProcessing/Office | 1 | 1.019 | 0 | 0 | 1 | A | 6 |
| MIG-040 | DataAccess/DbConnectionFactory | 1 | 113 | 1 | 0 | 0 | C | 9 |
| MIG-041 | DataAccess/DapperCrudEngine | 1 | 1.938 | 1 | 1 | 1 | C | 9 |
| MIG-042 | Retiro de paquetes, DI, configuración y allowlist legacy | transversal | por medir | — | — | — | C | 10 |

La división de `Radicador/Tramite` en MIG-021 y MIG-022 es intencional: `RegistrarRadicacionEntranteRepository.cs` merece una migración aislada por tamaño y atomicidad. `DataAccess` no se migra primero: se retira después de comprobar que no quedan consumidores.

## 6. Manifiesto de archivos por unidad

### MIG-001 a MIG-007 — unidades hoja

- MIG-001: `Account/EmpresaGestionDocumentalR.cs`, `Account/GestorModuloR.cs`.
- MIG-002: `Administracion/Seguridad/Rbac/IRbacPermissionRepository.cs`.
- MIG-003: `Autenticacion/SecondFactorChallengeRepository.cs`, `Autenticacion/Recovery/RecoverTokenConsumedRepository.cs`.
- MIG-004: `Configuracion/SolicitaListaEstructuraConfiguracionPlantillaRadicacionRepository.cs`.
- MIG-005: `Docuarchi/Grupo/RelacionUsuGrupR.cs`, `Docuarchi/Usuario/LogUsuarioDR.cs`, `Docuarchi/Usuario/UsuariosDAR.cs`.
- MIG-006: `Home/Menu/MenuR.cs`.
- MIG-007: `UI/MuiTable/UiTableConfigRepository.cs`.

### MIG-008 a MIG-013 — Workflow

- MIG-008: `Workflow/BandejaCorrespondencia/WorkflowRouteColumnConfigRepository.cs`.
- MIG-009: `Workflow/Eventos/ScriptActividadesR.cs`, `Workflow/Grupo/GruposWorkflowR.cs`.
- MIG-010: `Workflow/Flujo/SolicitaDatosActividadInicioFlujoRepository.cs`.
- MIG-011: `Workflow/usuario/CambiarPasswordWorkflow.cs`, `IntervaloAlarmasUsuarioR.cs`, `LogUsuarioR.cs`, `PermisosUsuarioWorkflowR.cs`, `SolicitaConfiguracionListaUsuarioWorkflowRepository.cs`, `UsuarioWorkflowR.cs`, `WfPerfilDiagramadorR.cs`.
- MIG-012: `Workflow/RutaTrabajo/RegistroRadicadoTareaWorkflowRepository.cs`, `SolicitaCamposListaGestionCorrespondenciaRepository.cs`, `SolicitaEstructuraConfiguracionListadoRutaRepository.cs`, `SolicitaEstructuraRutaWorkflowRepository.cs`, `SolicitaExistenciaRadicadoRutaWorkflowRepository.cs`, `SolicitaGabineteRadicadoWorkflowRepository.cs`, `WorkflowRouteLookupRepository.cs`.
- MIG-013: `Workflow/Terminar/DapperCrudWorkflowTransitionStores.cs`, `SqlServerWorkflowTransitionUnitOfWork.cs`, `TransitionConnectorRepository.cs`, `WorkflowActivityMetadataRepository.cs`, `WorkflowRadicacionPreparationRepository.cs`, `WorkflowSuccessorDestinationRepository.cs`, `WorkflowTerminationPreparationTaskRepository.cs`, `WorkflowTransitionUnitOfWork.cs`, `WorkflowVirtualDestinationRepository.cs`.

Archivos adyacentes de SCRUM-377 que deben revisarse junto con MIG-013 aunque no todos entren en el filtro legacy: dialectos MySQL/SQL Server, topology gate, metadata readers, idempotency y stores de transición. El objetivo no es reimplementar su comportamiento, sino convergerlos hacia los contratos V2 sin perder atomicidad ni idempotencia.

### MIG-014 a MIG-022 — Radicación

- MIG-014: `Radicacion/Terminar/RadicationCompletionPolicyRepository.cs`.
- MIG-015: `Radicador/Configuracion/ConfiguracionPlantillaRepository.cs`.
- MIG-016: los 10 archivos de `Radicador/PlantillaRadicado/`: `CamposDinamicosPlantillaRepository.cs`, `DetallePlantillaRadicadoR.cs`, `PermisosPlantillaR.cs`, `RaRadEstadosModuloRadicacionR.cs`, `RaRadTipoRadicacionR.cs`, `RaScriptActividadesR.cs`, `RaValoresCamposSeleccionPlantillaRadicadoR.cs`, `SolicitaAutoCompleteTokenExpedienteRadicadoRepository.cs`, `SolicitaAutoCompleteTokenRadicadoRepository.cs`, `SystemPlantillaRadicadoR.cs`.
- MIG-017: los 7 archivos de `Radicador/PlantillaValidacion/`: `CamposPlantillaValidacionR.cs`, `IPlantillaValidacionR.cs`, `RelacionScriptPlantillaR.cs`, `RelCamposValRadicR.cs`, `TercerosDuplicidadReglasRepository.cs`, `TercerosPlantillaUbicacionRepository.cs`, `TercerosPlantillaValidacionRepository.cs`.
- MIG-018: `Radicador/RelacionCamposRutaWorklflow/RelacionCamposRutaWorklflowRepository.cs` — conservar el nombre físico actual aunque contenga la grafía `Worklflow`.
- MIG-019: `Radicador/Usuario/PerfilarUsuarioRadicadorR.cs`.
- MIG-020: `Radicador/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionRepository.cs`, `Estructura/ConsultaPreviaRadicadoEstructuraRepository.cs`, `Query/ConsultaPreviaRadicadoRepository.cs`.
- MIG-021: `Radicador/Tramite/EnviarRadicadoPendienteRepository.cs`, `FlujosRelacionadosTramiteRepository.cs`, `ListaDiasFeriadosTramiteRepository.cs`, `ListaRadicadosPendientesRepository.cs`, `RadicacionPendienteEstadoActivoRepository.cs`, `RadicacionPendientesContadorRepository.cs`, `RaRestriRelacionTramiteR.cs`, `RotuloRadicacionRepository.cs`, `TipoDocEntranteR.cs`, `TomarRadicadoPendienteRepository.cs`, `TotalDiasVencimientoTramiteRepository.cs`, `ValidaCamposDinamicosUnicosRadicacionRepository.cs`, `ValidaDimensionCamposRepository.cs`, `ValidaTipoCamposRepository.cs`.
- MIG-022: `Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs`.

### MIG-023 a MIG-026 — Gestión de correspondencia

- MIG-023: `GestionCorrespondencia/Firmas/SolicitaListaFirmasAutorizadasDocumentoRepository.cs`, `SolicitaListaFirmasPermitidasSolicitudAprobacionRepository.cs`.
- MIG-024: `GestionCorrespondencia/TiposRespuesta/SolicitaListaTiposRespuestaRepository.cs`.
- MIG-025: `GestionCorrespondencia/PlantillaValidacion/SolicitaCorreoElectronicoRemitente/SolicitaCorreoElectronicoRemitenteRepository.cs`.
- MIG-026: `GestionCorrespondencia/GestionRespuesta/Core/RespuestaRadicadoAnexoWriteRepository.cs`, `SolicitaDocumentosAdjuntosRespuestaRadicadoRepository.cs`, `SolicitaEstructuraRespuestaIdTareaRepository.cs`; y bajo `AgentContext/ContextoHistorico/`: `IRespuestaHistoricalBackfillSourceRepository.cs`, `IRespuestaHistoricalContextPersistenceRepository.cs`, `IRespuestaHistoricalContextReadRepository.cs`, `IRespuestaHistoricalIncrementalSourceRepository.cs`.

### MIG-027 a MIG-036 — Gestión documental

- MIG-027: `GestorDocumental/ConfiguracionUpload/SolicitaEstructuraConfiguracionUploadNameProcesoRepository.cs`.
- MIG-028: `GestorDocumental/Sede/SedeEmpresaR.cs`.
- MIG-029: `GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRepository.cs`.
- MIG-030: `GestorDocumental/usuario/CambiarPasswordRemitenteInterno.cs`, `RemitDestInternoPerfilProduccionR.cs`, `RemitDestInternoR.cs`, `UsuarioCaracterizacionRepository.cs`.
- MIG-031: `GestorDocumental/Documentos/FirmaElectronica/IFirmaElectronicaDocumentoRepository.cs`, `ListaDocumentosRadicados/IListaDocumentosRadicadosRepository.cs`, `ReemplazoPdf/IReemplazoPdfDocumentLocationRepository.cs`.
- MIG-032: `GestorDocumental/Common/Audit/ILogDocuarchiRepository.cs`.
- MIG-033: `GestorDocumental/PermisosVisorPdf/IPermisosVisorPdfRepository.cs`.
- MIG-034: los 11 archivos de `GestorDocumental/Editor/`: `GuardaEditorDocumentContextRepository.cs`, `GuardaEditorDocumentRepository.cs`, `GuardaEditorImageRepository.cs`, `LimpiezaEditorImagesRepository.cs`, `SincronizaEditorDocumentImagesRepository.cs`, `SolicitaEditorContextDefinitionRepository.cs`, `SolicitaEditorDocumentByContextRepository.cs`, `SolicitaEditorDocumentByIdRepository.cs`, `TemplateContextRulesRepository.cs`, `TemplateDefinitionsRepository.cs`, `TemplateTokensRepository.cs`.
- MIG-035: los 20 candidatos bajo `GestorDocumental/AlmacenamientoDocumental/`, distribuidos en `CabinetIndexProviders`, `Compensation`, `Descriptors`, `Disk`, `Expediente`, `ExpedienteXml`, `Extension`, `Gabinete`, `GabineteMetadata`, `IndiceElectronico`, `Inventario`, `StorageRoute`, `SystemOptions`, `SystemStorage` y `UnidadConservacion`.
- MIG-036: `GestorDocumental/EliminarDocumento/IStorageDeleteCompensationRepository.cs`, `IStorageDeleteLookupRepository.cs`, `IStorageDeleteWriteRepository.cs`, `IWorkflowDeleteRelationRepository.cs`.

Detalle cerrado de MIG-035:

- `CabinetIndexProviders/Radicacion/IRadicacionDocumentoOrigenIndexRepository.cs`.
- `CabinetIndexProviders/Radicacion/IRadicacionExpedienteValueRepository.cs`.
- `CabinetIndexProviders/Radicacion/IRadicacionLegacySourceRepository.cs`.
- `Compensation/IStorageDbCompensationRepository.cs`.
- `Descriptors/IStorageDescriptorCatalogRepository.cs`.
- `Disk/StorageDiskQuotaRepository.cs`.
- `Expediente/IClaseDocumentoLegacyRepository.cs`.
- `Expediente/IExpedienteLegacyRepository.cs`.
- `Expediente/IExpedienteRepository.cs`.
- `Expediente/IUnidadConservacionLegacyRepository.cs`.
- `ExpedienteXml/IExpedienteIndiceXmlRepository.cs`.
- `Extension/IStorageExtensionRepository.cs`.
- `Gabinete/IGabineteStorageRepository.cs`.
- `GabineteMetadata/IStorageGabineteMetadataRepository.cs`.
- `IndiceElectronico/IIndiceElectronicoRepository.cs`.
- `Inventario/IInventarioDocumentalRepository.cs`.
- `StorageRoute/StorageRouteRepository.cs`.
- `SystemOptions/StorageSystemOptionsRepository.cs`.
- `SystemStorage/SystemStorageRepository.cs`.
- `UnidadConservacion/IUnidadConservacionRepository.cs`.

### MIG-037 a MIG-039 — Procesamiento documental

- MIG-037: `DocumentProcessing/Core/DocumentProcessingRepository.cs`.
- MIG-038: `DocumentProcessing/Ocr/Configuration/OcrConfigurationRepository.cs`.
- MIG-039: `DocumentProcessing/Office/Configuration/OfficeConfigurationRepository.cs`.

### MIG-040 a MIG-042 — retiro de infraestructura legacy

- MIG-040: `DataAccess/DbConnectionFactory.cs`.
- MIG-041: `DataAccess/DapperCrudEngine.cs`.
- MIG-042: registros DI legacy, configuración `DbEngine`, paquetes que queden sin consumidores, pruebas legacy reemplazadas y allowlist CI.

## 7. Hotspots que requieren prompt propio

| Hotspot | Evidencia | Razón para aislarlo |
|---|---|---|
| `DapperCrudEngine.cs` | ~1.938 LOC; proveedor, transacción y `QueryOptions` | Infraestructura compartida; retirar únicamente al final |
| `RegistrarRadicacionEntranteRepository.cs` | ~1.042 LOC; conexión/transacción directa | Frontera funcional crítica de radicación |
| `Workflow/Terminar` | adaptadores MySQL/SQL Server, UoW e idempotencia existentes | Riesgo de duplicar V2 o degradar SCRUM-377 |
| `GestorDocumental/Editor` | 11 archivos; 10 con señal transaccional; 3 de proveedor | Escrituras coordinadas y plantillas |
| `AlmacenamientoDocumental` | 20 archivos; 11 transaccionales | Metadatos, compensación y filesystem deben conservar coherencia |
| `EliminarDocumento` | ~2.517 LOC; escritura, compensación y relación workflow | Operación irreversible con múltiples participantes |
| `GestionRespuesta` | ~3.036 LOC; históricos, escritura y SQL configurable | Backfill e incremental comparten datos y consistencia |
| OCR/Office configuration | >1.000 LOC cada uno | Archivos extensos con configuración dinámica |

## 8. Orden de migración y gates

Los casos con `BEGIN/COMMIT/ROLLBACK` tienen una priorización transversal definida en `10-Priorizacion-Prompts-Casos-Atomicos-BEGIN.md`. Cuando una ola general contradiga esa priorización, prevalece el documento de atomicidad para determinar precondiciones y orden técnico.

```mermaid
flowchart LR
    H1[H1: V2 habilitada] --> O1[Ola 1: hojas simples]
    O1 --> O2[Ola 2: lecturas/configuración]
    O2 --> O3[Olas 3-4: SQL configurable]
    O3 --> O4[Olas 5-6: workflow y respuestas]
    O4 --> O5[Ola 7: radicación/editor/storage]
    O5 --> O6[Ola 8: eliminación]
    O6 --> O7[Olas 9-10: retiro legacy]
```

Cada unidad pasa por los estados:

`Inventariada → Caracterizada → Diseñada → Implementada → Certificada 3 motores → Habilitada → Estabilizada → Legacy retirado`.

No puede avanzar a “Legacy retirado” mientras otra unidad comparta su contrato, conexión o frontera transaccional.

## 9. Plantilla mínima para los prompts futuros

Cada prompt de migración deberá indicar:

1. ID y archivos exactos de la unidad.
2. dependencias entrantes y salientes comprobadas en el corte actualizado;
3. métodos públicos y comportamientos que deben caracterizarse antes del cambio;
4. tablas, vistas, procedimientos y SQL dialectal utilizado;
5. frontera de conexión/transacción, commit, rollback, compensación e idempotencia;
6. contrato V2 destino y adaptadores requeridos;
7. estrategia de coexistencia y rollback;
8. pruebas unitarias, focales, contractuales y físicas en los tres perfiles;
9. límites de rendimiento y observabilidad;
10. documentación y evidencia del gate;
11. prohibición de ampliar `DapperCrudEngine` o crear nuevos consumidores legacy;
12. condición explícita para eliminar el camino V1 de la unidad.

## 10. Definición de terminado por migración

Una unidad solo se considera migrada cuando:

- sus consumidores usan contratos V2;
- no mezcla V1 y V2 dentro de su transacción;
- conserva resultados, errores funcionales y atomicidad caracterizados;
- pasa en MySQL 5.1, MySQL 8 y SQL Server 2022 físicos;
- no filtra Dapper ni tipos de proveedor fuera de infraestructura;
- no incorpora Entity Framework;
- tiene rollback ensayado;
- terminó su ventana de estabilización;
- se eliminaron referencias legacy exclusivas de la unidad;
- el inventario se actualizó con evidencia y fecha.

## 11. Riesgos de lectura del inventario

- Un archivo llamado `I...Repository.cs` puede contener interfaz e implementación; el nombre no reduce el riesgo.
- La ausencia de una bandera automática no prueba portabilidad del SQL.
- Los 31 archivos C# de `Repositorio` no incluidos en los 140 candidatos deben revisarse como dependencias adyacentes; algunos son dialectos, contratos o composición ya especializada.
- Los conteos de líneas solo orientan el tamaño; complejidad transaccional y acoplamiento funcional pesan más.
- No debe crearse un prompt único para los 140 archivos: eliminaría la reversibilidad y haría imposible atribuir regresiones.

## 12. Próximo artefacto, después de H1

Cuando H1 esté aprobado, crear una carpeta separada `PromptMigracion/` y generar prompts siguiendo las olas de este inventario. El primer prompt deberá volver a ejecutar el escaneo, reconciliar altas/bajas respecto a este corte y proponer el piloto de migración entre MIG-001, MIG-002, MIG-004, MIG-005, MIG-006 o MIG-007.

No generar todavía prompts de hotspots críticos hasta que las primeras olas hayan validado el patrón de migración y rollback.
