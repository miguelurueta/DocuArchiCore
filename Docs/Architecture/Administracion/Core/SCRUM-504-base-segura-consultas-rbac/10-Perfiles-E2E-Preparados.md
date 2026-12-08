# Perfiles E2E preparados con identidades existentes

Se preparó `Tools/e2e-agent/config.scrum504.local.json`, ignorado por git, reutilizando credenciales locales de tres identidades distintas. La configuración base `config.local.json` y sus perfiles previos se conservaron. No se imprimieron ni versionaron credenciales y no se cambiaron contraseñas.

La consulta de solo lectura confirmó empresa 2, módulo 12, nombre `GESTOR`, tipo `GESTOR DOCUMENTAL` y alias `DA`. Las tres personas existen y están activas. Las credenciales se reutilizaron de configuración local; su autenticación real sigue pendiente de levantar el host actualizado.

| Alias de autenticación | Persona | Estado observado | Preparación pendiente en BD |
|---|---|---|---|
| `rbacAdministrador` | 141 | Tiene `ADMINISTRADOR` y `ADMIN_SEGURIDAD_RBAC`: doce permisos ADM, incluidos asignar, revocar, consultar y auditar RBAC. | Ninguna capacidad adicional para las ocho consultas; completar el resto del entorno E2E. |
| `rbacConsulta` | 140 | Activo, sin perfiles RBAC asignados. | Dos perfiles de lectura que comparten `ADM_MENU_VER`; uno concede `ADM_RBAC_CONSULTAR`, sin auditoría. |
| `rbacSinCapacidades` | 136 | Activo, sin perfiles RBAC asignados. | Ninguna concesión; debe permanecer sin las dos capacidades de consulta RBAC. |

## Bootstrap canónico y dependencias

1. [Bootstrap del repositorio](../SCRUM-PENDIENTE-api-permisos-perfil/Sql/01-bootstrap-permisos-gestion-rbac.sql): actualizado para `ADMIN_SEGURIDAD_RBAC` con asignar, revocar, consultar y consultar auditoría. Conserva parámetros portables, asignación inicial desactivada y ROLLBACK. Para configurar el destino local, los valores son base `docuarchi`, operador 141, habilitar primer usuario 1 y primer usuario 141; aplicar requiere copia revisada con COMMIT. El usuario 141 ya recibió esas cuatro capacidades mediante su copia autorizada.
2. [Ampliación completa del plan](Sql/02-bootstrap-capacidades-ensayo.sql): referencia para incorporar siete capacidades adicionales al mismo perfil y llegar a nueve. No fue necesario ejecutarla completa para las ocho consultas: el usuario autorizó añadir solo consulta y auditoría en su copia SQL, y ya se aplicaron. El perfil canónico tiene cuatro capacidades reservadas; las otras cinco corresponden a operaciones futuras.
3. [Esquema compartido](Sql/01-esquema-eventos.sql): instala serialización, eventos nuevos y vista de auditoría sobre el historial existente. La inspección encontró `adm_rbac_evento`, pero no los tres objetos nuevos. Este DDL implica commit y se revisa por separado.
4. [Fixture de lectura E2E](Sql/04-fixture-perfiles-e2e-ensayo.sql): únicamente crea `E2E_RBAC_CONSULTA_A/B`, tres vínculos permiso–perfil y dos asignaciones al usuario 140. Exige el perfil canónico y las dos capacidades de lectura activas; no necesita las cinco capacidades futuras, no crea un administrador paralelo ni redefine permisos.

Cada archivo configura su propia operación; no depende de variables de sesión del anterior. Los DML conservan `ROLLBACK` por defecto: ejecutar esos ensayos no instala el estado para el siguiente archivo. Aplicar requiere copias revisadas y autorización del destino. El bootstrap actual admite sus cuatro capacidades; si posteriormente se amplía a nueve, no se debe repetir indiscriminadamente porque rechaza usos adicionales del perfil. La [versión inicial de dos capacidades](evidencias/bootstrap-canonico-original-dos-capacidades.sql) se conservó antes de actualizar el archivo solicitado por el usuario.

La configuración de pruebas declara doce permisos ADM esperados para el usuario 141: los ocho originales más las cuatro capacidades reservadas ya aplicadas. El lector 140 tendrá consulta y menú cuando se prepare su fixture; el usuario 136 seguirá sin ADM. No se concedieron las cinco capacidades futuras de gestión.

## Estado operativo

`scrum504Rbac.preparacionEstado` permanece en `pendiente-provisionamiento`. El runner se detiene antes del login mientras exista ese estado, por lo que no envía credenciales ni confunde una configuración escrita con una instalación lista. Solo cambiar a `lista` después de aplicar y verificar los cambios aprobados, configurar el ámbito del backend y disponer del host correcto.

Comando preparado para esa configuración privada:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:scrum504 -- --config config.scrum504.local.json
```

El usuario autorizó actualizar su copia `bsd_crea_admon_perfiles.txt` y aplicar el bootstrap inicial. Se corrigieron base y bandera, se añadió COMMIT y se comprobó primero mediante un ensayo revertido. La aplicación creó dos permisos, un perfil, dos enlaces y una asignación al usuario 141; se verificó su persistencia desde una conexión nueva. Evidencia: [bootstrap inicial aplicado](evidencias/bootstrap-inicial-aplicado.json). No se ejecutaron la ampliación, el DDL compartido ni el fixture del lector. La prueba anterior del fixture en contenedor se interrumpió sin resultado y no se registra como PASS. Las pruebas locales del runner no equivalen al login real.

En una autorización posterior se actualizó y ejecutó ese mismo archivo para agregar `ADM_RBAC_CONSULTAR` y `ADM_RBAC_AUDITORIA_CONSULTAR`. El ensayo se revirtió y la aplicación se confirmó con COMMIT; se verificaron cuatro permisos/enlaces activos del perfil desde una conexión nueva. Solo se agregaron dos permisos y dos vínculos, sin nuevos perfiles, membresías u otros usuarios. Evidencia: [consulta y auditoría aplicadas](evidencias/bootstrap-consulta-auditoria-aplicado.json).

Después se actualizó también el SQL del repositorio, a petición del usuario. Su cuerpo operativo, al configurar el mismo destino y COMMIT, coincide con la copia ya aplicada; los valores predeterminados siguen siendo portables y de ensayo. No se volvió a ejecutar contra docuarchi durante esta actualización. Trazabilidad: [cambio del bootstrap canónico](evidencias/bootstrap-canonico-cuatro-capacidades.json).

La inspección de solo lectura obtuvo `VERSION() = 5.1.37-community` del servidor local. Esto confirma la versión observada del destino, pero no acredita compatibilidad del backend con su proveedor actual: la lectura usó el helper MySQL heredado y las pruebas de integración del backend anteriores se realizaron sobre 5.7.44.
