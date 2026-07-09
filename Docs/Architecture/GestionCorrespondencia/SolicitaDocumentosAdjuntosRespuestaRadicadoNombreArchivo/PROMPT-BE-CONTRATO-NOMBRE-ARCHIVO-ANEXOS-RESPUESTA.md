# PROMPT ARQUITECTONICO - Gestion Correspondencia

# Correccion contrato de retorno: nombre de archivo en anexos de respuesta radicado

## ROL ESPERADO

Actua como arquitecto senior backend .NET/C# y agente implementador enterprise del ecosistema DocuArchiCore. Debes leer el contexto real del repo antes de editar, respetar separacion de capas, mantener compatibilidad de contratos publicos y corregir solo el alcance solicitado.

Responsabilidades esperadas:

- Controller delgado en `DocuArchi.Api`.
- DTO publico en `MiApp.DTOs`.
- Service/use case en `MiApp.Services`.
- Repository en `MiApp.Repository` usando `DapperCrudEngine + QueryOptions`.
- Tests y documentacion en `DocuArchiCore`.
- Documentacion tecnica existente actualizada antes de crear documentacion nueva.

## Objetivo

Corregir y blindar el contrato de retorno del endpoint legacy:

```txt
GET /api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado?idRespuestaRadicado={idRespuestaRadicado}
```

La API debe devolver explicitamente el nombre del archivo de cada anexo dentro de `data[]`.

La fuente de verdad del dato es:

```txt
Tabla: ra_anexos_respuesta
Campo: nombre_archivo
```

## Problema

El consumidor frontend requiere que el nombre del archivo venga dentro del contrato de respuesta de la API. El dato existe en base de datos en `ra_anexos_respuesta.nombre_archivo`, pero el contrato debe quedar garantizado por codigo y pruebas, no solo por una inferencia del repository.

El cambio debe asegurar que cada item retornado por:

```txt
AppResponses<List<DocumentoAdjuntoRespuestaRadicadoDto>>
```

incluya el campo publico:

```txt
NombreArchivo
```

Si el frontend confirma que consume camelCase, se debe exponer tambien o ajustar explicitamente el contrato a:

```txt
nombreArchivo
```

sin romper consumidores existentes.

## RESTRICCIONES CRITICAS

- No crear columna nueva en base de datos.
- No cambiar el significado de `ra_anexos_respuesta.nombre_archivo`.
- No reemplazar el valor por nombre fisico del gabinete.
- No inventar fallback con `DIG...`, `IdImagen`, extension o ruta fisica.
- SQL concatenado queda prohibido.
- No mover SQL ni `QueryOptions` al controller.
- No mover acceso a datos al service.
- No hacer acceso directo a repositories desde controller.
- El controller debe delegar a service/use case.
- No exponer rutas fisicas, connection strings, SQL sensible, passwords, tokens, authorization headers, bearer tokens, cookies ni contenido documental en logs o respuestas.
- No cambiar globalmente `PropertyNamingPolicy` para resolver solo este endpoint.
- Mantener `AppResponses<T>` como contrato de respuesta.
- Mantener `[ApiController]`.
- Mantener `[Authorize]`.
- Mantener validacion de claims actuales.
- Si se toca el patron de errores, debe conservar sanitizacion, `requestId`, `Code`, `UserMessage`, `metaStatus` y `errorCode`.


## Contexto actual revisado

Archivos relevantes:

```txt
DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/SolicitaDocumentosAdjuntosRespuestaRadicadoController.cs
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/ServiceSolicitaDocumentosAdjuntosRespuestaRadicado.cs
MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/SolicitaDocumentosAdjuntosRespuestaRadicadoRepository.cs
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/Core/DocumentoAdjuntoRespuestaRadicadoDto.cs
tests/TramiteDiasVencimiento.Tests/SolicitaDocumentosAdjuntosRespuestaRadicadoControllerTests.cs
tests/TramiteDiasVencimiento.Tests/SolicitaDocumentosAdjuntosRespuestaRadicadoRepositoryTests.cs
tests/TramiteDiasVencimiento.Tests/DocumentosAdjuntosRespuestaControllerTests.cs
```

Documentacion tecnica existente de la API:

```txt
Docs/GestionCorrespondencia/DocumentosAdjuntosRespuestaRadicado/SCRUM-162-Arquitectura.md
Docs/GestionCorrespondencia/DocumentosAdjuntosRespuestaRadicado/SCRUM-162-Implementacion-Detallada.md
Docs/GestionCorrespondencia/DocumentosAdjuntosRespuestaRadicado/SCRUM-162-Integracion-Frontend.md
Docs/GestionCorrespondencia/DocumentosAdjuntosRespuestaRadicado/SCRUM-162-Observabilidad.md
```

Specs relacionadas:

```txt
openspec/specs/jira-scrum-162/spec.md
openspec/specs/jira-scrum-317/spec.md
```

Observaciones tecnicas:

- El controller legacy devuelve `AppResponses<List<DocumentoAdjuntoRespuestaRadicadoDto>>`.
- El DTO ya contiene `NombreArchivo`.
- El repository debe proyectar `ra_anexos_respuesta.nombre_archivo` hacia `NombreArchivo`.
- `DocuArchi.Api/Program.cs` configura `PropertyNamingPolicy = null`, por lo que el contrato JSON actual usa PascalCase.
- No se debe asumir que el frontend puede inferir el nombre desde `IdImagen`, `Gabinete`, rutas fisicas o nombres de almacenamiento.

## Regla obligatoria de documentacion existente

Esta correccion afecta una API existente. Por estandar del SKILL, el implementador debe ubicar documentacion existente y actualizar documentacion existente antes de cerrar el cambio. Si no puede encontrar la fuente documental vigente, debe solicitar ruta al usuario.

Actualizar como minimo:

| Documento existente | Actualizacion obligatoria |
| --- | --- |
| `Docs/GestionCorrespondencia/DocumentosAdjuntosRespuestaRadicado/SCRUM-162-Arquitectura.md` | Indicar que el contrato de lectura incluye `NombreArchivo`, proveniente de `ra_anexos_respuesta.nombre_archivo`. |
| `Docs/GestionCorrespondencia/DocumentosAdjuntosRespuestaRadicado/SCRUM-162-Implementacion-Detallada.md` | Documentar repository, DTO, service y controller con el mapeo `nombre_archivo -> NombreArchivo`. |
| `Docs/GestionCorrespondencia/DocumentosAdjuntosRespuestaRadicado/SCRUM-162-Integracion-Frontend.md` | Actualizar ejemplo de response para que `data[]` incluya `NombreArchivo`; aclarar nombre exacto del campo JSON esperado. |
| `Docs/GestionCorrespondencia/DocumentosAdjuntosRespuestaRadicado/SCRUM-162-Observabilidad.md` | Si se agregan logs o pruebas de contrato, registrar senales relevantes; si no cambia observabilidad, declarar explicitamente que no cambia. |

Actualizar specs si aplica:

| Spec | Actualizacion esperada |
| --- | --- |
| `openspec/specs/jira-scrum-162/spec.md` | Si el spec legacy no declara `NombreArchivo`, agregar requisito de contrato. |
| `openspec/specs/jira-scrum-317/spec.md` | Verificar consistencia con el endpoint moderno/paginado que ya menciona `NombreArchivo`. |

Reglas:

- No crear una carpeta nueva de SCRUM como unica evidencia documental.
- No duplicar la arquitectura de la API sin enlazarla con la documentacion vigente.
- No cerrar el cambio si `SCRUM-162-Integracion-Frontend.md` sigue omitiendo `NombreArchivo` en el response.
- Si el contrato final usa `NombreArchivo`, la documentacion frontend debe decir `NombreArchivo`.
- Si se decide `nombreArchivo`, la documentacion frontend debe decir `nombreArchivo` y explicar compatibilidad con `PropertyNamingPolicy = null`.
- Si se crea documentacion nueva del SCRUM, debe referenciar explicitamente los documentos existentes actualizados.

## Decision de contrato

Contrato backend obligatorio:

```json
{
  "success": true,
  "message": "YES",
  "data": [
    {
      "IdAnexoRespuesta": 1,
      "IdRespuestaRadicado": 123,
      "Radicado": "",
      "Asunto": "",
      "TipoAdjunto": "AnexoRespuesta",
      "IdImagen": 456,
      "Gabinete": "IMP03",
      "NombreArchivo": "soporte.pdf"
    }
  ],
  "meta": {
    "Status": "success"
  },
  "errors": []
}
```

Si se requiere compatibilidad frontend camelCase, documentar y probar el contrato adicional:

```json
{
  "nombreArchivo": "soporte.pdf"
}
```

No usar `nombre_archivo` como propiedad publica .NET salvo que se decida un contrato snake_case explicito y se documente como cambio de contrato.

## Reglas arquitectonicas obligatorias

- No crear columna nueva en base de datos.
- No cambiar el significado de `ra_anexos_respuesta.nombre_archivo`.
- No reemplazar el valor por nombre fisico del gabinete.
- No inventar fallback con `DIG...`, `IdImagen`, extension o ruta fisica.
- No mover SQL ni `QueryOptions` al controller.
- No mover acceso a datos al service.
- No hacer acceso directo a repository desde controller.
- No exponer rutas fisicas, connection strings, SQL, tokens ni datos sensibles.
- No cambiar globalmente `PropertyNamingPolicy` para resolver solo este endpoint.
- Mantener `AppResponses<T>` como contrato de respuesta.
- Mantener `[Authorize]` y validacion de claims actuales.

## Repos impactados

| Repo | Impacto esperado | Motivo |
| --- | --- | --- |
| `DocuArchi.Api` | Posible ajuste menor o prueba de controller | Endpoint HTTP y contrato publico. |
| `MiApp.DTOs` | Posible ajuste de contrato/atributo JSON | Garantizar propiedad publica del nombre de archivo. |
| `MiApp.Services` | Validar que no pierda el campo | Orquestacion y deduplicacion. |
| `MiApp.Repository` | Validar proyeccion desde BD | Fuente de dato `ra_anexos_respuesta.nombre_archivo`. |
| `DocuArchiCore` | Pruebas y documentacion | Tests focales y evidencia. |

No se espera impacto en:

```txt
MiApp.Models
DocuArchiCore.Web
DocuArchiCore.Abstractions
```

salvo que el analisis real demuestre lo contrario.

## Rutas canonicas por capa

Respetar rutas existentes:

```txt
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
builder.Services.Add<Modulo>(builder.Configuration)

DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/Core/
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/
MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/
```

No crear componentes paralelos ni rutas nuevas para el mismo endpoint.

## Cambios esperados por capa

### DTO

Archivo:

```txt
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/Core/DocumentoAdjuntoRespuestaRadicadoDto.cs
```

Validar que `DocumentoAdjuntoRespuestaRadicadoDto` incluya:

```csharp
public string NombreArchivo { get; set; } = string.Empty;
```

Si se decide exponer camelCase explicitamente sin cambiar politica global, evaluar atributo JSON solo si es compatible con el estandar del repo:

```csharp
[JsonPropertyName("nombreArchivo")]
public string NombreArchivo { get; set; } = string.Empty;
```

Antes de usar atributo, confirmar impacto sobre consumidores existentes que esperan `NombreArchivo`.

### Repository

Archivo:

```txt
MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/SolicitaDocumentosAdjuntosRespuestaRadicadoRepository.cs
```

La consulta debe proyectar explicitamente:

```sql
COALESCE(nombre_archivo, '') AS NombreArchivo
```

Debe mantenerse:

```txt
TableName = "ra_anexos_respuesta"
Filters["ra_respuesta_radicado_ID_RESPUESTA_RADICADO"] = idRespuestaRadicado
```

La ordenacion por nombre debe mapear:

```txt
sortField: nombreArchivo -> columna: nombre_archivo
```

SQL concatenado queda prohibido para valores de usuario.

### Service

Archivo:

```txt
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/ServiceSolicitaDocumentosAdjuntosRespuestaRadicado.cs
```

Validar que el service no pierda `NombreArchivo` cuando:

- recibe datos del repository;
- deduplica resultados;
- retorna `AppResponses<List<DocumentoAdjuntoRespuestaRadicadoDto>>`.

Si hay deduplicacion por `IdAnexoRespuesta`, `IdRespuestaRadicado`, `TipoAdjunto`, `IdImagen`, no debe eliminar ni limpiar `NombreArchivo`.

### Controller

Archivo:

```txt
DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/SolicitaDocumentosAdjuntosRespuestaRadicadoController.cs
```

El controller debe seguir siendo delgado:

- mantiene `[ApiController]`;
- mantiene `[Authorize]`;
- valida `defaulalias`;
- valida `usuarioid`;
- valida `idRespuestaRadicado`;
- delega al service;
- retorna `Ok(result)`;
- no mapea manualmente filas;
- no consulta repository;
- no contiene SQL.

### Swagger/OpenAPI

Aunque sea una correccion de API existente, verificar que Swagger/OpenAPI refleje el contrato publico cuando aplique:

- metodo HTTP;
- ruta;
- query `idRespuestaRadicado`;
- `AppResponses<T>`;
- response success con `NombreArchivo`;
- response error;
- codigos HTTP;
- autenticacion Bearer.

No crear un endpoint nuevo solo para resolver el contrato.

### Dependency Injection

No se espera cambio de DI. Si el analisis obliga a tocar DI, debe hacerse en:

```txt
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
```

`Program.cs` solo debe conservar una llamada de alto nivel:

```txt
builder.Services.Add<Modulo>(builder.Configuration)
```

Queda prohibido incluir `AddScoped`, `AddTransient`, `AddSingleton` o `AddHostedService` directamente en `Program.cs` para este fix.

### Patron de errores

No se espera crear un catalogo nuevo para este fix. Si el cambio toca manejo de errores de API critica, debe aplicar el patron:

```txt
ErrorCatalog
ErrorDescriptor
ErrorResponseFactory
Sanitizacion
requestId
Code
UserMessage
metaStatus
errorCode
```

El factory o respuesta publica no debe exponer SQL sensible, rutas fisicas, passwords, tokens, stack traces ni contenido documental.

## Contrato funcional esperado

### Request

```txt
GET /api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado?idRespuestaRadicado=123
Authorization: Bearer <token>
Accept: application/json
```

### Response success

```json
{
  "success": true,
  "message": "YES",
  "data": [
    {
      "IdAnexoRespuesta": 10,
      "IdRespuestaRadicado": 123,
      "Radicado": "",
      "Asunto": "",
      "TipoAdjunto": "AnexoRespuesta",
      "IdImagen": 456,
      "Gabinete": "IMP03",
      "NombreArchivo": "documento-usuario.pdf"
    }
  ],
  "meta": {
    "Status": "success"
  },
  "errors": []
}
```

### Response sin resultados

```json
{
  "success": true,
  "message": "Sin resultados",
  "data": [],
  "meta": {
    "Status": "empty"
  },
  "errors": []
}
```

### Response validacion

```json
{
  "success": false,
  "message": "IdRespuestaRadicado requerido",
  "data": [],
  "errors": [
    {
      "Type": "Validation",
      "Field": "idRespuestaRadicado",
      "Message": "IdRespuestaRadicado requerido"
    }
  ]
}
```

## Pruebas obligatorias

Ejecutar pruebas unit y pruebas focales segun impacto.

### Repository

Agregar o ajustar prueba en:

```txt
tests/TramiteDiasVencimiento.Tests/SolicitaDocumentosAdjuntosRespuestaRadicadoRepositoryTests.cs
```

Debe validar:

- `TableName == "ra_anexos_respuesta"`.
- `RawSelect` contiene `nombre_archivo`.
- `RawSelect` contiene `AS NombreArchivo`.
- `SortField = "nombreArchivo"` ordena por `nombre_archivo`.
- El item retornado conserva `NombreArchivo`.

Ejemplo de aserciones esperadas:

```csharp
Assert.Contains("nombre_archivo", captured.RawSelect);
Assert.Contains("AS NombreArchivo", captured.RawSelect);
Assert.Equal("a.pdf", result.data.Items.Single().NombreArchivo);
```

### Service

Agregar o ajustar prueba en:

```txt
tests/TramiteDiasVencimiento.Tests/ServiceSolicitaDocumentosAdjuntosRespuestaRadicadoTests.cs
```

Debe validar que el service conserva `NombreArchivo` en el contrato legacy:

```csharp
Assert.Equal("a.pdf", result.data.Single().NombreArchivo);
```

### Controller legacy

Agregar o ajustar prueba en:

```txt
tests/TramiteDiasVencimiento.Tests/SolicitaDocumentosAdjuntosRespuestaRadicadoControllerTests.cs
```

Debe validar que `OkObjectResult.Value` contiene `AppResponses<List<DocumentoAdjuntoRespuestaRadicadoDto>>` con:

```csharp
Assert.Equal("a.pdf", payload.data.Single().NombreArchivo);
```

### Serializacion JSON

Agregar prueba de contrato de serializacion si el bug reportado viene desde frontend o red:

```txt
tests/TramiteDiasVencimiento.Tests/SolicitaDocumentosAdjuntosRespuestaRadicadoControllerTests.cs
```

Debe serializar el payload con las opciones equivalentes a API:

```csharp
var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
{
    PropertyNamingPolicy = null
});

Assert.Contains("\"NombreArchivo\":\"a.pdf\"", json);
```

Si se decide contrato camelCase:

```csharp
Assert.Contains("\"nombreArchivo\":\"a.pdf\"", json);
```

No dejar ambiguo el nombre final del campo.

## Pruebas focales a ejecutar

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~SolicitaDocumentosAdjuntosRespuestaRadicado|FullyQualifiedName~DocumentosAdjuntosRespuestaController"
```

Si se modifica DTO o serializacion, ejecutar tambien build:

```powershell
dotnet build DocuArchiCore.sln
```

## E2E real

Si existe contexto E2E con conexion y token para Gestion Correspondencia, ejecutar prueba real en `Tools/e2e-agent/` contra una respuesta radicada que tenga filas en:

```txt
ra_anexos_respuesta
```

Consulta de validacion manual esperada en base:

```sql
SELECT
  id_anexo_respuesta,
  ra_respuesta_radicado_ID_RESPUESTA_RADICADO,
  id_imagen_gabinete,
  nombre_gabinete,
  nombre_archivo
FROM ra_anexos_respuesta
WHERE ra_respuesta_radicado_ID_RESPUESTA_RADICADO = {idRespuestaRadicado};
```

La respuesta HTTP debe contener el mismo valor de `nombre_archivo` en `data[].NombreArchivo`.

Si no se puede ejecutar E2E real, dejar justificacion formal documentada:

- motivo;
- base/ambiente no disponible;
- cobertura alternativa por pruebas focales;
- dato requerido para ejecutar E2E.

## Documentacion tecnica requerida si se implementa como SCRUM

Si esta correccion se formaliza en un SCRUM, primero actualizar la documentacion existente listada en la seccion "Regla obligatoria de documentacion existente".

Despues, crear documentacion tecnica propia del SCRUM en:

```txt
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestionCorrespondencia/GestionRespuesta/Core/SCRUM-000-contrato-nombre-archivo-anexos-respuesta/
```

Estructura minima:

```txt
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos.md
05-Pruebas.md
06-Observabilidad.md
```

Si se considera API con impacto frontend, usar estructura ampliada:

```txt
01-Resumen.md
02-Modelo-De-Requerimientos.md
03-Cambios-Tecnicos.md
04-Funciones.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
07-Pruebas.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
Diagramas/
  01-Casos-De-Uso.md
  02-Secuencia.md
  03-Estados.md
  04-Clases.md
```

La documentacion debe indicar explicitamente:

- endpoint afectado;
- documentos existentes actualizados;
- documentacion de funciones, parametros, retorno y errores;
- contrato JSON final;
- campo `NombreArchivo`;
- fuente `ra_anexos_respuesta.nombre_archivo`;
- pruebas ejecutadas;
- compatibilidad con frontend;
- riesgos residuales.

## Criterios de aceptacion

- El endpoint legacy retorna `NombreArchivo` en cada item de `data[]`.
- El valor viene de `ra_anexos_respuesta.nombre_archivo`.
- La documentacion existente de `Docs/GestionCorrespondencia/DocumentosAdjuntosRespuestaRadicado/` queda actualizada.
- `SCRUM-162-Integracion-Frontend.md` muestra un response con `NombreArchivo`.
- `SCRUM-162-Implementacion-Detallada.md` documenta el mapeo `nombre_archivo -> NombreArchivo`.
- La consulta usa `DapperCrudEngine` + `QueryOptions`.
- No se crea ni modifica estructura de BD.
- No se usa nombre fisico ni ruta fisica como fallback.
- Controller sigue delgado.
- Service no pierde el campo.
- Repository proyecta el campo explicitamente.
- Pruebas focales pasan.
- Existe prueba de contrato que falla si se elimina `NombreArchivo` del response.
- Si frontend requiere camelCase, el nombre JSON final queda probado y documentado.
- Diagramas/01-Casos-De-Uso.md existe si se crea documentacion ampliada.
- Diagramas/02-Secuencia.md existe si se crea documentacion ampliada.
- Diagramas/03-Estados.md existe si se crea documentacion ampliada.
- Diagramas/04-Clases.md existe si se crea documentacion ampliada.
- La observabilidad documenta `requestId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus` cuando aplique.

## Deuda tecnica a evitar

- Agregar propiedades duplicadas sin criterio (`NombreArchivo`, `nombreArchivo`, `nombre_archivo`) sin contrato claro.
- Cambiar `PropertyNamingPolicy` global para resolver un bug puntual.
- Hacer mapping manual en controller.
- Retornar datos de `ra_anexos_respuesta` como diccionario dinamico.
- Exponer columnas internas no solicitadas.
- Silenciar `NombreArchivo` cuando venga vacio; debe retornar cadena vacia o el valor real segun politica actual.
- Cambiar endpoints modernos relacionados sin necesidad.
- Logs con passwords.
- Logs con contenido documental.
- Logs con SQL sensible.

## ENTREGABLE FINAL

El implementador debe entregar:

- veredicto arquitectonico;
- resumen de archivos modificados;
- lista de documentos existentes actualizados;
- contrato final exacto de respuesta;
- nombre exacto del campo JSON (`NombreArchivo` o `nombreArchivo`);
- evidencia de que `ra_anexos_respuesta.nombre_archivo` es la fuente de dato;
- evidencia de pruebas unit y focales;
- evidencia de build si se modifica DTO, service, repository o controller;
- evidencia E2E en `Tools/e2e-agent/` o justificacion formal si no se pudo ejecutar;
- confirmacion de que no hubo cambio de BD;
- confirmacion de que el dato viene de `ra_anexos_respuesta.nombre_archivo`;
- riesgos residuales si no hubo E2E real;
- estado de git y rama usada.
