# Funciones afectadas

| Función | Entrada | Resultado y responsabilidad |
|---|---|---|
| Test-ValidationEvidenceCommitCurrent | RepoRoot, EvidenceCommitSha, CurrentHeadSha, ChangeName opcional | Bool; HEAD idéntico o descendiente con cambios permitidos. Sin ChangeName no amplía la lista previa. |
| Get-ValidationEvidenceStatus | RepoRoot, IssueKey, ChangeName, Composition | Entrega ChangeName a la comprobación de vigencia de cada evidencia de build/API. Conserva identidad, estado y requisitos. |
| Test-ArchitectureReviewCoordinatorMetadataCommits | RepoRoot, ChangeName, ReviewedCommitSha, CurrentHead | Bool; solo diferencias en review, orchestration-state, sync o validation-evidence del mismo cambio. |

Son funciones PowerShell de tooling. No crean ni modifican métodos C# de producción; LEG C# y ERR API mantienen la evidencia previa del endpoint. No se cambia su contrato.

| Función adicional | Entrada | Resultado y responsabilidad |
|---|---|---|
| Get-OrchestrationPullRequestRemoteSnapshot | PrReference, Repo | Estado/checks remotos; ante REST vacío en PR abierto intenta CLI autenticado, sin inventar resultados. |
| Get-OrchestrationCheckSummary | Checks, ValidationMode, RequiredCheckNames | Exige gate inmutable presente y aprobado cuando aplica; admite únicamente sus jobs condicionales conocidos. |

Ver [Continuidad CI](07-Continuidad-CI.md).
