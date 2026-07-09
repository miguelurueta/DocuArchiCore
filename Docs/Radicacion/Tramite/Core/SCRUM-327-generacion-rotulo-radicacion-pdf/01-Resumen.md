# SCRUM-327 - Generacion de rotulo de radicacion en PDF

## Ficha tecnica

| Campo | Valor |
| --- | --- |
| SCRUM | SCRUM-327 |
| Modulo | Radicacion / Tramite |
| Objetivo | Generar el rotulo de radicacion en PDF desde API REST autenticada. |
| Tipo de cambio | API backend nueva, servicio de aplicacion, repositorio Dapper, generador PDF, pruebas y documentacion tecnica. |
| Contratos afectados | `GET /api/radicacion/rotulos/{idEstadoRadicado}/pdf`, `GET /api/radicacion/rotulos/por-radicado/{consecutivoRadicado}/pdf` |
| Repos impactados | `DocuArchi.Api`, `MiApp.Services`, `MiApp.Repository`, `MiApp.Models`, `MiApp.DTOs`, `DocuArchiCore` |
| Estado E2E | Ejecutado con base real, autenticacion real y concurrencia read-only de 20 solicitudes. |

## Objetivo

Implementar una API moderna para generar el rotulo de radicacion en PDF desde datos reales del radicado, sin migrar WebForms, handlers `.ashx`, `Session` ni dependencias de impresion directa en backend.

El PDF se genera en memoria y se retorna como archivo para que el frontend lo imprima con Print.js o lo descargue como `Blob`.

## Alcance funcional

- Nuevo endpoint autenticado por estado: `GET /api/radicacion/rotulos/{idEstadoRadicado}/pdf`.
- Nuevo endpoint autenticado por consecutivo: `GET /api/radicacion/rotulos/por-radicado/{consecutivoRadicado}/pdf`.
- Soporte para radicados que existen en `ra_rad_estados_modulo_radicacion`.
- Soporte para radicados que no existen en `ra_rad_estados_modulo_radicacion` pero si existen en `ra_registro_general_radicacion`.
- Generacion de PDF en memoria con `application/pdf`.
- Resolucion de tabla dinamica desde `system_plantilla_radicado`.
- Lectura de configuracion de impresion desde `plantilla_impresion_radicacion`.
- Prueba E2E real secuencial y prueba E2E real de concurrencia de 20 solicitudes.
- Correccion puntual del typo `Id_Actvidad` a `id_Actividad` en consulta de grupos workflow, sin crear columna nueva en BD.

## Rutas de codigo modificadas

| Repo | Ruta | Cambio |
| --- | --- | --- |
| `DocuArchi.Api` | `Controllers/Radicacion/Tramite/RotuloRadicacionController.cs` | Nuevo controller REST autenticado. |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection/RadicacionPendientesServiceCollectionExtensions.cs` | Registro DI del servicio, repositorio y generador PDF. |
| `MiApp.Services` | `Service/Radicacion/Tramite/RotuloRadicacionService.cs` | Caso de uso de generacion de PDF. |
| `MiApp.Services` | `Service/Radicacion/Tramite/RotuloRadicacionPdfGenerator.cs` | Generador PDF en memoria con iText. |
| `MiApp.Repository` | `Repositorio/Radicador/Tramite/RotuloRadicacionRepository.cs` | Consultas Dapper/QueryOptions para datos reales del rotulo. |
| `MiApp.Repository` | `Repositorio/Radicador/Tramite/RadicacionDynamicIdentifierValidator.cs` | Validacion de identificadores dinamicos. |
| `MiApp.Repository` | `Repositorio/Workflow/Grupo/GruposWorkflowR.cs` | Correccion de columna `id_Actividad`. |
| `MiApp.Models` | `Models/Radicacion/Tramite/RotuloRadicacionModels.cs` | Modelos internos de datos del rotulo. |
| `MiApp.DTOs` | `DTOs/Radicacion/Tramite/RotuloRadicacionDtos.cs` | DTO de resultado PDF. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/*RotuloRadicacion*.cs` | Pruebas focales del flujo. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/GruposWorkflowRTests.cs` | Prueba del typo workflow. |
| `DocuArchiCore` | `Tools/e2e-agent/test/scrum327RotuloRadicacionPdf.live.e2e.test.js` | E2E real secuencial y concurrente. |

## Decision de contrato

Se soportan dos entradas porque el dato disponible no es uniforme en todos los flujos:

| Entrada | Uso recomendado | Fuente de datos backend |
| --- | --- | --- |
| `idEstadoRadicado` | Cuando la pantalla opera sobre estado/modulo de radicacion. | `ra_rad_estados_modulo_radicacion` mas plantilla dinamica. |
| `consecutivoRadicado` | Cuando la pantalla solo conoce el numero de radicado. | Primero `ra_rad_estados_modulo_radicacion`; si no existe, fallback a `ra_registro_general_radicacion`. |

El endpoint por consecutivo resuelve internamente el estado vigente del radicado cuando existe. Si no existe alli, usa `ra_registro_general_radicacion` como fuente legacy del consecutivo, codigo de barras y nombre de plantilla, y luego resuelve el `id_Plantilla` desde `system_plantilla_radicado`.

## Servicios agregados o modificados

| Servicio | Responsabilidad |
| --- | --- |
| `IRotuloRadicacionService` | Contrato del caso de uso para generar PDF por estado o por consecutivo. |
| `RotuloRadicacionService` | Valida entrada, resuelve usuario, solicita datos, genera PDF y valida salida. |
| `IRotuloRadicacionPdfGenerator` | Contrato del generador binario de PDF. |
| `RotuloRadicacionPdfGenerator` | Construye el documento PDF en memoria. |

## Repositorios agregados o modificados

| Repositorio | Responsabilidad |
| --- | --- |
| `IRotuloRadicacionRepository` | Contrato de lectura de datos del rotulo. |
| `RotuloRadicacionRepository` | Consulta estado, registro general, plantilla, campos dinamicos y campos legacy. |
| `GruposWorkflowR` | Corrige columna consultada para actividad relacionada de grupo. |

## Modelos y DTOs afectados

| Tipo | Uso |
| --- | --- |
| `RotuloRadicacionPdfResultDto` | Resultado del servicio para controller: bytes, content-type y nombre de archivo. |
| `RotuloRadicacionData` | Agregado interno con consecutivo, codigo de barras, plantilla y campos. |
| `PlantillaImpresionRadicacion` | Configuracion de campos a imprimir. |
| `RotuloRadicacionCampo` | Par etiqueta/valor ordenado para el PDF. |
| `RotuloRadicacionRegistroRow` | Lectura de estado/modulo. |
| `RotuloRadicacionRegistroGeneralRow` | Lectura fallback desde registro general. |

## DI afectado

Se agregan registros en `RadicacionPendientesServiceCollectionExtensions`:

```csharp
services.AddScoped<IRotuloRadicacionRepository, RotuloRadicacionRepository>();
services.AddScoped<IRotuloRadicacionPdfGenerator, RotuloRadicacionPdfGenerator>();
services.AddScoped<IRotuloRadicacionService, RotuloRadicacionService>();
```

## Flujo funcional

1. Frontend solicita PDF con Bearer token.
2. Controller valida claims `defaulalias` y `usuarioid`.
3. Controller delega al servicio.
4. Servicio valida identificador y resuelve usuario radicador.
5. Repositorio consulta datos reales segun `idEstadoRadicado` o `consecutivoRadicado`.
6. Repositorio resuelve tabla dinamica desde metadata controlada por backend.
7. Servicio genera PDF en memoria.
8. Controller retorna `File(bytes, "application/pdf", fileName)` con `Cache-Control: no-store`.

## Validaciones

- `idEstadoRadicado` debe ser mayor que cero.
- `consecutivoRadicado` no debe estar vacio.
- Deben existir claims `defaulalias` y `usuarioid`.
- El radicado debe existir en fuente principal o fallback.
- La plantilla de impresion debe existir.
- La tabla dinamica se valida con identificadores seguros.
- El PDF generado debe iniciar con `%PDF`.

## Fuera de alcance

- No se migra `.aspx`, `.ashx`, `WebClientPrint` ni `Session`.
- No se implementa impresion matricial TXT.
- No se escribe PDF temporal en disco para la respuesta del endpoint.
- No se crea columna nueva en base de datos para workflow.

## Pruebas ejecutadas

| Tipo | Comando o evidencia | Resultado |
| --- | --- | --- |
| Unitarias/focales rotulo | `dotnet test ... --filter "FullyQualifiedName~RotuloRadicacion"` | 15/15 passed |
| Unitarias workflow typo | `dotnet test ... --filter "FullyQualifiedName~GruposWorkflowRTests"` | 1/1 passed |
| Build solucion | `dotnet build DocuArchiCore.sln` | 0 errores |
| E2E real secuencial | `Tools/e2e-agent/test/scrum327RotuloRadicacionPdf.live.e2e.test.js` | HTTP 200, PDF valido |
| E2E real concurrencia | 20 solicitudes paralelas read-only | 20/20 HTTP 200 |

## Riesgos residuales

- El endpoint por consecutivo puede usar fallback legacy cuando no existe estado; la autorizacion queda limitada a los datos disponibles y a la validacion de usuario/claims del flujo actual.
- El formato PDF inicial prioriza paridad legacy secuencial; coordenadas `Eje_X` / `Eje_Y` quedan preparadas para una fase posterior si se requiere fidelidad exacta.
- El nombre real de archivo depende de `Content-Disposition`; frontend debe manejar fallback.

## Evidencia operativa

Ruta temporal y de evidencias:

```txt
Tools/e2e-agent/reports/scrum-327-rotulo-radicacion-pdf-live/
```

Archivos relevantes:

- `sequential-summary.json`
- `concurrency-summary.json`
- `summary.json`
- `api.stdout.log`
- `api.stderr.log`

