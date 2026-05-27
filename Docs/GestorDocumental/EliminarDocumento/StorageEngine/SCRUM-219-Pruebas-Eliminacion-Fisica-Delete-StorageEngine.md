# SCRUM-219 — Pruebas Eliminación Física Delete StorageEngine

## Pruebas ejecutadas

1. Build `MiApp.Models`
- Comando: `dotnet build /p:UseSharedCompilation=false`
- Resultado: OK

2. Build `MiApp.Services`
- Comando: `dotnet build /p:UseSharedCompilation=false`
- Resultado: OK

3. Build `DocuArchi.Api`
- Comando: `dotnet build /p:UseSharedCompilation=false`
- Resultado: OK (warnings preexistentes)

4. Tests focales
- Comando:
  - `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "StorageDeletePhysicalExecutorTests|EliminarDocumentoUseCaseTests" -v minimal`
- Resultado:
  - Passed: 11
  - Failed: 0
  - Skipped: 0

## Cobertura funcional mínima validada

- Fase física se omite cuando DB no está confirmada (`DELETE_PHYSICAL_SKIPPED_DB_NOT_COMMITTED`).
- Fase física retorna éxito tolerado con faltantes cuando no existe carpeta física (`DELETE_PHYSICAL_OK_MISSING`).
- UseCase conserva mapping y contrato AppResponses para fallos/success.
