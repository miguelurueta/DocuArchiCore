# Evidencia Architecture Review

## Ruta

```text
openspec/changes/<change>/architecture-review.json
```

## Formato

```json
{
  "schemaVersion": "1.0.0",
  "changeName": "<change>",
  "issueKey": "SCRUM-000",
  "skill": "backend-architecture-review",
  "skillSource": "Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md",
  "reviewedAtUtc": "YYYY-MM-DDTHH:mm:ssZ",
  "reviewedBy": "Codex",
  "commitSha": "<HEAD>",
  "status": "passed",
  "findings": [],
  "requiredE2E": false,
  "e2eEvidence": null
}
```

## Validaciones

- `skill` debe ser `backend-architecture-review`.
- `status` debe ser `passed`.
- `commitSha` debe coincidir con el HEAD actual, o con el padre del HEAD cuando el HEAD modifica exclusivamente `openspec/changes/<change>/architecture-review.json`.
- `reviewedAtUtc` no puede estar vacio.
- Si `requiredE2E` es `true`, `e2eEvidence` debe tener valor.
- Hallazgos bloqueantes impiden publicar.

## Hallazgos Bloqueantes

Se consideran bloqueantes:

- `blocking = true`.
- `severity = blocker`.
- `severity = blocking`.
- `severity = critical`.
- `severity = error`.

## Evidencia Versionada

Para poder versionar `architecture-review.json`, el archivo debe apuntar al commit revisado, no al commit que lo contiene.

Flujo valido:

```text
commit A -> codigo/documentacion revisada
commit B -> solo architecture-review.json con commitSha = A
```

Flujo invalido:

```text
commit A -> codigo/documentacion revisada
commit B -> architecture-review.json con commitSha = A
commit C -> nuevo cambio de codigo
```

En el flujo invalido, la revision debe repetirse porque el HEAD ya no corresponde a la evidencia aprobada.
