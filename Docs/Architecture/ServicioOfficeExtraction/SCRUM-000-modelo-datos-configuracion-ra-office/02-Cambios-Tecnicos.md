# Cambios tecnicos

| Repo | Cambio |
| --- | --- |
| `MiApp.Models` | Modelos persistentes Office. |
| `MiApp.DTOs` | DTOs internos Office. |
| `MiApp.Services` | Resolver y configuracion efectiva Office. |
| `MiApp.Repository` | Repositorios `ra_office_*` con `DapperCrudEngine` + `QueryOptions`. |
| `DocuArchi.Api` | Registro DI modular. |
| `DocuArchiCore` | Pruebas unitarias/DI y documentacion. |

Decisiones:

- Perfil DB activo tiene prioridad sobre `appsettings`.
- Sin perfil/motor compatible se usa fallback controlado.
- El job queda `prepared`; no dispara extraccion.
- Artefactos soportan `storage_provider`, `storage_root_key` y `relative_path`.
- Texto extraido se guarda en `ra_office_text_chunk`.
