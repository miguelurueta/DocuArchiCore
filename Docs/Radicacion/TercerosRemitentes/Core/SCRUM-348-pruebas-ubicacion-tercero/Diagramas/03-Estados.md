# Estados

```mermaid
stateDiagram-v2
    [*] --> Preparado
    Preparado --> BuildOk: dotnet build
    BuildOk --> TestsOk: dotnet test focal
    TestsOk --> ContratoBlindado: contract tests
    TestsOk --> DeudaBloqueada: debt guard
    ContratoBlindado --> [*]
    DeudaBloqueada --> [*]
```
