# Revisión de tratamiento de errores

| Hallazgo previo | Implementación local | Comprobación |
|---|---|---|
| Repository descarta Cause y catch sin excepción. | Contexto neutral + DatabaseOperationDiagnosticException conserva causa/operación. | Resultado fallido sin throw y query SQL real no se convierten en NOT_FOUND. |
| AppResponse de usuario/grupo pierde causa. | Captura interna antes de conversión en sobrecargas explícitas. | TomarSharedDiagnosticTests verifica siete llamadas con misma causa original. |
| Errores delegados crudos/sanitizadores parciales. | Catálogo/fábrica local única; no copiar campos arbitrarios; metadata reconstruida con lista permitida. | Catálogo completo y HTTP Production con sentinelas después de500 caracteres. |
| Registro WF oculta rollback y Dispose sustituye primaria. | Modo diagnóstico conserva primaria/secundarios y commit; ambos cierres se intentan. | Fakes existentes extendidos y rollback real en MySQL. |
| Update base descarta excepción. | Única asignación result.Cause=ex, excepción documentada D-13. | Trigger MySQL real → DB_UPDATE_FAILED, estado pendiente preservado. |
| Claims/catch sin diagnóstico uniforme. | Fábrica común y logger de frontera. | Contrato HTTP Production y regresión de acciones vecinas. |

Aplicabilidad ERR01..08 existing_api_errors. AppResponses/AppError/AppMeta existentes reutilizados; no middleware global ni dependencia de fábricas de otros dominios. architecture-review registra evidencia vigente y distingue aceptación local de integración remota. Catálogo definitivo:05-Contratos-Api.md.
