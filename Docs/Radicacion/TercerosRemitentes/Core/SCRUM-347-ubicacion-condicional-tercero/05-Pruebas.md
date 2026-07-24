# Pruebas

Comando ejecutado:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacion|TercerosPlantillaUbicacion"
```

Resultado:

- 56 pruebas superadas.
- 0 fallidas.
- Warnings existentes de nulabilidad y vulnerabilidad NuGet no bloqueantes.
- Warning NU1900 por red restringida al consultar vulnerabilidades NuGet.

Cobertura agregada:

- Ubicacion deshabilitada no consulta catalogos.
- Ubicacion habilitada retorna campos canonicos y seleccion actual.
- Gate de endpoints impide catalogos cuando la ubicacion no esta habilitada.
- QueryOptions para `pais_radicacion`, `depart_radicacion`, `municipio_radicacion`.
- Controller `ubicacion/paises`.
- DI de service/repository de ubicacion.

E2E no ejecutado: requiere entorno API/base de datos con catalogos reales y autenticacion JWT.
