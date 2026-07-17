# PROMPT-09-BE-FECHA-LIMITE-FECHA-BASE-TIPO-TRAMITE

## Objetivo

Extender el endpoint existente de fecha limite de respuesta para soportar el caso legacy de cambio de tipo de tramite sobre un radicado existente, permitiendo enviar una `fechaBase` opcional sin romper el contrato actual usado para radicacion nueva.

Endpoint actual compatible:

```http
GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite={id}
```

Endpoint extendido compatible:

```http
GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite={id}&fechaBase={yyyy-MM-dd}
```

`fechaBase` debe ser opcional. Si no se envia, el resultado debe ser identico al comportamiento actual.

## Rol Esperado

Actua como arquitecto backend senior .NET del ecosistema DocuArchiCore, especialista en:

- ASP.NET Core Web API.
- Arquitectura por capas `Controller -> Service -> Repository -> DTO`.
- DapperCrudEngine y QueryOptions del proyecto.
- Migracion quirurgica de reglas legacy VB.NET.
- Compatibilidad de contratos con frontend React.
- Pruebas unitarias, focales y de contrato.

## Contexto Tecnico Actual

Archivos existentes:

```text
DocuArchi.Api/Controllers/Radicacion/Tramite/TramiteController.cs
MiApp.Services/Service/Radicacion/Tramite/FechaLimiteRespuestaService.cs
MiApp.DTOs/DTOs/Radicacion/Tramite/FechaLimiteRespuestaDto.cs
MiApp.Repository/Repositorio/Radicador/Tramite/TotalDiasVencimientoTramiteRepository.cs
MiApp.Repository/Repositorio/Radicador/Tramite/ListaDiasFeriadosTramiteRepository.cs
MiApp.Services/Service/Mapping/Radicacion/Tramite/FechaLimiteRespuestaMapping.cs
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/
```

## Rutas Canonicas Esperadas

Este prompt actualiza componentes existentes. No debe crear arquitectura paralela.

Rutas por repo o ruta de tooling explicita:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/<Nombre>Controller.cs
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
Tools/jira-open/
```

Rutas fisicas canonicas:

```text
DocuArchi.Api/Controllers/Radicacion/Tramite/TramiteController.cs
MiApp.Services/Service/Radicacion/Tramite/FechaLimiteRespuestaService.cs
MiApp.DTOs/DTOs/Radicacion/Tramite/FechaLimiteRespuestaDto.cs
MiApp.Services/Service/Mapping/Radicacion/Tramite/FechaLimiteRespuestaMapping.cs
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/FechaLimiteRespuestaServiceTests.cs
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/TramiteControllerContractTests.cs
```

Rutas solo lectura salvo brecha demostrada por pruebas:

```text
MiApp.Repository/Repositorio/Radicador/Tramite/TotalDiasVencimientoTramiteRepository.cs
MiApp.Repository/Repositorio/Radicador/Tramite/ListaDiasFeriadosTramiteRepository.cs
```

Ruta obligatoria de documentacion tecnica:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/
```

Documentos tecnicos esperados:

```text
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/01-Resumen.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/02-Cambios-Tecnicos.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/03-Funciones.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/04-Reglas-Legacy.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/05-Contratos-Api.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/05-Pruebas.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/06-Documento-Tecnico-Frontend.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/Diagramas/01-Casos-De-Uso.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/Diagramas/02-Secuencia.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/Diagramas/03-Estados.md
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/Diagramas/04-Clases.md
```

El codigo actual ya:

- expone `GET api/tramite/tramites/solicitaFechaLimiteRespuesta`;
- valida el claim `defaulalias`;
- resuelve la plantilla default de radicacion desde `ISystemPlantillaRadicadoR`;
- consulta `tipo_doc_entrante.numero_dias_vence` por plantilla y tipo de tramite;
- consulta feriados activos de `rea_001_feriados` con `ESTADO_DIA = 1`;
- calcula dias habiles en `FechaLimiteRespuestaService`;
- usa `DapperCrudEngine + QueryOptions` en repositories.

## Regla Legacy A Preservar

Referencia legacy:

```text
Gestion/ClassGestionFechas.vb
radicador/ClassRadicador.vb
```

Comportamiento requerido:

1. Resolver plantilla default de radicacion desde el alias de BD del claim `defaulalias`.
2. Consultar `tipo_doc_entrante.numero_dias_vence` por:

```sql
tipo_doc_entrante.id_Tipo_Doc_Entrante = @idTipoTramite
tipo_doc_entrante.system_plantilla_radicado_id_plantilla = @idPlantilla
```

3. Si no hay registro o `numero_dias_vence <= 0`, retornar `success = true` y `data = null`.
4. Consultar feriados activos en `rea_001_feriados` con `ESTADO_DIA = 1`.
5. Calcular fecha limite sumando dias habiles.
6. Excluir sabados, domingos y feriados.
7. Retornar `FechaLimiteRespuesta` en formato `yyyy-MM-dd`.

## Semantica De Fecha Base

La fecha base no se cuenta como dia habil inicial.

El primer dia potencialmente contado es el dia calendario siguiente a `startDate`.

```csharp
var startDate = (fechaBase ?? _todayProvider()).Date;
```

Ejemplo conceptual:

- `fechaBase = 2026-07-16`
- `numero_dias_vence = 1`
- si `2026-07-17` es habil y no feriado, la fecha limite es `2026-07-17`.

Esta semantica debe preservar exactamente el comportamiento actual para radicacion nueva, donde no se envia `fechaBase` y se usa `_todayProvider().Date`.

## Cambio Requerido

### Controller

Todo controller debe estar bajo:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/<Nombre>Controller.cs
```

Ruta fisica canonica de este cambio:

```text
DocuArchi.Api/Controllers/Radicacion/Tramite/TramiteController.cs
```

Actualizar solo el endpoint existente:

```csharp
[HttpGet("tramites/solicitaFechaLimiteRespuesta")]
public async Task<ActionResult<AppResponses<FechaLimiteRespuestaDto>>> SolicitaFechaLimiteRespuesta(
    int idTipoTramite,
    [FromQuery] DateTime? fechaBase = null)
```

Mantener la validacion existente:

```csharp
_claimValidationService.ValidateClaim<string>("defaulalias")
```

Delegar al servicio con:

```csharp
await _fechaLimiteRespuestaService.SolicitaFechaLimiteRespuesta(
    idTipoTramite,
    validation.ClaimValue,
    fechaBase);
```

No crear controller nuevo. No cambiar la ruta base `api/tramite`.

Contrato obligatorio del controller existente:

- Mantener `[ApiController]`.
- Mantener `[Authorize]`.
- Mantener el wrapper generico `AppResponses<T>`.
- Mantener respuesta `AppResponses<FechaLimiteRespuestaDto>`.
- Controller sin SQL; no SQL en controller.
- Controller sin acceso directo a repositories; no acceso directo a repositories desde controller.
- Controller solo valida entrada/claims y debe delegar a service/use case.
- Mantener o actualizar Swagger/OpenAPI del endpoint si el proyecto expone metadatos del controller.

### Service

Extender la interfaz existente de forma compatible:

```csharp
Task<AppResponses<FechaLimiteRespuestaDto>> SolicitaFechaLimiteRespuesta(
    int idTipoTramite,
    string defaultDbAlias,
    DateTime? fechaBase = null);
```

Implementar la fecha inicial asi:

```csharp
var startDate = (fechaBase ?? _todayProvider()).Date;
var fechaLimite = CalculateBusinessDueDate(startDate, diasResult.data, feriados);
```

Mantener la logica de dias habiles centralizada en `FechaLimiteRespuestaService`.

### DTO

Agregar solo si se acepta el cambio aditivo en respuesta:

```csharp
public DateTime? FechaBase { get; set; }
```

No agregar `UsaDiasHabiles` en este cambio. Ese campo no es necesario para el caso funcional y modifica el contrato sin aportar comportamiento.

Si se agrega `FechaBase`, actualizar tambien el modelo interno `FechaLimiteRespuestaModel` y `FechaLimiteRespuestaMapping`.

### Repository

No modificar repositories salvo que una prueba demuestre una brecha real.

Los repositories actuales ya cumplen:

- `TotalDiasVencimientoTramiteRepository`: consulta `tipo_doc_entrante` por plantilla y tipo de tramite usando `DapperCrudEngine + QueryOptions`.
- `ListaDiasFeriadosTramiteRepository`: consulta feriados activos con `ESTADO_DIA = 1` usando `DapperCrudEngine + QueryOptions`.

Queda prohibido:

- crear repositorios nuevos;
- usar SQL string concatenado;
- saltarse `DapperCrudEngine + QueryOptions`;
- duplicar consultas ya existentes.

## Validaciones Defensivas

Agregar validacion en el service:

- `idTipoTramite <= 0` debe responder `success = false` con error de validacion.
- `defaultDbAlias` vacio mantiene el comportamiento actual de error controlado.
- `fechaBase = null` es valido.

No exponer stack traces ni mensajes tecnicos de excepcion al usuario final.

Si ocurre excepcion no controlada, retornar mensaje sanitizado, por ejemplo:

```text
Error calculando fecha limite de respuesta
```

El detalle tecnico no debe enviarse en `AppError.Message` ni `UserMessage`.

Si se introduce o modifica patron de errores para esta API critica, debe respetar el estandar enterprise del proyecto:

- `ErrorCatalog`.
- `ErrorDescriptor`.
- `ErrorResponseFactory`.
- Sanitizacion de mensajes.
- `requestId` en errores o metadata.
- `Code` / `errorCode` en errores o metadata.
- `metaStatus` consistente con el resultado.

No introducir un patron paralelo de errores si el flujo existente ya tiene un estandar local suficiente; en ese caso documentar la decision y mantener compatibilidad.

## Observabilidad Y Logs

Mantener observabilidad existente si el flujo ya la maneja:

- `requestId`.
- `usuarioId`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No agregar logs con datos sensibles.

Queda prohibido registrar:

- tokens;
- passwords;
- connection strings;
- contenido documental;
- SQL sensible;
- valores de campos del usuario si pueden contener datos personales;
- stack traces completos en respuesta al usuario final.

## Pruebas Obligatorias

Actualizar o agregar pruebas en:

```text
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/
```

Casos minimos:

1. Sin `fechaBase`, usa `_todayProvider().Date` y conserva comportamiento actual.
2. Con `fechaBase`, calcula desde esa fecha base.
3. El calculo empieza en el dia siguiente a `fechaBase`.
4. Omite sabados y domingos.
5. Omite feriados devueltos por `ListaDiasFeriadosTramiteRepository`.
6. `numero_dias_vence = 0` retorna `success = true` y `data = null`.
7. `idTipoTramite <= 0` retorna `success = false` y error de validacion.
8. Controller acepta query `fechaBase=yyyy-MM-dd`.
9. Controller conserva compatibilidad cuando no se envia `fechaBase`.
10. No se expone `ex.Message` en errores controlados.
11. Ejecutar build segun impacto:

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

12. Ejecutar pruebas focales:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~FechaLimiteRespuestaServiceTests|FullyQualifiedName~TramiteControllerContractTests"
```

Pruebas objetivo:

```text
FechaLimiteRespuestaServiceTests.cs
TramiteControllerContractTests.cs
FechaLimiteRespuestaServiceIntegrationTests.cs si aplica
```

## Documentacion Tecnica

Como es una actualizacion/FIX de un endpoint existente, antes de crear documentacion nueva se debe ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra una ruta vigente.

Ruta obligatoria de documentacion tecnica:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
```

Crear o actualizar documentacion tecnica separada en:

```text
Docs/Radicacion/Tramite/Core/Fecha-Limite-Fecha-Base-Tipo-Tramite/
```

La documentacion debe explicar:

- objetivo funcional;
- contrato API antes/despues;
- compatibilidad del endpoint sin `fechaBase`;
- semantica de conteo desde el dia siguiente;
- funciones modificadas, parametros, retorno y errores;
- reglas legacy preservadas;
- pruebas ejecutadas;
- riesgos residuales;
- impacto frontend.

Documentar funciones, parametros, retorno y errores para:

- `TramiteController.SolicitaFechaLimiteRespuesta`.
- `IFechaLimiteRespuestaService.SolicitaFechaLimiteRespuesta`.
- `FechaLimiteRespuestaService.SolicitaFechaLimiteRespuesta`.
- `FechaLimiteRespuestaModel` si se agrega `FechaBase`.
- `FechaLimiteRespuestaDto` si se agrega `FechaBase`.

El documento `05-Contratos-Api.md` debe incluir ejemplos:

```http
GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=1
GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=1&fechaBase=2026-07-16
```

El documento `06-Documento-Tecnico-Frontend.md` debe aclarar que el frontend no calcula feriados y solo envia `fechaBase` cuando cambia el tipo de tramite sobre un radicado existente.

## Criterios De Aceptacion

- `GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=1` sigue funcionando igual.
- `GET /api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=1&fechaBase=2026-07-16` calcula desde `2026-07-16`.
- La respuesta mantiene `AppResponses<FechaLimiteRespuestaDto>`.
- No se crean controllers, repositories ni servicios paralelos.
- No se cambia la ruta base `api/tramite`.
- No se calculan feriados en frontend.
- La logica de dias habiles permanece centralizada en `FechaLimiteRespuestaService`.
- Repositories existentes se conservan salvo brecha demostrada por prueba.
- Errores tecnicos quedan sanitizados.

## No Hacer

- No crear un endpoint nuevo.
- No crear controller nuevo.
- No cambiar nombres usados por frontend sin compatibilidad.
- No calcular feriados en frontend.
- No agregar `UsaDiasHabiles` en este cambio.
- No modificar repositories si no hay brecha demostrada.
- No usar SQL string concatenado.
- No exponer stack traces ni mensajes tecnicos de excepcion.
- No alterar el comportamiento de radicacion nueva cuando `fechaBase` no viene.

## Restricciones Criticas

- Este prompt es una actualizacion de endpoint existente, no una API nueva.
- No crear controller nuevo.
- No crear repository nuevo.
- No crear service paralelo.
- No crear tablas ni migraciones SQL.
- No cambiar la ruta base `api/tramite`.
- No cambiar el wrapper de respuesta `AppResponses<FechaLimiteRespuestaDto>`.
- No romper el contrato actual sin `fechaBase`.
- No mover la logica de dias habiles fuera de `FechaLimiteRespuestaService`.
- No calcular feriados en frontend.
- No duplicar consultas existentes.
- No usar SQL manual concatenado ni SQL interpolado con datos del usuario.
- No saltarse `DapperCrudEngine + QueryOptions` si se llegara a tocar repository por brecha demostrada.
- No agregar `UsaDiasHabiles` en este cambio.
- No exponer datos sensibles ni mensajes tecnicos en errores.
- No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.
- Si el DTO agrega `FechaBase`, debe ser cambio aditivo y documentado como riesgo para clientes con validacion estricta del shape JSON.

## ENTREGABLE FINAL

El cierre debe incluir:

- archivos modificados;
- pruebas ejecutadas y resultado;
- resultado de build;
- confirmacion de compatibilidad del endpoint sin `fechaBase`;
- ejemplo del endpoint con `fechaBase`;
- confirmacion de que no se crearon repositories ni controller nuevo;
- documentacion tecnica creada;
- diagramas creados;
- riesgo residual si el frontend espera shape exacto del DTO y se decide agregar `FechaBase`.
