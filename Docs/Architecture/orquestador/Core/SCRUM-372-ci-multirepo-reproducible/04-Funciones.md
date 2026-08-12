# Funciones

| Nombre | Ruta | Parámetros | Retorno | Errores/validaciones |
|---|---|---|---|---|
| `multirepo-manifest.ps1` | `Tools/jira-open` | comando, manifest, catálogo, workspace. | JSON de resultado/HEADs. | Catálogo, remoto, SHA y duplicados inválidos bloquean. |
| `Get-IncomingChangeDecision` | `ci-pr-validation.ps1` | archivos y confiabilidad del rango. | Modo y razón. | Rango ausente => `full_reconstruct`. |
| `Invoke-OrchestratePublishResume` | `opsxj.ps1` | issue, salida. | snapshot JSON remoto. | No permite `-AutoMerge`; no escribe Git. |
| `Invoke-PreparedArchiveResume` | `opsxj.ps1` | archive, PR y banderas explícitas. | estado de archive. | Pending/missing/failed no actualizan Jira. |

Los mensajes no incluyen tokens, secretos, URL firmadas ni excepciones crudas.
