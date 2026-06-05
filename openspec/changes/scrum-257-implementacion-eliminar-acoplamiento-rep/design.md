## Context

- Jira issue key: `SCRUM-257`
- Jira summary: `IMPLEMENTACION-ELIMINAR-ACOPLAMIENTO-REPOSITORY-SERVICE`
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-257

## Context Reference

- `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`
- `Docs/Architecture/MultiRepo/Prompts/PROMPT-06-eliminar-acoplamiento-miapp-repository-compilando-archivos-de-miapp-services.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

`MiApp.Repository.csproj` compila archivos que viven fisicamente en `MiApp.Services`:

```xml
<Compile Include="..\MiApp.Services\Service\Radicacion\Tramite\RegistroPlantillaBuilder.cs" Link="Repositorio\Radicador\Tramite\RegistroPlantillaBuilder.cs" />
```

Esto crea una dependencia fisica inversa:

```text
MiApp.Repository -> MiApp.Services
```

La dependencia permitida es:

```text
MiApp.Services -> MiApp.Repository
```

El objetivo es eliminar la dependencia fisica sin cambiar el comportamiento observable de radicacion.

## Current Inventory

Inventario inicial detectado en `..\MiApp.Repository\MiApp.Repository.csproj`:

| Linea | Include fisico | Link en Repository |
| --- | --- | --- |
| 25 | `..\MiApp.Services\Service\Radicacion\Tramite\RegistroPlantillaBuilder.cs` | `Repositorio\Radicador\Tramite\RegistroPlantillaBuilder.cs` |
| 26 | `..\MiApp.Services\Service\Radicacion\Tramite\RegistroGeneralBuilder.cs` | `Repositorio\Radicador\Tramite\RegistroGeneralBuilder.cs` |
| 27 | `..\MiApp.Services\Service\Radicacion\Tramite\RegistroEstadoIniciallBuilder.cs` | `Repositorio\Radicador\Tramite\RegistroEstadoIniciallBuilder.cs` |
| 28 | `..\MiApp.Services\Service\Radicacion\Tramite\RegistroLogRespuestalBuilder.cs` | `Repositorio\Radicador\Tramite\RegistroLogRespuestalBuilder.cs` |
| 29 | `..\MiApp.Services\Service\Radicacion\Tramite\RegistroRadicacionPolicyService.cs` | `Repositorio\Radicador\Tramite\RegistroRadicacionPolicyService.cs` |
| 30 | `..\MiApp.Services\Service\Radicacion\Tramite\RegistroSolicitudRespuestaBuilder.cs` | `Repositorio\Radicador\Tramite\RegistroSolicitudRespuestaBuilder.cs` |

Tambien se detecta que `MiApp.Services.csproj` excluye esos mismos archivos con `Compile Remove`, por lo que fisicamente estan en Services pero se compilan realmente en Repository.

## Current Consumers

Uso inicial detectado:

| Componente | Uso |
| --- | --- |
| `RegistrarRadicacionEntranteRepository` | Inyecta interfaces y usa implementaciones por constructor/default constructor |
| `DocuArchi.Api/Program.cs` | Registra al menos `IRegistroPlantillaBuilder, RegistroPlantillaBuilder` en DI |
| `RegistrarRadicacionEntranteRepositoryTransactionTests` | Ya cubre `RegistroLogRespuestalBuilder` y flujos de transaccion/Q01-Q09 |

El analisis de implementacion debe completar usos de todas las interfaces/clases antes de mover archivos.

## Responsibility Matrix

Clasificacion inicial de diseno. Debe confirmarse durante implementacion antes de mover codigo:

| Archivo | Responsabilidad observada | Dependencias observadas | Destino propuesto | Riesgo |
| --- | --- | --- | --- | --- |
| `RegistroPlantillaBuilder.cs` | Query/data-shape builder para Q03, columnas y `DynamicParameters` | `Dapper`, DTOs, Models | `MiApp.Repository/Repositorio/Radicador/Tramite` | Alto: muchas reglas de fallback y campos dinamicos |
| `RegistroGeneralBuilder.cs` | Builder de campos candidatos para registro general | BCL only | `MiApp.Repository/Repositorio/Radicador/Tramite` | Medio: contrato de nombres candidatos |
| `RegistroEstadoIniciallBuilder.cs` | Builder de campos para estado inicial/Q08 | DTOs | `MiApp.Repository/Repositorio/Radicador/Tramite` | Medio: reglas de fallback sobre request |
| `RegistroLogRespuestalBuilder.cs` | Builder de auditoria/log respuesta inicial | `AuditModuleCatalog` de Models | `MiApp.Repository/Repositorio/Radicador/Tramite` | Bajo/medio: ya tiene pruebas de normalizacion |
| `RegistroSolicitudRespuestaBuilder.cs` | Builder de campos para solicitud/respuesta | DTOs | `MiApp.Repository/Repositorio/Radicador/Tramite` | Medio/alto: fechas, destinatario, area, tipo radicado |
| `RegistroRadicacionPolicyService.cs` | Policy que decide Q06/Q07/Q08/Q09 | DTOs, Models | Revisar: preferible Services si es decision de aplicacion; aceptable temporalmente en Repository solo si se documenta como decision ligada a persistencia transaccional actual | Alto: es policy de aplicacion por nombre y comportamiento |

Decision preliminar:

- Los builders que construyen columnas, parametros o campos candidatos para SQL pueden residir en Repository porque forman parte del adaptador de persistencia.
- `RegistroRadicacionPolicyService` requiere revision especial: su nombre y responsabilidad son de policy de aplicacion. Si moverlo a Services rompe el flujo transaccional o requiere refactor mayor, este ticket puede dejarlo en Repository con renombre/deuda documentada, pero no debe permanecer fisicamente en Services.
- No crear `Shared` en este cambio salvo justificacion explicita.

## Target Architecture

Despues del cambio:

```text
MiApp.Repository
  Repositorio/Radicador/Tramite/
    RegistrarRadicacionEntranteRepository.cs
    RegistroPlantillaBuilder.cs
    RegistroGeneralBuilder.cs
    RegistroEstadoIniciallBuilder.cs
    RegistroLogRespuestalBuilder.cs
    RegistroSolicitudRespuestaBuilder.cs
    RegistroRadicacionPolicyService.cs or renamed/relocated equivalent

MiApp.Services
  no physical source ownership for Repository-compiled builders
```

`MiApp.Repository.csproj` no debe tener:

```xml
<Compile Include="..\MiApp.Services\...">
```

`MiApp.Services.csproj` no debe necesitar `Compile Remove` para esos archivos si los archivos ya no viven bajo Services.

## Characterization Strategy

Antes de mover codigo:

1. Preservar y ejecutar pruebas existentes de `RegistrarRadicacionEntranteRepositoryTransactionTests`.
2. Agregar characterization tests minimos para:
   - `RegistroPlantillaBuilder`;
   - `RegistroGeneralBuilder`;
   - `RegistroSolicitudRespuestaBuilder`.
3. Si algun builder requiere DTOs complejos, usar builders de prueba locales dentro del proyecto de tests.
4. Los tests deben validar salida observable, no detalles internos irrelevantes:
   - columnas/candidatos esperados;
   - parametros esperados;
   - defaults/fallbacks criticos;
   - comportamiento ante datos minimos.

## Guardrail Strategy

Este ticket debe crear guardrail minimo, no el `workspace:guard` completo.

Guardrail minimo requerido:

- revisar `..\MiApp.Repository\MiApp.Repository.csproj`;
- fallar si aparece `Compile Include` hacia `..\MiApp.Services\`;
- devolver exit code distinto de cero;
- imprimir archivo, linea y patron;
- funcionar sin red;
- poder ejecutarse local/CI.

Opciones aceptables:

```text
Tools/jira-open/test-repository-boundary.ps1
```

o script/comando equivalente documentado.

El `workspace:guard` completo queda fuera de alcance y debe referenciarse como evolucion posterior.

## Implementation Approach

1. Inventario final de `Compile Include` cruzados.
2. Characterization tests.
3. Movimiento de archivos segun matriz.
4. Eliminacion de `Compile Include` en Repository.
5. Eliminacion de `Compile Remove` innecesarios en Services.
6. Ajuste de namespaces/usings si cambia ruta fisica.
7. Revision de DI en `DocuArchi.Api/Program.cs`.
8. Guardrail minimo.
9. Documentacion tecnica.
10. Builds y pruebas.

## Risks

| Riesgo | Mitigacion |
| --- | --- |
| Cambiar semantica de radicacion | Characterization tests antes del movimiento |
| Mover policy de aplicacion a Repository sin revisar | Decision explicita sobre `RegistroRadicacionPolicyService` |
| Duplicar clases entre Services y Repository | Prohibir doble fuente de verdad o documentar excepcion temporal |
| Romper DI de API | Revisar `Program.cs` y builds |
| Guardrail demasiado amplio bloquea deuda historica no relacionada | Guardrail focalizado solo para Repository -> Services |

## Validation Plan

Comandos minimos:

```powershell
rg -n 'Compile Include="..\\MiApp.Services' ..\MiApp.Repository\MiApp.Repository.csproj
dotnet build ..\MiApp.Repository\MiApp.Repository.csproj --no-restore
dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore
dotnet build DocuArchiCore.sln --no-restore
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore
```

Resultado esperado:

- `rg` sin resultados;
- builds pasan;
- tests pasan o skip documentado con causa tecnica;
- guardrail minimo falla si se reintroduce el patron.
