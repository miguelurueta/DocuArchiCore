| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Services | `Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs` | Service | Filtrar obligatorios efectivos por visibilidad en `ValidateCamposGuardar` | metadata, campos, primary key | validacion funcional correcta | Productivo |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/TercerosPlantillaValidacionServiceTests.cs` | Tests | Cubrir create/update visible vs oculto | metadata fake, requests DTO | pruebas focales PASS | Pruebas |
| DocuArchiCore | `Tools/e2e-agent/test/scrum349TercerosObligatorioOculto.live.e2e.test.js` | E2E | Validar API/JWT/DB reales con metadata temporal | JWT, API, DB, metadata | evidencia live PASS | E2E |
| DocuArchiCore | `Docs/Radicacion/TercerosRemitentes/Core/SCRUM-349-validacion-obligatorios-visibles-tercero/` | Documentacion | Registrar decision, contratos, pruebas y riesgos | rutas legacy y modernas | documentacion enterprise | Documentacion |

# Cambios Tecnicos

## Servicio

Archivo:

`MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`

Cambio aplicado en `ValidateCamposGuardar`:

```csharp
var obligatorioFaltante = metadata
    .Where(x => x.Visible_Campo == 1 &&
        x.Obligatorio_Campo == 1 &&
        !string.Equals(x.Nombre_Campo, campoPrimaryKey, StringComparison.OrdinalIgnoreCase))
```

Antes se validaba solo `Obligatorio_Campo == 1`. La nueva condicion conserva el filtro de primary key y agrega visibilidad efectiva.

## Repository

Archivo verificado:

`MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/CamposPlantillaValidacionR.cs`

No requiere cambio. La metadata ya proyecta:

```sql
cpv.Visible_Campo_pqr AS Visible_Campo
cpv.Obligatorio_Campo AS Obligatorio_Campo
```

El repository mantiene `DapperCrudEngine`, `QueryOptions` y consultas parametrizadas. No se agrega SQL al service ni al controller.

## Controller Y DTOs

Archivos verificados:

- `DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs`
- `MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs`

No hay cambio de contrato. Se preserva `AppResponses<TerceroOperacionResponseDto>`, rutas existentes, claims actuales y `requestId` desde `HttpContext.TraceIdentifier`.

## Deuda Tecnica Evitada

No se incorporan patrones legacy de WebForms, controles visuales, estados ocultos ni HTML generado en backend. La migracion se limita a la regla funcional de obligatoriedad efectiva.
