# jira-scrum-286 Specification

## Purpose
TBD - created by archiving change scrum-286-implementacion-eliminar-archivo-temporal. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-286.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-286

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Temporary workflow signature files are deleted after cache eviction
The system MUST delete the physical `signatures/firma_workflow_*.png` file associated with a workflow signature token when the token leaves `IMemoryCache`.

#### Scenario: Token eviction removes physical file
- **GIVEN** a valid workflow signature temporal URL was generated
- **AND** the file exists under `{TempRoot}/signatures`
- **WHEN** the cache entry is evicted or removed
- **THEN** the associated PNG file is deleted from disk

#### Scenario: Eviction does not delete external files
- **GIVEN** a file exists outside `{TempRoot}/signatures`
- **WHEN** a workflow signature token is evicted
- **THEN** the external file remains on disk

### Requirement: Temporary workflow signature cleanup is covered by global cleanup
The storage upload cleanup service MUST remove expired workflow signature files from `{TempRoot}/signatures` as a safety net for process restarts or lost cache state.

#### Scenario: Cleanup removes only expired workflow signatures
- **GIVEN** `{TempRoot}/signatures` contains an expired `firma_workflow_*.png`
- **AND** a fresh `firma_workflow_*.png`
- **AND** an unrelated file
- **WHEN** `CleanupExpiredAsync` runs
- **THEN** only the expired workflow signature file is deleted

#### Scenario: Cleanup preserves replacement backups
- **GIVEN** `replacement-versions` contains old backup data
- **WHEN** `CleanupExpiredAsync` runs
- **THEN** the backup data remains available

### Requirement: Download contract remains reusable during TTL
The workflow signature download endpoint MUST keep the existing behavior that allows repeated downloads while the token is valid.

#### Scenario: Valid download does not delete file immediately
- **GIVEN** a valid token resolves to an existing workflow signature file
- **WHEN** the download endpoint returns the file
- **THEN** the file remains on disk until cache eviction or cleanup removes it

#### Scenario: E2E agent validates reusable download and cleanup lifecycle
- **GIVEN** the SCRUM-286 E2E agent test starts a local workflow signature server
- **WHEN** the flow executes metadata, first download and second download
- **THEN** both downloads succeed
- **AND** the physical file remains after download
- **AND** eviction/cleanup removes only eligible workflow signature files

### Requirement: Backend rules context is explicitly referenced
The change MUST reference `openspec/context/OPSXJ_BACKEND_RULES.md` as the baseline for repository, architecture and testing constraints.

#### Scenario: Backend rules are traceable
- **WHEN** a reviewer opens the change artifacts
- **THEN** the design references `openspec/context/OPSXJ_BACKEND_RULES.md`

