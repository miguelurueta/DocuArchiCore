# PROMPT ARQUITECTONICO - TICKET BE

# SCRUMCORE-[ID] - FUENTES RADICACION PARA INDICES DE GABINETE

# ENTERPRISE FINAL - Expediente Source + Documento Origen Fallback + Safe Dynamic Cabinet Reads

## ROL ESPERADO

Actua como Arquitecto de Software Senior Backend .NET especialista en:

- StorageEngineV2
- Repository boundaries
- Dynamic Cabinets
- Dynamic SQL safety
- DapperCrudEngine si ya existe
- QueryOptions si ya existe
- Clean Architecture
- Runtime Validation
- Observabilidad Enterprise
- Testing Enterprise
- Documentacion Tecnica

## CONTEXTO

El provider RADICACION necesita fuentes internas para completar TRD heredable. La prioridad aprobada es:

```text
1. Expediente relacionado.
2. Documento/radicado origen si no existe expediente.
3. Seed frontend como fallback permitido.
```

Tipo documental no se resuelve aqui:

```text
IdTipoDocumento y NombreTipoDocumento siempre vienen del frontend.
```

## OBJETIVO

Crear fuentes/repositories internos para consultar datos necesarios por el provider RADICACION sin acoplar el provider a SQL, tablas dinamicas ni detalles legacy.

## RESTRICCIONES CRITICAS

PROHIBIDO:

- modificar controllers;
- modificar endpoints;
- modificar upload temporal;
- abrir transacciones;
- persistir;
- crear API externa;
- llamar servicios externos;
- construir indices finales;
- hacer merge de precedencia;
- sobrescribir tipo documental del frontend;
- concatenar nombres de tabla sin validacion de metadata.

OBLIGATORIO:

- fail-fast ante configuracion insegura;
- usar infraestructura de datos existente;
- parametrizar valores;
- validar nombre de gabinete antes de consultar tabla dinamica;
- retornar resultados tipados;
- diferenciar NotFound de error tecnico;
- registrar warnings funcionales.

## ESTRUCTURA AFECTADA

Rutas canonicas permitidas si el codigo real exige crear o ajustar archivos:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/ = NO APLICA salvo evidencia de contrato HTTP existente que obligue ajuste.
MiApp.DTOs/DTOs/<Dominio>/<Componente>/ = NO APLICA salvo contrato externo existente.
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/ = modelos internos de fuentes, resultados, estados y warnings.
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/ = orquestacion del provider, resolucion de fuentes y validacion runtime.
MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/ = repositorios de almacenamiento/cabinet index.
MiApp.Repository/Repositorio/Radicacion/ = repositorios especificos de radicacion si el dato pertenece al bounded context Radicacion.
```

Repository layer:

```text
MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/
MiApp.Repository/Repositorio/Radicacion/
```

Models:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/
```

DI:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
Program.cs solo llamada de alto nivel
```

Docs:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUMCORE-[ID]-fuentes-radicacion-indices-gabinete/
```

No crear documentos en raiz del repo ni documentos sueltos directamente en `Docs`.

## CONTROLLERS / API / SWAGGER

Este ticket NO debe crear controller nuevo ni endpoint nuevo.

Si durante la implementacion se detecta que es inevitable tocar API/controller, aplicar obligatoriamente:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
[ApiController]
[Authorize]
AppResponses<T>
Swagger/OpenAPI
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
```

Reglas API obligatorias si aplica:

- carpeta fisica, ruta HTTP y Swagger doc coherentes;
- no caer en `cross-cutting` por accidente;
- documentar request/response success/error;
- documentar codigos HTTP;
- documentar `AppResponses<T>`;
- `OperationFilter` si hay archivos, streams, octet-stream, multipart o headers especiales;
- no SQL en controller;
- no acceso directo a repositories/repositorios desde controller;
- delegar a service/use case.

## MANEJO DE ERRORES API

Este ticket no debe modificar el manejo HTTP si no toca API.

Si toca API critica o validacion expuesta al frontend, debe usar o extender el patron:

```text
ErrorCatalog
ErrorDescriptor
ErrorResponseFactory
Tests de catalogo
Tests de controller
Sanitizacion
```

La respuesta publica debe conservar:

```text
requestId
Code
UserMessage
```

Prohibido exponer:

```text
ex.Message crudo
stack trace
SQL
tokens
passwords
connection strings
contenido documental
SQL sensible
```

## REPOSITORIES / PERSISTENCIA

Todo repositorio nuevo o ajustado en este ticket debe usar obligatoriamente:

```text
DapperCrudEngine + QueryOptions
```

Reglas obligatorias:

- SQL parametrizado;
- validacion explicita de metadata antes de tabla dinamica;
- prohibido SQL concatenado;
- prohibido agregar EF u otro ORM nuevo;
- repository sin reglas de negocio;
- repository sin `AppResponses<T>`;
- repository sin contratos HTTP;
- repository retorna modelos/resultados internos tipados;
- repository diferencia NotFound de error tecnico.

Si existe repo moderno equivalente, extenderlo solo si respeta SRP. Si extenderlo mezcla responsabilidades, crear adaptador especifico para Cabinet Index Providers.

## DEPENDENCY INJECTION

Si se crean repositorios, services o adaptadores nuevos, registrar DI en extension method modular:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
builder.Services.Add<Modulo>(builder.Configuration)
```

`Program.cs` solo puede recibir una llamada de alto nivel.

Las altas concretas de servicios (`AddScoped`, `AddTransient`, `AddSingleton`, `AddHostedService`) deben vivir en el extension method modular.
No declarar bindings de servicios concretos en `Program.cs`; esos bindings pertenecen al extension method modular.

## FUENTES LEGACY CANDIDATAS

El agente debe revisar primero estas clases legacy antes de proponer SQL o repositorios nuevos. Estas clases no se copian literalmente; se usan para entender tablas, columnas, orden de resolucion y mensajes funcionales.

Ruta base legacy:

```text
D:\imagenesda\gestordocumental\desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\
```

### 1. Fachada webservice

Archivo:

```text
webservice\WebService_gestion_correspondencia.asmx.vb
```

Metodos relevantes:

```text
Service_Responder_a_la_solicitud
Service_notifica_gestion_correo_electronico
Service_Confirma_recibido_de_la_solicitud
```

Uso para este ticket:

```text
Solo trazabilidad de entrada.
NO reutilizar como diseño de repositorio.
NO tomarlo como fuente de indices.
```

Decision:

```text
El .asmx.vb delega; no construye indices.
```

### 2. Orquestacion legacy de respuesta/radicado

Archivo:

```text
Gestion\Classgestionrespuesta.vb
```

Metodos relevantes:

```text
Retorna_parametros_almacenamiento_documento_permanente
Retorna_parametros_almacenamiento_documento_permanente_almacenado
Guardar_Documento_Respuesta
Subir_formato_respuesta_radicado
Retorna_gabinete_default_plantilla_radicado
```

Datos/patron que aporta:

```text
id_respuesta_radicado
stru_envio
RADICADO
RADICADO_RESPUESTA
ID_TAREA_WF
ID_RUTA_WF
system_plantilla_radicado_id_plantilla
gabinete default de plantilla
id_imagen_seleccionada del workflow
```

Repos/adaptadores nuevos sugeridos:

```text
IRadicacionRespuestaContextRepository
  -> obtiene contexto de radicacion/respuesta/tarea.

IRadicacionPlantillaGabineteRepository
  -> obtiene gabinete default por plantilla.

IRadicacionWorkflowDocumentoOrigenRepository
  -> obtiene id_imagen_seleccionada y gabinete origen.
```

Regla:

```text
Usar como mapa de contexto, no como source of truth final de TRD.
```

### 3. Lectura de TRD desde documento/gabinete origen

Archivo:

```text
workflow\ClassAlmacenamiento.vb
```

Metodos legacy relevantes:

```text
Solicita_datos_gestion_estructura_base_datos
Solicita_datos_tipo_documental_estructura_base_datos
Solicita_datos_unidad_conservacion_estructura_base_datos
```

SQL legacy observado para gestion/TRD:

```sql
SELECT
  ID_AREA,
  ID_SERIE,
  ID_SUB_SERIE,
  ID_TIPODOCUMENTO,
  NOMBRESERIE,
  NOMBRESUBSERIE,
  TIPODOCUMENTO
FROM <nombre_gabinete>
WHERE ID = <id_imagen>
```

SQL legacy observado para tipo/clase documental:

```sql
SELECT
  FECHAELABORACION,
  CLASEDOCUMENTO,
  ID_CLASE_DOCUMENTO
FROM <nombre_gabinete>
WHERE ID = <id_imagen>
```

SQL legacy observado para unidad/expediente:

```sql
SELECT
  ID_UNIDAD_CONSERVACION,
  ID_TIPO_UNIDAD_CONSERVACION,
  UNIDADCONSERVA
FROM <nombre_gabinete>
WHERE ID = <id_imagen>
```

Repo/adaptador nuevo sugerido:

```text
IRadicacionDocumentoOrigenIndexRepository
```

Metodo sugerido:

```csharp
Task<RadicacionDocumentoOrigenTrdResult> TryGetTrdHeredableAsync(
    string nombreGabineteOrigen,
    long idImagenOrigen,
    CancellationToken cancellationToken);
```

Campos permitidos como resultado funcional:

```text
ID_AREA
ID_SERIE
ID_SUB_SERIE
NOMBREAREA si existe o se puede resolver
NOMBRESERIE
NOMBRESUBSERIE
```

Campos que puede leer solo para diagnostico, pero no retornar como autoridad:

```text
ID_TIPODOCUMENTO
TIPODOCUMENTO
```

Regla:

```text
Documento origen solo se consulta si NO existe expediente relacionado.
Documento origen NUNCA sobrescribe tipo documental del frontend.
```

### 4. Matriz de valores segun estructura visible de gabinete

Archivo:

```text
workflow\ClassWorkflowDigitalizacion.vb
```

Metodo legacy relevante:

```text
Obtiene_Valores_Campos_Documento_Enlazados
```

SQL legacy observado:

```sql
SELECT CAMPO
FROM DETALLE_GABIENETE
WHERE GABINETE = <Nombre_Tabla>
  AND VISIBLE = 1
ORDER BY IDENTI
```

Responsabilidad legacy:

```text
Ordena la matriz de almacenamiento segun campos visibles del gabinete.
```

Repo/adaptador nuevo sugerido:

```text
NO crear repo nuevo si ya existe IStorageGabineteMetadataProvider.
Reutilizar IStorageGabineteMetadataProvider para estructura real del gabinete.
```

Regla:

```text
El provider no debe construir matriz posicional legacy.
Debe devolver campos nominales/resolution.
El mapper/validator posterior se encarga de EffectiveCamposIndexacion.
```

### 5. Relacion plantilla radicado -> gabinete

Archivo:

```text
Gestion\Class_ra_relacion_plantilla_gabinete.vb
```

Metodo legacy relevante:

```text
SolicitaCamposRelacionPlantillaGabinete
```

Tablas legacy:

```text
ra_relacion_plantilla_gabinete
ra_campos_relacionados_plantilla_gabinete
```

Columnas legacy relevantes:

```text
NOMBRE_CAMPO_PLANTILLA
TIPO_CAMPO_PLANTILLA
DIMENSION_CAMPO_PLANTILLA
NOMBRE_CAMPO_GABINETE
TIPO_CAMPO_GABINETE
DIMENSION_CAMPO_GABINETE
system_plantilla_radicado_id_Plantilla
system1_id_gabinete
```

Repo/adaptador nuevo sugerido:

```text
IRadicacionPlantillaGabineteFieldMapRepository
```

Metodo sugerido:

```csharp
Task<IReadOnlyList<RadicacionPlantillaGabineteFieldMap>> GetFieldMapAsync(
    int idPlantillaRadicado,
    int idGabinete,
    CancellationToken cancellationToken);
```

Regla:

```text
Usar solo si el provider necesita mapear campos funcionales de radicacion a columnas fisicas del gabinete.
No usar para resolver tipo documental.
```

### 6. Relacion expediente -> gabinete

Archivos:

```text
Gestion\Class_Ra_gabexp_relacion_index_gabinete_expediente.vb
Gestion\Class_ra_gabexp_relacion_campos_gabinete_expediente.vb
Gestion\Class_ra_auto_rel_campos_gabinete_expediente.vb
```

Metodos legacy relevantes:

```text
SolicitaRelacionGabineteDefault
SolicitaValoresCampoExpedienteParaCampoIndiceGabinete
SolicitaEstructuraRelacionGabineteExpediente
Solicita_estructura_relacion_auto_registro_gabinete_expediente
```

Tablas legacy:

```text
ra_gabexp_relacion_index_gabinete_expediente
ra_gabexp_relacion_campos_gabinete_expediente
ra_gabexp_campos_detalle_expediente
detalle_gabienete
ra_auto_rel_campos_gabinete_expediente
ra_auto_detalle_campos_expediente
```

Columnas legacy relevantes:

```text
system1_id_gabinete
default_relacion
id_relacion_gab_expe
id_campo_detalle_expediente
nombre_campo
tipo_campo
longitud_campo
id_detalle_gabinete
CAMPO
TIPO
valor_campo_expediente
valor_campo_gabinete
```

Repo/adaptador nuevo sugerido:

```text
IRadicacionExpedienteGabineteIndexRepository
```

Metodos sugeridos:

```csharp
Task<RadicacionExpedienteRelacionResult> TryGetRelacionDefaultAsync(
    int idGabinete,
    CancellationToken cancellationToken);

Task<IReadOnlyList<RadicacionExpedienteGabineteFieldValue>> TryGetValoresExpedienteParaGabineteAsync(
    long idExpediente,
    int idGabinete,
    bool relacionObligatoria,
    CancellationToken cancellationToken);
```

Regla:

```text
Esta es la primera fuente para TRD heredable cuando existe expediente relacionado.
Si la relacion es obligatoria y no existe, fail-fast.
Si no es obligatoria y no existe, warning + fallback a documento origen.
```

### 7. Expediente y valores de campos de expediente

Clase legacy invocada:

```text
ClassGaExpediente
```

Metodo legacy invocado desde relacion expediente/gabinete:

```text
SolicitaValoresCampoGabineteCampoExpediente
```

Uso:

```text
Completa valores del expediente para campos relacionados con gabinete.
```

Repo/adaptador nuevo sugerido:

```text
IRadicacionExpedienteValueRepository
```

Metodo sugerido:

```csharp
Task<IReadOnlyDictionary<string, object?>> GetValoresExpedienteAsync(
    long idExpediente,
    IReadOnlyCollection<RadicacionExpedienteCampoMap> campos,
    CancellationToken cancellationToken);
```

Regla:

```text
Si no se encuentra la clase/tabla moderna equivalente, DETENER e informar que falta estructura de expediente.
```

## MATRIZ DE REPOS NUEVOS SUGERIDOS

| Repositorio | Responsabilidad | Fuente legacy | Obligatorio |
| --- | --- | --- | --- |
| `IRadicacionRespuestaContextRepository` | Contexto radicado/respuesta/tarea/plantilla. | `Class_ra_respuesta_radicado`, `Classgestionrespuesta` | Si el contexto no llega en `StorageContext`. |
| `IRadicacionPlantillaGabineteRepository` | Resolver gabinete default por plantilla. | `Retorna_gabinete_default_plantilla_radicado` | Si `StorageContext` no trae gabinete destino. |
| `IRadicacionPlantillaGabineteFieldMapRepository` | Mapear campos plantilla -> gabinete. | `Class_ra_relacion_plantilla_gabinete` | Condicional. |
| `IRadicacionExpedienteGabineteIndexRepository` | Relacion expediente -> gabinete y valores heredables. | `Class_Ra_gabexp...` | Si hay expediente relacionado. |
| `IRadicacionExpedienteValueRepository` | Leer valores reales del expediente. | `ClassGaExpediente` | Si no hay servicio moderno equivalente. |
| `IRadicacionDocumentoOrigenIndexRepository` | Fallback TRD desde documento/gabinete origen. | `workflow\ClassAlmacenamiento.vb` | Si no hay expediente. |
| `IStorageGabineteMetadataProvider` | Estructura real de gabinete. | `DETALLE_GABIENETE` / metadata moderna | Reutilizar existente. |

## ORDEN DE BUSQUEDA EN CODIGO MODERNO

Antes de crear repositorios nuevos, buscar en el codigo actual:

```text
MiApp.Repository/Repositorio/Radicacion/
MiApp.Repository/Repositorio/GestorDocumental/
MiApp.Repository/Repositorio/Workflow/
MiApp.Services/Service/Radicacion/
MiApp.Services/Service/GestorDocumental/
MiApp.Models/Models/Radicacion/
MiApp.Models/Models/GestorDocumental/
```

Buscar nombres o conceptos:

```text
SolicitaGabineteRadicadoWorkflow
Solicita_datos_gestion_estructura_base_datos
SolicitaDatosGestion
Expediente
IdImagen
IdTareaWorkflow
Radicado
PlantillaGabinete
RelacionPlantillaGabinete
RelacionExpedienteGabinete
DETALLE_GABIENETE
IStorageGabineteMetadataProvider
```

Regla:

```text
Si existe repo moderno equivalente, extenderlo solo si respeta SRP.
Si extenderlo mezcla responsabilidades, crear adaptador especifico para Cabinet Index Providers.
```

## FUENTES REQUERIDAS

### Fuente expediente

Debe resolver:

```text
Existe expediente relacionado?
IdExpediente
IdArea
IdSerie
IdSubSerie
NombreArea
NombreSerie
NombreSubSerie
```

Si no se conoce la tabla exacta:

```text
DETENER implementacion y solicitar estructura.
NO inventar SQL.
```

### Fuente documento origen

Debe resolver solo si no hay expediente:

```text
Gabinete origen
IdImagen / IdDocumento origen
ID_AREA
ID_SERIE
ID_SUB_SERIE
NOMBREAREA / equivalente
NOMBRESERIE
NOMBRESUBSERIE
```

Puede leer para auditoria, pero no usar como autoridad:

```text
ID_TIPODOCUMENTO
TIPODOCUMENTO
```

### Fuente plantilla/gabinete

Debe resolver si aplica:

```text
IdPlantillaRadicado
IdGabinete
NombreGabinete
CampoBusqueda default
```

### Fuente metadata gabinete

Debe reutilizar:

```text
IStorageGabineteMetadataProvider
```

o equivalente existente.

## CONTRATOS SUGERIDOS

Usar nombres equivalentes si el repositorio ya tiene convencion:

```csharp
public interface IRadicacionCabinetIndexSourceRepository
{
    Task<RadicacionExpedienteSourceResult> TryGetExpedienteAsync(...);
    Task<RadicacionDocumentoOrigenSourceResult> TryGetDocumentoOrigenAsync(...);
    Task<RadicacionGabineteSourceResult> TryGetGabineteAsync(...);
}
```

Resultados:

```text
Found
NotFound
Warnings
TechnicalError
SourceName
ResolvedFields
```

## SEGURIDAD EN TABLAS DINAMICAS

Antes de consultar una tabla dinamica:

1. resolver gabinete desde metadata/configuracion;
2. validar que el nombre exista;
3. validar caracteres permitidos;
4. no aceptar nombre de tabla directo desde request;
5. parametrizar `IdImagen`, `Radicado`, `IdTareaWorkflow` y demas valores.

## RUNTIME VALIDATION OBLIGATORIA

Validar:

- repository null;
- connection string faltante;
- `IdGabinete <= 0` cuando sea requerido;
- `NombreGabinete` vacio;
- `IdImagen <= 0` para documento origen;
- resultado con `Found=true` pero campos vacios;
- resultado con `NotFound` y error tecnico simultaneo;
- nombres de columnas no permitidos;
- metadata de gabinete ausente;
- mapping TRD incompleto.

## OBSERVABILIDAD

Logs Information:

- fuente expediente consultada;
- fuente documento origen consultada;
- fuente gabinete consultada.

Logs Warning:

- expediente no encontrado;
- documento origen no encontrado;
- mapping incompleto;
- campo opcional no resuelto.

Logs Error:

- SQL/configuracion invalida;
- metadata gabinete invalida;
- acceso inseguro a tabla dinamica.

Campos minimos:

```text
requestId
usuarioId
radicado
idTareaWorkflow
idGabinete
nombreGabinete
sourceName
found
fieldsResolved
durationMs
errorCode
metaStatus
```

Prohibido registrar:

```text
tokens
passwords
connection strings
contenido documental
SQL sensible
```

## PRUEBAS OBLIGATORIAS

1. Expediente encontrado retorna TRD heredable.
2. Expediente no encontrado no falla si fallback permitido.
3. Documento origen encontrado retorna TRD heredable.
4. Documento origen ignora `ID_TIPODOCUMENTO`.
5. Documento origen ignora `TIPODOCUMENTO`.
6. Nombre de gabinete invalido falla.
7. Metadata faltante falla controlado.
8. No se concatena valor de usuario como tabla dinamica.
9. NotFound y Error tecnico son estados distintos.

Pruebas tecnicas obligatorias:

```text
build
unit
focal
repository
DI si se registran nuevos servicios/repositorios
contract si cambia API/JSON
controller si toca API
mapping si toca DTO/Model
```

Validaciones minimas:

- `dotnet build` sobre la solucion o proyecto afectado;
- unit tests de repositories/adaptadores con DB mock/fake sin tocar DB real;
- pruebas focales del provider RADICACION o resolutor de fuentes;
- pruebas de seguridad para tabla dinamica y parametros;
- pruebas de diferenciacion NotFound/Error tecnico;
- pruebas de DI si se agregan interfaces nuevas.

E2E:

```text
Tools/e2e-agent/
```

No ejecutar E2E si el cambio se limita a repositories internos sin endpoint nuevo ni flujo funcional end-to-end. Si se toca API, StorageEngineV2 funcional, frontend o flujo completo, ejecutar E2E o documentar justificacion formal.

## DOCUMENTACION TECNICA OBLIGATORIA

Crear:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUMCORE-[ID]-fuentes-radicacion-indices-gabinete/
```

Con:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
01-Arquitectura.md
02-Fuentes-Datos.md
03-Diagrama-Secuencia.md
04-Diagrama-Clases.md
04-Contratos.md
05-Riesgos-SQL-Dinamico.md
05-Pruebas.md
06-Observabilidad.md
07-Changelog.md
```

Si toca API o contrato HTTP, agregar:

```text
02-Modelo-De-Requerimientos.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Los diagramas deben incluir Mermaid o representacion grafica renderizable.

Documentar funciones, parametros, retorno y errores para toda funcion nueva o modificada relevante.

Actualizar si aplica:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/02-Arquitectura.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/04-Diagrama-Clases.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/05-Diagramas-Secuencia.md
```

## CRITERIOS DE ACEPTACION

- Fuentes internas implementadas.
- Provider aun no hace merge final.
- No se sobrescribe tipo documental frontend.
- Consultas dinamicas protegidas.
- Tests verdes.
- Documentacion creada.

## ENTREGABLE FINAL

Entregar:

- archivos modificados por repo;
- matriz de repositorios/adaptadores creados o ajustados;
- matriz de modelos internos creados o reutilizados;
- fuentes legacy consultadas y decision tomada;
- consultas implementadas y estrategia de seguridad para tablas dinamicas;
- validaciones runtime implementadas;
- pruebas ejecutadas con comando y resultado;
- documentacion tecnica creada o actualizada;
- confirmacion de endpoints intactos;
- confirmacion de JSON publico intacto;
- confirmacion de SQL parametrizado y sin concatenacion insegura;
- confirmacion de DI modular si aplica;
- riesgos residuales;
- justificacion si no se ejecuta E2E.

## INSTRUCCION FINAL

Implementar fuentes/repositories de RADICACION para obtener TRD heredable desde expediente y, solo si no existe expediente, desde documento origen, dejando el tipo documental como dato exclusivo del frontend.
