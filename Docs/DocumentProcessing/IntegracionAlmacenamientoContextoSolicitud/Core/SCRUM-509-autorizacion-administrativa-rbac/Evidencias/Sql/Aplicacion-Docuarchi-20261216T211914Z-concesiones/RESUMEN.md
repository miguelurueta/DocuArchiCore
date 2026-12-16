# Aplicacion real SCRUM-509 en docuarchi

Estado: ambos SQL aplicados con COMMIT y verificacion desde conexiones independientes.

Destino: MySQL local 127.0.0.1:3306, base docuarchi. Actor de auditoria: 141.

La instruccion "aplica tus dos archivos en Dcouarchi" autorizo la aplicacion. Tras proponer ADMINISTRADOR para las tres capacidades, el usuario indico "continua" y se aplico esa opcion.

| Tabla modificada | Operacion | Filas insertadas |
| --- | --- | ---: |
| adm_permiso | Registro de CONSULTAR (23), CONFIGURAR (24) y OPERAR (25) | 3 |
| adm_perfil_permiso | Concesion de esos permisos a ADMINISTRADOR (id_perfil=1) | 3 |

Las filas y relaciones anteriores de las cinco tablas RBAC inspeccionadas conservaron sus valores. Las tablas adm_perfil, adm_usuario_perfil y adm_menu_permiso no cambiaron. El miembro activo observado de ADMINISTRADOR es 141. El perfil ADMIN_SEGURIDAD_RBAC conserva sus concesiones previas.

## Entradas y salidas reales

- Registro: [entrada parametrizada](../Aplicacion-Docuarchi-20261216T211633Z-catalogo/entrada.json), [salida por sentencia](../Aplicacion-Docuarchi-20261216T211633Z-catalogo/salida.json) y [lectura independiente posterior](../Aplicacion-Docuarchi-20261216T211633Z-catalogo/conexion-independiente.json).
- Concesiones: [entrada parametrizada](entrada.json), [SQL aplicado](asignar-permisos-procesamiento-almacenamiento.sql), [salida por sentencia](salida.json), [estado anterior](antes.json), [estado posterior](despues.json) y [lectura independiente](conexion-independiente.json).

El segundo SQL devolvio concesiones_insertadas=3. Fecha de cierre UTC: 2026-12-16T21:19:23.1217253Z.

Esta evidencia acredita aplicacion y persistencia SQL; no es una prueba HTTP ni acredita emision de claims en un nuevo login.
