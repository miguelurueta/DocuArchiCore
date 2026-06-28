# SCRUM-303 - Pruebas

## Resumen

Se agregaron pruebas focales en `DocuArchiCore/tests/TramiteDiasVencimiento.Tests` para controller, service, contrato, DI y SQL por inspeccion. Tambien se agrego y ejecuto E2E vivo en `Tools/e2e-agent` contra `DocuArchi.Api` local y base documental real.

## Comandos ejecutados

### Build

Comando:

```powershell
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

Resultado:

```text
PASS, 0 errores
```

Observaciones:

- El build emitio advertencias historicas de nulabilidad/plataforma en otros modulos.
- No quedaron errores de compilacion en SCRUM-303.

### Tests focales

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter TipologiasDocumentales
```

Resultado:

```text
PASS, 16/16
```

### E2E live

Comando:

```powershell
$env:RUN_SCRUM303_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5000'
$env:E2E_DEFAULT_ALIAS='DA'
npm.cmd --prefix Tools/e2e-agent run test -- test/scrum303TipologiasDocumentales.live.e2e.test.js
```

Resultado:

```text
PASS, 1/1
```

Evidencia generada:

```text
Tools/e2e-agent/reports/scrum-303-tipologias-documentales-live/summary.json
```

Datos reales obtenidos:

| Contexto | Parametros reales | HTTP | Filas | Muestra |
|---|---|---|---|---|
| `TRD_SERIE` | `idSerie=5` | 200 | 1 | `id=49`, `descripcion=Documento Extremo` |
| `RADICACION` | `idTipoTramite=1`, `tipoPlantillaTramite=RADICACION ENTRANTE` | 200 | 2 | `id=85`, `descripcion=Derecho De Petición`; `id=86`, `descripcion=Respuesta` |

Validaciones del E2E:

- Login real retorna HTTP 200 y token.
- El endpoint real retorna HTTP 200.
- `success=true`.
- `data.length > 0`.
- Cada fila tiene `id > 0`.
- Cada fila tiene `descripcion` no vacia.
- La respuesta no contiene `ID_TIPO_DOCUMENTAL_CHEQUEO`.
- La respuesta no contiene `IdTipoDocumentalChequeo`.

### OpenSpec

Comando:

```powershell
openspec.cmd validate scrum-303-implementacion-api-tipologias-documental --strict
```

Resultado:

```text
PASS
```

Nota: OpenSpec imprimio errores de flush de PostHog por red restringida despues de validar. No afecta el resultado de validacion del cambio.

## Pruebas de controller

Archivo: `tests/TramiteDiasVencimiento.Tests/SolicitaListaTipologiasDocumentalesControllerTests.cs`

| Prueba | Cobertura |
|---|---|
| `Get_CuandoClaimAliasEsInvalido_RetornaBadRequest` | Falta `defaulalias`; no invoca service |
| `Get_CuandoServiceRetornaSuccess_RetornaOk` | Service exitoso retorna `OkObjectResult` |
| `Get_CuandoServiceRetornaFalse_RetornaBadRequest` | Service con `success=false` retorna `BadRequestObjectResult` |

## Pruebas de service

Archivo: `tests/TramiteDiasVencimiento.Tests/ServiceSolicitaListaTipologiasDocumentalesTests.cs`

| Prueba | Cobertura |
|---|---|
| `SolicitaListaTipologiasDocumentalesAsync_ValidaParametrosPorContexto` | Parametros obligatorios por contexto |
| `SolicitaListaTipologiasDocumentalesAsync_ContextoInvalido_RetornaError` | Slug legacy rechazado |
| `SolicitaListaTipologiasDocumentalesAsync_DeduplicaOrdenaYConservaIdCanonico` | Deduplicacion por `Id`, ordenamiento y preservacion canonica |
| `SolicitaListaTipologiasDocumentalesAsync_SinDatos_RetornaEmpty` | Respuesta empty |
| `SolicitaListaTipologiasDocumentalesAsync_RepositoryThrow_RetornaErrorSanitizado` | Sanitizacion de error de repository |

## Pruebas de arquitectura, contrato y repository por inspeccion

Archivo: `tests/TramiteDiasVencimiento.Tests/SolicitaListaTipologiasDocumentalesArchitectureTests.cs`

| Prueba | Cobertura |
|---|---|
| `AddGestorDocumental_RegistraServicioYRepositorioComoScoped` | DI scoped |
| `Program_UsaExtensionModularSinRegistrarTipologiasDirectamente` | `Program.cs` no registra `AddScoped` directo |
| `Dto_NoExponeIdLegacyDeListaChequeo` | DTO no contiene identificador legacy |
| `RepositorySql_UsaIdCanonicoYPrecedenciaTrd` | SQL usa `tds.Id_Tipo_Doc_Series AS Id`, precedencia TRD y orden |

## E2E

Ruta oficial: `Tools/e2e-agent/test/scrum303TipologiasDocumentales.live.e2e.test.js`

Estado: ejecutado y aprobado.

La prueba es opt-in para evitar llamadas vivas accidentales:

```text
RUN_SCRUM303_LIVE_E2E=1
```

La prueba no usa mocks. Hace login real con `Tools/e2e-agent/config.local.json`, obtiene token y consulta el endpoint real. Para no depender de IDs quemados, busca el primer `idSerie` y `idTipoTramite` dentro de un rango configurable que retorne filas reales.

Escenarios cubiertos:

| Escenario | Request | Validacion |
|---|---|---|
| TRD serie | `contexto=TRD_SERIE&idSerie=5` | HTTP 200, `success=true`, `data[*].id > 0`, filas reales |
| Radicacion entrante | `contexto=RADICACION&idTipoTramite=1&tipoPlantillaTramite=RADICACION ENTRANTE` | HTTP 200, `success=true`, filas reales, sin `ID_TIPO_DOCUMENTAL_CHEQUEO` |

## Riesgo residual de pruebas

- No se valida Swagger renderizado mediante cliente OpenAPI.
- No se valida que datos reales de legacy y nuevo endpoint coincidan fila a fila.
- No se ejecutaron aun escenarios vivos de `PRODUCCION`, `WORKFLOW`, `TRD_SUBSERIE` y `MIGRACION`.
