## ADDED Requirements

### Requirement: Repository must not compile Services source files

`MiApp.Repository` MUST NOT compile source files from `MiApp.Services`.

#### Scenario: Repository project has no Services compile include

- **WHEN** `MiApp.Repository.csproj` is inspected
- **THEN** it does not contain `Compile Include="..\MiApp.Services\`
- **AND** it does not link radicacion builders from `MiApp.Services`

### Requirement: Repository must not depend on Services

`MiApp.Repository` MUST NOT introduce a project dependency or physical source dependency on `MiApp.Services`.

#### Scenario: No inverse project reference is introduced

- **WHEN** project references for `MiApp.Repository.csproj` are inspected
- **THEN** `..\MiApp.Services\MiApp.Services.csproj` is not listed
- **AND** the allowed dependency direction remains `MiApp.Services -> MiApp.Repository`

### Requirement: Radicacion behavior must be preserved

The refactor MUST preserve observable radicacion registration behavior.

#### Scenario: Characterization tests preserve builder contracts

- **WHEN** characterization tests for radicacion builders are executed
- **THEN** `RegistroPlantillaBuilder`, `RegistroGeneralBuilder`, and `RegistroSolicitudRespuestaBuilder` keep their expected outputs
- **AND** existing transaction/radicacion tests continue to pass

### Requirement: Minimal guardrail must block boundary regression

The change MUST include a focused guardrail that detects reintroduction of the Repository-to-Services compile include pattern.

#### Scenario: Guardrail fails on cross-repo compile include

- **GIVEN** `MiApp.Repository.csproj` contains a `Compile Include` pointing to `..\MiApp.Services\`
- **WHEN** the guardrail is executed
- **THEN** it fails with a non-zero exit code
- **AND** it reports the file and pattern that violated the boundary

#### Scenario: Guardrail passes after boundary fix

- **GIVEN** `MiApp.Repository.csproj` has no `Compile Include` pointing to `..\MiApp.Services\`
- **WHEN** the guardrail is executed
- **THEN** it passes

### Requirement: Services integrity must be preserved

`MiApp.Services` MUST continue to compile after the files are moved or ownership is corrected.

#### Scenario: Services project builds

- **WHEN** `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore` is executed
- **THEN** the build succeeds or any failure is documented as pre-existing and unrelated

### Requirement: Solution integrity must be preserved

The principal solution MUST compile after the boundary refactor.

#### Scenario: Principal solution builds

- **WHEN** `dotnet build DocuArchiCore.sln --no-restore` is executed
- **THEN** the build succeeds or any failure is documented as pre-existing and unrelated

### Requirement: Technical decision must be documented

The refactor MUST document inventory, decisions, risks, validations, and residual debt.

#### Scenario: Boundary fix document exists

- **WHEN** a reviewer opens `Docs/Architecture/MultiRepo/SCRUM-257-Repository-Services-Boundary-Fix.md`
- **THEN** it includes the affected file inventory
- **AND** it maps each file to its final destination
- **AND** it documents before/after dependencies
- **AND** it records executed builds, tests, and guardrail validation
