# Evidencia de validación — SCRUM-391

Fecha de ejecución: 2026-08-31.

## Ramas y PRs publicados

| Repositorio | SHA publicado | SHA fusionado en `main` | PR |
|---|---|---|---|
| MiApp.DTOs | `f38f0999c1e5e91d796b59b5eca20bc5e25d6550` | `31334375d85dc01938b7117608a62b0ef0493749` | [#151](https://github.com/miguelurueta/MiApp.DTOs/pull/151) |
| MiApp.Models | `1c65430dcab73487c0db658766a2908ea40600fe` | `71dd5c69d32c57fe13ade573233cbe7124465131` | [#117](https://github.com/miguelurueta/MiApp.Models/pull/117) |
| MiApp.Repository | `3a110312a58563a9c43a2911859961a804384dc1` | `7ca180ae9d9cae995e550fc01773d4d488a439a6` | [#162](https://github.com/miguelurueta/MiApp.Repository/pull/162) |
| MiApp.Services | `7ae31f69f1b67e4497989c611c1d1f5a3f4ee9e8` | `c557a1b3a8692dc2c8443b91bb0fd6528ee04ad8` | [#267](https://github.com/miguelurueta/MiApp.Services/pull/267) |
| DocuArchiCore | `47b027771a38aca7c4e2b537cae69111eeb79c68` | `cb36271bf5705593650a4972205b7c14194fb452` | [#556](https://github.com/miguelurueta/DocuArchiCore/pull/556) |

El orden obligatorio de fusión es DTOs → Models → Repository → Services → DocuArchiCore.

## Validación local reproducible

| Comando | Resultado |
|---|---|
| `dotnet build DocuArchiCore.sln --no-restore --configuration Release --verbosity quiet` | Aprobado: 0 errores. |
| `dotnet test .focal-tests/Scrum391.FocalTests.csproj --no-restore --configuration Release --filter "FullyQualifiedName~ConsultaPreviaRadicadoServiceTests" --verbosity minimal` | Aprobado: 51/51 pruebas. |
| `RUN_CONSULTA_PREVIA_COPIAR_DATOS_LIVE_E2E=1 node --test Tools/e2e-agent/test/consultaPreviaRadicadoCopiarDatos.live.e2e.test.js` | Aprobado post-merge: 1/1 E2E, 0 fallos, 25.0 s. |
| `openspec validate fix-scrum-391-referencias-copiar-datos --strict` | Aprobado. |

El E2E comprobó ambos pares permitidos, referencias ausentes fuera de la lista, confirmación de sobrescritura, ausencia de mutación del origen y los negativos principales (`400`, `401`, `404`). La evidencia JSON se genera localmente en `Tools/e2e-agent/reports/consulta-previa-radicado-copiar-datos/` y no se versiona por contener contexto operativo.

## Estado de CI remoto

La primera ejecución quedó bloqueada por límite de GitHub Actions. Se abrió una ventana pública controlada para los cinco repositorios, se reejecutaron los checks y se fusionó únicamente después de que cada etapa aprobó: DTOs, Models, Repository, Services y coordinador. La ventana se cerró después del último merge y los cinco repositorios fueron restaurados a `PRIVATE`.

Repository y Services requirieron una nueva ejecución después de fusionar sus dependencias previas; sus primeros errores indicaban correctamente que los contratos aún no estaban disponibles en `main`. No se utilizó waiver ni merge con check funcional rojo.

## Cierre post-merge

Los cinco worktrees se materializaron otra vez desde los SHAs fusionados del manifest. El build integrado terminó con 0 errores; las pruebas focales terminaron 51/51 y el E2E live focal terminó 1/1, 0 fallos. El host temporal se detuvo al finalizar. Los repositorios permanecen en `PRIVATE`.

Hash SHA-256 del `build-manifest.json` final: `F68FCA4D9BE42F094F2181F6A67B2AB48D235DAE57BAF84FA163CE35AB83AD43`.

## Condición para el cierre

1. Materializar y validar desde los SHAs fusionados declarados arriba.
2. Conservar los repositorios en `PRIVATE`; cualquier nueva ventana pública debe ser explícita, mínima y auditada.
3. Repetir el E2E si los SHAs fusionados difieren de los publicados.

La cobertura de JWT sin `defaulalias` sigue pendiente de un fixture E2E autenticado; está registrada como deuda técnica y no invalida los resultados aprobados.
