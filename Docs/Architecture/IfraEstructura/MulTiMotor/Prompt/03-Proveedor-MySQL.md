# Prompt 03 — Adaptadores MySQL 5.1 y MySQL 8

## ROL ESPERADO

Actúa como especialista .NET/MySQL responsable de compatibilidad real con una versión legacy y una moderna.

## CONTEXTO

El núcleo V2 ya superó el gate B. Deben existir dos perfiles explícitos, `mysql51` y `mysql8`, aunque compartan partes del adaptador. `DapperCrudEngine + QueryOptions` permanece en el camino legacy y no debe ser reescrito en esta fase.

Decisión tecnológica vinculante: aplicar `Exploracion/08-ADR-Seleccion-Dapper-Para-MultiMotor-V2.md`. Ambos perfiles usan el executor Dapper V2 detrás del adaptador MySQL; Entity Framework queda fuera de alcance y Dapper no se expone a consumidores.

## OBJETIVO

Implementar el proveedor MySQL V2 con perfiles de capacidades separados, dialecto, fábrica de conexión, clasificación de errores, health check y pruebas físicas para MySQL 5.1 y MySQL 8.

## TRABAJO REQUERIDO

- Confirmar empíricamente driver, protocolo y opciones compatibles con MySQL 5.1.
- Modelar diferencias reales entre perfiles: sintaxis, paginación, identidad, tipos, charset/collation y capacidades transaccionales.
- Traducir códigos de timeout, conectividad, restricción, deadlock y concurrencia a errores neutrales.
- Probar datos representativos: Unicode, fechas límite, null, binarios, tamaños y parámetros.
- Mantener el SQL específico dentro del dialecto/adaptador.

## RESTRICCIONES CRÍTICAS

- No declarar compatibilidad MySQL 5.1 usando solamente MySQL 8 o mocks.
- No dispersar comparaciones de versión en consumidores.
- SQL parametrizado; no introducir Entity Framework.
- No migrar repositorios existentes ni alterar `DapperCrudEngine + QueryOptions`.
- Secretos y connection strings provienen de configuración segura y nunca se registran.
- Ubicar documentación existente, actualizar documentación existente y solicitar ruta al usuario si no se encuentra.

## CRITERIOS DE ACEPTACIÓN

- La misma suite de contrato pasa físicamente en MySQL 5.1 y MySQL 8.
- Cada perfil publica capacidades correctas y falla rápido ante configuración incompatible.
- Commit/rollback y clasificación de errores tienen evidencia reproducible.
- No existen tipos MySQL fuera del assembly adaptador y composición autorizada.
- Gates C y D aprobados independientemente.

## PRUEBAS OBLIGATORIAS

Ejecutar build, unit y focal, pruebas de contrato y pruebas físicas separadas para ambos perfiles. Cubrir conexión, parámetros, Unicode, CRUD técnico mínimo, transacciones, timeout, cancelación y errores conocidos. Registrar versión exacta del servidor y del driver.

## DOCUMENTACIÓN TÉCNICA

Actualizar `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/` con `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `05-Pruebas.md`, matriz de compatibilidad y runbook. Documentar funciones, parámetros, retorno y errores, limitaciones verificadas y evidencia física.

## ENTREGABLE FINAL

Entregar adaptador, perfiles, pruebas y resultados separados por versión; listar cualquier capacidad degradada de MySQL 5.1 y evidencia de gates C/D.
