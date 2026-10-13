# Pruebas

| Comando/validación | Resultado |
|---|---|
| build `MiApp.Models` | 0 errores |
| build `MiApp.Services` | 0 errores; advertencias preexistentes |
| build `DocuArchi.Api` | 0 errores; advertencias preexistentes |
| arnés focal enlazado a worktrees SCRUM-417 | 23 aprobadas, 0 fallidas, 0 omitidas |
| `openspec validate scrum-417-terminar-tarea-activa-enviar-gestion --strict` | válido |

Cobertura: forma pública del DTO, contexto interno, DI MySQL/SQL Server, request inválido,
autorización, cero/múltiples tareas, propietario, relación Radicación ausente/ambigua/distinta,
URI canónica, modo gestionado, cancelación y ausencia de puertos de escritura.

E2E real: se inició una API aislada con la feature habilitada. El login válido generó el challenge
normal de segundo factor, pero no emitió JWT; por seguridad no se leyó ni reutilizó el OTP de logs.
No se alcanzó el endpoint SCRUM-417. No hubo mutaciones en Radicación o Workflow; sí quedó el
challenge transitorio normal de autenticación, sujeto a expiración. Este bloqueo no se presenta
como prueba E2E aprobada.
