# Pruebas

## Comandos Ejecutados

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~OfficeConfigurationResolverTests|FullyQualifiedName~OcrDependencyInjectionTests"
```

Resultado: 7 pruebas superadas.

```powershell
dotnet build DocuArchiCore.sln --no-restore
```

Resultado: build correcto, 0 errores. Advertencias existentes fuera del alcance del cambio.

## Cobertura

- `OfficeConfigurationResolverTests`: perfil DB activo, fallback cuando no hay perfil DB, perfil solicitado inactivo y creacion de job preparado con snapshot.
- `OcrDependencyInjectionTests`: registro Office en `AddDocumentProcessing` para repositorios y resolver.
- Validacion de que SCRUM-310 no ejecuta extraccion real ni LibreOffice.

## Contract Tests

No aplica API publica. La cobertura contractual se limita a DTOs internos de configuracion y job preparado.

## Repository Tests

No se ejecuto prueba DB real en SCRUM-310. La logica de repositorio usa `DapperCrudEngine` + `QueryOptions`; la validacion real requiere base MySQL con DDL `ra_office_*` aplicado.

## E2E

No aplica E2E de procesamiento documental porque este incremento solo prepara modelos, repositorios y resolver de configuracion. La extraccion real se cubre a partir de SCRUM-311.
