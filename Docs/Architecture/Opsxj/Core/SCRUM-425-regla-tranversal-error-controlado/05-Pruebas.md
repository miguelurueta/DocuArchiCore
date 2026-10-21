# Pruebas SCRUM-425
## Matriz
| Caso | Evidencia esperada |
|---|---|
| API nueva y existente aditiva | Sin nuevos hallazgos |
| Campo alternativo Almacenamiento V1 | Sin imponer Metadata |
| Omisión individual ERR-01/02, 03, 04, 05, 06, 07, 08 | Código/severidad exactos |
| Code público omitido | Diagnóstico bloqueante |
| ex.Message / ex.ToString afirmativos | Sanitización bloqueante |
| Causa negada, exención genérica | No acredita requisito |
| Solo campos/palabras | No acredita comportamiento |
| stdout como única solución | Production MAJOR |
| Tooling/documentación/frontend incidental | Sin hallazgos nuevos |
| Ambigüedad y contradicción | Revisión manual MAJOR |
| Mayúsculas, acentos, CRLF/LF y operación HTTP | Resultado consistente |
| CLI histórico, reportes y 0/1/2 | Sin regresión |
| MAJOR sin BLOCKER y sanitización consolidada | Exit 0 y sin duplicados |
## Comandos
```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-prompt-review
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/test-api-error-prompt-review.ps1
openspec.cmd validate scrum-425-regla-tranversal-error-controlado --strict
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/opsxj.ps1 prompt-review Docs/Architecture/Expediente/PROMPT-16-BE-DIAGNOSTICO-ERRORES-CREAR-EXPEDIENTE.md
```
La suite focal extrae funciones por AST de opsxj.ps1 sin ejecutar el entrypoint. La suite CLI usa repositorios y documentos temporales locales. No consulta Jira/GitHub, no usa credenciales ni llama APIs de negocio.
PROMPT-16: revisión textual aprobada, 0 BLOCKER, 0 MAJOR, 1 INFO de revisión manual recomendada. No se modificó su contenido. No demuestra resuelto EXPEDIENTE_CREATE_FAILED ni ejecución runtime.
Resultados finales y hashes de referencia: ver 07-Pruebas.md.
## No aplica
Build .NET, DI y E2E de APIs de negocio: el cambio solo valida texto y no modifica runtime. No requiere inventario E2E ni cuenta real. Equivalente de build: parseo PowerShell y pruebas del comando.
