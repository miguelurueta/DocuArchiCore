# Pruebas

## Pruebas Focales Nuevas

Archivo: `tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoArchitectureTests.cs`

| Prueba | Cubre |
|---|---|
| `Controller_ConsultaPrevia_CumpleContratoSeguridadYDelegacion` | `[ApiController]`, `[Authorize]`, ruta, retornos `AppResponses<T>`, Swagger y no repository directo. |
| `ProductCode_ConsultaPrevia_NoMigraArtefactosWebFormsLegacy` | Bloquea deuda WebForms en codigo productivo Consulta Previa. |
| `Services_ConsultaPrevia_MantieneSubestructuraSinCsEnRaiz` | Evita archivos `.cs` en raiz de services Consulta Previa. |
| `Repositories_ConsultaPrevia_UsanDapperCrudEngineQueryOptionsYTransaccionesControladas` | Patron repository, parametros, transacciones y whitelist de tablas. |
| `ErrorCatalog_ConsultaPrevia_TieneCodigosUnicosYDescriptoresCompletos` | Catalogo de errores unico y completo. |

## Comandos A Ejecutar

```powershell
openspec.cmd validate scrum-355-pruebas-consulta-previa --strict
dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado"
```

## Resultado Ejecutado

| Comando | Resultado |
|---|---|
| `openspec.cmd validate scrum-355-pruebas-consulta-previa --strict` | PASS |
| `dotnet build DocuArchiCore.sln` | PASS, 0 errores; warnings existentes `NU1510`, `NU1903` y nullable/debug legacy. |
| `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado"` | PASS, 47 superadas, 0 fallidas. |
| `npm.cmd --prefix Tools/e2e-agent test -- test/consultaPreviaRadicadoEstructura.live.e2e.test.js test/consultaPreviaRadicadoQuery.live.e2e.test.js test/consultaPreviaRadicadoDetalle.live.e2e.test.js test/consultaPreviaRadicadoCopiarDatos.live.e2e.test.js test/consultaPreviaRadicadoAcciones.live.e2e.test.js` | PASS, 5 E2E reales, 0 fallidos. |

## Evidencia E2E Existente

El flujo Consulta Previa ya cuenta con E2E reales por capacidad:

| Capacidad | Archivo |
|---|---|
| Estructura | `Tools/e2e-agent/test/consultaPreviaRadicadoEstructura.live.e2e.test.js` |
| Query | `Tools/e2e-agent/test/consultaPreviaRadicadoQuery.live.e2e.test.js` |
| Detalle | `Tools/e2e-agent/test/consultaPreviaRadicadoDetalle.live.e2e.test.js` |
| Copiar datos | `Tools/e2e-agent/test/consultaPreviaRadicadoCopiarDatos.live.e2e.test.js` |
| Acciones | `Tools/e2e-agent/test/consultaPreviaRadicadoAcciones.live.e2e.test.js` |

## Datos Reales Validados En E2E

| Flujo | Dato real | Resultado |
|---|---|---|
| Estructura | `idPlantilla=67`, `tipo=entrante` | 17 campos, 10 fijos, 7 de plantilla. |
| Query | `idPlantilla=67`, `tipo=entrante` | `total=783`, `rowsCount=5`, 18 columnas. |
| Query campo dinamico | `identificacionRemitente` con valor `892002` | 5 filas por filtro dinamico y busqueda general. |
| Detalle | `radicado=2600466700062`, `idRadicado=954` | 17 campos, 6 destacados, acciones disponibles verdaderas. |
| Copiar datos | `radicadoOrigen=2600466700062`, plantilla origen/destino `67` | 14 campos mapeados, 3 no mapeados, sobrescritura requiere confirmacion. |
| Acciones | origen `2500466700033`, destino `2500496700032`, expediente `Egresos mayo 16-31 2025` | `statusCode=200`, `duplicadoEvitado=true`, cleanup aplicado. |

## Evidencias JSON

- `Tools/e2e-agent/reports/consulta-previa-radicado-estructura/evidence-2026-07-30T02-00-55-963Z.json`
- `Tools/e2e-agent/reports/consulta-previa-radicado-query/evidence-2026-07-30T02-00-56-114Z.json`
- `Tools/e2e-agent/reports/consulta-previa-radicado-detalle/evidence-2026-07-30T02-01-03-929Z.json`
- `Tools/e2e-agent/reports/consulta-previa-radicado-copiar-datos/evidence-2026-07-30T02-00-56-046Z.json`
- `Tools/e2e-agent/reports/consulta-previa-radicado-acciones/evidence-2026-07-30T02-01-14-711Z.json`

SCRUM-355 no crea endpoint nuevo; por eso su aporte principal es prueba focal transversal y documentacion de cierre, respaldadas por E2E reales ya ejecutadas.
