## Context

- Jira issue key: SCRUM-349
- Jira summary: VALIDACION-OBLI-CAMP-VISIBLE-TERCERO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-349

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`
- `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`
- Backend prompt: `Docs/Architecture/Radicacion/TercerosRemitentes/PROMPT-BE-10-VALIDACION-OBLIGATORIOS-VISIBLES-TERCERO.md`

## Problem Statement

El flujo moderno de terceros/remitentes valida los campos dinamicos obligatorios en `CrearAsync` y `ActualizarAsync` mediante `ValidateCamposGuardar`.

La exploracion detecto que la regla actual tomaba `Obligatorio_Campo == 1`, pero no aplicaba `Visible_Campo == 1`. Esto hace que un campo configurado como obligatorio pero no visible bloquee registro o actualizacion aunque el usuario no tenga forma de diligenciarlo.

La regla correcta, sustentada por legacy, es:

```csharp
Visible_Campo == 1 &&
Obligatorio_Campo == 1 &&
!primaryKey
```

## Legacy Evidence

Rutas revisadas:

- `D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_plantilla_validacion.vb`
- `D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRadicador.vb`
- `D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Publico\ClassPqrs.vb`

La regla funcional aparece como combinacion de `Visible_Campo = 1`, `IDENTI_CAMPO <> 1` y `Obligatorio_Campo = 1`. No se migra deuda tecnica legacy como WebForms, `FindControl`, `UpdatePanel`, `Hidden`, `DropDownList`, `drowlist`, construccion de HTML ni acceso acoplado a controles.

## Current Architecture Evidence

- `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`
  - `CrearAsync` y `ActualizarAsync` reutilizan `ValidateCamposGuardar`.
  - El formulario ya expone `Visible = campo.Visible_Campo == 1` y `Obligatorio = campo.Obligatorio_Campo == 1`.
- `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/CamposPlantillaValidacionR.cs`
  - Proyecta `cpv.Visible_Campo_pqr AS Visible_Campo`.
  - Proyecta `cpv.Obligatorio_Campo AS Obligatorio_Campo`.
  - Usa `DapperCrudEngine` y `QueryOptions`.
- `DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs`
  - Mantiene `[ApiController]`, `[Authorize]`, claims existentes y `AppResponses<T>`.

## Decision

Aplicar un cambio quirurgico solo en la seleccion de obligatorios efectivos dentro de `ValidateCamposGuardar`.

No se cambian:

- DTOs publicos.
- Controller o rutas HTTP.
- Claims/permisos.
- Repository/query de metadata.
- DI.
- ErrorCatalog.
- Swagger/OpenAPI.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/457

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Services | implementation | full_reconstruct | none | pruebas focales de terceros pasan; sin contrato/DI/repository |
| 2 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Services merged | OpenSpec strict, docs-review PASS, build/tests focales, architecture review vigente |

## Test Strategy

- Pruebas focales en `tests/TramiteDiasVencimiento.Tests/TercerosPlantillaValidacionServiceTests.cs`.
- Casos positivos: campo obligatorio no visible ausente no bloquea create/update y no se agrega al payload persistido.
- Casos negativos: campo visible obligatorio ausente sigue bloqueando create/update con codigos funcionales existentes.
- E2E real en `Tools/e2e-agent/test/scrum349TercerosObligatorioOculto.live.e2e.test.js`.
- La E2E usa login real, API real y DB real; cambia temporalmente `Visible_Campo_pqr` y `Obligatorio_Campo` de un campo candidato, valida la respuesta y restaura la metadata en `finally`.
- Reutilizar filtro focal:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacion|TercerosPlantillaUbicacion" --verbosity minimal
```

Comando E2E real:

```powershell
$env:RUN_SCRUM349_LIVE_E2E='1'; npm.cmd --prefix Tools\e2e-agent test -- test/scrum349TercerosObligatorioOculto.live.e2e.test.js
```

## Documentation

Ruta obligatoria:

`Docs/Radicacion/TercerosRemitentes/Core/SCRUM-349-validacion-obligatorios-visibles-tercero/`

La documentacion debe aclarar que frontend no cambia contrato, pero puede depender de que backend ya no exija campos invisibles configurados como obligatorios.
