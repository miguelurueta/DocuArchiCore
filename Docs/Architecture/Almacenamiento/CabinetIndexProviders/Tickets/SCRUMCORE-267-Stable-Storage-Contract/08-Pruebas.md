# SCRUM-267 - Pruebas

Pruebas agregadas:

- `CabinetIndexContractAndFlowTests`

Cobertura:

- Request sin `CabinetIndexSeed`.
- Version semver invalida.
- Payload duplicando common context.
- Separacion `CommonContext + SpecializedPayload`.
- Ownership `FrontendOwned`.
- Flujo sin seed sin provider.
- Flujo con seed y provider fake.
- Flujo con seed y provider no registrado.

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~CabinetIndexContractAndFlowTests"
```
