# Modelo de requerimientos

## Objetivo

Demostrar, con evidencia proporcional y reproducible, que RBAC no concede
acceso administrativo por ausencia de datos, manipulación del cliente o
inconsistencias entre claims, menú, rutas y APIs.

## Precondiciones

- Esquema RBAC instalado por un DBA u operador externo autorizado.
- API de prueba aislada disponible y usuarios de prueba creados.
- Frontend FE-01 desplegado cuando se ejecuten las pruebas de rutas React.

## Postcondiciones

- La matriz queda con resultado PASS, FAIL o bloqueado por evidencia concreta.
- No se persisten JWT, credenciales, SQL sensible ni datos personales en el informe.

## Actores

| Actor | Responsabilidad |
|---|---|
| Usuario sin perfil administrativo | No recibe claims `ADM_*`, no ve opciones administrativas y recibe `403` al invocar recursos protegidos. |
| Usuario con permiso de consulta | Recibe únicamente el claim activo requerido y puede consultar el recurso autorizado. |
| Administrador | Recibe los claims asociados a su perfil activo y visualiza las opciones que correspondan. |
| DBA u operador | Ejecuta el SQL incremental manualmente y registra versión, hash, fecha y resultado sanitizado. |
| QA | Ejecuta la matriz con identidades de prueba y conserva evidencia sin JWT, secretos ni datos personales. |

## Reglas e invariantes

1. El cliente no concede permisos mediante body, query, headers ni almacenamiento local.
2. Una fuente RBAC ausente o incompatible aplica *fail closed* solo al alcance administrativo.
3. El endpoint `POST /api/Menu/inicioMenu` conserva su contrato de respuesta.
4. Los cambios de perfil requieren un login nuevo para regenerar los claims.
5. La aplicación y las pruebas funcionales no ejecutan DDL, seeds ni reparaciones del esquema.

## Flujo

1. El DBA confirma el esquema compatible y su segunda ejecución idempotente.
2. QA inicia sesión con una identidad controlada y evalúa los claims `perm`.
3. QA solicita el menú, navega por la ruta React y llama la API directamente.
4. QA registra resultado, `requestId`, duración y evidencia sanitizada.

## Criterios de aceptación

- Ningún usuario sin permiso obtiene acceso administrativo.
- Los usuarios autorizados conservan los ancestros necesarios del menú.
- La indisponibilidad RBAC no concede `ADM_*` ni inicia DDL automático.
- El menú existente conserva su contrato compatible.

## Fuera De Alcance

- Crear o modificar tablas RBAC.
- Implementar el shell FE-01 React.
- Cambiar controllers, DTOs, modelos, repositories, servicios o DI de producción.

## Dependencias para la ejecución live

- SQL `Docs/Architecture/Administracion/Sql/01-admin-rbac-menu-base.sql` ejecutado manualmente y verificado dos veces.
- API de prueba disponible con usuarios y aliases aislados.
- Implementación y ambiente del frontend FE-01 React.
- Identidades de prueba para: sin perfil, consulta Contexto Histórico, consulta Homonimia, administrador y perfil revocado.
