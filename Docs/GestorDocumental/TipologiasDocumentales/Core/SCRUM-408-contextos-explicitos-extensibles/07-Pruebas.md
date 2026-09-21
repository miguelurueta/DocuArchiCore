# Pruebas

La suite focal cubre seleccion y duplicados, preservacion de Radicacion ante IDs Workflow, direccion V2 obligatoria, resolucion Workflow, identidad de Gestion Respuesta, politica y registro DI.

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~TipologiasDocumentales|FullyQualifiedName~ContextoTipologia"
```

Resultado: 50 superadas, 0 fallidas, 0 omitidas. Existen advertencias preexistentes, incluida `NU1903` para `Microsoft.OpenApi 2.3.0`.

El runner live fue extendido con los escenarios SCRUM-408. La ejecucion real se intento y quedo bloqueada antes del login por una variable de credenciales ausente; la evidencia sanitizada esta en `Evidencias/e2e-real.json`.
