# Pruebas

La prueba `test-opsxj-orchestrate-publish-flow.ps1` cubre compatibilidad histórica y reanudación con repos Git y GitHub simulados:

- PR fusionado conserva implementación y SHA.
- Nodo sin PR/merge/diff queda trazable.
- Services espera DTOs.
- SHA nueva reinicia CI una vez.
- CI fallido se conserva y una reanudación posterior se recupera.
- Auto merge rechaza checks pendientes y fusiona solo checks exitosos.
- Reintentos no duplican CI, PR ni metadata.

## Reconciliación real

`npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-370 -NonInteractive -Resume -RequireValidationEvidence -Output json` completó las compuertas y publicó el snapshot `ef2bbf6e`.

El resultado fue `pending` únicamente para `DocuArchiCore`: el PR [#496](https://github.com/miguelurueta/DocuArchiCore/pull/496) quedó en `ci_pending`, con run `31459435192` y la acción segura de esperar los checks requeridos. No se creó PR adicional ni se ejecutó auto-merge.
