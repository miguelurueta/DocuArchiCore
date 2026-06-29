# Pruebas

## Alcance

Este documento cubre pruebas unitarias, focales, contrato y DI. La E2E viva se documenta aparte en `09-E2E.md`.

## Matriz minima

| Caso | Entrada | Validacion |
|---|---|---|
| Compatibilidad radicacion | `Contexto=RADICACION`, `IdTipoTramite > 0` | Retorna tipologias existentes |
| Compatibilidad workflow | `Contexto=WORKFLOW`, `IdTipoTramite > 0` | Retorna tipologias existentes |
| Workflow dinamico | `IdTareaWf`, `IdRutaWf` | Backend resuelve nombre de ruta, resuelve tramite y consulta |
| Fallback externo | Nombre workflow sin descripcion primaria | Usa `nombre_tramite` y `tipo_tramite = 2` |
| Radicado externo | `RadicadoExterno` | Resuelve expediente y despacha `PRODUCCION` |
| SII/cache | `Matricula`, `NombreGabinete` | Resuelve expediente y despacha `PRODUCCION` |
| Sin contexto | Parametros insuficientes | Error `TIPDOC-CTX-NOT-RESOLVED` |
| Id cero | `IdTipoTramite=0` | Error funcional |
| DTO publico | ResponseDropdownDto | No expone IDs legacy |
| DI | Contenedor de services | Registros scoped presentes |
| Seguridad tabla | Identificadores invalidos | Rechazo antes de query |

## Pruebas de DynamicTableQueryOptions

Valores invalidos obligatorios:

- `Ruta 1`
- `Ruta;DROP`
- `Ruta'`
- `Ruta-1`
- `Ruta/1`
- `Ruta.1`
- `Ruta--comment`
- `Ruta/*comment*/`

Columnas invalidas equivalentes deben rechazarse.

## Matriz De Pruebas Implementadas

| Archivo | Prueba | Objetivo | Resultado esperado |
|---|---|---|---|
| `ContextoTipologiaResolverServiceTests.cs` | `ResolverAsync_WorkflowSinIdTipoTramite_ResuelveDesdeTablaDinamica` | Valida que workflow consulte alias `WF`, lea campo dinamico y resuelva `IdTipoTramite` en `DA` | `ContextoFinal=WORKFLOW`, `FuenteResolucion=workflow-dat-adic-tar` |
| `ContextoTipologiaResolverServiceTests.cs` | `ResolverAsync_WorkflowDescripcionNoResuelve_IntentaTramiteExterno` | Valida fallback por `tipo_doc_entrante.nombre_tramite` y `tipo_tramite=2` | `FuenteResolucion=workflow-external-tramite` |
| `ContextoTipologiaResolverServiceTests.cs` | `ResolverAsync_RadicadoExterno_ResuelveProduccion` | Valida expediente por `RadicadoExterno` | `ContextoFinal=PRODUCCION`, `FuenteResolucion=radicado-externo-expediente` |
| `ContextoTipologiaResolverServiceTests.cs` | `ResolverAsync_SiiCache_ResuelveProduccion` | Valida expediente por `Matricula` y `NombreGabinete` | `ContextoFinal=PRODUCCION`, `FuenteResolucion=sii-cache-expediente` |
| `ContextoTipologiaResolverServiceTests.cs` | `DynamicTableQueryOptions_RechazaIdentificadoresInvalidos` | Valida whitelist de ruta/columna dinamica | Lanza `ArgumentException` antes de construir query |
| `ContextoTipologiaResolverServiceTests.cs` | `DynamicTableQueryOptions_ConstruyeTablaWorkflowValidada` | Valida tabla fisica `dat_adic_tar{ruta}` y filtros | `TableName=dat_adic_tarPQRS` |
| `ServiceSolicitaListaTipologiasDocumentalesTests.cs` | `SolicitaListaTipologiasDocumentalesAsync_ValidaParametrosPorContexto` | Valida errores por parametros requeridos de TRD/MIGRACION | `success=false`, `meta.Status=error` |
| `ServiceSolicitaListaTipologiasDocumentalesTests.cs` | `SolicitaListaTipologiasDocumentalesAsync_RadicacionSinResolucion_RetornaContextNotResolved` | Valida error funcional cuando resolver no resuelve | Error `TIPDOC-CTX-NOT-RESOLVED` |
| `ServiceSolicitaListaTipologiasDocumentalesTests.cs` | `SolicitaListaTipologiasDocumentalesAsync_IdTipoTramiteCero_RetornaParametroInvalido` | Impide fallback silencioso con cero | Error en `idTipoTramite` |
| `ServiceSolicitaListaTipologiasDocumentalesTests.cs` | `SolicitaListaTipologiasDocumentalesAsync_ContextoInvalido_RetornaError` | Rechaza valores legacy no canonicos | Error `ContextInvalid` |
| `ServiceSolicitaListaTipologiasDocumentalesTests.cs` | `SolicitaListaTipologiasDocumentalesAsync_IdTipoTramiteDirecto_ConservaCompatibilidadRadicacion` | Conserva SCRUM-303 para radicacion directa | Retorna fila canonica |
| `ServiceSolicitaListaTipologiasDocumentalesTests.cs` | `SolicitaListaTipologiasDocumentalesAsync_DeduplicaOrdenaYConservaIdCanonico` | Valida deduplicacion, orden e ID publico | IDs positivos ordenados |
| `ServiceSolicitaListaTipologiasDocumentalesTests.cs` | `SolicitaListaTipologiasDocumentalesAsync_SinDatos_RetornaEmpty` | Mantiene empty valido cuando la consulta fue resuelta | `success=true`, `meta.Status=empty` |
| `ServiceSolicitaListaTipologiasDocumentalesTests.cs` | `SolicitaListaTipologiasDocumentalesAsync_RepositoryThrow_RetornaErrorSanitizado` | Sanitiza error tecnico de repository | No expone SQL |
| `SolicitaListaTipologiasDocumentalesControllerTests.cs` | `Get_CuandoClaimAliasEsInvalido_RetornaBadRequest` | Valida claim obligatorio `defaulalias` | HTTP 400 |
| `SolicitaListaTipologiasDocumentalesControllerTests.cs` | `Get_CuandoServiceRetornaSuccess_RetornaOk` | Valida mapeo success | HTTP 200 |
| `SolicitaListaTipologiasDocumentalesControllerTests.cs` | `Get_CuandoServiceRetornaFalse_RetornaBadRequest` | Valida mapeo error funcional | HTTP 400 |
| `SolicitaListaTipologiasDocumentalesArchitectureTests.cs` | Pruebas de arquitectura | Valida DTO publico, DI scoped, ausencia de registros manuales y repository con `DapperCrudEngine + QueryOptions` | Cumple reglas estructurales |

## Comandos esperados

```powershell
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter TipologiasDocumentales
```

## Evidencia local

Ejecutado durante implementacion:

```text
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
Resultado: compilacion correcta, 0 errores

dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter TipologiasDocumentales
Resultado: 17 superadas, 0 fallidas
```

La ejecucion bajo sandbox puede fallar por acceso denegado al escribir `..\DocuArchi.Api\bin` o `..\DocuArchi.Api\obj`, porque esos proyectos son repos hermanos fuera del root escribible. La validacion final se ejecuto con permisos de escritura y compilo correctamente.

## Criterio

No basta con probar paths felices. Deben existir pruebas para fallos funcionales, sanitizacion y rechazo de identificadores dinamicos.
