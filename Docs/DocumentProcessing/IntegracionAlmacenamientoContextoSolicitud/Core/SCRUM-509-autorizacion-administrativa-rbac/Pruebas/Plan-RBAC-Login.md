# Plan concreto de asignación, login y revocación — SCRUM-509

Estado: propuesta preparada; DDL, registro del catálogo y cambios RBAC compartidos pendientes de autorización. La comprobación con login real ya ejecutada no aplicó ninguno de estos cambios.

La [consulta RBAC](../Evidencias/Preflight/rbac-plan.json) identifica al actor administrativo 141 como miembro de ADMINISTRADOR y ADMIN_SEGURIDAD_RBAC, con las capacidades actuales de consulta, asignación, revocación, gestión de perfiles y asignación de usuarios. La destinataria 136 no tiene membresías activas; su relación histórica con el perfil 9 está inactiva. El usuario 140 pertenece a los dos perfiles E2E_RBAC_CONSULTA_A/B y no participa en este plan.

Las credenciales de 141 y 136 ya están disponibles en configuración privada y sus logins HTTP normales se comprobaron en el diagnóstico existente. No se publican contraseñas ni JWT. El actor 141 conserva su autoridad RBAC actual; las capacidades de procesamiento se conceden solo a la destinataria 136 mediante un perfil de prueba propio.

| Elemento | Intervención propuesta |
|---|---|
| Base | docuarchi, MySQL local 5.1.37, puerto 3306; comprobar nuevamente esquema y estados antes de escribir. |
| Prerrequisito | Crear únicamente ra_docproc_storage_admin_operation si sigue ausente, con el DDL canónico de SCRUM-453 y verificación de estructura. No reinstalar la distribución administrativa de referencia. |
| Catálogo | Ejecutar una copia parametrizada del registro SQL de SCRUM-509, base docuarchi y actor 141: exactamente CONSULTAR, CONFIGURAR y OPERAR. No concederlas en ese script. |
| Perfil propio | Crear por API un único código E2E509_STORAGE_<sufijo de ejecución>, inicialmente inactivo. Activarlo, asignarlo a 136 y registrar todos los IDs/códigos/correlaciones. No modificar perfiles reservados ni la relación histórica inactiva de 136. |
| Concesiones | Asignar/revocar los tres permisos nuevos mediante las APIs RBAC con motivo, estado esperado e Idempotency-Key; ejercer cada capacidad por separado y las tres combinadas. |
| Configuración de prueba | Host propio Production con las mismas fuentes de identidad y RBAC de docuarchi. BaseScopes de DA se define solo en el entorno de ese proceso como scrum509-rbac-<sufijo>. Workers y dispatcher deshabilitados. No editar los appsettings ni la configuración del proceso de Visual Studio. |
| Datos de procesamiento | Política/pausa y operaciones durables exclusivamente del nuevo scope identificable. No ejecutar extracción ni backfill sobre documentos de negocio; los recorridos de extracción y recuperación completos ya están acreditados en E2E-R aislado. |

Cadena a comprobar: asignación API → nuevo login normal de 136 → claims reales emitidos → consumo StorageProcessing → persistencia y auditoría → revocación API → rechazo con nuevo login. Conservar en memoria el JWT anterior y comprobar su vigencia documentada; no sustituirlo por el token recién emitido al comparar resultados.

La matriz debe distinguir denegación por capacidad de rechazos posteriores por inexistencia o estado de un recurso. Un 404/409/500 posterior a la guarda no se presentará como ejecución de negocio aprobada. Se registrarán por separado las mutaciones de política/pausa admitidas y las rutas cuyo recurso durable apto no esté disponible; la prueba de extracción/retry real corresponde a los once casos E2E-R conservados.

Para el ensayo de reversión concurrente se usarán dos solicitudes reales del operador sobre la concesión del perfil propio: observar estado, cambiarlo desde la segunda solicitud y enviar la reversión con el estado esperado anterior. Debe obtenerse conflicto sin sobrescribir el estado ni borrar la auditoría. Esta simulación se limita a los recursos de la ejecución.

Restauración: revocar las concesiones creadas, revocar la membresía propia y desactivar el perfil mediante las APIs. Preservar sus filas y auditoría inactivas. La política del nuevo scope quedará funcionalmente heredada y sin pausa si la revisión vigente sigue siendo la de esta ejecución; se conserva su fila y auditoría. No se promete recuperar ausencia de filas mediante borrados. El catálogo y el prerrequisito estructural permanecerán instalados. Cualquier cambio concurrente ajeno suspende la restauración correspondiente y se registra.

Guardar snapshots antes/después desde conexiones independientes, JSON de entrada/salida saneado, HTTP/status/correlación, IDs, revisiones, evidencia de conflictos y hashes de fuentes/binarios. Verificar que las filas preexistentes y las membresías/permisos ajenos no cambien. Estas pruebas no acreditan por sí solas el E2E-D sobre documentos de negocio; su selección y condiciones se mantienen en [Plan-Datos-Existentes](Plan-Datos-Existentes.md).
