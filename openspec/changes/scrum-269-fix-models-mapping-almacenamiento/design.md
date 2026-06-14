## Context

- Jira issue key: SCRUM-269
- Jira summary: FIX-MODELS-MAPPING-ALMACENAMIENTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-269

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

ENTERPRISE FINAL — Models Independence + Internal Storage Models + Mapping Governance + Layered Multi-Repo Architecture ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ESPERADO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actúa como Arquitecto Senior .NET / Backend Enterprise y responsable de refactor estructural controlado. Tu responsabilidad es corregir deuda técnica estructural del módulo de almacenamiento documental sin modificar: comportamiento funcional observable; contratos HTTP; contratos JSON públicos; rutas; SQL funcional; reglas de negocio; compensaciones; carga temporal; workflow; anexos; inventario; expediente; gabinete; XML. Debes respetar: arquitectura multi-repo por capas del proyecto; convenciones actuales del sistema; StorageEngineV2; AutoMapper existente; estructura actual DTO / Models / Services / Repository / Api; documentación técnica existente. IMPORTANTE: Este proyecto no debe forzarse a una Clean Architecture pura si eso implica sobre-refactorizar. El objetivo es corregir la dirección de dependencias y deuda estructural dentro del estilo real del proyecto. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ El sistema DocuArchiCore usa arquitectura multi-repo: DocuArchi.Api
DocuArchiCore
MiApp.DTOs
MiApp.Models
MiApp.Services
MiApp.Repository
DocuArchiCore.Abstractions

En este proyecto:

MiApp.DTOs
→ contratos externos de API.

MiApp.Models
→ representación de tablas/persistencia y modelos internos de negocio/proceso.

MiApp.Services
→ casos de uso, orquestación, reglas, validaciones, mapping y coordinación.

MiApp.Repository
→ SQL, Dapper, transacciones y acceso a datos.

DocuArchi.Api
→ controllers, DI, auth, feature flags y frontera HTTP.

El módulo de almacenamiento documental ya existe y está distribuido en:

MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental

MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental

MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental

MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental

DocuArchi.Api/Controllers/GestorDocumental/AlmacenamientoDocumental

DocuArchi.Api/Program.cs

También existe infraestructura oficial de mapping en:

MiApp.Services/Service/Mapping

MiApp.Services/Service/Mapping/AutoMapperProfile.cs

No crear infraestructura paralela de mapping.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Eliminar completamente la dependencia:

MiApp.Models
    →
MiApp.DTOs

dentro del módulo:

GestorDocumental/AlmacenamientoDocumental

y reemplazar DTOs internos por modelos internos propios.

Resultado esperado:

DTOs
→ frontera API

Models
→ tablas / persistencia / dominio / proceso interno

Services
→ mapping DTO → Model + orquestación + reglas

Repository
→ persistencia / SQL / Dapper

Api
→ HTTP / auth / feature flag / traducción de respuesta

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PROBLEMA ACTUAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actualmente existen modelos internos que dependen de:

using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;

especialmente en:

AlmacenarDocumentoCommand

StorageContext

CabinetIndexCommonContext

CabinetIndexEffectiveFieldsResult

Esto genera:

MiApp.Models
↓
MiApp.DTOs

rompiendo la dirección arquitectónica esperada.

Impacto:

- cambios de contrato API pueden romper modelos internos;
- DTOs públicos se vuelven contratos de dominio;
- Services y Repository quedan acoplados indirectamente al shape externo;
- se dificulta evolucionar StorageEngineV2 sin arrastrar cambios de API;
- se consolida deuda estructural en un módulo crítico.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRINCIPIO ARQUITECTÓNICO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Regla obligatoria:

DTOs
=
Contratos externos

Models
=
Modelos internos, modelos de tabla, modelos de proceso, rows, inserts, results

Services
=
Mapping + Orquestación + Reglas + Validación

Repository
=
Persistencia + SQL + Dapper + transacciones

PROHIBIDO:

Models → DTOs

Permitido:

DTOs
↓
Services
↓
Models

El mapping es frontera de traducción. Después del UseCase, el flujo interno de almacenamiento debe trabajar con modelos internos.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESTRICCIONES CRÍTICAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

PROHIBIDO:

❌ cambiar endpoints

❌ cambiar rutas

❌ cambiar JSON público

❌ cambiar AppResponses

❌ cambiar DTOs públicos

❌ cambiar SQL funcional

❌ cambiar nombres de tablas

❌ cambiar reglas de negocio

❌ cambiar FeatureFlag StorageEngineV2

❌ cambiar TemporaryUpload

❌ cambiar Workflow

❌ cambiar Expediente

❌ cambiar AnexoRespuesta

❌ cambiar Inventario

❌ cambiar Gabinete

❌ cambiar XML

❌ crear infraestructura paralela de mapping

❌ usar AutoMapper fuera de Services

❌ introducir Entity Framework

❌ tocar DocuArchiCore.Abstractions salvo necesidad comprobada y justificada

❌ hacer refactor cosmético fuera de almacenamiento documental

❌ modificar módulos no relacionados

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ORDEN OFICIAL DE EJECUCIÓN

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ejecutar el trabajo en este orden:

1. Inventario de dependencias Models → DTOs.
2. Crear modelos internos mínimos.
3. Crear mappings oficiales en MiApp.Services/Service/Mapping.
4. Migrar MiApp.Models para dejar de usar DTOs.
5. Migrar Services internos afectados.
6. Eliminar ProjectReference MiApp.Models → MiApp.DTOs.
7. Extraer DI de Storage a AddStorageEngine.
8. Separar Repository interface/implementation solo si aplica sin aumentar riesgo.
9. Ejecutar build y pruebas.
10. Ejecutar/evaluar E2E.
11. Actualizar documentación técnica existente.
12. Reportar evidencias y riesgos residuales.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## AUDITORÍA OBLIGATORIA PREVIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Antes de modificar, ejecutar:

rg "MiApp.DTOs" MiApp.Models -g "*.cs"

Generar inventario:

 Archivo    DTO usado    Modelo requerido
━━━━━━━━━  ━━━━━━━━━━━  ━━━━━━━━━━━━━━━━━━

Validar:

✔ todas las dependencias;

✔ modelos afectados;

✔ contratos preservados;

✔ tests impactados;

✔ documentación impactada.

También buscar documentación relacionada:

rg "AlmacenarDocumentoCommand|StorageContext|MiApp.DTOs|MiApp.Models|AlmacenamientoDocumental|Storage Engine|StorageEngine|DTOs|Models" Docs openspec -g "*.md"

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ESTRUCTURA AFECTADA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### MiApp.Models

Archivos con deuda conocida:

MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Core/AlmacenarDocumentoCommand.cs

MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Core/StorageContext.cs

MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexCommonContext.cs

MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/CabinetIndexEffectiveFieldsResult.cs

Eliminar cualquier:

using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## MODELOS INTERNOS OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Input/

Modelos mínimos esperados:

StorageDocumentInputModel.cs

StorageIndexFieldInputModel.cs

StorageInventoryInputModel.cs

StorageTrdInputModel.cs

StorageExpedienteInputModel.cs

StorageWorkflowInputModel.cs

StorageAnexoRespuestaInputModel.cs

StorageCabinetIndexSeedModel.cs

StorageCabinetIndexPayloadModel.cs

Regla:

Crear únicamente propiedades realmente utilizadas.

PROHIBIDO:

propiedades especulativas

Estos modelos deben reemplazar DTOs usados dentro de:

AlmacenarDocumentoCommand

StorageContext

CabinetIndexCommonContext

CabinetIndexEffectiveFieldsResult

Services internos de StorageEngineV2

Los modelos nuevos:

- viven en MiApp.Models;
- no usan MiApp.DTOs;
- representan contrato interno;
- pueden representar input interno de proceso, no contrato HTTP;
- deben mantener semántica actual del flujo.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## MATRIZ DTO → MODEL OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Documentar:

 DTO Público    Modelo Interno    Mapper
━━━━━━━━━━━━━  ━━━━━━━━━━━━━━━━  ━━━━━━━━

Mínimo:

AlmacenarDocumentoRequest
→ AlmacenarDocumentoCommand

DocumentoEntradaDto
→ StorageDocumentInputModel

CampoIndexacionDto
→ StorageIndexFieldInputModel

InventarioDocumentalDto
→ StorageInventoryInputModel

TrdStorageDto
→ StorageTrdInputModel

ExpedienteStorageDto
→ StorageExpedienteInputModel

WorkflowStorageDto
→ StorageWorkflowInputModel

AnexoRespuestaStorageDto
→ StorageAnexoRespuestaInputModel

CabinetIndexSeedEnvelope
→ StorageCabinetIndexSeedModel

Si un DTO no se usa realmente dentro del flujo interno, no crear modelo especulativo. Documentar la decisión.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## MAPPING OFICIAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ubicación obligatoria:

MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental/

Crear según necesidad real:

StorageCommandMapping.cs

StorageCabinetIndexMapping.cs

StorageTemporaryUploadMapping.cs

StorageTemporaryUploadMapping.cs solo debe crearse si existe uso real de DTOs de TemporaryUpload como modelos internos. Si no aplica, documentar que no fue necesario.

Registrar en:

MiApp.Services/Service/Mapping/AutoMapperProfile.cs

Ejemplo:

StorageCommandMapping.Register(this);

StorageCabinetIndexMapping.Register(this);

PROHIBIDO:

MiApp.Services/.../AlmacenamientoDocumental/Mapping

Si AutoMapper no es conveniente para un subgrafo complejo, se permite mapper manual, pero debe vivir bajo la misma carpeta oficial de mapping y estar justificado por
simplicidad/testabilidad.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## MODELS.CSPROJ

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Validar:

<ProjectReference Include="..\MiApp.DTOs\MiApp.DTOs.csproj" />

Debe eliminarse.

SOLO después de:

MiApp.Models compila sin DTOs.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACIÓN ARQUITECTÓNICA OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ejecutar:

rg "MiApp.DTOs" MiApp.Models -g "*.cs"

Resultado esperado:

0 coincidencias

Validar:

MiApp.Models.csproj

NO contiene:

ProjectReference MiApp.DTOs

También validar que no aparezcan DTOs de almacenamiento dentro de modelos internos:

rg "DocumentoEntradaDto|CampoIndexacionDto|InventarioDocumentalDto|TrdStorageDto|ExpedienteStorageDto|WorkflowStorageDto|AnexoRespuestaStorageDto|CabinetIndexSeedEnvelope"
MiApp.Models -g "*.cs"

Resultado esperado:

0 coincidencias

salvo casos justificados y documentados.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REPOSITORY

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Revisar repositorios de almacenamiento que mezclan interfaz e implementación.

Separar cuando aplique sin aumentar riesgo y sin cambiar namespaces:

IStorageDbCompensationRepository

IGabineteStorageRepository

IStorageDescriptorCatalogRepository

IInventarioDocumentalRepository

IStorageGabineteMetadataRepository

IExpedienteRepository

IExpedienteLegacyRepository

IUnidadConservacionLegacyRepository

IIndiceElectronicoRepository

IExpedienteIndiceXmlRepository

IStorageExtensionRepository

IUnidadConservacionRepository

Ejemplo:

IGabineteStorageRepository.cs

GabineteStorageRepository.cs

Reglas:

Mantener namespaces.

No cambiar SQL.

No cambiar firmas públicas si no es estrictamente necesario.

No mezclar este refactor con cambios funcionales.

Si separar algún archivo eleva el riesgo, dejarlo documentado como fase 2.

Este punto es alcance condicionado. La prioridad principal es eliminar Models → DTOs.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DI OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs

Método:

public static IServiceCollection AddStorageEngine(
    this IServiceCollection services,
    IConfiguration configuration)

Mover:

✔ Configure<StoragePathOptions>

✔ Configure<StorageUploadOptions>

✔ Configure<StorageMetadataOptions>

✔ Configure<CabinetIndexProviderCatalogOptions>

✔ AddScoped Storage

✔ Repositories Storage

✔ TemporaryUpload

✔ CabinetIndex

✔ Physical

✔ Compensation

✔ Validators

✔ Metadata

✔ Identity

✔ Transaction

✔ Workflow storage

Program.cs:

builder.Services.AddStorageEngine(
    builder.Configuration);

No alterar lifetimes salvo que exista justificación técnica clara.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTRACT TESTS OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Validar antes/después:

AlmacenarDocumentoRequest

AlmacenarDocumentoResponse

AppResponses<AlmacenarDocumentoResponse>

Pruebas:

✔ serialización;

✔ deserialización;

✔ igualdad contrato;

✔ misma shape JSON;

✔ mismas propiedades;

✔ compatibilidad con nullability actual;

✔ compatibilidad con AnexoRespuesta;

✔ compatibilidad con CabinetIndexSeed.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Mapping

✔ Request → Command

✔ CabinetIndexSeed

✔ Inventario

✔ Workflow

✔ Expediente

✔ Trd

✔ AnexoRespuesta

✔ CamposIndexacion

✔ DocumentoEntrada

### Arquitectura

✔ Models no referencia DTOs

✔ Models.csproj sin DTOs

✔ Models no contiene nombres de DTOs de almacenamiento

### UseCase

✔ contratos existentes

✔ errores existentes

✔ response existente

✔ requestId preservado

✔ validation flow preservado

### Controller

✔ FeatureFlag

✔ Claims

✔ Status Codes

✔ AppResponses

✔ rutas intactas

### Repository

✔ namespaces

✔ DI

✔ compilación

✔ SQL intacto

### Transaction Coordinator

✔ flujo transaccional preservado

✔ compensación preservada

✔ anexos preservados

✔ expediente/inventario/workflow preservados

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## E2E OBLIGATORIO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Usar/evaluar:

Tools/e2e-agent

Validar:

✔ mismo JSON request

✔ mismo JSON response

✔ success flow

✔ validation flow

✔ TemporaryUpload

✔ AnexoRespuesta

✔ FeatureFlag

✔ Claims

Si no puede ejecutarse por ambiente nuevo, falta de DB, falta de secrets, falta de datos semilla o infraestructura externa:

Documentar:

✔ motivo;

✔ cobertura alternativa;

✔ pruebas focales ejecutadas;

✔ riesgo residual.

No inventar resultado E2E si no fue ejecutado.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBSERVABILIDAD OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Mantener:

requestId
usuarioId
nombreGabinete
idAlmacen
fase
errorCode
metaStatus
durationMs

Agregar si aplica:

mapping.requestToCommand

Si se agregan pasos/facades:

transaction.gabinete
transaction.inventario
transaction.expediente
transaction.workflow
transaction.anexoRespuesta

PROHIBIDO loguear:

FullText
Tokens
Passwords
ConnectionStrings
Contenido documental
SQL con datos sensibles
Rutas físicas sensibles completas

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTACIÓN TÉCNICA OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actualizar toda documentación técnica existente tocada por el cambio.

Buscar referencias con:

rg "AlmacenamientoDocumental|Storage Engine|StorageEngine|StorageContext|AlmacenarDocumentoCommand|AlmacenarDocumentoRequest|MiApp.DTOs|MiApp.Models|DTOs|Models|Repository|
Service|StorageTransactionCoordinator|CabinetIndex|AnexoRespuesta|TemporaryUpload" Docs openspec Tools -g "*.md"

Actualizar, según aplique:

Docs/Architecture/MultiRepo/*

Docs/GestorDocumental/AlmacenamientoDocumental/*

Docs/Opsxj/Manual-Usuario.md

Runbooks

StorageEngine

E2E

Integraciones

OpenSpec changes/specs/tasks relacionados

Agregar sección:

Reglas estructurales de almacenamiento documental

Documentar:

DTOs
→ contratos externos

Models
→ modelos internos, tablas, rows, inserts, results y proceso

Services
→ mapping + reglas + orquestación

Repository
→ persistencia

Api
→ frontera HTTP

Documentar explícitamente:

MiApp.Models no referencia MiApp.DTOs

Mapping oficial:
MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental

AddStorageEngine

No se cambia contrato HTTP ni JSON público

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## BUILD OBLIGATORIO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ejecutar:

dotnet build DocuArchiCore.sln

Validar:

✔ Models

✔ Services

✔ Repository

✔ Api

✔ solución completa

Si falla por ambiente, SDK o configuración local, documentar causa exacta y ejecutar build focal cuando sea posible.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACIÓN

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

✔ MiApp.Models sin DTOs

✔ Models.csproj sin referencia DTOs

✔ DTOs públicos intactos

✔ JSON público intacto

✔ Models internos creados

✔ Mapping oficial implementado

✔ AutoMapperProfile actualizado

✔ AddStorageEngine implementado

✔ Repository split ejecutado donde aplique sin aumentar riesgo, o documentado como fase 2

✔ SQL intacto

✔ Endpoints intactos

✔ AppResponses intacto

✔ StorageEngineV2 intacto

✔ TemporaryUpload intacto

✔ AnexoRespuesta intacto

✔ CabinetIndex intacto

✔ Workflow intacto

✔ Expediente intacto

✔ Inventario intacto

✔ Gabinete intacto

✔ XML intacto

✔ Observabilidad preservada

✔ Build validado

✔ Pruebas focales validadas

✔ E2E ejecutado o justificado

✔ Documentación técnica actualizada

✔ Working tree limpio

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ENTREGABLE FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Entregar:

✔ archivos modificados por repo

✔ deuda eliminada

✔ matriz DTO → Model

✔ validaciones ejecutadas

✔ builds

✔ pruebas

✔ E2E

✔ documentación actualizada

✔ riesgos residuales

✔ decisiones diferidas a fase 2, si existen

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCIÓN FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Eliminar completamente la dependencia MiApp.Models → MiApp.DTOs dentro del módulo de almacenamiento documental, creando modelos internos propios, centralizando el mapping en
MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental, extrayendo DI a AddStorageEngine y preservando al 100% los contratos HTTP, JSON, SQL y comportamiento
funcional existente.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-269-fix-models-mapping-almacenamiento.