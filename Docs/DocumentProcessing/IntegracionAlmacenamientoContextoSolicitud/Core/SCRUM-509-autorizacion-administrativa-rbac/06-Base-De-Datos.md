# Base de datos e incremental — SCRUM-509

La [prevalidación real de solo lectura](Evidencias/Preflight/resultado.json) identificó MySQL 5.1.37-community, tablas RBAC InnoDB y collation latin1_swedish_ci. Los códigos nuevos estaban ausentes en esa comprobación histórica. Por instrucciones posteriores del usuario se incorporaron los dos DML al paquete externo y al consolidado 002; no se reinstaló esa distribución en docuarchi.

| Tabla | Cambio propio | Condición |
|---|---|---|
| adm_permiso | INSERT de tres capacidades exactas | Base y actor activo explícitos; metadatos incompatibles detienen la aplicación. |
| adm_perfil_permiso | Concesión opcional de capacidades seleccionadas | Perfil existente activo y confirmación explícita; excluida del plan predeterminado. |
| adm_usuario_perfil | Ninguno | No se crean membresías. |
| Tablas de menú | Ninguno | La visibilidad de menú no reemplaza autorización API. |
| Tablas ra_docproc_storage_* | Ningún cambio de esquema | Los recorridos de negocio existentes conservan política, auditoría, intención y operación durable. |

[SQL, manifiesto e inventario](Sql/README.md). [Reversión condicionada](Sql/rollback/04-rollback.md). [21 casos SQL reales](Evidencias/Sql/README.md) incluyen SQL efectivo y snapshots; se ejecutaron en una base propia con filas sintéticas y no acreditan un despliegue compartido. Los dos casos adicionales ensayan comparación de propiedad/estado, rechazo ante concurrencia y reversión de un subconjunto propio conservando filas y metadatos; son integración SQL aislada, no revocación API ni auditoría E2E compartida. La restauración E2E sobre datos existentes sigue pendiente.

Aplicación compartida real del 2026-12-16: tres filas en adm_permiso (23/24/25) y tres relaciones en adm_perfil_permiso hacia ADMINISTRADOR (1), actor 141. Ambos COMMIT se comprobaron desde conexiones independientes; perfiles, membresías y relaciones de menú conservaron sus valores. [Entradas, salidas por sentencia y estados anteriores/posteriores](Evidencias/Sql/Aplicacion-Docuarchi-20261216T211914Z-concesiones/RESUMEN.md). Esta instalación no crea ra_docproc_storage_admin_operation ni configura BaseScopes.

El E2E-A creó y restauró únicamente sus recursos propios mediante API: [perfil, membresía, concesiones, override y auditorías](Evidencias/E2E/A/scrum509-e2ea-a3698b57483d4b7c/README.md). Se conservaron sus filas inactivas y sus 25 eventos de auditoría; los datos previos comparados no cambiaron. No es reversión de las concesiones permanentes ni aceptación de documentos existentes.
