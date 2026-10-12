# Línea base de pruebas e inventario E2E

Fecha: 2026-10-11 (America/Bogota)

## Pruebas focales .NET

Comando ejecutado:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~ExpedienteEdit|FullyQualifiedName~EditarExpediente" --no-restore
```

Resultado: **bloqueado antes de ejecutar pruebas**. El proyecto de pruebas no compiló por errores ajenos al filtro:

- `Workflow/Terminar/WorkflowPreviewHostingTests.cs` no resuelve `Microsoft.AspNetCore.Mvc.Testing`.
- `WebApplicationFactory<>` no está disponible para ese archivo.

Por tanto, conteo ejecutado: 0; aprobado: 0; fallido: 0; omitido/no ejecutado por bloqueo de compilación: todas las pruebas solicitadas. No se atribuye el bloqueo a Expediente ni se declara la línea base aprobada. También se observaron advertencias preexistentes, incluida NU1903 para `Microsoft.OpenApi` 2.3.0.

El primer intento dentro del sandbox tampoco llegó a compilar porque se negó escritura en `obj` de repositorios satélite. Se reintentó con autorización fuera del sandbox y el resultado autoritativo es el bloqueo de compilación descrito arriba.

## Inventario E2E

Comandos ejecutados, ambos locales y sin acceso a API ni secretos:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "edicion expediente" --format json
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "SCRUM-402" --format json
```

Resultados:

- El texto libre `edicion expediente` produjo 0 hallazgos; el inventario no aplica equivalencia semántica suficiente para esa frase.
- La clave `SCRUM-402` produjo 17 hallazgos: 16 documentos y 1 `live_e2e`.
- Runner reutilizable: `Tools/e2e-agent/test/scrum402EditarExpediente.live.e2e.test.js`.
- Decisión: extender ese runner después de implementar los contratos; no crear un runner paralelo.
- En la línea base no se ejecutó el E2E vivo porque todavía requería ambiente y datos autorizados. La ejecución final autorizada posterior está registrada en `evidence/e2e.md` y finalizó PASS.
