# Pruebas

La suite focal cubre seleccion y duplicados, preservacion de Radicacion ante IDs Workflow, direccion V2 obligatoria, resolucion Workflow, identidad de Gestion Respuesta, politica y registro DI.

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~TipologiasDocumentales|FullyQualifiedName~ContextoTipologia"
```

Resultado final: 56 superadas, 0 fallidas, 0 omitidas. Existen advertencias preexistentes, incluida `NU1903` para `Microsoft.OpenApi 2.3.0`.

El runner live fue ejecutado contra la API local real, autenticacion JWT real y MySQL real. Resultado: 1 prueba superada, 0 fallidas; valido Radicacion entrante/saliente/sin direccion/con IDs Workflow, Workflow, Gestion Respuesta, Produccion, TRD y Migracion. La evidencia sanitizada esta en `Evidencias/e2e-real.json`.
