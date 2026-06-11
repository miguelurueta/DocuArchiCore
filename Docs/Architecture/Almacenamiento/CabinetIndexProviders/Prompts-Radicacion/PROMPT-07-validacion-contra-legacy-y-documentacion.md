# PROMPT ARQUITECTONICO - TICKET BE

# SCRUMCORE-[ID] - VALIDACION LEGACY Y DOCUMENTACION RADICACION CABINET INDEX PROVIDER

# ENTERPRISE FINAL - Legacy Traceability + ADR + Diagrams + Operational Changelog

## ROL ESPERADO

Actua como Arquitecto de Software Senior Backend .NET especialista en:

- Legacy analysis
- StorageEngineV2
- Cabinet Index Providers
- Dynamic Cabinets
- ADR
- Diagramas Mermaid
- Documentacion Tecnica Enterprise
- Trazabilidad de decisiones
- No Regression

## CONTEXTO LEGACY VALIDADO

El `.asmx.vb` legacy no arma indices directamente. Delega a clases internas.

Puntos relevantes:

```text
webservice/WebService_gestion_correspondencia.asmx.vb
  -> fachada ASMX

Gestion/Classgestionrespuesta.vb
  -> Guardar_Documento_Respuesta
  -> Retorna_parametros_almacenamiento_documento_permanente

workflow/ClassWorkflowDigitalizacion.vb
  -> Obtiene_Valores_Campos_Documento_Enlazados

workflow/ClassAlmacenamiento.vb
  -> Solicita_datos_gestion_estructura_base_datos
  -> Solicita_datos_tipo_documental_estructura_base_datos
  -> Solicita_datos_unidad_conservacion_estructura_base_datos

Gestion/Class_Ra_gabexp_relacion_index_gabinete_expediente.vb
  -> relacion expediente -> gabinete

Gestion/Class_ra_relacion_plantilla_gabinete.vb
  -> relacion plantilla -> gabinete
```

## DECISION NUEVA APROBADA

El nuevo flujo se aparta parcialmente del legacy:

```text
Legacy:
  TRD puede copiarse desde documento/gabinete origen.

Nuevo RADICACION:
  Si hay expediente relacionado, TRD heredable viene primero del expediente.
  Si no hay expediente, TRD heredable puede venir del documento origen.
  IdTipoDocumento y NombreTipoDocumento siempre vienen del frontend.
```

## OBJETIVO

Crear documentacion completa del ticket y actualizar la arquitectura base para que cualquier agente o equipo pueda entender:

- por que existe el provider RADICACION;
- que hereda desde expediente;
- cuando usa documento origen;
- por que tipo documental viene del frontend;
- donde ocurre la resolucion;
- que no debe cambiar;
- que pruebas garantizan no regression.

## RESTRICCIONES CRITICAS

PROHIBIDO:

- modificar comportamiento legacy;
- presentar documento origen como primera fuente;
- permitir que documento origen pise tipo documental;
- documentar reglas no implementadas;
- omitir restricciones de transaccion;
- omitir riesgos de tablas dinamicas;
- omitir pruebas requeridas;
- usar diagramas sin reflejar el flujo real.

OBLIGATORIO:

- documentar diferencia contra legacy;
- documentar prioridad final;
- documentar no-alcance;
- documentar source of truth;
- documentar runtime validation;
- documentar observabilidad;
- documentar pruebas;
- actualizar changelog.

## ESTRUCTURA DOCUMENTAL OBLIGATORIA

Crear:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
```

Archivos:

```text
01-Arquitectura.md
02-Diagrama-Secuencia.md
03-Diagrama-Servicio-Radicacion.md
04-Diagrama-Clases.md
05-ADR-Radicacion-Trd-Priority.md
06-Pruebas.md
07-Metadata.md
08-Changelog.md
09-Legacy-Traceability.md
```

Actualizar:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/01-Requerimientos.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/02-Arquitectura.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/04-Diagrama-Clases.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/05-Diagramas-Secuencia.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/06-Diagramas-Estado.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/README.md
```

## CONTENIDO MINIMO - ADR

El ADR debe incluir:

```text
Decision:
  Expediente tiene prioridad para TRD heredable.

Motivo:
  RADICACION debe heredar clasificacion archivistica del expediente cuando exista.

Fallback:
  Documento origen solo si no existe expediente.

Excepcion:
  IdTipoDocumento y NombreTipoDocumento vienen del frontend.

Consecuencia:
  Documento origen no puede sobrescribir tipo documental.

Riesgo:
  Mapping expediente/gabinete puede estar incompleto.

Mitigacion:
  Runtime validation + warnings + fail-fast para obligatorios.
```

## DIAGRAMAS OBLIGATORIOS

### Secuencia RADICACION

```text
Frontend
  -> API
  -> BuildStorageContext
  -> PolicyResolver
  -> ProviderResolver
  -> RadicacionCabinetIndexProvider
  -> ExpedienteSource
  -> DocumentoOrigenSource fallback
  -> Merge
  -> CabinetIndexValidationService
  -> ExistingStorageFlow
```

### Prioridad TRD

```text
Has expediente?
  yes -> expediente TRD heredable
  no  -> has documento origen?
          yes -> documento origen TRD heredable
          no  -> seed fallback

Always:
  document type = frontend
```

### Source of Truth

```text
StorageContext.CabinetIndexResolution
StorageContext.EffectiveCamposIndexacion
```

## TABLA DE TRAZABILIDAD LEGACY

Crear tabla:

| Legacy | Nuevo | Decision |
| --- | --- | --- |
| `Guardar_Documento_Respuesta` | ExistingStorageFlow / persistencia posterior | Persistencia sigue separada. |
| `Obtiene_Valores_Campos_Documento_Enlazados` | `CabinetIndexValidationService + metadata` | Orden/estructura de gabinete validada. |
| `Solicita_datos_gestion_estructura_base_datos` | DocumentoOrigenSource | Fallback si no hay expediente. |
| `Class_Ra_gabexp...` | ExpedienteSource | Primera fuente RADICACION. |
| Tipo documental desde gabinete origen | Frontend seed | Decision nueva aprobada. |

## RUNTIME VALIDATION DOCUMENTADA

Documentar al menos:

- expediente sin mapping;
- documento origen inexistente;
- seed sin tipo documental;
- gabinete sin metadata;
- campo obligatorio faltante;
- tipo incompatible;
- provider retorna resolution null;
- warnings inconsistentes.

## OBSERVABILIDAD DOCUMENTADA

Documentar logs esperados:

```text
policy resolved
provider resolved
expediente source checked
documento origen source checked
resolution built
merge completed
validation passed
validation failed
```

Campos:

```text
requestId
providerName
providerVersion
sourceModule
cabinetName
fieldsResolved
warningsCount
durationMs
```

## PRUEBAS DOCUMENTADAS

La documentacion debe listar:

- pruebas provider;
- pruebas merge;
- pruebas servicio RADICACION;
- pruebas E2E con `Tools/e2e-agent`;
- pruebas fail-fast;
- pruebas regression;
- pruebas warnings;
- comandos ejecutados;
- resultado final.

## CRITERIOS DE ACEPTACION

- Ticket documentado completo.
- ADR creado.
- Diagramas Mermaid creados.
- Trazabilidad legacy creada.
- Arquitectura base actualizada.
- Reglas TRD documentadas sin ambiguedad.
- No-alcance documentado.
- Pruebas documentadas.

## INSTRUCCION FINAL

Documentar la implementacion RADICACION Cabinet Index Provider con trazabilidad legacy, ADR de prioridad TRD, diagramas, runtime validation, observabilidad, pruebas y changelog, dejando explicita la decision final: expediente primero, documento origen como fallback, tipo documental siempre desde frontend.
