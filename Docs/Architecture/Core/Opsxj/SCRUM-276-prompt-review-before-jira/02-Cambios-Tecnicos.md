# Cambios Tecnicos

## `Tools/jira-open/opsxj.ps1`

Se agrega comando:

```powershell
prompt-review
```

Funciones principales:

```text
Invoke-PromptReview
Resolve-PromptReviewInput
Read-PromptReviewText
Test-PromptReview
New-PromptReviewFinding
Write-PromptReviewReport
```

## `Tools/jira-open/package.json`

Se agrega script:

```json
"opsxj:prompt-review": "powershell -NoProfile -ExecutionPolicy Bypass -File ./opsxj.ps1 prompt-review"
```

Tambien se agrega:

```json
"opsxj:test-prompt-review": "powershell -NoProfile -ExecutionPolicy Bypass -File ./test-opsxj-prompt-review.ps1"
```

## Pruebas

Se crea:

```text
Tools/jira-open/test-opsxj-prompt-review.ps1
```

La prueba se integra al suite orquestado.
