# Prompt 6 - Eliminar acoplamiento `MiApp.Repository` compilando archivos de `MiApp.Services`

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente | Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md |
| Documento base | Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md |
| Decision base | Conservar multi-repo con guardrails de CLI, catalogo versionado y CI |
| Fecha | 2026-06-05 |

## Prompt

````text
Actua como arquitecto senior .NET y responsable de capas Repository/Services.

Necesito crear un cambio OpenSpec para eliminar la deuda critica donde `MiApp.Repository.csproj` compila archivos fuente desde `MiApp.Services`.

Contexto:

`MiApp.Repository.csproj` tiene enlaces como:

```xml
<Compile Include="..\MiApp.Services\Service\Radicacion\Tramite\RegistroPlantillaBuilder.cs" Link="Repositorio\Radicador\Tramite\RegistroPlantillaBuilder.cs" />
```

Esto rompe la frontera multi-repo. Repository no debe depender de Services ni formal ni fisicamente.

Objetivo:

Eliminar todos los `Compile Include` desde `MiApp.Repository` hacia `MiApp.Services` sin romper comportamiento.

Archivos afectados conocidos:

- `RegistroPlantillaBuilder.cs`
- `RegistroGeneralBuilder.cs`
- `RegistroEstadoIniciallBuilder.cs`
- `RegistroLogRespuestalBuilder.cs`
- `RegistroRadicacionPolicyService.cs`
- `RegistroSolicitudRespuestaBuilder.cs`

Trabajo requerido:

1. Analizar responsabilidades reales de cada archivo.
2. Clasificar cada archivo como persistencia/query composition, logica de aplicacion, shared pure helper o policy de dominio.
3. Decidir destino correcto:
   - mover a `MiApp.Repository` si es persistencia;
   - mantener en `MiApp.Services` y quitar uso desde Repository si es aplicacion;
   - mover a proyecto shared nuevo solo si no depende de capas concretas.
4. Eliminar `Compile Include` cruzado.
5. Ajustar namespaces/usings.
6. Validar builds:

```powershell
dotnet build ..\MiApp.Repository\MiApp.Repository.csproj --no-restore
dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore
dotnet build DocuArchiCore.sln --no-restore
```

7. Agregar regla `workspace:guard` para impedir que este patron vuelva.

Entregables OpenSpec:

- `proposal.md`: deuda critica de frontera Repository/Services.
- `design.md`: analisis por archivo, destino propuesto, riesgos.
- `tasks.md`: refactor incremental con validacion.
- `sync.md`: impacto en `MiApp.Repository`, `MiApp.Services`, `DocuArchiCore`.
- specs:
  - Repository no compila archivos desde Services;
  - Services sigue compilando;
  - solucion principal sigue compilando;
  - guard detecta regresion;
  - comportamiento de radicacion afectado conserva contrato.

Restricciones:

- No introducir dependencia `MiApp.Repository -> MiApp.Services`.
- No duplicar codigo sin justificacion.
- No mezclar refactor con cambios funcionales de negocio.
- No mover archivos sin actualizar pruebas/build.
````

