# Pruebas SCRUM-427

Comandos ejecutados desde Core:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~Expediente"
npm.cmd --prefix Tools/e2e-agent run test:scrum427
npm.cmd --prefix Tools/e2e-agent run e2e:scrum427
```

El E2E requiere la configuración y autorización documentadas en 03-QA-Registro-Edicion-Real.md. La corrida fue lanzada por el bootstrap local autorizado que reutiliza ese mismo test Node y las credenciales del entorno, sin publicarlas.

Esperado: registro, consulta, edición y nueva consulta del mismo ID, límites, duplicados, autogeneración, omisión/null y rechazo de concurrencia sin escritura. Obtenido: 137 pruebas .NET y 13 del oráculo aprobadas; E2E real de 11 escenarios aprobado, IDs 630–638, con LUZ.AGUILERA en localhost:5022/docuarchi. Evidencia detallada y artefactos en 05-Validaciones-Y-E2E-Backend.md. React no ejecutado por exclusión explícita del usuario. Sin pruebas omitidas dentro de las suites backend ejecutadas.
