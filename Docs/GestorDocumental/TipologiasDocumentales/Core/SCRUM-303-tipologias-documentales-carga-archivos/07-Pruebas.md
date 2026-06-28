# SCRUM-303 - Pruebas

## Resumen

Se agregaron pruebas focales en `DocuArchiCore/tests/TramiteDiasVencimiento.Tests` para controller, service, contrato, DI y SQL por inspeccion. No se agrego E2E vivo porque no existe fixture autenticado documentado para este endpoint y el cambio no incluye pantalla nueva.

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

Ruta oficial evaluada: `Tools/e2e-agent/`

Estado: no ejecutado.

Motivo tecnico:

- No se encontro fixture documentado para autenticacion real del endpoint SCRUM-303.
- El endpoint depende de datos reales en base documental (`tipo_doc_series`, `ra_dig_tipos_docum_lista_chequeo`, `expediente_archivo`) que no estan versionados como dataset E2E del cambio.
- Ejecutar E2E sin dataset controlado podria validar datos accidentales del ambiente.

Cobertura alternativa:

- Controller con claims simulados.
- Service con repository mockeado.
- Repository SQL por inspeccion estatica.
- DI test.
- Build completo de `DocuArchi.Api`.

Comando pendiente si se habilita dataset:

```powershell
npm.cmd --prefix Tools/e2e-agent test -- --grep "SCRUM-303 tipologias documentales"
```

Escenarios E2E recomendados:

| Escenario | Request | Validacion |
|---|---|---|
| TRD serie | `contexto=TRD_SERIE&idSerie=<serie_valida>` | HTTP 200, `success=true`, `data[*].id > 0` |
| Radicacion entrante | `contexto=RADICACION&idTipoTramite=<tramite>&tipoPlantillaTramite=RADICACION ENTRANTE` | HTTP 200, sin `ID_TIPO_DOCUMENTAL_CHEQUEO` |
| Empty controlado | Contexto valido sin datos | `meta.status=empty` |
| Parametro faltante | `contexto=TRD_SERIE` | Error `TIPDOC-VAL-PARAM-REQUIRED` |

## Riesgo residual de pruebas

- No se valida conectividad real contra base documental.
- No se valida Swagger renderizado mediante cliente OpenAPI.
- No se valida que datos reales de legacy y nuevo endpoint coincidan fila a fila.
