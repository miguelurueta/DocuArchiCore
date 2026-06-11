# SCRUM-267 Pruebas CabinetIndexSeed

## Objetivo

Validar que la extension `CabinetIndexSeed` es backward-compatible, que no
rompe el flujo actual de almacenamiento y que el flujo con seed falla o avanza
de forma controlada antes de abrir transaccion.

## Pruebas unitarias/integracion agregadas

Ruta:

```text
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/CabinetIndexContractAndFlowTests.cs
```

Casos cubiertos:

| Caso | Cobertura |
|---|---|
| Request sin seed | `CabinetIndexSeed` puede ser null. |
| Version invalida | Rechaza version no semver. |
| Payload duplicando CommonContext | Rechaza propiedades comunes en payload. |
| Builder de context | Construye common context + specialized payload. |
| Catalogo configurable | Resuelve policy desde opciones de test, no desde hardcode. |
| Ownership RADICACION | Conserva campos gobernados por frontend. |
| Flow sin seed | Genera campos efectivos sin resolver provider. |
| Flow con seed | Ejecuta provider fake una sola vez y llena resolution. |
| Provider inexistente | Falla controlado antes de resolution/transaccion. |

## Comando ejecutado

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~CabinetIndexContractAndFlowTests"
```

Resultado:

```text
Correctas: 8
Con error: 0
Omitido: 0
```

## Build ejecutado

```powershell
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

Resultado:

```text
Compilacion correcta.
0 Advertencia(s)
0 Errores
```

## E2E

Fixtures creados:

```text
Tools/e2e-agent/fixtures/scrum-267-storage-without-cabinet-index-seed.inputs.json
Tools/e2e-agent/fixtures/scrum-267-storage-with-cabinet-index-seed-radicacion-shape.inputs.json
Tools/e2e-agent/fixtures/scrum-267-storage-cabinet-index-seed-invalid-provider.inputs.json
Tools/e2e-agent/fixtures/scrum-267-storage-cabinet-index-seed-invalid-payload.inputs.json
```

Se ejecuto `Tools/e2e-agent` contra `DocuArchi.Api` local en
`http://localhost:5022`, usando como base el escenario positivo SCRUM-250 para
validar compatibilidad hacia atras sin `CabinetIndexSeed`.

Comando ejecutado desde `Tools/e2e-agent`:

```powershell
node src/cli.js e2e-agent --config .tmp/config.scrum267.local.json --flow auto --no-interactive --target almacenamiento --input-file fixtures/scrum-267-storage-without-cabinet-index-seed.inputs.json --fixture smallPdf --allow-mutations --allow-destructive
```

Resultado:

```text
Flow status: passed
Planned steps: 6
Executed steps: 6
Missing inputs: 0
Failures: 0
Warnings: 0
```

Evidencia:

```text
Tools/e2e-agent/reports/api-e2e-auto-20260611T220733Z-almacenamiento/api-e2e-auto-20260611T220733Z.summary.json
Tools/e2e-agent/reports/api-e2e-auto-20260611T220733Z-almacenamiento/api-e2e-auto-20260611T220733Z.report.html
```

Pasos cubiertos:

| Paso | Resultado |
|---|---|
| Login JWT | 200, token presente. |
| Swagger discovery | Correcto. |
| Upload temporal init | 200. |
| Upload chunk `smallPdf` | 200. |
| Upload status | 200. |
| Upload complete | 200. |
| `POST /api/gestor-documental/almacenamiento` | 200. |
| Limpieza upload temporal | 200 con `--allow-destructive`. |

La primera corrida sin `--allow-destructive` ejecuto correctamente el
almacenamiento pero quedo `needs_input` por politica de limpieza destructiva del
agente. La corrida final habilito esa politica solo en configuracion temporal
local para cerrar el flujo completo.

## Matriz de regresion

| Area | Estado |
|---|---|
| Controller | Sin cambios de ruta/verbo. |
| DTO actual | Se conserva; solo se agrega propiedad opcional. |
| Upload temporal | Sin cambios funcionales. |
| Reemplazo PDF | Sin cambios funcionales. |
| Publicacion IIS | Sin cambios funcionales. |
| StorageTransactionCoordinator | No resuelve provider; consume campos efectivos existentes. |
| Request viejo | Compatible. |
| Request nuevo | Compatible con validaciones del envelope. |
| PolicyResolver | No contiene nombres de providers concretos. |
| Catalogo configurable | Define provider key, version, payload y ownership. |
| E2E sin `CabinetIndexSeed` | `passed` con escenario SCRUM-250 reutilizado. |

## Validacion OpenSpec

```powershell
openspec validate scrum-267-implementacion-extension-contrato-amacen
```

Resultado:

```text
Change 'scrum-267-implementacion-extension-contrato-amacen' is valid
```

Los errores de PostHog observados corresponden a telemetria bloqueada por red y
no invalidan el cambio.
