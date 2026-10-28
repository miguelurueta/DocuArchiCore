# Publicación e integración de SCRUM-451

Estado consultado directamente en GitHub: 2026-10-28T00:42:13.232089+00:00.

| Repositorio | PR | Estado | Commit de merge |
| --- | --- | --- | --- |
| MiApp.Models | [PR](https://github.com/miguelurueta/MiApp.Models/pull/137) | MERGED | 0245186e5f1c187efc4e2749d1d825bdbca74792 |
| MiApp.Repository | [PR](https://github.com/miguelurueta/MiApp.Repository/pull/216) | MERGED | c980493242baab322db22973f65ecc5855562ee8 |
| MiApp.Services | [PR](https://github.com/miguelurueta/MiApp.Services/pull/327) | MERGED | 96361905d1117dfaaef526cc07bc290e257c7cc7 |
| DocuArchi.Api | [PR](https://github.com/miguelurueta/DocuArchi.Api/pull/254) | MERGED | 353fd1948d7622303f739b13791a81b355e9a969 |
| DocuArchiCore | [PR](https://github.com/miguelurueta/DocuArchiCore/pull/748) | MERGED | e2add45e8a10fc4e5fca8b1f57aea81c408f3855 |

El bloqueo inicial por pagos/límite de Actions se superó mediante la ventana pública temporal autorizada por el usuario. Se utilizaron `repo-visibility.ps1`, `opsxj:orchestrate:publish -AutoMerge` y merges explícitos con `gh pr merge --match-head-commit`, conservando los gates obligatorios y comprobando CI directamente. Los runs y checks reales se registran en [publication-status.json](Evidencias/publication-status.json), junto con el diagnóstico inicial histórico.

El orquestador no pudo recuperar el run de revalidación de Repository aunque sus checks estaban aprobados; se verificó su build y el SHA integrado de Models en los logs antes del merge explícito. La publicación de API se hizo desde su repositorio principal porque el worktree automático intentaba reutilizar una rama ocupada; se preservó el archivo local preexistente DocuArchi.Api.csproj.user. GitHub rechazó un push inmediato durante la transición pública (403); el push privado seguido de la ventana pública funcionó. Cada ventana restaura privado en finally.

Pruebas locales: focal 210/210, posterior a corrección de perfiles 169/169, HTTP Production 5/5 y consumidor React 21/21; resultados solapados, no sumables. Reconstrucción: build y arranque/Swagger PASS, cero errores; global WARN. La integración remota se acredita por los checks de cada PR.

No se activó OCR productivo. La intención durable corresponde a la fase 2; el despacho automático corresponde a la fase 3. El OCR manual de CORRESPO/10050 conserva su resultado low_quality y los archivos/evidencias disponibles para revisión.
