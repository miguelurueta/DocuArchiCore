# SCRUM-201 - Pruebas API Firma Temporal Usuario Workflow

## Unitarias (Controller)

Archivo: `tests/TramiteDiasVencimiento.Tests/FirmaTemporalUsuarioWorkflowControllerTests.cs`

Casos cubiertos:
- Claim `defaulaliaswf` faltante/inválido -> `400`.
- Flujo exitoso de metadata -> `200`.
- Descarga con token inexistente -> `404`.
- Descarga con token válido -> `FileContentResult` con bytes, content type y filename correctos.
- Descarga válida no elimina el temporal físico porque la URL es reutilizable durante el TTL.
- Claim `IdUsuarioWorkflow` inválido en descarga -> `400`.

## Unitarias (Service)

Archivo: `tests/TramiteDiasVencimiento.Tests/ServiceFirmaTemporalUsuarioWorkflowTests.cs`

Casos cubiertos:
- Alias inválido -> `validation`.
- Firma PNG válida:
  - genera archivo temporal
  - genera URL temporal
  - resuelve token para descarga (`TryResolveFirmaTemporal`).
- Eviction del token elimina el archivo físico asociado.
- Eviction del token no elimina archivos fuera del root temporal.
- Token de un usuario no resuelve para otro `IdUsuarioWorkflow`.

## Unitarias (Cleanup)

Archivo: `tests/TramiteDiasVencimiento.Tests/StorageUploadCleanupServiceTests.cs`

Casos cubiertos desde SCRUM-286:
- Limpia `usr_*` vencidos.
- Limpia `replacement-prepared` vencidos.
- Limpia `signatures/firma_workflow_*.png` vencidos.
- Conserva firmas recientes.
- Conserva archivos no relacionados dentro de `signatures`.
- Conserva `replacement-versions`.

## Ejecución realizada

Comando focal .NET:
```bash
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~ServiceFirmaTemporalUsuarioWorkflowTests|FullyQualifiedName~FirmaTemporalUsuarioWorkflowControllerTests|FullyQualifiedName~StorageUploadCleanupServiceTests"
```

Resultado:
- Total: 11
- Exitosas: 11
- Fallidas: 0

Comando E2E SCRUM-286:
```bash
npm.cmd --prefix Tools/e2e-agent run test -- test/scrum286FirmaTemporalWorkflow.e2e.test.js
```

Resultado:
- Total: 1
- Exitosas: 1
- Fallidas: 0

Comando suite completa del agente E2E:
```bash
npm.cmd --prefix Tools/e2e-agent test
```

Resultado:
- Total: 80
- Exitosas: 80
- Fallidas: 0

## Pruebas recomendadas (integración manual)
1. JWT sin `defaulaliaswf` -> validar `400`.
2. JWT con claims válidos y firma en DB -> validar metadata + descarga `200`.
3. Esperar expiración TTL -> descarga `404`.
4. Usuario sin firma -> metadata `400` con estado `validation`.
