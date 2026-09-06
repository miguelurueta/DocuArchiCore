# Prompt 04 — Adaptador SQL Server 2022

## ROL ESPERADO

Actúa como especialista .NET y SQL Server responsable de un adaptador aislado y verificable.

## CONTEXTO

El núcleo V2 aprobado debe soportar `sqlserver2022`. Hay precedentes transaccionales de SCRUM-377 que pueden reutilizarse conceptualmente, pero deben alinearse con los contratos V2. `DapperCrudEngine + QueryOptions` sigue siendo legacy.

Decisión tecnológica vinculante: aplicar `Exploracion/08-ADR-Seleccion-Dapper-Para-MultiMotor-V2.md`. SQL Server 2022 usa el executor Dapper V2 detrás de su adaptador; Entity Framework queda fuera de alcance y Dapper no se expone a consumidores.

## OBJETIVO

Implementar dialecto, conexión, perfil de capacidades, traducción de errores y health check para SQL Server 2022, usando la misma suite contractual del núcleo y pruebas contra una instancia física.

## TRABAJO REQUERIDO

- Encapsular paginación, quoting, identidad, tipos y particularidades transaccionales.
- Clasificar timeout, conectividad, constraint, deadlock y concurrencia.
- Verificar Unicode, fechas, null, binarios, tamaños y parámetros.
- Reusar aprendizajes de SCRUM-377 sin introducir adaptadores por dominio.
- Validar cifrado/certificado y configuración de conexión por ambiente.

## RESTRICCIONES CRÍTICAS

- No exponer tipos o códigos SQL Server al núcleo o consumidores.
- SQL parametrizado; no introducir Entity Framework.
- No migrar repositorios legacy ni cambiar `DapperCrudEngine + QueryOptions`.
- No aceptar mocks como evidencia de compatibilidad física.
- No registrar passwords, connection strings ni SQL sensible.
- Ubicar documentación existente, actualizar documentación existente y solicitar ruta al usuario si no se encuentra.

## CRITERIOS DE ACEPTACIÓN

- La suite contractual común pasa en SQL Server 2022 físico.
- Dialecto, transacciones y traducción de errores están encapsulados.
- Configuración inválida falla al inicio con error sanitizado.
- No hay referencias SQL Server fuera del adaptador y composición autorizada.
- Gate E aprobado.

## PRUEBAS OBLIGATORIAS

Ejecutar build, unit y focal, suite de contrato e integración física. Cubrir conexión, parámetros, Unicode, CRUD técnico mínimo, commit, rollback, timeout, cancelación, constraint y deadlock reproducible cuando sea viable.

## DOCUMENTACIÓN TÉCNICA

Actualizar `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/` con `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `05-Pruebas.md`, matriz y runbook. Documentar funciones, parámetros, retorno y errores, configuración segura y evidencia de versión.

## ENTREGABLE FINAL

Entregar adaptador SQL Server 2022, suite verde, limitaciones, evidencia física y dictamen del gate E.
