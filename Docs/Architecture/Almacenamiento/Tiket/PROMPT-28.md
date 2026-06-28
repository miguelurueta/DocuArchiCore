# PROMPT ARQUITECTONICO - TICKET BE

# SCRUMCORE-[ID] - API TRANSVERSAL DE TIPOLOGIAS DOCUMENTALES PARA CARGA DE ARCHIVOS

## ROL ESPERADO

Actua como arquitecto senior y desarrollador backend .NET 10. Debes implementar una funcionalidad productiva, mantenible y alineada con los patrones existentes del repo `DocuArchiCore`.

Tu trabajo no es copiar el legacy VB.NET: debes migrar la funcionalidad de forma estandarizada, segura, testeable, observable y compatible con los patrones actuales del backend.

Debes trabajar con criterio enterprise en:

- APIs REST en .NET.
- Clean Architecture pragmatica.
- `AppResponses<T>`.
- Controllers con `[Authorize]`.
- Claims `defaulalias` y `usuarioid`.
- Service layer.
- Repository layer con Dapper.
- `IDapperCrudEngine` y `QueryOptions` cuando aplique.
- SQL parametrizado.
- Observabilidad con `ILogger`.
- Pruebas unitarias, focales, repository y E2E.
- Documentacion tecnica versionada.

## CONTEXTO

En el sistema legacy VB.NET existen varias formas de listar tipologias documentales para carga de archivos segun modulo:

- Produccion documental.
- Radicacion / gestion correspondencia.
- Workflow.
- TRD por serie.
- TRD por subserie.
- Migracion / reclasificacion.

En el legacy algunas rutas devuelven `ID_TIPO_DOCUMENTAL_CHEQUEO`, pero en el nuevo sistema ese dato no se debe usar ni exponer.

Regla funcional definitiva:

Todos los modulos deben devolver exactamente el mismo tipo de dato:

- `Id = tipo_doc_series.Id_Tipo_Doc_Series`
- `Descripcion = tipo_doc_series.Descripcion_Documento`

El endpoint debe usar como referencia el patron existente de:

```text
DocuArchi.Api/Controllers/GestionCorrespondencia/Firmas/SolicitaListaFirmasAutorizadasDocumentoController.cs
MiApp.Services/Service/GestionCorrespondencia/Firmas/ServiceSolicitaListaFirmasAutorizadasDocumento.cs
MiApp.Repository/Repositorio/GestionCorrespondencia/Firmas/SolicitaListaFirmasAutorizadasDocumentoRepository.cs
MiApp.DTOs/DTOs/Common/ResponseDropdownDto.cs
MiApp.DTOs/DTOs/Utilidades/AppResponses.cs
```

Ese patron usa:

- `[Authorize]`.
- claim `defaulalias`.
- claim `usuarioid` cuando aplique.
- `AppResponses<List<ResponseDropdownDto>>`.
- service layer.
- repository layer.
- `IDapperCrudEngine` / Dapper.
- logs con `ILogger`.

## OBJETIVO

Implementar una API estandar para listar tipologias documentales aplicables a carga de archivos en todos los modulos.

Endpoint esperado:

```http
GET /api/gestor-documental/tipologias-documentales
```

Debe recibir un contexto de consulta y los parametros necesarios para ese contexto.

Contextos minimos requeridos.

El parametro `contexto` debe normalizarse a valores canonicos en mayuscula. No usar slugs con guiones como contrato publico.

- `PRODUCCION`
- `RADICACION`
- `WORKFLOW`
- `TRD_SERIE`
- `TRD_SUBSERIE`
- `MIGRACION`

Respuesta obligatoria:

```csharp
AppResponses<List<ResponseDropdownDto>>
```

Cada item debe construirse asi:

```csharp
new ResponseDropdownDto
{
    Id = tipo_doc_series.Id_Tipo_Doc_Series,
    Descripcion = tipo_doc_series.Descripcion_Documento
}
```

## RESTRICCIONES CRITICAS

1. No exponer `ID_TIPO_DOCUMENTAL_CHEQUEO`.
2. No devolver `ra_dig_tipos_docum_lista_chequeo.ID_TIPO_DOCUMENTAL_CHEQUEO` como `Id`.
3. SQL concatenado queda prohibido con valores de entrada.
4. No depender de sesion legacy.
5. No crear endpoints separados por modulo salvo que exista una razon tecnica documentada y aprobada.
6. No mezclar logica SQL en el controller.
7. No hacer que el frontend conozca tablas legacy.
8. No romper el contrato `AppResponses<List<ResponseDropdownDto>>`.
9. Validar todos los parametros segun contexto.
10. Mantener parentesis correctos en consultas con `OR tipo_doc_trasversal = 1`.
11. No introducir Entity Framework.
12. No registrar secretos, tokens, claims completos, connection strings, SQL sensible ni datos personales innecesarios en logs.
13. No crear documentacion en raiz del repo.

Consulta legacy ambigua prohibida:

```sql
WHERE sub_serie_id_serie = @idSubSerie
AND Estado_Tipo = 1
OR tipo_doc_trasversal = 1
```

Consulta nueva obligatoria:

```sql
WHERE (sub_serie_id_serie = @idSubSerie AND Estado_Tipo = 1)
   OR tipo_doc_trasversal = 1
```

## ESTRUCTURA AFECTADA

Revisar primero patrones existentes en:

```text
DocuArchi.Api/Controllers/GestionCorrespondencia/Firmas/SolicitaListaFirmasAutorizadasDocumentoController.cs
MiApp.Services/Service/GestionCorrespondencia/Firmas/ServiceSolicitaListaFirmasAutorizadasDocumento.cs
MiApp.Repository/Repositorio/GestionCorrespondencia/Firmas/SolicitaListaFirmasAutorizadasDocumentoRepository.cs
MiApp.DTOs/DTOs/Common/ResponseDropdownDto.cs
MiApp.DTOs/DTOs/Utilidades/AppResponses.cs
```

Implementar la funcionalidad en dominio `GestorDocumental`, no en `GestionCorrespondencia`, porque sera transversal.

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Rutas por repo o ruta de tooling explicita:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
```

Controller:

```text
DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesController.cs
```

Service:

```text
MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/ServiceSolicitaListaTipologiasDocumentales.cs
```

Repository:

```text
MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRepository.cs
```

DTO request/query si es necesario:

```text
MiApp.DTOs/DTOs/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRequest.cs
```

DI modular:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
```

Si ya existe extension modular equivalente para `GestorDocumental`, agregar ahi los registros. `Program.cs` solo puede invocar una llamada de alto nivel como:

```csharp
builder.Services.AddGestorDocumental(builder.Configuration);
builder.Services.Add<Modulo>(builder.Configuration);
```

Queda prohibido agregar registros directos `AddScoped` en `Program.cs`.

## CONTRATO API

Query params:

```http
GET /api/gestor-documental/tipologias-documentales?contexto=PRODUCCION&idExpediente=123
GET /api/gestor-documental/tipologias-documentales?contexto=RADICACION&idTipoTramite=10&tipoPlantillaTramite=RADICACION%20ENTRANTE
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTipoTramite=10&tipoPlantillaTramite=RADICACION%20ENTRANTE
GET /api/gestor-documental/tipologias-documentales?contexto=TRD_SERIE&idSerie=20
GET /api/gestor-documental/tipologias-documentales?contexto=TRD_SUBSERIE&idSubSerie=30
GET /api/gestor-documental/tipologias-documentales?contexto=MIGRACION&idSerie=20
GET /api/gestor-documental/tipologias-documentales?contexto=MIGRACION&idSubSerie=30
```

DTO sugerido:

```csharp
public sealed class SolicitaListaTipologiasDocumentalesRequest
{
    public string Contexto { get; set; } = string.Empty;
    public long? IdExpediente { get; set; }
    public long? IdTipoTramite { get; set; }
    public string? TipoPlantillaTramite { get; set; }
    public long? IdSerie { get; set; }
    public long? IdSubSerie { get; set; }
}
```

Swagger/OpenAPI debe reflejar:

- endpoint GET;
- query params;
- `[Authorize]`;
- respuesta `AppResponses<List<ResponseDropdownDto>>`;
- codigos HTTP esperados;
- errores funcionales y de validacion.

## FLUJO OFICIAL

### Controller

Debe:

0. Declarar `[ApiController]`, `[Authorize]` y ruta fisica canonica `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.
1. Validar claim `defaulalias`.
2. Obtener `HttpContext.TraceIdentifier` como `requestId`.
3. Recibir query params en DTO.
4. Delegar al service.
5. Retornar `BadRequest(result)` si `success == false`.
6. Retornar `Ok(result)` si `success == true`.
7. No ejecutar SQL.
8. No acceder directamente a repositorios.
9. No SQL, no repository directo, delegar a service/use case.

### Service

Debe:

1. Validar `defaultDbAlias`.
2. Validar contexto.
3. Validar parametros requeridos por contexto.
4. Normalizar contexto a mayuscula invariante y aceptar solo los valores canonicos `PRODUCCION`, `RADICACION`, `WORKFLOW`, `TRD_SERIE`, `TRD_SUBSERIE`, `MIGRACION`.
5. Normalizar `tipoPlantillaTramite`.
6. Llamar al repository correcto.
7. Deduplicar por `Id`.
8. Ordenar por `Descripcion` si el repository no lo garantiza.
9. Retornar:
   - `success = true`, `message = "YES"`, `meta.Status = "success"` con datos.
   - `success = true`, `message = "Sin resultados"`, `meta.Status = "empty"` sin datos.
   - `success = false`, `meta.Status = "error"` ante validacion o excepcion.

Comentario obligatorio en service:

```text
Todos los contextos devuelven tipo_doc_series.Id_Tipo_Doc_Series porque es el identificador canonico nuevo para carga documental; ID_TIPO_DOCUMENTAL_CHEQUEO solo pertenece a la lista legacy de chequeo y no forma parte del contrato publico.
```

### Repository

Debe:

1. Implementar consultas parametrizadas.
2. Usar `IDapperCrudEngine` con `QueryOptions` cuando sea suficiente.
3. Usar Dapper parametrizado directo solo cuando `QueryOptions` no permita expresar correctamente la precedencia logica.
4. No usar interpolacion insegura.
5. No introducir Entity Framework.
6. Mantener orden por `Descripcion_Documento`.

Comentario obligatorio en repository de radicacion/workflow:

```text
ra_dig_tipos_docum_lista_chequeo solo filtra aplicabilidad del tramite; el ID de salida siempre sale de tipo_doc_series.Id_Tipo_Doc_Series.
```

Comentario obligatorio en consultas TRD:

```text
tipo_doc_trasversal = 1 agrega tipologias transversales sin romper la precedencia del filtro principal; por eso la condicion principal va entre parentesis.
```

## CONSULTAS OFICIALES

### Produccion por expediente

Entrada:

- `contexto = PRODUCCION`
- `idExpediente` requerido

Flujo:

1. Consultar estructura del expediente.
2. Obtener `CODIGO_SERIE` y `CODIGO_SUBSERIE`.
3. Si `CODIGO_SUBSERIE > 0`, consultar por subserie.
4. Si no, consultar por serie.

Debe devolver siempre `tipo_doc_series.Id_Tipo_Doc_Series`.

### Radicacion / Workflow por tramite

Entrada:

- `contexto = RADICACION` o `WORKFLOW`
- `idTipoTramite` requerido
- `tipoPlantillaTramite` requerido o default equivalente a `RADICACION ENTRANTE`

Entrante:

```sql
SELECT DISTINCT
    tds.Id_Tipo_Doc_Series AS Id,
    tds.Descripcion_Documento AS Descripcion
FROM ra_dig_tipos_docum_lista_chequeo rdt
INNER JOIN tipo_doc_series tds
    ON tds.Id_Tipo_Doc_Series = rdt.tipo_doc_series_Id_Tipo_Doc_Series
WHERE rdt.tipo_doc_entrante_id_Tipo_Doc_Entrante = @idTipoTramite
ORDER BY tds.Descripcion_Documento;
```

Saliente:

```sql
SELECT DISTINCT
    tds.Id_Tipo_Doc_Series AS Id,
    tds.Descripcion_Documento AS Descripcion
FROM ra_dig_tipos_docum_lista_chequeo rdt
INNER JOIN tipo_doc_series tds
    ON tds.Id_Tipo_Doc_Series = rdt.tipo_doc_series_Id_Tipo_Doc_Series
WHERE rdt.tipo_doc_saliente_id_Tip_Doc_Saliente = @idTipoTramite
ORDER BY tds.Descripcion_Documento;
```

### TRD por subserie

```sql
SELECT DISTINCT
    tds.Id_Tipo_Doc_Series AS Id,
    tds.Descripcion_Documento AS Descripcion
FROM tipo_doc_series tds
WHERE (tds.sub_serie_id_serie = @idSubSerie AND tds.Estado_Tipo = 1)
   OR tds.tipo_doc_trasversal = 1
ORDER BY tds.Descripcion_Documento;
```

### TRD por serie

```sql
SELECT DISTINCT
    tds.Id_Tipo_Doc_Series AS Id,
    tds.Descripcion_Documento AS Descripcion
FROM tipo_doc_series tds
WHERE (tds.Series_Documentales_Id_Series = @idSerie
       AND tds.Estado_Tipo = 1
       AND tds.sub_serie_id_serie IS NULL)
   OR tds.tipo_doc_trasversal = 1
ORDER BY tds.Descripcion_Documento;
```

### Migracion

Debe usar la misma logica TRD:

- Si viene `idSubSerie`, usar consulta por subserie.
- Si no, usar `idSerie`.
- Al menos uno de los dos debe venir informado.

## OBSERVABILIDAD OBLIGATORIA

Agregar logs con `ILogger` en controller, service y repository segun patron del repo.

Campos minimos:

- `requestId`
- `usuarioId` cuando exista
- `contexto`
- `alias`
- `stage` o `fase`
- `durationMs`
- `errorCode`
- `metaStatus`
- cantidad de resultados

Logs minimos:

1. Inicio en controller.
2. Validacion fallida.
3. Consulta ejecutada en service/repository.
4. Resultado exitoso o empty.
5. Error con excepcion completa, `requestId`, contexto y alias.

No loguear:

- tokens;
- claims completos;
- passwords;
- connection strings;
- SQL sensible;
- contenido documental;
- datos personales innecesarios.

`AppMeta` debe incluir:

```csharp
new AppMeta
{
    Status = "success" | "empty" | "error",
    RequestId = requestId,
    Total = data.Count
}
```

## PATRON DE ERRORES

Usar el patron vigente del repo:

- `ErrorCatalog`
- `ErrorDescriptor`
- `ErrorResponseFactory`
- `Tests`
- `Sanitizacion`
- `requestId`
- `Code`
- `UserMessage`
- `metaStatus`

Sanitizacion obligatoria de mensajes publicos. No exponer SQL, tablas internas innecesarias ni stack traces al frontend.

## PRUEBAS OBLIGATORIAS

Agregar pruebas siguiendo estilo existente en:

```text
DocuArchiCore/tests/TramiteDiasVencimiento.Tests
```

Pruebas minimas de controller:

1. Sin claim `defaulalias` retorna `BadRequest`.
2. Contexto invalido retorna `BadRequest`.
3. Parametros incompletos por contexto retornan `BadRequest`.
4. Servicio exitoso retorna `Ok`.
5. Servicio con `success=false` retorna `BadRequest`.

Pruebas minimas de service:

1. `PRODUCCION` exige `idExpediente`.
2. `RADICACION` exige `idTipoTramite`.
3. `TRD_SERIE` exige `idSerie`.
4. `TRD_SUBSERIE` exige `idSubSerie`.
5. `MIGRACION` exige `idSerie` o `idSubSerie`.
6. Deduplica por `Id`.
7. Devuelve empty cuando no hay datos.
8. No transforma `Id` a ningun valor diferente de `Id_Tipo_Doc_Series`.
9. Maneja excepcion del repository.

Pruebas minimas de repository:

1. Radicacion entrante selecciona `tds.Id_Tipo_Doc_Series`, no `rdt.ID_TIPO_DOCUMENTAL_CHEQUEO`.
2. Radicacion saliente selecciona `tds.Id_Tipo_Doc_Series`.
3. Serie usa condicion con parentesis correctos.
4. Subserie usa condicion con parentesis correctos.
5. Ordena por `Descripcion_Documento`.
6. SQL concatenado queda prohibido.
7. Usa `DapperCrudEngine` / `QueryOptions` cuando aplique.

Pruebas DI:

1. Servicios nuevos registrados por extension modular.
2. `Program.cs` solo invoca `builder.Services.AddGestorDocumental(builder.Configuration)` o equivalente de alto nivel.
3. No hay `AddScoped` directo en `Program.cs` para esta funcionalidad.

Pruebas contract/API:

1. Swagger/OpenAPI expone el endpoint.
2. Response mantiene `AppResponses<List<ResponseDropdownDto>>`.
3. `[Authorize]` preservado.
4. No existe `ID_TIPO_DOCUMENTAL_CHEQUEO` en el contrato de respuesta.

## E2E OBLIGATORIO

Si existe infraestructura E2E disponible en el repo, agregar o actualizar prueba que invoque el endpoint real con autenticacion simulada o fixture existente.

Escenarios minimos:

1. `GET /api/gestor-documental/tipologias-documentales?contexto=TRD_SERIE&idSerie=...`
2. `GET /api/gestor-documental/tipologias-documentales?contexto=RADICACION&idTipoTramite=...&tipoPlantillaTramite=RADICACION%20ENTRANTE`

Validar:

- HTTP 200.
- `success == true`.
- `data[*].id > 0`.
- `data[*].descripcion` no vacia.
- No existe campo `ID_TIPO_DOCUMENTAL_CHEQUEO` en la respuesta.

Si no se puede ejecutar E2E por ambiente, documentar formalmente:

- motivo;
- dependencia faltante;
- riesgo residual;
- prueba alternativa ejecutada;
- comando exacto pendiente.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Crear o actualizar documentacion tecnica en:

```text
Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-[ID]-tipologias-documentales-carga-archivos/
Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-[ID]-tipologias-documentales-carga-archivos/01-Resumen.md
Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-[ID]-tipologias-documentales-carga-archivos/02-Cambios-Tecnicos.md
Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-[ID]-tipologias-documentales-carga-archivos/03-Funciones.md
Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-[ID]-tipologias-documentales-carga-archivos/04-Contratos-Api.md
Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-[ID]-tipologias-documentales-carga-archivos/05-Pruebas.md
Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-[ID]-tipologias-documentales-carga-archivos/06-Observabilidad.md
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/01-Resumen.md
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/02-Cambios-Tecnicos.md
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Contratos-Api.md
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Pruebas.md
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/06-Documento-Tecnico-Frontend.md
```

Contenido minimo:

1. Proposito.
2. Endpoint.
3. Autenticacion requerida.
4. Claims requeridos.
5. Query params.
6. Contextos soportados.
7. Reglas por contexto.
8. Respuesta estandar.
9. Ejemplos request/response.
10. Nota explicita:
    - `Id` siempre es `tipo_doc_series.Id_Tipo_Doc_Series`.
    - `ID_TIPO_DOCUMENTAL_CHEQUEO` no se expone.
11. Errores comunes.
12. Relacion con legacy.
13. Funciones, parametros, retornos y errores de controller, service y repository.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE

Buscar documentacion existente relacionada con:

- gestor documental;
- carga de archivos;
- radicacion;
- workflow;
- produccion documental;
- tipologias documentales;
- catalogos/dropdowns.

Actualizarla si menciona rutas legacy, IDs ambiguos o `ID_TIPO_DOCUMENTAL_CHEQUEO`.

Si no existe documentacion previa, dejar indicado en el nuevo documento que este endpoint reemplaza las listas legacy de tipologias para carga de archivos.

Ubicar documentacion existente, actualizarla y solicitar ruta si no se encuentra.

Si no se puede determinar la ruta canonica de una documentacion existente, solicitar ruta antes de cerrar el cambio y dejar evidencia de la decision.

## DIAGRAMAS OBLIGATORIOS

Crear o actualizar:

```text
Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-[ID]-tipologias-documentales-carga-archivos/Diagramas/01-Casos-De-Uso.md
Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-[ID]-tipologias-documentales-carga-archivos/Diagramas/02-Secuencia.md
Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-[ID]-tipologias-documentales-carga-archivos/Diagramas/03-Clases.md
Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-[ID]-tipologias-documentales-carga-archivos/Diagramas/03-Estados.md
Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-[ID]-tipologias-documentales-carga-archivos/Diagramas/04-Clases.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Usar Mermaid o representacion renderizable.

## CRITERIOS DE ACEPTACION

La implementacion se considera completa solo si:

1. Endpoint compila.
2. Endpoint requiere autorizacion.
3. Usa claim `defaulalias`.
4. Responde `AppResponses<List<ResponseDropdownDto>>`.
5. Todos los contextos devuelven `Id_Tipo_Doc_Series`.
6. Nunca expone `ID_TIPO_DOCUMENTAL_CHEQUEO`.
7. Tiene logs con `requestId`.
8. Tiene pruebas unitarias/focales.
9. Tiene pruebas repository sobre SQL y precedencia logica.
10. Tiene E2E o justificacion tecnica formal.
11. Tiene documentacion tecnica nueva y actualizada.
12. No rompe pruebas existentes.
13. No introduce SQL inseguro ni concatenacion de parametros.
14. Swagger/OpenAPI refleja el endpoint.
15. DI se registra mediante extension modular, no por registros directos en `Program.cs`.

## SALIDA ESPERADA DEL AGENTE

Entregar:

- resumen de cambios;
- archivos modificados;
- confirmacion explicita de que no se expone `ID_TIPO_DOCUMENTAL_CHEQUEO`;
- contrato API final;
- pruebas ejecutadas con comandos;
- resultado E2E o justificacion formal;
- documentacion actualizada;
- riesgos residuales;
- notas de compatibilidad con legacy.

## ENTREGABLE FINAL

El entregable final debe incluir codigo, pruebas, evidencia de validacion, documentacion tecnica nueva, actualizacion de documentacion tecnica existente y resumen ejecutivo listo para revision arquitectonica.

Debe declarar explicitamente:

- endpoint implementado y ruta final;
- que `ID_TIPO_DOCUMENTAL_CHEQUEO` no se expone;
- que el `Id` publico siempre corresponde a `tipo_doc_series.Id_Tipo_Doc_Series`;
- pruebas ejecutadas y resultado;
- evidencia E2E o justificacion formal;
- documentacion nueva y existente actualizada;
- riesgos residuales.
