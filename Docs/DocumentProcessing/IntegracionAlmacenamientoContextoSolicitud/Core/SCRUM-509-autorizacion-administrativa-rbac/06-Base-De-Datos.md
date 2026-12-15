# Base de datos e incremental — SCRUM-509

La [prevalidación real de solo lectura](Evidencias/Preflight/resultado.json) identificó MySQL 5.1.37-community, tablas RBAC InnoDB y collation latin1_swedish_ci. Los códigos nuevos estaban ausentes. La referencia organizada de administración se mantuvo intacta.

| Tabla | Cambio propio | Condición |
|---|---|---|
| adm_permiso | INSERT de tres capacidades exactas | Base y actor activo explícitos; metadatos incompatibles detienen la aplicación. |
| adm_perfil_permiso | Concesión opcional de capacidades seleccionadas | Perfil existente activo y confirmación explícita; excluida del plan predeterminado. |
| adm_usuario_perfil | Ninguno | No se crean membresías. |
| Tablas de menú | Ninguno | La visibilidad de menú no reemplaza autorización API. |
| Tablas ra_docproc_storage_* | Ningún cambio de esquema | Los recorridos de negocio existentes conservan política, auditoría, intención y operación durable. |

[SQL, manifiesto e inventario](Sql/README.md). [Reversión condicionada](Sql/rollback/04-rollback.md). [19 casos SQL reales](Evidencias/Sql/README.md) incluyen SQL efectivo y snapshots; se ejecutaron en una base propia con filas sintéticas y no acreditan un despliegue compartido. El procedimiento de reversión ante cambios concurrentes y la restauración E2E sobre datos existentes permanecen pendientes de ensayo específico.
