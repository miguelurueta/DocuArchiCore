# SCRUM-411 — Evidencia de pruebas

## dotnet build

Comando: `dotnet build DocuArchiCore.sln --no-restore --verbosity minimal`.
Resultado: exit code 0, 0 errores, 9 warnings preexistentes.
Evidencia: salida local del 2026-10-05.

## dotnet test focal

Comando: `dotnet test ... --filter "FullyQualifiedName~EditorImageContent"`.
Resultado: 26 superadas, 0 fallidas, 0 omitidas; exit code 0.
Evidencia: controller, service, repository, error y DI.

## dotnet test regresion

Comando: filtro `EditorImageContent|GuardaEditorImage|FullSaveEditorDocument|ResolveEditorDocument`.
Resultado: 42 superadas, 0 fallidas, 0 omitidas; exit code 0.

## dotnet test completo

Resultado: 2058 superadas, 6 fallidas preexistentes/ajenas, 20 omitidas; exit code 1. Los casos se detallan en `05-Pruebas.md`.

## E2E

Comando: `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-411 --format json`.
Resultado: exit code 0, sin cobertura específica. E2E HTTP no ejecutado por faltar Bearer, tenant y fixture reversible autorizados. Cobertura alternativa: 26 focales + 42 regresión.
