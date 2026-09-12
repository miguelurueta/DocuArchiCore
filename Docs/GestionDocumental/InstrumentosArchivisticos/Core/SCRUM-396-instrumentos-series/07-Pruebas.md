# Pruebas y evidencia

## Automáticas

```powershell
dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "InstrumentoArchivistico"
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --configuration Release --filter "FullyQualifiedName~InstrumentosArchivisticosDocumentationContractTests"
npm.cmd --prefix Tools/e2e-agent run scenario:dry -- --scenario scrum-396-series-manager
npm.cmd --prefix Tools/e2e-agent run scenario:dry -- --scenario scrum-396-series-restringido
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope scrum-396 --format json
```

La suite .NET valida contrato, capas, DI, policy, repository y DTO. `InstrumentosArchivisticosDocumentationContractTests` descubre todos los `diagram-contract.json`, exige el inventario explícito de archivos, valida sintaxis Mermaid y resuelve tipos, propietarios, sobrecargas, parámetros, retornos y propiedades mediante reflexión sobre assemblies compilados. Además exige que cada método tenga en su diagrama un marcador `CODE-REF` idéntico al contrato, evitando que el texto visible y la firma estructural evolucionen por separado. Actores `EXT:` y conceptos `CONCEPT:` quedan excluidos; todo `CODE:` debe declararse.

Esta prueba acredita existencia y correspondencia estructural; por sí sola no demuestra fidelidad completa del comportamiento ni cobertura de todos los casos de uso.

## E2E real obligatorio

```powershell
$env:RUN_SCRUM396_LIVE_E2E='1'
node --test Tools/e2e-agent/test/scrum396Series.live.e2e.test.js
```

Requiere API integrada, MySQL y credenciales reales de los perfiles `instrumentosManager` e `instrumentosOrganigrama`. Compara filas completas API/base para manager y restringido, exige TRD/TVD, prueba una serie no autorizada, 400, 401/403, 404 y lista vacía. La ausencia de una precondición real falla; no produce aprobación falsa. Evidencia: `Tools/e2e-agent/reports/scrum-396-series-live/summary.json`.

Resultado de esta revisión final: prueba documental `4/4` aprobada, `0` fallos y `0` omitidas; `opsxj:docs-review` aprobado. La compilación transitiva terminó sin errores y conservó advertencias preexistentes, incluida NU1903 de `Microsoft.OpenApi`. La suite focal obtuvo 24/24. El E2E real final del 2026-09-12 verificó: manager TRD 18 filas/6 áreas; manager TVD 2 filas; restringido TRD 4 filas y restringido TVD 2 filas, ambos con área principal 46 y adicional 44; serie no autorizada 4 excluida; 400, 401, 404 y 200 vacío. El permiso adicional 44 fue temporal, se creó solo para la prueba y su eliminación posterior se verificó directamente en la tabla. Evidencia: `Tools/e2e-agent/reports/scrum-396-series-live/summary.json`.
