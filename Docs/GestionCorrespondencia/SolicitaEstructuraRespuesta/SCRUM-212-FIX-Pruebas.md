# SCRUM-212 FIX - Pruebas

## 1. Matriz de casos

| ID | Caso | Resultado esperado |
|---|---|---|
| S-01 | Primaria con datos por `ID_TAREA_WF` | Respuesta con datos, sin fallback |
| S-02 | Primaria vacia + workflow sin radicado | `success=true`, `data=[]`, sin update |
| S-03 | Primaria vacia + radicado + update > 0 + reconsulta | Respuesta final con datos |
| S-04 | Primaria vacia + radicado + update = 0 | `success=true`, `data=[]`, sin reconsulta |
| S-05 | Excepcion en workflow | Error controlado (`success=false`) |
| R-01 | Repository: alias vacio | Validacion controlada |
| R-02 | Repository: `idTareaWf <= 0` | Validacion controlada |
| R-03 | Repository: radicado vacio | Validacion controlada |
| R-04 | Repository update exitoso | `Success=true`, `RowsAffected>0` |
| R-05 | Repository update sin impacto | `Success=true`, `RowsAffected=0` |
| R-06 | Repository exception | `Success=false`, error controlado |
| C-01 | Controller: claim invalido | `400` |
| C-02 | Controller: `idTareaWf` invalido | `400` |
| C-03 | Controller: service ok | `200` |
| C-04 | Controller: service error | `400` |

## 2. Comandos ejecutados

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ServiceSolicitaEstructuraRespuestaTests|SolicitaEstructuraRespuestaIdTareaRepositoryTests|SolicitaEstructuraRespuestaIdTareaControllerTests"
```

## 3. Resultados obtenidos

- Total: `16`
- Passed: `16`
- Failed: `0`
- Skipped: `0`

## 4. Warnings relevantes

- `NU1900` por acceso a `https://api.nuget.org/v3/index.json` (telemetria/vulnerabilidades), sin impacto funcional en el resultado de pruebas.
- Warnings de nulabilidad preexistentes en suites no relacionadas.

## 5. Evidencia de no regresion

1. Controller mantiene codigos esperados (`200`/`400`).
2. Service mantiene contrato de respuesta y agrega recuperacion tecnica transparente.
3. Repository conserva validaciones defensivas y control de errores.
4. No se modifica endpoint publico ni shape de `AppResponses<List<RaRespuestaRadicado>>`.
