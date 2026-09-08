# Cambios técnicos

| Repo | Ubicación | Pieza | Responsabilidad | Entrada | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchiCore | `Tools/jira-open/multirepo-manifest.ps1` | Manifest | Generar, validar y materializar SHAs exactos. | Catálogo, SHA, ruta. | JSON y HEAD detached. | Nuevo. |
| DocuArchiCore | `workspace-reconstruct.ps1` | Reconstrucción | Consume manifest antes del build. | `ManifestPath`. | Reporte de materialización. | Modificado. |
| DocuArchiCore | `ci-pr-validation.ps1` | Clasificador | Decide modo por archivos de `before..after`. | Rango entrante. | `docs_only`, `fast_check`, `full_reconstruct`. | Modificado. |
| DocuArchiCore | Workflows GitHub | CI | Mantiene workflow visible y ejecuta la validación proporcional. | Evento GitHub. | Check success/skipped. | Modificado. |
| DocuArchiCore | `opsxj.ps1` | Resume/archive | Consulta remota sin escribir; retoma archive desde su estado. | Estado, PR y checks. | Snapshot o transición segura. | Modificado. |

El `coordinator.sha` es el SHA del commit funcional precedente al commit que versiona el manifest. Un commit no puede contener su propio SHA sin cambiarlo; esta convención evita autoreferencia falsa.
