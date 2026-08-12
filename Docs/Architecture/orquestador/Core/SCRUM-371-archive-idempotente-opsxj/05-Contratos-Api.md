# Contratos CLI y JSON

## Aplicabilidad

`no_aplica` para API HTTP. El contrato público de este cambio es CLI/JSON.

## Evidencia

`opsxj:validation:evidence -IssueKey <KEY> -Type <type> -Scope <scope> -Status <PASS|FAIL>` escribe:

```json
{
  "schemaVersion": 1,
  "issueKey": "SCRUM-371",
  "changeName": "scrum-371-archivo-idemponente",
  "commitSha": "<sha>",
  "source": "manual",
  "createdAtUtc": "<utc>",
  "updatedAtUtc": "<utc>",
  "result": "PASS",
  "checks": []
}
```

## Archive

`opsxj:orchestrate:archive -- <KEY> -Resume [-AutoMerge]` retorna uno de los
estados documentados en `04-Funciones.md`. `-AutoMerge` no tiene efecto con
checks pendientes/fallidos. `orchestrate:status -Output json` contiene
`validationEvidence`, `archive`, `flowMetrics` y `jira` para un cambio
archivado.

## Compatibilidad HTTP

Autenticación, Claims, Request, Response, Codigos HTTP y Codigos Funcionales:
`no_aplica`, pues no se publica una API. Sanitizacion: los resultados CLI no
incluyen tokens, secretos, SQL, rutas físicas ni contenido documental.
