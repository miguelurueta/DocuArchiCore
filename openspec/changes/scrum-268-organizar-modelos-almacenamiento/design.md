## Context

- Jira issue key: SCRUM-268
- Jira summary: ORGANIZAR-MODELOS-ALMACENAMIENTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-268

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

PROMPT ARQUITECTÓNICO — TECHDEBT SCRUMCORE-[ID] — ORGANIZAR MODELOS RAÍZ DE ALMACENAMIENTODOCUMENTAL EN SUBCARPETAS POR SUBDOMINIO (ENTERPRISE FINAL — Structural Refactor + Namespace Governance + Reflection Safety + Zero Functional Change) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ TIPO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Deuda técnica / Refactor estructural controlado ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ESPERADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actúa como Arquitecto de Software Senior .NET especialista en: StorageEngineV2 Clean Architecture Namespace Governance Assembly Scanning Reflection Safety Dependency Analysis Large Scale Refactors Runtime Validation Observabilidad Técnica Testing Enterprise E2E Validation Documentación Técnica ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Organizar los modelos ubicados directamente en: MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/ clasificándolos por subdominio funcional. Este ticket es exclusivamente estructural. NO debe introducir: ✔ cambios funcionales ✔ cambios de comportamiento ✔ cambios de contratos ✔ cambios de endpoints ✔ cambios de SQL ✔ cambios de negocio ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PRINCIPIO ARQUITECTÓNICO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Organización física
≠
Cambio funcional El resultado esperado es: Misma funcionalidad
+
Mejor organización
+
Namespaces coherentes
+
Mayor mantenibilidad ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ FUERA DE ALCANCE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PROHIBIDO: ❌ crear endpoints ❌ modificar DTOs públicos ❌ modificar contratos JSON ❌ modificar repositories ❌ modificar SQL ❌ modificar lógica StorageEngine ❌ modificar reglas de negocio ❌ cambiar nombres de clases ❌ cambiar nombres de propiedades ❌ cambiar constructores ❌ cambiar visibilidad ❌ eliminar modelos ❌ reorganizar carpetas existentes ❌ mezclar con tickets funcionales ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ INVENTARIO OBLIGATORIO PREVIO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ANTES de mover cualquier archivo: Generar inventario completo de: MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/ Listar: Archivo
Clase
Namespace actual
Dependencias
Destino propuesto Regla: Si aparece un modelo NO listado en este ticket: Debe clasificarse
o
Debe justificarse su permanencia PROHIBIDO: Mover únicamente la lista inicial sin validar la carpeta real. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ESTRUCTURA EXISTENTE QUE DEBE CONSERVARSE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ NO modificar: CabinetIndexProviders
Enums
Exceptions
Expediente
ExpedienteXml
Inventario
Metadata
Physical
TemporaryUpload ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ NUEVAS SUBCARPETAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear únicamente si son necesarias: Core

Validation

Options

Identity

DiskQuota

Gabinete

IndiceElectronico

AnexosRespuesta

Workflow

Compensation

Preindex

Xml

Naming ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ASIGNACIÓN PROPUESTA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Core AlmacenarDocumentoCommand.cs
AlmacenarDocumentoResult.cs
StorageContext.cs
StoragePlanModel.cs
StorageTransactionResult.cs
StorageError.cs Validation StorageValidationResult.cs
StorageExtensionClassificationModel.cs Options StorageOptionsModel.cs
StorageResolvedOptionsModel.cs
StorageResolvedDescriptorsModel.cs
StorageSystemOptionsModel.cs
StorageMetadataOptions.cs
StoragePathOptions.cs Identity StorageIdentityModel.cs
StorageIdentityReservationResult.cs
StorageIdempotencyModel.cs
SystemStorageRow.cs DiskQuota DiskQuotaStatusModel.cs
DiskQuotaUpdateModel.cs
StoragePhysicalStatusModel.cs Gabinete GabineteInsertModel.cs
GabineteMetadataResult.cs
GabineteFieldMetadata.cs
StoragePhysicalColumnMetadata.cs IndiceElectronico IndiceElectronicoInsertModel.cs
IndiceElectronicoCalculationResult.cs AnexosRespuesta StorageAnexoRespuestaExistingRow.cs
StorageAnexoRespuestaMutationReport.cs
StorageAnexoRespuestaParentValidationRow.cs
StorageAnexoRespuestaSchemaColumnRow.cs Workflow WorkflowStorageLogModel.cs
WorkflowStorageLogBuildResult.cs Compensation StorageCompensationPlan.cs
StorageCompensationDbPlan.cs
StorageCompensationDbResult.cs Preindex StoragePreindexFile.cs
StoragePreindexResult.cs Xml StorageXmlModel.cs Naming StorageNamingResult.cs ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ MOVER A CARPETAS EXISTENTES ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ InventarioInsertModel.cs
→ Inventario

StorageMetadataModel.cs
→ Metadata

StorageFilePlanModel.cs
→ Physical

ExpedienteInfoModel.cs
→ Expediente

UnidadConservacionInfoModel.cs
→ Expediente ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ POLÍTICA DE NAMESPACES ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Regla oficial: Namespace = Ruta física Ejemplo: MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Validation PROHIBIDO: Mantener namespace raíz
cuando el modelo fue movido salvo justificación documentada. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ AUDITORÍA DE REFLECTION OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ANTES de mover modelos: Buscar: Assembly.GetTypes()

Type.GetType()

GetType()

AssemblyScan()

Reflection scan

Scrutor

DI scanning Validar: ✔ reflection ✔ assembly scan ✔ type lookup ✔ serialización ✔ AutoMapper ✔ DI registration Si una clase es encontrada por: Reflection documentar impacto. PROHIBIDO: Mover modelos usados por reflection sin validar. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ VALIDACIÓN RUNTIME OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Validar: ✔ archivo no listado ✔ clase parcial ✔ namespace inconsistente ✔ using roto ✔ referencia circular ✔ nombre duplicado ✔ carpeta destino inexistente ✔ reflection impactado ✔ serialización impactada ✔ AutoMapper impactado ✔ DI impactado Si falla: ✔ detener movimiento ✔ documentar ✔ reportar ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ MATRIZ DE MOVIMIENTO OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Generar: Modelo Origen Destino Namespace Anterior Namespace Nuevo Impacto Debe quedar en documentación. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTRACT TESTS OBLIGATORIOS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Validar antes/después: StorageContext

StoragePlanModel

StorageTransactionResult

StorageValidationResult Pruebas: ✔ serialización JSON ✔ deserialización JSON ✔ igualdad de contrato ✔ mismas propiedades ✔ mismo comportamiento ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ BUILD OBLIGATORIO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Ejecutar: dotnet build ..\MiApp.Models\MiApp.Models.csproj --no-restore dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore Reportar: ✔ passed ✔ failed ✔ warnings ✔ nuevos warnings ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PRUEBAS OBLIGATORIAS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Ejecutar pruebas focales de: StorageEngine

StorageContext

StorageTransactionCoordinator

StorageValidationPipeline Validar: ✔ sin regresiones ✔ namespaces resueltos ✔ reflection intacta ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PRUEBA E2E OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Ejecutar: Tools/e2e-agent Escenario: SCRUM-250
o
SCRUM-267 Validar: ✔ login ✔ upload init ✔ upload chunk ✔ status ✔ complete ✔ almacenamiento ✔ cleanup ✔ sin regresión ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBSERVABILIDAD TÉCNICA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Generar: migration-report.json Campos: modelMoved

namespaceChanged

referencesUpdated

reflectionValidated

testsExecuted ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DOCUMENTACIÓN TÉCNICA OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear/Actualizar: Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/
TECHDEBT-Organizacion-Modelos-AlmacenamientoDocumental.md Debe incluir: ✔ estructura anterior ✔ estructura final ✔ matriz movimientos ✔ política namespaces ✔ auditoría reflection ✔ comandos ejecutados ✔ builds ✔ pruebas ✔ E2E ✔ riesgos ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DOCUMENTACIÓN ADICIONAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear: TECHDEBT-Model-Namespace-Policy.md Debe definir: ✔ reglas namespace ✔ estructura futura ✔ ejemplos ✔ convenciones ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CRITERIOS DE ACEPTACIÓN ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ✔ carpetas existentes respetadas ✔ modelos clasificados ✔ namespaces alineados ✔ reflection validada ✔ serialización validada ✔ sin cambios funcionales ✔ sin cambios contratos JSON ✔ sin cambios SQL ✔ sin cambios endpoints ✔ builds verdes ✔ pruebas verdes ✔ E2E verde ✔ documentación completa ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ INSTRUCCIÓN FINAL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Realizar exclusivamente una reorganización estructural de modelos de AlmacenamientoDocumental, clasificando los modelos raíz por subdominio funcional, alineando namespaces con la estructura física, validando reflection y serialización, ejecutando pruebas y E2E para garantizar cero regresiones funcionales en StorageEngine.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-268-organizar-modelos-almacenamiento.