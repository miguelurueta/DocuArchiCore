# Pruebas

## Alcance

Este documento cubre pruebas unitarias, focales, contrato y DI. La E2E viva se documenta aparte en `09-E2E.md`.

## Matriz minima

| Caso | Entrada | Validacion |
|---|---|---|
| Compatibilidad radicacion | `Contexto=RADICACION`, `IdTipoTramite > 0` | Retorna tipologias existentes |
| Compatibilidad workflow | `Contexto=WORKFLOW`, `IdTipoTramite > 0` | Retorna tipologias existentes |
| Workflow dinamico | `IdTareaWf`, `IdRutaWf`, `NombreRutaWorkflow` | Resuelve tramite y consulta |
| Fallback externo | Nombre workflow sin descripcion primaria | Usa `nombre_tramite` y `tipo_tramite = 2` |
| Radicado externo | `RadicadoExterno` | Resuelve expediente y despacha `PRODUCCION` |
| SII/cache | `Matricula`, `NombreGabinete` | Resuelve expediente y despacha `PRODUCCION` |
| Sin contexto | Parametros insuficientes | Error `TIPDOC-CTX-NOT-RESOLVED` |
| Id cero | `IdTipoTramite=0` | Error funcional |
| DTO publico | ResponseDropdownDto | No expone IDs legacy |
| DI | Contenedor de services | Registros scoped presentes |
| Seguridad tabla | Identificadores invalidos | Rechazo antes de query |

## Pruebas de DynamicTableQueryOptions

Valores invalidos obligatorios:

- `Ruta 1`
- `Ruta;DROP`
- `Ruta'`
- `Ruta-1`
- `Ruta/1`
- `Ruta.1`
- `Ruta--comment`
- `Ruta/*comment*/`

Columnas invalidas equivalentes deben rechazarse.

## Comandos esperados

```powershell
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter TipologiasDocumentales
```

## Evidencia local

Ejecutado durante implementacion:

```text
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
Resultado: 0 errores

dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter TipologiasDocumentales
Resultado: 17 superadas, 0 fallidas
```

La primera corrida de build sin permisos elevados fallo por acceso denegado al escribir `MiApp.DTOs/obj/...`; se reejecuto con permisos de escritura y compilo correctamente.

## Criterio

No basta con probar paths felices. Deben existir pruebas para fallos funcionales, sanitizacion y rechazo de identificadores dinamicos.
