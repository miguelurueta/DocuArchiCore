# Matriz legacy y repositorios candidatos - Radicacion Cabinet Index Providers

## Proposito

Este documento acota la exploracion tecnica para implementar la resolucion de indices de gabinete en el flujo de RADICACION.

La base legacy aporta conocimiento funcional sobre:

- origen de los datos TRD;
- relacion expediente -> gabinete;
- relacion plantilla radicado -> gabinete;
- estructura visible de campos de gabinete;
- contexto de respuesta/radicado/tarea.

No se debe migrar literalmente el estilo de implementacion VB. El objetivo es extraer contratos, consultas, nombres de tablas, orden de prioridad y reglas funcionales para expresarlos en repositorios .NET modernos, tipados, testeables y desacoplados de UI/session.

Ruta base legacy:

```text
D:\imagenesda\gestordocumental\desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\
```

Ruta base moderna sugerida:

```text
MiApp.Repository\Repositorio\GestorDocumental\AlmacenamientoDocumental\CabinetIndexProviders\Radicacion\
MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\CabinetIndexProviders\Radicacion\
MiApp.Models\Models\GestorDocumental\AlmacenamientoDocumental\CabinetIndexProviders\Radicacion\
```

## Matriz de clases legacy

| Clase / archivo legacy | Ruta relativa | Responsabilidad observada | Datos utiles para indices | Repositorio candidato moderno | Decision arquitectonica |
| --- | --- | --- | --- | --- | --- |
| `WebService_gestion_correspondencia.asmx.vb` | `webservice\WebService_gestion_correspondencia.asmx.vb` | Fachada ASMX para operaciones de gestion de correspondencia. Expone metodos con `EnableSession:=True` y delega a clases de gestion. | Entrada funcional de `id_respuesta_radicado`, estados de envio, confirmacion y notificacion. | Ninguno directo. | Usar solo para trazabilidad de flujo. No tomarlo como fuente de indices ni como patron de API. |
| `Classgestionrespuesta` | `Gestion\Classgestionrespuesta.vb` | Orquestacion procedural de respuesta/radicado. Mezcla validaciones, sesion, UI, workflow, almacenamiento y consulta de plantilla. | `id_respuesta_radicado`, `RADICADO`, `RADICADO_RESPUESTA`, `ID_TAREA_WF`, `ID_RUTA_WF`, `system_plantilla_radicado_id_plantilla`, gabinete default, `id_imagen_seleccionada`. | `IRadicacionRespuestaContextRepository`, `IRadicacionPlantillaGabineteRepository`, `IRadicacionWorkflowDocumentoOrigenRepository`. | Extraer solo contexto de radicacion y ubicacion de documento origen. No replicar la orquestacion ni dependencias de `HttpContext.Current.Session`. |
| `ClassAlmacenamiento` | `workflow\ClassAlmacenamiento.vb` | Almacenamiento legacy y lectura de estructura/datos de gabinete. Contiene funciones que leen TRD desde una tabla dinamica de gabinete por `ID`. | `ID_AREA`, `ID_SERIE`, `ID_SUB_SERIE`, `ID_TIPODOCUMENTO`, `NOMBRESERIE`, `NOMBRESUBSERIE`, `TIPODOCUMENTO`, unidad de conservacion y clase documental. | `IRadicacionDocumentoOrigenIndexRepository`; reutilizar metadata de gabinete si existe. | Usar como fallback cuando no exista expediente relacionado. `ID_TIPODOCUMENTO` y `TIPODOCUMENTO` pueden leerse para diagnostico, pero no prevalecen sobre frontend. |
| `ClassWorkflowDigitalizacion` | `workflow\ClassWorkflowDigitalizacion.vb` | Utilidades de digitalizacion y construccion de matrices de almacenamiento por campos visibles del gabinete. | Consulta de `DETALLE_GABIENETE` por `GABINETE`, `VISIBLE=1`, orden `IDENTI`; busqueda de id imagen por radicado. | Reutilizar `IStorageGabineteMetadataProvider`; opcional `IRadicacionWorkflowDocumentoOrigenRepository` si falta resolver imagen origen. | No portar matriz posicional. La resolucion moderna debe ser nominal: `FieldName`, `Value`, `Source`, `Precedence`. |
| `Class_ra_relacion_plantilla_gabinete` | `Gestion\Class_ra_relacion_plantilla_gabinete.vb` | Relaciona campos de plantilla de radicado con campos de gabinete destino. | Tablas `ra_relacion_plantilla_gabinete`, `ra_campos_relacionados_plantilla_gabinete`; columnas `NOMBRE_CAMPO_PLANTILLA`, `TIPO_CAMPO_PLANTILLA`, `DIMENSION_CAMPO_PLANTILLA`, `NOMBRE_CAMPO_GABINETE`, `TIPO_CAMPO_GABINETE`, `DIMENSION_CAMPO_GABINETE`. | `IRadicacionPlantillaGabineteFieldMapRepository`. | Usar solo para mapeo plantilla -> gabinete cuando aplique. No usar para resolver TRD ni tipo documental. |
| `Class_Ra_gabexp_relacion_index_gabinete_expediente` | `Gestion\Class_Ra_gabexp_relacion_index_gabinete_expediente.vb` | Resuelve relacion default expediente -> gabinete y coordina obtencion de valores de expediente para campos de indice. | Tabla `ra_gabexp_relacion_index_gabinete_expediente`; columnas `id_relacion_gab_expe`, `system1_id_gabinete`, `default_relacion`. | `IRadicacionExpedienteGabineteIndexRepository`. | Es la fuente primaria cuando existe expediente. Debe devolver resultado tipado con estado: existe, no existe opcional, no existe obligatorio. |
| `Class_ra_gabexp_relacion_campos_gabinete_expediente` | `Gestion\Class_ra_gabexp_relacion_campos_gabinete_expediente.vb` | Obtiene estructura de relacion entre campos de expediente y campos de gabinete. | Tablas `ra_gabexp_relacion_campos_gabinete_expediente`, `ra_gabexp_campos_detalle_expediente`, `detalle_gabienete`; columnas `id_campo_detalle_expediente`, `nombre_campo`, `tipo_campo`, `longitud_campo`, `id_detalle_gabinete`, `CAMPO`, `TIPO`. | Parte de `IRadicacionExpedienteGabineteIndexRepository` o adaptador interno `IRadicacionExpedienteGabineteFieldMapReader`. | Conviene agruparlo bajo el repositorio de expediente-gabinete para evitar repos finos que filtren tablas legacy a capas superiores. |
| `Class_ra_auto_rel_campos_gabinete_expediente` | `Gestion\Class_ra_auto_rel_campos_gabinete_expediente.vb` | Obtiene relacion de campos para auto-registro de expedientes. | Tablas `ra_auto_rel_campos_gabinete_expediente`, `ra_auto_detalle_campos_expediente`, `detalle_gabienete`; columnas `CAMPO`, `TIPO`, `nombre_campo`, `tipo_campo`, `longitud_campo`. | No crear repo inicial salvo que RADICACION requiera auto-registro. Posible `IRadicacionAutoExpedienteGabineteIndexRepository`. | Mantener fuera del primer alcance si el flujo solo hereda de expediente existente. Documentar como extension futura. |
| `ClassGaExpediente` | Referenciada desde `Class_Ra_gabexp_relacion_index_gabinete_expediente.vb` | Lee valores reales de campos de expediente segun la relacion expediente-gabinete. | Valores de campos de expediente para completar campos de gabinete. | `IRadicacionExpedienteValueRepository`, si no existe servicio moderno equivalente. | No avanzar a implementacion definitiva sin ubicar tabla/clase moderna equivalente. Es dependencia critica para herencia desde expediente. |

## Repositorios candidatos modernos

| Repositorio candidato | Ruta sugerida de interfaz | Ruta sugerida de implementacion | Responsabilidad | Entrada minima | Salida esperada | Obligatorio |
| --- | --- | --- | --- | --- | --- | --- |
| `IRadicacionRespuestaContextRepository` | `MiApp.Repository\Repositorio\GestorDocumental\AlmacenamientoDocumental\CabinetIndexProviders\Radicacion\IRadicacionRespuestaContextRepository.cs` | `MiApp.Repository\Repositorio\GestorDocumental\AlmacenamientoDocumental\CabinetIndexProviders\Radicacion\RadicacionRespuestaContextRepository.cs` | Obtener contexto funcional del radicado/respuesta/tarea cuando no venga completo en `StorageContext`. | `idRespuestaRadicado` o `idTareaWorkflow`. | `RadicacionRespuestaContext`: radicado, respuesta, tarea, ruta workflow, plantilla, documento origen. | Condicional. |
| `IRadicacionPlantillaGabineteRepository` | `...\Radicacion\IRadicacionPlantillaGabineteRepository.cs` | `...\Radicacion\RadicacionPlantillaGabineteRepository.cs` | Resolver gabinete destino/default asociado a plantilla de radicado. | `idPlantillaRadicado`. | `RadicacionPlantillaGabineteResult`: `IdGabinete`, `NombreGabinete`, bandera default. | Condicional si el gabinete destino no llega resuelto. |
| `IRadicacionWorkflowDocumentoOrigenRepository` | `...\Radicacion\IRadicacionWorkflowDocumentoOrigenRepository.cs` | `...\Radicacion\RadicacionWorkflowDocumentoOrigenRepository.cs` | Resolver documento/gabinete origen relacionado a la tarea workflow. | `idTareaWorkflow`, `idRutaWorkflow` o radicado. | `RadicacionDocumentoOrigenReference`: `NombreGabineteOrigen`, `IdImagenOrigen`, `RadicadoOrigen`. | Condicional para fallback sin expediente. |
| `IRadicacionDocumentoOrigenIndexRepository` | `...\Radicacion\IRadicacionDocumentoOrigenIndexRepository.cs` | `...\Radicacion\RadicacionDocumentoOrigenIndexRepository.cs` | Leer TRD heredable desde la tabla dinamica del gabinete origen. | `nombreGabineteOrigen`, `idImagenOrigen`. | `RadicacionTrdHerenciaResult` con area, serie, subserie y nombres. | Si no hay expediente relacionado. |
| `IRadicacionExpedienteGabineteIndexRepository` | `...\Radicacion\IRadicacionExpedienteGabineteIndexRepository.cs` | `...\Radicacion\RadicacionExpedienteGabineteIndexRepository.cs` | Resolver relacion default expediente -> gabinete y mapa de campos expediente-gabinete. | `idExpediente`, `idGabinete`, `relacionObligatoria`. | Relacion default, mapa de campos, valores heredables si se integra lectura. | Si hay expediente relacionado. |
| `IRadicacionExpedienteValueRepository` | `...\Radicacion\IRadicacionExpedienteValueRepository.cs` | `...\Radicacion\RadicacionExpedienteValueRepository.cs` | Leer valores reales del expediente para los campos requeridos. | `idExpediente`, coleccion de campos expediente. | Diccionario tipado o lista de `RadicacionExpedienteFieldValue`. | Condicional si no existe servicio moderno. |
| `IRadicacionPlantillaGabineteFieldMapRepository` | `...\Radicacion\IRadicacionPlantillaGabineteFieldMapRepository.cs` | `...\Radicacion\RadicacionPlantillaGabineteFieldMapRepository.cs` | Resolver mapeo plantilla radicado -> campos fisicos de gabinete. | `idPlantillaRadicado`, `idGabinete`. | Lista de campos plantilla/gabinete con tipo y longitud. | Condicional. |
| `IStorageGabineteMetadataProvider` | Existente en Storage/Cabinet metadata. | Existente. | Obtener estructura real del gabinete y sus campos visibles/sistema. | `nombreGabinete` o `idGabinete`. | Metadata nominal de campos. | Reutilizar. No duplicar. |

## Contratos de resultado sugeridos

Estos modelos deben vivir en la capa de modelos/abstracciones del provider, no como estructuras `DataSet`.

```csharp
public sealed record RadicacionTrdHerenciaResult(
    int? IdArea,
    int? IdSerie,
    int? IdSubSerie,
    string? NombreArea,
    string? NombreSerie,
    string? NombreSubSerie,
    string Source,
    IReadOnlyList<string> Warnings);
```

```csharp
public sealed record RadicacionDocumentoOrigenReference(
    string NombreGabineteOrigen,
    long IdImagenOrigen,
    string? RadicadoOrigen);
```

```csharp
public sealed record RadicacionExpedienteGabineteFieldValue(
    string CampoExpediente,
    string CampoGabinete,
    object? Valor,
    string? TipoDato,
    int? Longitud);
```

```csharp
public sealed record RadicacionPlantillaGabineteFieldMap(
    string CampoPlantilla,
    string TipoCampoPlantilla,
    int? DimensionCampoPlantilla,
    string CampoGabinete,
    string TipoCampoGabinete,
    int? DimensionCampoGabinete);
```

## Orden funcional de resolucion

```text
StorageContext / request seed
  ↓
Validar IdTipoDocumento y NombreTipoDocumento desde frontend
  ↓
Resolver si hay expediente relacionado
  ↓
Si hay expediente:
    IRadicacionExpedienteGabineteIndexRepository
    IRadicacionExpedienteValueRepository si aplica
  ↓
Si no hay expediente:
    IRadicacionWorkflowDocumentoOrigenRepository
    IRadicacionDocumentoOrigenIndexRepository
  ↓
Aplicar merge gobernado:
    Front seed + Provider fields
  ↓
El provider puede completar area/serie/subserie
El provider NO sobrescribe tipo documental del frontend
```

## Analisis quirurgico de practicas legacy que no deben migrarse

### 1. SQL concatenado

Observacion:

```text
Las clases legacy construyen SQL concatenando parametros como IdGabinete, IdImagen, NombreGabinete, IdPlantilla.
```

Riesgo:

```text
Inyeccion SQL, errores por nombres dinamicos, falta de validacion de identificadores y baja trazabilidad.
```

Regla moderna:

```text
Usar parametros para valores.
Validar nombres de gabinetes/tablas contra metadata autorizada antes de usarlos como identificadores.
Nunca aceptar nombre de tabla directo desde frontend.
```

### 2. DataSet y acceso por ordinal

Observacion:

```text
El legacy lee columnas con Datset.Tables(0).Rows(0).Item(0), Item(1), etc.
```

Riesgo:

```text
Cambios en SELECT rompen asignaciones silenciosamente.
El contrato queda implicito y no testeable.
```

Regla moderna:

```text
Mapear por nombre de columna a modelos tipados.
Validar columnas requeridas.
Retornar errores controlados cuando falte metadata.
```

### 3. Retorno por string `"YES"`

Observacion:

```text
Las funciones devuelven "YES" o texto de error.
```

Riesgo:

```text
No hay semantica fuerte de error, warning, not-found u obligatorio.
```

Regla moderna:

```text
Usar resultados tipados: Success, NotFound, Warning, ErrorCode, Message.
Integrar con el Error Catalog de Cabinet Index Providers.
```

### 4. `ByRef` y mutacion de estructuras

Observacion:

```text
El legacy llena estructuras y arreglos mediante ByRef.
```

Riesgo:

```text
Estado parcial, side effects y dificultad de pruebas unitarias.
```

Regla moderna:

```text
Los repositorios devuelven objetos inmutables o colecciones readonly.
El merge se hace en un servicio explicito, no dentro del repo.
```

### 5. `HttpContext.Current.Session`

Observacion:

```text
`Classgestionrespuesta` y `ClassAlmacenamiento` dependen de valores en Session.
```

Riesgo:

```text
Acoplamiento a WebForms/ASMX, estado global, ejecucion no deterministica y dificil reproduccion en tests.
```

Regla moderna:

```text
Todo dato requerido debe venir en `StorageContext`, request DTO o repositorio explicito.
Prohibido leer sesion desde provider/repositorio.
```

### 6. Mezcla de responsabilidades

Observacion:

```text
Una misma clase legacy consulta BD, valida permisos, arma matrices, modifica UI, maneja archivos y coordina workflow.
```

Riesgo:

```text
Repositorios gordos y providers que terminan replicando reglas no relacionadas con Cabinet Indexing.
```

Regla moderna:

```text
Repositorio: solo lectura de datos.
Provider: construccion de `StorageCabinetIndexResolution`.
ValidationService: validacion de campos requeridos y consistencia.
Servicio RADICACION / punto de resolucion: orden de ejecucion.
TransactionCoordinator: persistencia posterior.
```

### 7. Matrices posicionales de indices

Observacion:

```text
El legacy arma arreglos `matri_datos(n)` y depende del orden de campos visibles.
```

Riesgo:

```text
Errores por posicion, dificil auditoria y fragilidad frente a metadata dinamica.
```

Regla moderna:

```text
La resolucion debe ser nominal:
FieldName, Value, Source, IsRequired, IsGoverned, Precedence.
La transformacion a formato fisico ocurre despues, usando metadata validada.
```

### 8. Confusion entre TRD heredable y tipo documental

Observacion:

```text
`ClassAlmacenamiento` puede leer `ID_TIPODOCUMENTO` y `TIPODOCUMENTO` desde documento/gabinete origen.
```

Riesgo:

```text
Sobrescribir seleccion explicita del frontend con datos historicos del documento origen.
```

Regla moderna:

```text
Para RADICACION, `IdTipoDocumento` y `NombreTipoDocumento` vienen del frontend.
El provider puede leer esos campos legacy solo para diagnostico o warning de divergencia.
No puede usarlos como autoridad.
```

## Reglas de alcance para el agente implementador

1. Antes de crear un repo nuevo, buscar si existe uno equivalente en:

```text
MiApp.Repository\Repositorio\Radicacion\
MiApp.Repository\Repositorio\GestorDocumental\
MiApp.Repository\Repositorio\Workflow\
MiApp.Services\Service\Radicacion\
MiApp.Services\Service\GestorDocumental\
MiApp.Models\Models\Radicacion\
MiApp.Models\Models\GestorDocumental\
```

2. Si existe un repositorio moderno equivalente, extenderlo solo si:

```text
La responsabilidad sigue siendo una sola.
No introduce dependencias al StorageOrchestrator ni a coordinadores de persistencia.
No mezcla escritura con lectura.
No obliga al provider a conocer tablas legacy.
```

3. Si no existe equivalente, crear adaptador especifico para Cabinet Index Providers.

4. Los repositorios candidatos son de lectura. No deben persistir indices.

5. La persistencia sigue siendo responsabilidad de `StorageTransactionCoordinator`.

6. La fuente de verdad final del flujo es:

```text
StorageContext.CabinetIndexResolution
```

7. Orden de prioridad TRD para RADICACION:

```text
Frontend seed
  + tipo documental gobernado por frontend
  ↓
Expediente relacionado si existe
  ↓
Documento/gabinete origen si no hay expediente
  ↓
Warnings si hay divergencias
```

## Preguntas pendientes antes de implementar

Estas preguntas deben resolverse con codigo moderno o estructura de tablas antes de escribir implementacion final:

1. Donde vive actualmente la relacion moderna entre tarea/radicado/respuesta y expediente?
2. Existe ya un repositorio moderno para leer valores de expediente equivalente a `ClassGaExpediente`?
3. Existe metadata provider moderno para `DETALLE_GABIENETE` o debe reutilizarse uno del StorageEngine?
4. El gabinete destino llega siempre en `StorageContext` o debe resolverse por plantilla?
5. El flujo RADICACION requiere auto-registro de expediente en este primer servicio, o solo herencia desde expediente existente?
