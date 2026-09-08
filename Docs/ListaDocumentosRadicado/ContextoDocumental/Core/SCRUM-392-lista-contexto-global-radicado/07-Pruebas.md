# Pruebas

## Build

```powershell
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

Resultado: compilación correcta, 0 errores.

## Automatizadas focales

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~ContextoDocumentalRadicadoTests|FullyQualifiedName~ListaDocumentosRadicadoServiceTests|FullyQualifiedName~ListaDocumentosRadicadosRepositoryTests"
```

Resultado: 34 aprobadas, 0 fallidas. Cubre contrato, DI, orquestación, errores, catálogo central, servicio y QueryOptions.

## E2E real local obligatoria

Ruta: `Tools/e2e-agent/test/scrum392ContextoDocumental.live.e2e.test.js`.

```powershell
$env:RUN_SCRUM392_CONTEXT_LIVE_E2E='1'
node --test Tools\e2e-agent\test\scrum392ContextoDocumental.live.e2e.test.js
```

Datos: conexiones existentes de appsettings y credenciales de entorno. Resultado esperado y obtenido: contexto 200; listado 200, success true, Rows 3 y Total 3; negativos 404, 409, 400 y 401. La prueba falla con colección vacía. Evidencia detallada: [07-Pruebas-E2E-Real.md](07-Pruebas-E2E-Real.md).

La E2E live se comprueba localmente y no se ejecuta en CI porque requiere API, credenciales y bases reales. CI conserva build/tests determinísticos correspondientes.
