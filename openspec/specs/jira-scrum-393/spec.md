# jira-scrum-393 Specification

## Purpose
TBD - created by archiving change scrum-393-implementacion-tipologia-obligatoria. Update Purpose after archive.
## Requirements
### Requirement: Contrato enriquecido opt-in
El GET `/api/gestor-documental/tipologias-documentales` MUST retornar `AppResponses<TipologiasDocumentalesResponseDto>` con `versionContrato=2` y MUST conservar `AppResponses<List<ResponseDropdownDto>>` sin el parametro.

#### Scenario: Consumidor legado
- **WHEN** consulta sin `versionContrato=2`
- **THEN** `data` continua siendo un arreglo de id y descripcion

#### Scenario: Consumidor V2
- **WHEN** consulta con `versionContrato=2`
- **THEN** `data` informa politica, contextos, fuente y `tipologias[]`

### Requirement: Reglas reales por tramite
RADICACION y WORKFLOW MUST leer `OBLIGA_LISTA_CHEQUEO`, `OBLIGATORIO` y `UNICO` por tramite y direccion resueltos.

#### Scenario: Configuracion activa
- **WHEN** `OBLIGA_LISTA_CHEQUEO=1`
- **THEN** `requiereTipologia=true`

#### Scenario: Configuracion ausente
- **WHEN** no existe configuracion o no vale 1
- **THEN** `requiereTipologia=false` sin error

### Requirement: ID canonico y consolidacion
El sistema MUST exponer `tipo_doc_series.Id_Tipo_Doc_Series`, MUST NOT exponer `ID_TIPO_DOCUMENTAL_CHEQUEO` y MUST consolidar duplicados usando OR para las banderas.

#### Scenario: Filas duplicadas
- **WHEN** varias filas comparten ID
- **THEN** retorna una fila ordenada con cualquier bandera activa preservada

### Requirement: Contextos sin reglas inventadas
PRODUCCION, TRD_SERIE, TRD_SUBSERIE y MIGRACION MUST devolver banderas false y fuente `NO_APLICA_AL_CONTEXTO`.

#### Scenario: Consulta TRD
- **WHEN** se solicita V2 en TRD
- **THEN** conserva el listado sin consultar politica de tramite

### Requirement: Arquitectura, errores y E2E
El cambio MUST seguir `openspec/context/OPSXJ_BACKEND_RULES.md`, Controller -> Service -> Repository, DapperCrudEngine + QueryOptions, AppResponses, requestId, sanitizacion y E2E real.

#### Scenario: Falla de persistencia
- **WHEN** repository falla
- **THEN** HTTP 500 no expone SQL, rutas, secretos, stack trace ni ex.Message crudo

#### Scenario: Tramite real configurado
- **WHEN** el runner local encuentra un tramite con tipologias
- **THEN** V1 mantiene arreglo y V2 retorna reglas e IDs canonicos

