# SCRUM-257 - Repository Services Boundary Fix

## Objetivo

Eliminar el acoplamiento fisico donde `MiApp.Repository.csproj` compilaba archivos ubicados bajo `MiApp.Services\Service\Radicacion\Tramite`.

El objetivo no es cambiar comportamiento funcional de radicacion. El objetivo es que `MiApp.Repository` vuelva a ser compilable desde su propio arbol de archivos, sin depender de source files fisicos de `MiApp.Services`.

## Inventario

Antes del cambio, `..\MiApp.Repository\MiApp.Repository.csproj` contenia estos enlaces:

| Archivo | Ubicacion anterior | Link en Repository | Estado SCRUM-257 |
|---|---|---|---|
| `RegistroPlantillaBuilder.cs` | `..\MiApp.Services\Service\Radicacion\Tramite` | `Repositorio\Radicador\Tramite` | movido fisicamente a Repository |
| `RegistroGeneralBuilder.cs` | `..\MiApp.Services\Service\Radicacion\Tramite` | `Repositorio\Radicador\Tramite` | movido fisicamente a Repository |
| `RegistroEstadoIniciallBuilder.cs` | `..\MiApp.Services\Service\Radicacion\Tramite` | `Repositorio\Radicador\Tramite` | movido fisicamente a Repository |
| `RegistroLogRespuestalBuilder.cs` | `..\MiApp.Services\Service\Radicacion\Tramite` | `Repositorio\Radicador\Tramite` | movido fisicamente a Repository |
| `RegistroRadicacionPolicyService.cs` | `..\MiApp.Services\Service\Radicacion\Tramite` | `Repositorio\Radicador\Tramite` | movido fisicamente a Repository con deuda documentada |
| `RegistroSolicitudRespuestaBuilder.cs` | `..\MiApp.Services\Service\Radicacion\Tramite` | `Repositorio\Radicador\Tramite` | movido fisicamente a Repository |

`..\MiApp.Services\MiApp.Services.csproj` tambien tenia `Compile Remove` para esos seis archivos. Esos `Compile Remove` eran necesarios solo porque los archivos vivian en Services pero no debian compilarse por Services. Al salir fisicamente de Services, esas exclusiones dejaron de aplicar.

## Matriz de responsabilidad

| Archivo | Responsabilidad observada | Dependencias | Destino | Justificacion |
|---|---|---|---|---|
| `RegistroPlantillaBuilder.cs` | Construye columnas y parametros para persistencia Q03 de radicacion | Dapper, DTOs, Models | `MiApp.Repository\Repositorio\Radicador\Tramite` | Su salida es un contrato de persistencia: columnas SQL y `DynamicParameters`. Pertenece al adapter de datos. |
| `RegistroGeneralBuilder.cs` | Construye candidatos de columna y valores para registro general | BCL | `MiApp.Repository\Repositorio\Radicador\Tramite` | Aunque no usa Dapper directamente, modela candidatos fisicos de tabla y forma parte del write model de Repository. |
| `RegistroEstadoIniciallBuilder.cs` | Construye candidatos para estado inicial de radicado/workflow | DTOs | `MiApp.Repository\Repositorio\Radicador\Tramite` | Participa en pasos transaccionales Q08/Q09 y mapea campos esperados por tablas legacy. |
| `RegistroLogRespuestalBuilder.cs` | Construye campos de auditoria/log de respuesta | Models | `MiApp.Repository\Repositorio\Radicador\Tramite` | Ya tenia tests de contrato sobre normalizacion de modulo. Su salida es forma persistible de log. |
| `RegistroSolicitudRespuestaBuilder.cs` | Construye candidatos y valores para solicitud/respuesta | DTOs | `MiApp.Repository\Repositorio\Radicador\Tramite` | Mapea request/backend params a columnas legacy de solicitud respuesta. Debe quedar cerca del repositorio que ejecuta Q06/Q07. |
| `RegistroRadicacionPolicyService.cs` | Decide si se ejecutan Q06/Q07/Q08/Q09 | DTOs, Models | `MiApp.Repository\Repositorio\Radicador\Tramite` en SCRUM-257 | Tiene nombre de policy y podria parecer aplicacion, pero hoy gobierna una secuencia transaccional interna de `RegistrarRadicacionEntranteRepository`. Se mueve para eliminar el acoplamiento fisico sin crear `Shared` prematuro. |

## Decision sobre `RegistroRadicacionPolicyService`

La decision preferida a largo plazo es que reglas de aplicacion vivan fuera de Repository. Sin embargo, este archivo no orquesta un caso de uso completo ni llama servicios; decide ramas de escritura dentro de una transaccion legacy del repositorio.

Moverlo a `Shared` o `Shared.Domain` en SCRUM-257 seria prematuro porque:

- no existe un contrato compartido estable para radicacion transaccional;
- no hay otro consumidor real fuera del repositorio;
- extraerlo obligaria a crear un nuevo limite de proyecto sin valor inmediato;
- el riesgo principal del ticket es eliminar la dependencia fisica Repository -> Services.

Por tanto, queda en Repository como parte del adapter transaccional. Deuda remanente: si el flujo de radicacion se separa en un application service transaccional, esta policy debe reevaluarse y posiblemente moverse a una capa de aplicacion con interfaz explicita.

## Dependencias

Antes:

```text
MiApp.Repository.csproj
  Compile Include -> ..\MiApp.Services\Service\Radicacion\Tramite\Registro*.cs

MiApp.Services.csproj
  ProjectReference -> ..\MiApp.Repository\MiApp.Repository.csproj
  Compile Remove -> Service\Radicacion\Tramite\Registro*.cs
```

Despues:

```text
MiApp.Repository
  Repositorio\Radicador\Tramite\Registro*.cs
  ProjectReference -> DocuArchiCore.Abstractions
  ProjectReference -> MiApp.Models
  ProjectReference -> MiApp.DTOs

MiApp.Services
  ProjectReference -> MiApp.Repository
  sin propiedad fisica de los builders/policy movidos
```

No se introduce:

```text
MiApp.Repository -> MiApp.Services
```

ni por `ProjectReference`, ni por `Compile Include`, ni por archivos enlazados.

## Cambios aplicados

### MiApp.Repository

- Se eliminaron los seis `Compile Include` hacia `..\MiApp.Services\Service\Radicacion\Tramite`.
- Se agregaron fisicamente los seis archivos en `Repositorio\Radicador\Tramite`.
- No se cambiaron namespaces porque los archivos ya declaraban `MiApp.Repository.Repositorio.Radicador.Tramite`.

### MiApp.Services

- Se removieron los seis archivos fisicos desde `Service\Radicacion\Tramite`.
- Se eliminaron los seis `Compile Remove` correspondientes porque ya no hay archivos locales que excluir.
- Se conservaron las demas exclusiones existentes del proyecto.

### DocuArchiCore

- Se agregaron characterization tests para:
  - `RegistroPlantillaBuilder`;
  - `RegistroGeneralBuilder`;
  - `RegistroSolicitudRespuestaBuilder`.
- Se agrego guardrail minimo `Tools/jira-open/test-repository-boundary.ps1`.
- Se agrego script npm `opsxj:test-repository-boundary`.

## Guardrail minimo

Ejecutar desde `DocuArchiCore`:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-repository-boundary
```

El guardrail falla con exit code `1` si detecta:

- cualquier `<Compile Include="..\...">` dentro de `MiApp.Repository.csproj`;
- cualquier `ProjectReference` desde `MiApp.Repository` hacia `MiApp.Services`.

Este guardrail es focalizado. No reemplaza un `workspace:guard` completo multi-repo. Ese guard completo debe validar catalogo de repos, referencias permitidas, paths opcionales, CI y bootstrap.

## Riesgos

| Riesgo | Mitigacion SCRUM-257 | Residual |
|---|---|---|
| Cambio funcional en radicacion | Los archivos se movieron sin cambiar namespace ni logica interna. Se agregan characterization tests. | Builds/tests deben confirmar ausencia de regresion. |
| Duplicacion de logica | Se movieron archivos, no se copiaron. | No queda duplicacion activa esperada. |
| Policy de aplicacion dentro de Repository | Se documenta decision temporal y justificacion transaccional. | Reevaluar cuando se extraiga application transaction boundary. |
| Regresion futura con `Compile Include` cruzado | Guardrail minimo en `Tools/jira-open`. | Falta `workspace:guard` global integrado a publish/CI. |
| Repo `MiApp.Services` tenia cambios locales ajenos | No se tocan rutas `Service/GestorDocumental/EliminarDocumento`. | Esos cambios deben mantenerse fuera del commit SCRUM-257. |

## Validaciones esperadas

```powershell
rg -n 'Compile Include="..\\MiApp.Services' ..\MiApp.Repository\MiApp.Repository.csproj
npm.cmd --prefix Tools/jira-open run opsxj:test-repository-boundary
dotnet build ..\MiApp.Repository\MiApp.Repository.csproj --no-restore
dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore
dotnet build DocuArchiCore.sln --no-restore
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore
openspec.cmd validate scrum-257-implementacion-eliminar-acoplamiento-rep --strict
```

## Resultado de validacion 2026-06-05

| Validacion | Resultado | Observacion |
|---|---|---|
| `rg -n --fixed-strings 'Compile Include="..\MiApp.Services' ..\MiApp.Repository\MiApp.Repository.csproj` | Passed | Cero resultados. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-repository-boundary` | Passed | Sin `Compile Include` cruzado ni `ProjectReference` Repository -> Services. |
| Guardrail negativo con csproj temporal | Passed | Exit code `1` ante `<Compile Include="..\MiApp.Services\Bad.cs" />`. |
| `openspec.cmd validate scrum-257-implementacion-eliminar-acoplamiento-rep --strict` | Passed | El flush de telemetria PostHog fallo por red/sandbox, no por validacion. |
| `dotnet build ..\MiApp.Repository\MiApp.Repository.csproj --no-restore` | Passed | 0 errores, 65 warnings existentes de nulabilidad/limpieza. |
| `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore` | Passed | 0 errores, 157 warnings existentes. |
| `dotnet build DocuArchiCore.sln --no-restore` | Passed | 0 errores, 23 warnings existentes. |
| `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore` | Failed por deuda existente | 950 passed, 12 skipped, 11 failed. Fallos en `DeleteDocumentoControllerTests`, `InventarioDocumentalBuilderTests`, `ServiceSincronizaEditorDocumentImagesTests`, `StorageAnexoRespuestaErrorTests`, `InitialContentEditorControllerTests`. No corresponden al movimiento Repository/Services. |
| `dotnet test ... --filter FullyQualifiedName~RegistrarRadicacionEntranteRepositoryTransactionTests` | Passed | 12 passed, 0 failed. Incluye characterization tests de SCRUM-257. |

## Criterio de aceptacion tecnico

- Cero `Compile Include` desde `MiApp.Repository` hacia `MiApp.Services`.
- Cero `ProjectReference` desde `MiApp.Repository` hacia `MiApp.Services`.
- `MiApp.Repository` contiene fisicamente sus builders/adapters de persistencia de radicacion.
- `MiApp.Services` no conserva archivos movidos ni exclusiones obsoletas.
- Tests de caracterizacion cubren los builders de mayor riesgo contractual.
- Guardrail minimo falla ante regresion.
- OpenSpec valida en modo strict.
