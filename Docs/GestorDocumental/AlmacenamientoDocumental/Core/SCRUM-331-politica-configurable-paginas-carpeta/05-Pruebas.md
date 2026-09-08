# Pruebas

## Pruebas agregadas o actualizadas

- `StorageIdentityPolicyTests`
  - Default legacy no rota cuando la suma llega exactamente a 230.
  - Default legacy rota cuando la suma supera 230.
  - Configuracion 700 no rota cuando la suma llega exactamente a 700.
  - Configuracion 700 rota cuando la suma supera 700.
  - Documento grande rota y conserva paginas del documento como nuevo `NUMPAG_CARP`.
  - Limite 99999 falla antes de devolver carpeta 100000.
  - Configuracion invalida menor a 230 falla.
- `StorageIdentityAllocatorTests`
  - Registra warning cuando la carpeta calculada llega a `WarnNumeroCarpetaDesde`.

## Comandos esperados

```powershell
dotnet build
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "StorageIdentityPolicy|StorageIdentityAllocator|Almacenamiento" -nologo
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "Storage|Almacenamiento|Delete" -nologo
openspec.cmd validate scrum-331-actualizacion-almacenamiento-politica-pa --strict
```

## Regresion delete

SCRUM-331 no modifica archivos de `EliminarDocumento` ni cambia `NUMPAG_CARP` durante delete. La regresion relacionada con SCRUM-330 se valida con el filtro `Storage|Almacenamiento|Delete`.

## Evidencia ejecutada

| Comando | Resultado |
|---|---|
| `dotnet build` | Correcto, 0 errores, 9 warnings existentes/no relacionados en `DocuArchiCore` |
| `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "StorageIdentityPolicy|StorageIdentityAllocator|Almacenamiento" -nologo` | Correcto, 23 superadas, 0 fallas |
| `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "Storage|Almacenamiento|Delete" -nologo` | Correcto, 430 superadas, 3 omitidas por escenarios Docker/Testcontainers existentes |
| `openspec.cmd validate scrum-331-actualizacion-almacenamiento-politica-pa --strict` | Correcto, cambio valido |

Notas:

- El primer intento de pruebas focales dentro del sandbox fallo por acceso denegado a `MiApp.Models\obj`; se reejecuto con permisos de escritura sobre repos satelite.
- OpenSpec reporto error de telemetria PostHog por red restringida despues de validar el cambio; el resultado de validacion fue exitoso.
